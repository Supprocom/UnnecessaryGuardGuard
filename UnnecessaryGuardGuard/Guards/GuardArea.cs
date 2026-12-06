using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Reports UGG3101-UGG3106 for guards (by kind) and UGG3002 for drops (spec 2.2, 2.3 and 5).</summary>
    internal sealed class GuardArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        private static void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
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

                var (guards, drops) = state.FindGuards(block, model, owner);
                foreach (var guard in guards)
                {
                    if (!guard.Exempt)
                    {
                        state.Sink.Report(CreateGuardDiagnostic(guard, state.Build.NarrowingLocked), context.ReportDiagnostic);
                    }
                }

                foreach (var drop in drops)
                {
                    state.Sink.Report(CreateDropDiagnostic(drop, state.Build.NarrowingLocked), context.ReportDiagnostic);
                }
            }
        }

        private static string MemberName(ISymbol symbol) =>
            ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();

        private static Diagnostic CreateGuardDiagnostic(GuardSite guard, bool locked)
        {
            var kindName = GuardKinds.Name(guard.Kind);
            var lines = GuardKinds.NeedsTrace(guard.Kind) ? "Guard:, From:, Not fixed there:, Proof:, Trace:" : "Guard:, From:, Not fixed there:, Proof:";
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = GuardKinds.RequiredLines(guard.Kind);
            properties[DiagnosticProperties.BaselineMember] = MemberName(guard.ContainingSymbol);
            properties[DiagnosticProperties.BaselineKind] = kindName;
            properties[DiagnosticProperties.BaselineConditionHash] = StableHash.OfCondition(guard.ConditionText);
            var id = GuardKinds.DiagnosticId(guard.Kind);
            var tier = DiagnosticIds.IsLoud(id) ? "[loud narrowing]" : "[silent narrowing]";
            return Diagnostic.Create(
                UggDescriptors.ForNarrowing(id, locked),
                guard.Location,
                properties.ToImmutable(),
                $"{tier} This {kindName} guard needs its explanation: '// UGG override: {id}' with {lines}.");
        }

        private static Diagnostic CreateDropDiagnostic(DropSite drop, bool locked)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = "Drop:;Trace:";
            properties[DiagnosticProperties.BaselineMember] = MemberName(drop.ContainingSymbol);
            properties[DiagnosticProperties.BaselineKind] = "drop";
            properties[DiagnosticProperties.BaselineConditionHash] = StableHash.OfCondition(drop.ConditionText);
            return Diagnostic.Create(
                UggDescriptors.ForNarrowing(DiagnosticIds.DropWithoutOverride, locked),
                drop.Location,
                properties.ToImmutable(),
                "[silent narrowing] This drop needs its explanation: '// UGG override: UGG3002' with Drop: and Trace:.");
        }
    }
}
