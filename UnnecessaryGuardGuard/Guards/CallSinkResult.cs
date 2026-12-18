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

    /// <summary>What following a call found and the chain that leads to it: <c>callee path:line &gt; sink path:line</c>, one hop per callee.</summary>
    internal readonly record struct CallSinkResult(CallSink Level, string Chain)
    {
        public static CallSinkResult None => new(CallSink.None, string.Empty);
    }
}
