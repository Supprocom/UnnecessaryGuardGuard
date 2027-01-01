using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// Whether every way through the failing side of a check is noticed: it throws, logs, stores a reason or looks at the value
    /// again before control falls out of the side or leaves it. A throw or a log on only some of the ways is not enough.
    /// </summary>
    internal sealed class NoticedPaths
    {
        private readonly Compilation _compilation;
        private readonly ITypeSymbol? _returnType;
        private readonly bool _isValue;
        private readonly Func<IOperation, bool> _looksAgain;

        public NoticedPaths(Compilation compilation, ITypeSymbol? returnType, bool isValue, Func<IOperation, bool> looksAgain)
        {
            _compilation = compilation;
            _returnType = returnType;
            _isValue = isValue;
            _looksAgain = looksAgain;
        }

        // The ways that go by with nothing said.
        [Flags]
        private enum Ways
        {
            None = 0,
            Falls = 1,
            Breaks = 2,
            Continues = 4,
            Leaves = 8,
        }

        /// <summary>True when no way through <paramref name="statements"/> goes by with nothing said.</summary>
        public bool Holds(IEnumerable<IOperation> statements) => Sequence(statements) == Ways.None;

        private Ways Sequence(IEnumerable<IOperation> statements)
        {
            var ways = Ways.None;
            foreach (var statement in statements)
            {
                var past = Past(statement);
                ways |= past & ~Ways.Falls;
                if ((past & Ways.Falls) == Ways.None)
                {
                    return ways;
                }
            }

            return ways | Ways.Falls;
        }

        private Ways Past(IOperation? operation) =>
            DeepStack.HasSufficientExecutionStack()
                ? Step(operation)
                : DeepStack.RunOnSufficientStack(() => Step(operation));

        private Ways Step(IOperation? operation)
        {
            switch (operation)
            {
                case null or ILocalFunctionOperation:
                    return Ways.Falls;
                case IBlockOperation block:
                    return Sequence(block.Operations);
                case IConditionalOperation conditional:
                    return Choice(conditional);
                case ISwitchOperation choice:
                    return Sections(choice);
                case ILoopOperation loop:
                    return Loop(loop);
                case ITryOperation attempt:
                    return Attempt(attempt);
                case ILockOperation locked:
                    return Past(locked.Body);
                case IUsingOperation used:
                    return IsSaid(used.Resources) ? Ways.None : Past(used.Body);
                case ILabeledOperation labeled:
                    return Past(labeled.Operation);
                case IReturnOperation returned when returned.Kind != OperationKind.YieldReturn:
                    return returned.ReturnedValue is { } value && IsSaid(value) ? Ways.None : Ways.Leaves;
                case IBranchOperation { BranchKind: BranchKind.Break }:
                    return Ways.Breaks;
                case IBranchOperation { BranchKind: BranchKind.Continue }:
                    return Ways.Continues;
                case IBranchOperation:
                    return Ways.Leaves;
                default:
                    return IsSaid(operation) ? Ways.None : Ways.Falls;
            }
        }

        private Ways Choice(IConditionalOperation conditional)
        {
            if (IsSaid(conditional.Condition))
            {
                return Ways.None;
            }

            if (SiteColumnRules.KeptTruth(conditional.Condition) is { } always)
            {
                return Past(always ? conditional.WhenTrue : conditional.WhenFalse);
            }

            var then = Past(conditional.WhenTrue);
            var other = Past(conditional.WhenFalse);

            // A switch of the code base's own configuration decides whether the side says anything: one arm that does is enough.
            return (then == Ways.None || other == Ways.None) && SiteColumnRules.IsConfigurationSwitch(_compilation, conditional.Condition)
                ? Ways.None
                : then | other;
        }

        private Ways Sections(ISwitchOperation choice)
        {
            if (IsSaid(choice.Value))
            {
                return Ways.None;
            }

            var ways = choice.Cases.Any(static section => section.Clauses.Any(static clause => clause.CaseKind == CaseKind.Default))
                ? Ways.None
                : Ways.Falls;
            foreach (var section in choice.Cases)
            {
                var past = Sequence(section.Body);
                ways |= past & (Ways.Continues | Ways.Leaves);

                // A break of a section goes on behind its switch.
                if ((past & (Ways.Falls | Ways.Breaks)) != Ways.None)
                {
                    ways |= Ways.Falls;
                }
            }

            return ways;
        }

        // A body may not run at all, so only what is asked before it is sure to be.
        private Ways Loop(ILoopOperation loop)
        {
            var asked = loop switch
            {
                IWhileLoopOperation { ConditionIsTop: true } whileLoop => whileLoop.Condition,
                IForEachLoopOperation forEach => forEach.Collection,
                IForLoopOperation forLoop => forLoop.Condition,
                _ => null,
            };
            return asked is not null && IsSaid(asked) ? Ways.None : Ways.Falls | (Past(loop.Body) & Ways.Leaves);
        }

        private Ways Attempt(ITryOperation attempt)
        {
            if (attempt.Finally is { } last)
            {
                var ending = Past(last);
                if ((ending & Ways.Falls) == Ways.None)
                {
                    return ending;
                }
            }

            return attempt.Catches.Aggregate(Past(attempt.Body), (ways, clause) => ways | Past(clause.Handler));
        }

        // Whether something is said whenever the expression runs.
        private bool IsSaid(IOperation node) =>
            DeepStack.HasSufficientExecutionStack()
                ? IsSaidHere(node)
                : DeepStack.RunOnSufficientStack(() => IsSaidHere(node));

        private bool IsSaidHere(IOperation node)
        {
            switch (node)
            {
                case IThrowOperation:
                    return true;
                case IConditionalOperation conditional:
                    return Choice(conditional) == Ways.None;
                case ICoalesceOperation coalesce:
                    return IsSaid(coalesce.Value);
                case ICoalesceAssignmentOperation coalesce:
                    return IsSaid(coalesce.Target);
                case ISwitchExpressionOperation choice:
                    return IsSaid(choice.Value) || choice.Arms.All(arm => IsSaid(arm.Value));
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } joined:
                    return IsSaid(joined.LeftOperand);
                case IConditionalAccessOperation access:
                    return IsSaid(access.Operation);
            }

            var trace = SiteColumnRules.TraceOf(_compilation, GuardKind.Skip, ImmutableArray.Create(node), _returnType, _isValue);
            if (!SiteColumnRules.Nodes(node).Any(part => IsBranching(part) || IsThrowOnCondition(_compilation, part)))
            {
                return TraceRule.IsTrace(trace) || SiteColumnRules.Nodes(node).Any(part => part is IThrowOperation || _looksAgain(part));
            }

            // A throw found under a node that branches, or in a throw helper's condition, may not happen: the parts that always run
            // are asked one by one.
            return (TraceRule.IsTrace(trace) && !string.Equals(trace, "throws", StringComparison.Ordinal))
                || _looksAgain(node)
                || node.ChildOperations.Any(child => child is not IAnonymousFunctionOperation && IsSaid(child));
        }

        /// <summary>A call of one of .NET's ThrowIf helpers, which returns where its condition doesn't hold.</summary>
        public static bool IsThrowOnCondition(Compilation compilation, IOperation node) =>
            node is IInvocationOperation call && GuardWalker.IsThrowHelper(compilation, call);

        private static bool IsBranching(IOperation node) =>
            node is IConditionalOperation or ICoalesceOperation or ICoalesceAssignmentOperation or ISwitchExpressionOperation or IConditionalAccessOperation
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr };
    }
}
