using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
    public sealed class RebuildLaneTests : IClassFixture<PreparedSolutions>
    {
        private const int TimedRebuilds = 2;

        // A target that starts a process on every build: what the comparison of the two builds must report.
        private const string PlantedProcess = "<Target Name=\"PlantedProcess\" BeforeTargets=\"CoreCompile\"><Exec Command=\"dotnet --version\" /></Target>";

        private readonly PreparedSolutions _prepared;

        public RebuildLaneTests(PreparedSolutions prepared) => _prepared = prepared;

        [Fact]
        public async Task AnUnchangedRebuildSkipsCoreCompileEverywhereAndCostsNothingAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var preparing = new[] { _prepared.GetAsync(withUgg: false), _prepared.GetAsync(withUgg: true), _prepared.GetAsync(withUgg: true, PlantedProcess) };
            var solutions = await Task.WhenAll(preparing).ConfigureAwait(true);
            var (without, with) = (solutions[0], solutions[1]);
            // The three solutions have folders of their own, so their builds run side by side.
            var steps = await Task.WhenAll(solutions.Select(solution => UnchangedRebuildAsync(solution, cancellation))).ConfigureAwait(true);

            // An unchanged rebuild with UGG runs what one without it runs, and beyond that only UGG's own targets, which start nothing.
            var declared = BuildStepLog.DeclaredTargets(RebuildSolution.TargetsPath());
            var added = BuildStepLog.Violations(steps[0], steps[1], declared);
            Assert.True(added.Count == 0, string.Join("\n", added));
            Assert.Contains(steps[1].Targets, step => declared.Contains(step.Target));
            Assert.Contains("added by UGG's build: task Exec in PlantedProcess of Lib", BuildStepLog.Violations(steps[0], steps[2], declared), StringComparer.Ordinal);

            // No-change builds of the two solutions in rotation (without, with, without, with, ...), compared pair by pair.
            var pairs = new TimedPairs();
            for (var i = 0; i < TimedRebuilds; i++)
            {
                var (withoutWall, withoutCpu) = await TimeBuildAsync(without, cancellation).ConfigureAwait(true);
                var (withWall, withCpu) = await TimeBuildAsync(with, cancellation).ConfigureAwait(true);
                pairs.Add(withoutWall, withWall, withoutCpu, withCpu);
            }

            // Printed, not judged: on a loaded machine the wall time of two builds that run the same steps differs by more than any
            // bound that would mean something.
            TestContext.Current.SendDiagnosticMessage(pairs.Describe("without UGG", "with UGG"));
        }

        private static async Task<BuildStepLog> UnchangedRebuildAsync(RebuildSolution solution, CancellationToken cancellation)
        {
            if (solution.WithUgg)
            {
                // The targets file took effect: the analyzer's build inputs are in every project's generated editorconfig.
                foreach (var project in RebuildSolution.ProjectNames)
                {
                    var editorConfig = await File.ReadAllTextAsync(Path.Combine(solution.Root, project, "obj", "Release", "net10.0", project + ".GeneratedMSBuildEditorConfig.editorconfig"), cancellation).ConfigureAwait(true);
                    Assert.Contains("build_property.UnnecessaryGuardGuardTargets = 0.1.2", editorConfig, StringComparison.Ordinal);
                }
            }

            var log = Path.Combine(solution.Root, "second.binlog");
            await solution.BuildAsync(log, cancellation, oneProcess: true).ConfigureAwait(true);
            var outcome = CoreCompileLog.Read(log);
            foreach (var project in RebuildSolution.ProjectNames)
            {
                Assert.True(outcome.SkippedAsUpToDate(project), $"{project} (UGG: {solution.WithUgg}) did not skip CoreCompile: {outcome}\n{solution.Log}");
            }

            return BuildStepLog.Read(log);
        }

        [Fact]
        public async Task ABodyOnlyEditRecompilesLibAloneAsync()
        {
            var outcomes = await Task.WhenAll(new[] { false, true }.Select(withUgg => EditAndBuildAsync(withUgg, solution => solution.Edit("Lib/Calc.cs", "return x * 2;", "return x + x;")))).ConfigureAwait(true);
            foreach (var (outcome, withUgg) in outcomes.Zip(new[] { false, true }))
            {
                Assert.True(outcome.Recompiled("Lib"), $"Lib did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("App"), $"App did not skip (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("Other"), $"Other did not skip (UGG: {withUgg}): {outcome}");
            }
        }

        [Fact]
        public async Task APublicApiEditRecompilesLibAndAppAloneAsync()
        {
            var outcomes = await Task.WhenAll(new[] { false, true }.Select(withUgg => EditAndBuildAsync(
                withUgg,
                solution => solution.Edit("Lib/Calc.cs", "public static int Twice", "public static int Thrice(int x) { return x * 3; }\n    public static int Twice")))).ConfigureAwait(true);
            foreach (var (outcome, withUgg) in outcomes.Zip(new[] { false, true }))
            {
                Assert.True(outcome.Recompiled("Lib"), $"Lib did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.Recompiled("App"), $"App did not recompile (UGG: {withUgg}): {outcome}");
                Assert.True(outcome.SkippedAsUpToDate("Other"), $"Other did not skip (UGG: {withUgg}): {outcome}");
            }
        }

        private async Task<CoreCompileLog> EditAndBuildAsync(bool withUgg, Action<RebuildSolution> edit)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            // The solution the other scenarios of this class use too, as its last build left it.
            var solution = await _prepared.GetAsync(withUgg).ConfigureAwait(true);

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
            await solution.BuildAsync(null, cancellation, oneProcess: true).ConfigureAwait(true);
            var wall = watch.Elapsed.TotalSeconds;
            var cpuAfter = TimedPairs.ChildCpuSeconds();
            return (wall, cpuAfter - cpuBefore);
        }
    }
}
