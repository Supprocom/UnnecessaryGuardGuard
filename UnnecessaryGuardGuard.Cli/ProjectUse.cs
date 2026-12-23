namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>What the workspace shows of one project: whether UGG is among its analyzers, and whether it is a test project.</summary>
    internal sealed record ProjectUse(bool HasAnalyzer, bool IsTestProject);
}
