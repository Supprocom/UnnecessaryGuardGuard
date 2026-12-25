using System;
using System.Collections.Generic;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>The comparison of two builds' steps goes red on what an unchanged rebuild with UGG may not run.</summary>
    public sealed class BuildStepViolationTests
    {
        private static readonly IReadOnlySet<string> Declared = new HashSet<string>(StringComparer.Ordinal) { "Ours" };

        private static BuildStepLog Steps(params (string Target, string Task)[] steps)
        {
            var log = new BuildStepLog();
            foreach (var (target, task) in steps)
            {
                log.Targets.Add(("Lib", target));
                log.Tasks.Add(("Lib", target, task));
            }

            return log;
        }

        [Fact]
        public void UggsTargetsThatOnlyReportAreAllowed() =>
            Assert.Empty(BuildStepLog.Violations(Steps(("Build", "Copy")), Steps(("Build", "Copy"), ("Ours", "Error"), ("Ours", "MSBuild")), Declared));

        [Theory]
        [InlineData("Ours", "Exec")]
        [InlineData("Ours", "Csc")]
        [InlineData("Build", "Csc")]
        [InlineData("Another", "Error")]
        public void AnythingElseIsReported(string target, string task) =>
            Assert.NotEmpty(BuildStepLog.Violations(Steps(("Build", "Copy")), Steps(("Build", "Copy"), (target, task)), Declared));

        [Fact]
        public void AStepThatOnlyTheBuildWithoutUggRanIsReported() =>
            Assert.NotEmpty(BuildStepLog.Violations(Steps(("Build", "Copy")), Steps(), Declared));
    }
}
