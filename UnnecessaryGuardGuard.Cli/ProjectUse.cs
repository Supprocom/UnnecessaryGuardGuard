namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>What the workspace shows of one project: whether UGG is among its analyzers.</summary>
    internal sealed record ProjectUse(bool HasAnalyzer);
}
