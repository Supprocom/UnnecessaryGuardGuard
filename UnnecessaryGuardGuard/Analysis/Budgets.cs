namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The work limits of the analyzer (spec 14). They are constants of a release, not settings: a setting would let a project
    /// lower them to zero and switch Class 1 off. A limit that is reached never makes an error and is never silent: the guard is
    /// then unproven and needs its UGG3001 override, and the hit is counted (<see cref="DialHits"/>) and printed in the UGG0001
    /// summary and in <c>ugg report</c>.
    /// </summary>
    internal static class Budgets
    {
        /// <summary>Steps one guard may spend on its Class 1 proof (spec section 3).</summary>
        public const int ClassOneSteps = 5000;

        /// <summary>Most arms of one discriminator (a switch or a chain of tests) the arm analysis follows.</summary>
        public const int PathCap = 64;

        /// <summary>Steps one question to the cross-method facts may use (see <c>CompilationFacts</c>).</summary>
        public const int CrossMethodSteps = 20000;

        /// <summary>The steps the solver of one method may take for each basic block of it (default 64).</summary>
        public const int StepsPerBlock = 64;

        /// <summary>The fewest steps the solver of one method may take, however small the method (default 1000).</summary>
        public const int MinimumSteps = 1000;

        /// <summary>
        /// How deep the engine's refinement of a fact may nest before it stops refining (a backstop against runaway recursion).
        /// Not used yet: the engine owner wires it in with its own hit count (<see cref="DialHits.AddRefinementDepth"/>).
        /// </summary>
        public const int RefinementDepth = 64;

        /// <summary>Counts a guard whose Class 1 proof ran out of steps, for the compilation being analyzed on this thread.</summary>
        public static void CountClassOneExhausted() => DialHits.Current?.AddClassOne();

        /// <summary>Counts a discriminator with more arms than <see cref="PathCap"/>, for the compilation being analyzed on this thread.</summary>
        public static void CountPathCapHit() => DialHits.Current?.AddPathCap();

        /// <summary>Counts a refinement that stopped at <see cref="RefinementDepth"/>, for the compilation being analyzed on this thread.</summary>
        public static void CountRefinementDepth() => DialHits.Current?.AddRefinementDepth();
    }
}
