namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// What following a call found and the chain that leads to it: <c>callee path:line &gt; sink path:line</c>, one hop per callee. <c>Height</c> is
    /// how many callees deep the walk went below the call (1 for a callee that holds only known logging APIs, 0 for a call that is not followed): a
    /// kept result is used again only where the cross-method depth leaves room for that many levels.
    /// </summary>
    internal readonly record struct CallSinkResult(CallSink Level, string Chain, int Height = 0)
    {
        public static CallSinkResult None => new(CallSink.None, string.Empty);
    }
}
