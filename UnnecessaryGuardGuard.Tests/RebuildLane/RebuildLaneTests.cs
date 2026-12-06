using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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
        private const int TimedRebuilds = 5;

        [Fact]
        public async Task AnUnchangedRebuildSkipsCoreCompileEverywhereAndCostsNothingAsync()
        {
            var cancellation = TestContext.Current.CancellationToken;
            var medians = new Dictionary<bool, double>();
            foreach (var withUgg in new[] { false, true })
            {
                using var solution = new RebuildSolution(withUgg);
                await solution.RestoreAsync(cancellation).ConfigureAwait(true);
                await solution.BuildAsync(null, cancellation).ConfigureAwait(true);

                if (withUgg)
                {
                    // The targets file took effect: the analyzer's build inputs are in every project's generated editorconfig.
                    foreach (var project in RebuildSolution.ProjectNames)
                    {
                        var editorConfig = await File.ReadAllTextAsync(Path.Combine(solution.Root, project, "obj", "Release", "net10.0", project + ".GeneratedMSBuildEditorConfig.editorconfig"), cancellation).ConfigureAwait(true);
                        Assert.Contains("build_property.UnnecessaryGuardGuardTargets = 0.1.0", editorConfig, StringComparison.Ordinal);
                    }
                }

                var log = Path.Combine(solution.Root, "second.binlog");
                await solution.BuildAsync(log, cancellation).ConfigureAwait(true);
                var outcome = CoreCompileLog.Read(log);
                foreach (var project in RebuildSolution.ProjectNames)
                {
                    Assert.True(outcome.SkippedAsUpToDate(project), $"{project} (UGG: {withUgg}) did not skip CoreCompile: {outcome}\n{solution.Log}");
                }

                var times = new List<double>();
                for (var i = 0; i < TimedRebuilds; i++)
                {
                    var watch = Stopwatch.StartNew();
                    await solution.BuildAsync(null, cancellation).ConfigureAwait(true);
                    times.Add(watch.Elapsed.TotalSeconds);
                }

                medians[withUgg] = Median(times);
            }

            // Judged by the median of five no-change builds of each solution: with UGG may not exceed without UGG by more
            // than 25 percent plus one second (the noise of process start and the build's evaluation).
            var without = medians[false];
            var with = medians[true];
            await File.WriteAllTextAsync(
                Path.Combine(AppContext.BaseDirectory, "rebuild-report.txt"),
                $"unchanged rebuild medians of {TimedRebuilds}: {with:F2}s with UGG, {without:F2}s without\n",
                cancellation).ConfigureAwait(true);
            Assert.True(with <= (without * 1.25) + 1.0, $"unchanged rebuild: {with:F2}s with UGG against {without:F2}s without");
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

        private static double Median(IReadOnlyList<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            return sorted[sorted.Count / 2];
        }
    }
}
