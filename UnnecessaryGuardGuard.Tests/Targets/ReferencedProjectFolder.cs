using System;
using System.IO;
using System.Security;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>
    /// A fresh folder in the temp directory holding the smallest project files a referencing project can point at: the MSBuild
    /// task loads a referenced project from disk (an in-memory project gives MSB3202). Deleted on dispose.
    /// </summary>
    internal sealed class ReferencedProjectFolder : IDisposable
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), "ugg-targets-refs-" + Guid.NewGuid().ToString("N"));

        public ReferencedProjectFolder() => Directory.CreateDirectory(_directory);

        /// <summary>Writes a project with the given IsTestProject; it imports the targets file only when asked.</summary>
        public string Write(string name, string? isTestProject, bool importTargets)
        {
            var path = Path.Combine(_directory, name + ".csproj");
            var properties = isTestProject is null ? string.Empty : $"<PropertyGroup><IsTestProject>{isTestProject}</IsTestProject></PropertyGroup>";
            var import = importTargets
                ? $"<Import Project=\"{SecurityElement.Escape(Path.Combine(AppContext.BaseDirectory, "Targets", "UnnecessaryGuardGuard.targets"))}\" />"
                : string.Empty;
            File.WriteAllText(path, $"<Project>{properties}{import}</Project>");
            return path;
        }

        public void Dispose() => Directory.Delete(_directory, recursive: true);
    }
}
