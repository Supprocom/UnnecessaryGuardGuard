using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>A test run that writes no result gives no verdict: the branch is not run, never defended.</summary>
    public sealed class DeletionNoResultTests
    {
        private sealed class WritesNothingRunner : IDotnetRunner
        {
            public int Runs { get; private set; }

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                Runs++;
                return Task.FromResult(0);
            }
        }

        private static async Task<(DeletionRunner Runner, DeletionCandidate Candidate, LoadedProject Tests, string Directory)> SetUpAsync(WritesNothingRunner runner, bool delete, Dictionary<string, DeletionBaseline> baselines)
        {
            var directory = Path.Combine(Path.GetTempPath(), "ugg-noresult-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var tree = CSharpSyntaxTree.ParseText("class X { void M(string s) { if (s == null) return; } }", cancellationToken: TestContext.Current.CancellationToken);
            var compilation = CSharpCompilation.Create("noresult");
            var project = new LoadedProject("Prod", Path.Combine(directory, "Prod.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, false));
            var tests = new LoadedProject("Prod.Tests", Path.Combine(directory, "Prod.Tests.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, true));
            var node = await tree.GetRootAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var site = new TracedSite(project, tree, node, node, "reject", "returns-failure", (_, _) => throw new InvalidOperationException(), "X.cs", 1, "X.cs|X.M|reject|0|0");
            var candidate = new DeletionCandidate(site, ImmutableArray.Create(tests), "hash", Delete: delete, Number: 1);
            var platforms = new Dictionary<string, TestPlatform>(StringComparer.Ordinal) { ["Prod.Tests"] = TestPlatform.VsTest };
            var deletion = new DeletionRunner(runner, directory, directory, "Release", platforms, baselines, new Dictionary<(string Project, string ClassName, string MethodName), string>());
            return (deletion, candidate, tests, directory);
        }

        [Fact]
        public async Task ABaselineThatWritesNoResultMakesEveryBranchOfThatProjectNotRunWithTodaysMessage()
        {
            var runner = new WritesNothingRunner();
            var (deletion, candidate, tests, directory) = await SetUpAsync(runner, delete: false, new Dictionary<string, DeletionBaseline>(StringComparer.Ordinal)).ConfigureAwait(true);
            try
            {
                var failures = new List<string>();
                await deletion.MeasureBaselinesAsync(new[] { tests }, failures, TestContext.Current.CancellationToken).ConfigureAwait(true);
                var runsAfterBaseline = runner.Runs;

                var outcome = await deletion.EvaluateAsync(candidate, new Dictionary<string, DeletionCache>(StringComparer.Ordinal), TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.StartsWith("Prove couldn't run the tests in Prod.Tests: its run with nothing switched off wrote no result. ", Assert.Single(failures), StringComparison.Ordinal);
                Assert.True(outcome.NotRun);
                Assert.False(outcome.Defended);
                Assert.False(outcome.Unknown);
                Assert.True(outcome.Red.IsEmpty);
                Assert.Equal(runsAfterBaseline, runner.Runs);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public async Task ASingleBranchRunThatWritesNoResultIsNotRunNeverDefended()
        {
            var runner = new WritesNothingRunner();
            var baselines = new Dictionary<string, DeletionBaseline>(StringComparer.Ordinal)
            {
                ["Prod.Tests"] = new DeletionBaseline(4, ImmutableHashSet<(string, string)>.Empty, TimeSpan.FromSeconds(1)),
            };
            var (deletion, candidate, _, directory) = await SetUpAsync(runner, delete: true, baselines).ConfigureAwait(true);
            try
            {
                var outcome = await deletion.EvaluateAsync(candidate, new Dictionary<string, DeletionCache>(StringComparer.Ordinal), TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(1, runner.Runs);
                Assert.True(outcome.NotRun);
                Assert.False(outcome.Defended);
                Assert.True(outcome.Red.IsEmpty);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void NotRunBranchesAreCountedSeparatelyAndExitWithCode1()
        {
            var line = "Not run (no test result, so the branch is neither defended nor undefended) [draft text]: Lib/Gate.cs:7 reject returns-failure";
            var result = new DeletionResult(2, 1, 0, 0, ImmutableArray<string>.Empty, NotRun: 1, NotRunBranches: ImmutableArray.Create(line));

            Assert.Contains("1 defended", result.Summary(), StringComparison.Ordinal);
            Assert.Contains("1 not run (no test result) [draft text]", result.Summary(), StringComparison.Ordinal);
            Assert.Equal(1, ProveCommand.ExitCode(0, result));
            Assert.Equal(0, ProveCommand.ExitCode(0, new DeletionResult(2, 2, 0, 0, ImmutableArray<string>.Empty)));
        }
    }
}
