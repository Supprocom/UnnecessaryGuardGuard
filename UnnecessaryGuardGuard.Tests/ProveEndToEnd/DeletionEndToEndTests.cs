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

                public static void Report() => System.Console.Error.WriteLine(Skipped);
            }
            """;

        private static string Tests(bool nunit, bool more)
        {
            var test = nunit ? "[Test]" : "[Fact]";
            string Equal(string expected, string actual) => nunit ? "Assert.That(" + actual + ", Is.EqualTo(" + expected + "))" : "Assert.Equal(" + expected + ", " + actual + ")";
            var fixture = nunit ? "[TestFixture]\n" : string.Empty;
            var text = (nunit ? "using NUnit.Framework;\n" : "using Xunit;\n")
                + "\nnamespace E2E;\n\n"
                + fixture + "public class GateTests\n{\n"
                + "    " + test + " public void DefendedCountsNull() => " + Equal("-1", "Gate.Defended(null)") + ";\n"
                + "    " + test + " public void DefendedMeasures() => " + Equal("1", "Gate.Defended(\"x\")") + ";\n"
                + "    " + test + " public void UndefendedMeasures() => " + Equal("1", "Gate.Undefended(\"x\")") + ";\n"
                + "    " + test + " public void AssertionRuns() => " + Equal("1", "Gate.Assertion(1)") + ";\n}\n";
            return more
                ? text + "\n" + fixture + "public class MoreTests\n{\n    " + test + " public void UndefendedCountsNull() => " + Equal("-1", "Gate.Undefended(null)") + ";\n}\n"
                : text;
        }

        public DeletionEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        [Fact]
        public Task XunitV2TracesWhichTestsReachEachBranchAsync() =>
            DeletionAsync(Frameworks.XunitV2OnVsTest, nunit: false, "--filter FullyQualifiedName~E2E.GateTests.DefendedCountsNull", expectedFallbacks: 0);

        [Fact]
        public Task XunitV3TracesWhichTestsReachEachBranchAsync() =>
            DeletionAsync(Frameworks.XunitV3OnMicrosoftTestingPlatform, nunit: false, "--filter-query /*/E2E/GateTests", expectedFallbacks: 0);

        [Fact]
        public Task AFrameworkWithoutAHookFallsBackToTheWholeProjectAsync() =>
            DeletionAsync(Frameworks.NUnitOnVsTest, nunit: true, null, expectedFallbacks: 1);

        private static async Task DeletionAsync(FrameworkSpec framework, bool nunit, string? expectedFilter, int expectedFallbacks)
        {
            using var solution = new TinySolution(framework);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests(nunit, more: false));
            using var log = new StringWriter();
            var runner = new RecordingRunner(log);
            var cancellation = TestContext.Current.CancellationToken;
            try
            {
                Assert.Equal(0, await runner.RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));

                await CheckFirstRunAsync(solution, runner, expectedFilter, expectedFallbacks, cancellation).ConfigureAwait(true);

                // Second run, nothing changed: the defended branch reruns only the class of its red test.
                runner.Reset();
                var second = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Contains("1 defended (1 by cached tests), 1 undefended", second.Output, StringComparison.Ordinal);
                var secondTests = runner.Commands.Where(c => c.StartsWith("test ", StringComparison.Ordinal)).ToList();
                Assert.Equal(2, secondTests.Count);
                Assert.Single(secondTests, c => c.Contains("UGG_SWITCH_OFF=1", StringComparison.Ordinal) && c.Contains("E2E", StringComparison.Ordinal) && c.Contains("GateTests", StringComparison.Ordinal));

                // A test now hits and defends the second branch: every branch is defended, the exit code is 0.
                solution.WriteTests(Tests(nunit, more: true));
                runner.Reset();
                var third = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Equal(0, third.ExitCode);
                Assert.Contains("2 defended", third.Output, StringComparison.Ordinal);
                Assert.DoesNotContain("No test fails without this branch", third.Output, StringComparison.Ordinal);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw new InvalidOperationException(framework.Name + " deletion test failed. dotnet log:\n" + Tail(log.ToString()), ex);
            }
        }

        // First run: Defended is defended, Undefended is hit by no test (listed with no run), the assertion is not tested.
        private static async Task CheckFirstRunAsync(TinySolution solution, RecordingRunner runner, string? expectedFilter, int expectedFallbacks, System.Threading.CancellationToken cancellation)
        {
            runner.Reset();
            var first = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
            var line = Assert.Single(first.Output.Split('\n'), l => l.StartsWith("No test fails without this branch:", StringComparison.Ordinal));
            Assert.Contains("Lib/Gate.cs:" + (LineOf(Library, "public static int Undefended") + 2), line, StringComparison.Ordinal);
            Assert.EndsWith(" counts", line.TrimEnd('\r'), StringComparison.Ordinal);
            Assert.Contains("2 traced branch(es): 1 defended (0 by cached tests), 1 undefended, 0 unknown (timed out, no test went red), 0 not run (no test result); 0 had a run that timed out.", first.Output, StringComparison.Ordinal);
            Assert.Contains("2 site(s), 1 test project(s)", first.Progress, StringComparison.Ordinal);
            Assert.Contains(expectedFallbacks + " branch(es) fell back", first.Progress, StringComparison.Ordinal);
            Assert.Equal(1, first.ExitCode);
            Assert.Equal(1, runner.Count("build"));
            var firstTests = runner.Commands.Where(c => c.StartsWith("test ", StringComparison.Ordinal)).ToList();
            Assert.Equal(2, firstTests.Count);
            Assert.Single(firstTests, c => c.Contains("UGG_SWITCH_TRACE=", StringComparison.Ordinal));
            var switched = Assert.Single(firstTests, c => c.Contains("UGG_SWITCH_OFF=1", StringComparison.Ordinal));
            if (expectedFilter is null)
            {
                Assert.DoesNotContain("--filter", switched, StringComparison.Ordinal);
            }
            else
            {
                Assert.Contains(expectedFilter, switched, StringComparison.Ordinal);
                Assert.DoesNotContain("UndefendedMeasures", switched, StringComparison.Ordinal);
            }

            var cached = Assert.Single(await File.ReadAllLinesAsync(solution.DeletionCacheFile, cancellation).ConfigureAwait(true));
            Assert.Contains("E2E.GateTests|DefendedCountsNull|", cached, StringComparison.Ordinal);
        }

        // The line of the first line that contains the text, plus nothing: callers add the offset to the branch they mean.
        private static int LineOf(string source, string text) =>
            source.Split('\n').Select((l, i) => (l, i)).First(p => p.l.Contains(text, StringComparison.Ordinal)).i + 1;

        private static async Task<(int ExitCode, string Output, string Progress)> RunProveAsync(TinySolution solution, IDotnetRunner runner, System.Threading.CancellationToken cancellation)
        {
            using var output = new StringWriter();
            using var progress = new StringWriter();
            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, runner, progress, cancellation).ConfigureAwait(true);
            return (code, output.ToString(), progress.ToString());
        }

        private static string Tail(string text) => text.Length <= 12000 ? text : text.Substring(text.Length - 12000);
    }
}
