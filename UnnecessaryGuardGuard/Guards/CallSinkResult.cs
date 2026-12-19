namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What following a call found and the chain that leads to it: <c>callee path:line &gt; sink path:line</c>, one hop per callee.</summary>
    internal readonly record struct CallSinkResult(CallSink Level, string Chain)
    {
        public static CallSinkResult None => new(CallSink.None, string.Empty);
    }
}
