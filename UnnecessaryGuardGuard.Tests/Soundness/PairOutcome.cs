namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>How a paired check ended. A pair that never reached the reported guard is not a pass.</summary>
    internal enum PairOutcome
    {
        /// <summary>The outputs agree on every input and the reported guard was reached on at least one.</summary>
        Pass,

        /// <summary>The outputs agree on every input, but the original never reached the reported guard: the agreement proves nothing.</summary>
        NotExercised,

        /// <summary>The outputs differ on some input.</summary>
        Fail,
    }
}
