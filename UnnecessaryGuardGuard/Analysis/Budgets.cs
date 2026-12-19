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
        public static void CountClassOneExhausted(Microsoft.CodeAnalysis.SyntaxNode? at = null)
        {
            DialHits.Current?.AddClassOne();
            DialHits.Note(DialKind.ClassOneSteps, at);
        }

        /// <summary>Counts a discriminator with more arms than the path cap, for the compilation being analyzed on this thread.</summary>
        public static void CountPathCapHit(Microsoft.CodeAnalysis.SyntaxNode? at = null)
        {
            DialHits.Current?.AddPathCap();
            DialHits.Note(DialKind.PathCap, at);
        }

        /// <summary>Counts a refinement that stopped at the refinement depth, for the compilation being analyzed on this thread.</summary>
        public static void CountRefinementDepth(Microsoft.CodeAnalysis.SyntaxNode? at = null)
        {
            DialHits.Current?.AddRefinementDepth();
            DialHits.Note(DialKind.RefinementDepth, at);
        }

        /// <summary>Counts a method whose fact solver ran out of steps (its facts are dropped), for the compilation being analyzed on this thread.</summary>
        public static void CountNonConvergence(Microsoft.CodeAnalysis.SyntaxNode? at = null)
        {
            DialHits.Current?.AddNonConvergence();
            DialHits.Note(DialKind.NonConvergence, at);
        }

        /// <summary>Counts a helper chain whose read stopped at the helper-body depth, once for each distinct site (a depth cut is listed and counted, not "unfinished").</summary>
        public static void CountHelperBodyDepth(Microsoft.CodeAnalysis.SyntaxNode? at = null) => DialHits.Note(DialKind.HelperBodyDepth, at);
    }
}
