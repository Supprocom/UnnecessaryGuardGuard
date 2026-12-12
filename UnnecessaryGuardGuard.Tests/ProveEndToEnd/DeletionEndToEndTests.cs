using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>
    /// Spec 10.3, the deletion test, on a tiny solution: a traced branch a test defends passes, one no test defends is listed,
    /// an assertion is not tested, and a cached rerun runs only the tests that went red. Run alone with --filter-trait "Lane=ProveEndToEnd".
    /// </summary>
    [Trait("Lane", "ProveEndToEnd")]
    [Trait("Slow", "true")]
    public sealed class DeletionEndToEndTests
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

                public static int Undefended(string? s)
                {
                    if (s == null) { Skipped++; return -1; }
                    return s.Length;
                }

                public static int Assertion(int x)
                {
                    switch (x)
                    {
                        case 1: return 1;
                        default: throw new System.Diagnostics.UnreachableException();
                    }
                }
            }
            """;

        private const string TestsWithOneDefence = """
            using Xunit;

            namespace E2E;

            public class GateTests
            {
                [Fact]
                public void DefendedCountsNull() => Assert.Equal(-1, Gate.Defended(null));

                [Fact]
                public void DefendedMeasures() => Assert.Equal(1, Gate.Defended("x"));

                [Fact]
                public void UndefendedMeasures() => Assert.Equal(1, Gate.Undefended("x"));

                [Fact]
                public void AssertionRuns() => Assert.Equal(1, Gate.Assertion(1));
            }
            """;

        private const string TestsWithBothDefences = TestsWithOneDefence + """


            public class MoreTests
            {
                [Fact]
                public void UndefendedCountsNull() => Assert.Equal(-1, E2E.Gate.Undefended(null));
            }
            """;

        public DeletionEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        [Fact]
        public async Task AnUndefendedBranchIsListedAndACachedRerunRunsOnlyTheRedTestsAsync()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(TestsWithOneDefence);
            using var log = new StringWriter();
            var runner = new RecordingRunner(log);
            var cancellation = TestContext.Current.CancellationToken;
            try
            {
                Assert.Equal(0, await runner.RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));

                // First run: Defended is defended, Undefended is listed, the assertion is not tested. One build.
                runner.Reset();
                var first = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                var listed = first.Output.Split('\n').Where(l => l.StartsWith("No test fails without this branch:", StringComparison.Ordinal)).ToList();
                var line = Assert.Single(listed);
                Assert.Contains("Lib/Gate.cs:" + (LineOf(Library, "public static int Undefended") + 2), line, StringComparison.Ordinal);
                Assert.EndsWith(" counts", line.TrimEnd('\r'), StringComparison.Ordinal);
                Assert.Contains("2 traced branch(es) tested, 1 defended (0 by cached tests), 1 undefended, 0 timeout(s)", first.Output, StringComparison.Ordinal);
                Assert.Equal(1, first.ExitCode);
                Assert.Equal(1, runner.Count("build"));
                Assert.True(File.Exists(solution.DeletionCacheFile));
                var cached = Assert.Single(await File.ReadAllLinesAsync(solution.DeletionCacheFile, cancellation).ConfigureAwait(true));
                Assert.Contains("E2E.GateTests|DefendedCountsNull|", cached, StringComparison.Ordinal);

                // Second run, nothing changed: the defended branch reruns only its red tests' class; the undefended one runs the whole project.
                runner.Reset();
                var second = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Contains("1 defended (1 by cached tests), 1 undefended", second.Output, StringComparison.Ordinal);
                var tests = runner.Commands.Where(c => c.StartsWith("test ", StringComparison.Ordinal)).ToList();
                Assert.Equal(3, tests.Count);
                Assert.Single(tests, c => c.Contains("--filter FullyQualifiedName~E2E.GateTests.", StringComparison.Ordinal));

                // A test now defends the second branch: every branch is defended, the exit code is 0.
                solution.WriteTests(TestsWithBothDefences);
                runner.Reset();
                var third = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Equal(0, third.ExitCode);
                Assert.Contains("2 defended", third.Output, StringComparison.Ordinal);
                Assert.DoesNotContain("No test fails without this branch", third.Output, StringComparison.Ordinal);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw new InvalidOperationException("deletion test failed. dotnet log:\n" + Tail(log.ToString()), ex);
            }
        }

        // The line of the first line that contains the text, plus nothing: callers add the offset to the branch they mean.
        private static int LineOf(string source, string text) =>
            source.Split('\n').Select((l, i) => (l, i)).First(p => p.l.Contains(text, StringComparison.Ordinal)).i + 1;

        private static async Task<(int ExitCode, string Output)> RunProveAsync(TinySolution solution, IDotnetRunner runner, System.Threading.CancellationToken cancellation)
        {
            using var output = new StringWriter();
            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, runner, cancellation).ConfigureAwait(true);
            return (code, output.ToString());
        }

        private static string Tail(string text) => text.Length <= 12000 ? text : text.Substring(text.Length - 12000);
    }
}
