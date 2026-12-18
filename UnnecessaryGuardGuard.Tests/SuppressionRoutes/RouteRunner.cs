using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    internal static class RouteRunner
    {
        public static async Task<RouteOutcome> RunAsync(RouteSetup setup, DiagnosticDescriptor descriptor, bool reportSuppressed = false)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, setup.Source);
            var errors = AnalyzerHarness.CompilerErrors(compilation);
            if (!errors.IsEmpty)
            {
                throw new InvalidOperationException("Test source does not compile:\n" + string.Join("\n", errors));
            }

            var options = (CSharpCompilationOptions)compilation.Options;
            if (setup.Options is not null)
            {
                options = setup.Options(options);
            }

            var configs = ImmutableArray.CreateBuilder<AnalyzerConfig>();
            if (setup.EditorConfig is not null)
            {
                configs.Add(AnalyzerConfig.Parse(setup.EditorConfig, "/.editorconfig"));
            }

            if (setup.GlobalConfig is not null)
            {
                configs.Add(AnalyzerConfig.Parse(setup.GlobalConfig, "/.globalconfig"));
            }

            var configSet = AnalyzerConfigSet.Create(configs.ToImmutable());
            options = options.WithSyntaxTreeOptionsProvider(new RouteOptionsProvider(configSet));
            compilation = compilation.WithOptions(options);

            var analyzers = ImmutableArray.CreateBuilder<DiagnosticAnalyzer>();
            analyzers.Add(new ProbeAnalyzer(descriptor));
            if (setup.WithSuppressor)
            {
                analyzers.Add(new ProbeSuppressor());
            }

            var analyzerOptions = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, new RouteConfigOptionsProvider(configSet));
            var withAnalyzers = compilation.WithAnalyzers(
                analyzers.ToImmutable(),
                new CompilationWithAnalyzersOptions(analyzerOptions, null, concurrentAnalysis: true, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: reportSuppressed));

            var fromAnalyzers = await withAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            AnalyzerHarness.FailOnAnalyzerCrash(fromAnalyzers);
            var fromAll = await withAnalyzers.GetAllDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            var result = await withAnalyzers.GetAnalysisResultAsync(CancellationToken.None).ConfigureAwait(false);
            return new RouteOutcome(Probe(fromAnalyzers), Probe(fromAll), Probe(result.GetAllDiagnostics()));
        }

        private static ImmutableArray<Diagnostic> Probe(ImmutableArray<Diagnostic> diagnostics) =>
            diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal)).ToImmutableArray();
    }
}
