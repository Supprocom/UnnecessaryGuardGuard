using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Reports UGG8001, a main path that throws away all its work (<see cref="ThrownAwayWork"/>).</summary>
    internal sealed class ThrownAwayArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            state.EnsureOperationBlocksRegistered(context);

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            foreach (RecordedOperationBlockBatch batch in state.GetOrderedOperationBlockBatches())
            {
                if (batch.OwningSymbol is not IMethodSymbol method)
                {
                    continue;
                }

                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
                var seen = new HashSet<IOperation>();
                foreach (IOperation block in batch.OperationBlocks)
                {
                    if (!state.IsAnalyzed(block.Syntax.SyntaxTree))
                    {
                        continue;
                    }

                    // A block that has a parent is only a part of the body; judge the whole body instead.
                    IOperation body = block;
                    while (body.Parent is { } parent)
                    {
                        body = parent;
                    }

                    if (!seen.Add(body))
                    {
                        continue;
                    }

                    foreach (ThrownAwayExit exit in ThrownAwayWork.In(context.Compilation, method, body))
                    {
                        // Kept also when an override covers UGG8001: the exit is one finding.
                        state.MarkThrownAway(exit.Exit.SyntaxTree, exit.Narrowings);
                        state.Sink.Report(
                            Diagnostic.Create(
                                UggDescriptors.ThrownAwayWork,
                                exit.Exit.GetLocation(),
                                "[work thrown away] When elements of '" + exit.Collection.Name + "' differ here, this method leaves without doing any of its work, and nothing records it. "
                                + "Do the work for each element on its own, or make it visible: throw; or log it. Only if this branch really can't do any of these, explain it with '// UGG override: UGG8001' and Why:."),
                            context.ReportDiagnostic);
                    }
                }
            }
        }
    }
}
