namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Formats the dial names for diagnostic reasons when a cut left a contract unproven.</summary>
    internal static class DialCutNames
    {
        public static string Describe(DialCuts cuts) =>
            cuts switch
            {
                DialCuts.None => string.Empty,
                DialCuts.CrossMethodBudget => "cut by cross-method budget",
                DialCuts.RefinementDepth => "cut by refinement depth",
                DialCuts.CrossMethodBudget | DialCuts.RefinementDepth => "cut by cross-method budget and refinement depth",
                _ => throw new System.Diagnostics.UnreachableException(),
            };
    }
}
