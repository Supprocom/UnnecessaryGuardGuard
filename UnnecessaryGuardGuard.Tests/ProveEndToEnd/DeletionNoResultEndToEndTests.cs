using System;
using System.Threading;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>
    /// A test project whose run with nothing switched off writes no TRX gives no branch a verdict: never "defended", the summary counts
    /// it as not run, and the exit code is 1. A global.json in the test project's own folder (what <c>dotnet new xunit3</c> writes)
    /// selects the platform for that project. Run alone with --filter-trait "Lane=ProveEndToEnd".
    /// </summary>
    [Trait("Lane", "ProveEndToEnd")]
    [Trait("Slow", "true")]
    public sealed class DeletionNoResultEndToEndTests
    {
        private const string Library = """
            using System;

            namespace E2E;

            public static class Fees
            {
                public static decimal Fee(decimal? rate) => TakerFee(rate);

                private static decimal TakerFee(decimal? rate) =>
                    rate ?? throw new ArgumentNullException(nameof(rate), "No taker fee rate is known.");
            }
            """;

        private const string Tests = """
            using System;
            using Xunit;

            namespace E2E;

            public class GateTests
            {
                [Fact] public void NullRateThrows() => Assert.Throws<ArgumentNullException>(() => Fees.Fee(null));
            }
            """;

        public DeletionNoResultEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        private static async Task<(int Code, string Output, string Progress)> ProveAsync(TinySolution solution, ProveOptions? options = null)
        {
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true);
            using var output = new StringWriter();
            using var progress = new StringWriter();
            var code = await ProveCommand.RunAsync(solution.SolutionPath, options ?? new ProveOptions(), output, new ProcessDotnetRunner(log), progress, cancellation).ConfigureAwait(true);
            return (code, output.ToString(), progress.ToString());
        }

        [Fact]
        public async Task ABaselineThatWritesNoTrxGivesNoDefendedAndExitCode1()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);
            solution.DeleteGlobalJson();

            var (code, output, progress) = await ProveAsync(solution).ConfigureAwait(true);

            var lines = output.Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
            Assert.Contains(
                "Prove couldn't run the tests in Tests: its run with nothing switched off wrote no result. "
                + "Two causes seen: a Microsoft.Testing.Platform project (the xunit.v3 package, not xunit.v3.mtp-off) with no global.json at or above the solution folder that sets \"test\": { \"runner\": \"Microsoft.Testing.Platform\" }; "
                + "an MSTest project on Microsoft.Testing.Platform without the Microsoft.Testing.Extensions.TrxReport package. "
                + "The dotnet test output above names the error.",
                lines,
                StringComparer.Ordinal);
            Assert.Contains(
                "ugg prove: deletion test: 1 traced branch(es): 0 defended (0 by cached tests), 0 undefended, 0 unknown (timed out, no test went red), 1 not run (no test result); 0 had a run that timed out.",
                lines,
                StringComparer.Ordinal);
            var row = Assert.Single(progress.Split('\n').Select(l => l.TrimEnd('\r')), l => l.StartsWith("[1/1]", StringComparison.Ordinal));
            Assert.Matches(@"^\[1/1\] not run Lib/Gate\.cs:\d+ refuse throws: 0 test\(s\), no test result, \d+\.\ds$", row);
            Assert.DoesNotContain(lines, l => l.StartsWith("Not run (no test result", StringComparison.Ordinal) || l.StartsWith("ugg prove: not run (no test result)", StringComparison.Ordinal));
            Assert.DoesNotContain("defended", progress.Replace("undefended", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
            Assert.Equal(1, code);
        }

        [Fact]
        public async Task ATestProjectsOwnGlobalJsonSelectsItsPlatformAndTheBranchIsDefended()
        {
            using var solution = new TinySolution(Frameworks.XunitV3Template);
            solution.UseTheTemplateGlobalJson();

            var (code, output, progress) = await ProveAsync(solution).ConfigureAwait(true);

            Assert.DoesNotContain("Prove couldn't run the tests", output, StringComparison.Ordinal);
            Assert.Contains("1 defended", output, StringComparison.Ordinal);
            Assert.Contains("0 not run (no test result)", output, StringComparison.Ordinal);
            Assert.Contains("defended", progress, StringComparison.Ordinal);
            Assert.Equal(0, code);
        }

        [Fact]
        public async Task TheSolutionFoldersGlobalJsonStillDefendsTheBranch()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);

            var (code, output, _) = await ProveAsync(solution).ConfigureAwait(true);

            Assert.Contains("1 defended", output, StringComparison.Ordinal);
            Assert.Equal(0, code);
        }

        [Fact]
        public async Task AGlobalJsonAboveTheSolutionFolderIsInTheCopyAndTheBranchIsDefended()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);
            solution.UseGlobalJsonAboveTheSolution();

            var (code, output, _) = await ProveAsync(solution).ConfigureAwait(true);

            Assert.DoesNotContain("Prove couldn't run the tests", output, StringComparison.Ordinal);
            Assert.Contains("1 defended", output, StringComparison.Ordinal);
            Assert.Equal(0, code);
        }

        [Fact]
        public async Task ADeleteModeRunThatWritesNoResultIsNotRunNeverDefended()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);
            solution.DeleteGlobalJson();

            var (code, output, progress) = await ProveAsync(solution, new ProveOptions(DeleteProjectGlob: "Lib")).ConfigureAwait(true);

            Assert.Contains("[1/1] not run ", progress, StringComparison.Ordinal);
            Assert.DoesNotContain("defended", progress.Replace("undefended", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
            Assert.Contains("1 not run (no test result)", output, StringComparison.Ordinal);
            Assert.Equal(1, code);
        }

        [Fact]
        public async Task AProofRunWithNothingSwitchedOffThatWritesNoResultSaysWhatTheDeletionTestSays()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);
            solution.DeleteGlobalJson();
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true);
            using var output = new StringWriter();

            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new ProcessDotnetRunner(log), null, cancellation).ConfigureAwait(true);

            Assert.Contains(
                "Prove couldn't run the tests in Tests: its run with nothing switched off wrote no result. "
                + "Two causes seen: a Microsoft.Testing.Platform project (the xunit.v3 package, not xunit.v3.mtp-off) with no global.json at or above the solution folder that sets \"test\": { \"runner\": \"Microsoft.Testing.Platform\" }; "
                + "an MSTest project on Microsoft.Testing.Platform without the Microsoft.Testing.Extensions.TrxReport package. "
                + "The dotnet test output above names the error.",
                output.ToString().Split('\n'),
                StringComparer.Ordinal);
            Assert.DoesNotContain("add a TRX reporter", output.ToString(), StringComparison.Ordinal);
            Assert.Equal(1, code);
        }

        private sealed class SkipRunsWithASwitchOffRunner : IDotnetRunner
        {
            private readonly ProcessDotnetRunner _inner;

            public SkipRunsWithASwitchOffRunner(TextWriter log) => _inner = new ProcessDotnetRunner(log);

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken) =>
                string.Equals(arguments[0], "test", StringComparison.Ordinal) && arguments.Any(a => a.Contains("UGG_SWITCH_OFF=", StringComparison.Ordinal))
                    ? Task.FromResult(0)
                    : _inner.RunAsync(workingDirectory, arguments, cancellationToken);
        }

        [Fact]
        public async Task AProofRunWithAGuardSwitchedOffThatWritesNoResultDoesNotSayNothingWasSwitchedOff()
        {
            using var solution = new TinySolution(Frameworks.XunitV3OnMicrosoftTestingPlatform);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true);
            using var output = new StringWriter();

            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new SkipRunsWithASwitchOffRunner(log), null, cancellation).ConfigureAwait(true);

            var text = output.ToString();
            Assert.Contains("add a TRX reporter to run proofs in project Tests", text, StringComparison.Ordinal);
            Assert.DoesNotContain("its run with nothing switched off wrote no result", text, StringComparison.Ordinal);
            Assert.Equal(1, code);
        }
    }
}
