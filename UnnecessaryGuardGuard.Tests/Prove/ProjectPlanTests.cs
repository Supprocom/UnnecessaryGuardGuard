using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProjectPlanTests
    {
        private static readonly string[] Expected = { "Ns.A.One", "Ns.B.Two" };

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

        [Fact]
        public void MalformedTraceLinesAreIgnored() =>
            Assert.Empty(Hits("x\tA\nno tab\n\n1\n"));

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
