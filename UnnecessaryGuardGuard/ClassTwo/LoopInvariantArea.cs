using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2001 (spec 4): a guard inside a loop body whose condition reads nothing the loop changes and has no side effect
    /// belongs before the loop. It reports in addition to UGG3001; an override of UGG3001 does not cover it.
    /// </summary>
    internal sealed class LoopInvariantArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        private static void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            using var p0 = Prof.Time("Loop.AnalyzeBlocks");
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree)
                    || block.SemanticModel is not { } model
                    || !block.DescendantsAndSelf().Any(operation => operation is ILoopOperation))
                {
                    continue;
                }

                ImmutableArray<GuardSite> guards;
                using (Prof.Time("Loop.Find"))
                {
                    (guards, _) = state.FindGuards(block, model, context.OwningSymbol);
                }
                foreach (var guard in guards)
                {
                    if (InnermostLoop(guard.Operation) is { } loop && IsInvariant(guard, loop))
                    {
                        state.Sink.Report(CreateDiagnostic(guard, loop), context.ReportDiagnostic);
                    }
                }
            }
        }

        /// <summary>The innermost loop whose body holds the operation, without leaving a lambda or local function.</summary>
        private static ILoopOperation? InnermostLoop(IOperation operation)
        {
            var child = operation;
            for (var parent = child.Parent; parent is not null; parent = child.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (parent is ILoopOperation loop && ReferenceEquals(loop.Body, child))
                {
                    return loop;
                }

                child = parent;
            }

            return null;
        }

        private static bool IsInvariant(GuardSite guard, ILoopOperation loop)
        {
            // A catch clause has no condition to read.
            if (guard.FireConditionParts.IsEmpty)
            {
                return false;
            }

            var reads = ConditionReads.Of(guard);
            if (!reads.IsPure)
            {
                return false;
            }

            var writes = LoopWrites.Of(loop);
            return !reads.Symbols.Any(writes.Writes)
                && !reads.ArrayElementTypes.Any(writes.WritesArrayElementOf)
                && !(reads.ReadsFieldOrProperty && writes.HasUnknownCall);
        }

        private static Diagnostic CreateDiagnostic(GuardSite guard, ILoopOperation loop)
        {
            var line = loop.Syntax.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
            return Diagnostic.Create(
                UggDescriptors.LoopInvariant,
                guard.Location,
                string.Format(
                    CultureInfo.InvariantCulture,
                    "This test doesn't depend on the loop. It belongs before the loop at line {0}.",
                    line));
        }
    }
}
