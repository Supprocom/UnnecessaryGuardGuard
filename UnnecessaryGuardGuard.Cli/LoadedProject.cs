using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>A project as <c>ugg baseline</c> needs it: its compilation and the build inputs the targets file would pass to the analyzer.</summary>
    /// <param name="Compilation">The project's compilation, with its generated trees; null when the project has none.</param>
    /// <param name="CompileItemPaths">Full paths of the project's own source files; every other tree is generator output.</param>
    /// <param name="IsPackable">The project's <c>IsPackable</c>.</param>
    /// <param name="IsTestProject">The project's <c>IsTestProject</c>.</param>
    /// <param name="Failures">What the loader could not do; the baseline is not written when there are any.</param>
    internal sealed record LoadedProject(
        Compilation? Compilation,
        IReadOnlyCollection<string> CompileItemPaths,
        bool IsPackable,
        bool IsTestProject,
        IReadOnlyList<string> Failures);
}
