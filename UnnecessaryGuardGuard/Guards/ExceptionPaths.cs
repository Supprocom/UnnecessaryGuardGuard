using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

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
        public static bool LosesByReturning(Compilation compilation, ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            var walk = new Walk(compilation, clause, traces);
            return !(clause.Filter is { } filter && walk.Records(filter)) && walk.Sequence(clause.Handler.Operations).Returns;
        }

        /// <summary>
        /// The one fall-through form that loses it for sure: <c>try { .. } catch (X) { Count = 0; } return null;</c>. The handler does
        /// nothing but write, without running other code, the statement straight after the <c>try</c> returns without reading what was
        /// written, and no <c>finally</c> runs after that return.
        /// </summary>
        public static bool LosesByFallingThrough(Compilation compilation, ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            if (clause.Parent is not ITryOperation { Finally: null, Parent: IBlockOperation block } attempt
                || block.Operations.SkipWhile(other => !ReferenceEquals(other, attempt)).ElementAtOrDefault(index: 1) is not IReturnOperation { Kind: OperationKind.Return } after
                || HasFinallyAround(block))
            {
                return false;
            }

            var walk = new Walk(compilation, clause, traces);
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

        /// <summary>
        /// True when the handler tells the caller that it went wrong: every path that isn't recorded otherwise sets something the caller
        /// sees (an out or ref parameter, a public member, a member another member reads) to something else than a default or empty value.
        /// </summary>
        public static bool AnswersTheCaller(Compilation compilation, ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            var walk = new Walk(compilation, clause, traces);
            var (falls, returns) = walk.Sequence(clause.Handler.Operations);
            return walk.Told && !falls && !returns;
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
            && property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

        private static bool RunsOtherCode(IOperation node) =>
            node is IInvocationOperation or IObjectCreationOperation or IPropertyReferenceOperation or IAwaitOperation;

        // Falls: a path without a record goes on past the statement. Returns: one returns from inside it.
        private sealed class Walk
        {
            private readonly ICatchClauseOperation _clause;

            // The clause's locals, and the variables of the loops over what was read from them.
            private readonly List<ILocalSymbol> _carried;
            private readonly Func<IOperation, bool> _traces;

            private readonly Compilation _compilation;

            public Walk(Compilation compilation, ICatchClauseOperation clause, Func<IOperation, bool> traces)
            {
                _compilation = compilation;
                _clause = clause;
                _carried = clause.Locals.ToList();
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
                    node is ILocalReferenceOperation read && _carried.Contains(read.Local, SymbolEqualityComparer.Default) && IsHandedOn(read))
                || TellsTheCaller(operation);

            /// <summary>True once a path was recorded by what it tells the caller.</summary>
            public bool Told { get; private set; }

            private bool TellsTheCaller(IOperation operation)
            {
                var told = SiteColumnRules.Nodes(operation).Any(IsAnswer);
                Told |= told;
                return told;
            }

            private bool IsAnswer(IOperation node)
            {
                var target = node switch
                {
                    ISimpleAssignmentOperation assignment when !IsNothing(assignment.Value) => assignment.Target,
                    ICoalesceAssignmentOperation coalescing when !IsNothing(coalescing.Value) => coalescing.Target,
                    ICompoundAssignmentOperation compound => compound.Target,
                    IIncrementOrDecrementOperation step => step.Target,
                    _ => null,
                };
                if (target is null || node.Parent is IObjectOrCollectionInitializerOperation)
                {
                    return false;
                }

                return SymbolOf(target) switch
                {
                    IParameterSymbol parameter => parameter.RefKind is RefKind.Out or RefKind.Ref,
                    IFieldSymbol or IPropertySymbol => SymbolOf(target) is { } member
                        && (SymbolReads.IsVisibleOutside(member) || IsReadByAnotherMember(member)),
                    _ => false,
                };
            }

            private bool IsReadByAnotherMember(ISymbol member) =>
                _clause.Syntax.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } own
                && SymbolReads.ReadsOutside(_compilation, member, own).Any();

            // Null, default, zero, false, the empty string or an empty collection tell nothing about the exception.
            private bool IsNothing(IOperation value)
            {
                if (SiteColumnRules.IsNullDefaultOrEmptyStoreReset(_compilation, value))
                {
                    return true;
                }

                var stripped = ValidityTests.StripConversions(value) ?? value;
                return ConstantReads.IsZero(stripped)
                    || stripped.ConstantValue is { HasValue: true, Value: false or "" }
                    || stripped.Syntax is CollectionExpressionSyntax { Elements.Count: 0 }
                    || stripped is IArrayCreationOperation { DimensionSizes: [var size] } && ConstantReads.IsZero(size)
                    || (stripped is IObjectCreationOperation { Arguments.IsEmpty: true, Initializer: null, Type: { } made }
                        && made.AllInterfaces.Any(face => face.SpecialType == SpecialType.System_Collections_IEnumerable))
                    || (stripped is IInvocationOperation { TargetMethod: { Name: nameof(Array.Empty), ContainingType: { } owner } }
                        && (owner.SpecialType == SpecialType.System_Array || WellKnown.IsLibraryType(owner, "System.Linq.Enumerable")));
            }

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
                for (var current = jump.Parent; current is not null && !ReferenceEquals(current, _clause.Handler); current = current.Parent)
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
                for (var current = read.Parent; current is not null && !ReferenceEquals(current, _clause.Handler); current = current.Parent)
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
            // passes it on.
            private bool IsKept(IOperation read)
            {
                var current = read;
                while (current.Parent is { } parent && !ReferenceEquals(current, _clause.Handler))
                {
                    switch (parent)
                    {
                        case IArgumentOperation or IReturnOperation or IThrowOperation:
                            return true;
                        case ISimpleAssignmentOperation assignment:
                            return assignment.Target is not IDiscardOperation;
                        case IConditionalOperation choice when ReferenceEquals(choice.Condition, current):
                        case IForEachLoopOperation each when ReferenceEquals(each.Collection, current):
                        case ILockOperation held when ReferenceEquals(held.LockedValue, current):
                        case IUsingOperation scope when ReferenceEquals(scope.Resources, current):
                        case ISwitchOperation or IIsPatternOperation:
                        case IBinaryOperation { Type.SpecialType: SpecialType.System_Boolean }:
                        case IExpressionStatementOperation:
                            return false;
                    }

                    current = parent;
                }

                return true;
            }
        }
    }
}
