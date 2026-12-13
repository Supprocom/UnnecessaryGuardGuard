using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Facts.CrossMethod;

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
            RouteMode proofMode = RouteMode.Strict)
        {
            ProofMode = proofMode;
            SiteObserver = siteObserver;
            Compilation = compilation;
            Options = options;
            Build = build;
            Overrides = overrides;
            RefinementDepth = refinementDepth ?? Budgets.RefinementDepth;
            Sink = new UggDiagnosticSink(overrides, new SeverityPolicy(compilation, options.AnalyzerConfigOptionsProvider, build));
            Facts = new CompilationFacts(compilation, build.IsPackable, crossMethodSteps ?? Budgets.CrossMethodSteps, RefinementDepth);
        }

        public Compilation Compilation { get; }

        /// <summary>What the Class 1 proof takes as fact about the routes; <see cref="RouteMode.Strict"/> in a build (tests ask the others).</summary>
        public RouteMode ProofMode { get; }

        private readonly ConcurrentDictionary<RouteMode, CompilationFacts> _factsByMode = new();

        /// <summary>The cross-method facts under a mode: one instance per mode, sharing the bodies and the call index.</summary>
        public CompilationFacts FactsFor(RouteMode mode) => _factsByMode.GetOrAdd(mode, key => Facts.ForMode(key));

        public int RefinementDepth { get; }

        public AnalyzerOptions Options { get; }

        public BuildProperties Build { get; }

        public IOverrideIndex Overrides { get; }

        public UggDiagnosticSink Sink { get; }

        /// <summary>Told of every narrowing and what became of it, at the end of the compilation (for <c>ugg report --sites</c>); null in a build.</summary>
        public Action<NarrowingSite>? SiteObserver { get; }

        /// <summary>How often each dial was reached in this compilation (spec 14).</summary>
        public DialHits Dials { get; } = new();

        private readonly ConcurrentDictionary<SyntaxTree, bool> _analyzed = new();

        private readonly ConcurrentDictionary<SyntaxNode, GuardFindings> _guardResults = new();

        /// <summary>
        /// The facts that come from outside a method (callers, constructors, returns, pure predicates, throw helpers);
        /// pass it to <c>MethodFacts.Create</c> and <c>GuardFinder.Find</c>.
        /// </summary>
        public CompilationFacts Facts { get; }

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

        /// <summary>True when Class 1 reported the guard at this location.</summary>
        public bool IsClassOneGuard(Location location) =>
            location.SourceTree is { } tree && _classOneGuards.ContainsKey((tree, location.SourceSpan));

        /// <summary>True when the diagnostic sits at a guard whose UGG3101-UGG3106 a limits error covers.</summary>
        public bool IsSubsumedGuard(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree is { } tree && SubsumedGuardLocations.ContainsKey((tree, diagnostic.Location.SourceSpan));

        /// <summary>True for a tree UGG analyzes: one of the project's Compile items (spec 2.7).</summary>
        public bool IsAnalyzed(SyntaxTree tree) =>
            _analyzed.GetOrAdd(tree, key => BuildProperties.IsCompileItem(Options.AnalyzerConfigOptionsProvider, key));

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
        public GuardFindings FindAll(IOperation block, SemanticModel model, ISymbol owner) =>
            _guardResults.GetOrAdd(block.Syntax, _ => GuardFinder.FindAll(block, model, owner, Build.IsPackable, Facts));

        /// <summary>The traced narrowings of this compilation by trace (throws, returns-failure, logs, counts, reason), for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, int> TracedCounts { get; } = new(System.StringComparer.Ordinal);

        /// <summary>The number of assertions (spec 2.2) found, for the summary (spec 13).</summary>
        public int AssertionCount => System.Threading.Volatile.Read(ref _assertions);

        private int _assertions;

        /// <summary>Counts one assertion.</summary>
        public void CountAssertion() => System.Threading.Interlocked.Increment(ref _assertions);

        /// <summary>The configuration types (spec 20.1), set by the limits area at the end of the compilation; empty before.</summary>
        public ImmutableHashSet<INamedTypeSymbol> ConfigurationTypes { get; set; } = ImmutableHashSet.Create<INamedTypeSymbol>(SymbolEqualityComparer.Default);

        /// <summary>
        /// Traceless clamps waiting for the end of the compilation: whether the clamped value is a configuration limit (and the
        /// clamp so no narrowing of its own) is known only once the configuration types are.
        /// </summary>
        public ConcurrentQueue<PendingClamp> PendingClamps { get; } = new();
    }
}
