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
        {
            Compilation = compilation;
            Options = options;
            Build = build;
            Overrides = overrides;
            Sink = new UggDiagnosticSink(overrides);
            Facts = new CompilationFacts(compilation, build.IsPackable);
        }

        public Compilation Compilation { get; }

        public AnalyzerOptions Options { get; }

        public BuildProperties Build { get; }

        public IOverrideIndex Overrides { get; }

        public UggDiagnosticSink Sink { get; }

        /// <summary>
        /// The facts that come from outside a method (callers, constructors, returns, pure predicates, throw helpers);
        /// pass it to <c>MethodFacts.Create</c> and <c>GuardFinder.Find</c>.
        /// </summary>
        public CompilationFacts Facts { get; }

        /// <summary>Full names of the boundaries found, for the summary (spec 13).</summary>
        public ConcurrentDictionary<string, byte> Boundaries { get; } = new(System.StringComparer.Ordinal);

        /// <summary>True for a tree UGG analyzes: one of the project's Compile items (spec 2.7).</summary>
        public bool IsAnalyzed(SyntaxTree tree) => BuildProperties.IsCompileItem(Options.AnalyzerConfigOptionsProvider, tree);
    }
}
