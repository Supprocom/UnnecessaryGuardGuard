using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// Spec sections 14 and 16 ("real files and dotnet build"): a rebuild of unchanged code costs nothing, and an edit
    /// recompiles only the projects that recompile without UGG. Each scenario runs on the solution with UGG and on the
    /// same solution without it, and the two must agree. Run alone with --filter-trait "Lane=Rebuild"; the fast suite
    /// leaves it out.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class RebuildLaneTests
    {
        private const int TimedRebuilds = 6;

        [Fact]
        public async Task AnUnchangedRebuildSkipsCoreCompileEverywhereAndCostsNothingAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            using var without = new RebuildSolution(withUgg: false);
            using var with = new RebuildSolution(withUgg: true);
            foreach (var solution in new[] { without, with })
            {
                await solution.RestoreAsync(cancellation).ConfigureAwait(true);
                await solution.BuildAsync(null, cancellation).ConfigureAwait(true);
                if (solution.WithUgg)
                {
                    // The targets file took effect: the analyzer's build inputs are in every project's generated editorconfig.
                    foreach (var project in RebuildSolution.ProjectNames)
                    {
                        var editorConfig = await File.ReadAllTextAsync(Path.Combine(solution.Root, project, "obj", "Release", "net10.0", project + ".GeneratedMSBuildEditorConfig.editorconfig"), cancellation).ConfigureAwait(true);
                        Assert.Contains("build_property.UnnecessaryGuardGuardTargets = 0.1.1", editorConfig, StringComparison.Ordinal);
                    }
                }

                var log = Path.Combine(solution.Root, "second.binlog");
                await solution.BuildAsync(log, cancellation).ConfigureAwait(true);
                var outcome = CoreCompileLog.Read(log);
                foreach (var project in RebuildSolution.ProjectNames)
                {
                    Assert.True(outcome.SkippedAsUpToDate(project), $"{project} (UGG: {solution.WithUgg}) did not skip CoreCompile: {outcome}\n{solution.Log}");
                }
            }

            // No-change builds of the two solutions in rotation (without, with, without, with, ...), compared pair by pair.
            var pairs = new TimedPairs();
            for (var i = 0; i < TimedRebuilds; i++)
            {
                var (withoutWall, withoutCpu) = await TimeBuildAsync(without, cancellation).ConfigureAwait(true);
                var (withWall, withCpu) = await TimeBuildAsync(with, cancellation).ConfigureAwait(true);
                pairs.Add(withoutWall, withWall, withoutCpu, withCpu);
            }

            // Judged pair by pair: with UGG may not exceed without UGG by more than 25 percent plus one second (the noise of
            // process start and the build's evaluation); the median of the per-pair excess must be within that.
            var report = pairs.Describe("without UGG", "with UGG");
            TestContext.Current.SendDiagnosticMessage(report);
            var excess = pairs.MedianOf((withoutWall, withWall) => withWall - ((withoutWall * 1.25) + 1.0));
            Assert.True(excess <= 0, "unchanged rebuild: the median pair exceeds the bound by " + excess.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + " s\n" + report);
        }

        [Fact]
        public async Task ABodyOnlyEditRecompilesLibAloneAsync()
        {
            foreach (var withUgg in new[] { false, true })
            {
                var outcome = await EditAndBuildAsync(withUgg, solution => solution.Edit("Lib/Calc.cs", "return x * 2;", "return x + x;")).ConfigureAwait(true);
                Assert.True(outcome.Recompiled("Lib"), $"Lib did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("App"), $"App did not skip (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("Other"), $"Other did not skip (UGG: {withUgg}): {outcome}");
            }
        }

        [Fact]
        public async Task APublicApiEditRecompilesLibAndAppAloneAsync()
        {
            foreach (var withUgg in new[] { false, true })
            {
                var outcome = await EditAndBuildAsync(
                    withUgg,
                    solution => solution.Edit("Lib/Calc.cs", "public static int Twice", "public static int Thrice(int x) { return x * 3; }\n    public static int Twice")).ConfigureAwait(true);
                Assert.True(outcome.Recompiled("Lib"), $"Lib did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.Recompiled("App"), $"App did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("Other"), $"Other did not skip (UGG: {withUgg}): {outcome}");
            }
        }

        private static async Task<CoreCompileLog> EditAndBuildAsync(bool withUgg, Action<RebuildSolution> edit)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            using var solution = new RebuildSolution(withUgg);
            await solution.RestoreAsync(cancellation).ConfigureAwait(true);
            await solution.BuildAsync(null, cancellation).ConfigureAwait(true);

            // File timestamps have a resolution; make sure the edit is newer than the first build's outputs.
            await Task.Delay(TimeSpan.FromSeconds(1.1), cancellation).ConfigureAwait(true);
            edit(solution);
            var log = Path.Combine(solution.Root, "edit.binlog");
            await solution.BuildAsync(log, cancellation).ConfigureAwait(true);
            return CoreCompileLog.Read(log);
        }

        // Wall time and the CPU time of the build process (the build runs in one process: -m:1, no build servers).
        private static async Task<(double Wall, double? Cpu)> TimeBuildAsync(RebuildSolution solution, CancellationToken cancellation)
        {
            var cpuBefore = TimedPairs.ChildCpuSeconds();
            var watch = Stopwatch.StartNew();
            await solution.BuildAsync(null, cancellation).ConfigureAwait(true);
            var wall = watch.Elapsed.TotalSeconds;
            var cpuAfter = TimedPairs.ChildCpuSeconds();
            return (wall, cpuAfter - cpuBefore);
        }
    }
}
