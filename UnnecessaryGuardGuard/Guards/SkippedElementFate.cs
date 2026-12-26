using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Exclusion (i) for the drop rules D1/D2 (Overwatch ruling 18:48Z): follow the element a <c>continue</c> skips. A branch, a sibling
    /// statement of the loop body, another loop or another method that consumes it (emits it, adds it, writes it, hands it to a call
    /// as a statement, yields it) means it is not dropped. A count of it (++, +=) that is then printed, logged or thrown on is a
    /// trace; a count that is only stored is not. Otherwise it is lost.
    /// </summary>
    internal static class SkippedElementFate
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Lazy<ImmutableArray<(IForEachLoopOperation Loop, HashSet<ISymbol> CollectionRefs)>>> ConsumingForEachLoopsCache = new();
        public static ElementFate Of(Compilation compilation, IConditionalOperation conditional, IOperation exitingBranch, IReadOnlyList<IOperation> bypassedRegion)
        {
            var scope = StateWrites.ScopeOf(conditional);
            ILoopOperation? loop = null;
            for (var current = conditional.Parent; current is not null && !ReferenceEquals(current, scope); current = current.Parent)
            {
                if (current is ILoopOperation found)
                {
                    loop = found;
                    break;
                }
            }

            if (loop is null)
            {
                return ElementFate.Lost;
            }

            var element = ElementSymbols(loop);
            if (ConsumesIn(compilation, exitingBranch, element, loop))
            {
                return ElementFate.ConsumedByTheBranch;
            }

            var siblings = loop.Body.DescendantsAndSelf()
                .Where(node => !StateWrites.IsInside(node, conditional.Condition)
                    && !StateWrites.IsInside(node, exitingBranch)
                    && !bypassedRegion.Any(root => StateWrites.IsInside(node, root))
                    && !IsInsideMutuallyExclusiveExitingBranch(node, conditional, loop));
            if (siblings.Any(node => IsConsumingStatement(compilation, node, element, loop)))
            {
                return ElementFate.ConsumedBySibling;
            }

            if (loop is IForEachLoopOperation forEach && ConsumedByAnotherLoop(compilation, forEach))
            {
                return ElementFate.ConsumedByAnotherLoop;
            }

            return CountedThenTraced(compilation, exitingBranch, scope) ? ElementFate.TracedByCount : ElementFate.Lost;
        }

        // The loop's own variables, and the locals written from them.
        private static HashSet<ISymbol> ElementSymbols(ILoopOperation loop)
        {
            var result = new HashSet<ISymbol>(loop.Locals, SymbolEqualityComparer.Default);
            bool grew;
            do
            {
                grew = false;
                foreach (var node in loop.Body.DescendantsAndSelf())
                {
                    if (node is IVariableDeclaratorOperation { Initializer: { } initializer } declarator
                        && !result.Contains(declarator.Symbol)
                        && StateWrites.Referenced(initializer.Value).Any(result.Contains))
                    {
                        result.Add(declarator.Symbol);
                        grew = true;
                    }
                }
            }
            while (grew);
            return result;
        }

        private static bool ConsumesIn(Compilation compilation, IOperation root, HashSet<ISymbol> element, ILoopOperation? ownLoop = null) =>
            root.DescendantsAndSelf().Any(node => IsConsumingStatement(compilation, node, element, ownLoop));

        // A statement that hands the element on: an assignment or call used as a statement, or a yield return, that reads it. A write that
        // only counts (++, +=) with no element in its value does not, and neither does a log or a throw.
        private static bool IsInsideMutuallyExclusiveExitingBranch(IOperation node, IConditionalOperation conditional, ILoopOperation loop)
        {
            for (var current = node; current is not null && !ReferenceEquals(current, loop); current = current.Parent)
            {
                if (current.Parent is IConditionalOperation other
                    && !StateWrites.IsInside(conditional, current)
                    && ((ReferenceEquals(current, other.WhenTrue) && (GuardWalker.SkipExitOf(other.WhenTrue) is not null || ThrowExits.EndsInThrow(other.WhenTrue)))
                        || (ReferenceEquals(current, other.WhenFalse) && other.WhenFalse is not null && (GuardWalker.SkipExitOf(other.WhenFalse) is not null || ThrowExits.EndsInThrow(other.WhenFalse)))))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsConsumingStatement(Compilation compilation, IOperation node, HashSet<ISymbol> element, ILoopOperation? ownLoop = null) =>
            node switch
            {
                IReturnOperation { Kind: OperationKind.YieldReturn, ReturnedValue: { } yielded } => StateWrites.Referenced(yielded).Any(element.Contains),
                IExpressionStatementOperation { Operation: IAssignmentOperation assignment } =>
                    (!(ownLoop is not null
                        && assignment.Target is ILocalReferenceOperation { Local: var targetLocal }
                        && targetLocal.DeclaringSyntaxReferences.Any(r => ownLoop.Syntax.Span.Contains(r.Span)))
                        && StateWrites.Referenced(assignment.Value).Any(element.Contains))
                    || (assignment.Target is not ILocalReferenceOperation && StateWrites.Referenced(assignment.Target).Any(element.Contains)),
                IExpressionStatementOperation { Operation: IInvocationOperation call } =>
                    ((call.Instance is not null && StateWrites.Referenced(call.Instance).Any(element.Contains))
                        || call.Arguments.Any(argument => StateWrites.Referenced(argument.Value).Any(element.Contains)))
                    && !SiteColumnRules.IsLogging(compilation, call)
                    && !SiteColumnRules.IsDiagnosticReport(compilation, call)
                    && !SiteColumnRules.IsThrowing(compilation, call),
                _ => false,
            };

        private static HashSet<ISymbol> CollectionRoots(IOperation collection, bool includeLocals = false) =>
            new(StateWrites.Referenced(collection).Where(symbol => symbol is IFieldSymbol or IPropertySymbol or IParameterSymbol || (includeLocals && symbol is ILocalSymbol)), SymbolEqualityComparer.Default);

        internal static bool ConsumedByAnotherLoop(Compilation compilation, IForEachLoopOperation own)
        {
            var sameScopeCollection = CollectionRoots(own.Collection, includeLocals: true);
            if (sameScopeCollection.Count == 0)
            {
                return false;
            }

            var scope = StateWrites.ScopeOf(own);
            var ownElementType = own.Locals.FirstOrDefault()?.Type;
            if (scope.DescendantsAndSelf().OfType<IForEachLoopOperation>().Any(other =>
                    !ReferenceEquals(other, own)
                    && !StateWrites.IsInside(other, own)
                    && !StateWrites.IsInside(own, other)
                    && SymbolEqualityComparer.Default.Equals(ownElementType, other.Locals.FirstOrDefault()?.Type)
                    && !IsConditionallyGuardedRelativeTo(other, own, scope)
                    && CollectionRoots(other.Collection, includeLocals: true).SetEquals(sameScopeCollection)
                    && ConsumesIn(compilation, other.Body, ElementSymbols(other))))
            {
                return true;
            }

            var collection = CollectionRoots(own.Collection);

            var members = collection.Where(symbol => symbol is IFieldSymbol or IPropertySymbol).ToList();
            if (members.Count == 0)
            {
                return false;
            }

            var candidates = ConsumingForEachLoopsCache.GetValue(
                compilation,
                static comp => new System.Lazy<ImmutableArray<(IForEachLoopOperation Loop, HashSet<ISymbol> CollectionRefs)>>(() => ComputeConsumingForEachLoops(comp))).Value;

            foreach (var (other, refs) in candidates)
            {
                if (!(other.Syntax.SyntaxTree == scope.Syntax.SyntaxTree && scope.Syntax.Span.Contains(other.Syntax.Span))
                    && members.All(refs.Contains))
                {
                    return true;
                }
            }

            return false;
        }

        private static ImmutableArray<(IForEachLoopOperation Loop, HashSet<ISymbol> CollectionRefs)> ComputeConsumingForEachLoops(Compilation comp) =>
            ProgramIndex.InParallel(ProgramIndex.Of(comp).Trees, nodes => ConsumingForEachLoopsOf(comp, nodes))
                .SelectMany(found => found)
                .ToImmutableArray();

        private static List<(IForEachLoopOperation Loop, HashSet<ISymbol> CollectionRefs)> ConsumingForEachLoopsOf(Compilation comp, ProgramIndex.TreeNodes nodes)
        {
            var found = new List<(IForEachLoopOperation Loop, HashSet<ISymbol> CollectionRefs)>();
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(comp, nodes.Tree);
            foreach (var syntax in nodes.ForEachLoops)
            {
                if (model.GetOperation(syntax) is IForEachLoopOperation other)
                {
                    var refs = new HashSet<ISymbol>(StateWrites.Referenced(other.Collection), SymbolEqualityComparer.Default);
                    if (refs.Any(s => s is IFieldSymbol or IPropertySymbol)
                        && ConsumesIn(comp, other.Body, ElementSymbols(other)))
                    {
                        found.Add((other, refs));
                    }
                }
            }

            return found;
        }

        internal static bool IsConditionallyGuardedRelativeTo(IOperation candidate, IOperation own, IOperation scope)
        {
            for (var current = candidate.Parent; current is not null && !ReferenceEquals(current, scope); current = current.Parent)
            {
                if (current is IConditionalOperation cond && !StateWrites.IsInside(own, cond))
                {
                    return true;
                }
            }

            return false;
        }

        // The skip path counts (++, +=) or stores into state outside the branch, and that state is then printed, logged, thrown on or passed to one.
        private static bool CountedThenTraced(Compilation compilation, IOperation exitingBranch, IOperation scope)
        {
            var counted = StateWrites.Of(exitingBranch, null)
                .Where(write => !(write.Symbol is ILocalSymbol && write.Symbol.DeclaringSyntaxReferences.Any(reference => exitingBranch.Syntax.Span.Contains(reference.Span))))
                .Where(write => !(write.Symbol is ILocalSymbol local && SiteColumnRules.IsCount(compilation, write.Node) && !RecordedCounter.Holds(compilation, write.Node, local)))
                .Select(write => write.Symbol)
                .ToList();
            if (counted.Count == 0)
            {
                return false;
            }

            foreach (var node in scope.DescendantsAndSelf())
            {
                if (StateWrites.IsInside(node, exitingBranch))
                {
                    continue;
                }

                var reads = node switch
                {
                    IConditionalOperation other when ThrowsOrTraces(compilation, other.WhenTrue) || (other.WhenFalse is not null && ThrowsOrTraces(compilation, other.WhenFalse)) => StateWrites.Referenced(other.Condition),
                    IInvocationOperation call when SiteColumnRules.IsLogging(compilation, call) || SiteColumnRules.IsDiagnosticReport(compilation, call) || SiteColumnRules.IsThrowing(compilation, call) => call.Arguments.SelectMany(argument => StateWrites.Referenced(argument.Value)),
                    IThrowOperation thrown => StateWrites.Referenced(thrown),
                    _ => Enumerable.Empty<ISymbol>(),
                };
                if (reads.Any(symbol => counted.Contains(symbol, SymbolEqualityComparer.Default)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ThrowsOrTraces(Compilation compilation, IOperation branch) =>
            ThrowExits.EndsInThrow(branch)
            || !string.Equals(SiteColumnRules.TraceOf(compilation, GuardKind.Skip, ImmutableArray.Create(branch), null, branchIsValue: false), "none", System.StringComparison.Ordinal);
    }
}
