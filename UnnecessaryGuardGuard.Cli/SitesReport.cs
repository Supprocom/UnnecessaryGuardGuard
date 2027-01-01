using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.MSBuild;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// <c>ugg report --sites</c> (spec 2.2, 5): loads the solution, runs the analyzer over each non-test project in memory as a
    /// build would, and lists every silent-kind site, overridden or not, and every site UGG only counts.
    /// </summary>
    internal static class SitesReport
    {
        /// <summary>Runs the listing (after the build step unless <paramref name="build"/> is false, reusing <paramref name="sharedWorkspace"/> when it holds the same loaded solution) and returns the exit code: 0 when it ran, 1 when a project has no compilation or its references do not resolve (the listing is still written), 2 for a bad path or a project the workspace could not load as the compiler builds it.</summary>
        public static async Task<int> RunAsync(
            string path,
            string? previousPath,
            TextWriter output,
            TextWriter error,
            CancellationToken cancellationToken,
            bool build = true,
            WorkspaceReport.SharedWorkspace? sharedWorkspace = null)
        {
            var full = Path.GetFullPath(path);
            if (!File.Exists(full))
            {
                await error.WriteLineAsync("ugg report --sites: not found: " + full).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            IReadOnlyList<SiteRow>? previous = null;
            if (previousPath is not null)
            {
                var previousFull = Path.GetFullPath(previousPath);
                if (!File.Exists(previousFull))
                {
                    await error.WriteLineAsync("ugg report --sites --diff: not found: " + previousFull).ConfigureAwait(false);
                    return CommandLine.UsageError;
                }

                var lines = await File.ReadAllLinesAsync(previousFull, cancellationToken).ConfigureAwait(false);
                previous = lines.Select(SiteRow.Parse).OfType<SiteRow>().ToList();
            }

            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            IReadOnlyList<SiteRow> sites;
            IReadOnlyList<string> failures;
            IReadOnlyList<string> unresolved;
            try
            {
                if (build)
                {
                    // The build `ugg report` runs: restores, and builds the source generators the workspace loads as analyzers. A failed restore stops here.
                    _ = await ReportCommand.BuildOnlyAsync(full, cancellationToken).ConfigureAwait(false);
                }

                (sites, failures, unresolved) = await CollectAsync(full, error, sharedWorkspace, cancellationToken).ConfigureAwait(false);
            }
            catch (WorkspaceIncompleteException incomplete)
            {
                await incomplete.WriteToAsync(error).ConfigureAwait(false);
                return CommandLine.Findings;
            }
            catch (WorkspaceLoadException problem)
            {
                foreach (var failure in problem.Failures)
                {
                    await error.WriteLineAsync(failure).ConfigureAwait(false);
                }

                return CommandLine.UsageError;
            }

            return await WriteAsync(sites, failures, unresolved, previous, output, error).ConfigureAwait(false);
        }

        private static async Task<int> WriteAsync(
            IReadOnlyList<SiteRow> sites,
            IReadOnlyList<string> failures,
            IReadOnlyList<string> unresolved,
            IReadOnlyList<SiteRow>? previous,
            TextWriter output,
            TextWriter error)
        {
            foreach (var failure in failures)
            {
                await error.WriteLineAsync("ugg report --sites: " + failure).ConfigureAwait(false);
            }

            if (failures.Count > 0)
            {
                return CommandLine.Findings;
            }

            foreach (var line in SitesFormatter.Format(sites, previous))
            {
                await output.WriteLineAsync(line).ConfigureAwait(false);
            }

            if (unresolved.Count == 0)
            {
                return CommandLine.Success;
            }

            foreach (var line in unresolved)
            {
                await error.WriteLineAsync(line).ConfigureAwait(false);
            }

            await error.WriteLineAsync(CompilationErrors.Closing).ConfigureAwait(false);
            return CommandLine.Findings;
        }

        /// <summary>
        /// The targets file and the workspace properties of a listing: the same injection as <c>ugg report --inject</c>, the analyzer
        /// among the project's analyzers. Without it the injected targets report UGG9002; in locked mode that fails the design-time build, and the workspace
        /// then hands the compiler's options over without the project's command line (no <c>Nullable</c>).
        /// </summary>
        internal static (string? TargetsFile, Dictionary<string, string> Properties) WorkspaceSetup()
        {
            var targetsFile = WorkspaceReport.WriteInjectTargetsFile(includeAnalyzer: true);
            return (targetsFile, WorkspaceReport.CreateWorkspaceProperties(treatWarningsAsErrorsFalse: false, targetsFile));
        }

        // MSBuild types stay out of the caller's method so the locator has registered before they load.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<(IReadOnlyList<SiteRow> Sites, IReadOnlyList<string> Failures, IReadOnlyList<string> Unresolved)> CollectAsync(
            string path,
            TextWriter error,
            WorkspaceReport.SharedWorkspace? sharedWorkspace,
            CancellationToken cancellationToken)
        {
            var isProject = path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
            if (sharedWorkspace is not null && sharedWorkspace.SolutionFor(path, inject: true) is { } sharedSolution)
            {
                var sharedOrdered = WorkspaceReport.OrderByDependencies(sharedSolution);
                if (sharedOrdered.Count == 0)
                {
                    return (Array.Empty<SiteRow>(), new[] { "no projects loaded from " + path }, Array.Empty<string>());
                }

                var sharedProperties = sharedWorkspace.CreateProperties(treatWarningsAsErrorsFalse: false);
                var reusedPrepared = sharedWorkspace.TreatWarningsAsErrorsFalse ? null : sharedWorkspace.PreparedProjects;
                return await CollectFromProjectsAsync(sharedSolution, sharedOrdered, path, isProject, sharedProperties, reusedPrepared, cancellationToken).ConfigureAwait(false);
            }

            var (targetsFile, properties) = WorkspaceSetup();
            try
            {
                var openProperties = new Dictionary<string, string>(properties, StringComparer.Ordinal) { [WorkspaceReport.ChildExecSkipVariable] = "0" };
                using var workspace = MSBuildWorkspace.Create(openProperties);
                var solution = isProject
                    ? (await workspace.OpenProjectAsync(path, progress: null, cancellationToken).ConfigureAwait(false)).Solution
                    : await workspace.OpenSolutionAsync(path, progress: null, cancellationToken).ConfigureAwait(false);
                await WorkspaceLoadCheck.EnsureLoadedAsync(workspace.Diagnostics, error).ConfigureAwait(false);
                var ordered = WorkspaceReport.OrderByDependencies(solution);
                if (ordered.Count == 0)
                {
                    var loadFailures = workspace.Diagnostics.Where(d => d.Kind == WorkspaceDiagnosticKind.Failure).Select(d => d.Message).ToList();
                    if (loadFailures.Count == 0)
                    {
                        loadFailures.Add("no projects loaded from " + path);
                    }

                    return (Array.Empty<SiteRow>(), loadFailures, Array.Empty<string>());
                }

                return await CollectFromProjectsAsync(solution, ordered, path, isProject, properties, reusedPrepared: null, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                WorkspaceReport.DeleteIfExists(targetsFile);
            }
        }

        private static async Task<(IReadOnlyList<SiteRow> Sites, IReadOnlyList<string> Failures, IReadOnlyList<string> Unresolved)> CollectFromProjectsAsync(
            Solution solution,
            IReadOnlyList<Project> ordered,
            string path,
            bool isProject,
            IReadOnlyDictionary<string, string> properties,
            IReadOnlyDictionary<ProjectId, PreparedWorkspaceProject>? reusedPrepared,
            CancellationToken cancellationToken)
        {
            var root = Path.GetDirectoryName(path) ?? string.Empty;
            var prepared = reusedPrepared
                ?? await WorkspaceReport.PrepareProjectsAsync(solution, ordered, properties, forceTargets: true, needTfmByProject: null, ProcessRunner.FolderOf(path), cancellationToken).ConfigureAwait(false);
            var visitedFiles = new HashSet<string>(StringComparer.Ordinal);
            var failures = new List<string>();
            var targets = new List<(string ProjectName, PreparedWorkspaceProject Ready)>();
            foreach (var project in ordered)
            {
                if (project.FilePath is not { } file)
                {
                    continue;
                }

                if (!prepared.TryGetValue(project.Id, out var ready))
                {
                    failures.Add("no compilation for " + file);
                    continue;
                }

                if ((isProject && !string.Equals(Path.GetFullPath(file), path, StringComparison.Ordinal))
                    || (ready.Build.IsTestProject && !ready.Build.IsPackable)
                    || !visitedFiles.Add(file))
                {
                    continue;
                }

                targets.Add((project.Name, ready));
            }

            var results = await Task.WhenAll(targets.Select(target => Task.Run(
                () => AnalyzeProjectSitesAsync(target.ProjectName, target.Ready, root, cancellationToken),
                cancellationToken))).ConfigureAwait(false);
            var sites = new List<SiteRow>();
            var unresolved = new List<string>();
            foreach (var result in results)
            {
                if (result.Unresolved is { } unresolvedLine)
                {
                    unresolved.Add(unresolvedLine);
                }

                sites.AddRange(result.Sites);
            }

            return (sites, failures, unresolved);
        }

        private static async Task<(IReadOnlyList<SiteRow> Sites, string? Unresolved)> AnalyzeProjectSitesAsync(
            string projectName,
            PreparedWorkspaceProject ready,
            string root,
            CancellationToken cancellationToken)
        {
            var unresolvedLine = CompilationErrors.LineFor(projectName, ready.Compilation);
            var narrowings = new ConcurrentQueue<NarrowingSite>();
            var options = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, ready.Options);
            var analyzer = new UggAnalyzer(narrowings.Enqueue);
            await ready.Compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer), options).GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
            var counted = UnreportedGuardCounter.Sites(
                ready.Compilation,
                tree => BuildProperties.IsCompileItem(ready.Options, tree) && !string.Equals(tree.FilePath, ready.MarkerPath, StringComparison.Ordinal));
            return (SiteRows.From(ready.Compilation, narrowings, counted, root), unresolvedLine);
        }
    }
}
