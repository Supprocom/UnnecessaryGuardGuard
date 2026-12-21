namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How a skip's exit is traced (exclusion (iv); 15 and 17 Dec), each shown in the code.</summary>
    internal enum TracedBy
    {
        /// <summary>No trace found.</summary>
        None,

        /// <summary>The branch throws, logs, prints, reports a non-Hidden diagnostic, or does so behind a switch from the code base's own configuration.</summary>
        TheBranch,

        /// <summary>A log or diagnostic report runs unconditionally just before the if, on the path to this exit.</summary>
        LoggedBefore,

        /// <summary>A fast path: the code the exit bypasses runs a throwing call or a throw (the fall-through validates or throws).</summary>
        FallThroughTraces,

        /// <summary>A status the method keeps (a count or flag moved in the bypassed code) is thrown on, logged or printed after it.</summary>
        StatusTraced,

        /// <summary>The loop the exit continues ends in a throw, log or report when it is exhausted.</summary>
        ExhaustionTraced,
    }
}
