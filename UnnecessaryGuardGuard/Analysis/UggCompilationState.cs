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
        public UggCompilationState(Compilation compilation, AnalyzerOptions options, BuildProperties build, IOverrideIndex overrides)
            : this(compilation, options, build, overrides, CompilationFacts.TimeCap)
        {
        }

        /// <summary>As the public form, with the wall time the cross-method facts may use (a test makes it tiny).</summary>
        internal UggCompilationState(Compilation compilation, AnalyzerOptions options, BuildProperties build, IOverrideIndex overrides, System.TimeSpan factsTimeCap)
        {
            Compilation = compilation;
            Options = options;
            Build = build;
            Overrides = overrides;
            Sink = new UggDiagnosticSink(overrides);
            Facts = new CompilationFacts(compilation, build.IsPackable, factsTimeCap);
        }

        public Compilation Compilation { get; }

        public AnalyzerOptions Options { get; }

        public BuildProperties Build { get; }

        public IOverrideIndex Overrides { get; }

        public UggDiagnosticSink Sink { get; }

        private readonly ConcurrentDictionary<SyntaxTree, bool> _analyzed = new();

        private readonly ConcurrentDictionary<SyntaxNode, (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops)> _guardResults = new();

        /// <summary>
        /// The facts that come from outside a method (callers, constructors, returns, pure predicates, throw helpers);
        /// pass it to <c>MethodFacts.Create</c> and <c>GuardFinder.Find</c>.
        /// </summary>
        public CompilationFacts Facts { get; }

        /// <summary>Full names of the boundaries found, for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, byte> Boundaries { get; } = new(System.StringComparer.Ordinal);

        /// <summary>
        /// Guards whose UGG3001 is dropped because the limits area reported UGG7001 or UGG7004 for the same cause (spec 20.5,
        /// "one cause, one error"). The finishing step removes the deferred UGG3001 at these locations.
        /// </summary>
        public ConcurrentDictionary<(SyntaxTree Tree, Microsoft.CodeAnalysis.Text.TextSpan Span), byte> SubsumedGuardLocations { get; } = new();

        /// <summary>Marks a guard's UGG3001 as covered by a limits error.</summary>
        public void SubsumeGuard(Location location)
        {
            if (location.SourceTree is { } tree)
            {
                SubsumedGuardLocations.TryAdd((tree, location.SourceSpan), value: 0);
            }
        }

        /// <summary>True when the diagnostic sits at a guard whose UGG3001 a limits error covers.</summary>
        public bool IsSubsumedGuard(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree is { } tree && SubsumedGuardLocations.ContainsKey((tree, diagnostic.Location.SourceSpan));

        /// <summary>True for a tree UGG analyzes: one of the project's Compile items (spec 2.7).</summary>
        public bool IsAnalyzed(SyntaxTree tree) =>
            _analyzed.GetOrAdd(tree, key => BuildProperties.IsCompileItem(Options.AnalyzerConfigOptionsProvider, key));

        /// <summary>
        /// The guards and drops of one operation block, found once and shared by every area that needs them (the guard area and
        /// the loop-invariant area ask for the same block).
        /// </summary>
        public (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops) FindGuards(IOperation block, SemanticModel model, ISymbol owner) =>
            _guardResults.GetOrAdd(block.Syntax, _ => GuardFinder.Find(block, model, owner, Build.IsPackable, Facts));
    }
}
