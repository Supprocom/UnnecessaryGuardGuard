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
    /// <summary>A deletion run that times out twice proves nothing: the branch is unknown, neither defended nor undefended, and never cached.</summary>
    public sealed class DeletionTimeoutTests
    {
        private sealed class TimingOutRunner : IDotnetRunner
        {
            public int Runs { get; private set; }

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                Runs++;
                throw new OperationCanceledException("simulated timeout");
            }
        }

        [Fact]
        public async Task ARunThatTimesOutTwiceGivesAnUnknownOutcomeThatIsNeitherDefendedNorCached()
        {
            var directory = Path.Combine(Path.GetTempPath(), "ugg-timeout-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var tree = CSharpSyntaxTree.ParseText("class X { void M(string s) { if (s == null) return; } }", cancellationToken: TestContext.Current.CancellationToken);
                var compilation = CSharpCompilation.Create("timeout");
                var project = new LoadedProject("Prod", Path.Combine(directory, "Prod.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, false));
                var tests = new LoadedProject("Prod.Tests", Path.Combine(directory, "Prod.Tests.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, true));
                var node = await tree.GetRootAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
                var site = new TracedSite(project, tree, node, node, "reject", "returns-failure", (_, _) => throw new InvalidOperationException(), "X.cs", 1, "X.cs|X.M|reject|0|0");
                var candidate = new DeletionCandidate(site, ImmutableArray.Create(tests), "hash", Delete: true, Number: 1);
                var runner = new TimingOutRunner();
                var platforms = new Dictionary<string, TestPlatform>(StringComparer.Ordinal) { ["Prod.Tests"] = TestPlatform.VsTest };
                var baselines = new Dictionary<string, DeletionBaseline>(StringComparer.Ordinal)
                {
                    ["Prod.Tests"] = new DeletionBaseline(4, ImmutableHashSet<(string, string)>.Empty, TimeSpan.FromSeconds(1)),
                };
                var deletion = new DeletionRunner(runner, directory, directory, "Release", platforms, baselines, new Dictionary<(string Project, string ClassName, string MethodName), string>());

                var outcome = await deletion.EvaluateAsync(candidate, new Dictionary<string, DeletionCache>(StringComparer.Ordinal), TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.Equal(2, runner.Runs);
                Assert.True(outcome.Unknown);
                Assert.True(outcome.TimedOut);
                Assert.False(outcome.Defended);
                Assert.True(outcome.Red.IsEmpty);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
