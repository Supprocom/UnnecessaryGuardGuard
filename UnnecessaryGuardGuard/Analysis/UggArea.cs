using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// One area of the spec (guards, overrides, Class 1 and 2, Class 4, null safety, contracts, the summary).
    /// Each area registers its own actions and reports only through <see cref="UggCompilationState.Sink"/>.
    /// </summary>
    internal abstract class UggArea
    {
        /// <summary>Registers the area's actions at compilation start.</summary>
        public abstract void Register(CompilationStartAnalysisContext context, UggCompilationState state);

        /// <summary>
        /// Runs at the end of the compilation, after every other action, in the order of the analyzer's area list.
        /// The step that reports the narrowings, stale overrides and the summary is last.
        /// </summary>
        public virtual void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
        }
    }
}
