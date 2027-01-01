using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// What a catch handler does with the failure. A record counts where every path runs it: an arm of an <c>if</c> or a <c>switch</c>
    /// counts for that path only, a loop may not run unless it goes over something read from the exception, and a lambda or a local
    /// function that is only declared runs nothing.
    /// </summary>
    internal static class ExceptionPaths
    {
        /// <summary>
        /// True when some path returns from the handler with the exception neither thrown, stored, returned, passed on nor recorded.
        /// <paramref name="traces"/> is the trace test of one statement or condition.
        /// </summary>
        public static bool LosesByReturning(ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            var walk = new Walk(clause, traces);
            return !(clause.Filter is { } filter && walk.Records(filter)) && walk.Sequence(clause.Handler.Operations).Returns;
        }

        /// <summary>
        /// The same question where no exception is caught: true when some path through <paramref name="statements"/> (the side of a test that
        /// puts a constant in place of a value) leaves <paramref name="root"/> with nothing recorded.
        /// </summary>
        public static bool SomePathIsUnrecorded(IOperation root, IEnumerable<IOperation> statements, Func<IOperation, bool> traces)
        {
            var (falls, returns) = new Walk(root, Enumerable.Empty<ILocalSymbol>(), traces).Sequence(statements);
            return falls || returns;
        }

        /// <summary>
        /// The one fall-through form that loses it for sure: <c>try { .. } catch (X) { Count = 0; } return null;</c>. The handler does
        /// nothing but write, without running other code, the statement straight after the <c>try</c> returns without reading what was
        /// written, and no <c>finally</c> runs after that return.
        /// </summary>
        public static bool LosesByFallingThrough(ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            if (clause.Parent is not ITryOperation { Finally: null, Parent: IBlockOperation block } attempt
                || block.Operations.SkipWhile(other => !ReferenceEquals(other, attempt)).ElementAtOrDefault(index: 1) is not IReturnOperation { Kind: OperationKind.Return } after
                || HasFinallyAround(block))
            {
                return false;
            }

            var walk = new Walk(clause, traces);
            if ((clause.Filter is { } filter && walk.Records(filter)) || !walk.Sequence(clause.Handler.Operations).Falls)
            {
                return false;
            }

            var written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var statement in clause.Handler.Operations)
            {
                if (statement is not IExpressionStatementOperation { Operation: var write }
                    || TargetOf(write) is not { } target
                    || write.DescendantsAndSelf().Skip(count: 1).Any(node => RunsOtherCode(node) && !IsStorage(node)))
                {
                    return false;
                }

                written.Add(target);
            }

            return written.Count > 0
                && (after.ReturnedValue is not { } value
                    || !value.DescendantsAndSelf().Any(node => RunsOtherCode(node) || (SymbolOf(node) is { } read && written.Contains(read))));
        }

        private static bool HasFinallyAround(IOperation node)
        {
            for (var up = node.Parent; up is not null; up = up.Parent)
            {
                if (up is ITryOperation { Finally: not null })
                {
                    return true;
                }
            }

            return false;
        }

        // What a statement writes, when writing it runs no code of its own.
        private static ISymbol? TargetOf(IOperation write)
        {
            var target = write switch
            {
                ISimpleAssignmentOperation assignment => assignment.Target,
                ICompoundAssignmentOperation { OperatorMethod: null } compound => compound.Target,
                IIncrementOrDecrementOperation { OperatorMethod: null } step => step.Target,
                _ => null,
            };
            return target is not null && (target is not IPropertyReferenceOperation || IsStorage(target)) ? SymbolOf(target) : null;
        }

        private static ISymbol? SymbolOf(IOperation node) => node switch
        {
            ILocalReferenceOperation local => local.Local,
            IParameterReferenceOperation parameter => parameter.Parameter,
            IFieldReferenceOperation field => field.Field,
            IPropertyReferenceOperation property => property.Property,
            _ => null,
        };

        // An auto property of this source, not overridable: reading or writing it is reading or writing a field.
        private static bool IsStorage(IOperation node) =>
            node is IPropertyReferenceOperation { Property: { IsVirtual: false, IsOverride: false, IsAbstract: false } property }
            && property.HasBackingFieldIn(node.SemanticModel?.Compilation);

        private static bool RunsOtherCode(IOperation node) =>
            node is IInvocationOperation or IObjectCreationOperation or IPropertyReferenceOperation or IAwaitOperation;

        // A question about text or about being equal: the call can keep, print and return nothing of what it is asked about, and its
        // answer is a yes or no, as that of a comparison is.
        private static bool AsksOnly(IInvocationOperation call) =>
            call.TargetMethod is
            {
                ReturnType.SpecialType: SpecialType.System_Boolean,
                ContainingType.SpecialType: SpecialType.System_String or SpecialType.System_Char or SpecialType.System_Object,
            }
            && call.TargetMethod.Parameters.All(parameter => parameter.RefKind == RefKind.None);

        // Falls: a path without a record goes on past the statement. Returns: one returns from inside it.
        private sealed class Walk
        {
            private readonly IOperation? _root;

            // The clause's locals, and the variables of the loops over what was read from them.
            private readonly List<ILocalSymbol> _carried;
            private readonly Func<IOperation, bool> _traces;

            public Walk(ICatchClauseOperation clause, Func<IOperation, bool> traces)
                : this(clause.Handler, clause.Locals, traces)
            {
            }

            public Walk(IOperation? root, IEnumerable<ILocalSymbol> carried, Func<IOperation, bool> traces)
            {
                _root = root;
                _carried = carried.ToList();
                _traces = traces;
            }

            public (bool Falls, bool Returns) Sequence(IEnumerable<IOperation> statements)
            {
                var (falls, returns) = (true, false);
                foreach (var statement in statements)
                {
                    if (!falls)
                    {
                        break;
                    }

                    var next = Statement(statement);
                    falls = next.Falls;
                    returns |= next.Returns;
                }

                return (falls, returns);
            }

            public bool Records(IOperation operation) =>
                _traces(operation)
                || operation.DescendantsAndSelf().Any(node =>
                    node is ILocalReferenceOperation read && _carried.Contains(read.Local, SymbolEqualityComparer.Default) && IsHandedOn(read));

            private (bool Falls, bool Returns) Statement(IOperation statement)
            {
                switch (statement)
                {
                    case IBlockOperation block:
                        return Sequence(block.Operations);
                    case IConditionalOperation choice:
                        {
                            if (Records(choice.Condition))
                            {
                                return (false, false);
                            }

                            var first = Statement(choice.WhenTrue);
                            var second = choice.WhenFalse is { } otherwise ? Statement(otherwise) : (Falls: true, Returns: false);
                            return (first.Falls || second.Falls, first.Returns || second.Returns);
                        }

                    case ISwitchOperation dispatch:
                        {
                            if (Records(dispatch.Value))
                            {
                                return (false, false);
                            }

                            var sections = dispatch.Cases.Select(section => Sequence(section.Body)).ToList();
                            var total = dispatch.Cases.Any(section => section.Clauses.Any(label => label is IDefaultCaseClauseOperation));
                            return (!total || sections.Any(section => section.Falls), sections.Any(section => section.Returns));
                        }

                    case ILoopOperation loop:
                        return Loop(loop);
                    case ILabeledOperation { Operation: { } labelled }:
                        return Statement(labelled);
                    case IUsingOperation scope:
                        return Records(scope.Resources) ? (false, false) : Statement(scope.Body);
                    case ILockOperation held:
                        return Records(held.LockedValue) ? (false, false) : Statement(held.Body);
                    case ITryOperation attempt:
                        {
                            var parts = attempt.Catches.Select(handler => Statement(handler.Handler)).Append(Statement(attempt.Body)).ToList();
                            var last = attempt.Finally is { } final ? Statement(final) : (Falls: true, Returns: false);
                            return last.Falls
                                ? (parts.Any(part => part.Falls), last.Returns || parts.Any(part => part.Returns))
                                : (false, last.Returns);
                        }

                    case IReturnOperation { Kind: OperationKind.Return }:
                        return (false, !Records(statement));
                    case IThrowOperation or IExpressionStatementOperation { Operation: IThrowOperation }:
                        return (false, false);
                    // A break or continue of a loop or switch inside the handler stays in it; one of a loop around it returns nothing.
                    case IBranchOperation jump:
                        return (StaysInside(jump), false);
                    default:
                        return (!Records(statement), false);
                }
            }

            private (bool Falls, bool Returns) Loop(ILoopOperation loop)
            {
                var over = loop switch
                {
                    IForEachLoopOperation each => each.Collection,
                    IWhileLoopOperation during => during.Condition,
                    IForLoopOperation counted => counted.Condition,
                    _ => null,
                };

                // `foreach (var inner in Report(e))` records it before the loop starts.
                if (over is not null && Records(over))
                {
                    return (false, false);
                }

                // `for (var x = e; x != null; x = x.InnerException)` goes over it too.
                var sources = loop is IForLoopOperation from ? from.Before.Append(over) : new[] { over };
                var overException = sources.Any(source => source is not null
                    && source.DescendantsAndSelf().Any(node => node is ILocalReferenceOperation read && _carried.Contains(read.Local, SymbolEqualityComparer.Default)));
                var carried = _carried.Count;
                if (overException)
                {
                    _carried.AddRange(loop.Locals);
                }

                var body = Statement(loop.Body);
                _carried.RemoveRange(carried, _carried.Count - carried);

                // A `do` runs its body once at least; a loop over what the exception holds records each thing there is.
                return (body.Falls || !(overException || loop is IWhileLoopOperation { ConditionIsTop: false }), body.Returns);
            }

            private bool StaysInside(IBranchOperation jump)
            {
                for (var current = jump.Parent; current is not null && !ReferenceEquals(current, _root); current = current.Parent)
                {
                    if (current is ILoopOperation || (current is ISwitchOperation && jump.BranchKind == BranchKind.Break))
                    {
                        return true;
                    }
                }

                return false;
            }

            // A read inside a lambda counts only where the lambda itself is handed on, and one inside a local function not at all: the
            // trace test follows the call that runs it.
            private bool IsHandedOn(IOperation read)
            {
                IOperation? function = null;
                for (var current = read.Parent; current is not null && !ReferenceEquals(current, _root); current = current.Parent)
                {
                    if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                    {
                        function = current;
                    }
                }

                if (function is null)
                {
                    return IsKept(read);
                }

                var made = function;
                while (made.Parent is IDelegateCreationOperation or IConversionOperation)
                {
                    made = made.Parent;
                }

                return function is IAnonymousFunctionOperation
                    && (made.Parent is IArgumentOperation or IReturnOperation
                        || made.Parent is ISimpleAssignmentOperation { Target: not (ILocalReferenceOperation or IDiscardOperation) });
            }

            // Where a value read from the exception ends: a test or a discard keeps nothing; anything else stores, returns, throws or
            // passes it on. A stored answer to a test is no record either: for the answer "no" nothing is left.
            private bool IsKept(IOperation read)
            {
                var current = read;
                while (current.Parent is { } parent && !ReferenceEquals(current, _root))
                {
                    switch (parent)
                    {
                        case IArgumentOperation { Parent: IInvocationOperation question } when AsksOnly(question):
                        case IInvocationOperation asked when AsksOnly(asked):
                            return false;
                        case IArgumentOperation or IReturnOperation or IThrowOperation:
                            return true;
                        case ISimpleAssignmentOperation assignment:
                            return assignment.Target is not IDiscardOperation;
                        case ICompoundAssignmentOperation or ICoalesceAssignmentOperation:
                            return true;
                        case ITupleOperation tuple when Deconstructed(tuple) is { } targets:
                            return targets.Elements[tuple.Elements.IndexOf(current)] is not IDiscardOperation;
                        case IConditionalOperation choice when ReferenceEquals(choice.Condition, current):
                        case IForEachLoopOperation each when ReferenceEquals(each.Collection, current):
                        case ILockOperation held when ReferenceEquals(held.LockedValue, current):
                        case IUsingOperation scope when ReferenceEquals(scope.Resources, current):
                        case ISwitchOperation or IIsPatternOperation or IIsTypeOperation:
                        case IBinaryOperation { Type.SpecialType: SpecialType.System_Boolean }:
                        case IExpressionStatementOperation:
                            return false;
                    }

                    current = parent;
                }

                return true;
            }

            // The targets a tuple of values is written into, element by element; null where the tuple is no deconstruction's value.
            private static ITupleOperation? Deconstructed(ITupleOperation values)
            {
                IOperation whole = values;
                while (whole.Parent is IConversionOperation conversion)
                {
                    whole = conversion;
                }

                if (whole.Parent is not IDeconstructionAssignmentOperation assignment || !ReferenceEquals(assignment.Value, whole))
                {
                    return null;
                }

                var target = assignment.Target is IDeclarationExpressionOperation declaration ? declaration.Expression : assignment.Target;
                return target as ITupleOperation;
            }
        }
    }
}
