namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>How a pair whose reported guard no input reaches ended once its context was taken out.</summary>
    internal enum ReachClass
    {
        /// <summary>The report holds in the program with the guards that always exit before it removed, and the pair passes there.</summary>
        PassInContext,

        /// <summary>The report is gone once those guards are removed: it holds only because the context makes its guard dead.</summary>
        ContextOnly,

        /// <summary>No guard in front always exits and a targeted search of 20,000 inputs does not reach it.</summary>
        StillUnreached,

        /// <summary>The paired check differs (a soundness bug).</summary>
        Fail,
    }
}
