namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>A setting that was found and used, and where it came from.</summary>
    internal sealed record LimitSetting(string Key, int Value, string Source);
}
