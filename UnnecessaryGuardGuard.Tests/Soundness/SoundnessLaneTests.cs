using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Spec section 16 and Answer 3, soundness by execution: small generated programs with guards; where UGG reports
    /// Class 1, the program as written and with the reported part removed (for UGG1003, only for the named arms) are
    /// compiled in memory, loaded in collectible contexts and run on edge and random inputs. Where UGG reports Class 2,
    /// the guard is moved to the exact place the report names and old sites are deleted, checking rules (a) and (b).
    /// Run alone with <c>--filter-trait "Lane=Soundness"</c>; the fast suite leaves it out with <c>--filter-not-trait</c>.
    /// </summary>
    [Trait("Lane", "Soundness")]
    [Trait("Slow", "true")]
    public sealed class SoundnessLaneTests
    {
        private const int BatchSize = 20;
        private const int DefaultPrograms = 500;
        private const int InputsPerProgram = 60;
        private const int InputLength = 3;
        private const int DefaultSeed = 20260101;

        /// <summary>The size of the full lane; at this size and above every catalog row must have at least <see cref="MinimumProgramsPerRow"/> programs on every seed.</summary>
        internal const int FullLanePrograms = 6000;

        internal const int MinimumProgramsPerRow = 50;

        private static readonly string[] ControlParts = { "!double.IsFinite(v1)" };
        private static readonly double[] ControlA = { double.NaN, 1.0, 2.0 };
        private static readonly double[] ControlB = { 1.0, 1.0, 1.0 };
        private static readonly int[] ControlK = { 0, 0, 0 };

        private static async Task<(LaneTally[][] Tallies, (long Started, long Ended)[][] Timings)> RunAllSeedBatchesAsync(IReadOnlyList<ulong> seeds, int programs)
        {
            var workItems = new List<BatchWorkItem>();
            var seedBatchTallies = new LaneTally[seeds.Count][];
            var batchTimings = new (long Started, long Ended)[seeds.Count][];
            for (int seedIndex = 0; seedIndex < seeds.Count; seedIndex++)
            {
                ulong seed = seeds[seedIndex];
                TestContext.Current.SendDiagnosticMessage(string.Create(CultureInfo.InvariantCulture, $"Soundness lane: seed {seed}, {programs} programs (UGG_SOUNDNESS_PROGRAMS; the gate default is {DefaultPrograms}, the full lane is 6000)."));
                List<List<ProgramSpec>> batches = GenerateBatches(programs, seed);
                seedBatchTallies[seedIndex] = new LaneTally[batches.Count];
                batchTimings[seedIndex] = new (long Started, long Ended)[batches.Count];
                for (int batchIndex = 0; batchIndex < batches.Count; batchIndex++)
                {
                    workItems.Add(new BatchWorkItem(seedIndex, batchIndex, seed, batches[batchIndex]));
                }
            }

            // Batches across all seeds share no mutable state, so a single bounded pool runs them concurrently; tallies merge in (seed, batchIndex) order.
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = HeavyTestGate.InnerParallelism,
                CancellationToken = TestContext.Current.CancellationToken,
            };
            using (await HeavyTestGate.AcquireAsync(TestContext.Current.CancellationToken).ConfigureAwait(false))
            {
                await Parallel.ForEachAsync(workItems, parallelOptions, async (item, _) =>
                {
                    var (batchTally, started, ended) = await RunBatchAsync(item).ConfigureAwait(false);
                    batchTimings[item.SeedIndex][item.BatchIndex] = (started, ended);
                    seedBatchTallies[item.SeedIndex][item.BatchIndex] = batchTally;
                }).ConfigureAwait(false);
            }

            return (seedBatchTallies, batchTimings);
        }

        private static async Task<(LaneTally Tally, long Started, long Ended)> RunBatchAsync(BatchWorkItem item)
        {
            var batchTally = new LaneTally { Programs = item.Batch.Count };
            foreach (ProgramSpec program in item.Batch)
            {
                batchTally.ProgramsByShape[program.Shape] = batchTally.ProgramsByShape.GetValueOrDefault(program.Shape) + 1;
            }

            ulong batchSeed;
            unchecked
            {
                batchSeed = item.Seed ^ 0xA5A5A5A5UL ^ ((ulong)item.BatchIndex * 0x9E3779B97F4A7C15UL);
            }

            var inputRandom = new SoundnessRandom(batchSeed);
            long started = Stopwatch.GetTimestamp();
            await CheckBatchAsync(item.Batch, inputRandom, batchTally).ConfigureAwait(false);
            long ended = Stopwatch.GetTimestamp();
            return (batchTally, started, ended);
        }

        [Fact]
        public async Task ReportedPartsCanBeRemovedWithoutChangingTheBehaviourAsync()
        {
            int programs = ReadNumber("UGG_SOUNDNESS_PROGRAMS", DefaultPrograms);
            ulong headSeed = SeedFrom(Environment.GetEnvironmentVariable("UGG_SOUNDNESS_SEED"), HeadCommit());
            var summaries = new List<string>();
            var failureTexts = new List<string>();
            var problems = new List<string>();
            var reports = new List<string>();
            var verdicts = new List<string>();
            IReadOnlyList<ulong> seeds = SeedsToRun(headSeed);
            var (seedBatchTallies, batchTimings) = await RunAllSeedBatchesAsync(seeds, programs).ConfigureAwait(true);

            for (int seedIndex = 0; seedIndex < seeds.Count; seedIndex++)
            {
                ulong seed = seeds[seedIndex];
                LaneTally tally = MergeTallies(seedBatchTallies[seedIndex], batchTimings[seedIndex]);
                string summary = Summary(seed, tally);
                TestContext.Current.SendDiagnosticMessage(summary);
                TestContext.Current.TestOutputHelper?.WriteLine(summary);
                summaries.Add(summary);
                if (Environment.GetEnvironmentVariable("UGG_SOUNDNESS_SUMMARY_FILE") is { Length: > 0 } perSeedFile)
                {
                    await System.IO.File.WriteAllTextAsync(perSeedFile + "." + seed.ToString(CultureInfo.InvariantCulture), summary + "\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
                }

                failureTexts.AddRange(tally.Failures);
                reports.AddRange(tally.Reports);
                verdicts.AddRange(tally.Verdicts.Select(line => seed.ToString(CultureInfo.InvariantCulture) + "\t" + line));
                if (Verdict(tally, programs) is { } seedProblem)
                {
                    problems.Add("seed " + seed.ToString(CultureInfo.InvariantCulture) + ": " + seedProblem + "\n\n" + string.Join("\n\n----\n\n", tally.Failures.Take(3)));
                }
            }

            string allSummaries = string.Join("\n\n", summaries);
            // The summary is always written: to UGG_SOUNDNESS_SUMMARY_FILE, or to TestResults/soundness-summary.txt of the repository, so a passing gate can quote what it checked.
            string? summaryFile = Environment.GetEnvironmentVariable("UGG_SOUNDNESS_SUMMARY_FILE");
            if (string.IsNullOrEmpty(summaryFile))
            {
                summaryFile = System.IO.Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "TestResults", "soundness-summary.txt");
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(summaryFile) ?? ".");
            }

            await System.IO.File.WriteAllTextAsync(summaryFile, allSummaries + "\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
            await System.IO.File.WriteAllTextAsync(summaryFile + ".failures", string.Join("\n\n----\n\n", failureTexts), TestContext.Current.CancellationToken).ConfigureAwait(true);

            await WriteOptionalLinesAsync("UGG_SOUNDNESS_VERDICTS_FILE", verdicts).ConfigureAwait(true);
            await WriteOptionalLinesAsync("UGG_SOUNDNESS_REPORTS_FILE", reports).ConfigureAwait(true);

            Assert.True(problems.Count == 0, string.Join("\n\n=====\n\n", problems) + "\n\n" + allSummaries);
        }

        private static async Task WriteOptionalLinesAsync(string variableName, List<string> lines)
        {
            string? path = Environment.GetEnvironmentVariable(variableName);
            if (!string.IsNullOrEmpty(path))
            {
                lines.Sort(StringComparer.Ordinal);
                await System.IO.File.WriteAllLinesAsync(path, lines, TestContext.Current.CancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Seeds that once exposed a defect: every run checks them in addition to the seed drawn from the commit, so a found defect
        /// cannot hide behind a change of hash. 2885332523 and 1951452023 are the UGG2001 hoists past a break or an effect (Overwatch ruling, 20 Dec).
        /// </summary>
        internal static readonly ulong[] RegressionSeeds = { 2885332523UL, 1951452023UL };

        /// <summary>The seed of this run first, then each regression seed it does not already include.</summary>
        internal static IReadOnlyList<ulong> SeedsToRun(ulong headSeed) => SeedsToRun(headSeed, Environment.GetEnvironmentVariable("UGG_SOUNDNESS_EXTRA_SEEDS"));

        /// <summary>As above, then the seeds of <paramref name="extra"/> (numbers separated by commas) that are not already in the list.</summary>
        internal static IReadOnlyList<ulong> SeedsToRun(ulong headSeed, string? extra)
        {
            IEnumerable<ulong> more = string.IsNullOrWhiteSpace(extra)
                ? Array.Empty<ulong>()
                : extra.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(text => ulong.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture));
            return new[] { headSeed }.Concat(RegressionSeeds).Concat(more).Distinct().ToList();
        }

        /// <summary>Generates and checks <paramref name="programs"/> programs in batches with <paramref name="checkBatch"/>.</summary>
        internal static async Task<LaneTally> RunLaneAsync(int programs, ulong seed, Func<List<ProgramSpec>, SoundnessRandom, LaneTally, Task> checkBatch)
        {
            var generator = new ProgramGenerator(new SoundnessRandom(seed));
            var inputRandom = new SoundnessRandom(seed ^ 0xA5A5A5A5UL);
            var tally = new LaneTally();
            var watch = Stopwatch.StartNew();
            while (tally.Programs < programs)
            {
                var batch = Enumerable.Range(0, BatchSize).Select(_ => generator.Next()).ToList();
                tally.Programs += batch.Count;
                foreach (ProgramSpec program in batch)
                {
                    tally.ProgramsByShape[program.Shape] = tally.ProgramsByShape.GetValueOrDefault(program.Shape) + 1;
                }

                await checkBatch(batch, inputRandom, tally).ConfigureAwait(true);
            }

            watch.Stop();
            tally.Elapsed = watch.Elapsed;
            return tally;
        }

        internal static string Summary(ulong seed, LaneTally tally) => string.Create(
            CultureInfo.InvariantCulture,
            $"Soundness lane: seed {seed}, {tally.Programs} programs, reports checked {string.Join(", ", tally.CheckedByCode.Select(pair => pair.Key + "=" + pair.Value))} (round 0), later rounds: {string.Join(", ", tally.CheckedLaterRounds.Select(pair => pair.Key + "=" + pair.Value))}, {tally.Executions} paired executions, {tally.Failures.Count} failures, {tally.Elapsed.TotalSeconds:F1} s.\n{tally.PairSummary()}\nPrograms by shape: {string.Join(", ", tally.ProgramsByShape.Select(pair => pair.Key + "=" + pair.Value))}\nReports by shape: {string.Join(", ", tally.ReportsByShape.Select(pair => pair.Key + "=" + pair.Value))}\n{FactSourceTally.Format(tally)}Rows with fewer than {MinimumProgramsPerRow} programs: {string.Join(", ", tally.RowsBelow(MinimumProgramsPerRow))}\n{tally.PairsPerRow()}{tally.GapItems()}");

        /// <summary>What is wrong with a finished run, or null when it passes.</summary>
        internal static string? Verdict(LaneTally tally, int asked)
        {
            if (tally.Programs < asked)
            {
                return string.Create(CultureInfo.InvariantCulture, $"The lane checked {tally.Programs} programs of the {asked} asked.");
            }

            if (tally.Executions == 0)
            {
                return "The lane made 0 paired executions: nothing was checked.";
            }

            if (asked >= FullLanePrograms
                && tally.RowsBelow(MinimumProgramsPerRow).Where(row => !RowCoverageTests.StandaloneCoveredRows.ContainsKey(row)).ToList() is { Count: > 0 } below)
            {
                return string.Create(CultureInfo.InvariantCulture, $"{below.Count} catalog row(s) have fewer than {MinimumProgramsPerRow} programs in {asked}: {string.Join(", ", below)}.");
            }

            if (tally.InputGaps > 0)
            {
                return string.Create(CultureInfo.InvariantCulture, $"{tally.InputGaps} paired check(s) never reached the reported guard with inputs around it (INPUT-GAP: CONTEXT-ONLY {tally.Count("CONTEXT-ONLY")}, STILL-UNREACHED {tally.Count("STILL-UNREACHED")}); they prove nothing.");
            }

            return tally.Failures.Count == 0 ? null : tally.Failures.Count.ToString(CultureInfo.InvariantCulture) + " failure(s).";
        }

        [Fact]
        public void TheComparisonSeesARemovedPartThatIsNeeded()
        {
            var program = new ProgramSpec(
                "Control",
                "double",
                new ProgramItem[]
                {
                    new DeclareItem("v1", "(a[i] + b[i])"),
                    new StoreItem("v1"),
                    new GuardItem(ControlParts, "valid = 0;"),
                });
            string source = ProgramRenderer.RenderBatch(new[] { program }, new List<PartSpan>());
            using LoadedProgram original = LoadedProgram.Load(source);
            var edit = new ProgramEdit(0, new HashSet<int> { 0 }, onlyWhen: null);
            var inputs = new[] { new ProgramInput(ControlA, ControlB, ControlK, 2) };
            var report = Diagnostic.Create(UggDescriptors.CoveredByLaterCheck, Location.None, "control");

            PairResult result = PairedCheck.Compare(original, program, edit, inputs, report.Id + " " + report.GetMessage(CultureInfo.InvariantCulture));

            Assert.Equal(PairOutcome.Fail, result.Outcome);
            Assert.Contains("PROOF DEFECT", result.Failure, StringComparison.Ordinal);
        }

        [Fact]
        public void TheClassTwoComparisonSeesAHoistAcrossAZeroTripLoop()
        {
            var program = new ProgramSpec("ControlLoop", "double", Array.Empty<ProgramItem>())
            {
                Shape = "control-class2",
                CustomBody = "        for (int j = 0; j < a.Length; j++)\n        {\n            if (op < 0) throw new InvalidOperationException();\n            Step(\"iter\");\n        }\n        return \"ok\";\n",
            };
            var programSpans = new List<ProgramSpan>();
            string source = ProgramRenderer.RenderBatch(new[] { program }, new List<PartSpan>(), programSpans);
            using LoadedProgram original = LoadedProgram.Load(source);
            int forAt = source.IndexOf("for (int j", StringComparison.Ordinal);
            int forLine = source.Substring(0, forAt).Count(ch => ch == '\n') + 1;
            const string GuardHead = "if (op < 0)";
            int guardAt = source.IndexOf(GuardHead, StringComparison.Ordinal);
            SyntaxTree tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken);
            var location = Location.Create(tree, new TextSpan(guardAt, GuardHead.Length));
            var fakeReport = Diagnostic.Create(
                UggDescriptors.LoopInvariant,
                location,
                "This test doesn't depend on the loop. It belongs before the loop at line " + forLine.ToString(CultureInfo.InvariantCulture) + ".");
            (string fixedSource, string probeSource) = ClassTwoFixer.Apply(program, fakeReport, programSpans[0]);
            var inputs = new[] { new ProgramInput(Array.Empty<double>(), Array.Empty<double>(), Array.Empty<int>(), -1) };

            string? failure = CompareClassTwo(original, program, fixedSource, probeSource, inputs, fakeReport);

            Assert.NotNull(failure);
            Assert.Contains("PROOF DEFECT", failure, StringComparison.Ordinal);
        }

        private static string ReportLine(string program, Diagnostic report) =>
            string.Join(
                "\t",
                program,
                report.Id,
                report.Location.SourceSpan.ToString(),
                report.GetMessage(CultureInfo.InvariantCulture).Replace("\r", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal));

        private sealed record BatchWorkItem(int SeedIndex, int BatchIndex, ulong Seed, List<ProgramSpec> Batch);

        private static List<List<ProgramSpec>> GenerateBatches(int programs, ulong seed)
        {
            var generator = new ProgramGenerator(new SoundnessRandom(seed));
            var batches = new List<List<ProgramSpec>>();
            int produced = 0;
            while (produced < programs)
            {
                var batch = Enumerable.Range(0, BatchSize).Select(_ => generator.Next()).ToList();
                produced += batch.Count;
                batches.Add(batch);
            }

            return batches;
        }

        private static LaneTally MergeTallies(LaneTally[] batchTallies, (long Started, long Ended)[] timings)
        {
            var merged = new LaneTally();
            if (batchTallies.Length == 0)
            {
                return merged;
            }

            long minStart = timings[0].Started;
            long maxEnd = timings[0].Ended;
            for (int i = 0; i < batchTallies.Length; i++)
            {
                merged.MergeFrom(batchTallies[i]);
                if (timings[i].Started < minStart)
                {
                    minStart = timings[i].Started;
                }

                if (timings[i].Ended > maxEnd)
                {
                    maxEnd = timings[i].Ended;
                }
            }

            merged.Elapsed = Stopwatch.GetElapsedTime(minStart, maxEnd);
            return merged;
        }

        private sealed class RoundReports : IDisposable
        {
            public RoundReports(LoadedProgram original, List<Diagnostic> classOneReports, List<Diagnostic> classTwoReports)
            {
                Original = original;
                ClassOneReports = classOneReports;
                ClassTwoReports = classTwoReports;
            }

            public LoadedProgram Original { get; }

            public List<Diagnostic> ClassOneReports { get; }

            public List<Diagnostic> ClassTwoReports { get; }

            public void Dispose() => Original.Dispose();
        }

        internal static async Task CheckBatchAsync(List<ProgramSpec> batch, SoundnessRandom inputRandom, LaneTally tally)
        {
            // Class 1 reports one finding per body, so a later guard is hidden until the earlier one is removed. Round 0 checks
            // what is reported; each next round analyses the program with every part that passed removed, and checks the new reports.
            var round = new RoundState();
            while (true)
            {
                var spans = new List<PartSpan>();
                var programSpans = new List<ProgramSpan>();
                string source = ProgramRenderer.RenderBatch(batch, spans, programSpans, round.Removed);
                using RoundReports? prepared = await AnalyzeAndPrepareAsync(batch, source, programSpans, round, tally).ConfigureAwait(false);
                if (prepared is null)
                {
                    return;
                }

                int removed = await CheckClassOneBatchAsync(prepared.Original, source, spans, prepared.ClassOneReports, inputRandom, tally, round).ConfigureAwait(false);
                CheckClassTwoBatch(prepared.Original, source, programSpans, prepared.ClassTwoReports, inputRandom, tally);
                if (removed == 0)
                {
                    return;
                }

                round.Number++;
            }
        }

        private static async Task<RoundReports?> AnalyzeAndPrepareAsync(List<ProgramSpec> batch, string source, List<ProgramSpan> programSpans, RoundState round, LaneTally tally)
        {
            var (compilation, diagnostics) = await AnalyzeAsync(source, programSpans).ConfigureAwait(false);
            if (round.Number == 0)
            {
                FactSourceTally.Record(source, programSpans, tally, compilation);
            }

            var classOneReports = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005").ToList();
            var classTwoReports = round.Number == 0 ? diagnostics.Where(d => d.Id is "UGG2001" or "UGG2002" or "UGG2003").ToList() : new List<Diagnostic>();
            if (classOneReports.Count == 0 && classTwoReports.Count == 0)
            {
                return null;
            }

            round.Facts = new Lazy<FullFacts>(() => new FullFacts(AnalyzerHarness.Compile(HarnessOptions.Default, source)));

            // Load the instrumented original so PairedCheck records which guards ran; let the compilation and full diagnostic list go out of scope before executing paired variants.
            LoadedProgram original = LoadedProgram.Load(ProgramRenderer.RenderBatch(batch, new List<PartSpan>(), null, round.Removed, instrument: true));
            try
            {
                return new RoundReports(original, classOneReports, classTwoReports);
            }
            catch
            {
                original.Dispose();
                throw;
            }
        }

        private static async Task<List<Diagnostic>> AnalyzeDiagnosticsAsync(string source, List<ProgramSpan> programSpans)
        {
            var (_, diagnostics) = await AnalyzeAsync(source, programSpans).ConfigureAwait(false);
            return diagnostics;
        }

        private static async Task<ImmutableArray<Diagnostic>> RunOnCompilationAsync(CSharpCompilation compilation, HarnessOptions options)
        {
            var (errors, diagnostics) = await AnalyzerHarness.CompileAndAnalyzeAsync(
                compilation,
                options,
                ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer())).ConfigureAwait(false);
            Assert.True(errors.IsEmpty, "Test source does not compile:\n" + string.Join("\n", errors));
            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
            return diagnostics;
        }

        private static async Task<(CSharpCompilation Compilation, List<Diagnostic> Diagnostics)> AnalyzeAsync(string source, List<ProgramSpan> programSpans)
        {
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            if (!programSpans.Any(span => span.Program.Packable))
            {
                ImmutableArray<Diagnostic> only = await RunOnCompilationAsync(compilation, HarnessOptions.Default).ConfigureAwait(false);
                return (compilation, only.ToList());
            }

            // A program marked packable is analysed as part of a packable library: its reports come from that run.
            // Clone gives each analysis its own Compilation identity while sharing the parsed SyntaxTree.
            // Run both sequentially so only one full analyzer state is live for the batch at a time.
            ImmutableArray<Diagnostic> defaultResults = await RunOnCompilationAsync(compilation, HarnessOptions.Default).ConfigureAwait(false);
            ImmutableArray<Diagnostic> packableResults = await RunPackableCloneAsync(compilation).ConfigureAwait(false);
            List<Diagnostic> merged = defaultResults
                .Where(d => !IsInPackableProgram(d, programSpans))
                .Concat(packableResults.Where(d => IsInPackableProgram(d, programSpans)))
                .ToList();
            return (compilation, merged);
        }

        private static Task<ImmutableArray<Diagnostic>> RunPackableCloneAsync(CSharpCompilation compilation)
        {
            CSharpCompilation packableCompilation = compilation.Clone();
            return RunOnCompilationAsync(packableCompilation, HarnessOptions.Default with { IsPackable = true });
        }

        private static bool IsInPackableProgram(Diagnostic diagnostic, List<ProgramSpan> programSpans) =>
            diagnostic.Location.IsInSource && programSpans.Any(span => span.Program.Packable && span.Contains(diagnostic.Location.SourceSpan.Start));

        /// <summary>The rounds of one batch: what is already checked, and which parts are out of the program.</summary>
        private sealed class RoundState
        {
            public int Number { get; set; }

            /// <summary>The full fact engine over the round's source (built when first asked).</summary>
            public Lazy<FullFacts> Facts { get; set; } = new(() => throw new InvalidOperationException("No round source."));

            public Dictionary<ProgramSpec, HashSet<(int Guard, int Part)>> Removed { get; } = new();

            public HashSet<(ProgramSpec Program, int Guard, int Part, int SubPart, int ConditionalQuestionOffset)> Done { get; } = new();

            public HashSet<(int Guard, int Part)>? RemovedOf(ProgramSpec program) => Removed.GetValueOrDefault(program);
        }

        /// <summary>Checks the reports not checked in an earlier round; returns how many guard parts passed and were removed from the program.</summary>
        private static async Task<int> CheckClassOneBatchAsync(
            LoadedProgram original,
            string source,
            List<PartSpan> spans,
            List<Diagnostic> reports,
            SoundnessRandom inputRandom,
            LaneTally tally,
            RoundState round)
        {
            var located = new List<(Diagnostic Report, PartSpan Span)>();
            int removedNow = 0;
            foreach (Diagnostic report in reports)
            {
                // A report is at a part of a guard exactly, or inside the call of a call guard.
                PartSpan span = spans.FirstOrDefault(s => s.Start == report.Location.SourceSpan.Start && s.Length == report.Location.SourceSpan.Length)
                    ?? spans.FirstOrDefault(s => s.IsCall && s.Start <= report.Location.SourceSpan.Start && report.Location.SourceSpan.End <= s.Start + s.Length)
                    ?? throw new InvalidOperationException("A report is not at a generated part: " + report.Id + " at " + report.Location.SourceSpan + "\n" + source);
                if (!round.Done.Add((span.Program, span.GuardIndex, span.PartIndex, span.SubPartIndex, span.ConditionalQuestionOffset)))
                {
                    continue;
                }

                SortedDictionary<string, int> counts = round.Number == 0 ? tally.CheckedByCode : tally.CheckedLaterRounds;
                counts[report.Id] = counts.GetValueOrDefault(report.Id) + 1;
                located.Add((report, span));
                tally.Reports.Add(ReportLine(span.Program.Name, report));
                string shapeKey = span.Program.Shape + (span.IsCall ? " call " : " ") + report.Id + (round.Number == 0 ? string.Empty : " later");
                tally.ReportsByShape[shapeKey] = tally.ReportsByShape.GetValueOrDefault(shapeKey) + 1;
                bool passed = await CheckAsync(original, span.Program, EditFor(report, span), inputRandom, report, span, tally, round).ConfigureAwait(false);
                if (passed && span.GuardIndex >= 0 && span.SubPartIndex < 0 && span.ConditionalQuestionOffset < 0 && (report.Id is "UGG1001" or "UGG1002"))
                {
                    if (!round.Removed.TryGetValue(span.Program, out HashSet<(int Guard, int Part)>? parts))
                    {
                        parts = new HashSet<(int Guard, int Part)>();
                        round.Removed[span.Program] = parts;
                    }

                    parts.Add((span.GuardIndex, span.PartIndex));
                    removedNow++;
                }
            }

            foreach (var group in located.Where(item => item.Span.GuardIndex >= 0 && item.Span.SubPartIndex < 0 && item.Span.ConditionalQuestionOffset < 0 && (item.Report.Id is "UGG1001" or "UGG1002"))
                .GroupBy(item => (item.Span.Program, item.Span.GuardIndex))
                .Where(group => group.Count() > 1))
            {
                var edit = new ProgramEdit(group.Key.GuardIndex, group.Select(item => item.Span.PartIndex).ToHashSet(), onlyWhen: null);
                await CheckAsync(original, group.Key.Program, edit, inputRandom, group.First().Report, group.First().Span, tally, round).ConfigureAwait(false);
            }

            return removedNow;
        }

        /// <summary>A report claims a part is unnecessary only as an Error or Warning; an Info ("consider ...") makes no claim to check.</summary>
        internal static bool MakesAClaim(Diagnostic report) => report.Severity > DiagnosticSeverity.Info;

        private static void CheckClassTwoBatch(
            LoadedProgram original,
            string source,
            List<ProgramSpan> programSpans,
            List<Diagnostic> reports,
            SoundnessRandom inputRandom,
            LaneTally tally)
        {
            foreach (Diagnostic report in reports.Where(MakesAClaim))
            {
                tally.CheckedByCode[report.Id] = tally.CheckedByCode.GetValueOrDefault(report.Id) + 1;
                ProgramSpan owner = programSpans.FirstOrDefault(p => p.Contains(report.Location.SourceSpan.Start))
                    ?? throw new InvalidOperationException("A Class 2 report is outside every generated program: " + report.Id + " at " + report.Location.SourceSpan + "\n" + source);
                tally.Reports.Add(ReportLine(owner.Program.Name, report));
                string shapeKey = owner.Program.Shape + " " + report.Id;
                tally.ReportsByShape[shapeKey] = tally.ReportsByShape.GetValueOrDefault(shapeKey) + 1;
                (string fixedSource, string probeSource) = ClassTwoFixer.Apply(owner.Program, report, owner);
                var inputs = ProgramInput.Make(inputRandom, InputsPerProgram, InputLength);
                tally.Executions += inputs.Count;
                if (CompareClassTwo(original, owner.Program, fixedSource, probeSource, inputs, report) is { } failure)
                {
                    tally.Failures.Add(failure);
                }
            }
        }

        private static async Task<bool> CheckAsync(LoadedProgram original, ProgramSpec program, ProgramEdit edit, SoundnessRandom inputRandom, Diagnostic report, PartSpan span, LaneTally tally, RoundState round)
        {
            var inputs = ProgramInput.Make(inputRandom, InputsPerProgram, InputLength);
            tally.Executions += inputs.Count;
            string message = report.GetMessage(CultureInfo.InvariantCulture);
            PairResult result = PairedCheck.Compare(original, program, edit, inputs, report.Id + " " + message, round.RemovedOf(program));
            string cls;
            string detail = string.Empty;
            if (result.Failure is { } failure)
            {
                int at = failure.IndexOf("\nProgram ", StringComparison.Ordinal);
                tally.Failures.Add(at < 0 ? failure : failure.Insert(at, "\nRound: " + round.Number.ToString(CultureInfo.InvariantCulture)));
                cls = NotExercisedClassifier.Fail;
            }
            else if (result.Outcome == PairOutcome.Pass)
            {
                cls = "EXERCISED";
            }
            else
            {
                (cls, detail) = await NotExercisedClassifier.ClassifyAsync(original, program, edit, span, report.Id + " " + message, report.Id, inputRandom, round.RemovedOf(program), round.Facts.Value, tally, AnalyzeDiagnosticsAsync).ConfigureAwait(false);
            }

            tally.RecordPair(program, report.Id, edit, round.Number, cls, message, detail);
            return !string.Equals(cls, NotExercisedClassifier.Fail, StringComparison.Ordinal);
        }

        private static ProgramEdit EditFor(Diagnostic report, PartSpan span)
        {
            if (span.GuardIndex < 0)
            {
                string clampMessage = report.GetMessage(CultureInfo.InvariantCulture);
                ClampSide side = clampMessage.Contains(" < ", StringComparison.Ordinal) ? ClampSide.Lower : clampMessage.Contains(" > ", StringComparison.Ordinal) ? ClampSide.Upper : ClampSide.Whole;
                return ProgramEdit.RemoveClamp(span.PartIndex, side);
            }

            if (span.ConditionalQuestionOffset >= 0)
            {
                string? questionCovered = string.Equals(report.Id, "UGG1003", StringComparison.Ordinal)
                    ? CoveredWhen(report)
                    : null;
                return ProgramEdit.RemoveConditionalQuestion(span.GuardIndex, span.PartIndex, span.ConditionalQuestionOffset, questionCovered);
            }

            if (span.SubPartIndex >= 0)
            {
                if (string.Equals(report.Id, "UGG1005", StringComparison.Ordinal))
                {
                    // A conjunct inside `&&` is always true: drop that conjunct while keeping the rest of the conjunction and guard.
                    return ProgramEdit.ReplaceSubPart(span.GuardIndex, span.PartIndex, span.SubPartIndex, alwaysTrue: true, onlyWhen: null);
                }

                string? subCovered = string.Equals(report.Id, "UGG1003", StringComparison.Ordinal)
                    ? CoveredWhen(report)
                    : null;
                return ProgramEdit.ReplaceSubPart(span.GuardIndex, span.PartIndex, span.SubPartIndex, alwaysTrue: false, subCovered);
            }

            if (string.Equals(report.Id, "UGG1005", StringComparison.Ordinal))
            {
                // The part is true in every reachable state: the guard is made unconditional and the code after it in its block is deleted.
                return ProgramEdit.MakeUnconditional(span.GuardIndex);
            }

            if (!string.Equals(report.Id, "UGG1003", StringComparison.Ordinal))
            {
                return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, onlyWhen: null);
            }

            return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, CoveredWhen(report));
        }

        private static string CoveredWhen(Diagnostic report) =>
            // The arms come from the diagnostic's properties, not from the words of the message.
            report.Properties.TryGetValue("UggCoveredWhen", out var condition) && condition is not null
                ? condition
                : throw new InvalidOperationException("A UGG1003 report has no UggCoveredWhen property: " + report.GetMessage(CultureInfo.InvariantCulture));

        private static string? CompareClassTwo(
            LoadedProgram original,
            ProgramSpec program,
            string fixedSource,
            string probeSource,
            IReadOnlyList<ProgramInput> inputs,
            Diagnostic report)
        {
            using LoadedProgram variant = LoadedProgram.Load(fixedSource);
            using LoadedProgram probe = LoadedProgram.Load(probeSource);
            foreach (ProgramInput input in inputs)
            {
                RunOutcome expected = original.RunDetailed(program, input);
                RunOutcome probed = probe.RunDetailed(program, input);
                RunOutcome actual = variant.RunDetailed(program, input);
                if (!expected.SatisfiedByClassTwoFix(actual, probed.GuardFired))
                {
                    return "PROOF DEFECT: " + report.Id + " " + report.GetMessage(CultureInfo.InvariantCulture)
                        + "\nProgram " + program.Name + " (" + program.Shape + "), guardFailedInOriginal=" + probed.GuardFired
                        + "\nInput: " + input
                        + "\nOriginal: " + expected
                        + "\nFixed:    " + actual
                        + "\nFixed source:\n" + fixedSource;
                }
            }

            return null;
        }

        /// <summary>
        /// The seed of a run: the setting when it is a number, the first eight hex digits of a 40-digit commit hash when it is one, otherwise the
        /// first eight hex digits of the commit under test, otherwise the fixed default. The same commit gives the same programs; another commit, others.
        /// </summary>
        internal static ulong SeedFrom(string? setting, string? headCommit)
        {
            if (!string.IsNullOrWhiteSpace(setting))
            {
                string trimmed = setting.Trim();
                if (ulong.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out ulong number))
                {
                    return number;
                }

                if (trimmed.Length == 40 && ulong.TryParse(trimmed.AsSpan(0, 8), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong fromHash))
                {
                    return fromHash;
                }
            }

            return headCommit is { Length: >= 8 } && ulong.TryParse(headCommit.AsSpan(0, 8), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong head)
                ? head
                : DefaultSeed;
        }

        private static string? HeadCommit()
        {
            var info = new System.Diagnostics.ProcessStartInfo("git", "rev-parse HEAD")
            {
                WorkingDirectory = SelfCheck.SelfCheckLaneTests.RepositoryRoot(),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            using var process = System.Diagnostics.Process.Start(info);
            string? text = process?.StandardOutput.ReadToEnd().Trim();
            process?.WaitForExit();
            return process is { ExitCode: 0 } ? text : null;
        }

        private static int ReadNumber(string name, int fallback) =>
            int.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : fallback;
    }
}
