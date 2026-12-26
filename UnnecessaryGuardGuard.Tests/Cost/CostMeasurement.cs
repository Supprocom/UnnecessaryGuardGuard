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
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.NullSafety;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Typing;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>Times the compiler alone and UggAnalyzer in rotated rounds, and each area once, on one generated code base, in one process, after a warm-up.</summary>
    internal sealed class CostMeasurement
    {
        private const int Rounds = 5;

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
        public async Task<(string Report, int CompilerErrors, int Findings, double AddedOverCompile)> RunAsync(CancellationToken cancellationToken)
        {
            using (await HeavyTestGate.AcquireAsync(cancellationToken).ConfigureAwait(false))
            {
                return await RunCoreAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task<(string Report, int CompilerErrors, int Findings, double AddedOverCompile)> RunCoreAsync(CancellationToken cancellationToken)
        {
            // Warm-up: one compile and one full analyzer run, so JIT and first-use costs are not in the numbers.
            Fresh().GetDiagnostics(cancellationToken);
            await TimeAnalyzerAsync(new UggAnalyzer(), cancellationToken).ConfigureAwait(false);

            // Compile only (A) and the analyzer run (B, which compiles too) in rotation, compared pair by pair.
            var pairs = new TimedPairs();
            var errors = 0;
            (TimeSpan Wall, TimeSpan Execution, int Findings) whole = default;
            for (var round = 0; round < Rounds; round++)
            {
                GC.Collect();
                var (compileWall, compileCpu, roundErrors) = MeasureCompileRound(cancellationToken);
                errors = roundErrors;

                GC.Collect();
                var cpuBefore = TimedPairs.OwnCpuSeconds();
                whole = await TimeAnalyzerAsync(new UggAnalyzer(), cancellationToken).ConfigureAwait(false);
                var analyzerCpu = TimedPairs.OwnCpuSeconds() - cpuBefore;
                pairs.Add(compileWall, whole.Wall.TotalSeconds, compileCpu, analyzerCpu);
            }

            var addedOverCompile = pairs.MedianOf((compileWall, analyzerWall) => (analyzerWall - compileWall) / compileWall);
            var report = new StringBuilder();
            report.Append(pairs.Describe("compile only (GetDiagnostics, no analyzer)", "with UggAnalyzer (GetAnalyzerDiagnosticsAsync)"));
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer added wall time over compile only, median of per-pair (with - compile) / compile: {addedOverCompile:F2}x; {errors} compiler errors");
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer execution time of the last round (telemetry, summed over threads): {Ms(whole.Execution)} ms");
            report.AppendLine(CultureInfo.InvariantCulture, $"UggAnalyzer findings: {whole.Findings}");
            var compileWallMinimum = TimeSpan.FromSeconds(pairs.MinimumA);

            await TimeAreasAsync(report, compileWallMinimum, cancellationToken).ConfigureAwait(false);
            return (report.ToString(), errors, whole.Findings, addedOverCompile);
        }

        private (double WallSeconds, double CpuSeconds, int Errors) MeasureCompileRound(CancellationToken cancellationToken)
        {
            var cpuBefore = TimedPairs.OwnCpuSeconds();
            var compile = Stopwatch.StartNew();
            var diagnostics = Fresh().GetDiagnostics(cancellationToken);
            compile.Stop();
            var compileCpu = TimedPairs.OwnCpuSeconds() - cpuBefore;
            var errors = diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error);
            return (compile.Elapsed.TotalSeconds, compileCpu, errors);
        }

        private async Task TimeAreasAsync(StringBuilder report, TimeSpan compileWallMinimum, CancellationToken cancellationToken)
        {
            var areas = new (string Name, Func<UggArea[]> Create, bool Finish)[]
            {
                ("GuardArea", () => new UggArea[] { new GuardArea() }, false),
                ("LoopInvariantArea", () => new UggArea[] { new LoopInvariantArea() }, false),
                ("PlacementArea", () => new UggArea[] { new PlacementArea() }, false),
                ("LimitsArea", () => new UggArea[] { new LimitsArea() }, false),
                ("TypingArea", () => new UggArea[] { new TypingArea() }, false),
                ("NullSafetyArea", () => new UggArea[] { new NullSafetyArea() }, false),
                ("Finish only", () => Array.Empty<UggArea>(), true),
                ("rule Dereference", () => Rule((c, st) => new DereferenceRules(st).Register(c)), false),
                ("rule Write", () => Rule((c, st) => new WriteRules(st).Register(c)), false),
                ("rule ConstructorExit", () => Rule((c, st) => new ConstructorExitRules(st).Register(c)), false),
                ("rule DynamicDispatch", () => Rule((c, st) => new DynamicDispatchRules(st, new TypingSymbols(st.Compilation)).Register(c)), false),
                ("rule UntypedRead", () => Rule((c, st) =>
                {
                    var carriers = new Carriers();
                    new UntypedReadRules(st, new TypingSymbols(st.Compilation), carriers, new ForeignSignatures(st, carriers)).Register(c);
                }), false),
                ("rule TypeChecking", () => Rule((c, st) => new TypeCheckingRules(st).Register(c)), false),
            };
            foreach (var (name, create, finish) in areas)
            {
                GC.Collect();
                var alone = await TimeAnalyzerAsync(new AreaProbeAnalyzer(create, finish), cancellationToken).ConfigureAwait(false);
                report.AppendLine(CultureInfo.InvariantCulture, $"  area {name}, one run: wall {Ms(alone.Wall)} ms ({Percent(alone.Wall, compileWallMinimum)} of the minimum compile-only wall), execution {Ms(alone.Execution)} ms, findings {alone.Findings}");
            }
        }

        private static UggArea[] Rule(Action<CompilationStartAnalysisContext, UggCompilationState> register) => new UggArea[] { new DelegateArea(register) };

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
            AnalyzerHarness.FailOnAnalyzerCrash(findings);
            wall.Stop();
            var telemetry = await withAnalyzers.GetAnalyzerTelemetryInfoAsync(analyzer, cancellationToken).ConfigureAwait(false);
            return (wall.Elapsed, telemetry.ExecutionTime, findings.Length);
        }

        private static string Ms(TimeSpan time) => time.TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture);

        private static string Percent(TimeSpan part, TimeSpan whole) =>
            (100.0 * part.TotalMilliseconds / whole.TotalMilliseconds).ToString("F1", CultureInfo.InvariantCulture) + "%";
    }
}
