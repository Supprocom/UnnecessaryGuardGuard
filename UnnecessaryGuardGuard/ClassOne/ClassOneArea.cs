using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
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
    internal sealed class ClassOneArea : UggArea
    {
        private readonly ConcurrentBag<CandidateBlock> _candidates = new();

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            if (_candidates.IsEmpty)
            {
                return;
            }

            List<CandidateBlock> ordered = _candidates
                .OrderBy(candidate => candidate.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(candidate => candidate.Block.Syntax.SpanStart)
                .ThenBy(candidate => candidate.Block.Syntax.Span.Length)
                .ToList();

            if (!ordered.Any(static candidate => candidate.HasRemovable))
            {
                EmitUnfiltered(ordered, state, context.ReportDiagnostic);
                return;
            }

            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock = ResolveCommittedRemovals(ordered, state);
            state.SetRemovedClassOneConditions(BuildMapExcluding(committedByBlock, excludedBlock: null));
            EmitWithCommittedRemovals(ordered, committedByBlock, state, context.ReportDiagnostic);
        }

        private static void EmitUnfiltered(List<CandidateBlock> ordered, UggCompilationState state, System.Action<Diagnostic> report)
        {
            foreach (CandidateBlock candidate in ordered)
            {
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                _ = EvaluateGuards(candidate.Block, candidate.Owner, candidate.Guards, state, state.Facts, report);
            }
        }

        private static void EmitWithCommittedRemovals(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            UggCompilationState state,
            System.Action<Diagnostic> report)
        {
            foreach (CandidateBlock candidate in ordered)
            {
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                CompilationFacts finalFacts = state.Facts.WithRemovedConditions(BuildMapExcluding(committedByBlock, candidate.Block));
                _ = EvaluateGuards(candidate.Block, candidate.Owner, candidate.Guards, state, finalFacts, report);
            }
        }

        private static Dictionary<IOperation, ImmutableArray<TextSpan>> ResolveCommittedRemovals(
            List<CandidateBlock> ordered,
            UggCompilationState state)
        {
            Dictionary<IOperation, ImmutableArray<TextSpan>> tentativeByBlock = ordered.ToDictionary(
                static candidate => candidate.Block,
                static candidate => candidate.TentativeRemoved);
            var committedByBlock = new Dictionary<IOperation, ImmutableArray<TextSpan>>();

            foreach (CandidateBlock candidate in ordered)
            {
                if (!candidate.HasRemovable)
                {
                    committedByBlock[candidate.Block] = ImmutableArray<TextSpan>.Empty;
                    continue;
                }

                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                CompilationFacts withoutOthers = state.Facts.WithRemovedConditions(BuildMapExcluding(tentativeByBlock, candidate.Block));
                committedByBlock[candidate.Block] = EvaluateGuards(candidate.Block, candidate.Owner, candidate.Guards, state, withoutOthers, report: null).RemovedSpans;
            }

            CommitCycleBreakers(ordered, committedByBlock, state);
            return committedByBlock;
        }

        private static void CommitCycleBreakers(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            UggCompilationState state)
        {
            foreach (CandidateBlock candidate in ordered)
            {
                if (!candidate.HasRemovable || committedByBlock[candidate.Block].Length == candidate.TentativeRemoved.Length)
                {
                    continue;
                }

                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                CompilationFacts currentFacts = state.Facts.WithRemovedConditions(BuildMapExcluding(committedByBlock, candidate.Block));
                ProbeResult current = EvaluateGuards(candidate.Block, candidate.Owner, candidate.Guards, state, currentFacts, report: null);
                if (SameSpans(current.RemovedSpans, committedByBlock[candidate.Block]))
                {
                    continue;
                }

                ImmutableArray<TextSpan> previous = committedByBlock[candidate.Block];
                committedByBlock[candidate.Block] = current.RemovedSpans;
                if (!AllCommittedHold(ordered, committedByBlock, candidate.Block, state))
                {
                    committedByBlock[candidate.Block] = previous;
                }
            }
        }

        private void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            if (context.OwningSymbol is not IMethodSymbol owner)
            {
                return;
            }

            using var dials = state.Dials.Enter();
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree) || block.SemanticModel is not { } model)
                {
                    continue;
                }

                var (guards, _) = state.FindGuards(block, model, owner);
                if (guards.IsEmpty)
                {
                    continue;
                }

                ProbeResult probe = EvaluateGuards(block, owner, guards, state, state.Facts, report: null);
                if (probe.HasAnyCandidate)
                {
                    _candidates.Add(new CandidateBlock(block, owner, guards, probe.RemovedSpans, probe.RemovedSpans.Length > 0));
                }
            }
        }

        private static bool AllCommittedHold(
            List<CandidateBlock> ordered,
            Dictionary<IOperation, ImmutableArray<TextSpan>> committedByBlock,
            IOperation changedBlock,
            UggCompilationState state)
        {
            foreach (CandidateBlock earlier in ordered)
            {
                if (ReferenceEquals(earlier.Block, changedBlock))
                {
                    continue;
                }

                ImmutableArray<TextSpan> expected = committedByBlock[earlier.Block];
                if (expected.IsEmpty)
                {
                    continue;
                }

                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(earlier.Block.Syntax.SyntaxTree));
                using var dialScope = state.Dials.Enter();
                CompilationFacts checkFacts = state.Facts.WithRemovedConditions(BuildMapExcluding(committedByBlock, earlier.Block));
                ProbeResult actual = EvaluateGuards(earlier.Block, earlier.Owner, earlier.Guards, state, checkFacts, report: null);
                if (!ContainsAll(actual.RemovedSpans, expected))
                {
                    return false;
                }
            }

            return true;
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

        private static ProbeResult EvaluateGuards(
            IOperation block,
            IMethodSymbol owner,
            ImmutableArray<GuardSite> guards,
            UggCompilationState state,
            CompilationFacts factsView,
            System.Action<Diagnostic>? report)
        {
            IOperation top = block;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            var context = new BlockEvalContext(
                owner,
                state,
                factsView,
                report,
                StatementGuardsOf(guards));

            foreach (GuardSite guard in guards)
            {
                IOperation function = EnclosingFunction(guard.Operation) ?? top;
                if (CanAnalyzeGuard(guard, out ImmutableArray<FirePart> parts))
                {
                    EvaluateOneGuard(guard, parts, function, context);
                }
            }

            return new ProbeResult(context.HasAnyCandidate, context.AllRemoved.ToImmutable());
        }

        private static void EvaluateOneGuard(GuardSite guard, ImmutableArray<FirePart> parts, IOperation function, BlockEvalContext context)
        {
            MethodFacts? facts = StrictFactsOf(context.Engines, function, context.Removed, context.Owner, context.State, context.FactsView, out EngineKey key, out List<TextSpan>? removedSpans);
            if (facts is null)
            {
                return;
            }

            ImmutableArray<ClassOneFinding> findings = AnalyzeParts(facts, guard, parts, context.StatementGuards);
            if (!findings.IsEmpty)
            {
                context.HasAnyCandidate = true;
            }

            int reportedCount = context.Report is not null
                ? ReportFindings(findings, guard, context.State, context.Report)
                : CountUnoverriddenFindings(findings, context.State, out _);

            if (findings.IsEmpty && context.State.ProofMode == RouteMode.Strict
                && EvaluateInfoRoutes(guard, parts, facts, key, removedSpans, context))
            {
                context.HasAnyCandidate = true;
            }

            if (reportedCount <= 0)
            {
                return;
            }

            if (HasUnoverriddenRemovableFinding(findings, context.State))
            {
                TextSpan span = RemovedConditionSpan(guard);
                NoteRemovedSpan(context.Removed, function, span);
                context.AllRemoved.Add(span);
            }

            if (context.Report is not null && reportedCount == parts.Length)
            {
                context.State.MarkClassOneGuard(guard.Location);
            }
        }

        private static bool EvaluateInfoRoutes(
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            MethodFacts facts,
            EngineKey key,
            List<TextSpan>? removedSpans,
            BlockEvalContext context)
        {
            bool reportedInfo = context.FactsView.Routes.HasUnresolved
                && ReportPotentiallyNecessary(context.Owner, context.State, context.FactsView, guard, parts, key, removedSpans, context.AssumedEngines, context.StatementGuards, context.Report);
            return reportedInfo
                || (context.FactsView.HasClosedEntryCandidate(facts.Queried)
                    && ReportEntriesClosedInfo(context.Owner, context.State, context.FactsView, guard, parts, key, removedSpans, context.ClosedEngines, context.StatementGuards, context.Report));
        }

        private sealed class BlockEvalContext
        {
            public BlockEvalContext(
                IMethodSymbol owner,
                UggCompilationState state,
                CompilationFacts factsView,
                System.Action<Diagnostic>? report,
                Dictionary<IOperation, GuardSite> statementGuards)
            {
                Owner = owner;
                State = state;
                FactsView = factsView;
                Report = report;
                StatementGuards = statementGuards;
            }

            public IMethodSymbol Owner { get; }

            public UggCompilationState State { get; }

            public CompilationFacts FactsView { get; }

            public System.Action<Diagnostic>? Report { get; }

            public Dictionary<IOperation, GuardSite> StatementGuards { get; }

            public Dictionary<EngineKey, MethodFacts?> Engines { get; } = new();

            public Dictionary<EngineKey, MethodFacts?> AssumedEngines { get; } = new();

            public Dictionary<EngineKey, MethodFacts?> ClosedEngines { get; } = new();

            public Dictionary<IOperation, List<TextSpan>> Removed { get; } = new();

            public ImmutableArray<TextSpan>.Builder AllRemoved { get; } = ImmutableArray.CreateBuilder<TextSpan>();

            public bool HasAnyCandidate { get; set; }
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

        private static int CountUnoverriddenFindings(ImmutableArray<ClassOneFinding> findings, UggCompilationState state, out bool hasRemovable)
        {
            int count = 0;
            hasRemovable = false;
            foreach (ClassOneFinding finding in findings)
            {
                if (!state.Sink.IsCoveredByOverride(CreateDiagnostic(finding)))
                {
                    count++;
                    if (!string.Equals(finding.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal))
                    {
                        hasRemovable = true;
                    }
                }
            }

            return count;
        }

        private static bool HasUnoverriddenRemovableFinding(ImmutableArray<ClassOneFinding> findings, UggCompilationState state) =>
            findings.Any(finding =>
                !string.Equals(finding.Id, DiagnosticIds.AlwaysTrue, System.StringComparison.Ordinal)
                && !state.Sink.IsCoveredByOverride(CreateDiagnostic(finding)));

        private static int ReportFindings(
            ImmutableArray<ClassOneFinding> findings,
            GuardSite guard,
            UggCompilationState state,
            System.Action<Diagnostic> report)
        {
            int reportedCount = 0;
            foreach (ClassOneFinding finding in findings)
            {
                if (!state.Sink.Report(CreateDiagnostic(finding), report))
                {
                    reportedCount++;
                    if (guard.Kind != GuardKind.Clamp)
                    {
                        state.MarkClassOnePart(finding.Syntax.GetLocation());
                    }
                }
            }

            return reportedCount;
        }

        // Prove(guard, AssumeUnresolvedMiss): a guard that no fact proves unnecessary because a route whose target cannot be resolved may reach
        // what the proof needs, but that the same proof finds unnecessary when those routes are taken to miss, is considered potentially
        // necessary: an Info names the routes the proof rested on. A guard no fact proves stays silent.
        private static bool ReportPotentiallyNecessary(
            IMethodSymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            Dictionary<EngineKey, MethodFacts?> assumedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards,
            System.Action<Diagnostic>? report)
        {
            if (!assumedEngines.TryGetValue(key, out MethodFacts? assumedFacts))
            {
                assumedFacts = CreateFacts(key.Function, owner, state, factsView, RouteMode.AssumeUnresolvedMiss, removedSpans);
                assumedEngines[key] = assumedFacts;
            }

            if (assumedFacts is null)
            {
                return false;
            }

            ImmutableArray<ClassOneFinding> assumed = AnalyzeParts(assumedFacts, guard, parts, statementGuards);
            if (assumed.IsEmpty)
            {
                return false;
            }

            CompilationFacts assumedSymbolFacts = ReferenceEquals(factsView, state.Facts)
                ? state.FactsFor(RouteMode.AssumeUnresolvedMiss)
                : factsView.ForMode(RouteMode.AssumeUnresolvedMiss);
            IReadOnlyList<RouteSite> sites = assumedSymbolFacts.UnresolvedConsulted(assumedFacts.Queried);
            if (sites.Count == 0)
            {
                return false;
            }

            if (report is not null)
            {
                string routes = string.Join(", and ", sites.Select(site => site.DescribeUnresolved()).Distinct(System.StringComparer.Ordinal));
                foreach (ClassOneFinding finding in assumed)
                {
                    string text = PotentiallyText(finding, routes);
                    state.Sink.Report(Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), text), report);
                }
            }

            return true;
        }

        private static bool ReportEntriesClosedInfo(
            IMethodSymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            Dictionary<EngineKey, MethodFacts?> closedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards,
            System.Action<Diagnostic>? report)
        {
            if (!closedEngines.TryGetValue(key, out MethodFacts? closedFacts))
            {
                closedFacts = CreateFacts(key.Function, owner, state, factsView, RouteMode.AssumeEntriesClosed, removedSpans);
                closedEngines[key] = closedFacts;
            }

            if (closedFacts is null)
            {
                return false;
            }

            ImmutableArray<ClassOneFinding> closed = AnalyzeParts(closedFacts, guard, parts, statementGuards);
            if (closed.IsEmpty)
            {
                return false;
            }

            CompilationFacts closedSymbolFacts = ReferenceEquals(factsView, state.Facts)
                ? state.FactsFor(RouteMode.AssumeEntriesClosed)
                : factsView.ForMode(RouteMode.AssumeEntriesClosed);
            IReadOnlyList<string> reasons = factsView.OpenEntriesConsulted(closedFacts.Queried, closedSymbolFacts);
            if (reasons.Count == 0)
            {
                return false;
            }

            if (report is not null)
            {
                string entries = string.Join(", and ", reasons);
                foreach (ClassOneFinding finding in closed)
                {
                    string text = PotentiallyText(finding, entries);
                    state.Sink.Report(Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), text), report);
                }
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
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            FactState? start = facts.FactsBefore(guard.Operation);
            if (start is null)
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
                    if (writes || (parts.Length > 1 && FactCalls.IsKillingCall(node)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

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

            return false;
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
            Dictionary<EngineKey, MethodFacts?> engines,
            IOperation function,
            Dictionary<IOperation, List<TextSpan>> removed,
            IMethodSymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            out EngineKey key,
            out List<TextSpan>? removedSpans)
        {
            removed.TryGetValue(function, out removedSpans);
            if (removedSpans is { Count: 0 })
            {
                throw new System.Diagnostics.UnreachableException("A removed-spans list is created only when adding its first span.");
            }

            key = new EngineKey(function, removedSpans?.Count);
            if (!engines.TryGetValue(key, out MethodFacts? facts))
            {
                facts = CreateFacts(function, owner, state, factsView, state.ProofMode, removedSpans);
                engines[key] = facts;
            }

            return facts;
        }

        private static void NoteRemovedSpan(Dictionary<IOperation, List<TextSpan>> removed, IOperation function, TextSpan span)
        {
            if (!removed.TryGetValue(function, out List<TextSpan>? spans))
            {
                spans = new List<TextSpan>();
                removed[function] = spans;
            }

            spans.Add(span);
        }

        private readonly record struct EngineKey(IOperation Function, int? Removed);

        private sealed record CandidateBlock(
            IOperation Block,
            IMethodSymbol Owner,
            ImmutableArray<GuardSite> Guards,
            ImmutableArray<TextSpan> TentativeRemoved,
            bool HasRemovable);

        private readonly record struct ProbeResult(bool HasAnyCandidate, ImmutableArray<TextSpan> RemovedSpans);

        private static MethodFacts? CreateFacts(
            IOperation function,
            ISymbol owner,
            UggCompilationState state,
            CompilationFacts factsView,
            RouteMode mode,
            IReadOnlyList<TextSpan>? removedConditions)
        {
            IMethodSymbol? symbol = function switch
            {
                IAnonymousFunctionOperation lambda => lambda.Symbol,
                ILocalFunctionOperation local => local.Symbol,
                _ => owner as IMethodSymbol,
            };
            if (symbol is null)
            {
                return null;
            }

            TextSpan[]? removedCopy = CombineRemoved(removedConditions, factsView.RemovedConditionsIn(function));
            if (mode == RouteMode.Strict && ReferenceEquals(factsView, state.Facts))
            {
                MethodFacts? cached = removedCopy is { Length: > 0 } removed
                    ? state.CreateStrictMethodFactsWithout(symbol, function, removed)
                    : state.GetOrCreateStrictMethodFacts(symbol, function);
                return cached is { Converged: true } ? cached : null;
            }

            CompilationFacts symbolFacts = mode == RouteMode.Strict
                ? factsView
                : (ReferenceEquals(factsView, state.Facts) ? state.FactsFor(mode) : factsView.ForMode(mode));
            MethodFacts? facts = MethodFacts.Create(symbol, function, state.Build.IsPackable, symbolFacts, stepLimit: null, removedCopy);
            return facts is { Converged: true } ? facts : null;
        }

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

        private static Diagnostic CreateDiagnostic(ClassOneFinding finding)
        {
            DiagnosticDescriptor descriptor = finding.Id switch
            {
                DiagnosticIds.NeverFires => UggDescriptors.NeverFires,
                DiagnosticIds.CoveredByLaterCheck => UggDescriptors.CoveredByLaterCheck,
                DiagnosticIds.CoveredInSomeCases => UggDescriptors.CoveredInSomeCases,
                DiagnosticIds.AlwaysTrue => UggDescriptors.AlwaysTrue,
                _ => throw new System.Diagnostics.UnreachableException(),
            };
            return Diagnostic.Create(descriptor, finding.Syntax.GetLocation(), finding.Properties, finding.Message);
        }
    }
}
