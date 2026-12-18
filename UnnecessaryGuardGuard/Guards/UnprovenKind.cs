namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What was recorded and could not be followed.</summary>
    internal enum UnprovenKind
    {
        /// <summary>A count.</summary>
        Count,

        /// <summary>A stored reason.</summary>
        Reason,

        /// <summary>A throw in a helper that throws on some paths.</summary>
        Throw,
    }
}
