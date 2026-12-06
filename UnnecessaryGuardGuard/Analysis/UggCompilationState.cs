using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Shared state for one compilation, created at compilation start.</summary>
    internal sealed class UggCompilationState
    {
        public UggCompilationState(Compilation compilation, AnalyzerOptions options, BuildProperties build, IOverrideIndex overrides)
        {
            Compilation = compilation;
            Options = options;
            Build = build;
            Overrides = overrides;
            Sink = new UggDiagnosticSink(overrides);
        }

        public Compilation Compilation { get; }

        public AnalyzerOptions Options { get; }

        public BuildProperties Build { get; }

        public IOverrideIndex Overrides { get; }

        public UggDiagnosticSink Sink { get; }

        private readonly ConcurrentDictionary<SyntaxTree, bool> _analyzed = new();

        private readonly ConcurrentDictionary<SyntaxNode, (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops)> _guardResults = new();

        /// <summary>Full names of the boundaries found, for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, byte> Boundaries { get; } = new(System.StringComparer.Ordinal);

        /// <summary>True for a tree UGG analyzes: one of the project's Compile items (spec 2.7).</summary>
        public bool IsAnalyzed(SyntaxTree tree) =>
            _analyzed.GetOrAdd(tree, static (key, options) => BuildProperties.IsCompileItem(options.AnalyzerConfigOptionsProvider, key), Options);

        /// <summary>
        /// The guards and drops of one operation block, found once and shared by every area that needs them (the guard area and
        /// the loop-invariant area ask for the same block).
        /// </summary>
        public (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops) FindGuards(IOperation block, SemanticModel model, ISymbol owner) =>
            _guardResults.GetOrAdd(block.Syntax, static (_, args) => GuardFinder.Find(args.Block, args.Model, args.Owner, args.IsPackable), (Block: block, Model: model, Owner: owner, Build.IsPackable));
    }
}
