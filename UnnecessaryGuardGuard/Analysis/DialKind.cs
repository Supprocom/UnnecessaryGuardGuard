namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>The dials of <see cref="AnalysisLimits"/> whose hit leaves a guard or a method unfinished (spec 14).</summary>
    internal enum DialKind
    {
        ClassOneSteps,
        PathCap,
        CrossMethodBudget,
        CrossMethodDepth,
        RefinementDepth,
        NonConvergence,
        HelperBodyDepth,
    }
}
