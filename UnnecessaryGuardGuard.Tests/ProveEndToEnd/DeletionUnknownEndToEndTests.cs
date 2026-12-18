using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>
    /// A deletion run that times out proves nothing: <c>ugg prove</c> names the branch as unknown and exits non-zero. The runs that
    /// switch a branch off time out (a fake runner stands in for the stopped process); the build and the baseline run for real.
    /// Run alone with --filter-trait "Lane=ProveEndToEnd".
    /// </summary>
    [Trait("Lane", "ProveEndToEnd")]
    [Trait("Slow", "true")]
    public sealed class DeletionUnknownEndToEndTests
    {
        private const string Library = """
            namespace E2E;

            public static class Gate
            {
                public static int Skipped;

                public static int Defended(string? s)
                {
                    if (s == null) { Skipped++; return -1; }
                    return s.Length;
                }

                public static void Report() => System.Console.Error.WriteLine(Skipped);
            }
            """;

        private const string Tests = """
            using Xunit;

            namespace E2E;

            public class GateTests
            {
                [Fact] public void DefendedCountsNull() => Assert.Equal(-1, Gate.Defended(null));
                [Fact] public void DefendedMeasures() => Assert.Equal(1, Gate.Defended("x"));
            }
            """;

        private sealed class TimeOutWhenASwitchIsOffRunner : IDotnetRunner
        {
            private readonly ProcessDotnetRunner _inner;

            public TimeOutWhenASwitchIsOffRunner(TextWriter log) => _inner = new ProcessDotnetRunner(log);

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                if (string.Equals(arguments[0], "test", StringComparison.Ordinal) && arguments.Any(a => a.Contains("UGG_SWITCH_OFF=", StringComparison.Ordinal)))
                {
                    throw new OperationCanceledException("simulated timeout");
                }

                return _inner.RunAsync(workingDirectory, arguments, cancellationToken);
            }
        }

        private sealed class TimeOutOnceWhenASwitchIsOffRunner : IDotnetRunner
        {
            private readonly ProcessDotnetRunner _inner;
            private bool _timedOut;

            public TimeOutOnceWhenASwitchIsOffRunner(TextWriter log) => _inner = new ProcessDotnetRunner(log);

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                if (!_timedOut && string.Equals(arguments[0], "test", StringComparison.Ordinal) && arguments.Any(a => a.Contains("UGG_SWITCH_OFF=", StringComparison.Ordinal)))
                {
                    _timedOut = true;
                    throw new OperationCanceledException("simulated timeout");
                }

                return _inner.RunAsync(workingDirectory, arguments, cancellationToken);
            }
        }

        private sealed class TimeOutTheBaselineOnceRunner : IDotnetRunner
        {
            private readonly ProcessDotnetRunner _inner;
            private bool _timedOut;

            public TimeOutTheBaselineOnceRunner(TextWriter log) => _inner = new ProcessDotnetRunner(log);

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                if (!_timedOut && string.Equals(arguments[0], "test", StringComparison.Ordinal) && arguments.Any(a => a.Contains("UGG_SWITCH_TRACE=", StringComparison.Ordinal)))
                {
                    _timedOut = true;
                    throw new OperationCanceledException("simulated timeout");
                }

                return _inner.RunAsync(workingDirectory, arguments, cancellationToken);
            }
        }

        public DeletionUnknownEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        [Fact]
        public async Task ARunThatTimesOutTwiceGivesAnUnknownBranchAndExitCode1()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            Assert.Equal(0, await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));
            using var output = new StringWriter();
            using var progress = new StringWriter();

            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new TimeOutWhenASwitchIsOffRunner(log), progress, cancellation).ConfigureAwait(true);

            var text = output.ToString();
            var line = Assert.Single(text.Split('\n'), l => l.StartsWith("Unknown (the test runs timed out", StringComparison.Ordinal));
            Assert.Contains("Lib/Gate.cs:", line, StringComparison.Ordinal);
            Assert.Contains("1 unknown (timed out, no test went red)", text, StringComparison.Ordinal);
            Assert.DoesNotContain("No test fails without this branch", text, StringComparison.Ordinal);
            Assert.Contains("unknown (timeout)", progress.ToString(), StringComparison.Ordinal);
            Assert.Contains("ugg prove: limits: ", text, StringComparison.Ordinal);
            Assert.Equal(1, code);
        }

        [Fact]
        public async Task TheFourVerdictsOfASummaryAddUpToTheTracedBranchesEvenWithATimedOutRun()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            Assert.Equal(0, await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));
            using var output = new StringWriter();

            await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new TimeOutWhenASwitchIsOffRunner(log), null, cancellation).ConfigureAwait(true);

            var summary = Assert.Single(output.ToString().Split('\n'), l => l.StartsWith("ugg prove: deletion test:", StringComparison.Ordinal));
            var match = System.Text.RegularExpressions.Regex.Match(
                summary,
                @"^ugg prove: deletion test: (?<traced>\d+) traced branch\(es\): (?<defended>\d+) defended \(\d+ by cached tests\), (?<undefended>\d+) undefended, (?<unknown>\d+) unknown \(timed out, no test went red\), (?<notrun>\d+) not run \(no test result\); (?<timedout>\d+) had a run that timed out\.$",
                System.Text.RegularExpressions.RegexOptions.None,
                TimeSpan.FromSeconds(5));
            Assert.True(match.Success, summary);
            int Count(string name) => int.Parse(match.Groups[name].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.Equal(Count("traced"), Count("defended") + Count("undefended") + Count("unknown") + Count("notrun"));
            Assert.Equal(1, Count("unknown"));
            Assert.Equal(1, Count("timedout"));
        }

        [Fact]
        public async Task ARunThatTimesOutOnceAndIsRecheckedIsCountedAsATimedOutRunWithItsVerdict()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            Assert.Equal(0, await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));
            using var output = new StringWriter();

            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new TimeOutOnceWhenASwitchIsOffRunner(log), null, cancellation).ConfigureAwait(true);

            Assert.Contains(
                "ugg prove: deletion test: 1 traced branch(es): 1 defended (0 by cached tests), 0 undefended, 0 unknown (timed out, no test went red), 0 not run (no test result); 1 had a run that timed out.",
                output.ToString().Split('\n').Select(l => l.TrimEnd('\r')),
                StringComparer.Ordinal);
            Assert.Equal(0, code);
        }

        [Fact]
        public async Task ABaselineThatTimesOutOnceAndIsRecheckedIsSaidOnItsOwnLineAndNotCountedAsABranch()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var cancellation = TestContext.Current.CancellationToken;
            Assert.Equal(0, await new ProcessDotnetRunner(log).RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));
            using var output = new StringWriter();

            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, new TimeOutTheBaselineOnceRunner(log), null, cancellation).ConfigureAwait(true);

            var lines = output.ToString().Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
            Assert.Equal("The run with nothing switched off timed out once and was run again. [draft text]", Assert.Single(lines, l => l.StartsWith("The run with nothing switched off", StringComparison.Ordinal)));
            Assert.Contains(
                "ugg prove: deletion test: 1 traced branch(es): 1 defended (0 by cached tests), 0 undefended, 0 unknown (timed out, no test went red), 0 not run (no test result); 0 had a run that timed out.",
                lines,
                StringComparer.Ordinal);
            Assert.Equal(0, code);
        }
    }
}
