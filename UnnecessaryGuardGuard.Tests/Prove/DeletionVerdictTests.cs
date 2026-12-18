using System;
using System.Collections.Immutable;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class DeletionVerdictTests
    {
        private static readonly DeletionBaseline Baseline = new(3, ImmutableHashSet.Create(("Ns.Gate", "AlreadyRed")), TimeSpan.FromSeconds(2));

        private static ProjectRun Run(int exit, params (string Method, string Outcome)[] rows)
        {
            var builder = ImmutableArray.CreateBuilder<TrxRow>();
            foreach (var (method, outcome) in rows)
            {
                builder.Add(new TrxRow("Ns.Gate", method, outcome));
            }

            return new ProjectRun(builder.ToImmutable(), exit, false);
        }

        [Fact]
        public void AFailedTestIsRedAndNamed()
        {
            var verdict = DeletionVerdict.Judge(Run(1, ("A", "Passed"), ("B", "Failed"), ("C", "Passed")), Baseline);

            Assert.True(verdict.Red);
            Assert.Equal(new[] { ("Ns.Gate", "B") }, System.Linq.Enumerable.ToArray(verdict.FailedTests));
        }

        [Fact]
        public void ATestThatAlreadyFailedWithNothingSwitchedOffProvesNothing()
        {
            var verdict = DeletionVerdict.Judge(Run(1, ("A", "Passed"), ("AlreadyRed", "Failed"), ("C", "Passed")), Baseline);

            Assert.False(verdict.Red);
        }

        [Fact]
        public void AllPassingIsGreen() =>
            Assert.False(DeletionVerdict.Judge(Run(0, ("A", "Passed"), ("B", "Passed"), ("C", "Passed")), Baseline).Red);

        [Fact]
        public void ATimeoutIsUnknown()
        {
            var verdict = DeletionVerdict.Judge(new ProjectRun(null, 0, true), Baseline);

            Assert.True(verdict.Unknown);
            Assert.False(verdict.Red);
        }

        [Fact]
        public void ARunThatWroteNoResultIsNotRunAndNeverRed()
        {
            var verdict = DeletionVerdict.Judge(new ProjectRun(null, 1, false), Baseline);

            Assert.True(verdict.NoResult);
            Assert.False(verdict.Red);
            Assert.False(verdict.Unknown);
        }

        [Fact]
        public void ACrashedHostThatStoppedWritingResultsIsRed() =>
            Assert.True(DeletionVerdict.Judge(Run(1, ("A", "Passed")), Baseline).Red);

        [Fact]
        public void ANonZeroExitWithEveryResultPresentIsNotACrash() =>
            Assert.False(DeletionVerdict.Judge(Run(8, ("A", "Passed"), ("B", "Passed"), ("C", "Passed")), Baseline).Red);
    }
}
