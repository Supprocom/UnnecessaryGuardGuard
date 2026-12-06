namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How a guard's diverting branch leaves (spec 2.2).</summary>
    internal enum GuardKind
    {
        Refuse,
        Reject,
        Replace,
        Clamp,
        Skip,
        Swallow,
    }
}
