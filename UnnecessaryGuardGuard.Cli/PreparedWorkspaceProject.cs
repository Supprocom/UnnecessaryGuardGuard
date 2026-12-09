using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>A workspace project prepared for in-process UGG analysis, with workspace references and the analyzed marker applied.</summary>
    internal sealed record PreparedWorkspaceProject(
        Compilation Compilation,
        AnalyzerConfigOptionsProvider Options,
        BuildProperties Build,
        string TargetFramework,
        string? MarkerPath);
}
