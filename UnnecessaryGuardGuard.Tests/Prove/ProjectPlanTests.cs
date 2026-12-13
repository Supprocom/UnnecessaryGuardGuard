using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProjectPlanTests
    {
        private static readonly string[] Expected = { "Ns.A.One", "Ns.B.Two" };

        private static readonly string[] OnlyOne = { "Ns.A.One" };
        private static readonly string[] Named = { "Ns.A.One", "Ns.B.Two" };

        private static Dictionary<int, ISet<string>> Hits(string trace) => ProjectPlan.ParseTrace(trace);

        [Fact]
        public void ABranchNoTestHitRunsNothing()
        {
            var plan = ProjectPlan.Choose(Hits("1\tNs.A.One\n"), 2);

            Assert.False(plan.Run);
        }

        [Fact]
        public void ABranchRunsOnlyTheTestsThatHitIt()
        {
            var plan = ProjectPlan.Choose(Hits("1\tNs.B.Two\n1\tNs.A.One\n2\tNs.A.Other\n1\tNs.A.One\n"), 1);

            Assert.True(plan.Run);
            Assert.Equal(Expected, plan.Tests.ToArray());
            Assert.False(plan.Fallback);
        }

        [Fact]
        public void AHitWithNoKnownTestRunsTheWholeProject()
        {
            var plan = ProjectPlan.Choose(Hits("1\tNs.A.One\n1\t?\n"), 1);

            Assert.True(plan.Run);
            Assert.True(plan.Tests.IsEmpty);
            Assert.True(plan.Fallback);
        }

        [Fact]
        public void AProjectWithoutATracedBaselineRunsWhole()
        {
            var plan = ProjectPlan.Choose(null, 1);

            Assert.True(plan.Run);
            Assert.True(plan.Tests.IsEmpty);
            Assert.False(plan.Fallback);
        }

        [Fact]
        public void ManyHittingTestsRunTheWholeProject()
        {
            var trace = string.Concat(Enumerable.Range(0, ProveLimits.Defaults.MaxSelectedTests + 1).Select(i => "1\tNs.A.T" + i + "\n"));

            var plan = ProjectPlan.Choose(Hits(trace), 1);

            Assert.True(plan.Run);
            Assert.True(plan.Tests.IsEmpty);
        }

        [Theory]
        [InlineData("x\tA\n", 1, "x\tA")]
        [InlineData("1\tNs.A.One\nno tab\n", 2, "no tab")]
        [InlineData("1\tNs.A.One\n\n1\n", 3, "1")]
        [InlineData("1\tNs.A.One\n1 Ns.B.Two\n", 2, "1 Ns.B.Two")]
        [InlineData("1\tNs.A.One\textra\tfield\n", 1, "1\tNs.A.One\textra\tfield")]
        public void AMalformedTraceLineIsAnErrorNamingTheFileAndTheLine(string trace, int line, string text)
        {
            var problem = Assert.Throws<System.IO.InvalidDataException>(() => ProjectPlan.ParseTrace(trace, "/t/trace.txt"));

            Assert.Equal("trace file /t/trace.txt line " + line + ": expected 'N<TAB>test', got '" + text + "'", problem.Message);
        }

        [Fact]
        public async System.Threading.Tasks.Task ACorruptTraceFileIsAFailureOfTheRunAndNoHitsAsync()
        {
            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ugg-trace-" + System.Guid.NewGuid().ToString("N") + ".txt");
            await System.IO.File.WriteAllTextAsync(path, "1\tNs.A.One\n1 Ns.B.Two\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
            try
            {
                var failures = new List<string>();

                var hits = await DeletionRunner.ReadTraceAsync(path, failures, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Null(hits);
                Assert.Equal("trace file " + path + " line 2: expected 'N<TAB>test', got '1 Ns.B.Two'", Assert.Single(failures));
                Assert.Equal(1, ProveCommand.ExitCode(failures.Count, DeletionResult.None));
            }
            finally
            {
                System.IO.File.Delete(path);
            }
        }

        [Fact]
        public async System.Threading.Tasks.Task AGoodTraceFileGivesItsHitsAsync()
        {
            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ugg-trace-" + System.Guid.NewGuid().ToString("N") + ".txt");
            await System.IO.File.WriteAllTextAsync(path, "1\tNs.A.One\n1\tNs.B.Two\n2\tNs.A.One\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
            try
            {
                var failures = new List<string>();

                var hits = await DeletionRunner.ReadTraceAsync(path, failures, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Empty(failures);
                Assert.Equal(Named, hits?[1].OrderBy(t => t, System.StringComparer.Ordinal).ToArray());
                Assert.Equal(OnlyOne, hits?[2].ToArray());
            }
            finally
            {
                System.IO.File.Delete(path);
            }
        }

        [Fact]
        public void TheTestFilterNamesTheTestsWithoutTheClassFilter()
        {
            var args = TestCommandLine.Build(TestPlatform.VsTest, "/p/T.csproj", null, "Release", "/r", "ugg.trx", 4, Named, "/t/trace.txt");

            Assert.Contains(args, a => string.Equals(a, "FullyQualifiedName~Ns.A.One|FullyQualifiedName~Ns.B.Two", System.StringComparison.Ordinal));
            Assert.Contains(args, a => string.Equals(a, "UGG_SWITCH_OFF=4", System.StringComparison.Ordinal));
            Assert.Contains(args, a => string.Equals(a, "UGG_SWITCH_TRACE=/t/trace.txt", System.StringComparison.Ordinal));
        }
    }
}
