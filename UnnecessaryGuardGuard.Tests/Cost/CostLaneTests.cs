using System;
using System.Globalization;
using System.Threading;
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

        // Held weakly so both tests can share the generated text when run back-to-back without pinning it for the rest of the process.
        private static readonly Lock SourceLock = new();
        private static WeakReference<GeneratedSource>? _cachedSource;

        private static GeneratedSource AcquireSource()
        {
            lock (SourceLock)
            {
                if (_cachedSource is not null && _cachedSource.TryGetTarget(out GeneratedSource? existing))
                {
                    return existing;
                }

                GeneratedSource created = CostSourceGenerator.Generate(Seed, fileCount: 400, linesPerFile: 440);
                _cachedSource = new WeakReference<GeneratedSource>(created);
                return created;
            }
        }

        private static (CostMeasurement Measurement, int FileCount, int Lines, int Guards, int Overrides, int Methods) PrepareMeasurement()
        {
            GeneratedSource source = AcquireSource();
            var measurement = new CostMeasurement(source);
            return (measurement, source.Files.Count, source.Lines, source.Guards, source.Overrides, source.Methods);
        }

        [Fact]
        public void TheGeneratorIsDeterministicAndShapedAsDocumented()
        {
            var first = AcquireSource();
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
            var (measurement, fileCount, lines, guards, overrides, methods) = PrepareMeasurement();

            var (report, errors, findings, addedOverCompile) = await measurement.RunAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

            var header = string.Create(
                CultureInfo.InvariantCulture,
                $"--- {DateTime.UtcNow:O}: {fileCount} files, {lines} lines, {guards} guards ({lines / (double)guards:F1} lines per guard), {overrides} overrides, {methods} methods, {Environment.ProcessorCount} cores\n");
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
