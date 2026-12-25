using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    /// <summary>
    /// Spec 14 and the determinism gate: the same source gives the same findings on every build, whatever the thread count or
    /// the load. UGG's own analyzer source is analyzed in memory five times, with concurrent and sequential analysis, with
    /// more pool threads, and with busy threads competing for the cores; the findings, their messages, the UGG0001 summary
    /// (which carries the dial hits) and the places that hit a dial must be identical. On the whole source, each dial forced to
    /// cut also adds no Class 1 or Class 2 report. The same five variations run with both dials forced to cut, on a probe and a
    /// few real files of UGG, where every UGG6001-6003 report a cut adds names the dial that cut it. Each run has a compilation of its own, which
    /// is free to be collected before the next run starts. Run alone with <c>--filter-trait "Lane=Determinism"</c>.
    /// </summary>
    [Trait("Lane", "Determinism")]
    [Trait("Slow", "true")]
    public sealed class DeterminismLaneTests
    {
        private const string DialCutContractProbe = """
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Parameter | System.AttributeTargets.ReturnValue | System.AttributeTargets.Field | System.AttributeTargets.Property)]
                internal sealed class InRangeAttribute : System.Attribute
                {
                    public InRangeAttribute(double minimum, double maximum)
                    {
                        _ = minimum;
                        _ = maximum;
                    }
                }

                [System.AttributeUsage(System.AttributeTargets.Parameter)]
                internal sealed class PropagatesNonFiniteAttribute : System.Attribute { }
            }

            namespace UnnecessaryGuardGuard.DeterminismProbe
            {
                internal static class CutContractProbe
                {
                    private static int Step3() => 5;
                    private static int Step2() => Step3();
                    private static int Step1() => Step2();

                    private static void RequireBudget([UnnecessaryGuardGuard.InRange(0, 10)] int value) { _ = value; }

                    public static void CallBudget() => RequireBudget(Step1());

                    [return: UnnecessaryGuardGuard.InRange(0, 10)]
                    public static int ReturnBudget() => Step1();

                    private static double Scale() => 2.0;

                    public static double PropagateBudget([UnnecessaryGuardGuard.PropagatesNonFinite] double x) => x * Scale();

                    private static void RequireDepth([UnnecessaryGuardGuard.InRange(0, 10)] int value) { _ = value; }

                    public static int CallAndReturnDepth()
                    {
                        int five = 5;
                        if ((five < 0) == true)
                        {
                            RequireDepth(99);
                            return 99;
                        }

                        return 5;
                    }

                    [return: UnnecessaryGuardGuard.InRange(0, 10)]
                    public static int ReturnDepth()
                    {
                        int five = 5;
                        if ((five < 0) == true)
                        {
                            return 99;
                        }

                        return 5;
                    }

                    public static double PropagateDepth([UnnecessaryGuardGuard.PropagatesNonFinite] double x)
                    {
                        int five = 5;
                        if ((five < 0) == true)
                        {
                            return 0.0;
                        }

                        return x + 1.0;
                    }
                }
            }
            """;

        // Files of UGG that compile with no other file of it. The forced cuts run on these and the probe.
        private static readonly string[] CutSourceFiles =
        [
            "Facts/Interval.cs",
            "Facts/Engine/DotNetAssemblies.cs",
            "Limits/Provenance.cs",
            "Guards/ConstantFold.cs",
        ];

        private static readonly HarnessOptions Options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };

        // The pool's minimum holds for the whole process, so only one run at a time may set it, whichever test it belongs to.
        private static readonly SemaphoreSlim PoolSetting = new(1, 1);

        [Fact]
        public async Task FiveRunsOnUggsOwnSourceGiveTheSameFindingsAsync()
        {
            // The sequential run and the two forced cuts set nothing of the process, so they go beside the runs that do.
            var cutByBudget = Task.Run(() => RunAsync(OwnSource(), concurrent: true, busyThreads: 0, minimumThreads: null, new UggAnalyzer(crossMethodSteps: 0, refinementDepth: null)), TestContext.Current.CancellationToken);
            var cutByDepth = Task.Run(() => RunAsync(OwnSource(), concurrent: true, busyThreads: 0, minimumThreads: null, new UggAnalyzer(crossMethodSteps: null, refinementDepth: 1)), TestContext.Current.CancellationToken);

            // The places are compared with the findings, so that a run that differs names the place and not only the line with the number.
            var runs = await RunFiveVariationsAsync(OwnSource, analyzerFactory: sites => new UggAnalyzer(sites.Enqueue)).ConfigureAwait(true);

            var first = runs[0];
            Assert.Contains(first.Findings, line => line.StartsWith("UGG0001 ", StringComparison.Ordinal));
            var budgetFindings = await cutByBudget.ConfigureAwait(true);
            var depthFindings = await cutByDepth.ConfigureAwait(true);
            AssertAllRunsIdentical(runs);
            VerifyForcedCut(first.Findings, budgetFindings, "cut by cross-method budget", expectAddedContracts: false);
            VerifyForcedCut(first.Findings, depthFindings, "cut by refinement depth", expectAddedContracts: false);

            TestContext.Current.SendDiagnosticMessage(string.Create(CultureInfo.InvariantCulture, $"Determinism lane: {runs.Count} runs, {first.Findings.Count} lines each, identical."));
        }

        [Fact]
        public async Task FiveRunsWithCutContractsGiveTheSameFindingsAsync()
        {
            Assert.Empty(AnalyzerHarness.CompilerErrors(CutSource()));
            var runs = await RunFiveVariationsAsync(CutSource, analyzerFactory: _ => new UggAnalyzer(crossMethodSteps: 0, refinementDepth: 1)).ConfigureAwait(true);

            var first = runs[0];
            Assert.Contains(first.Findings, line => line.StartsWith("UGG0001 ", StringComparison.Ordinal) && line.Contains("dial hits:", StringComparison.Ordinal));
            Assert.Contains(first.Findings, line => line.StartsWith("UGG6001 ", StringComparison.Ordinal));
            Assert.Contains(first.Findings, line => line.StartsWith("UGG6002 ", StringComparison.Ordinal));
            Assert.Contains(first.Findings, line => line.StartsWith("UGG6003 ", StringComparison.Ordinal));
            AssertAllRunsIdentical(runs);
        }

        [Fact]
        public async Task ACutOffAddsNoClassOneOrTwoAndNamesTheDialOnContractsAsync()
        {
            Assert.Empty(AnalyzerHarness.CompilerErrors(CutSource()));
            var full = await RunAsync(CutSource(), concurrent: true, busyThreads: 0, minimumThreads: null).ConfigureAwait(true);
            await VerifyForcedCutAsync(CutSource, full, new UggAnalyzer(crossMethodSteps: 0, refinementDepth: null), "cut by cross-method budget", expectAddedContracts: true).ConfigureAwait(true);
            await VerifyForcedCutAsync(CutSource, full, new UggAnalyzer(crossMethodSteps: null, refinementDepth: 1), "cut by refinement depth", expectAddedContracts: true).ConfigureAwait(true);
        }

        private static async Task VerifyForcedCutAsync(
            Func<CSharpCompilation> source,
            IReadOnlyList<string> full,
            DiagnosticAnalyzer cutAnalyzer,
            string expectedDialReason,
            bool expectAddedContracts)
        {
            var cut = await RunAsync(source(), concurrent: true, busyThreads: 0, minimumThreads: null, cutAnalyzer).ConfigureAwait(true);
            VerifyForcedCut(full, cut, expectedDialReason, expectAddedContracts);
        }

        private static void VerifyForcedCut(IReadOnlyList<string> full, IReadOnlyList<string> cut, string expectedDialReason, bool expectAddedContracts)
        {
            var added = cut.Where(line => !line.StartsWith("UGG0001 ", StringComparison.Ordinal)).Except(full, StringComparer.Ordinal).ToList();
            var addedClassOneOrTwo = added
                .Where(line => line.StartsWith("UGG100", StringComparison.Ordinal) || line.StartsWith("UGG200", StringComparison.Ordinal))
                .ToList();
            Assert.True(addedClassOneOrTwo.Count == 0, "Class 1 or Class 2 reports added by forced cut (" + expectedDialReason + "):\n" + string.Join("\n", addedClassOneOrTwo.Take(20)));

            var addedContracts = added.Where(line => line.StartsWith("UGG600", StringComparison.Ordinal)).ToList();
            if (expectAddedContracts)
            {
                Assert.NotEmpty(addedContracts);
            }

            var unnamedContracts = addedContracts.Where(line => !line.Contains(expectedDialReason, StringComparison.Ordinal)).ToList();
            Assert.True(unnamedContracts.Count == 0, "Added UGG600x reports without dial reason '" + expectedDialReason + "':\n" + string.Join("\n", unnamedContracts));
        }

        private static async Task<List<(string Name, IReadOnlyList<string> Findings)>> RunFiveVariationsAsync(
            Func<CSharpCompilation> source,
            Func<ConcurrentQueue<NarrowingSite>, DiagnosticAnalyzer> analyzerFactory)
        {
            var variations = new (string Name, bool Concurrent, int BusyThreads, int? MinimumThreads)[]
            {
                ("concurrent", true, 0, null),
                ("sequential", false, 0, null),
                ("concurrent, 32 pool threads", true, 0, 32),
                ("concurrent under load", true, Environment.ProcessorCount, null),
                ("sequential under load", false, Environment.ProcessorCount, null),
            };

            async Task<(string Name, IReadOnlyList<string> Findings)> RunVariationAsync((string Name, bool Concurrent, int BusyThreads, int? MinimumThreads) variation)
            {
                var sites = new ConcurrentQueue<NarrowingSite>();
                var findings = await RunAsync(source(), variation.Concurrent, variation.BusyThreads, variation.MinimumThreads, analyzerFactory(sites)).ConfigureAwait(false);
                var places = sites.Where(site => site.Dial is not null)
                    .Select(site => string.Create(CultureInfo.InvariantCulture, $"dial {site.Dial!.DialName} {site.Dial.Location.GetLineSpan()}"))
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(line => line, StringComparer.Ordinal);
                return (variation.Name, findings.Concat(places).ToList());
            }

            // The sequential run depends on nothing of the process: it goes beside the others. Those that set the pool or load the
            // machine stay one after another.
            var sequential = Task.Run(() => RunVariationAsync(variations[1]), TestContext.Current.CancellationToken);
            var runs = new List<(string Name, IReadOnlyList<string> Findings)>();
            foreach (var variation in variations.Where((_, index) => index != 1))
            {
                runs.Add(await RunVariationAsync(variation).ConfigureAwait(false));
            }

            runs.Insert(1, await sequential.ConfigureAwait(false));
            return runs;
        }

        private static void AssertAllRunsIdentical(List<(string Name, IReadOnlyList<string> Findings)> runs)
        {
            var first = runs[0];
            foreach (var run in runs.Skip(1))
            {
                var missing = first.Findings.Except(run.Findings, StringComparer.Ordinal).ToList();
                var extra = run.Findings.Except(first.Findings, StringComparer.Ordinal).ToList();
                Assert.True(
                    first.Findings.SequenceEqual(run.Findings, StringComparer.Ordinal),
                    $"run '{run.Name}' differs from run '{first.Name}':\nonly in '{first.Name}': {string.Join("\n  ", missing)}\nonly in '{run.Name}': {string.Join("\n  ", extra)}");
            }
        }

        private static async Task<IReadOnlyList<string>> RunAsync(Compilation compilation, bool concurrent, int busyThreads, int? minimumThreads, DiagnosticAnalyzer? analyzer = null)
        {
            // The run before this one is over, so its compilation and everything bound on it can go now.
            GC.Collect();
            if (minimumThreads is not null)
            {
                await PoolSetting.WaitAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            }

            ThreadPool.GetMinThreads(out var workers, out var ports);
            using var stop = new CancellationTokenSource();
            var busy = Enumerable.Range(0, busyThreads).Select(_ => Task.Factory.StartNew(() => Spin(stop.Token), stop.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToList();
            try
            {
                if (minimumThreads is { } minimum)
                {
                    ThreadPool.SetMinThreads(minimum, ports);
                }

                var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, Options), null, concurrent, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var diagnostics = await compilation.WithAnalyzers(ImmutableArray.Create(analyzer ?? new UggAnalyzer()), options)
                    .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
                AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
                return diagnostics
                    .Select(d => string.Create(CultureInfo.InvariantCulture, $"{d.Id} {d.Severity} {d.Location.SourceTree?.FilePath}:{d.Location.SourceSpan.Start}-{d.Location.SourceSpan.End} {d.GetMessage(CultureInfo.InvariantCulture)}"))
                    .OrderBy(line => line, StringComparer.Ordinal)
                    .ToList();
            }
            finally
            {
                // A run that set nothing restores nothing: what it read may be another run's setting.
                if (minimumThreads is not null)
                {
                    ThreadPool.SetMinThreads(workers, ports);
                    _ = PoolSetting.Release();
                }

                await stop.CancelAsync().ConfigureAwait(false);
                await Task.WhenAll(busy).ConfigureAwait(false);
            }
        }

        private static void Spin(CancellationToken token)
        {
            var x = 0L;
            while (!token.IsCancellationRequested)
            {
                x = unchecked((x * 6364136223846793005L) + 1442695040888963407L);
            }

            GC.KeepAlive(x);
        }

        // The source is the same for every run by definition, so it is read and parsed once: the analyzer keeps nothing by syntax
        // tree. The references are not shared. Runs given the same reference objects get the same framework symbols, and the
        // analyzer has static tables keyed by symbol, so a later run would read what an earlier one worked out and the runs
        // would no longer be independent.
        private static readonly Lazy<ImmutableArray<SyntaxTree>> OwnTrees = new(ParseOwnSource);

        // The analyzer project's own source, compiled in memory against the assemblies this test process runs on.
        private static CSharpCompilation OwnSource() => Compile(OwnTrees.Value);

        private static ImmutableArray<SyntaxTree> ParseOwnSource()
        {
            var root = SourceRoot();
            var skipped = new[] { Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar };
            var sources = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(path => !skipped.Any(part => path.Contains(part, StringComparison.Ordinal)))
                .OrderBy(path => path, StringComparer.Ordinal);
            return sources.Select(path => Parse(root, path)).ToImmutableArray();
        }

        private static CSharpCompilation CutSource()
        {
            var root = SourceRoot();
            var trees = CutSourceFiles.Select(file => Parse(root, Path.Combine(root, file))).ToList();
            trees.Add(CSharpSyntaxTree.ParseText(DialCutContractProbe, new CSharpParseOptions(LanguageVersion.Latest), "DeterminismProbe/CutContractProbe.cs", encoding: null, TestContext.Current.CancellationToken));
            return Compile(trees);
        }

        private static string SourceRoot() => Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard");

        private static SyntaxTree Parse(string root, string path)
            => CSharpSyntaxTree.ParseText(File.ReadAllText(path), new CSharpParseOptions(LanguageVersion.Latest), path.Substring(root.Length + 1).Replace('\\', '/'), encoding: null, TestContext.Current.CancellationToken);

        private static ImmutableArray<MetadataReference> OwnReferences()
            => ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => !string.Equals(Path.GetFileNameWithoutExtension(path), "UnnecessaryGuardGuard", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
                .ToImmutableArray();

        private static CSharpCompilation Compile(IEnumerable<SyntaxTree> trees)
        {
            var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true);
            return CSharpCompilation.Create("UnnecessaryGuardGuard", trees, OwnReferences(), options);
        }
    }
}
