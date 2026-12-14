
namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// What the proof may take as fact. <see cref="Strict"/> takes every route as it is; <see cref="AssumeUnresolvedMiss"/> takes the
    /// routes whose target cannot be resolved not to reach the member; <see cref="AssumeEntriesClosed"/> takes every externally
    /// visible member as called only from inside the compilation.
    /// </summary>
    internal enum RouteMode
    {
        Strict,
        AssumeUnresolvedMiss,
        AssumeEntriesClosed,
    }
}
