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
    /// A corrupt line in the deletion cache is a cache miss, said aloud: the branch is tested again and the result equals a run with a
    /// clean cache. Run alone with --filter-trait "Lane=ProveEndToEnd".
    /// </summary>
    [Trait("Lane", "ProveEndToEnd")]
    [Trait("Slow", "true")]
    public sealed class DeletionCorruptCacheEndToEndTests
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

        public DeletionCorruptCacheEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        private static async Task<(int ExitCode, string Output)> ProveAsync(TinySolution solution, RecordingRunner runner)
        {
            using var output = new StringWriter();
            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, runner, null, TestContext.Current.CancellationToken).ConfigureAwait(true);
            return (code, output.ToString());
        }

        [Fact]
        public async Task ACorruptCacheLineIsSaidAloudAndTheBranchIsTestedAgainWithTheResultOfACleanRun()
        {
            using var solution = new TinySolution(Frameworks.XunitV2OnVsTest);
            solution.WriteLibrary(Library);
            solution.WriteTests(Tests);
            using var log = new StringWriter();
            var runner = new RecordingRunner(log);
            var cancellation = TestContext.Current.CancellationToken;
            Assert.Equal(0, await runner.RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));

            var first = await ProveAsync(solution, runner).ConfigureAwait(true);
            Assert.Equal(0, first.ExitCode);
            Assert.Contains("1 defended (0 by cached tests)", first.Output, StringComparison.Ordinal);

            runner.Reset();
            var clean = await ProveAsync(solution, runner).ConfigureAwait(true);
            Assert.Contains("1 defended (1 by cached tests)", clean.Output, StringComparison.Ordinal);
            Assert.DoesNotContain("malformed", clean.Output, StringComparison.Ordinal);

            var lines = await File.ReadAllLinesAsync(solution.DeletionCacheFile, cancellation).ConfigureAwait(true);
            Assert.Single(lines);
            await File.WriteAllTextAsync(solution.DeletionCacheFile, lines[0].Replace('\t', ' ') + "\n", cancellation).ConfigureAwait(true);

            runner.Reset();
            var corrupt = await ProveAsync(solution, runner).ConfigureAwait(true);

            Assert.Contains("deletion cache " + solution.DeletionCacheFile + ": 1 malformed line(s), first at line 1; those sites are tested again", corrupt.Output, StringComparison.Ordinal);
            Assert.Contains("1 defended (0 by cached tests)", corrupt.Output, StringComparison.Ordinal);
            Assert.Equal(clean.ExitCode, corrupt.ExitCode);
            var rewritten = await File.ReadAllLinesAsync(solution.DeletionCacheFile, cancellation).ConfigureAwait(true);
            Assert.Equal(lines[0], Assert.Single(rewritten));
        }
    }
}
