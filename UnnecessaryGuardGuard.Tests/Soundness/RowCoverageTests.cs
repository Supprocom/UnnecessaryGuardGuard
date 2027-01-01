using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Every catalog row is used by at least 50 generated programs on every seed of the full lane (6000 programs), counted without running the analyzer.</summary>
    [Trait("Lane", "Soundness")]
    [Trait("Slow", "true")]
    public sealed class RowCoverageTests
    {
        public static TheoryData<ulong> Seeds => new() { 319004312UL, 2885332523UL, 1951452023UL };

        [Theory]
        [MemberData(nameof(Seeds))]
        public async Task EveryCatalogRowHasAtLeastFiftyProgramsOnTheSeedAsync(ulong seed)
        {
            LaneTally tally = await SoundnessLaneTests.RunLaneAsync(
                SoundnessLaneTests.FullLanePrograms,
                seed,
                (batch, _, counts) =>
                {
                    var programSpans = new List<ProgramSpan>();
                    string source = ProgramRenderer.RenderBatch(batch, new List<PartSpan>(), programSpans);
                    FactSourceTally.Record(source, programSpans, counts, AnalyzerHarness.Compile(GeneratedLibraries.Options, source));
                    return Task.CompletedTask;
                }).ConfigureAwait(true);

            List<string> below = tally.RowsBelow(SoundnessLaneTests.MinimumProgramsPerRow).ToList();

            Assert.True(
                below.Count == 0,
                "Rows with fewer than 50 programs on seed " + seed.ToString(CultureInfo.InvariantCulture) + ": "
                + string.Join(", ", below.Select(row => row + "=" + tally.ProgramsBySource.GetValueOrDefault(row).ToString(CultureInfo.InvariantCulture))));
        }
    }
}
