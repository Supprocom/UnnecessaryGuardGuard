namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>One UGG or UGGO diagnostic result for a project: rule ID, SARIF level, file path (empty when none), 1-based line (0 when none) and message.</summary>
    internal sealed record ReportFinding(string Project, string Id, string Level, string File, int Line, string Message);
}
