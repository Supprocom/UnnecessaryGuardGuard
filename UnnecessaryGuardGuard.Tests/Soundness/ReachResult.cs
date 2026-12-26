namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What the reachability round found, and the guards it took out to find it.</summary>
    internal sealed record ReachResult(ReachClass Class, string Detail, string? Failure);
}
