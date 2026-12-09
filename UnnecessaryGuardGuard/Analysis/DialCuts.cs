using System;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Which work-limit dials cut a proof short (spec 14).</summary>
    [Flags]
    internal enum DialCuts
    {
        None = 0,
        CrossMethodBudget = 1,
        RefinementDepth = 2,
    }
}
