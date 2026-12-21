using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Exclusion (iv) of the skip rule, "the branch is traced": the branch throws, logs, prints or reports a non-Hidden diagnostic
    /// (or does so behind a switch from the code base's own configuration), or a trace sits on the path: a log just before the if, a
    /// throwing or logging fall-through, a status the method then throws on or prints, a loop that throws when it is exhausted.
    /// Reuses the trace rules of <see cref="SiteColumnRules"/> (IsLogging, IsDiagnosticReport, IsThrowing, TraceOf).
    /// </summary>
    internal static class TracedExit
    {
        public static TracedBy Find(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion)
        {
            if (!string.Equals(SiteColumnRules.TraceOf(compilation, GuardKind.Skip, ImmutableArray.Create(exitingBranch), null, branchIsValue: false), "none", System.StringComparison.Ordinal))
            {
                return TracedBy.TheBranch;
            }

            var scope = StateWrites.ScopeOf(conditional);
            if (LoggedBefore(compilation, conditional, scope))
            {
                return TracedBy.LoggedBefore;
            }

            var exit = GuardWalker.SkipExitOf(exitingBranch);
            if (exit == GuardWalker.SkipExit.Return && bypassedRegion.Any(root => IsThrowStatement(compilation, root)))
            {
                return TracedBy.FallThroughTraces;
            }

            if (StatusTraced(compilation, conditional, bypassedRegion, scope))
            {
                return TracedBy.StatusTraced;
            }

            return exit is GuardWalker.SkipExit.Continue or GuardWalker.SkipExit.Break && ExhaustionTraced(compilation, conditional, scope)
                ? TracedBy.ExhaustionTraced
                : TracedBy.None;
        }

        // A statement that on its own throws, or calls a helper UGG can read that throws on some path: the fall-through of a fast path validates or throws.
        private static bool IsThrowStatement(Compilation compilation, IOperation statement)
        {
            var node = statement is IExpressionStatementOperation expression ? expression.Operation : statement;
            if (node is ISimpleAssignmentOperation { Target: IDiscardOperation, Value: { } discarded })
            {
                node = discarded;
            }

            return node is IThrowOperation
                || (node is IInvocationOperation call && (SiteColumnRules.IsThrowing(compilation, call) || MayThrowOnSomePath(compilation, call)));
        }

        // The call reaches a helper UGG can read whose body has a throw (or a call that always throws): it throws on some path, whatever it returns on the others.
        private static bool MayThrowOnSomePath(Compilation compilation, IInvocationOperation call) =>
            SiteColumnRules.CanInspectHelperBody(compilation, call.TargetMethod, out var body)
            && body is not null
            && SiteColumnRules.Nodes(body).Any(node => SiteColumnRules.IsThrowing(compilation, node));

        // A statement that on its own throws, logs or reports.
        private static bool IsTraceStatement(Compilation compilation, IOperation statement)
        {
            var node = statement is IExpressionStatementOperation expression ? expression.Operation : statement;
            if (node is ISimpleAssignmentOperation { Target: IDiscardOperation, Value: { } discarded })
            {
                node = discarded;
            }

            return node is IThrowOperation
                || (node is IInvocationOperation call
                    && (SiteColumnRules.IsThrowing(compilation, call) || SiteColumnRules.IsLogging(compilation, call, 0) || SiteColumnRules.IsDiagnosticReport(compilation, call)));
        }

        private static bool LoggedBefore(Compilation compilation, IConditionalOperation conditional, IOperation scope)
        {
            var current = (IOperation)conditional;
            while (current.Parent is { } parent && !ReferenceEquals(current, scope))
            {
                if (parent is IBlockOperation block)
                {
                    var index = block.Operations.IndexOf(current);
                    for (var i = 0; i < index; i++)
                    {
                        var node = block.Operations[i] is IExpressionStatementOperation expression ? expression.Operation : null;
                        // UGG override: UGG1003
                        // Why: node is null for a statement that is not an expression statement and an invocation for one that is, so the type test is covered where there is no expression and needed where there is: removing it leaves `call` unbound.
                        if (node is IInvocationOperation call && (SiteColumnRules.IsLogging(compilation, call, 0) || SiteColumnRules.IsDiagnosticReport(compilation, call)))
                        {
                            return true;
                        }
                    }
                }

                current = parent;
            }

            return false;
        }

        // A symbol the bypassed code moves, read afterwards (outside the region) where a throw, a log or a report is guarded by it or takes it.
        private static bool StatusTraced(Compilation compilation, IConditionalOperation conditional, IReadOnlyList<IOperation> region, IOperation scope)
        {
            var moved = region.SelectMany(root => StateWrites.Of(root, null)).Select(write => write.Symbol).ToList();
            if (moved.Count == 0)
            {
                return false;
            }

            foreach (var node in scope.DescendantsAndSelf())
            {
                if (region.Any(root => StateWrites.IsInside(node, root)) || StateWrites.IsInside(node, conditional))
                {
                    continue;
                }

                var reads = node switch
                {
                    IConditionalOperation other when ThrowsOrTraces(compilation, other.WhenTrue) || (other.WhenFalse is not null && ThrowsOrTraces(compilation, other.WhenFalse)) => StateWrites.Referenced(other.Condition),
                    IInvocationOperation call when SiteColumnRules.IsLogging(compilation, call, 0) || SiteColumnRules.IsDiagnosticReport(compilation, call) || SiteColumnRules.IsThrowing(compilation, call) => call.Arguments.SelectMany(argument => StateWrites.Referenced(argument.Value)),
                    IThrowOperation thrown => StateWrites.Referenced(thrown),
                    _ => Enumerable.Empty<ISymbol>(),
                };
                if (reads.Any(symbol => moved.Contains(symbol, SymbolEqualityComparer.Default)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ThrowsOrTraces(Compilation compilation, IOperation branch) =>
            ThrowExits.EndsInThrow(branch)
            || !string.Equals(SiteColumnRules.TraceOf(compilation, GuardKind.Skip, ImmutableArray.Create(branch), null, branchIsValue: false), "none", System.StringComparison.Ordinal);

        // The statement right after the enclosing loop throws, logs or reports: the loop only completes when nothing was found.
        private static bool ExhaustionTraced(Compilation compilation, IConditionalOperation conditional, IOperation scope)
        {
            var loop = (IOperation?)null;
            for (var current = conditional.Parent; current is not null && !ReferenceEquals(current, scope); current = current.Parent)
            {
                if (current is ILoopOperation)
                {
                    loop = current;
                    break;
                }
            }

            if (loop?.Parent is not IBlockOperation block)
            {
                return false;
            }

            var index = block.Operations.IndexOf(loop);
            // UGG override: UGG7001
            // Why: the source of the 1 is the position arithmetic of a statement list: the statement after the loop is the next element of the same list, so the 1 is the distance to the next element.
            return index >= 0 && index + 1 < block.Operations.Length && IsTraceStatement(compilation, block.Operations[index + 1]);
        }
    }
}
