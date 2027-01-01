using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Limits;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    /// <summary>
    /// Spec 14 and the determinism gate: the same source gives the same findings on every build, whatever the thread count or
    /// the load. UGG's own analyzer source is analyzed concurrently and sequentially, and with each dial forced to cut; an input
    /// on which every rule reports is analyzed under five thread settings; a smaller one under the same five with both dials
    /// forced to cut. Findings, messages, the UGG0001 summary (which carries the dial hits) and the places that hit a dial must be
    /// identical, and a forced cut adds no Class 1 or Class 2 report. Each run has a compilation of its own, which is free to be
    /// collected before the next run starts. Run alone with <c>--filter-trait "Lane=Determinism"</c>.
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

        /// <summary>
        /// UGG's own source in two drivers. The first analyzes concurrently with a raised pool minimum. It has no busy threads: on
        /// a source this large they spin for as long as the run lasts and take that time from the analysis; they disturb the five
        /// settings of the small input. The second analyzes sequentially with three copies of UGG: as it is, and with each dial
        /// forced to cut. A driver binds every body once for all its analyzers, and each copy is a load of the assembly of its own,
        /// so that none reads a static table another filled. What the two analyses as they are say must be identical, and a cut adds
        /// no Class 1 or Class 2 report. The five thread settings run on an input on which every rule reports.
        /// </summary>
        [Fact]
        public async Task TwoRunsOnUggsOwnSourceAndItsCutCopiesGiveTheSameFindingsAsync()
        {
            using var heavyGate = await HeavyTestGate.AcquireAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var concurrent = await RunConcurrentOwnSourceAsync().ConfigureAwait(true);
            ReclaimMemory();
            var (asItIs, budget, depth) = await RunCopiesAsync().ConfigureAwait(true);
            ReclaimMemory();

            var runs = new List<(string Name, IReadOnlyList<string> Findings)>
            {
                ("concurrent, 32 pool threads", concurrent),
                ("sequential", asItIs),
            };
            Assert.Contains(runs[0].Findings, line => line.StartsWith("UGG0001 ", StringComparison.Ordinal));
            AssertAllRunsIdentical(runs);
            VerifyForcedCut(runs[1].Findings, budget, "cut by cross-method budget", expectAddedContracts: false);
            VerifyForcedCut(runs[1].Findings, depth, "cut by refinement depth", expectAddedContracts: false);
        }

        /// <summary>
        /// UGG's own source analyzed sequentially with its syntax trees and path prefixes in forward order and then in reverse order.
        /// Every diagnostic line (ID, file, line, severity, text), including UGG0001 and dial places, must be identical.
        /// </summary>
        [Fact]
        public async Task ForwardAndReversedOwnSourceGiveTheSameFindingsAsync()
        {
            using var heavyGate = await HeavyTestGate.AcquireAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var forward = await RunOwnSourceOrderAsync(backward: false).ConfigureAwait(true);
            ReclaimMemory();
            var reversed = await RunOwnSourceOrderAsync(backward: true).ConfigureAwait(true);
            ReclaimMemory();

            Assert.Contains(forward, line => line.StartsWith("UGG0001 ", StringComparison.Ordinal));
            Assert.Contains(forward, line => line.StartsWith("dial ", StringComparison.Ordinal));
            AssertAllRunsIdentical([("forward", forward), ("reversed", reversed)]);

            string[] factStateChecks =
            [
                "Facts/Engine/FactState.cs:951 ",
                "Facts/Engine/FactState.cs:993 ",
                "Facts/Engine/FactState.cs:1102 ",
            ];
            foreach (var check in factStateChecks)
            {
                bool inForward = forward.Any(line => line.StartsWith("UGG3105 ", StringComparison.Ordinal) && line.Contains(check, StringComparison.Ordinal));
                bool inReversed = reversed.Any(line => line.StartsWith("UGG3105 ", StringComparison.Ordinal) && line.Contains(check, StringComparison.Ordinal));
                Assert.Equal(inForward, inReversed);
            }
        }

        private static async Task<IReadOnlyList<string>> RunConcurrentOwnSourceAsync()
        {
            var sites = new ConcurrentQueue<NarrowingSite>();
            var findings = await RunAsync(OwnSource(), concurrent: true, minimumThreads: 32, new UggAnalyzer(sites.Enqueue)).ConfigureAwait(false);
            return findings.Concat(Places(sites.Where(site => site.Dial is not null).Select(site => (site.Dial!.DialName, site.Dial.Location)))).ToList();
        }

        private static async Task<IReadOnlyList<string>> RunOwnSourceOrderAsync(bool backward)
        {
            var compilation = Compile(ParseOwnSourceInOrder(backward));
            var sites = new ConcurrentQueue<NarrowingSite>();
            var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, Options), null, concurrentAnalysis: false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
            var diagnostics = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(sites.Enqueue)), options)
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);

            var findings = diagnostics
                .Select(OrderLine)
                .OrderBy(line => line, StringComparer.Ordinal);
            var places = sites.Where(site => site.Dial is not null)
                .Select(site => string.Create(CultureInfo.InvariantCulture, $"dial {site.Dial!.DialName} {StripOrderPrefix(site.Dial.Location.GetLineSpan().ToString())}"))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(line => line, StringComparer.Ordinal);
            return findings.Concat(places).ToList();
        }

        private static string OrderLine(Diagnostic diagnostic)
        {
            var span = diagnostic.Location.GetLineSpan();
            var file = StripOrderPrefix(span.Path);
            var line = span.StartLinePosition.Line + 1;
            var text = StripOrderPrefix(diagnostic.GetMessage(CultureInfo.InvariantCulture));
            return string.Create(CultureInfo.InvariantCulture, $"{diagnostic.Id} {file}:{line} {diagnostic.Severity} {text}");
        }

        private static string StripOrderPrefix(string value)
        {
            const int DigitCount = 5;
            if (value.Length > DigitCount && value[DigitCount] == '/')
            {
                for (int i = 0; i < DigitCount; i++)
                {
                    if (value[i] is < '0' or > '9')
                    {
                        return value;
                    }
                }

                return value.Substring(DigitCount + 1);
            }

            return value;
        }

        /// <summary>
        /// The five thread settings on the public examples, the probe and the real files of the cut test, and for every rule a
        /// canonical case or a source written here. Every rule has to report, so that each is compared.
        /// </summary>
        [Fact]
        public async Task FiveRunsWithEveryRuleReportingGiveTheSameFindingsAsync()
        {
            var trees = RuleTrees();
            var runs = await RunFiveVariationsAsync(() => Compile(trees), analyzerFactory: sites => new UggAnalyzer(sites.Enqueue)).ConfigureAwait(true);

            var reported = runs[0].Findings.Select(line => line.Split(' ')[0]).ToHashSet(StringComparer.Ordinal);
            var missing = UggDescriptors.All.Select(descriptor => descriptor.Id).Distinct(StringComparer.Ordinal)
                .Where(id => !reported.Contains(id) && !CannotReportHere.ContainsKey(id))
                .OrderBy(id => id, StringComparer.Ordinal)
                .ToList();
            Assert.True(missing.Count == 0, "no report of " + string.Join(", ", missing) + ": their thread settings are not compared");
            AssertAllRunsIdentical(runs);
        }

        // Rules that have nothing to report about a compilation made in memory, each with the reason.
        private static readonly Dictionary<string, string> CannotReportHere = new(StringComparer.Ordinal)
        {
            [DiagnosticIds.ToolInputsMissing] = "it reports a build without UGG's targets file, and these runs pass its inputs",
            [DiagnosticIds.LimitSettingRejected] = "it reports a limit setting of the build, and these runs pass none",
        };

        [Fact]
        public async Task FiveRunsWithCutContractsGiveTheSameFindingsAsync()
        {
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
            var full = await RunAsync(CutSource(), concurrent: true, minimumThreads: null, checkCompilerErrors: true).ConfigureAwait(true);
            var budget = await RunAsync(CutSource(), concurrent: true, minimumThreads: null, new UggAnalyzer(crossMethodSteps: 0, refinementDepth: null)).ConfigureAwait(true);
            var depth = await RunAsync(CutSource(), concurrent: true, minimumThreads: null, new UggAnalyzer(crossMethodSteps: null, refinementDepth: 1)).ConfigureAwait(true);
            VerifyForcedCut(full, budget, "cut by cross-method budget", expectAddedContracts: true);
            VerifyForcedCut(full, depth, "cut by refinement depth", expectAddedContracts: true);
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
            var variations = new (string Name, bool Concurrent, int? MinimumThreads)[]
            {
                ("concurrent", true, null),
                ("sequential", false, null),
                ("concurrent, 32 pool threads", true, 32),
                ("concurrent under load", true, null),
                ("sequential under load", false, null),
            };

            async Task<(string Name, IReadOnlyList<string> Findings)> RunVariationAsync(int index)
            {
                var variation = variations[index];
                var sites = new ConcurrentQueue<NarrowingSite>();
                var findings = await RunAsync(
                    source(),
                    variation.Concurrent,
                    variation.MinimumThreads,
                    analyzerFactory(sites),
                    checkCompilerErrors: index == 0).ConfigureAwait(false);
                var places = sites.Where(site => site.Dial is not null)
                    .Select(site => string.Create(CultureInfo.InvariantCulture, $"dial {site.Dial!.DialName} {site.Dial.Location.GetLineSpan()}"))
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(line => line, StringComparer.Ordinal);
                return (variation.Name, findings.Concat(places).ToList());
            }

            // Run variations one at a time so only one compilation and analyzer state is live at once.
            var first = await RunVariationAsync(0).ConfigureAwait(false);
            ReclaimMemory();
            var second = await RunVariationAsync(1).ConfigureAwait(false);
            ReclaimMemory();
            var third = await RunVariationAsync(2).ConfigureAwait(false);
            ReclaimMemory();

            using var stop = new CancellationTokenSource();
            var busy = Enumerable.Range(0, Environment.ProcessorCount)
                .Select(_ => Task.Factory.StartNew(() => Spin(stop.Token), stop.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default))
                .ToList();
            (string Name, IReadOnlyList<string> Findings) fourth;
            (string Name, IReadOnlyList<string> Findings) fifth;
            try
            {
                fourth = await RunVariationAsync(3).ConfigureAwait(false);
                ReclaimMemory();
                fifth = await RunVariationAsync(4).ConfigureAwait(false);
                ReclaimMemory();
            }
            finally
            {
                await stop.CancelAsync().ConfigureAwait(false);
                await Task.WhenAll(busy).ConfigureAwait(false);
            }

            return [first, second, third, fourth, fifth];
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

        // A load of the analyzer's assembly of its own: its statics are its own. Roslyn and everything else come from the default one.
        private sealed class Copy : AssemblyLoadContext
        {
            public Copy()
                : base("ugg-copy", isCollectible: true)
            {
                Assembly = LoadFromAssemblyPath(typeof(UggAnalyzer).Assembly.Location);
            }

            public Assembly Assembly { get; }

            public DiagnosticAnalyzer Create(Type[] parameters, object?[] arguments) =>
                (DiagnosticAnalyzer)Assembly.GetType(typeof(UggAnalyzer).FullName!, throwOnError: true)!
                    .GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, parameters)!
                    .Invoke(arguments);

            protected override Assembly? Load(AssemblyName assemblyName) => null;
        }

        private static Action<T> Keep<T>(ConcurrentQueue<object> into) => site => into.Enqueue(site!);

        private static IEnumerable<string> Places(IEnumerable<(string DialName, Location Location)> hits) =>
            hits.Select(hit => string.Create(CultureInfo.InvariantCulture, $"dial {hit.DialName} {hit.Location.GetLineSpan()}"))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(line => line, StringComparer.Ordinal);

        private static object? ValueOf(object holder, string property) => holder.GetType().GetProperty(property)!.GetValue(holder);

        private static List<string> Lines(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics
                .Select(d => string.Create(CultureInfo.InvariantCulture, $"{d.Id} {d.Severity} {d.Location.SourceTree?.FilePath}:{d.Location.SourceSpan.Start}-{d.Location.SourceSpan.End} {d.GetMessage(CultureInfo.InvariantCulture)}"))
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToList();

        // One sequential driver over one compilation with three copies of UGG; the first also says which places hit a dial.
        private static async Task<(IReadOnlyList<string> AsItIs, IReadOnlyList<string> CutByBudget, IReadOnlyList<string> CutByDepth)> RunCopiesAsync()
        {
            var compilation = OwnSource();
            var seen = new ConcurrentQueue<object>();
            var first = new Copy();
            var second = new Copy();
            var third = new Copy();
            try
            {
                var site = first.Assembly.GetType(typeof(NarrowingSite).FullName!, throwOnError: true)!;
                var observer = typeof(DeterminismLaneTests).GetMethod(nameof(Keep), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(site).Invoke(null, [seen])!;
                var asItIs = first.Create([typeof(Action<>).MakeGenericType(site)], [observer]);
                var cutByBudget = second.Create([typeof(int?), typeof(int?)], [0, null]);
                var cutByDepth = third.Create([typeof(int?), typeof(int?)], [null, 1]);

                var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, Options), null, concurrentAnalysis: false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var result = await compilation.WithAnalyzers(ImmutableArray.Create(asItIs, cutByBudget, cutByDepth), options)
                    .GetAnalysisResultAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
                AnalyzerHarness.FailOnAnalyzerCrash(result.GetAllDiagnostics());

                var hits = seen.Select(kept => ValueOf(kept, nameof(NarrowingSite.Dial))).OfType<object>()
                    .Select(dial => ((string)ValueOf(dial, "DialName")!, (Location)ValueOf(dial, "Location")!));
                var asItIsLines = Lines(result.GetAllDiagnostics(asItIs)).Concat(Places(hits)).ToList();
                var budgetLines = Lines(result.GetAllDiagnostics(cutByBudget));
                var depthLines = Lines(result.GetAllDiagnostics(cutByDepth));
                return (asItIsLines, budgetLines, depthLines);
            }
            finally
            {
                while (seen.TryDequeue(out _))
                {
                }

                first.Unload();
                second.Unload();
                third.Unload();
            }
        }

        private static void ReclaimMemory()
        {
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        }

        // The probe and the files of the cut test, the public examples, a canonical case for each rule that has one and a source
        // written here for each of the others. The test compiles them together before it runs them.
        private static ImmutableArray<SyntaxTree> RuleTrees()
        {
            Targets.MsBuildRegistration.EnsureRegistered();
            // An example that declares a namespace also declares types outside it, which another source declares too.
            var sources = PublicExamples.PublicExamplesTests.Examples
                .SelectMany(example => example.Make().Files.Values)
                .Where(source => !source.Contains("namespace ", StringComparison.Ordinal))
                .Concat(CanonicalNumbers.Select(CanonicalSource))
                .Concat(WrittenSources)
                .Append(LimitsTestSupport.Wrap(ConfiguredLimits));
            var trees = CutTrees.Value.ToList();
            trees.AddRange(sources.Select(ParseInNamespace));
            return trees.ToImmutableArray();
        }

        // By the number of a canonical case that must fire the rule: UGG1001 (0344), 1002 (0357), 1003 (1282), 1005 (1480),
        // 2001 (0353), 2002 (0365), 3002 (0762), 3103 (1335), 3104 (0252), 3105 (0324), 3106 (0254), 4002 (1247), 4003 (0352,
        // which writes '!') and 7001 (1501).
        private static readonly string[] CanonicalNumbers =
            ["0344", "0357", "1282", "1480", "0353", "0365", "0762", "1335", "0252", "0324", "0254", "1247", "0352", "1501"];

        // The source of a canonical case, taken from the test that holds it by the case's number.
        private static string CanonicalSource(string number) =>
            (string)typeof(DeterminismLaneTests).Assembly.GetTypes()
                .Where(type => string.Equals(type.Namespace, typeof(CanonicalCases.CanonicalCaseHarness).Namespace, StringComparison.Ordinal))
                .Select(type => type.GetField("Source" + number, BindingFlags.Static | BindingFlags.NonPublic))
                .Single(field => field is not null)!
                .GetRawConstantValue()!;

        // For the rules with no canonical case known by number.
        private static readonly string[] WrittenSources =
        [
            // UGG2003: a check on a member that only the boundary makes.
            """
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.All)]
                internal sealed class GuardBoundaryAttribute : System.Attribute { }
            }

            namespace RuleOutsideItsBoundary
            {
                public sealed class Widget
                {
                    public int Limit { get; }

                    private Widget(int limit) { Limit = limit; }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) => new Widget(limit);
                }

                public class C
                {
                    public void B(Widget w)
                    {
                        if (w.Limit > 100) throw new System.InvalidOperationException();
                    }
                }
            }
            """,

            // UGG3102 (a reject), 3003 (an override without its Why) and 3004 (an override nothing needs).
            """
            using System;

            internal sealed class Refusals
            {
                internal void Refuse(int x)
                {
                    if (x < 0) throw new InvalidOperationException();
                }

                internal bool Reject(string? s)
                {
                    if (s == null) return false;
                    return true;
                }

                internal void NoWhy(int x)
                {
                    // UGG override: UGG3105
                    // some other line
                    if (x < 0) return;
                }

                internal void Stale(int x)
                {
                    // UGG override: UGG3106
                    // Why: nothing is swallowed here.
                    Refuse(x);
                }
            }
            """,

            // UGG4001.
            """
            using System;

            public static class Factory
            {
                public static object? Build(Type t) => Activator.CreateInstance(t);
            }
            """,

            // UGG5001, 5002 and 5003.
            """
            public sealed class Nulls
            {
                private string _field = string.Empty;
                private string _unset;

                public Nulls(bool flag)
                {
                    if (flag)
                    {
                        _unset = "x";
                    }
                }

                public static int Member(string? text) => text.Length;

                public void Write(string? first) => _field = first;
            }
            """,

            // UGG6001, 6002 and 6003, with the attributes the cut test's probe declares.
            """
            using UnnecessaryGuardGuard;

            public static class Contracts
            {
                private static void Take([InRange(0, 10)] int v) { }

                public static void A(int k) => Take(k);

                [return: InRange(0, 3)]
                public static int G(int x) => x;

                public static float Lost([PropagatesNonFinite] float p) => 0f;
            }
            """,

            // UGG8001: a main path that throws away all its work.
            """
            using System.Collections.Generic;

            public sealed class Item
            {
                public string Name { get; set; } = string.Empty;
            }

            public sealed class Collector
            {
                private string? _last;
                private float[]? _kept;

                private void Store(string name, float[] data)
                {
                    _last = name;
                    _kept = data;
                }

                public void Collect(IReadOnlyList<Item> items, float[] data)
                {
                    string? first = null;
                    foreach (var item in items)
                    {
                        if (first is null) first = item.Name;
                        else if (first != item.Name) return;
                    }

                    if (first is not null) Store(first, data);
                }
            }
            """,
        ];

        // UGG1004, 7002, 7003 and 7004: limits around a configured value, beside the configuration type and loader of the limit tests.
        private const string ConfiguredLimits = """
            public sealed class SearchSettings { public int MaximumOperations { get; set; } = 3; }

            public void Wire(IDeserializer d, IEnumerable<int> seq, List<int> list)
            {
                var settings = d.Deserialize<SearchSettings>("");
                Build(settings.MaximumOperations);
                Build(list.Count);
                Policy(settings.MaximumOperations);
                var r = seq.Take(settings.MaximumOperations);
            }

            private void Build(int maximum)
            {
                if (maximum > 6) throw new InvalidOperationException();
            }

            private void Policy(int maximum)
            {
                if (maximum > 8) throw new InvalidOperationException();
            }

            public void CutByDefault(IEnumerable<int> seq, int n = 10)
            {
                var r = seq.Take(n);
            }

            public void Reach(Settings o, IEnumerable<int> seq)
            {
                var r = seq.Take(o.Max);
                o.Max = 5;
                var capped = Math.Min(o.Max, 6);
            }
            """;

        // A source with no namespace of its own gets one, parsed once and updated in place so that two sources may use the same type names.
        private static SyntaxTree ParseInNamespace(string source, int number)
        {
            var parseOptions = new CSharpParseOptions(LanguageVersion.Latest);
            var path = string.Create(CultureInfo.InvariantCulture, $"Rules/{number}.cs");
            var cancellation = TestContext.Current.CancellationToken;
            var tree = CSharpSyntaxTree.ParseText(source, parseOptions, path, encoding: null, cancellation);
            if (source.Contains("namespace ", StringComparison.Ordinal))
            {
                return tree;
            }

            var unit = tree.GetCompilationUnitRoot(cancellation);
            var start = unit.Usings.Count == 0 ? 0 : unit.Usings[unit.Usings.Count - 1].FullSpan.End;
            var prefix = string.Create(CultureInfo.InvariantCulture, $"namespace Rules{number}\n{{\n");
            const string Suffix = "\n}\n";
            var text = tree.GetText(cancellation);
            var updated = start == text.Length
                ? text.WithChanges(new TextChange(new TextSpan(start, 0), prefix + Suffix))
                : text.WithChanges(new[]
                {
                    new TextChange(new TextSpan(start, 0), prefix),
                    new TextChange(new TextSpan(text.Length, 0), Suffix),
                });
            return tree.WithChangedText(updated);
        }

        private static async Task<IReadOnlyList<string>> RunAsync(
            Compilation compilation,
            bool concurrent,
            int? minimumThreads,
            DiagnosticAnalyzer? analyzer = null,
            bool checkCompilerErrors = false)
        {
            if (minimumThreads is not null)
            {
                await PoolSetting.WaitAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            }

            ThreadPool.GetMinThreads(out var workers, out var ports);
            try
            {
                if (minimumThreads is { } minimum)
                {
                    ThreadPool.SetMinThreads(minimum, ports);
                }

                var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, Options), null, concurrent, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create(analyzer ?? new UggAnalyzer()), options);
                ImmutableArray<Diagnostic> diagnostics;
                if (checkCompilerErrors)
                {
                    var all = await withAnalyzers.GetAllDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
                    var compilerErrors = all.Where(d => d.Id.StartsWith("CS", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Error).ToImmutableArray();
                    Assert.Empty(compilerErrors);
                    diagnostics = all.Where(d => !d.Id.StartsWith("CS", StringComparison.Ordinal)).ToImmutableArray();
                }
                else
                {
                    diagnostics = await withAnalyzers.GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
                }

                AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
                return Lines(diagnostics);
            }
            finally
            {
                // A run that set nothing restores nothing: what it read may be another run's setting.
                if (minimumThreads is not null)
                {
                    ThreadPool.SetMinThreads(workers, ports);
                    _ = PoolSetting.Release();
                }
            }
        }

        // A turn of work and a longer pause, over and over: it takes a core away from the analysis at moments of its own, which is
        // what disturbs the scheduling, for a fraction of the processor time of a thread that never stops.
        private static void Spin(CancellationToken token)
        {
            var x = 0L;
            var turn = Stopwatch.StartNew();
            while (!token.IsCancellationRequested)
            {
                x = unchecked((x * 6364136223846793005L) + 1442695040888963407L);
                if (turn.Elapsed >= SpinTurn)
                {
                    _ = token.WaitHandle.WaitOne(SpinPause);
                    turn.Restart();
                }
            }

            GC.KeepAlive(x);
        }

        private static readonly TimeSpan SpinTurn = TimeSpan.FromMilliseconds(1);

        private static readonly TimeSpan SpinPause = TimeSpan.FromMilliseconds(5);

        // The source is the same for every run by definition, so it is read and parsed once: the analyzer keeps nothing by syntax
        // tree. The references are not shared. Runs given the same reference objects get the same framework symbols, and the
        // analyzer has static tables keyed by symbol, so a later run would read what an earlier one worked out and the runs
        // would no longer be independent.
        private static readonly Lazy<ImmutableArray<SyntaxTree>> OwnTrees = new(ParseOwnSource);

        private static readonly Lazy<ImmutableArray<SyntaxTree>> CutTrees = new(ParseCutSource);

        private static readonly Lazy<string[]> OwnReferencePaths = new(LoadOwnReferencePaths);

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

        private static ImmutableArray<SyntaxTree> ParseOwnSourceInOrder(bool backward)
        {
            var root = SourceRoot();
            var skipped = new[] { Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar };
            var paths = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(path => !skipped.Any(part => path.Contains(part, StringComparison.Ordinal)))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
            var trees = new SyntaxTree[paths.Count];
            for (int i = 0; i < paths.Count; i++)
            {
                int order = backward ? paths.Count - i : i + 1;
                string relative = paths[i].Substring(root.Length + 1).Replace('\\', '/');
                string taggedPath = string.Create(CultureInfo.InvariantCulture, $"{order:D5}/{relative}");
                trees[backward ? paths.Count - 1 - i : i] = CSharpSyntaxTree.ParseText(
                    File.ReadAllText(paths[i]),
                    new CSharpParseOptions(LanguageVersion.Latest),
                    taggedPath,
                    encoding: null,
                    TestContext.Current.CancellationToken);
            }

            return ImmutableArray.Create(trees);
        }

        private static CSharpCompilation CutSource() => Compile(CutTrees.Value);

        private static ImmutableArray<SyntaxTree> ParseCutSource()
        {
            var root = SourceRoot();
            var trees = CutSourceFiles.Select(file => Parse(root, Path.Combine(root, file))).ToList();
            trees.Add(CSharpSyntaxTree.ParseText(DialCutContractProbe, new CSharpParseOptions(LanguageVersion.Latest), "DeterminismProbe/CutContractProbe.cs", encoding: null, TestContext.Current.CancellationToken));
            return trees.ToImmutableArray();
        }

        private static string SourceRoot() => Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard");

        private static SyntaxTree Parse(string root, string path)
            => CSharpSyntaxTree.ParseText(File.ReadAllText(path), new CSharpParseOptions(LanguageVersion.Latest), path.Substring(root.Length + 1).Replace('\\', '/'), encoding: null, TestContext.Current.CancellationToken);

        private static string[] LoadOwnReferencePaths()
            => ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => !string.Equals(Path.GetFileNameWithoutExtension(path), "UnnecessaryGuardGuard", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray();

        private static ImmutableArray<MetadataReference> OwnReferences()
            => OwnReferencePaths.Value
                .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
                .ToImmutableArray();

        private static CSharpCompilation Compile(IEnumerable<SyntaxTree> trees)
        {
            var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true);
            return CSharpCompilation.Create("UnnecessaryGuardGuard", trees, OwnReferences(), options);
        }
    }
}
