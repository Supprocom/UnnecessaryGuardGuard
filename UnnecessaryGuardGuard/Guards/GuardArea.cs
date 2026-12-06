using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Reports UGG3001 for guards and UGG3002 for drops (spec 2.2, 2.3 and 5).</summary>
    internal sealed class GuardArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        private static void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            using var p0 = Prof.Time("Guard.AnalyzeBlocks");
            var owner = context.OwningSymbol;
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree) || block.SemanticModel is not { } model)
                {
                    continue;
                }

                if (owner is IMethodSymbol method && Boundaries.IsBoundary(method))
                {
                    state.Boundaries.TryAdd(method.ToDisplayString(), value: 0);
                }

                ImmutableArray<GuardSite> guards;
                ImmutableArray<DropSite> drops;
                using (Prof.Time("Guard.Find"))
                {
                    (guards, drops) = state.FindGuards(block, model, owner);
                }
                foreach (var guard in guards)
                {
                    if (!guard.Exempt)
                    {
                        state.Sink.Report(CreateGuardDiagnostic(guard), context.ReportDiagnostic);
                    }
                }

                foreach (var drop in drops)
                {
                    state.Sink.Report(CreateDropDiagnostic(drop), context.ReportDiagnostic);
                }
            }
        }

        private static string MemberName(ISymbol symbol) =>
            ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();

        private static Diagnostic CreateGuardDiagnostic(GuardSite guard)
        {
            var kindName = GuardKinds.Name(guard.Kind);
            var lines = GuardKinds.NeedsTrace(guard.Kind) ? "Guard:, From:, Not fixed there:, Proof:, Trace:" : "Guard:, From:, Not fixed there:, Proof:";
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = GuardKinds.RequiredLines(guard.Kind);
            properties[DiagnosticProperties.BaselineMember] = MemberName(guard.ContainingSymbol);
            properties[DiagnosticProperties.BaselineKind] = kindName;
            properties[DiagnosticProperties.BaselineConditionHash] = StableHash.OfCondition(guard.ConditionText);
            return Diagnostic.Create(
                UggDescriptors.GuardWithoutOverride,
                guard.Location,
                properties.ToImmutable(),
                $"This {kindName} guard needs its explanation: '// UGG override: UGG3001' with {lines}.");
        }

        private static Diagnostic CreateDropDiagnostic(DropSite drop)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = "Drop:;Trace:";
            properties[DiagnosticProperties.BaselineMember] = MemberName(drop.ContainingSymbol);
            properties[DiagnosticProperties.BaselineKind] = "drop";
            properties[DiagnosticProperties.BaselineConditionHash] = StableHash.OfCondition(drop.ConditionText);
            return Diagnostic.Create(
                UggDescriptors.DropWithoutOverride,
                drop.Location,
                properties.ToImmutable(),
                "This drop needs its explanation: '// UGG override: UGG3002' with Drop: and Trace:.");
        }
    }
}
