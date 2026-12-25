using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>Class 4, untyped inputs: UGG4001, UGG4002 and UGG4003.</summary>
    internal sealed class TypingArea : UggArea
    {
        private TypeCheckingRules? _typeChecking;

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state)
        {
            var symbols = new TypingSymbols(state.Compilation);
            var carriers = new Carriers();
            var foreign = new ForeignSignatures(state, carriers);
            var typeChecking = new TypeCheckingRules(state);
            _typeChecking = typeChecking;

            new DynamicDispatchRules(state, symbols).Register(context);
            new UntypedReadRules(state, symbols, carriers, foreign).Register(context);
            new ByteNumberRules(state, symbols).Register(context);
            typeChecking.Register(context);
        }

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state) =>
            _typeChecking?.ReportProject(context);
    }
}
