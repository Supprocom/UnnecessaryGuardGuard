using System.Collections.Generic;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>What in-process workspace analysis found across a solution or project for <c>ugg report</c>.</summary>
    internal sealed record WorkspaceAnalysisResult(
        IReadOnlyList<ReportFinding> Findings,
        IReadOnlySet<string> AnalyzedProjects,
        IReadOnlyDictionary<string, UnreportedGuards> UnreportedByProject,
        IReadOnlyDictionary<string, ProjectUse> Projects);
}
