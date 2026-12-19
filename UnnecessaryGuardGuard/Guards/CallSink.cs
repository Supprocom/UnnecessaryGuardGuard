namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How far a call reaches a logging sink: none, on some paths of the callee, or on every path from its entry.</summary>
    internal enum CallSink
    {
        /// <summary>No sink is reached.</summary>
        None,

        /// <summary>A sink is reached on some paths only.</summary>
        Some,

        /// <summary>A sink is reached on every path from the callee's entry (or the call is itself a known logging API).</summary>
        Every,
    }
}
