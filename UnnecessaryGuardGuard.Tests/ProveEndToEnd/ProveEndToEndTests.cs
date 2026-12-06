using System;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>
    /// Spec section 16, "real files and dotnet test": <c>ugg prove</c> on a tiny solution per framework. One guard is needed (its
    /// test fails without it), one is redundant (its test passes without it). Run alone with the trait Lane=ProveEndToEnd.
    /// </summary>
    [Trait("Lane", "ProveEndToEnd")]
    public sealed class ProveEndToEndTests
    {
        public ProveEndToEndTests() => MsBuildRegistration.EnsureRegistered();

        [Fact]
        public Task XunitV3OnMicrosoftTestingPlatformAsync() => ProveAsync(Frameworks.XunitV3OnMicrosoftTestingPlatform);

        [Fact]
        public Task XunitV2OnVsTestAsync() => ProveAsync(Frameworks.XunitV2OnVsTest);

        [Fact]
        public Task NUnitOnVsTestAsync() => ProveAsync(Frameworks.NUnitOnVsTest);

        [Fact]
        public Task MsTestOnVsTestAsync() => ProveAsync(Frameworks.MsTestOnVsTest);

        private static async Task ProveAsync(FrameworkSpec framework)
        {
            Assert.SkipUnless(
                string.Equals(Environment.GetEnvironmentVariable("UGG_E2E"), "1", StringComparison.Ordinal),
                "The prove end-to-end lane builds and tests real projects; run it with UGG_E2E=1 and the filter Lane=ProveEndToEnd.");
            using var solution = new TinySolution(framework);
            using var log = new StringWriter();
            var runner = new RecordingRunner(log);
            var cancellation = TestContext.Current.CancellationToken;
            try
            {
                Assert.Equal(0, await runner.RunAsync(solution.Root, new[] { "restore", solution.SolutionPath }, cancellation).ConfigureAwait(true));

                // First run: the needed guard is proven, the redundant one is reported.
                runner.Reset();
                var first = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Contains("Proof test GateTests.RedundantStillPasses passes without the guard", first.Output, StringComparison.Ordinal);
                Assert.DoesNotContain("GateTests.NeededRefusesNull", first.Output, StringComparison.Ordinal);
                Assert.Equal(1, first.ExitCode);
                Assert.Contains("1 guard(s) proven", first.Output, StringComparison.Ordinal);
                Assert.Equal(1, runner.Count("build"));
                Assert.True(File.Exists(solution.CacheFile), "the cache file is written under obj of the guard's project");
                Assert.Single(await File.ReadAllLinesAsync(solution.CacheFile, cancellation).ConfigureAwait(true));

                // The redundant guard stops being a proof guard; the needed one is in the cache: nothing builds or runs.
                solution.UseOnlyTheNeededProof();
                runner.Reset();
                var second = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Equal(0, second.ExitCode);
                Assert.Contains("1 already proven (cache)", second.Output, StringComparison.Ordinal);
                Assert.Empty(runner.Verbs);

                // Without the cache the guard is checked again.
                File.Delete(solution.CacheFile);
                runner.Reset();
                var third = await RunProveAsync(solution, runner, cancellation).ConfigureAwait(true);
                Assert.Equal(0, third.ExitCode);
                Assert.Contains("1 guard(s) proven", third.Output, StringComparison.Ordinal);
                Assert.Equal(1, runner.Count("build"));
                Assert.True(runner.Count("test") >= 2, "the tests run with the guard and with its switch off");
                Assert.True(File.Exists(solution.CacheFile));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw new InvalidOperationException(framework.Name + " failed. dotnet log:\n" + Tail(log.ToString()), ex);
            }
        }

        private static async Task<(int ExitCode, string Output)> RunProveAsync(TinySolution solution, IDotnetRunner runner, System.Threading.CancellationToken cancellation)
        {
            using var output = new StringWriter();
            var code = await ProveCommand.RunAsync(solution.SolutionPath, new ProveOptions(), output, runner, cancellation).ConfigureAwait(true);
            return (code, output.ToString());
        }

        private static string Tail(string text) => text.Length <= 12000 ? text : text.Substring(text.Length - 12000);
    }
}
