using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A project of the loaded solution with its compilation and what its project file says.</summary>
    internal sealed record LoadedProject(string Name, string FilePath, Compilation Compilation, ProjectPackages Packages)
    {
        public string Directory => System.IO.Path.GetFullPath(System.IO.Path.Combine(FilePath, ".."));
    }
}
