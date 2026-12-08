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
    /// build would, and lists every silent-kind site, overridden or not, and every site 0.1.0 only counts.
    /// </summary>
    internal static class SitesReport
    {
        /// <summary>Runs the listing and returns the exit code: 0 when it ran, 1 when a project could not be loaded, 2 for a bad path.</summary>
        public static async Task<int> RunAsync(string path, string? previousPath, TextWriter output, TextWriter error, CancellationToken cancellationToken)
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

            var (sites, failures) = await CollectAsync(full, cancellationToken).ConfigureAwait(false);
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

            return CommandLine.Success;
        }

        // MSBuild types stay out of the caller's method so the locator has registered before they load.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<(IReadOnlyList<SiteRow> Sites, IReadOnlyList<string> Failures)> CollectAsync(string path, CancellationToken cancellationToken)
        {
            using var workspace = MSBuildWorkspace.Create();
            var isProject = path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
            var projects = isProject
                ? new[] { await workspace.OpenProjectAsync(path, progress: null, cancellationToken).ConfigureAwait(false) }
                : (await workspace.OpenSolutionAsync(path, progress: null, cancellationToken).ConfigureAwait(false)).Projects.ToArray();
            var failures = workspace.Diagnostics.Where(d => d.Kind == WorkspaceDiagnosticKind.Failure).Select(d => d.Message).ToList();
            var root = Path.GetDirectoryName(path) ?? string.Empty;
            var sites = new List<SiteRow>();
            foreach (var project in projects.OrderBy(p => p.FilePath, StringComparer.Ordinal))
            {
                if (project.FilePath is not { } file)
                {
                    continue;
                }

                var (isPackable, isTestProject, read) = await ReadPropertiesAsync(file, cancellationToken).ConfigureAwait(false);
                if (!read)
                {
                    failures.Add("could not read IsPackable and IsTestProject of " + file);
                    continue;
                }

                if (isTestProject && !isPackable)
                {
                    continue;
                }

                if (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } compilation)
                {
                    failures.Add("no compilation for " + file);
                    continue;
                }

                var own = project.Documents.Select(d => d.FilePath).OfType<string>().ToList();
                var ownSet = new HashSet<string>(own, StringComparer.Ordinal);
                var narrowings = new ConcurrentQueue<NarrowingSite>();
                var options = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, new ProjectOptionsProvider(isPackable, isTestProject, own));
                var analyzer = new UggAnalyzer(narrowings.Enqueue);
                await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer), options).GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
                var counted = UnreportedGuardCounter.Sites(compilation, tree => ownSet.Contains(tree.FilePath));
                sites.AddRange(SiteRows.From(compilation, narrowings, counted, root));
            }

            return (sites, failures);
        }

        private static async Task<(bool IsPackable, bool IsTestProject, bool Read)> ReadPropertiesAsync(string projectPath, CancellationToken cancellationToken)
        {
            using var text = new StringWriter();
            var exitCode = await ProcessRunner.RunAsync(
                "dotnet",
                new[] { "msbuild", projectPath, "-nologo", "-getProperty:IsPackable", "-getProperty:IsTestProject" },
                text,
                cancellationToken).ConfigureAwait(false);
            if (exitCode != 0)
            {
                return (false, false, false);
            }

            var (isPackable, isTestProject) = ProjectPropertyParser.Parse(text.ToString());
            return (isPackable, isTestProject, true);
        }
    }
}
