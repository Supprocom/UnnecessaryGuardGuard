using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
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
            foreach (ulong seed in SeedsToRun(headSeed))
            {
                TestContext.Current.SendDiagnosticMessage(string.Create(CultureInfo.InvariantCulture, $"Soundness lane: seed {seed}, {programs} programs (UGG_SOUNDNESS_PROGRAMS; the gate default is {DefaultPrograms}, the full lane is 6000)."));
                var tally = await RunLaneAsync(programs, seed, CheckBatchAsync).ConfigureAwait(true);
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

            string? verdictsFile = Environment.GetEnvironmentVariable("UGG_SOUNDNESS_VERDICTS_FILE");
            if (!string.IsNullOrEmpty(verdictsFile))
            {
                verdicts.Sort(StringComparer.Ordinal);
                await System.IO.File.WriteAllLinesAsync(verdictsFile, verdicts, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            string? reportsFile = Environment.GetEnvironmentVariable("UGG_SOUNDNESS_REPORTS_FILE");
            if (!string.IsNullOrEmpty(reportsFile))
            {
                reports.Sort(StringComparer.Ordinal);
                await System.IO.File.WriteAllLinesAsync(reportsFile, reports, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            Assert.True(problems.Count == 0, string.Join("\n\n=====\n\n", problems) + "\n\n" + allSummaries);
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

            if (asked >= FullLanePrograms && tally.RowsBelow(MinimumProgramsPerRow) is { Count: > 0 } below)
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

        private static async Task CheckBatchAsync(List<ProgramSpec> batch, SoundnessRandom inputRandom, LaneTally tally)
        {
            // Class 1 reports one finding per body, so a later guard is hidden until the earlier one is removed. Round 0 checks
            // what is reported; each next round analyses the program with every part that passed removed, and checks the new reports.
            var round = new RoundState();
            while (true)
            {
                var spans = new List<PartSpan>();
                var programSpans = new List<ProgramSpan>();
                string source = ProgramRenderer.RenderBatch(batch, spans, programSpans, round.Removed);
                var diagnostics = await AnalyzeAsync(source, programSpans).ConfigureAwait(true);
                round.Source = source;
                round.Facts = new Lazy<FullFacts>(() => new FullFacts(AnalyzerHarness.Compile(HarnessOptions.Default, source)));
                if (round.Number == 0)
                {
                    FactSourceTally.Record(source, programSpans, tally);
                }

                var classOneReports = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005").ToList();
                var classTwoReports = round.Number == 0 ? diagnostics.Where(d => d.Id is "UGG2001" or "UGG2002" or "UGG2003").ToList() : new List<Diagnostic>();
                if (classOneReports.Count == 0 && classTwoReports.Count == 0)
                {
                    return;
                }

                using LoadedProgram original = LoadedProgram.Load(ProgramRenderer.RenderBatch(batch, new List<PartSpan>(), null, round.Removed, instrument: true));
                int removed = await CheckClassOneBatchAsync(original, source, spans, classOneReports, inputRandom, tally, round).ConfigureAwait(true);
                CheckClassTwoBatch(original, source, programSpans, classTwoReports, inputRandom, tally);
                if (removed == 0)
                {
                    return;
                }

                round.Number++;
            }
        }

        private static async Task<List<Diagnostic>> AnalyzeAsync(string source, List<ProgramSpan> programSpans)
        {
            var diagnostics = (await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true)).ToList();
            if (programSpans.Any(span => span.Program.Packable))
            {
                // A program marked packable is analysed as part of a packable library: its reports come from that run.
                var packable = await AnalyzerHarness.RunAsync(HarnessOptions.Default with { IsPackable = true }, null, source).ConfigureAwait(true);
                bool InPackableProgram(Diagnostic d) => programSpans.Any(span => span.Program.Packable && d.Location.IsInSource && span.Contains(d.Location.SourceSpan.Start));
                diagnostics = diagnostics.Where(d => !InPackableProgram(d)).Concat(packable.Where(InPackableProgram)).ToList();
            }

            return diagnostics;
        }

        /// <summary>The rounds of one batch: what is already checked, and which parts are out of the program.</summary>
        private sealed class RoundState
        {
            public int Number { get; set; }

            /// <summary>The source the round's reports were made on, and the full fact engine over it (built when first asked).</summary>
            public string Source { get; set; } = string.Empty;

            public Lazy<FullFacts> Facts { get; set; } = new(() => throw new InvalidOperationException("No round source."));

            public Dictionary<ProgramSpec, HashSet<(int Guard, int Part)>> Removed { get; } = new();

            public HashSet<(ProgramSpec Program, int Guard, int Part)> Done { get; } = new();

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
                if (!round.Done.Add((span.Program, span.GuardIndex, span.PartIndex)))
                {
                    continue;
                }

                SortedDictionary<string, int> counts = round.Number == 0 ? tally.CheckedByCode : tally.CheckedLaterRounds;
                counts[report.Id] = counts.GetValueOrDefault(report.Id) + 1;
                located.Add((report, span));
                tally.Reports.Add(ReportLine(span.Program.Name, report));
                string shapeKey = span.Program.Shape + (span.IsCall ? " call " : " ") + report.Id + (round.Number == 0 ? string.Empty : " later");
                tally.ReportsByShape[shapeKey] = tally.ReportsByShape.GetValueOrDefault(shapeKey) + 1;
                bool passed = await CheckAsync(original, span.Program, EditFor(report, span), inputRandom, report, span, tally, round).ConfigureAwait(true);
                if (passed && span.GuardIndex >= 0 && (report.Id is "UGG1001" or "UGG1002"))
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

            foreach (var group in located.Where(item => item.Span.GuardIndex >= 0 && (item.Report.Id is "UGG1001" or "UGG1002"))
                .GroupBy(item => (item.Span.Program, item.Span.GuardIndex))
                .Where(group => group.Count() > 1))
            {
                var edit = new ProgramEdit(group.Key.GuardIndex, group.Select(item => item.Span.PartIndex).ToHashSet(), onlyWhen: null);
                await CheckAsync(original, group.Key.Program, edit, inputRandom, group.First().Report, group.First().Span, tally, round).ConfigureAwait(true);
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
                (cls, detail) = await NotExercisedClassifier.ClassifyAsync(original, program, edit, span, report.Id + " " + message, report.Id, inputRandom, round.RemovedOf(program), round.Facts.Value, tally, AnalyzeAsync).ConfigureAwait(true);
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

            if (string.Equals(report.Id, "UGG1005", StringComparison.Ordinal))
            {
                // The part is true in every reachable state: the guard is made unconditional and the code after it in its block is deleted.
                return ProgramEdit.MakeUnconditional(span.GuardIndex);
            }

            if (!string.Equals(report.Id, "UGG1003", StringComparison.Ordinal))
            {
                return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, onlyWhen: null);
            }

            // The arms come from the diagnostic's properties, not from the words of the message.
            string covered = report.Properties.TryGetValue("UggCoveredWhen", out var condition) && condition is not null
                ? condition
                : throw new InvalidOperationException("A UGG1003 report has no UggCoveredWhen property: " + report.GetMessage(CultureInfo.InvariantCulture));
            return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, covered);
        }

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
