using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Shared state for one compilation, created at compilation start.</summary>
    internal sealed class UggCompilationState
    {
        public UggCompilationState(
            Compilation compilation,
            AnalyzerOptions options,
            BuildProperties build,
            IOverrideIndex overrides,
            int? crossMethodSteps = null,
            int? refinementDepth = null,
            Action<NarrowingSite>? siteObserver = null,
            RouteMode proofMode = RouteMode.Strict,
            AnalysisLimits? testLimits = null,
            Action<ClassOne.ProofReason>? proofObserver = null)
        {
            ProofMode = proofMode;
            SiteObserver = siteObserver;
            Compilation = compilation;
            Options = options;
            Build = build;
            Overrides = overrides;

            // The test knobs stand in for settings and are not checked against the shipped defaults.
            var read = AnalysisLimits.Read(options.AnalyzerConfigOptionsProvider.GlobalOptions, AnalysisLimits.Defaults, globalOptions: true, _limitProblems, _limitSettings);
            GlobalLimits = testLimits ?? read with
            {
                CrossMethodSteps = crossMethodSteps ?? read.CrossMethodSteps,
                RefinementDepth = refinementDepth ?? read.RefinementDepth,
            };
            DeclaredLoggers.Declare(compilation, options.AnalyzerConfigOptionsProvider, _limitProblems);
            Policy = new SeverityPolicy(compilation, options.AnalyzerConfigOptionsProvider, build);
            Sink = new UggDiagnosticSink(overrides, Policy, compilation, options.AnalyzerConfigOptionsProvider, build);
            Facts = new CompilationFacts(compilation, build.IsPackable, GlobalLimits) { ProofObserver = proofObserver, TreeLimits = LimitsFor };
            Guards.ConsoleWriters.Register(compilation, Facts);
            Guards.ImpliedThrows.Register(compilation, this);
            _hasBoundaryAttribute = new Lazy<bool>(() => Analysis.Boundaries.ExistsIn(compilation));
            HasContractAttributes = !IsTestProjectOnly && Contract.ExistsIn(compilation);
        }

        public Compilation Compilation { get; }

        public SeverityPolicy Policy { get; }

        /// <summary>True when <see cref="Analysis.Boundaries.AttributeFullName"/> exists in this compilation or its referenced assemblies.</summary>
        public bool HasBoundaryAttribute => _hasBoundaryAttribute.Value;

        // Looked up in every reference only when a rule first asks.
        private readonly Lazy<bool> _hasBoundaryAttribute;

        /// <summary>True when any UGG contract attribute exists in this compilation or its referenced assemblies.</summary>
        public bool HasContractAttributes { get; }

        /// <summary>What the Class 1 proof takes as fact about the routes; <see cref="RouteMode.Strict"/> in a build (tests ask the others).</summary>
        public RouteMode ProofMode { get; }

        private readonly ConcurrentDictionary<RouteMode, CompilationFacts> _factsByMode = new();

        /// <summary>The cross-method facts under a mode: one instance per mode, sharing the bodies and the call index.</summary>
        public CompilationFacts FactsFor(RouteMode mode) => _factsByMode.GetOrAdd(mode, key => Facts.ForMode(key));

        /// <summary>The limits of the compilation: the shipped defaults raised by the global options.</summary>
        public AnalysisLimits GlobalLimits { get; }

        private readonly List<LimitProblem> _limitProblems = new();
        private readonly List<LimitSetting> _limitSettings = new();
        private readonly HashSet<string> _ignoredCompilationKeys = new(StringComparer.Ordinal);
        private readonly object _limitLock = new();
        private readonly ConcurrentDictionary<SyntaxTree, AnalysisLimits> _treeLimits = new();

        /// <summary>The limits of one tree: the compilation's, raised by the settings of the tree's own options.</summary>
        public AnalysisLimits LimitsFor(SyntaxTree tree) => _treeLimits.GetOrAdd(tree, ReadTreeLimits);

        private AnalysisLimits ReadTreeLimits(SyntaxTree tree)
        {
            lock (_limitLock)
            {
                var options = Options.AnalyzerConfigOptionsProvider.GetOptions(tree);
                _ignoredCompilationKeys.UnionWith(AnalysisLimits.Keys.Where(key => key.PerCompilation && options.TryGetValue(key.Key, out _)).Select(key => key.Key));
                return AnalysisLimits.Read(options, GlobalLimits, globalOptions: false, _limitProblems, _limitSettings);
            }
        }

        // Where the compilation's value of a limit comes from: a global option, the shipped default, or (in a test) the limits it was given.
        private string SourceOf(LimitKey key) =>
            _limitSettings.Any(setting => string.Equals(setting.Key, key.Key, StringComparison.Ordinal) && string.Equals(setting.Source, "global options", StringComparison.Ordinal))
                ? "global options"
                : key.Get(GlobalLimits) == key.Get(AnalysisLimits.Defaults) ? "default" : "given by the test";

        /// <summary>The settings that were not accepted (once each), for UGG9007 at the end of the compilation.</summary>
        public IReadOnlyList<LimitProblem> LimitProblems()
        {
            lock (_limitLock)
            {
                return _limitProblems.GroupBy(problem => problem.Message, StringComparer.Ordinal).Select(group => group.First()).OrderBy(problem => problem.Message, StringComparer.Ordinal).ToList();
            }
        }

        /// <summary>
        /// Every resolved limit with its value and where it comes from, for the UGG0001 summary and <c>ugg report</c>:
        /// <c>limits: class-one-steps 5000 (default), ...</c>, then what the tree options set and what they may not set.
        /// </summary>
        public string DescribeLimits()
        {
            lock (_limitLock)
            {
                var parts = AnalysisLimits.Keys.Select(key =>
                    key.Name + " " + key.Get(GlobalLimits).ToString(CultureInfo.InvariantCulture)
                    + " (" + SourceOf(key) + ")");
                var inTrees = _limitSettings
                    .Where(setting => string.Equals(setting.Source, "tree options", StringComparison.Ordinal))
                    .GroupBy(setting => (setting.Key, setting.Value))
                    .OrderBy(group => group.Key.Key, StringComparer.Ordinal)
                    .Select(group => group.Key.Key + "=" + group.Key.Value.ToString(CultureInfo.InvariantCulture) + " in " + group.Count().ToString(CultureInfo.InvariantCulture) + " file(s)")
                    .ToList();
                var text = "limits: " + string.Join(", ", parts);
                text += inTrees.Count == 0 ? string.Empty : "; set in tree options: " + string.Join(", ", inTrees);
                text += _ignoredCompilationKeys.Count == 0 ? string.Empty : "; ignored in tree options (they are set for the compilation): " + string.Join(", ", _ignoredCompilationKeys.OrderBy(key => key, StringComparer.Ordinal));
                return text;
            }
        }

        public AnalyzerOptions Options { get; }

        public BuildProperties Build { get; }

        /// <summary>True when the compilation is a non-packable test project, where only silent skips and swallows are checked.</summary>
        public bool IsTestProjectOnly => Build.IsTestProject && !Build.IsPackable;

        public IOverrideIndex Overrides { get; }

        public UggDiagnosticSink Sink { get; }

        /// <summary>Told of every narrowing and what became of it, at the end of the compilation (for <c>ugg report --sites</c>); null in a build.</summary>
        public Action<NarrowingSite>? SiteObserver { get; }

        /// <summary>How often each dial was reached in this compilation (spec 14).</summary>
        public DialHits Dials { get; } = new();

        private readonly ConcurrentDictionary<SyntaxTree, bool> _analyzed = new();

        private readonly ConcurrentDictionary<SyntaxNode, Lazy<GuardFindings>> _guardResults = new();

        private readonly ConcurrentDictionary<MethodFactsKey, Lazy<Tracked<MethodFacts?>>> _strictMethodFacts = new();

        private readonly ConcurrentBag<RecordedOperationBlockBatch> _operationBlockBatches = new();
        private readonly object _operationBlocksOrderLock = new();
        private IReadOnlyList<RecordedOperationBlockBatch>? _orderedOperationBlockBatches;
        private int _operationBlocksRegistered;

        /// <summary>Registers the single operation-block recorder once per compilation, seeding <see cref="Facts"/> and storing analyzed batches.</summary>
        public void EnsureOperationBlocksRegistered(CompilationStartAnalysisContext context)
        {
            if (System.Threading.Interlocked.Exchange(ref _operationBlocksRegistered, 1) == 0)
            {
                context.RegisterOperationBlockAction(RecordOperationBlocks);
            }
        }

        private void RecordOperationBlocks(OperationBlockAnalysisContext context)
        {
            foreach (IOperation block in context.OperationBlocks)
            {
                if (block.SemanticModel is { } model)
                {
                    CompilationModels.Keep(context.Compilation, model);
                }
            }

            Facts.SeedOperationBlocks(context.OwningSymbol, context.OperationBlocks);
            for (int i = 0; i < context.OperationBlocks.Length; i++)
            {
                IOperation block = context.OperationBlocks[i];
                if (IsAnalyzed(block.Syntax.SyntaxTree) && block.SemanticModel is not null)
                {
                    _operationBlockBatches.Add(new RecordedOperationBlockBatch(
                        context.OwningSymbol,
                        context.OperationBlocks,
                        block.Syntax.SyntaxTree,
                        block.Syntax.SpanStart,
                        block.Syntax.Span.Length));
                    return;
                }
            }
        }

        /// <summary>All analyzed operation-block batches recorded in this compilation, ordered deterministically by file and span.</summary>
        public IReadOnlyList<RecordedOperationBlockBatch> GetOrderedOperationBlockBatches()
        {
            if (_orderedOperationBlockBatches is { } cached)
            {
                return cached;
            }

            lock (_operationBlocksOrderLock)
            {
                return _orderedOperationBlockBatches ??= _operationBlockBatches
                    .OrderBy(static batch => batch.PrimaryTree.FilePath, StringComparer.Ordinal)
                    .ThenBy(static batch => batch.PrimarySpanStart)
                    .ThenBy(static batch => batch.PrimarySpanLength)
                    .ThenBy(static batch => batch.OwningSymbol.Name, StringComparer.Ordinal)
                    .ToList();
            }
        }

        /// <summary>The cached semantic model for <paramref name="tree"/>.</summary>
        public SemanticModel GetSemanticModel(SyntaxTree tree) => Facts.ModelOf(tree);

        /// <summary>The <see cref="RouteMode.Strict"/> flow facts of <paramref name="functionRoot"/>, solved at most once per needed block set.</summary>
        public MethodFacts? GetOrCreateStrictMethodFacts(IMethodSymbol symbol, IOperation functionRoot, IReadOnlyList<IOperation>? asked = null)
        {
            NeededBlocks needed = MethodFacts.NeededOf(functionRoot, asked, removedConditions: null);
            var key = new MethodFactsKey(functionRoot.Syntax, needed);
            if (_strictMethodFacts.TryGetValue(key, out Lazy<Tracked<MethodFacts?>>? existing) && existing.IsValueCreated)
            {
                Tracked<MethodFacts?> ready = existing.Value;
                Footprint.Use(ready.Reads);
                return ready.Value;
            }

            Tracked<MethodFacts?> solved = _strictMethodFacts.GetOrAdd(
                key,
                target => new Lazy<Tracked<MethodFacts?>>(
                    () =>
                    {
                        using var limitScope = AnalysisLimits.Enter(LimitsFor(functionRoot.Syntax.SyntaxTree));
                        using var dialScope = Dials.Enter();
                        using Footprint.Recording recording = Footprint.Record(out Footprint reads);
                        return new Tracked<MethodFacts?>(MethodFacts.Create(symbol, functionRoot, Build.IsPackable, Facts, stepLimit: null, removedConditions: null, target.Needed), reads);
                    },
                    System.Threading.LazyThreadSafetyMode.ExecutionAndPublication)).Value;

            // What solving it read is also read by whoever takes it from the cache.
            Footprint.Use(solved.Reads);
            return solved.Value;
        }

        /// <summary>
        /// The <see cref="RouteMode.Strict"/> flow facts of <paramref name="functionRoot"/> with the checks whose conditions lie in
        /// <paramref name="removedConditions"/> taken out.
        /// </summary>
        public MethodFacts? CreateStrictMethodFactsWithout(
            IMethodSymbol symbol,
            IOperation functionRoot,
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan> removedConditions,
            IReadOnlyList<IOperation>? asked = null)
        {
            using var limitScope = AnalysisLimits.Enter(LimitsFor(functionRoot.Syntax.SyntaxTree));
            using var dialScope = Dials.Enter();
            return MethodFacts.Create(symbol, functionRoot, Build.IsPackable, Facts, stepLimit: null, removedConditions, asked);
        }

        /// <summary>
        /// The facts that come from outside a method (callers, constructors, returns, pure predicates, throw helpers);
        /// pass it to <c>MethodFacts.Create</c> and <c>GuardFinder.Find</c>.
        /// </summary>
        public CompilationFacts Facts { get; }

        private IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>? _removedClassOneByTree;
        private CompilationFacts? _currentFacts;
        private readonly ConcurrentDictionary<MethodFactsKey, Lazy<Tracked<MethodFacts?>>> _currentStrictMethodFacts = new();
        private readonly ConcurrentDictionary<IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>, CompilationFacts> _removedFactsViews =
            new(RemovedMapReferenceComparer.Instance);

        private sealed class RemovedMapReferenceComparer : IEqualityComparer<IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>>
        {
            public static RemovedMapReferenceComparer Instance { get; } = new();

            public bool Equals(
                IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>? x,
                IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>? y) =>
                ReferenceEquals(x, y);

            public int GetHashCode(IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>> obj) =>
                System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }

        /// <summary>Shared cross-method facts view for a given removed-conditions map instance.</summary>
        public CompilationFacts FactsWithRemoved(IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>? removedByTree)
        {
            if (removedByTree is not { Count: > 0 })
            {
                return Facts;
            }

            if (ReferenceEquals(removedByTree, _removedClassOneByTree) && _currentFacts is not null)
            {
                return _currentFacts;
            }

            return _removedFactsViews.GetOrAdd(removedByTree, map => Facts.WithRemovedConditions(map));
        }

        /// <summary>True once Class 1 has committed at least one removable guard condition in this compilation.</summary>
        public bool HasRemovedClassOneConditions => _removedClassOneByTree is { Count: > 0 };

        /// <summary>Cross-method facts with every guard Class 1 reported as removable treated as already deleted.</summary>
        public CompilationFacts CurrentFacts => _currentFacts ?? Facts;

        /// <summary>Publishes the guard conditions Class 1 reported as removable so later compilation-end areas do not build proofs on them.</summary>
        public void SetRemovedClassOneConditions(IReadOnlyDictionary<SyntaxTree, ImmutableArray<Microsoft.CodeAnalysis.Text.TextSpan>>? removedByTree)
        {
            if (removedByTree is { Count: > 0 })
            {
                _removedClassOneByTree = removedByTree;
                _currentFacts = _removedFactsViews.GetOrAdd(removedByTree, map => Facts.WithRemovedConditions(map));
            }
        }

        /// <summary>The <see cref="RouteMode.Strict"/> flow facts of <paramref name="functionRoot"/> after Class 1's removable guards are taken out.</summary>
        public MethodFacts? GetOrCreateCurrentStrictMethodFacts(IMethodSymbol symbol, IOperation functionRoot, IReadOnlyList<IOperation>? asked = null)
        {
            if (!HasRemovedClassOneConditions)
            {
                return GetOrCreateStrictMethodFacts(symbol, functionRoot, asked);
            }

            CompilationFacts current = CurrentFacts;
            IReadOnlyList<Microsoft.CodeAnalysis.Text.TextSpan>? removed = current.RemovedConditionsIn(functionRoot);
            NeededBlocks needed = MethodFacts.NeededOf(functionRoot, asked, removed);
            var key = new MethodFactsKey(functionRoot.Syntax, needed);
            if (_currentStrictMethodFacts.TryGetValue(key, out Lazy<Tracked<MethodFacts?>>? existing) && existing.IsValueCreated)
            {
                Footprint.Use(existing.Value.Reads);
                return existing.Value.Value;
            }

            Tracked<MethodFacts?> solved = _currentStrictMethodFacts.GetOrAdd(
                key,
                target => new Lazy<Tracked<MethodFacts?>>(
                    () =>
                    {
                        using var limitScope = AnalysisLimits.Enter(LimitsFor(functionRoot.Syntax.SyntaxTree));
                        using var dialScope = Dials.Enter();
                        using Footprint.Recording recording = Footprint.Record(out Footprint reads);
                        return new Tracked<MethodFacts?>(MethodFacts.Create(symbol, functionRoot, Build.IsPackable, current, stepLimit: null, removed, target.Needed), reads);
                    },
                    System.Threading.LazyThreadSafetyMode.ExecutionAndPublication)).Value;
            Footprint.Use(solved.Reads);
            return solved.Value;
        }

        /// <summary>Full names of the boundaries found, for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, byte> Boundaries { get; } = new(System.StringComparer.Ordinal);

        /// <summary>
        /// Guards whose UGG3101-UGG3106 is dropped because the limits area reported UGG7001 or UGG7004 for the same cause (spec 20.5,
        /// "one cause, one error"). The finishing step removes the deferred UGG3101-UGG3106 at these locations.
        /// </summary>
        public ConcurrentDictionary<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span), byte> SubsumedGuardLocations { get; } = new();

        /// <summary>Marks a guard's UGG3101-UGG3106 as covered by a limits error.</summary>
        public void SubsumeGuard(Location location)
        {
            if (location.SourceTree is { } tree)
            {
                SubsumedGuardLocations.TryAdd((tree, location.SourceSpan), value: 0);
            }
        }

        private readonly ConcurrentDictionary<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span), byte> _classOneGuards = new();
        private readonly ConcurrentDictionary<SyntaxTree, ConcurrentBag<Microsoft.CodeAnalysis.Text.TextSpan>> _classOneSpansByTree = new();
        private readonly ConcurrentDictionary<SyntaxTree, (int[] Starts, int[] Reaches)> _sortedClassOneSpans = new();

        /// <summary>
        /// Marks a guard that Class 1 reported: its narrowing diagnostic and the limits error at its bound are dropped
        /// (one cause, one error).
        /// </summary>
        public void MarkClassOneGuard(Location location)
        {
            if (location.SourceTree is { } tree)
            {
                _classOneGuards.TryAdd((tree, location.SourceSpan), value: 0);
                SubsumeGuard(location);
            }
        }

        /// <summary>Marks a guard node (including both the <c>if</c> header and condition spans) that Class 1 reported.</summary>
        public void MarkClassOneNode(SyntaxNode node, Location primaryLocation)
        {
            MarkClassOneGuard(primaryLocation);
            if (node is Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax ifStatement)
            {
                MarkClassOneGuard(ifStatement.Condition.GetLocation());
                var end = ifStatement.CloseParenToken.IsMissing || ifStatement.CloseParenToken.RawKind == 0
                    ? ifStatement.Condition.Span.End
                    : ifStatement.CloseParenToken.Span.End;
                MarkClassOneGuard(Location.Create(ifStatement.SyntaxTree, Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, end)));
            }
        }

        /// <summary>Marks a non-clamp condition part that Class 1 reported as dead so Class 7 does not also report a literal inside that dead part.</summary>
        public void MarkClassOnePart(Location location)
        {
            if (location.SourceTree is { } tree)
            {
                _classOneSpansByTree
                    .GetOrAdd(tree, static _ => new ConcurrentBag<Microsoft.CodeAnalysis.Text.TextSpan>())
                    .Add(location.SourceSpan);
            }
        }

        /// <summary>True when Class 1 reported the guard at this location.</summary>
        public bool IsClassOneGuard(Location location) =>
            location.SourceTree is { } tree && _classOneGuards.ContainsKey((tree, location.SourceSpan));

        /// <summary>
        /// True when <paramref name="location"/> lies inside a non-clamp condition part that Class 1 already reported. Class 1 marks
        /// every part at compilation end before the limits area, which alone asks, so the parts of a tree are sorted once.
        /// </summary>
        public bool IsInsideClassOnePart(Location location)
        {
            if (location.SourceTree is not { } tree || !_classOneSpansByTree.ContainsKey(tree))
            {
                return false;
            }

            var (starts, reaches) = _sortedClassOneSpans.GetOrAdd(tree, SortedClassOneSpans);
            var found = System.Array.BinarySearch(starts, location.SourceSpan.Start);
            var last = found < 0 ? ~found - 1 : found;

            // The search may land on any of several parts that start at the same place.
            while (last >= 0 && last + 1 < starts.Length && starts[last + 1] == location.SourceSpan.Start)
            {
                last++;
            }

            // Of the parts that start no later, one holds the location when the furthest of their ends does.
            return last >= 0 && reaches[last] >= location.SourceSpan.End;
        }

        // Where each part of the tree starts, in order, and how far any part up to there reaches.
        private (int[] Starts, int[] Reaches) SortedClassOneSpans(SyntaxTree tree)
        {
            var spans = _classOneSpansByTree[tree].OrderBy(span => span.Start).ToArray();
            var reaches = new int[spans.Length];
            var furthest = 0;
            for (var index = 0; index < spans.Length; index++)
            {
                furthest = System.Math.Max(furthest, spans[index].End);
                reaches[index] = furthest;
            }

            return (spans.Select(span => span.Start).ToArray(), reaches);
        }

        /// <summary>True when the diagnostic sits at a guard whose UGG3101-UGG3106 a limits error covers.</summary>
        public bool IsSubsumedGuard(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree is { } tree && SubsumedGuardLocations.ContainsKey((tree, diagnostic.Location.SourceSpan));

        private readonly ConcurrentBag<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span)> _thrownAway = new();

        /// <summary>Marks the check of an exit UGG8001 reports: no reject, skip or drop is reported inside it.</summary>
        public void MarkThrownAway(SyntaxTree tree, Microsoft.CodeAnalysis.Text.TextSpan span) => _thrownAway.Add((tree, span));

        /// <summary>True when the diagnostic is UGG3102, UGG3105 or UGG3002 at an exit UGG8001 reports.</summary>
        public bool IsThrownAway(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree is { } tree && IsThrownAway(diagnostic.Id, tree, diagnostic.Location.SourceSpan.Start);

        /// <summary>True when UGG8001 answers <paramref name="id"/> at this place: the ID is UGG3102, UGG3105 or UGG3002 and the place is in an exit UGG8001 reports.</summary>
        public bool IsThrownAway(string id, SyntaxTree tree, int position) =>
            (string.Equals(id, DiagnosticIds.RejectWithoutOverride, StringComparison.Ordinal)
                || string.Equals(id, DiagnosticIds.SkipWithoutOverride, StringComparison.Ordinal)
                || string.Equals(id, DiagnosticIds.DropWithoutOverride, StringComparison.Ordinal))
            && _thrownAway.Any(exit => exit.Tree == tree && exit.Span.Contains(position));

        /// <summary>True for a tree UGG analyzes: one of the project's Compile items (spec 2.7).</summary>
        public bool IsAnalyzed(SyntaxTree tree) =>
            _analyzed.GetOrAdd(tree, key => Compilation.ContainsSyntaxTree(key) && BuildProperties.IsCompileItem(Options.AnalyzerConfigOptionsProvider, key));

        /// <summary>
        /// The guards and drops of one operation block, found once and shared by every area that needs them (the guard area and
        /// the loop-invariant area ask for the same block).
        /// </summary>
        public (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops) FindGuards(IOperation block, SemanticModel model, ISymbol owner)
        {
            var found = FindAll(block, model, owner);
            return (found.Guards, found.Drops);
        }

        /// <summary>As <see cref="FindGuards"/>, with the listed sites that are no guard (assertions, dispatching arms) too.</summary>
        public GuardFindings FindAll(IOperation block, SemanticModel model, ISymbol owner)
        {
            if (_guardResults.TryGetValue(block.Syntax, out Lazy<GuardFindings>? existing) && existing.IsValueCreated)
            {
                return existing.Value;
            }

            return _guardResults.GetOrAdd(
                block.Syntax,
                _ => new Lazy<GuardFindings>(
                    () => GuardFinder.FindAll(block, model, owner, Build.IsPackable, Facts),
                    System.Threading.LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }

        /// <summary>The traced narrowings of this compilation by trace (throws, logs, counts, reason, result-reason), for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, int> TracedCounts { get; } = new(System.StringComparer.Ordinal);

        /// <summary>The number of assertions (spec 2.2) found, for the summary (spec 13).</summary>
        public int AssertionCount => System.Threading.Volatile.Read(ref _assertions);

        private int _assertions;

        /// <summary>Counts one assertion.</summary>
        public void CountAssertion() => System.Threading.Interlocked.Increment(ref _assertions);

        /// <summary>The configuration types (spec 20.1), set by the limits area at the end of the compilation; empty before.</summary>
        public ImmutableHashSet<INamedTypeSymbol> ConfigurationTypes { get; set; } = ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default);

        /// <summary>The configuration types a binding API or the marker attribute proves (no deserializer); the rest of <see cref="ConfigurationTypes"/> is unproven.</summary>
        public ImmutableHashSet<INamedTypeSymbol> ProvenConfigurationTypes { get; set; } = ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default);

        /// <summary>
        /// Traceless clamps waiting for the end of the compilation: whether the clamped value is a configuration limit (and the
        /// clamp so no narrowing of its own) is known only once the configuration types are.
        /// </summary>
        public ConcurrentQueue<PendingClamp> PendingClamps { get; } = new();
    }
}
