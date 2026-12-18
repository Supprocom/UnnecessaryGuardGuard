using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>Whether <c>Compilation.GetSemanticModel</c> inside an analyzer returns the analyzer driver's own (shared) model.</summary>
    public sealed class ModelSharingTests
    {
        [Fact]
        public async Task CompilationGetSemanticModelIsTheDriversSharedModelAsync()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, "class C { void M(string? s) { var n = s.Length; } }");
            var probe = new SharingProbe();
            var withAnalyzers = compilation.WithAnalyzers(
                ImmutableArray.Create<DiagnosticAnalyzer>(probe),
                new CompilationWithAnalyzersOptions(new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty), null, concurrentAnalysis: false, logAnalyzerExecutionTime: false));

            AnalyzerHarness.FailOnAnalyzerCrash(await withAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(true));

            Assert.True(probe.Ran, "the probe action did not run");
            Assert.True(probe.SameCompilation, "the action context model belongs to another Compilation object than the one analyzers are given");
            Assert.True(probe.RepeatedCallsAgree, "two Compilation.GetSemanticModel calls returned different models");
            Assert.True(probe.Shared, "Compilation.GetSemanticModel returned a model other than the one the driver passed to the action");
        }

        private sealed class SharingProbe : DiagnosticAnalyzer
        {
            public bool Ran { get; private set; }

            public bool Shared { get; private set; }

            public bool SameCompilation { get; private set; }

            public bool RepeatedCallsAgree { get; private set; }

            private static readonly DiagnosticDescriptor Unused = new("TST0001", "t", "m", "c", DiagnosticSeverity.Warning, true);

            public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Unused);

            public override void Initialize(AnalysisContext context) =>
                context.RegisterSyntaxNodeAction(
                    node =>
                    {
                        Ran = true;
                        var compilation = node.SemanticModel.Compilation;
                        SameCompilation = ReferenceEquals(compilation, node.SemanticModel.Compilation);
                        RepeatedCallsAgree = ReferenceEquals(compilation.GetSemanticModel(node.Node.SyntaxTree), compilation.GetSemanticModel(node.Node.SyntaxTree));
                        Shared = ReferenceEquals(node.SemanticModel, node.SemanticModel.Compilation.GetSemanticModel(node.Node.SyntaxTree));
                    },
                    SyntaxKind.MethodDeclaration);
        }
    }
}
