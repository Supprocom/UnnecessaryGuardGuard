using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Loads a solution with MSBuildWorkspace into <see cref="LoadedProject"/> values.</summary>
    internal static class SolutionLoader
    {
        public static async Task<IReadOnlyList<LoadedProject>> LoadAsync(string solutionPath, CancellationToken cancellationToken, TextWriter? warnings = null)
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            return await LoadRegisteredAsync(solutionPath, warnings, cancellationToken).ConfigureAwait(false);
        }

        // Kept apart so no Microsoft.Build type loads before the locator has registered an SDK.
        private static async Task<IReadOnlyList<LoadedProject>> LoadRegisteredAsync(string solutionPath, TextWriter? warnings, CancellationToken cancellationToken)
        {
            using var workspace = MSBuildWorkspace.Create();
            var solution = await workspace.OpenSolutionAsync(solutionPath, cancellationToken: cancellationToken).ConfigureAwait(false);
            await WorkspaceLoadCheck.EnsureLoadedAsync(workspace.Diagnostics, warnings).ConfigureAwait(false);
            var loaded = new List<LoadedProject>();
            foreach (var project in solution.Projects)
            {
                if (project.FilePath is not { } path || await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } compilation)
                {
                    continue;
                }

                var text = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
                loaded.Add(new LoadedProject(project.Name, path, compilation, ProjectPackages.Parse(text)));
            }

            return loaded;
        }
    }
}
