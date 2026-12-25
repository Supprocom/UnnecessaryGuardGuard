using System;
using System.Globalization;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Spec section 14: UGG's analyzer time against the compile time on a generated 200,000-line compilation, in memory. The
    /// numbers go to the test's diagnostic messages, and into the failure message when the bound is broken.
    /// </summary>
    [Trait("Lane", "Cost")]
    [Trait("Slow", "true")]
    public sealed class CostLaneTests
    {
        private const double MaxAddedOverCompile = 5.0;

        private const ulong Seed = 0x5EEDC0DE5EEDC0DEUL;

        // Generated once for both tests; the determinism test generates a second time and compares the two.
        private static readonly Lazy<GeneratedSource> Source = new(() => CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440));

        [Fact]
        public void TheGeneratorIsDeterministicAndShapedAsDocumented()
        {
            var first = Source.Value;
            var second = CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440);

            Assert.Equal(400, first.Files.Count);
            Assert.InRange(first.Lines, 190_000, 215_000);
            Assert.InRange(first.Lines / (double)first.Guards, 45.0, 75.0);
            Assert.Equal(first.Lines, second.Lines);
            Assert.Equal(first.Guards, second.Guards);
            Assert.True(first.Files.Count == second.Files.Count && string.Equals(first.Files[123], second.Files[123], StringComparison.Ordinal));
        }

        // It compares two times with each other: nothing else runs beside it.
        [Fact(DisableParallelization = true)]
        public async Task MeasureUggAnalyzerTimeAgainstCompileTimeAsync()
        {
            var source = Source.Value;
            var measurement = new CostMeasurement(source);

            var (report, errors, findings, addedOverCompile) = await measurement.RunAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

            var header = string.Create(
                CultureInfo.InvariantCulture,
                $"--- {DateTime.UtcNow:O}: {source.Files.Count} files, {source.Lines} lines, {source.Guards} guards ({source.Lines / (double)source.Guards:F1} lines per guard), {source.Overrides} overrides, {source.Methods} methods, {Environment.ProcessorCount} cores\n");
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
