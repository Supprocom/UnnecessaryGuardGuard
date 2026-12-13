
namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>The kind of a route, as the Info names it.</summary>
    internal enum RouteKind
    {
        Reflection,
        Deserialization,
        DeclaredDeserializable,
        UnsafeWrite,
        Interop,
        Start,
        Entry,
    }
}
