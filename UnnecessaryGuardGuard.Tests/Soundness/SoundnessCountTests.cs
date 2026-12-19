using System;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The lane fails when it checked nothing: a pass with zero paired executions, or with fewer programs than it was asked for, is impossible.</summary>
    public sealed class SoundnessCountTests
    {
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

        [Fact]
        public void TheSummaryNamesTheProgramsAndTheExecutions()
        {
            var tally = new LaneTally { Programs = 40, Executions = 1200 };

            Assert.StartsWith("Soundness lane: seed 7, 40 programs, reports checked  (round 0), later rounds: , 1200 paired executions, 0 failures,", SoundnessLaneTests.Summary(7, tally), StringComparison.Ordinal);
        }
    }
}
