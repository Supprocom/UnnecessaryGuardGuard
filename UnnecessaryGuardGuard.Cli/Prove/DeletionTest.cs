using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// The deletion test (spec 10.3): every traced narrowing branch is switched off in turn (or deleted, in delete mode), the
    /// test projects that reference its project run, and at least one test must fail.
    /// </summary>
    internal static class DeletionTest
    {
        /// <summary>A run may take this many times the no-switch run of the same project.</summary>
        internal const int TimeoutFactor = 5;

        private static readonly TimeSpan MinimumLimit = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan UnknownBaselineLimit = TimeSpan.FromMinutes(10);

        private sealed record Candidate(TracedSite Site, ImmutableArray<LoadedProject> TestProjects, string MethodHash, bool Delete, int Number);

        private sealed record Outcome(bool Defended, bool CacheHit, ImmutableArray<RedTest> Red, bool TimedOut);

        public static async Task<DeletionResult> RunAsync(
            IReadOnlyList<LoadedProject> projects,
            string solution,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            CancellationToken cancellationToken)
        {
            var solutionDirectory = Path.GetFullPath(Path.Combine(solution, ".."));
            var candidates = Collect(projects, solutionDirectory, options);
            if (candidates.Count == 0)
            {
                return DeletionResult.None;
            }

            var testProjects = projects.Where(p => p.Packages.IsTestProject).ToList();
            var mtp = ProveCommand.GlobalJsonUsesMtp(solutionDirectory);
            var platforms = testProjects.ToDictionary(p => p.Name, p => PlatformDetector.Detect(p.Packages.PackageIds, mtp), StringComparer.Ordinal);
            var testIndex = TestIndex(testProjects);
            var caches = new Dictionary<string, DeletionCache>(StringComparer.Ordinal);
            var outcomes = new Dictionary<Candidate, Outcome>();
            var timeouts = 0;
            var baselines = new Dictionary<string, DeletionBaseline>(StringComparer.Ordinal);
            var copies = new List<string>();
            try
            {
                var switched = candidates.Where(c => !c.Delete && c.TestProjects.Length > 0).ToList();
                foreach (var candidate in candidates.Where(c => c.TestProjects.IsEmpty))
                {
                    outcomes[candidate] = new Outcome(false, false, ImmutableArray<RedTest>.Empty, false);
                }

                if (switched.Count > 0)
                {
                    var items = switched.Select(c => Item(c, SwitchMode.Switch)).ToList();
                    var copy = ProveCommand.PrepareCopy(solutionDirectory, items, failures, out var unsupported);
                    copies.Add(copy);
                    if (await ProveCommand.BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
                    {
                        var context = new Context(dotnet, copy, solutionDirectory, options.Configuration, platforms, baselines, testIndex);
                        await context.MeasureBaselinesAsync(switched.SelectMany(c => c.TestProjects).Distinct(), failures, cancellationToken).ConfigureAwait(false);
                        foreach (var candidate in switched.Where(c => !unsupported.Contains(c.Number)))
                        {
                            outcomes[candidate] = await context.EvaluateAsync(candidate, caches, cancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                await RunDeletedAsync(candidates, solution, solutionDirectory, options, dotnet, failures, platforms, baselines, testIndex, caches, outcomes, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                foreach (var copy in copies)
                {
                    ProveCommand.TryDelete(copy);
                }
            }

            Save(candidates, outcomes, caches);
            var undefended = candidates.Where(c => outcomes.TryGetValue(c, out var o) && !o.Defended).Select(c => c.Site.Undefended()).ToImmutableArray();
            timeouts += outcomes.Values.Count(o => o.TimedOut);
            return new DeletionResult(
                outcomes.Count,
                outcomes.Values.Count(o => o.Defended),
                outcomes.Values.Count(o => o.CacheHit),
                timeouts,
                undefended);
        }

        /// <summary>Delete mode: each branch is deleted in its own copy, built on its own and tested there.</summary>
        private static async Task RunDeletedAsync(
            List<Candidate> candidates,
            string solution,
            string solutionDirectory,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            Dictionary<string, TestPlatform> platforms,
            Dictionary<string, DeletionBaseline> baselines,
            Dictionary<(string Project, string ClassName, string MethodName), string> testIndex,
            Dictionary<string, DeletionCache> caches,
            Dictionary<Candidate, Outcome> outcomes,
            CancellationToken cancellationToken)
        {
            foreach (var candidate in candidates.Where(c => c.Delete && c.TestProjects.Length > 0))
            {
                var copy = ProveCommand.PrepareCopy(solutionDirectory, new[] { Item(candidate, SwitchMode.Delete) }, failures, out var unsupported);
                try
                {
                    if (unsupported.Count == 0 && await ProveCommand.BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
                    {
                        var context = new Context(dotnet, copy, solutionDirectory, options.Configuration, platforms, baselines, testIndex);
                        outcomes[candidate] = await context.EvaluateAsync(candidate, caches, cancellationToken).ConfigureAwait(false);
                    }
                }
                finally
                {
                    ProveCommand.TryDelete(copy);
                }
            }
        }

        private static ProveCommand.RewriteItem Item(Candidate candidate, SwitchMode mode) =>
            new(candidate.Site.Tree, SwitchSpecs.For(candidate.Site.Site, candidate.Number, mode), candidate.Site.Project, candidate.Site.RelativePath + ":" + candidate.Site.Line.ToString(CultureInfo.InvariantCulture));

        /// <summary>The traced branches, numbered from 1. The one place that picks them is <see cref="TracedSites"/>.</summary>
        private static List<Candidate> Collect(IReadOnlyList<LoadedProject> projects, string solutionDirectory, ProveOptions options)
        {
            var candidates = new List<Candidate>();
            var seen = new HashSet<(string Path, int Start)>();
            foreach (var project in projects.Where(p => !p.Packages.IsTestProject))
            {
                var referencing = ProjectReferences.TestProjectsReferencing(project, projects);
                foreach (var site in TracedSites.Find(project, solutionDirectory))
                {
                    if (!seen.Add((site.RelativePath, site.Site.Node.SpanStart)))
                    {
                        continue;
                    }

                    var delete = options.DeleteProjectGlob is { } glob && ProveCommand.MatchesGlob(project.Name, glob);
                    candidates.Add(new Candidate(site, referencing, ProofKey.HashWithoutTrivia(site.ContainingMember), delete, candidates.Count + 1));
                }
            }

            return candidates;
        }

        private static Dictionary<(string Project, string ClassName, string MethodName), string> TestIndex(IEnumerable<LoadedProject> testProjects)
        {
            var index = new Dictionary<(string, string, string), List<string>>();
            foreach (var project in testProjects)
            {
                foreach (var test in TestResolver.FindTests(project.Name, project.Compilation))
                {
                    var key = (project.Name, TrxVerdict.Normalize(test.ClassName), test.MethodName);
                    if (!index.TryGetValue(key, out var hashes))
                    {
                        index[key] = hashes = new List<string>();
                    }

                    hashes.Add(ProofKey.HashWithoutTrivia(test.Declaration));
                }
            }

            return index.ToDictionary(pair => pair.Key, pair => string.Join("+", pair.Value.OrderBy(h => h, StringComparer.Ordinal)));
        }

        private static void Save(List<Candidate> candidates, Dictionary<Candidate, Outcome> outcomes, Dictionary<string, DeletionCache> caches)
        {
            foreach (var group in candidates.GroupBy(c => c.Site.Project.Directory, StringComparer.Ordinal))
            {
                if (!caches.TryGetValue(group.Key, out var cache))
                {
                    cache = DeletionCache.Load(group.Key);
                }

                var entries = new List<DeletionEntry>();
                foreach (var candidate in group)
                {
                    if (!outcomes.TryGetValue(candidate, out var outcome))
                    {
                        // Not evaluated this time (its build failed): what the cache knew stays.
                        if (cache.Find(candidate.Site.Identity) is { } known)
                        {
                            entries.Add(known);
                        }
                    }
                    else if (outcome.Defended && !outcome.Red.IsEmpty)
                    {
                        entries.Add(new DeletionEntry(candidate.Site.Identity, candidate.MethodHash, outcome.Red));
                    }
                }

                cache.ReplaceAll(entries);
                cache.Save(group.Key);
            }
        }

        private sealed class Context
        {
            private readonly IDotnetRunner _dotnet;
            private readonly string _copy;
            private readonly string _solutionDirectory;
            private readonly string _configuration;
            private readonly Dictionary<string, TestPlatform> _platforms;
            private readonly Dictionary<string, DeletionBaseline> _baselines;
            private readonly Dictionary<(string Project, string ClassName, string MethodName), string> _testIndex;

            public Context(
                IDotnetRunner dotnet,
                string copy,
                string solutionDirectory,
                string configuration,
                Dictionary<string, TestPlatform> platforms,
                Dictionary<string, DeletionBaseline> baselines,
                Dictionary<(string Project, string ClassName, string MethodName), string> testIndex)
            {
                _dotnet = dotnet;
                _copy = copy;
                _solutionDirectory = solutionDirectory;
                _configuration = configuration;
                _platforms = platforms;
                _baselines = baselines;
                _testIndex = testIndex;
            }

            /// <summary>Runs each test project once with nothing switched off; its duration sets the time limit, its failures prove nothing.</summary>
            public async Task MeasureBaselinesAsync(IEnumerable<LoadedProject> testProjects, List<string> failures, CancellationToken cancellationToken)
            {
                foreach (var project in testProjects.Where(p => !_baselines.ContainsKey(p.Name)))
                {
                    var watch = Stopwatch.StartNew();
                    var run = await RunAsync(project, null, null, null, cancellationToken).ConfigureAwait(false);
                    watch.Stop();
                    if (run.Rows is not { } rows)
                    {
                        failures.Add("add a TRX reporter to run the deletion test in project " + project.Name + " (its run with nothing switched off wrote no result)");
                        continue;
                    }

                    _baselines[project.Name] = new DeletionBaseline(
                        rows.Length,
                        rows.Where(r => string.Equals(r.Outcome, "Failed", StringComparison.OrdinalIgnoreCase)).Select(r => (r.ClassName, r.MethodName)).ToImmutableHashSet(),
                        watch.Elapsed);
                }
            }

            public async Task<Outcome> EvaluateAsync(Candidate candidate, Dictionary<string, DeletionCache> caches, CancellationToken cancellationToken)
            {
                int? switchOff = candidate.Delete ? null : candidate.Number;
                var directory = candidate.Site.Project.Directory;
                if (!caches.TryGetValue(directory, out var cache))
                {
                    caches[directory] = cache = DeletionCache.Load(directory);
                }

                var cached = DeletionCache.SelectTests(cache.Find(candidate.Site.Identity), candidate.MethodHash, test => _testIndex.TryGetValue((test.Project, TrxVerdict.Normalize(test.ClassName), test.MethodName), out var hash) ? hash : null);
                var timedOut = false;
                if (!cached.IsEmpty)
                {
                    foreach (var byClass in cached.GroupBy(t => (t.Project, t.ClassName)))
                    {
                        var project = candidate.TestProjects.FirstOrDefault(p => string.Equals(p.Name, byClass.Key.Project, StringComparison.Ordinal));
                        if (project is null)
                        {
                            continue;
                        }

                        var run = await RunAsync(project, byClass.Key.ClassName, switchOff, null, cancellationToken).ConfigureAwait(false);
                        if (run.Rows is { } rows && DeletionVerdict.FailedAmong(byClass, rows) is { IsEmpty: false } stillRed)
                        {
                            return new Outcome(true, true, stillRed, false);
                        }
                    }
                }

                foreach (var project in candidate.TestProjects.OrderBy(p => _baselines.TryGetValue(p.Name, out var b) ? b.Elapsed : TimeSpan.MaxValue))
                {
                    _baselines.TryGetValue(project.Name, out var baseline);
                    var run = await RunAsync(project, null, switchOff, baseline, cancellationToken).ConfigureAwait(false);
                    timedOut |= run.TimedOut;
                    var verdict = DeletionVerdict.Judge(run, baseline);
                    if (verdict.Red)
                    {
                        var red = verdict.FailedTests
                            .Select(t => (Found: _testIndex.TryGetValue((project.Name, TrxVerdict.Normalize(t.ClassName), t.MethodName), out var hash), Test: new RedTest(project.Name, TrxVerdict.Normalize(t.ClassName), t.MethodName, hash ?? string.Empty)))
                            .Where(t => t.Found)
                            .Select(t => t.Test)
                            .ToImmutableArray();
                        return new Outcome(true, false, red, run.TimedOut);
                    }
                }

                return new Outcome(false, false, ImmutableArray<RedTest>.Empty, timedOut);
            }

            /// <summary>
            /// Runs a test project (or one class of it) with <c>dotnet test --no-build</c>. A run past its limit (the no-switch
            /// run's duration times <see cref="TimeoutFactor"/>) is stopped and rechecked once on its own.
            /// </summary>
            private async Task<ProjectRun> RunAsync(LoadedProject project, string? className, int? switchOff, DeletionBaseline? baseline, CancellationToken cancellationToken)
            {
                var limit = baseline is null
                    ? UnknownBaselineLimit
                    : TimeSpan.FromTicks(Math.Max(baseline.Elapsed.Ticks * TimeoutFactor, MinimumLimit.Ticks));
                var projectInCopy = Path.Combine(_copy, Path.GetRelativePath(_solutionDirectory, project.FilePath));
                ProjectRun run = new(null, 0, false);
                for (var attempt = 0; attempt < 2; attempt++)
                {
                    var results = Path.Combine(_copy, ".ugg-results", Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(results);
                    var args = TestCommandLine.Build(_platforms[project.Name], projectInCopy, className, _configuration, results, "ugg.trx", switchOff);
                    using var limited = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    limited.CancelAfter(limit);
                    var exit = 0;
                    var timedOut = false;
                    try
                    {
                        exit = await _dotnet.RunAsync(Path.GetFullPath(Path.Combine(projectInCopy, "..")), args, limited.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        timedOut = true;
                    }

                    ImmutableArray<TrxRow>? rows = null;
                    if (!timedOut && Directory.EnumerateFiles(results, "*.trx", SearchOption.AllDirectories).FirstOrDefault() is { } trx)
                    {
                        rows = TrxParser.Parse(await File.ReadAllTextAsync(trx, cancellationToken).ConfigureAwait(false));
                    }

                    run = new ProjectRun(rows, exit, timedOut);
                    if (!timedOut)
                    {
                        break;
                    }
                }

                return run;
            }
        }
    }
}
