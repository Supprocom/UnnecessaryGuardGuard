using System;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>What is known about a reference: null, not null, either, or (after a contradiction) neither.</summary>
    [Flags]
    internal enum NullState : byte
    {
        /// <summary>Neither null nor not null: no value is possible.</summary>
        Empty = 0,

        /// <summary>The value is null.</summary>
        Null = 1,

        /// <summary>The value is not null.</summary>
        NotNull = 2,

        /// <summary>The value may be null or not null.</summary>
        Either = 3,
    }
}
