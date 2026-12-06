using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Loads a project for <c>ugg baseline</c>; a fake in tests, the MSBuild workspace in the tool.</summary>
    internal interface IProjectLoader
    {
        /// <summary>Loads the project file's compilation and build inputs.</summary>
        Task<LoadedProject> LoadAsync(string projectPath, CancellationToken cancellationToken);
    }
}
