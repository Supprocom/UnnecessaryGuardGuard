using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Class 7, limits (spec 20): UGG7001 to UGG7004. Members are analyzed as they come and their facts stored; which properties are
    /// limit properties is decided at the end of the compilation, where the errors are reported.
    /// </summary>
    internal sealed class LimitsArea : UggArea
    {
        private LimitsStore? _store;
        private LimitsCollector? _collector;

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state)
        {
            var store = new LimitsStore();
            _store = store;
            var collector = new LimitsCollector(state, store);
            _collector = collector;
            state.EnsureOperationBlocksRegistered(context);
            context.RegisterSyntaxNodeAction(collector.CollectField, SyntaxKind.FieldDeclaration);
            context.RegisterSyntaxNodeAction(collector.CollectProperty, SyntaxKind.PropertyDeclaration);
            context.RegisterSyntaxNodeAction(collector.CollectParameter, SyntaxKind.Parameter);
        }

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            if (_store is { } store)
            {
                if (_collector is { } collector)
                {
                    var batches = state.GetOrderedOperationBlockBatches();
                    if (batches.Count > 0)
                    {
                        _ = Guards.ProgramIndex.InParallel(batches, batch =>
                        {
                            using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
                            using var dials = state.Dials.Enter();
                            collector.CollectBlocks(batch.OwningSymbol, batch.OperationBlocks);
                            return true;
                        });
                    }
                }

                new LimitsReport(context, state, store).Run();
            }
        }
    }
}
