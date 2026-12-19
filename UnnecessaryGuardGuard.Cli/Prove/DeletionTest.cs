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
    /// tests that reach it run, and at least one test must fail. Which tests reach a branch comes from one traced run of each
    /// test project with nothing switched off (<see cref="ProjectPlan"/>); a hit with no known test runs the whole project.
    /// </summary>
    internal static class DeletionTest
    {
        public static async Task<DeletionResult> RunAsync(
            IReadOnlyList<LoadedProject> projects,
            string solution,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            TextWriter? progress,
            CancellationToken cancellationToken)
        {
            var solutionDirectory = Path.GetFullPath(Path.Combine(solution, ".."));
            var candidates = options.SkipDeletionTest ? new List<DeletionCandidate>() : Collect(projects, solutionDirectory, options);
            if (candidates.Count == 0)
            {
                return DeletionResult.None;
            }

            var testProjects = projects.Where(p => p.Packages.IsTestProject).ToList();
            var platforms = testProjects.ToDictionary(p => p.Name, p => ProveCommand.PlatformOf(p, solutionDirectory), StringComparer.Ordinal);
            var referenced = candidates.SelectMany(c => c.TestProjects).Select(p => p.Name).Distinct(StringComparer.Ordinal).Count();
            await SayAsync(progress, "ugg prove: deletion test: " + Count(candidates.Count) + " site(s), " + Count(referenced) + " test project(s)").ConfigureAwait(false);
            var state = new State(platforms, TestIndex(testProjects), progress, candidates.Count);
            try
            {
                await RunSwitchedAsync(candidates, solution, solutionDirectory, options, dotnet, failures, state, cancellationToken).ConfigureAwait(false);
                await RunDeletedAsync(candidates, solution, solutionDirectory, options, dotnet, failures, state, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                foreach (var copy in state.Copies)
                {
                    ProveCommand.TryDelete(copy);
                }
            }

            Save(candidates, state.Outcomes, state.Caches);
            return Summarize(candidates, state);
        }

        private sealed class State
        {
            public State(IReadOnlyDictionary<string, TestPlatform> platforms, IReadOnlyDictionary<(string Project, string ClassName, string MethodName), string> testIndex, TextWriter? progress, int total)
            {
                Platforms = platforms;
                TestIndex = testIndex;
                Progress = progress;
                Total = total;
            }

            public IReadOnlyDictionary<string, TestPlatform> Platforms { get; }

            public IReadOnlyDictionary<(string Project, string ClassName, string MethodName), string> TestIndex { get; }

            public TextWriter? Progress { get; }

            public int Total { get; }

            public int Done { get; set; }

            public Dictionary<string, DeletionBaseline> Baselines { get; } = new(StringComparer.Ordinal);

            public Dictionary<string, DeletionCache> Caches { get; } = new(StringComparer.Ordinal);

            public Dictionary<DeletionCandidate, DeletionOutcome> Outcomes { get; } = new();

            public List<string> Copies { get; } = new();

            public List<string> RunNotes { get; } = new();
        }

        private static string Count(int number) => number.ToString(CultureInfo.InvariantCulture);

        private static Task SayAsync(TextWriter? progress, string line) => progress is null ? Task.CompletedTask : progress.WriteLineAsync(line);

        private static async Task RunSwitchedAsync(
            List<DeletionCandidate> candidates,
            string solution,
            string solutionDirectory,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            State state,
            CancellationToken cancellationToken)
        {
            foreach (var candidate in candidates.Where(c => c.TestProjects.IsEmpty))
            {
                await RecordAsync(state, candidate, DeletionOutcome.Undefended("no test project references it"), TimeSpan.Zero).ConfigureAwait(false);
            }

            var switched = candidates.Where(c => !c.Delete && c.TestProjects.Length > 0).ToList();
            if (switched.Count == 0)
            {
                return;
            }

            var items = switched.Select(c => Item(c, SwitchMode.Switch)).ToList();
            var copy = ProveCommand.PrepareCopy(solutionDirectory, items, failures, out var unsupported, Hooks(switched, solutionDirectory));
            state.Copies.Add(copy);
            if (!await ProveCommand.BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
            {
                return;
            }

            var runner = new DeletionRunner(dotnet, copy, solutionDirectory, options.Configuration, state.Platforms, state.Baselines, state.TestIndex, options.Limits);
            await runner.MeasureBaselinesAsync(switched.SelectMany(c => c.TestProjects).Distinct(), failures, cancellationToken).ConfigureAwait(false);
            if (runner.BaselineRechecked)
            {
                state.RunNotes.Add(NoResultMessage.BaselineRechecked);
            }
            foreach (var candidate in switched.Where(c => !unsupported.Contains(c.Number)))
            {
                await EvaluateAsync(runner, candidate, state, cancellationToken).ConfigureAwait(false);
            }
        }

        private static async Task EvaluateAsync(DeletionRunner runner, DeletionCandidate candidate, State state, CancellationToken cancellationToken)
        {
            var watch = Stopwatch.StartNew();
            var outcome = await runner.EvaluateAsync(candidate, state.Caches, cancellationToken).ConfigureAwait(false);
            await RecordAsync(state, candidate, outcome, watch.Elapsed).ConfigureAwait(false);
        }

        private static async Task RecordAsync(State state, DeletionCandidate candidate, DeletionOutcome outcome, TimeSpan elapsed)
        {
            state.Outcomes[candidate] = outcome;
            state.Done++;
            var tests = outcome.TestsRun < 0 ? "whole project" : Count(outcome.TestsRun) + " test(s)";
            await SayAsync(
                state.Progress,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"[{state.Done}/{state.Total}] {(outcome.NotRun ? "not run" : outcome.Unknown ? "unknown" : outcome.Defended ? "defended" : "undefended")}{(outcome.TimedOut ? " (timeout)" : string.Empty)} {candidate.Site.RelativePath}:{candidate.Site.Line} {candidate.Site.KindName} {candidate.Site.Trace}: {tests}, {outcome.How}, {elapsed.TotalSeconds:F1}s")).ConfigureAwait(false);
        }

        /// <summary>The trace hook, added to each xUnit test project that references a rewritten project.</summary>
        private static List<(string RelativePath, string Text)> Hooks(List<DeletionCandidate> switched, string solutionDirectory)
        {
            var hooks = new List<(string RelativePath, string Text)>();
            foreach (var project in switched.SelectMany(c => c.TestProjects).Distinct())
            {
                var ids = project.Packages.PackageIds;
                var v3 = ids.Any(id => id.StartsWith("xunit.v3", StringComparison.OrdinalIgnoreCase));
                var v2 = ids.Any(id => string.Equals(id, "xunit", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "xunit.core", StringComparison.OrdinalIgnoreCase));
                if (UggSwitchSource.HookFor(v3, !v3 && v2) is { } text)
                {
                    hooks.Add((Path.Combine(Path.GetRelativePath(solutionDirectory, project.Directory), UggSwitchSource.HookFileName), text));
                }
            }

            return hooks;
        }

        /// <summary>Delete mode: each branch is deleted in its own copy, built on its own and tested there (whole projects).</summary>
        private static async Task RunDeletedAsync(
            List<DeletionCandidate> candidates,
            string solution,
            string solutionDirectory,
            ProveOptions options,
            IDotnetRunner dotnet,
            List<string> failures,
            State state,
            CancellationToken cancellationToken)
        {
            foreach (var candidate in candidates.Where(c => c.Delete && c.TestProjects.Length > 0))
            {
                var copy = ProveCommand.PrepareCopy(solutionDirectory, new[] { Item(candidate, SwitchMode.Delete) }, failures, out var unsupported);
                try
                {
                    if (unsupported.Count == 0 && await ProveCommand.BuildAsync(dotnet, copy, solution, solutionDirectory, options, failures, cancellationToken).ConfigureAwait(false))
                    {
                        var runner = new DeletionRunner(dotnet, copy, solutionDirectory, options.Configuration, state.Platforms, state.Baselines, state.TestIndex, options.Limits);
                        await EvaluateAsync(runner, candidate, state, cancellationToken).ConfigureAwait(false);
                    }
                }
                finally
                {
                    ProveCommand.TryDelete(copy);
                }
            }
        }

        private static ProveCommand.RewriteItem Item(DeletionCandidate candidate, SwitchMode mode) =>
            new(candidate.Site.Tree, candidate.Site.SpecFor(candidate.Number, mode), candidate.Site.Project, candidate.Site.RelativePath + ":" + Count(candidate.Site.Line));

        private static DeletionResult Summarize(List<DeletionCandidate> candidates, State state)
        {
            var outcomes = state.Outcomes;
            var undefended = candidates.Where(c => outcomes.TryGetValue(c, out var o) && !o.Defended && !o.Unknown && !o.NotRun).ToList();
            var notRunBranches = candidates.Where(c => outcomes.TryGetValue(c, out var o) && o.NotRun).ToList();
            var unknownBranches = candidates.Where(c => outcomes.TryGetValue(c, out var o) && o.Unknown).ToList();
            var unknown = unknownBranches.Count;
            var lines = ImmutableArray.CreateBuilder<string>();
            lines.AddRange(undefended
                .GroupBy(c => (c.Site.Project.Name, c.Site.KindName))
                .OrderBy(g => g.Key.Name, StringComparer.Ordinal)
                .ThenBy(g => g.Key.KindName, StringComparer.Ordinal)
                .Select(g => "ugg prove: undefended: " + g.Key.Name + " " + g.Key.KindName + " " + Count(g.Count())));
            if (unknown > 0)
            {
                lines.Add("ugg prove: unknown (timed out): " + Count(unknown));
            }

            var fallbacks = outcomes.Values.Count(o => o.Fallback);
            lines.Add("ugg prove: " + Count(fallbacks) + " branch(es) fell back to whole test projects (a hit no test is known for).");
            return new DeletionResult(
                outcomes.Count,
                outcomes.Values.Count(o => o.Defended),
                outcomes.Values.Count(o => o.CacheHit),
                outcomes.Values.Count(o => o.TimedOut || o.Rechecked),
                undefended.Select(c => c.Site.Undefended()).ToImmutableArray(),
                fallbacks,
                lines.ToImmutable(),
                unknown,
                unknownBranches.Select(c => c.Site.Unknown()).ToImmutableArray(),
                state.Caches.Values
                    .Where(cache => cache.Malformed.Count > 0)
                    .OrderBy(cache => cache.SourcePath, StringComparer.Ordinal)
                    .Select(cache => string.Create(CultureInfo.InvariantCulture, $"deletion cache {cache.SourcePath}: {cache.Malformed.Count} malformed line(s), first at line {cache.Malformed[0]}; those sites are tested again"))
                    .ToImmutableArray(),
                notRunBranches.Count,
                state.RunNotes.ToImmutableArray());
        }

        /// <summary>The traced branches, numbered from 1. The one place that picks them is <see cref="TracedSites"/>.</summary>
        private static List<DeletionCandidate> Collect(IReadOnlyList<LoadedProject> projects, string solutionDirectory, ProveOptions options)
        {
            var candidates = new List<DeletionCandidate>();
            var seen = new HashSet<(string Path, int Start)>();
            foreach (var project in projects.Where(p => !p.Packages.IsTestProject))
            {
                var referencing = ProjectReferences.TestProjectsReferencing(project, projects);
                foreach (var site in TracedSites.Find(project, solutionDirectory))
                {
                    if (!seen.Add((site.RelativePath, site.Node.SpanStart)))
                    {
                        continue;
                    }

                    var delete = options.DeleteProjectGlob is { } glob && ProveCommand.MatchesGlob(project.Name, glob);
                    candidates.Add(new DeletionCandidate(site, referencing, ProofKey.HashWithoutTrivia(site.ContainingMember), delete, candidates.Count + 1));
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

        private static void Save(List<DeletionCandidate> candidates, Dictionary<DeletionCandidate, DeletionOutcome> outcomes, Dictionary<string, DeletionCache> caches)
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
                    if (!outcomes.TryGetValue(candidate, out var outcome) || outcome.NotRun)
                    {
                        // Not evaluated this time (its build failed, or its runs wrote no result): what the cache knew stays.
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
    }
}
