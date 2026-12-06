using System.Threading;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The dials of the analysis: how far each computation may go before it gives up with no knowledge (Top, which is
    /// sound). A computation that is cut never leaves a partial result behind; each cut is counted.
    /// </summary>
    internal static class Budgets
    {
        /// <summary>How many conditions may be assumed inside one another before the innermost answers "no narrowing".</summary>
        public const int RefinementDepth = 64;

        private static int _refinementCuts;

        /// <summary>How many times the refinement backstop cut a computation.</summary>
        public static int RefinementCuts => Volatile.Read(ref _refinementCuts);

        /// <summary>Counts one cut of a refinement.</summary>
        public static void CountRefinementCut() => Interlocked.Increment(ref _refinementCuts);
    }
}
