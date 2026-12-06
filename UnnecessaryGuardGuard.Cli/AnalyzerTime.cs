namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The time the compiler reported for one analyzer assembly in one compilation.</summary>
    internal sealed record AnalyzerTime(string Project, string Assembly, double Seconds);
}
