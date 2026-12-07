using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// Counts, per non-test project, the guards by the principle that 0.1.0 does not report yet (spec 2.2): the <c>??</c> default,
    /// <c>?.</c> and LINQ <c>Where</c>. Only the project's own source files count, not generated trees.
    /// </summary>
    internal static class UnreportedGuardsReport
    {
        /// <summary>The counts by project name. Not unit-tested: it needs a real solution and a real MSBuild.</summary>
        public static async Task<IReadOnlyDictionary<string, UnreportedGuards>> CollectAsync(string path, CancellationToken cancellationToken)
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            return await CollectRegisteredAsync(path, cancellationToken).ConfigureAwait(false);
        }

        // MSBuild types stay out of the caller's method so the locator has registered before they load.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<IReadOnlyDictionary<string, UnreportedGuards>> CollectRegisteredAsync(string path, CancellationToken cancellationToken)
        {
            using var workspace = MSBuildWorkspace.Create();
            var projects = IsProject(path)
                ? new[] { await workspace.OpenProjectAsync(path, progress: null, cancellationToken).ConfigureAwait(false) }
                : (await workspace.OpenSolutionAsync(path, progress: null, cancellationToken).ConfigureAwait(false)).Projects.ToArray();
            var counts = new SortedDictionary<string, UnreportedGuards>(StringComparer.Ordinal);
            foreach (var project in projects)
            {
                if (project.FilePath is not { } file
                    || ProjectPackages.Parse(await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false)).IsTestProject
                    || await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } compilation)
                {
                    continue;
                }

                var own = new HashSet<string>(project.Documents.Select(d => d.FilePath).OfType<string>(), StringComparer.Ordinal);
                counts[project.Name] = UnreportedGuardCounter.Count(compilation, tree => own.Contains(tree.FilePath));
            }

            return counts;
        }

        private static bool IsProject(string path) => path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
    }
}
