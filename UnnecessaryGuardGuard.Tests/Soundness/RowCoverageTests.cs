using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Every catalog row is used by at least 50 generated programs on every seed of the full lane (6000 programs), counted without running the analyzer, except multi-assembly rows covered by dedicated two-assembly execution tests.</summary>
    [Trait("Lane", "Soundness")]
    [Trait("Slow", "true")]
    public sealed class RowCoverageTests
    {
        // Multi-assembly contract rows cannot be generated inside the single-assembly soundness batch (HarnessOptions.Default references no UggMarkedLib/UggUnmarkedLib);
        // they are covered by the two-assembly compile-and-run tests in SecondAssemblyContractTests.
        internal static readonly Dictionary<string, string> StandaloneCoveredRows = new(StringComparer.Ordinal)
        {
            ["contract.referenced-assembly-marked"] = nameof(SecondAssemblyContractTests.AContractFromAMarkedSecondAssemblyIsAFactTheCallersTestIsReportedAndRemovingItChangesNothingAsync),
            ["contract.referenced-assembly-unmarked"] = nameof(SecondAssemblyContractTests.AContractFromAnUnmarkedSecondAssemblyIsIgnoredTheCallersTestIsKeptAndRemovingItChangesTheOutputAsync),
        };

        public static TheoryData<ulong> Seeds => new() { 319004312UL, 2885332523UL, 1951452023UL };

        [Theory]
        [MemberData(nameof(Seeds))]
        public async Task EveryCatalogRowHasAtLeastFiftyProgramsOnTheSeedAsync(ulong seed)
        {
            AssertStandaloneTestsExist();

            LaneTally tally = await SoundnessLaneTests.RunLaneAsync(
                SoundnessLaneTests.FullLanePrograms,
                seed,
                (batch, _, counts) =>
                {
                    var programSpans = new List<ProgramSpan>();
                    string source = ProgramRenderer.RenderBatch(batch, new List<PartSpan>(), programSpans);
                    FactSourceTally.Record(source, programSpans, counts, AnalyzerHarness.Compile(HarnessOptions.Default, source));
                    return Task.CompletedTask;
                }).ConfigureAwait(true);

            IReadOnlyList<string> below = tally.RowsBelow(SoundnessLaneTests.MinimumProgramsPerRow)
                .Where(row => !StandaloneCoveredRows.ContainsKey(row))
                .ToList();

            Assert.True(
                below.Count == 0,
                "Rows with fewer than 50 programs on seed " + seed.ToString(CultureInfo.InvariantCulture) + ": "
                + string.Join(", ", below.Select(row => row + "=" + tally.ProgramsBySource.GetValueOrDefault(row).ToString(CultureInfo.InvariantCulture))));
        }

        private static void AssertStandaloneTestsExist()
        {
            foreach (KeyValuePair<string, string> entry in StandaloneCoveredRows)
            {
                Assert.Contains(FactSourceCatalog.Rows, row => string.Equals(row.Id, entry.Key, StringComparison.Ordinal));
                MethodInfo? method = typeof(SecondAssemblyContractTests).GetMethod(entry.Value, BindingFlags.Public | BindingFlags.Instance);
                Assert.NotNull(method);
                Assert.NotNull(method.GetCustomAttribute<FactAttribute>());
            }
        }
    }
}
