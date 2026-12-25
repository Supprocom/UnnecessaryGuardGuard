using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The conditions every path to an operation has passed, each with the value it had.</summary>
    internal static class PathConditions
    {
        public static IEnumerable<(IOperation Condition, bool Truth)> Of(IOperation read)
        {
            for (var child = read; child.Parent is { } parent && parent is not (IAnonymousFunctionOperation or ILocalFunctionOperation); child = parent)
            {
                switch (parent)
                {
                    case IConditionalOperation conditional when !ReferenceEquals(conditional.Condition, child):
                        yield return (conditional.Condition, ReferenceEquals(conditional.WhenTrue, child));
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical
                        when ReferenceEquals(logical.RightOperand, child):
                        yield return (logical.LeftOperand, logical.OperatorKind == BinaryOperatorKind.ConditionalAnd);
                        break;
                    case IWhileLoopOperation { ConditionIsTop: true, Condition: { } condition } loop when ReferenceEquals(loop.Body, child):
                        yield return (condition, !loop.ConditionIsUntil);
                        break;
                    case IBlockOperation block when child is not ILabeledOperation:
                        foreach (var passed in Before(block, child))
                        {
                            yield return passed;
                        }

                        break;
                }
            }
        }

        // The earlier statements of the block that leave it on one side: the code after them runs on the other. A label can be
        // jumped to from anywhere, so nothing before the last one is sure to have run.
        private static IEnumerable<(IOperation Condition, bool Truth)> Before(IBlockOperation block, IOperation child) =>
            Left(block, child).Concat(StoredThenThrown(block, child));

        /// <summary>
        /// For an if that only stores a reason: the reason and the later if of its block that leaves once there is one. Null where the
        /// if leaves itself, where a path through it stores nothing, or where the reason may be gone before it is asked for.
        /// </summary>
        public static (ILocalSymbol Reason, IConditionalOperation Stop)? LaterStop(IConditionalOperation test) =>
            test.Parent is IBlockOperation block ? Stop(block.Operations, block.Operations.IndexOf(test)) : null;

        // if (bad) reasons.Add(...); ... if (reasons.Count > 0) return ...; the code after both runs where bad was false.
        private static IEnumerable<(IOperation Condition, bool Truth)> StoredThenThrown(IBlockOperation block, IOperation child)
        {
            // The stop has to lie before the code that is asked about.
            var statements = block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child)).ToImmutableArray();
            for (var index = 0; index < statements.Length; index++)
            {
                if (statements[index] is IConditionalOperation test && Stop(statements, index) is not null)
                {
                    yield return (test.Condition, false);
                }
            }
        }

        private static (ILocalSymbol Reason, IConditionalOperation Stop)? Stop(ImmutableArray<IOperation> statements, int index)
        {
            if (statements[index] is not IConditionalOperation { WhenFalse: null, WhenTrue: { } body } || Leaves(body) || Stored(body) is not { } reason)
            {
                return null;
            }

            foreach (var later in statements.Skip(index + 1))
            {
                if (later is IConditionalOperation stop && IsFilled(stop.Condition, reason) && Leaves(stop.WhenTrue))
                {
                    return (reason, stop);
                }

                if (Touches(later, reason))
                {
                    return null;
                }
            }

            return null;
        }

        // The local that every path through the body leaves a reason in: added to a collection, or given a text.
        private static ILocalSymbol? Stored(IOperation body)
        {
            switch (body)
            {
                case IBlockOperation block:
                    return StoredByAll(block);
                case IConditionalOperation { WhenFalse: { } other } both:
                    var first = Stored(both.WhenTrue);
                    return first is not null && SymbolEqualityComparer.Default.Equals(first, Stored(other)) ? first : null;
                case IExpressionStatementOperation statement:
                    return Stored(statement.Operation);
                case IInvocationOperation { Instance: ILocalReferenceOperation list, Arguments.Length: 1 } call when IsAdd(call.TargetMethod):
                    return list.Local;
                case ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment when IsText(assignment.Value):
                    return target.Local;
                default:
                    return null;
            }
        }

        private static ILocalSymbol? StoredByAll(IBlockOperation block)
        {
            ILocalSymbol? held = null;
            foreach (var statement in block.Operations)
            {
                if (held is null)
                {
                    held = Stored(statement);

                    // A break or a continue ahead of the store is a path without it.
                    if (held is null && Guards.SiteColumnRules.Nodes(statement).Any(static node => node is IBranchOperation))
                    {
                        return null;
                    }
                }
                else if (Touches(statement, held))
                {
                    return null;
                }
            }

            return held;
        }

        // A value that can't be null.
        private static bool IsText(IOperation value) =>
            value.ConstantValue is { HasValue: true, Value: not null }
            || value is IInterpolatedStringOperation or IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String };

        // Anything that may empty the reason or replace it: an assignment, another call on it than Add, or handing it away.
        private static bool Touches(IOperation statement, ILocalSymbol reason) =>
            Guards.SiteColumnRules.Nodes(statement).Any(node => node switch
            {
                ISimpleAssignmentOperation assignment => Is(assignment.Target, reason) && !IsText(assignment.Value),
                IAssignmentOperation assignment => Is(assignment.Target, reason),
                IInvocationOperation call => Is(call.Instance, reason) && !IsAdd(call.TargetMethod),
                IArgumentOperation argument => Is(argument.Value, reason),
                _ => false,
            });

        private static bool Is(IOperation? operation, ILocalSymbol local) => SymbolEqualityComparer.Default.Equals(KindFacts.Subject(operation), local);

        // ICollection<T>.Add, or the method that implements it.
        private static bool IsAdd(IMethodSymbol method) =>
            method.ContainingType.AllInterfaces.Add(method.ContainingType)
                .Where(static type => type.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_ICollection_T)
                .SelectMany(static type => type.GetMembers().OfType<IMethodSymbol>().Where(static member => member.ReturnsVoid && member.Parameters.Length == 1))
                .Any(member => SymbolEqualityComparer.Default.Equals(method.ContainingType.FindImplementationForInterfaceMember(member) ?? member, method)
                    && SymbolEqualityComparer.Default.Equals(method.Parameters[0].Type, member.Parameters[0].Type));

        // reasons.Count > 0, reasons.Count != 0, reason != null or reason is not null.
        private static bool IsFilled(IOperation condition, ILocalSymbol reason) =>
            condition switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThan or BinaryOperatorKind.NotEquals, LeftOperand: IPropertyReferenceOperation { Instance: ILocalReferenceOperation list } } compare =>
                    SymbolEqualityComparer.Default.Equals(list.Local, reason) && Analysis.ConstantReads.IsZero(compare.RightOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals, LeftOperand: var left, RightOperand.ConstantValue: { HasValue: true, Value: null } } =>
                    SymbolEqualityComparer.Default.Equals(KindFacts.Subject(left), reason),
                IIsPatternOperation { Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } } test =>
                    SymbolEqualityComparer.Default.Equals(KindFacts.Subject(test.Value), reason),
                _ => false,
            };

        private static IEnumerable<(IOperation Condition, bool Truth)> Left(IBlockOperation block, IOperation child) =>
            block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child))
                .Reverse()
                .TakeWhile(statement => statement is not ILabeledOperation)
                .OfType<IConditionalOperation>()
                .Select(statement => (statement.Condition, Then: Leaves(statement.WhenTrue), Else: Leaves(statement.WhenFalse)))
                .Where(statement => statement.Then != statement.Else)
                .Select(statement => (statement.Condition, statement.Else));

        private static bool Leaves(IOperation? branch) =>
            branch switch
            {
                IReturnOperation or IThrowOperation => true,
                IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } => true,
                IExpressionStatementOperation { Operation: IThrowOperation } => true,
                IBlockOperation block => block.Operations.Any(Leaves),
                _ => false,
            };

        /// <summary>
        /// True when nothing between <paramref name="condition"/> and <paramref name="read"/> writes the variable or moves it on: not in
        /// the text between them, and not later in a loop that runs the read again without the condition. A field that isn't
        /// read-only can also be changed by any call made in between.
        /// </summary>
        public static bool StillHolds(IOperation condition, IOperation read, ISymbol subject, KindFacts kinds)
        {
            var root = read;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            var mutable = subject is IFieldSymbol { IsReadOnly: false };
            return !Guards.SiteColumnRules.Nodes(root).Any(node =>
            {
                var writes = Changes(node, subject, kinds);
                if (!writes && !(mutable && Runs(node)))
                {
                    return false;
                }

                // A write counts from where it starts; a call only once it has finished, so that one around the read doesn't.
                var between = node.Syntax.SpanStart >= condition.Syntax.Span.End
                    && (writes ? node.Syntax.SpanStart < read.Syntax.SpanStart : node.Syntax.Span.End <= read.Syntax.SpanStart)
                    && !LeavesBefore(node, read);
                return between || (LoopsAround(read, node, condition) && !IsThrown(node));
            });
        }

        private static bool Runs(IOperation node) => node is IInvocationOperation or IObjectCreationOperation or IAwaitOperation;

        private static bool IsThrown(IOperation node)
        {
            for (var current = node; current is not null; current = current.Parent)
            {
                if (current is IThrowOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // The change is on a branch that leaves before it could reach the read.
        private static bool LeavesBefore(IOperation node, IOperation read)
        {
            for (var current = node; current.Parent is { } parent; current = parent)
            {
                if (parent is IConditionalOperation conditional && !ReferenceEquals(conditional.Condition, current)
                    && Leaves(current) && !current.Syntax.Span.Contains(read.Syntax.Span))
                {
                    return true;
                }
            }

            return IsThrown(node);
        }

        private static bool LoopsAround(IOperation read, IOperation change, IOperation condition)
        {
            for (var current = read.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation loop && loop.Syntax.Span.Contains(change.Syntax.Span) && !loop.Syntax.Span.Contains(condition.Syntax.Span))
                {
                    return true;
                }
            }

            return false;
        }

        // A wrapper only reads what it is handed, unless what it passes on advances it.
        private static bool IsOnlyReadBy(IArgumentOperation argument, KindFacts kinds) =>
            argument.Parent is IInvocationOperation call && kinds.PassedBy?.Invoke(call) is { Read.Member: var member }
            && !(member is IMethodSymbol method && kinds.Advances(method));

        private static bool Changes(IOperation node, ISymbol subject, KindFacts kinds)
        {
            var written = node switch
            {
                IAssignmentOperation assignment => assignment.Target,
                IArgumentOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref } argument when !IsOnlyReadBy(argument, kinds) => argument.Value,
                IInvocationOperation call when kinds.Advances(call.TargetMethod) => call.Instance,
                _ => null,
            };
            return written is not null && SymbolEqualityComparer.Default.Equals(KindFacts.Subject(written), subject);
        }
    }
}
