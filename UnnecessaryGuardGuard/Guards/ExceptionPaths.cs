using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether some path from the start of a catch handler leaves it, by a return, a jump or its end, with the exception neither thrown,
    /// stored, returned, passed on nor recorded. A record counts where every path runs it: an arm of an <c>if</c> or a <c>switch</c> counts
    /// for that path only, a loop may not run, and a lambda or a local function that is only declared runs nothing.
    /// </summary>
    internal static class ExceptionPaths
    {
        /// <summary>True when such a path exists. <paramref name="traces"/> is the trace test of one statement or condition.</summary>
        public static bool Loses(ICatchClauseOperation clause, Func<IOperation, bool> traces)
        {
            var walk = new Walk(clause, traces);
            if (clause.Filter is { } filter && walk.Records(filter))
            {
                return false;
            }

            var (falls, leaves) = walk.Sequence(clause.Handler.Operations);
            return falls || leaves;
        }

        // Falls: a path without a record goes on past the statement. Leaves: one goes out of the handler from inside it.
        private sealed class Walk
        {
            private readonly ICatchClauseOperation _clause;
            private readonly Func<IOperation, bool> _traces;

            public Walk(ICatchClauseOperation clause, Func<IOperation, bool> traces)
            {
                _clause = clause;
                _traces = traces;
            }

            public (bool Falls, bool Leaves) Sequence(IEnumerable<IOperation> statements)
            {
                var (falls, leaves) = (true, false);
                foreach (var statement in statements)
                {
                    if (!falls)
                    {
                        break;
                    }

                    var next = Statement(statement);
                    falls = next.Falls;
                    leaves |= next.Leaves;
                }

                return (falls, leaves);
            }

            public bool Records(IOperation operation) =>
                _traces(operation)
                || operation.DescendantsAndSelf().Any(node =>
                    node is ILocalReferenceOperation read && _clause.Locals.Contains(read.Local, SymbolEqualityComparer.Default) && IsHandedOn(read));

            private (bool Falls, bool Leaves) Statement(IOperation statement)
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
                            var second = choice.WhenFalse is { } otherwise ? Statement(otherwise) : (Falls: true, Leaves: false);
                            return (first.Falls || second.Falls, first.Leaves || second.Leaves);
                        }

                    case ISwitchOperation dispatch:
                        {
                            if (Records(dispatch.Value))
                            {
                                return (false, false);
                            }

                            var sections = dispatch.Cases.Select(section => Sequence(section.Body)).ToList();
                            var total = dispatch.Cases.Any(section => section.Clauses.Any(label => label is IDefaultCaseClauseOperation));
                            return (!total || sections.Any(section => section.Falls), sections.Any(section => section.Leaves));
                        }

                    case ILoopOperation loop:
                        return (true, Statement(loop.Body).Leaves);
                    case IUsingOperation scope:
                        return Statement(scope.Body);
                    case ILockOperation held:
                        return Statement(held.Body);
                    case ITryOperation attempt:
                        {
                            var parts = attempt.Catches.Select(handler => Statement(handler.Handler)).Append(Statement(attempt.Body)).ToList();
                            var last = attempt.Finally is { } final ? Statement(final) : (Falls: true, Leaves: false);
                            return last.Falls
                                ? (parts.Any(part => part.Falls), last.Leaves || parts.Any(part => part.Leaves))
                                : (false, last.Leaves);
                        }

                    case IReturnOperation { Kind: OperationKind.Return }:
                        return (false, !Records(statement));
                    case IThrowOperation or IExpressionStatementOperation { Operation: IThrowOperation }:
                        return (false, false);
                    // A break or continue of a loop or switch inside the handler stays in it.
                    case IBranchOperation jump:
                        return StaysInside(jump) ? (true, false) : (false, true);
                    default:
                        return (!Records(statement), false);
                }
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
