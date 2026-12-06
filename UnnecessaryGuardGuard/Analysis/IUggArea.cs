using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// One area of the spec (guards and overrides, Class 1 and 2, Class 4, null safety, contracts, the summary).
    /// Each area registers its own actions and reports only through <see cref="UggCompilationState.Sink"/>.
    /// </summary>
    internal interface IUggArea
    {
        void Register(CompilationStartAnalysisContext context, UggCompilationState state);
    }
}
