namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>Whether a member can be written by a resolved/uninvited route, only by an unresolved route, or by neither.</summary>
    internal enum RouteWriteKind : byte
    {
        None = 0,
        UnresolvedOnly = 1,
        Definite = 2,
    }
}
