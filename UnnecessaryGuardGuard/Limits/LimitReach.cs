namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>What a use of a literal or constant is as a limit, in the order in which one use outweighs another.</summary>
    internal enum LimitReach
    {
        /// <summary>The use bounds nothing (a message, a name).</summary>
        NotABound,

        /// <summary>The code throws, logs or prints when the limit is reached.</summary>
        Traced,

        /// <summary>A bound with no moment at which it is reached: a step, a size, a declared default, a timeout.</summary>
        NoMoment,

        /// <summary>The limit is reached at some moment and nothing records it.</summary>
        Silent,
    }
}
