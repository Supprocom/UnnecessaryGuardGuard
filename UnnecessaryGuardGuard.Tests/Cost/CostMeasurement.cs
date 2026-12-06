using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassTwo;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.NullSafety;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Typing;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>Times the compiler alone and UggAnalyzer (whole and area by area) on one generated code base, in one process, after a warm-up.</summary>
    internal sealed class CostMeasurement
    {
        private readonly ImmutableArray<SyntaxTree> _trees;
        private readonly ImmutableArray<MetadataReference> _references;
        private readonly CSharpCompilationOptions _options;
        private readonly AnalyzerOptions _analyzerOptions;

        public CostMeasurement(GeneratedSource source)
        {
            var seed = AnalyzerHarness.Compile(HarnessOptions.Default, source.Files.ToArray());
            _trees = ImmutableArray.CreateRange(seed.SyntaxTrees);
            _references = ImmutableArray.CreateRange(seed.References);
            _options = (CSharpCompilationOptions)seed.Options;
            _analyzerOptions = CreateAnalyzerOptions();
        }

        /// <summary>The measured numbers as report lines.</summary>
        public async Task<(string Report, int CompilerErrors, int Findings)> RunAsync(CancellationToken cancellationToken)
        {
            // Warm-up: one compile and one full analyzer run, so JIT and first-use costs are not in the numbers.
            Fresh().GetDiagnostics(cancellationToken);
            await TimeAnalyzerAsync(new UggAnalyzer(), cancellationToken).ConfigureAwait(false);

            GC.Collect();
            var compile = Stopwatch.StartNew();
            var diagnostics = Fresh().GetDiagnostics(cancellationToken);
            compile.Stop();
            var errors = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);

            GC.Collect();
            var whole = await TimeAnalyzerAsync(new UggAnalyzer(), cancellationToken).ConfigureAwait(false);

            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"compile only (GetDiagnostics, no analyzer): {Ms(compile.Elapsed)} ms, {errors} compiler errors");
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer wall (GetAnalyzerDiagnosticsAsync): {Ms(whole.Wall)} ms = {Percent(whole.Wall, compile.Elapsed)} of compile");
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer execution time (telemetry, summed over threads): {Ms(whole.Execution)} ms = {Percent(whole.Execution, compile.Elapsed)} of compile");
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer findings: {whole.Findings}");

            var areas = new (string Name, Func<UggArea[]> Create, bool Finish)[]
            {
                ("GuardArea", () => new UggArea[] { new GuardArea() }, false),
                ("LoopInvariantArea", () => new UggArea[] { new LoopInvariantArea() }, false),
                ("TypingArea", () => new UggArea[] { new TypingArea() }, false),
                ("NullSafetyArea", () => new UggArea[] { new NullSafetyArea() }, false),
                ("Finish only", () => Array.Empty<UggArea>(), true),
            };
            foreach (var (name, create, finish) in areas)
            {
                GC.Collect();
                var alone = await TimeAnalyzerAsync(new AreaProbeAnalyzer(create, finish), cancellationToken).ConfigureAwait(false);
                report.AppendLine(CultureInfo.InvariantCulture, $"  area {name}: wall {Ms(alone.Wall)} ms ({Percent(alone.Wall, compile.Elapsed)}), execution {Ms(alone.Execution)} ms ({Percent(alone.Execution, compile.Elapsed)}), findings {alone.Findings}");
            }

            return (report.ToString(), errors, whole.Findings);
        }

        private static AnalyzerOptions CreateAnalyzerOptions()
        {
            var global = ImmutableDictionary<string, string>.Empty
                .Add(BuildProperties.TargetsVersionKey, "0.1.0")
                .Add(BuildProperties.IsPackableKey, "false")
                .Add(BuildProperties.IsTestProjectKey, "false")
                .Add(BuildProperties.ProjectReferenceAssembliesKey, string.Empty);
            var compileItem = ImmutableDictionary<string, string>.Empty.Add(BuildProperties.CompileItemKey, "true");
            return new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, new TestOptionsProvider(global, compileItem, new HashSet<SyntaxTree>(), ImmutableDictionary<string, string>.Empty));
        }

        private CSharpCompilation Fresh() => CSharpCompilation.Create("CostAssembly", _trees, _references, _options);

        private async Task<(TimeSpan Wall, TimeSpan Execution, int Findings)> TimeAnalyzerAsync(DiagnosticAnalyzer analyzer, CancellationToken cancellationToken)
        {
            var withAnalyzers = Fresh().WithAnalyzers(
                ImmutableArray.Create(analyzer),
                new CompilationWithAnalyzersOptions(_analyzerOptions, null, concurrentAnalysis: true, logAnalyzerExecutionTime: true, reportSuppressedDiagnostics: false));
            var wall = Stopwatch.StartNew();
            var findings = await withAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
            wall.Stop();
            var telemetry = await withAnalyzers.GetAnalyzerTelemetryInfoAsync(analyzer, cancellationToken).ConfigureAwait(false);
            return (wall.Elapsed, telemetry.ExecutionTime, findings.Length);
        }

        private static string Ms(TimeSpan time) => time.TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture);

        private static string Percent(TimeSpan part, TimeSpan whole) =>
            (100.0 * part.TotalMilliseconds / whole.TotalMilliseconds).ToString("F1", CultureInfo.InvariantCulture) + "%";
    }
}
