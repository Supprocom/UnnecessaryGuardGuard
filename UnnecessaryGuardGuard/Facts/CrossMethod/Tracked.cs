namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>An answer with what it read of the removed checks.</summary>
    internal sealed record Tracked<T>(T Value, Footprint Reads);
}
