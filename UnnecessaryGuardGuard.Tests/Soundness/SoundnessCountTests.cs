using System;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The lane fails when it checked nothing: a pass with zero paired executions, or with fewer programs than it was asked for, is impossible.</summary>
    public sealed class SoundnessCountTests
    {
        private static readonly ulong[] WithExtraSeeds = { 42UL, 2885332523UL, 1951452023UL, 7UL, 9UL };

        [Fact]
        public async Task ARunWhoseBatchCheckDoesNothingFailsTheLane()
        {
            LaneTally tally = await SoundnessLaneTests.RunLaneAsync(40, seed: 1, (_, _, _) => Task.CompletedTask).ConfigureAwait(true);

            Assert.Equal(40, tally.Programs);
            Assert.Equal(0, tally.Executions);
            string? problem = SoundnessLaneTests.Verdict(tally, 40);
            Assert.NotNull(problem);
            Assert.Contains("0 paired executions", problem, StringComparison.Ordinal);
        }

        [Fact]
        public void ARunThatGeneratedFewerProgramsThanAskedFailsTheLane()
        {
            var tally = new LaneTally { Programs = 20, Executions = 1200 };

            string? problem = SoundnessLaneTests.Verdict(tally, 40);

            Assert.NotNull(problem);
            Assert.Contains("20 programs of the 40 asked", problem, StringComparison.Ordinal);
        }

        [Fact]
        public void ARunWithTheAskedProgramsAndSomeExecutionsPasses()
        {
            var tally = new LaneTally { Programs = 40, Executions = 1200 };

            Assert.Null(SoundnessLaneTests.Verdict(tally, 40));
        }

        [Theory]
        [InlineData("STILL-UNREACHED")]
        [InlineData("CONTEXT-ONLY")]
        public void ARunWithAPairThatNeverReachedItsGuardFailsTheLane(string cls)
        {
            var tally = new LaneTally { Programs = 40, Executions = 1200 };
            var program = new ProgramSpec("P1", "double", System.Array.Empty<ProgramItem>());
            tally.RecordPair(program, "UGG1001", new ProgramEdit(0, new System.Collections.Generic.HashSet<int> { 0 }, onlyWhen: null), 0, cls, "message", "detail");

            string? problem = SoundnessLaneTests.Verdict(tally, 40);

            Assert.NotNull(problem);
            Assert.Contains("INPUT-GAP", problem, StringComparison.Ordinal);
            Assert.Contains("INPUT-GAP 1", tally.PairSummary(), StringComparison.Ordinal);
        }

        [Fact]
        public void ARunWhoseUnreachedPairsAreDeadOrReachedLateOrInContextPasses()
        {
            var tally = new LaneTally { Programs = 40, Executions = 1200 };
            var program = new ProgramSpec("P1", "double", System.Array.Empty<ProgramItem>());
            var edit = new ProgramEdit(0, new System.Collections.Generic.HashSet<int> { 0 }, onlyWhen: null);
            foreach (string cls in new[] { "EXERCISED", "DEAD", "EXERCISED-LATE", "IN-CONTEXT" })
            {
                tally.RecordPair(program, "UGG1001", edit, 0, cls, "message", string.Empty);
            }

            Assert.Null(SoundnessLaneTests.Verdict(tally, 40));
            Assert.Contains("4 checked", tally.PairSummary(), StringComparison.Ordinal);
        }

        [Fact]
        public void ExtraSeedsComeAfterTheCommitSeedAndTheRegressionSeedsWithoutRepeatingOne()
        {
            Assert.Equal(WithExtraSeeds, SoundnessLaneTests.SeedsToRun(42UL, "7, 9,2885332523"));
        }

        [Fact]
        public void AFullLaneRunWithARowBelowFiftyProgramsFailsTheLane()
        {
            var tally = new LaneTally { Programs = SoundnessLaneTests.FullLanePrograms, Executions = 1200 };

            string? problem = SoundnessLaneTests.Verdict(tally, SoundnessLaneTests.FullLanePrograms);

            Assert.NotNull(problem);
            Assert.Contains("fewer than 50 programs", problem, StringComparison.Ordinal);
        }

        [Fact]
        public void TheSummaryNamesTheProgramsAndTheExecutions()
        {
            var tally = new LaneTally { Programs = 40, Executions = 1200 };

            Assert.StartsWith("Soundness lane: seed 7, 40 programs, reports checked  (round 0), later rounds: , 1200 paired executions, 0 failures,", SoundnessLaneTests.Summary(7, tally), StringComparison.Ordinal);
        }
    }
}
