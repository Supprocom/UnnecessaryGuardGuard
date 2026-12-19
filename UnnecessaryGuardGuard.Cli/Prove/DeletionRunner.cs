using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Runs the test projects of one built copy for the deletion test (spec 10.3).</summary>
    internal sealed class DeletionRunner
    {
        private readonly ProveLimits _limits;
        private readonly IDotnetRunner _dotnet;
        private readonly string _copy;
        private readonly string _solutionDirectory;
        private readonly string _configuration;
        private readonly IReadOnlyDictionary<string, TestPlatform> _platforms;
        private readonly Dictionary<string, DeletionBaseline> _baselines;
        private readonly IReadOnlyDictionary<(string Project, string ClassName, string MethodName), string> _testIndex;
        private readonly Dictionary<string, Dictionary<int, ISet<string>>> _hits = new(StringComparer.Ordinal);
        private readonly Dictionary<string, ImmutableArray<TrxRow>> _baselineRows = new(StringComparer.Ordinal);
        private readonly HashSet<string> _noResult = new(StringComparer.Ordinal);

        /// <summary>True when a baseline run timed out once and its recheck finished.</summary>
        public bool BaselineRechecked { get; private set; }

        private sealed record PlanRun(DeletionVerdict Verdict, bool TimedOut, int Tests, bool Rechecked = false);

        public DeletionRunner(
            IDotnetRunner dotnet,
            string copy,
            string solutionDirectory,
            string configuration,
            IReadOnlyDictionary<string, TestPlatform> platforms,
            Dictionary<string, DeletionBaseline> baselines,
            IReadOnlyDictionary<(string Project, string ClassName, string MethodName), string> testIndex,
            ProveLimits? limits = null)
        {
            _limits = limits ?? ProveLimits.Defaults;
            _dotnet = dotnet;
            _copy = copy;
            _solutionDirectory = solutionDirectory;
            _configuration = configuration;
            _platforms = platforms;
            _baselines = baselines;
            _testIndex = testIndex;
        }

        /// <summary>
        /// Runs each test project once with nothing switched off and <c>UGG_SWITCH_TRACE</c> set: its duration sets the time
        /// limit, its failures prove nothing, and the trace says which tests evaluated which switch.
        /// </summary>
        public async Task MeasureBaselinesAsync(IEnumerable<LoadedProject> testProjects, List<string> failures, CancellationToken cancellationToken)
        {
            foreach (var project in testProjects.Where(p => !_baselines.ContainsKey(p.Name)))
            {
                var traceFile = Path.Combine(_copy, ".ugg-trace", project.Name + ".txt");
                // UGG override: UGG4003
                // Why: traceFile is Path.Combine(_copy, ".ugg-trace", name + ".txt"), a path with a directory part; Path.GetDirectoryName returns null only for a root or an empty path.
                Directory.CreateDirectory(Path.GetDirectoryName(traceFile)!);
                var watch = Stopwatch.StartNew();
                var run = await RunAsync(project, null, null, null, null, traceFile, cancellationToken).ConfigureAwait(false);
                watch.Stop();
                BaselineRechecked |= run.RecheckedAfterTimeout;
                if (run.Rows is not { } rows)
                {
                    _noResult.Add(project.Name);
                    failures.Add(NoResultMessage.For(project.Name));
                    continue;
                }

                _baselineRows[project.Name] = rows;
                _hits[project.Name] = ProjectPlan.ParseTrace(File.Exists(traceFile) ? await File.ReadAllTextAsync(traceFile, cancellationToken).ConfigureAwait(false) : string.Empty, traceFile);
                _baselines[project.Name] = new DeletionBaseline(
                    rows.Length,
                    rows.Where(r => string.Equals(r.Outcome, "Failed", StringComparison.OrdinalIgnoreCase)).Select(r => (r.ClassName, r.MethodName)).ToImmutableHashSet(),
                    watch.Elapsed);
            }
        }

        public async Task<DeletionOutcome> EvaluateAsync(DeletionCandidate candidate, Dictionary<string, DeletionCache> caches, CancellationToken cancellationToken)
        {
            int? switchOff = candidate.Delete ? null : candidate.Number;
            var directory = candidate.Site.Project.Directory;
            if (!caches.TryGetValue(directory, out var cache))
            {
                caches[directory] = cache = DeletionCache.Load(directory);
            }

            if (await TryCachedAsync(candidate, cache, switchOff, cancellationToken).ConfigureAwait(false) is { } hit)
            {
                return hit;
            }

            var timedOut = false;
            var notRun = false;
            var rechecked = false;
            var fallback = false;
            var ran = 0;
            var whole = false;
            foreach (var project in candidate.TestProjects.OrderBy(p => _baselines.TryGetValue(p.Name, out var b) ? b.Elapsed : TimeSpan.MaxValue))
            {
                if (_noResult.Contains(project.Name))
                {
                    // Its run with nothing switched off wrote no result: nothing it says about this branch counts.
                    notRun = true;
                    continue;
                }

                var plan = ProjectPlan.Choose(candidate.Delete || !_hits.TryGetValue(project.Name, out var hits) ? null : hits, candidate.Number, _limits.MaxSelectedTests);
                if (!plan.Run)
                {
                    continue;
                }

                fallback |= plan.Fallback;
                whole |= plan.Tests.IsEmpty;
                var result = await RunPlanAsync(project, plan, switchOff, cancellationToken).ConfigureAwait(false);
                timedOut |= result.TimedOut;
                notRun |= result.Verdict.NoResult;
                rechecked |= result.Rechecked;
                ran += result.Tests;
                if (result.Verdict.Red)
                {
                    var red = result.Verdict.FailedTests.Select(t => RedOf(project.Name, t.ClassName, t.MethodName)).OfType<RedTest>().ToImmutableArray();
                    return new DeletionOutcome(true, false, red, result.TimedOut, whole ? -1 : ran, whole ? "whole project" : "traced", fallback, Rechecked: rechecked);
                }
            }

            if (notRun)
            {
                return DeletionOutcome.NoResult("no test result") with { Rechecked = rechecked };
            }

            return ran == 0 && !whole
                ? DeletionOutcome.Undefended("not hit by any test") with { Rechecked = rechecked }
                : new DeletionOutcome(false, false, ImmutableArray<RedTest>.Empty, timedOut, whole ? -1 : ran, whole ? "whole project" : "traced", fallback, Unknown: timedOut, Rechecked: rechecked);
        }

        private RedTest? RedOf(string project, string className, string methodName)
        {
            var normalized = TrxVerdict.Normalize(className);
            return _testIndex.TryGetValue((project, normalized, methodName), out var hash) ? new RedTest(project, normalized, methodName, hash) : null;
        }

        private async Task<DeletionOutcome?> TryCachedAsync(DeletionCandidate candidate, DeletionCache cache, int? switchOff, CancellationToken cancellationToken)
        {
            var cached = DeletionCache.SelectTests(cache.Find(candidate.Site.Identity), candidate.MethodHash, test => _testIndex.TryGetValue((test.Project, TrxVerdict.Normalize(test.ClassName), test.MethodName), out var hash) ? hash : null);
            foreach (var byClass in cached.GroupBy(t => (t.Project, t.ClassName)))
            {
                var project = candidate.TestProjects.FirstOrDefault(p => string.Equals(p.Name, byClass.Key.Project, StringComparison.Ordinal));
                if (project is null || _noResult.Contains(project.Name))
                {
                    continue;
                }

                var run = await RunAsync(project, byClass.Key.ClassName, null, switchOff, null, null, cancellationToken).ConfigureAwait(false);
                if (run.Rows is { } rows && DeletionVerdict.FailedAmong(byClass, rows) is { IsEmpty: false } stillRed)
                {
                    return new DeletionOutcome(true, true, stillRed, false, cached.Length, "cached", false, Rechecked: run.RecheckedAfterTimeout);
                }
            }

            return null;
        }

        private async Task<PlanRun> RunPlanAsync(LoadedProject project, ProjectPlan plan, int? switchOff, CancellationToken cancellationToken)
        {
            _baselines.TryGetValue(project.Name, out var baseline);
            if (plan.Tests.IsEmpty)
            {
                var whole = await RunAsync(project, null, null, switchOff, baseline, null, cancellationToken).ConfigureAwait(false);
                // UGG override: UGG7001
                // Why: no baseline has no rows: none is zero rows.
                return new PlanRun(DeletionVerdict.Judge(whole, baseline), whole.TimedOut, baseline?.RowCount ?? 0, whole.RecheckedAfterTimeout);
            }

            var tests = plan.Tests.Select(Split).ToList();
            if (_platforms[project.Name] != TestPlatform.MicrosoftTestingPlatformXunitV3)
            {
                var run = await RunAsync(project, null, plan.Tests, switchOff, baseline, null, cancellationToken).ConfigureAwait(false);
                return new PlanRun(DeletionVerdict.Judge(run, Expected(baseline, project.Name, tests)), run.TimedOut, plan.Tests.Length, run.RecheckedAfterTimeout);
            }

            // xUnit v3's query selects by class: the hitting tests' classes run, one run each.
            var timedOut = false;
            var rechecked = false;
            foreach (var className in tests.Select(t => t.ClassName).Distinct(StringComparer.Ordinal))
            {
                var run = await RunAsync(project, className, null, switchOff, baseline, null, cancellationToken).ConfigureAwait(false);
                timedOut |= run.TimedOut;
                rechecked |= run.RecheckedAfterTimeout;
                var verdict = DeletionVerdict.Judge(run, Expected(baseline, project.Name, new[] { (className, (string?)null) }));
                if (verdict.Red || verdict.NoResult)
                {
                    return new PlanRun(verdict, timedOut, plan.Tests.Length, rechecked);
                }
            }

            return new PlanRun(DeletionVerdict.Green, timedOut, plan.Tests.Length, rechecked);
        }

        private static (string ClassName, string? MethodName) Split(string test)
        {
            var dot = test.LastIndexOf('.');
            return dot < 0 ? (test, null) : (test.Substring(0, dot), test.Substring(dot + 1));
        }

        // The baseline as a run of just these tests would see it: how many results a healthy run of them writes.
        private DeletionBaseline? Expected(DeletionBaseline? baseline, string project, IEnumerable<(string ClassName, string? MethodName)> wanted)
        {
            if (baseline is null || !_baselineRows.TryGetValue(project, out var rows))
            {
                return baseline;
            }

            var count = rows.Count(row => wanted.Any(w =>
                string.Equals(TrxVerdict.Normalize(row.ClassName), TrxVerdict.Normalize(w.ClassName), StringComparison.Ordinal)
                && (w.MethodName is null || string.Equals(row.MethodName, w.MethodName, StringComparison.Ordinal))));
            return baseline with { RowCount = count };
        }

        /// <summary>
        /// Runs a test project, one class of it, or the named tests with <c>dotnet test --no-build</c>. A run past its limit (the
        /// no-switch run's duration times the timeout factor) is stopped and rechecked once on its own.
        /// </summary>
        private async Task<ProjectRun> RunAsync(
            LoadedProject project,
            string? className,
            IReadOnlyList<string>? methodNames,
            int? switchOff,
            DeletionBaseline? baseline,
            string? traceFile,
            CancellationToken cancellationToken)
        {
            var limit = baseline is null ? _limits.UnknownBaselineLimit : TimeSpan.FromTicks(Math.Max(baseline.Elapsed.Ticks * _limits.TimeoutFactor, _limits.MinimumTestLimit.Ticks));
            var projectInCopy = Path.Combine(_copy, Path.GetRelativePath(_solutionDirectory, project.FilePath));
            ProjectRun run = new(null, 0, false);
            var firstTimedOut = false;
            for (var attempt = 0; attempt < 2; attempt++)
            {
                var results = Path.Combine(_copy, ".ugg-results", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(results);
                var args = TestCommandLine.Build(_platforms[project.Name], projectInCopy, className, _configuration, results, "ugg.trx", switchOff, methodNames, traceFile);
                run = await StartAsync(ProveCommand.TestFolder(_copy, _solutionDirectory, project), args, results, limit, cancellationToken).ConfigureAwait(false);
                if (!run.TimedOut)
                {
                    break;
                }

                firstTimedOut |= attempt == 0;
            }

            return firstTimedOut && !run.TimedOut ? run with { RecheckedAfterTimeout = true } : run;
        }

        private async Task<ProjectRun> StartAsync(string workingDirectory, ImmutableArray<string> args, string results, TimeSpan limit, CancellationToken cancellationToken)
        {
            using var limited = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            limited.CancelAfter(limit);
            try
            {
                var exit = await _dotnet.RunAsync(workingDirectory, args, limited.Token).ConfigureAwait(false);
                ImmutableArray<TrxRow>? rows = null;
                if (Directory.EnumerateFiles(results, "*.trx", SearchOption.AllDirectories).FirstOrDefault() is { } trx)
                {
                    rows = TrxParser.Parse(await File.ReadAllTextAsync(trx, cancellationToken).ConfigureAwait(false));
                }

                return new ProjectRun(rows, exit, false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return new ProjectRun(null, 0, true);
            }
        }
    }
}
