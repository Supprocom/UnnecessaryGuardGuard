using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Class 7, limits (spec 20): UGG7001 to UGG7005. Members are analyzed as they come and their facts stored; which properties are
    /// limit properties is decided at the end of the compilation, where the errors are reported.
    /// </summary>
    internal sealed class LimitsArea : UggArea
    {
        private LimitsStore? _store;

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state)
        {
            var store = new LimitsStore();
            _store = store;
            var collector = new LimitsCollector(state, store);
            context.RegisterOperationBlockAction(collector.Collect);
            context.RegisterSyntaxNodeAction(collector.CollectField, SyntaxKind.FieldDeclaration);
            context.RegisterSyntaxNodeAction(collector.CollectProperty, SyntaxKind.PropertyDeclaration);
            context.RegisterSyntaxNodeAction(collector.CollectParameter, SyntaxKind.Parameter);
        }

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            if (_store is { } store)
            {
                new LimitsReport(context, state, store).Run();
            }
        }
    }
}
