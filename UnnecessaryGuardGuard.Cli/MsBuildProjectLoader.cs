using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Loads a project with <see cref="MSBuildWorkspace"/>. Not unit-tested: it needs a real project and a real MSBuild.</summary>
    internal sealed class MsBuildProjectLoader : IProjectLoader
    {
        /// <inheritdoc />
        public async Task<LoadedProject> LoadAsync(string projectPath, CancellationToken cancellationToken)
        {
            Register();
            return await LoadRegisteredAsync(projectPath, cancellationToken).ConfigureAwait(false);
        }

        private static void Register()
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }
        }

        // MSBuild types must not be touched before the locator has registered, so they stay out of the caller's method.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<LoadedProject> LoadRegisteredAsync(string projectPath, CancellationToken cancellationToken)
        {
            using var workspace = MSBuildWorkspace.Create();
            var project = await workspace.OpenProjectAsync(projectPath, progress: null, cancellationToken).ConfigureAwait(false);
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            var failures = workspace.Diagnostics
                .Where(d => d.Kind == WorkspaceDiagnosticKind.Failure)
                .Select(d => d.Message)
                .ToList();
            if (compilation is null)
            {
                failures.Add("the project has no compilation (is it a C# project?)");
                return new LoadedProject(null, new List<string>(), IsPackable: false, IsTestProject: false, failures);
            }

            var documents = project.Documents.Select(d => d.FilePath).OfType<string>().ToList();
            var (isPackable, isTestProject) = await ReadPropertiesAsync(projectPath, cancellationToken).ConfigureAwait(false);
            return new LoadedProject(compilation, documents, isPackable, isTestProject, failures);
        }

        private static async Task<(bool IsPackable, bool IsTestProject)> ReadPropertiesAsync(string projectPath, CancellationToken cancellationToken)
        {
            using var text = new StringWriter();
            var exitCode = await ProcessRunner.RunAsync(
                "dotnet",
                new[] { "msbuild", projectPath, "-nologo", "-getProperty:IsPackable", "-getProperty:IsTestProject" },
                text,
                cancellationToken).ConfigureAwait(false);
            return exitCode == 0 ? ProjectPropertyParser.Parse(text.ToString()) : (false, false);
        }
    }
}
