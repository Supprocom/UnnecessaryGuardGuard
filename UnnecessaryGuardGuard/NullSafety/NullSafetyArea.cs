using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>UGG's own null-safety errors: UGG5001, UGG5002 and UGG5003 (spec section 7).</summary>
    internal sealed class NullSafetyArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state)
        {
            new DereferenceRules(state).Register(context);
            new WriteRules(state).Register(context);
            new ConstructorExitRules(state).Register(context);
        }
    }
}
