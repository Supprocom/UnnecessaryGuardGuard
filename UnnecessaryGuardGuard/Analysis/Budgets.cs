namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The dials of the analysis: release constants (spec 14). A setting would let a project lower one and switch the proof off.
    /// </summary>
    internal static class Budgets
    {
        /// <summary>The steps the solver of one method may take for each basic block of it (default 64).</summary>
        public const int StepsPerBlock = 64;

        /// <summary>The fewest steps the solver of one method may take, however small the method (default 1000).</summary>
        public const int MinimumSteps = 1000;
    }
}
