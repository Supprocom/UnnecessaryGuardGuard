namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The end of a value's paths and, for a loud one, where it was met and the chain that led there.</summary>
    internal readonly record struct Flow(FlowEnd End, string? Via = null, bool ThroughCall = false);
}
