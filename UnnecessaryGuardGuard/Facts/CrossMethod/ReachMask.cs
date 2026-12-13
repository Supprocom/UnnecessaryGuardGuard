using System;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>What an unresolved route may reach.</summary>
    [Flags]
    internal enum ReachMask
    {
        None = 0,
        Parameters = 1,
        ConstructorParameters = 2,
        Members = 4,
        InstanceMembers = 8,
    }
}
