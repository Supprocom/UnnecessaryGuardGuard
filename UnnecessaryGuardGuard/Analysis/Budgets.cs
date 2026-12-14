namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// Counts the times a work limit of <see cref="AnalysisLimits"/> (spec 14) was reached. A limit that is reached never makes an
    /// error and is never silent: the guard is then unproven and needs its narrowing override, and the hit is counted
    /// (<see cref="DialHits"/>) and printed in the UGG0001 summary and in <c>ugg report</c>.
    /// </summary>
    internal static class Budgets
    {
        /// <summary>Counts a guard whose Class 1 proof ran out of steps, for the compilation being analyzed on this thread.</summary>
        public static void CountClassOneExhausted() => DialHits.Current?.AddClassOne();

        /// <summary>Counts a discriminator with more arms than the path cap, for the compilation being analyzed on this thread.</summary>
        public static void CountPathCapHit() => DialHits.Current?.AddPathCap();

        /// <summary>Counts a refinement that stopped at the refinement depth, for the compilation being analyzed on this thread.</summary>
        public static void CountRefinementDepth() => DialHits.Current?.AddRefinementDepth();

        /// <summary>Counts a method whose fact solver ran out of steps (its facts are dropped), for the compilation being analyzed on this thread.</summary>
        public static void CountNonConvergence() => DialHits.Current?.AddNonConvergence();
    }
}
