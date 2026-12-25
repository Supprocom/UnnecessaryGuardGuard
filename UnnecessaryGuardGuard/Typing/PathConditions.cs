using System.Collections.Generic;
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

        private static bool Changes(IOperation node, ISymbol subject, KindFacts kinds)
        {
            var written = node switch
            {
                IAssignmentOperation assignment => assignment.Target,
                IArgumentOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref } argument => argument.Value,
                IInvocationOperation call when kinds.Advances(call.TargetMethod) => call.Instance,
                _ => null,
            };
            return written is not null && SymbolEqualityComparer.Default.Equals(KindFacts.Subject(written), subject);
        }
    }
}
