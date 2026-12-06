using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary><c>ugg baseline</c> (spec 10.2): writes the baseline file from a project's current narrowing sites (UGG3101-UGG3106 and UGG3002).</summary>
    internal static class BaselineCommand
    {
        /// <summary>The baseline file's path for a project file: in the project's folder.</summary>
        public static string BaselinePathOf(string projectFullPath) =>
            Path.Combine(Path.GetDirectoryName(projectFullPath) ?? string.Empty, BuildProperties.BaselineFileName);

        /// <summary>Writes the baseline. 0 when written, 1 when it refuses or the project could not be loaded, 2 when the project file is not found.</summary>
        public static async Task<int> RunAsync(
            string projectPath,
            IBaselineFiles files,
            IProjectLoader loader,
            TextWriter output,
            TextWriter error,
            CancellationToken cancellationToken)
        {
            var project = Path.GetFullPath(projectPath);
            if (!files.Exists(project))
            {
                await error.WriteLineAsync("ugg baseline: project file not found: " + project).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            var baselinePath = BaselinePathOf(project);
            if (files.Exists(baselinePath))
            {
                await error.WriteLineAsync(
                    "ugg baseline: refusing, " + baselinePath + " already exists. Entries are only ever removed; delete lines by hand.").ConfigureAwait(false);
                return CommandLine.Findings;
            }

            var loaded = await loader.LoadAsync(project, cancellationToken).ConfigureAwait(false);
            foreach (var failure in loaded.Failures)
            {
                await error.WriteLineAsync("ugg baseline: " + failure).ConfigureAwait(false);
            }

            if (loaded.Failures.Count > 0 || loaded.Compilation is not { } compilation)
            {
                return CommandLine.Findings;
            }

            var lines = await BaselineGenerator.GenerateAsync(
                compilation,
                loaded.CompileItemPaths,
                loaded.IsPackable,
                loaded.IsTestProject,
                baselinePath,
                cancellationToken).ConfigureAwait(false);
            await files.WriteLinesAsync(baselinePath, lines, cancellationToken).ConfigureAwait(false);
            await output.WriteLineAsync(string.Format(CultureInfo.InvariantCulture, "ugg baseline: wrote {0} entries to {1}", lines.Length, baselinePath)).ConfigureAwait(false);
            return CommandLine.Success;
        }
    }
}
