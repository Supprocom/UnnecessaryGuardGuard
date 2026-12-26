using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// UGG1001, UGG1002 and UGG1003 (spec section 3): a part of a guard's fire condition that never fires, or is
    /// covered by a later check. The facts come from the engine, built only for member bodies that hold guards. Exempt
    /// guards are proven too. A body whose iteration did not converge, a guard that runs out of budget and a guard whose
    /// shape is not understood give no finding.
    /// </summary>
    internal sealed partial class ClassOneArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            state.EnsureOperationBlocksRegistered(context);

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            var reported = new List<Location>();
            ReportGuards(context, state, diagnostic =>
            {
                reported.Add(diagnostic.Location);
                context.ReportDiagnostic(diagnostic);
            });
            ReportNullForms(context, state, reported);
        }

        // The findings of the guards. The removals they commit are what the null forms are then judged with.
        private static void ReportGuards(CompilationAnalysisContext context, UggCompilationState state, System.Action<Diagnostic> report)
        {
            List<CandidateBlock> ordered = BuildOrderedCandidates(state, context.CancellationToken);
            if (ordered.Count == 0)
            {
                return;
            }

            if (!ordered.Any(static candidate => candidate.HasRemovable))
            {
                EmitUnfiltered(ordered, state, report, context.CancellationToken);
                return;
            }

            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock = ResolveCommittedRemovals(ordered, state, context.CancellationToken);
            Dictionary<SyntaxTree, ImmutableArray<TextSpan>>? fullCommitted = BuildMapExcluding(committedByBlock, excludedBlock: null);
            state.SetRemovedClassOneConditions(fullCommitted);
            EmitWithCommittedRemovals(ordered, committedByBlock, fullCommitted, state, report, context.CancellationToken);
        }

        private readonly record struct RawCandidate(
            IOperation Block,
            IMethodSymbol Owner,
            ImmutableArray<GuardSite> Guards,
            ImmutableHashSet<GuardSite> NonPrimary);

        private static List<CandidateBlock> BuildOrderedCandidates(UggCompilationState state, CancellationToken cancellationToken)
        {
            IReadOnlyList<RecordedOperationBlockBatch> batches = state.GetOrderedOperationBlockBatches();
            if (batches.Count == 0)
            {
                return new List<CandidateBlock>();
            }

            var rawList = CollectRawCandidates(batches, state);
            if (rawList.Count == 0)
            {
                return new List<CandidateBlock>();
            }

            var evaluated = new CandidateBlock?[rawList.Count];
            ForEachIndex(
                rawList.Count,
                index => rawList[index].Block.Syntax.SyntaxTree,
                state,
                index =>
                {
                    RawCandidate raw = rawList[index];
                    ProbeResult probe;
                    Footprint reads;
                    using (Footprint.Record(out reads))
                    {
                        probe = EvaluateGuards(raw.Block, raw.Owner, raw.Guards, raw.NonPrimary, state, state.Facts, includeInfoRoutes: true);
                    }

                    if (probe.HasAnyCandidate)
                    {
                        var candidate = new CandidateBlock(raw.Block, raw.Owner, raw.Guards, raw.NonPrimary, probe.RemovedSpans, probe.RemovedSpans.Length > 0);
                        candidate.Probes.Add((probe, reads));
                        evaluated[index] = candidate;
                    }
                },
                cancellationToken);
            return evaluated.OfType<CandidateBlock>().ToList();
        }

        private static List<RawCandidate> CollectRawCandidates(IReadOnlyList<RecordedOperationBlockBatch> batches, UggCompilationState state)
        {
            var raw = new List<RawCandidate>();
            for (int i = 0; i < batches.Count; i++)
            {
                RecordedOperationBlockBatch batch = batches[i];
                if (batch.OwningSymbol is IMethodSymbol owner)
                {
                    using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
                    using var dials = state.Dials.Enter();
                    AddBatchRawCandidates(batch.OperationBlocks, owner, state, raw);
                }
            }

            return raw
                .OrderBy(static item => item.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(static item => item.Block.Syntax.SpanStart)
                .ThenBy(static item => item.Block.Syntax.Span.Length)
                .ToList();
        }

        private static void AddBatchRawCandidates(
            ImmutableArray<IOperation> operationBlocks,
            IMethodSymbol owner,
            UggCompilationState state,
            List<RawCandidate> raw)
        {
            for (int j = 0; j < operationBlocks.Length; j++)
            {
                IOperation block = operationBlocks[j];
                if (state.IsAnalyzed(block.Syntax.SyntaxTree) && block.SemanticModel is { } model)
                {
                    ImmutableArray<GuardSite> guards = AllCandidatesOf(block, owner, state.FindAll(block, model, owner), out ImmutableHashSet<GuardSite> nonPrimary, state.Compilation);
                    if (!guards.IsEmpty)
                    {
                        raw.Add(new RawCandidate(block, owner, guards, nonPrimary));
                    }
                }
            }
        }

        private static void EmitUnfiltered(
            List<CandidateBlock> ordered,
            UggCompilationState state,
            System.Action<Diagnostic> report,
            CancellationToken cancellationToken) =>
            ReportInOrder(ordered, state, report, static _ => null, cancellationToken);

        private static void EmitWithCommittedRemovals(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            Dictionary<SyntaxTree, ImmutableArray<TextSpan>>? fullCommitted,
            UggCompilationState state,
            System.Action<Diagnostic> report,
            CancellationToken cancellationToken) =>
            ReportInOrder(
                ordered,
                state,
                report,
                candidate => committedByBlock[candidate.Block].IsEmpty ? fullCommitted : BuildMapExcluding(committedByBlock, candidate.Block),
                cancellationToken);

        // The blocks are evaluated in parallel and their findings reported in the order of the blocks.
        private static void ReportInOrder(
            List<CandidateBlock> ordered,
            UggCompilationState state,
            System.Action<Diagnostic> report,
            System.Func<CandidateBlock, Dictionary<SyntaxTree, ImmutableArray<TextSpan>>?> removedFor,
            CancellationToken cancellationToken)
        {
            var found = new ProbeResult[ordered.Count];
            ForEachCandidate(
                ordered,
                state,
                index => found[index] = Probe(ordered[index], removedFor(ordered[index]), state, includeInfoRoutes: true),
                cancellationToken);
            foreach (System.Action<System.Action<Diagnostic>> effect in found.SelectMany(static result => result.Effects))
            {
                effect(report);
            }
        }

        // One task per block, each under the block's limits and dials. A failure is rethrown as it was thrown.
        private static void ForEachCandidate(
            List<CandidateBlock> ordered,
            UggCompilationState state,
            System.Action<int> work,
            CancellationToken cancellationToken) =>
            ForEachIndex(ordered.Count, index => ordered[index].Block.Syntax.SyntaxTree, state, work, cancellationToken);

        private static void ForEachIndex(
            int count,
            System.Func<int, SyntaxTree> treeOf,
            UggCompilationState state,
            System.Action<int> work,
            CancellationToken cancellationToken)
        {
            var stack = DeepStack.SizeFor(state.Compilation);
            try
            {
                _ = Parallel.ForEach(
                    Partitioner.Create(Enumerable.Range(0, count), EnumerablePartitionerOptions.NoBuffering),
                    new ParallelOptions { CancellationToken = cancellationToken },
                    index => DeepStack.Run(stack, () =>
                    {
                        using var limitScope = AnalysisLimits.Enter(state.LimitsFor(treeOf(index)));
                        using var dialScope = state.Dials.Enter();
                        work(index);
                    }));
            }
            catch (System.AggregateException failures)
            {
                ExceptionDispatchInfo.Capture(failures.Flatten().InnerExceptions[0]).Throw();
            }
        }

        private static Dictionary<IOperation, ImmutableArray<TextSpan>> ResolveCommittedRemovals(
            List<CandidateBlock> ordered,
            UggCompilationState state,
            CancellationToken cancellationToken)
        {
            Dictionary<IOperation, ImmutableArray<TextSpan>> tentativeByBlock = ordered.ToDictionary(
                static candidate => candidate.Block,
                static candidate => candidate.TentativeRemoved);
            Dictionary<SyntaxTree, ImmutableArray<TextSpan>>? fullTentative = BuildMapExcluding(tentativeByBlock, excludedBlock: null);
            var resolved = new ImmutableArray<TextSpan>[ordered.Count];
            ForEachCandidate(
                ordered,
                state,
                index => resolved[index] = ordered[index].HasRemovable
                    ? Probe(
                        ordered[index],
                        tentativeByBlock[ordered[index].Block].IsEmpty ? fullTentative : BuildMapExcluding(tentativeByBlock, ordered[index].Block),
                        state,
                        includeInfoRoutes: false).RemovedSpans
                    : ImmutableArray<TextSpan>.Empty,
                cancellationToken);
            var committedByBlock = new Dictionary<IOperation, ImmutableArray<TextSpan>>();
            for (int index = 0; index < ordered.Count; index++)
            {
                committedByBlock[ordered[index].Block] = resolved[index];
            }

            CommitCycleBreakers(ordered, committedByBlock, state);
            return committedByBlock;
        }

        private static void CommitCycleBreakers(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            UggCompilationState state)
        {
            List<CandidateBlock> contested = ordered
                .Where(candidate => candidate.HasRemovable && committedByBlock[candidate.Block].Length != candidate.TentativeRemoved.Length)
                .ToList();
            if (contested.Count == 0)
            {
                return;
            }

            foreach (CandidateBlock candidate in OrderCycleBreakersCallerFirst(contested, state))
            {
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                ProbeResult current = Probe(candidate, BuildMapExcluding(committedByBlock, candidate.Block), state, includeInfoRoutes: false);
                if (!SameSpans(current.RemovedSpans, committedByBlock[candidate.Block]))
                {
                    ImmutableArray<TextSpan> previous = committedByBlock[candidate.Block];
                    committedByBlock[candidate.Block] = current.RemovedSpans;
                    if (!AllCommittedHold(ordered, committedByBlock, candidate.Block, state))
                    {
                        committedByBlock[candidate.Block] = previous;
                    }
                }
            }
        }

        // Callers first: the first block none of the others left calls without being called back; the first one left when every
        // block is called so. Which block blocks which is asked once per pair.
        private static List<CandidateBlock> OrderCycleBreakersCallerFirst(List<CandidateBlock> ordered, UggCompilationState state)
        {
            int[] callers = new int[ordered.Count];
            var calls = new List<int>[ordered.Count];
            for (int i = 0; i < ordered.Count; i++)
            {
                calls[i] = new List<int>();
                IMethodSymbol caller = ordered[i].Owner;
                for (int j = 0; j < ordered.Count; j++)
                {
                    IMethodSymbol callee = ordered[j].Owner;
                    if (!SymbolEqualityComparer.Default.Equals(caller.OriginalDefinition, callee.OriginalDefinition)
                        && state.Facts.CallsDirectly(caller, callee)
                        && !state.Facts.CallsDirectly(callee, caller))
                    {
                        calls[i].Add(j);
                        callers[j]++;
                    }
                }
            }

            var remaining = Enumerable.Range(0, ordered.Count).ToList();
            var result = new List<CandidateBlock>(ordered.Count);
            while (remaining.Count > 0)
            {
                int pick = remaining.FindIndex(i => callers[i] == 0);
                int chosen = remaining[pick < 0 ? 0 : pick];
                result.Add(ordered[chosen]);
                remaining.Remove(chosen);
                foreach (int callee in calls[chosen])
                {
                    callers[callee]--;
                }
            }

            return result;
        }


        private static ImmutableArray<GuardSite> AllCandidatesOf(
            IOperation block,
            IMethodSymbol owner,
            GuardFindings found,
            out ImmutableHashSet<GuardSite> nonPrimary, Compilation compilation)
        {
            var extraSet = ImmutableHashSet.CreateBuilder<GuardSite>();
            var seenNodes = new HashSet<SyntaxNode>();
            var list = new List<GuardSite>(found.Guards.Length);
            foreach (GuardSite primary in found.Guards)
            {
                seenNodes.Add(primary.Node);
                list.Add(primary);
            }

            AddNonPrimarySites(found, seenNodes, list, extraSet);
            AddTwoPropertyClamps(block, owner, seenNodes, list, extraSet, compilation);
            nonPrimary = extraSet.ToImmutable();
            return list
                .OrderBy(static g => g.Node.SpanStart)
                .ThenBy(static g => g.Node.Span.Length)
                .ToImmutableArray();
        }

        private static void AddNonPrimarySites(
            GuardFindings found,
            HashSet<SyntaxNode> seenNodes,
            List<GuardSite> list,
            ImmutableHashSet<GuardSite>.Builder extraSet)
        {
            if (!found.NarrowingOnly.IsDefaultOrEmpty)
            {
                foreach (GuardSite site in found.NarrowingOnly)
                {
                    if ((site.Node is IfStatementSyntax || site.Kind == GuardKind.Clamp) && seenNodes.Add(site.Node))
                    {
                        extraSet.Add(site);
                        list.Add(site);
                    }
                }
            }

            foreach (DropSite drop in found.Drops)
            {
                if (drop.Node is IfStatementSyntax && seenNodes.Add(drop.Node))
                {
                    var converted = new GuardSite(
                        drop.Node,
                        drop.Operation,
                        drop.Location,
                        drop.ConditionText,
                        GuardKind.Skip,
                        drop.ConditionParts,
                        firesWhenConditionFalse: false,
                        exceptionType: null,
                        drop.ContainingSymbol,
                        drop.InsideBoundary,
                        exempt: true,
                        drop.Columns);
                    extraSet.Add(converted);
                    list.Add(converted);
                }
            }
        }

        private static void AddTwoPropertyClamps(
            IOperation block,
            IMethodSymbol owner,
            HashSet<SyntaxNode> seenNodes,
            List<GuardSite> list,
            ImmutableHashSet<GuardSite>.Builder extraSet, Compilation compilation)
        {
            foreach (IInvocationOperation inv in block.DescendantsAndSelf().OfType<IInvocationOperation>())
            {
                if (FactCalls.IsMathMember(inv.TargetMethod, "Min", "Max")
                    && inv.Arguments.All(argument => !argument.Value.ConstantValue.HasValue && IsSourcePropertyRead(argument.Value, compilation))
                    && seenNodes.Add(inv.Syntax))
                {
                    var clampSite = new GuardSite(
                        inv.Syntax,
                        inv,
                        inv.Syntax.GetLocation(),
                        inv.Syntax.ToString(),
                        GuardKind.Clamp,
                        ImmutableArray.Create<IOperation>(inv),
                        firesWhenConditionFalse: false,
                        exceptionType: null,
                        owner,
                        insideBoundary: false,
                        exempt: true,
                        new SiteColumns(SiteColumns.NotApplicable, "none", "computed"));
                    extraSet.Add(clampSite);
                    list.Add(clampSite);
                }
            }
        }

        private static bool IsSourcePropertyRead(IOperation expr, Compilation compilation) =>
            FactContext.Unwrap(expr) is IPropertyReferenceOperation { Property: { IsStatic: false, IsIndexer: false } prop }
            && prop.ContainingType is { } containing
            && Facts.Engine.WellKnown.HasSourceLocation(containing, compilation);

        private static bool AllCommittedHold(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            IOperation changedBlock,
            UggCompilationState state)
        {
            foreach (CandidateBlock earlier in ordered)
            {
                if (!ReferenceEquals(earlier.Block, changedBlock) && !committedByBlock[earlier.Block].IsEmpty)
                {
                    ImmutableArray<TextSpan> expected = committedByBlock[earlier.Block];
                    using var limitScope = AnalysisLimits.Enter(state.LimitsFor(earlier.Block.Syntax.SyntaxTree));
                    using var dialScope = state.Dials.Enter();
                    ProbeResult actual = Probe(earlier, BuildMapExcluding(committedByBlock, earlier.Block), state, includeInfoRoutes: false);
                    if (!ContainsAll(actual.RemovedSpans, expected))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // What the block's guards give with these checks removed. The answer of an earlier evaluation stands when everything it read
        // has the same removed checks here.
        private static ProbeResult Probe(
            CandidateBlock candidate,
            Dictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree,
            UggCompilationState state,
            bool includeInfoRoutes)
        {
            foreach ((ProbeResult known, Footprint holds) in candidate.Probes)
            {
                if ((!includeInfoRoutes || known.IncludesInfoRoutes)
                    && known.ReportsAs(removedByTree is not { Count: > 0 })
                    && holds.Holds(removedByTree))
                {
                    return known;
                }
            }

            ProbeResult result;
            Footprint reads;
            using (Footprint.Record(out reads))
            {
                result = EvaluateGuards(candidate.Block, candidate.Owner, candidate.Guards, candidate.NonPrimary, state, state.FactsWithRemoved(removedByTree), includeInfoRoutes);
            }

            candidate.Probes.Add((result, reads));
            return result;
        }

        private static bool SameSpans(ImmutableArray<TextSpan> first, ImmutableArray<TextSpan> second) =>
            first.Length == second.Length && first.SequenceEqual(second);

        private static bool ContainsAll(ImmutableArray<TextSpan> actual, ImmutableArray<TextSpan> expected) =>
            expected.All(span => actual.Contains(span));

        private static Dictionary<SyntaxTree, ImmutableArray<TextSpan>>? BuildMapExcluding(
            Dictionary<IOperation, ImmutableArray<TextSpan>> byBlock,
            IOperation? excludedBlock)
        {
            Dictionary<SyntaxTree, ImmutableArray<TextSpan>.Builder>? builders = null;
            foreach (KeyValuePair<IOperation, ImmutableArray<TextSpan>> entry in byBlock)
            {
                if (ReferenceEquals(entry.Key, excludedBlock) || entry.Value.IsEmpty)
                {
                    continue;
                }

                builders ??= new Dictionary<SyntaxTree, ImmutableArray<TextSpan>.Builder>();
                SyntaxTree tree = entry.Key.Syntax.SyntaxTree;
                if (!builders.TryGetValue(tree, out ImmutableArray<TextSpan>.Builder? builder))
                {
                    builder = ImmutableArray.CreateBuilder<TextSpan>();
                    builders[tree] = builder;
                }

                builder.AddRange(entry.Value);
            }

            return builders?.ToDictionary(static pair => pair.Key, static pair => pair.Value.ToImmutable());
        }

        private readonly record struct AnalyzableGuard(GuardSite Site, ImmutableArray<FirePart> Parts, IOperation Function);

        private static List<AnalyzableGuard> CollectAnalyzableGuards(ImmutableArray<GuardSite> guards, IOperation top)
        {
            var analyzable = new List<AnalyzableGuard>(guards.Length);
            foreach (GuardSite guard in guards)
            {
                if (CanAnalyzeGuard(guard, out ImmutableArray<FirePart> parts))
                {
                    analyzable.Add(new AnalyzableGuard(guard, parts, EnclosingFunction(guard.Operation) ?? top));
                }
            }

            return analyzable;
        }

        private static ProbeResult EvaluateGuards(
            IOperation block,
            IMethodSymbol owner,
            ImmutableArray<GuardSite> guards,
            ImmutableHashSet<GuardSite> nonPrimary,
            UggCompilationState state,
            CompilationFacts factsView,
            bool includeInfoRoutes)
        {
            IOperation top = block;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            List<AnalyzableGuard> analyzable = CollectAnalyzableGuards(guards, top);
            if (analyzable.Count == 0)
            {
                return new ProbeResult(false, ImmutableArray<TextSpan>.Empty, ImmutableArray<System.Action<System.Action<Diagnostic>>>.Empty, false, ReferenceEquals(factsView, state.Facts), IncludesInfoRoutes: true);
            }

            var context = new BlockEvalContext(
                owner,
                state,
                factsView,
                StatementGuardsOf(guards),
                nonPrimary,
                AskedOperationsByFunction(analyzable, exclude: null),
                AskedOperationsByFunction(analyzable, exclude: nonPrimary),
                includeInfoRoutes);

            Dictionary<GuardSite, (ImmutableArray<ClassOneFinding> Findings, Footprint Reads)>? initialResults = null;
            // UGG override: UGG7001
            // Why: the source of the 2 is what an order is: it is between two things, so there is none to settle among fewer than two guards.
            Dictionary<IOperation, List<TextSpan>>? precommitted = analyzable.Count >= 2
                ? ResolveMutualGuardOrderIfNeeded(analyzable, context, out initialResults)
                : null;
            foreach (AnalyzableGuard item in analyzable)
            {
                if (precommitted is not null)
                {
                    SetRemovedExcludingSelf(context.Removed, precommitted, item.Function, RemovedConditionSpan(item.Site));
                }

                EvaluateOneGuard(item.Site, item.Parts, item.Function, context, initialResults, keepPrecommitted: precommitted is not null);
            }

            return new ProbeResult(
                context.HasAnyCandidate,
                context.AllRemoved.ToImmutable(),
                context.Effects.ToImmutableArray(),
                context.NamesRoutes,
                ReferenceEquals(factsView, state.Facts),
                !context.SkippedInfoRoutes);
        }

        private static ImmutableArray<ClassOneFinding> AnalyzePartsWithFootprint(
            MethodFacts facts,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            BlockEvalContext context,
            out Footprint proofReads)
        {
            bool isNonPrimary = context.NonPrimary.Contains(guard);
            using (Footprint.Record(out proofReads))
            {
                return FilterForSite(guard, AnalyzeParts(facts, guard, parts, context.StatementGuards, isNonPrimary), context.NonPrimary);
            }
        }

        private static Dictionary<IOperation, List<TextSpan>>? ResolveMutualGuardOrderIfNeeded(
            List<AnalyzableGuard> analyzable,
            BlockEvalContext context,
            out Dictionary<GuardSite, (ImmutableArray<ClassOneFinding> Findings, Footprint Reads)> initialResults)
        {
            initialResults = new Dictionary<GuardSite, (ImmutableArray<ClassOneFinding>, Footprint)>(analyzable.Count);
            var initialWhole = new List<(GuardSite Guard, ImmutableArray<FirePart> Parts, IOperation Function, bool AllNever)>();
            var emptyRemoved = new Dictionary<IOperation, List<TextSpan>>();
            foreach (AnalyzableGuard item in analyzable)
            {
                if (StrictFactsOf(context, item.Function, emptyRemoved, out _, out _) is { } facts)
                {
                    ImmutableArray<ClassOneFinding> findings = AnalyzePartsWithFootprint(facts, item.Site, item.Parts, context, out Footprint proofReads);
                    initialResults[item.Site] = (findings, proofReads);
                    if (IsWholeGuardRemovable(findings, item.Parts.Length, context.State, out bool allNever))
                    {
                        initialWhole.Add((item.Site, item.Parts, item.Function, allNever));
                    }
                }
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is what an order is: it is between two things, so there is none to settle among fewer than two removals.
            if (initialWhole.Count < 2 || initialWhole.All(static item => item.AllNever))
            {
                return null;
            }

            var committed = new Dictionary<IOperation, List<TextSpan>>();
            foreach (var item in initialWhole.OrderByDescending(static x => x.AllNever).ThenByDescending(static x => x.Guard.Node.SpanStart))
            {
                if (StrictFactsOf(context, item.Function, committed, out _, out _) is { } checkFacts)
                {
                    ImmutableArray<ClassOneFinding> rechecked = FilterForSite(item.Guard, AnalyzeParts(checkFacts, item.Guard, item.Parts, context.StatementGuards, context.NonPrimary.Contains(item.Guard)), context.NonPrimary);
                    if (IsWholeGuardRemovable(rechecked, item.Parts.Length, context.State, out _))
                    {
                        NoteRemovedSpan(committed, item.Function, RemovedConditionSpan(item.Guard));
                    }
                }
            }

            return committed;
        }

        private static bool IsWholeGuardRemovable(
            ImmutableArray<ClassOneFinding> findings,
            int partCount,
            UggCompilationState state,
            out bool allNever)
        {
            allNever = false;
            if (partCount <= 0 || findings.Length != partCount)
            {
                return false;
            }

            int removable = 0;
            int neverCount = 0;
            foreach (ClassOneFinding finding in findings)
            {
                if (!string.Equals(finding.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal)
                    && !state.Sink.IsCoveredByOverride(CreateDiagnostic(finding)))
                {
                    removable++;
                    if (string.Equals(finding.Id, DiagnosticIds.NeverFires, System.StringComparison.Ordinal))
                    {
                        neverCount++;
                    }
                }
            }

            allNever = neverCount == partCount;
            return removable == partCount;
        }

        private static void SetRemovedExcludingSelf(
            Dictionary<IOperation, List<TextSpan>> target,
            Dictionary<IOperation, List<TextSpan>> precommitted,
            IOperation function,
            TextSpan ownSpan)
        {
            target.Remove(function);
            if (precommitted.TryGetValue(function, out List<TextSpan>? spans))
            {
                var filtered = spans.Where(s => s != ownSpan).ToList();
                if (filtered.Count > 0)
                {
                    target[function] = filtered;
                }
            }
        }

        private static ImmutableArray<ClassOneFinding> FilterForSite(
            GuardSite guard,
            ImmutableArray<ClassOneFinding> findings,
            ImmutableHashSet<GuardSite> nonPrimary) =>
            !findings.IsEmpty && nonPrimary.Contains(guard)
                ? findings.Where(static f => !string.Equals(f.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal)).ToImmutableArray()
                : findings;

        private static void EvaluateOneGuard(
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            IOperation function,
            BlockEvalContext context,
            Dictionary<GuardSite, (ImmutableArray<ClassOneFinding> Findings, Footprint Reads)>? initialResults,
            bool keepPrecommitted)
        {
            MethodFacts? facts = StrictFactsOf(context, function, context.Removed, out EngineKey key, out List<TextSpan>? removedSpans);
            if (facts is null)
            {
                return;
            }

            ImmutableArray<ClassOneFinding> findings;
            Footprint proofReads;
            if (key.Removed.Length == 0 && initialResults is not null && initialResults.TryGetValue(guard, out var cachedInitial))
            {
                (findings, proofReads) = cachedInitial;
                Footprint.Use(proofReads);
            }
            else
            {
                findings = AnalyzePartsWithFootprint(facts, guard, parts, context, out proofReads);
            }

            if (!findings.IsEmpty)
            {
                context.HasAnyCandidate = true;
            }

            int reportedCount = ReportFindings(findings, guard, facts, context.State, context.Effects);
            if (findings.IsEmpty)
            {
                CheckInfoRoutesForGuard(guard, parts, facts, proofReads, key, removedSpans, context);
            }

            if (reportedCount <= 0)
            {
                return;
            }

            if (HasUnoverriddenRemovableFinding(findings, context.State))
            {
                TextSpan span = RemovedConditionSpan(guard);
                if (!keepPrecommitted)
                {
                    NoteRemovedSpan(context.Removed, function, span);
                }

                context.AllRemoved.Add(span);
            }

            if (reportedCount == parts.Length
                && !(guard.Kind == GuardKind.Refuse && AllNeverWithNarrowedCrossMethodFact(findings, facts.Context)))
            {
                UggCompilationState state = context.State;
                SyntaxNode node = guard.Node;
                Location location = guard.Location;
                context.Effects.Add(_ => state.MarkClassOneNode(node, location));
            }
        }

        private static void CheckInfoRoutesForGuard(
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            MethodFacts facts,
            Footprint proofReads,
            EngineKey key,
            List<TextSpan>? removedSpans,
            BlockEvalContext context)
        {
            if (context.NonPrimary.Contains(guard) || context.State.ProofMode != RouteMode.Strict)
            {
                return;
            }

            if (!context.IncludeInfoRoutes)
            {
                context.SkippedInfoRoutes = true;
            }
            else if (EvaluateInfoRoutes(guard, parts, facts, proofReads, key, removedSpans, context))
            {
                context.HasAnyCandidate = true;
            }
        }

        private static bool EvaluateInfoRoutes(
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            MethodFacts facts,
            Footprint proofReads,
            EngineKey key,
            List<TextSpan>? removedSpans,
            BlockEvalContext context)
        {
            IReadOnlyList<IOperation>? asked = context.PrimaryAskedOf(key.Function);
            bool canDifferWhenMissed = facts.SolveReads is not { DiffersWhenMissed: false } || proofReads.DiffersWhenMissed;
            bool reportedInfo = canDifferWhenMissed
                && context.FactsView.Routes.HasUnresolved
                && ReportPotentiallyNecessary(context.Owner, context.State, context.FactsView, guard, parts, facts, proofReads, key, removedSpans, asked, context.AssumedEngines, context.StatementGuards, context.Effects);
            bool canDifferWhenClosed = facts.SolveReads is not { DiffersWhenClosed: false } || proofReads.DiffersWhenClosed;
            bool closedInfo = !reportedInfo
                && canDifferWhenClosed
                && context.FactsView.HasClosedEntryCandidate(facts.Queried)
                && ReportEntriesClosedInfo(context.Owner, context.State, context.FactsView, guard, parts, facts, proofReads, key, removedSpans, asked, context.ClosedEngines, context.StatementGuards, context.Effects);
            context.NamesRoutes |= reportedInfo || closedInfo;
            return reportedInfo || closedInfo;
        }

        private sealed class BlockEvalContext
        {
            private readonly IReadOnlyDictionary<IOperation, List<IOperation>> _askedByFunction;
            private readonly IReadOnlyDictionary<IOperation, List<IOperation>> _primaryAskedByFunction;

            public BlockEvalContext(
                IMethodSymbol owner,
                UggCompilationState state,
                CompilationFacts factsView,
                Dictionary<IOperation, GuardSite> statementGuards,
                ImmutableHashSet<GuardSite> nonPrimary,
                IReadOnlyDictionary<IOperation, List<IOperation>> askedByFunction,
                IReadOnlyDictionary<IOperation, List<IOperation>> primaryAskedByFunction,
                bool includeInfoRoutes)
            {
                Owner = owner;
                State = state;
                FactsView = factsView;
                StatementGuards = statementGuards;
                NonPrimary = nonPrimary;
                _askedByFunction = askedByFunction;
                _primaryAskedByFunction = primaryAskedByFunction;
                IncludeInfoRoutes = includeInfoRoutes;
            }

            public bool IncludeInfoRoutes { get; }

            public bool SkippedInfoRoutes { get; set; }

            public IMethodSymbol Owner { get; }

            public UggCompilationState State { get; }

            public CompilationFacts FactsView { get; }

            public List<System.Action<System.Action<Diagnostic>>> Effects { get; } = new();

            /// <summary>True once a finding's text names the routes or entries the proof rested on.</summary>
            public bool NamesRoutes { get; set; }

            public Dictionary<IOperation, GuardSite> StatementGuards { get; }

            public ImmutableHashSet<GuardSite> NonPrimary { get; }

            public Dictionary<EngineKey, MethodFacts?> Engines { get; } = new();

            public Dictionary<EngineKey, MethodFacts?> AssumedEngines { get; } = new();

            public Dictionary<EngineKey, MethodFacts?> ClosedEngines { get; } = new();

            public Dictionary<IOperation, List<TextSpan>> Removed { get; } = new();

            public ImmutableArray<TextSpan>.Builder AllRemoved { get; } = ImmutableArray.CreateBuilder<TextSpan>();

            public bool HasAnyCandidate { get; set; }

            public List<IOperation>? AskedOf(IOperation function) =>
                _askedByFunction.TryGetValue(function, out List<IOperation>? list) ? list : null;

            public List<IOperation>? PrimaryAskedOf(IOperation function) =>
                _primaryAskedByFunction.TryGetValue(function, out List<IOperation>? list) ? list : AskedOf(function);
        }

        private static Dictionary<IOperation, List<IOperation>> AskedOperationsByFunction(
            List<AnalyzableGuard> analyzable,
            ImmutableHashSet<GuardSite>? exclude)
        {
            var map = new Dictionary<IOperation, List<IOperation>>();
            foreach (AnalyzableGuard item in analyzable)
            {
                if (exclude is null || !exclude.Contains(item.Site))
                {
                    if (!map.TryGetValue(item.Function, out List<IOperation>? list))
                    {
                        list = new List<IOperation>();
                        map[item.Function] = list;
                    }

                    list.Add(item.Site.Operation);
                }
            }

            return map;
        }

        private static Dictionary<IOperation, GuardSite> StatementGuardsOf(ImmutableArray<GuardSite> guards)
        {
            var statementGuards = new Dictionary<IOperation, GuardSite>();
            foreach (GuardSite guard in guards)
            {
                if (GuardScope.StatementOf(guard) is { } statement)
                {
                    statementGuards[statement] = guard;
                }
            }

            return statementGuards;
        }

        private static bool HasUnoverriddenRemovableFinding(ImmutableArray<ClassOneFinding> findings, UggCompilationState state) =>
            findings.Any(finding =>
                !string.Equals(finding.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal)
                && !state.Sink.IsCoveredByOverride(CreateDiagnostic(finding)));

        // Counts the findings no override covers and records their reporting.
        private static int ReportFindings(
            ImmutableArray<ClassOneFinding> findings,
            GuardSite guard,
            MethodFacts facts,
            UggCompilationState state,
            List<System.Action<System.Action<Diagnostic>>> effects)
        {
            int reportedCount = 0;
            foreach (ClassOneFinding finding in findings)
            {
                Diagnostic diagnostic = CreateDiagnostic(finding, NullableEnding.Message(finding, state));
                bool mark = false;
                if (!state.Sink.IsCoveredByOverride(diagnostic))
                {
                    reportedCount++;
                    bool crossMethodRefusal = guard.Kind == GuardKind.Refuse
                        && string.Equals(finding.Id, DiagnosticIds.NeverFires, System.StringComparison.Ordinal)
                        && HasNarrowedCrossMethodFact(finding.Part.Source, facts.Context);
                    mark = guard.Kind != GuardKind.Clamp && !crossMethodRefusal;
                }

                Location part = finding.Syntax.GetLocation();
                effects.Add(report =>
                {
                    if (!state.Sink.Report(diagnostic, report) && mark)
                    {
                        state.MarkClassOnePart(part);
                    }
                });
            }

            return reportedCount;
        }

        private static bool AllNeverWithNarrowedCrossMethodFact(ImmutableArray<ClassOneFinding> findings, FactContext context) =>
            !findings.IsEmpty
            && findings.All(f =>
                string.Equals(f.Id, DiagnosticIds.NeverFires, System.StringComparison.Ordinal)
                && HasNarrowedCrossMethodFact(f.Part.Source, context));

        private static bool HasNarrowedCrossMethodFact(IOperation partSource, FactContext context)
        {
            foreach (IOperation node in partSource.DescendantsAndSelf())
            {
                if (ReferencedNonConstSymbol(node) is { } sym
                    && Facts.CrossMethod.Contract.Of(sym)?.HasClaim != true
                    && !context.SymbolFacts.FactOf(sym).SameAs(Facts.ValueFact.Top))
                {
                    return true;
                }
            }

            return false;
        }

        private static ISymbol? ReferencedNonConstSymbol(IOperation node) =>
            node switch
            {
                IParameterReferenceOperation p => p.Parameter,
                IFieldReferenceOperation { Field.IsConst: false } f => f.Field,
                IPropertyReferenceOperation prop => prop.Property,
                _ => null,
            };

        // Prove(guard, AssumeUnresolvedMiss): a guard that no fact proves unnecessary because a route whose target cannot be resolved may reach
        // what the proof needs, but that the same proof finds unnecessary when those routes are taken to miss, is considered potentially
        // necessary: an Info names the routes the proof rested on. A guard no fact proves stays silent.
        private static bool ReportPotentiallyNecessary(
            IMethodSymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            MethodFacts strictFacts,
            Footprint proofReads,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            IReadOnlyList<IOperation>? asked,
            Dictionary<EngineKey, MethodFacts?> assumedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards,
            List<System.Action<System.Action<Diagnostic>>> effects)
        {
            CompilationFacts assumedSymbolFacts = ModeFacts(state, factsView, RouteMode.AssumeUnresolvedMiss);
            if (!assumedEngines.TryGetValue(key, out MethodFacts? assumedFacts))
            {
                assumedFacts = strictFacts.ForOtherMode(assumedSymbolFacts)
                    ?? CreateFacts(key.Function, owner, state, factsView, RouteMode.AssumeUnresolvedMiss, removedSpans, asked);
                assumedEngines[key] = assumedFacts;
            }

            if (assumedFacts is null
                || (assumedFacts.SharesSolvedStatesWith(strictFacts) && !proofReads.DiffersWhenMissed && state.Facts.ProofObserver is null))
            {
                return false;
            }

            ImmutableArray<ClassOneFinding> assumed = AnalyzeParts(assumedFacts, guard, parts, statementGuards);
            if (assumed.IsEmpty)
            {
                return false;
            }

            RouteDefiniteness.RouteOutcome outcome = RouteDefiniteness.ClassifyUnresolved(
                factsView, assumedSymbolFacts, strictFacts.Queried, assumedFacts.Queried, ImmutableArray<ClassOneFinding>.Empty, assumed);
            if (outcome.Verdict == RouteDefiniteness.RouteVerdict.ResolvedWrite)
            {
                return false;
            }

            if (outcome.Verdict == RouteDefiniteness.RouteVerdict.AllResolvedNoneWrites)
            {
                _ = ReportFindings(outcome.Findings, guard, assumedFacts, state, effects);
                return true;
            }

            string routes = string.Join(", and ", outcome.UnresolvedRoutes.Select(site => site.DescribeUnresolved()).Concat(outcome.OpenEntries).Distinct(System.StringComparer.Ordinal));
            foreach (ClassOneFinding finding in outcome.Findings)
            {
                Diagnostic diagnostic = Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), PotentiallyText(finding, routes));
                effects.Add(report => _ = state.Sink.Report(diagnostic, report));
            }

            return true;
        }

        private static bool ReportEntriesClosedInfo(
            IMethodSymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            MethodFacts strictFacts,
            Footprint proofReads,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            IReadOnlyList<IOperation>? asked,
            Dictionary<EngineKey, MethodFacts?> closedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards,
            List<System.Action<System.Action<Diagnostic>>> effects)
        {
            CompilationFacts closedSymbolFacts = ModeFacts(state, factsView, RouteMode.AssumeEntriesClosed);
            if (!closedEngines.TryGetValue(key, out MethodFacts? closedFacts))
            {
                closedFacts = strictFacts.ForOtherMode(closedSymbolFacts)
                    ?? CreateFacts(key.Function, owner, state, factsView, RouteMode.AssumeEntriesClosed, removedSpans, asked);
                closedEngines[key] = closedFacts;
            }

            if (closedFacts is null
                || (closedFacts.SharesSolvedStatesWith(strictFacts) && !proofReads.DiffersWhenClosed && state.Facts.ProofObserver is null))
            {
                return false;
            }

            ImmutableArray<ClassOneFinding> closed = AnalyzeParts(closedFacts, guard, parts, statementGuards);
            if (closed.IsEmpty)
            {
                return false;
            }

            RouteDefiniteness.RouteOutcome outcome = RouteDefiniteness.ClassifyEntries(
                factsView, closedSymbolFacts, strictFacts.Queried, closedFacts.Queried, ImmutableArray<ClassOneFinding>.Empty, closed);
            if (outcome.Verdict == RouteDefiniteness.RouteVerdict.ResolvedWrite)
            {
                return false;
            }

            if (outcome.Verdict == RouteDefiniteness.RouteVerdict.AllResolvedNoneWrites)
            {
                _ = ReportFindings(outcome.Findings, guard, closedFacts, state, effects);
                return true;
            }

            string entries = string.Join(", and ", outcome.UnresolvedRoutes.Select(site => site.DescribeUnresolved()).Concat(outcome.OpenEntries).Distinct(System.StringComparer.Ordinal));
            foreach (ClassOneFinding finding in outcome.Findings)
            {
                Diagnostic diagnostic = Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), PotentiallyText(finding, entries));
                effects.Add(report => _ = state.Sink.Report(diagnostic, report));
            }

            return true;
        }

        // The Info text of a proof that rests on routes that cannot be resolved. An always-true condition never advises removing the check.
        private static string PotentiallyText(ClassOneFinding finding, string routes) =>
            string.Equals(finding.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal)
                ? "Guard " + finding.Part.Text + " here may be always true, and is considered potentially necessary because " + routes
                    + "; consider if " + routes + " is intended."
                : "Guard " + finding.Part.Text + " here is considered potentially necessary because " + routes
                    + " and may be unnecessary; consider if " + routes + " is intended.";

        private static bool CanAnalyzeGuard(GuardSite guard, out ImmutableArray<FirePart> parts)
        {
            parts = FireParts.Build(guard);
            return !parts.IsEmpty && PartsAreSafe(parts, guard.ThrowHelper is not null);
        }

        private static ImmutableArray<ClassOneFinding> AnalyzeParts(
            MethodFacts facts,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards,
            bool isNonPrimary = false)
        {
            FactState? start = facts.FactsBefore(guard.Operation);
            if (start is null || (isNonPrimary && start.IsBottom))
            {
                return ImmutableArray<ClassOneFinding>.Empty;
            }

            return GuardProof.Run(facts, new GuardScope(guard, parts, statementGuards), start);
        }

        // The proof tests each part in the state before the guard, as if every part were a value of that state. That holds
        // when no part writes anything, and, when there is more than one part, when no part calls code that could change a
        // field or an element before the next part is read.
        private static bool PartsAreSafe(ImmutableArray<FirePart> parts, bool isHelperCall)
        {
            foreach (FirePart part in parts)
            {
                foreach (IOperation node in part.Source.DescendantsAndSelf().Where(node => !(isHelperCall && ReferenceEquals(node, part.Source))))
                {
                    bool writes = node is IAssignmentOperation or IIncrementOrDecrementOperation or IDeconstructionAssignmentOperation or IAwaitOperation
                        || (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument && !WritesNothingVisible(argument, part.Source));
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the meaning of "another part": a killing call (one that writes state) only matters to a part when the fire has a second part to be hurt by it, so the number is the first part itself; the count is parts.Length of this fire, and no symbol or API gives that fact.
                    if (writes || (parts.Length > 1 && FactCalls.IsKillingCall(node) && !ReadsOnlyOneSetStatic(node, parts)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // Reading a static field can run its type's initializer, once. Where the parts read that one read-only field and otherwise
        // only constants, locals, parameters and lengths of arrays and strings, the initializer can change none of it between parts.
        private static bool ReadsOnlyOneSetStatic(IOperation read, ImmutableArray<FirePart> parts) =>
            read is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } field }
            && parts.All(part => part.Source.DescendantsAndSelf().All(node => node switch
            {
                IFieldReferenceOperation other => SymbolEqualityComparer.Default.Equals(other.Field, field),
                IPropertyReferenceOperation property => property.Instance?.Type is IArrayTypeSymbol or { SpecialType: SpecialType.System_String },
                IBinaryOperation binary => binary.OperatorMethod is null,
                IUnaryOperation unary => unary.OperatorMethod is null,
                IConversionOperation conversion => conversion.OperatorMethod is null,
                IIsPatternOperation or IPatternOperation or ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation => true,
                _ => false,
            }));

        // A ref or out argument writes nothing the rest of the code can see when it is a local made inside the part itself (`out var x`),
        // which nothing read before the part.
        private static bool WritesNothingVisible(IArgumentOperation argument, IOperation part)
        {
            if (argument.Parameter is { RefKind: RefKind.Out } && argument.Value is IDeclarationExpressionOperation { Expression: ILocalReferenceOperation })
            {
                return true;
            }

            if (argument.Parameter is { RefKind: RefKind.Out }
                && argument.Value is ILocalReferenceOperation { Local: var local }
                && local.DeclaringSyntaxReferences.Any(reference => part.Syntax.Span.Contains(reference.Span)))
            {
                return true;
            }

            return argument.Parameter is { RefKind: RefKind.Ref }
                && argument.Parent is IInvocationOperation { TargetMethod: var target }
                && WellKnown.IsLibraryType(target.ContainingType, "System.Runtime.CompilerServices.Unsafe")
                && target.Name is "ReadUnaligned" or "Read" or "Add" or "AddByteOffset" or "As" or "AsRef" or "AreSame" or "IsNullRef";
        }

        private static IOperation? EnclosingFunction(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return parent;
                }
            }

            return null;
        }

        // The condition of a guard, whose branch the facts leave out when the guard is taken as deleted: the condition of an if, the
        // whole expression of a coalesce, a conditional or a call.
        private static TextSpan RemovedConditionSpan(GuardSite guard) =>
            guard.Node is IfStatementSyntax ifStatement ? ifStatement.Condition.Span : guard.Node.Span;

        // An always-true condition is not deleted by its fix (the branch becomes unconditional and the code after it goes), so what
        // follows stays judged in the facts that guard made.
        private static MethodFacts? StrictFactsOf(
            BlockEvalContext context,
            IOperation function,
            Dictionary<IOperation, List<TextSpan>> removed,
            out EngineKey key,
            out List<TextSpan>? removedSpans)
        {
            removed.TryGetValue(function, out removedSpans);
            if (removedSpans is { Count: 0 })
            {
                removedSpans = null;
            }

            key = new EngineKey(function, RemovedSpansKey(removedSpans));
            if (!context.Engines.TryGetValue(key, out MethodFacts? facts))
            {
                facts = CreateFacts(function, context.Owner, context.State, context.FactsView, context.State.ProofMode, removedSpans, context.AskedOf(function));
                context.Engines[key] = facts;
            }

            return facts;
        }

        private static string RemovedSpansKey(List<TextSpan>? spans) =>
            spans is not { Count: > 0 }
                ? string.Empty
                : string.Join(
                    ",",
                    spans.OrderBy(static s => s.Start).ThenBy(static s => s.Length)
                        .Select(static s => s.Start.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + s.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)));

        private static void NoteRemovedSpan(Dictionary<IOperation, List<TextSpan>> removed, IOperation function, TextSpan span)
        {
            if (!removed.TryGetValue(function, out List<TextSpan>? spans))
            {
                spans = new List<TextSpan>();
                removed[function] = spans;
            }

            if (!spans.Contains(span))
            {
                spans.Add(span);
            }
        }

        private readonly record struct EngineKey(IOperation Function, string Removed);

        private sealed record CandidateBlock(
            IOperation Block,
            IMethodSymbol Owner,
            ImmutableArray<GuardSite> Guards,
            ImmutableHashSet<GuardSite> NonPrimary,
            ImmutableArray<TextSpan> TentativeRemoved,
            bool HasRemovable)
        {
            /// <summary>The evaluations made of this block, each with what it read of the removed checks.</summary>
            public List<(ProbeResult Result, Footprint Reads)> Probes { get; } = new();
        }

        // Effects: what reporting this evaluation does (the findings to report and the marks for later areas), not yet done.
        private readonly record struct ProbeResult(
            bool HasAnyCandidate,
            ImmutableArray<TextSpan> RemovedSpans,
            ImmutableArray<System.Action<System.Action<Diagnostic>>> Effects,
            bool NamesRoutes,
            bool OnSharedFacts,
            bool IncludesInfoRoutes)
        {
            // A text that names routes lists what the facts it was proven on hold: the compilation's own facts keep the answers a
            // proof asked for and so name what those rest on, a view with checks removed names what the proof asked itself.
            public bool ReportsAs(bool onSharedFacts) => !NamesRoutes || OnSharedFacts == onSharedFacts;
        }

        private static IMethodSymbol? FunctionSymbolOf(IOperation function, ISymbol owner) =>
            function switch
            {
                IAnonymousFunctionOperation lambda => lambda.Symbol,
                ILocalFunctionOperation local => local.Symbol,
                _ => owner as IMethodSymbol,
            };

        private static MethodFacts? CreateFacts(
            IOperation function,
            ISymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            RouteMode mode,
            IReadOnlyList<TextSpan>? removedConditions,
            IReadOnlyList<IOperation>? asked)
        {
            if (FunctionSymbolOf(function, owner) is not { } symbol)
            {
                return null;
            }

            TextSpan[]? removedCopy = CombineRemoved(removedConditions, factsView.RemovedConditionsIn(function));
            if (mode == RouteMode.Strict && ReferenceEquals(factsView, state.Facts))
            {
                MethodFacts? cached = removedCopy is { Length: > 0 } removed
                    ? state.CreateStrictMethodFactsWithout(symbol, function, removed, asked)
                    : state.GetOrCreateStrictMethodFacts(symbol, function, asked);
                return cached is { Converged: true } ? cached : null;
            }

            CompilationFacts symbolFacts = mode == RouteMode.Strict ? factsView : ModeFacts(state, factsView, mode);
            MethodFacts? facts = MethodFacts.Create(symbol, function, state.Build.IsPackable, symbolFacts, stepLimit: null, removedCopy, asked);
            return facts is { Converged: true } ? facts : null;
        }

        private static CompilationFacts ModeFacts(UggCompilationState state, CompilationFacts factsView, RouteMode mode) =>
            ReferenceEquals(factsView, state.Facts) ? state.FactsFor(mode) : factsView.ForMode(mode);

        private static TextSpan[]? CombineRemoved(IReadOnlyList<TextSpan>? localRemoved, IReadOnlyList<TextSpan>? treeRemoved)
        {
            if (localRemoved is not { Count: > 0 })
            {
                return treeRemoved is { Count: > 0 } ? treeRemoved.ToArray() : null;
            }

            if (treeRemoved is not { Count: > 0 })
            {
                return localRemoved.ToArray();
            }

            return localRemoved.Concat(treeRemoved).ToArray();
        }

        private static Diagnostic CreateDiagnostic(ClassOneFinding finding) => CreateDiagnostic(finding, NullableEnding.Message(finding, state: null));

        private static Diagnostic CreateDiagnostic(ClassOneFinding finding, string message)
        {
            DiagnosticDescriptor descriptor = finding.Id switch
            {
                DiagnosticIds.NeverFires => UggDescriptors.NeverFires,
                DiagnosticIds.CoveredByLaterCheck => UggDescriptors.CoveredByLaterCheck,
                DiagnosticIds.CoveredInSomeCases => UggDescriptors.CoveredInSomeCases,
                DiagnosticIds.AlwaysTrue => UggDescriptors.AlwaysTrue,
                _ => throw new System.Diagnostics.UnreachableException(),
            };
            return Diagnostic.Create(descriptor, finding.Syntax.GetLocation(), finding.Properties, message);
        }
    }
}
