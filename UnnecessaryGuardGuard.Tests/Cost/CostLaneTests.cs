using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Spec section 14: UGG's analyzer time against the compile time on a generated 200,000-line compilation. Part 1 measures
    /// and writes the numbers to <c>cost-report.txt</c> beside the test assembly; it asserts no bound yet.
    /// </summary>
    [Trait("Lane", "Cost")]
    [Trait("Slow", "true")]
    public sealed class CostLaneTests
    {
        private const double MaxAddedOverCompile = 5.0;

        private const ulong Seed = 0x5EEDC0DE5EEDC0DEUL;

        [Fact]
        public void TheGeneratorIsDeterministicAndShapedAsDocumented()
        {
            var first = CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440);
            var second = CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440);

            Assert.Equal(400, first.Files.Count);
            Assert.InRange(first.Lines, 190_000, 215_000);
            Assert.InRange(first.Lines / (double)first.Guards, 45.0, 75.0);
            Assert.Equal(first.Lines, second.Lines);
            Assert.Equal(first.Guards, second.Guards);
            Assert.True(first.Files.Count == second.Files.Count && string.Equals(first.Files[123], second.Files[123], StringComparison.Ordinal));
        }

        [Fact]
        public async Task MeasureUggAnalyzerTimeAgainstCompileTimeAsync()
        {
            var source = CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440);
            var directory = Path.Combine(AppContext.BaseDirectory, "generated");
            Directory.CreateDirectory(directory);
            for (var i = 0; i < source.Files.Count; i++)
            {
                await File.WriteAllTextAsync(Path.Combine(directory, "Gen" + i.ToString(CultureInfo.InvariantCulture) + ".cs"), source.Files[i], TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            var measurement = new CostMeasurement(source);

            var (report, errors, findings, addedOverCompile) = await measurement.RunAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

            var header = string.Create(
                CultureInfo.InvariantCulture,
                $"--- {DateTime.UtcNow:O}: {source.Files.Count} files, {source.Lines} lines, {source.Guards} guards ({source.Lines / (double)source.Guards:F1} lines per guard), {source.Overrides} overrides, {source.Methods} methods, {Environment.ProcessorCount} cores\n");
            await File.AppendAllTextAsync(Path.Combine(AppContext.BaseDirectory, "cost-report.txt"), header + report, TestContext.Current.CancellationToken).ConfigureAwait(true);
            TestContext.Current.SendDiagnosticMessage(header + report);

            Assert.Equal(0, errors);
            Assert.True(findings >= 0);

            // A regression guard, not the target: the generated compilation has no other analyzers in its compile time and half the
            // member accesses of real code, so it overstates the share (spec 14). The analyzer may add at most five times the
            // compile-only wall time.
            Assert.True(addedOverCompile <= MaxAddedOverCompile, $"the analyzer added {addedOverCompile:F2}x the compile-only wall time; the bound is {MaxAddedOverCompile}x\n{report}");
        }
    }
}
