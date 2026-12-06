using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Spec section 16, soundness by execution: small generated programs with guards; where UGG reports Class 1, the
    /// program as written and with the reported part removed (for UGG1003, only for the named arms) are compiled in memory,
    /// loaded in collectible contexts and run on edge and random inputs. They must give identical output, or throw the
    /// same exception type. A difference is a defect of the proof. Run alone with <c>--filter-trait "Lane=Soundness"</c>;
    /// the fast suite leaves it out with <c>--filter-not-trait</c>. The summary goes to <c>soundness-report.txt</c> beside the test assembly. The environment variables
    /// <c>UGG_SOUNDNESS_PROGRAMS</c> and <c>UGG_SOUNDNESS_SEED</c> change the size and the seed.
    /// </summary>
    [Trait("Lane", "Soundness")]
    [Trait("Slow", "true")]
    public sealed class SoundnessLaneTests
    {
        private const int BatchSize = 20;
        private const int DefaultPrograms = 6000;
        private const int InputsPerProgram = 60;
        private const int InputLength = 3;
        private const int DefaultSeed = 20260101;

        private static readonly string[] ControlParts = { "!double.IsFinite(v1)" };
        private static readonly double[] ControlA = { double.NaN, 1.0, 2.0 };
        private static readonly double[] ControlB = { 1.0, 1.0, 1.0 };
        private static readonly int[] ControlK = { 0, 0, 0 };

        private static readonly Regex Numbers = new(@"\d+", RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5));

        [Fact]
        public async Task ReportedPartsCanBeRemovedWithoutChangingTheBehaviourAsync()
        {
            int programs = ReadNumber("UGG_SOUNDNESS_PROGRAMS", DefaultPrograms);
            ulong seed = (ulong)ReadNumber("UGG_SOUNDNESS_SEED", DefaultSeed);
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

                await CheckBatchAsync(batch, inputRandom, tally).ConfigureAwait(true);
            }

            watch.Stop();
            string summary = string.Create(
                CultureInfo.InvariantCulture,
                $"Soundness lane: {tally.Programs} programs, reports checked {string.Join(", ", tally.CheckedByCode.Select(pair => pair.Key + "=" + pair.Value))}, {tally.Executions} paired executions, {tally.Failures.Count} failures, {watch.Elapsed.TotalSeconds:F1} s.\nPrograms by shape: {string.Join(", ", tally.ProgramsByShape.Select(pair => pair.Key + "=" + pair.Value))}\nReports by shape: {string.Join(", ", tally.ReportsByShape.Select(pair => pair.Key + "=" + pair.Value))}");
            TestContext.Current.SendDiagnosticMessage(summary);
            await File.WriteAllTextAsync(Path.Combine(AppContext.BaseDirectory, "soundness-report.txt"), summary, TestContext.Current.CancellationToken).ConfigureAwait(true);
            Assert.True(tally.Failures.Count == 0, summary + "\n\n" + string.Join("\n\n----\n\n", tally.Failures.Take(3)));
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

            string? failure = Compare(original, program, edit, inputs, report);

            Assert.NotNull(failure);
            Assert.Contains("PROOF DEFECT", failure, StringComparison.Ordinal);
        }

        private static async Task CheckBatchAsync(List<ProgramSpec> batch, SoundnessRandom inputRandom, LaneTally tally)
        {
            var spans = new List<PartSpan>();
            string source = ProgramRenderer.RenderBatch(batch, spans);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var reports = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").ToList();
            if (reports.Count == 0)
            {
                return;
            }

            using LoadedProgram original = LoadedProgram.Load(source);
            var located = new List<(Diagnostic Report, PartSpan Span)>();
            foreach (Diagnostic report in reports)
            {
                tally.CheckedByCode[report.Id] = tally.CheckedByCode.GetValueOrDefault(report.Id) + 1;
                PartSpan span = spans.FirstOrDefault(s => s.Start == report.Location.SourceSpan.Start && s.Length == report.Location.SourceSpan.Length)
                    ?? throw new InvalidOperationException("A report is not at a generated part: " + report.Id + " at " + report.Location.SourceSpan + "\n" + source);
                located.Add((report, span));
                string shapeKey = span.Program.Shape + " " + report.Id;
                tally.ReportsByShape[shapeKey] = tally.ReportsByShape.GetValueOrDefault(shapeKey) + 1;
                Check(original, span.Program, EditFor(report, span), inputRandom, report, tally);
            }

            foreach (var group in located.Where(item => item.Span.GuardIndex >= 0 && !string.Equals(item.Report.Id, "UGG1003", StringComparison.Ordinal))
                .GroupBy(item => (item.Span.Program, item.Span.GuardIndex))
                .Where(group => group.Count() > 1))
            {
                var edit = new ProgramEdit(group.Key.GuardIndex, group.Select(item => item.Span.PartIndex).ToHashSet(), onlyWhen: null);
                Check(original, group.Key.Program, edit, inputRandom, group.First().Report, tally);
            }
        }

        private static void Check(LoadedProgram original, ProgramSpec program, ProgramEdit edit, SoundnessRandom inputRandom, Diagnostic report, LaneTally tally)
        {
            var inputs = ProgramInput.Make(inputRandom, InputsPerProgram, InputLength);
            tally.Executions += inputs.Count;
            if (Compare(original, program, edit, inputs, report) is { } failure)
            {
                tally.Failures.Add(failure);
            }
        }

        private static ProgramEdit EditFor(Diagnostic report, PartSpan span)
        {
            if (span.GuardIndex < 0)
            {
                string clampMessage = report.GetMessage(CultureInfo.InvariantCulture);
                ClampSide side = clampMessage.Contains(" < ", StringComparison.Ordinal) ? ClampSide.Lower : clampMessage.Contains(" > ", StringComparison.Ordinal) ? ClampSide.Upper : ClampSide.Whole;
                return ProgramEdit.RemoveClamp(span.PartIndex, side);
            }

            if (!string.Equals(report.Id, "UGG1003", StringComparison.Ordinal))
            {
                return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, onlyWhen: null);
            }

            string message = report.GetMessage(CultureInfo.InvariantCulture);
            int start = message.IndexOf("covered when ", StringComparison.Ordinal) + "covered when ".Length;
            int end = message.IndexOf(';', start);
            var covered = Numbers.Matches(message.Substring(start, end - start)).Select(match => match.Value).ToList();
            string condition = string.Join(" || ", covered.Select(value => "op == " + value));
            return new ProgramEdit(span.GuardIndex, new HashSet<int> { span.PartIndex }, condition);
        }

        private static string? Compare(LoadedProgram original, ProgramSpec program, ProgramEdit edit, IReadOnlyList<ProgramInput> inputs, Diagnostic report)
        {
            string variantSource = ProgramRenderer.RenderSingle(program, edit);
            using LoadedProgram variant = LoadedProgram.Load(variantSource);
            foreach (ProgramInput input in inputs)
            {
                string expected = original.Run(program, input);
                string actual = variant.Run(program, input);
                if (!string.Equals(expected, actual, StringComparison.Ordinal))
                {
                    return "PROOF DEFECT: " + report.Id + " " + report.GetMessage(CultureInfo.InvariantCulture)
                        + "\nProgram " + program.Name + ", guard " + edit.GuardIndex + ", parts removed " + string.Join(",", edit.RemovedParts)
                        + (edit.OnlyWhen is null ? string.Empty : " only when " + edit.OnlyWhen)
                        + "\nInput: " + input + "\nAs written: " + expected + "\nWith the part removed: " + actual
                        + "\nVariant source:\n" + variantSource;
                }
            }

            return null;
        }

        private static int ReadNumber(string name, int fallback) =>
            int.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : fallback;
    }
}
