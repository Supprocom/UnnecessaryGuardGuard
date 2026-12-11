using System.Linq;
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
                        state.Sink.Report(CreateGuardDiagnostic(guard), context.ReportDiagnostic);
                    }
                }

                foreach (var drop in drops)
                {
                    state.Sink.Report(CreateDropDiagnostic(drop), context.ReportDiagnostic);
                }
            }
        }

        // The code that runs instead of the normal path: the exiting or writing branch of an if, a catch's header, or the
        // guard's own expression (a coalesce, a conditional, a clamp, a throw helper call).
        private static string DivertingCode(SyntaxNode node, bool divertsWhenFalse) => node switch
        {
            Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax statement =>
                SyntaxSnippet.Of(divertsWhenFalse ? statement.Else?.Statement ?? StatementAfter(statement) ?? statement.Statement : statement.Statement),
            Microsoft.CodeAnalysis.CSharp.Syntax.CatchClauseSyntax clause => clause.Declaration is { } declaration ? "catch (" + declaration.Type + ")" : "catch",
            _ => SyntaxSnippet.Of(node),
        };

        // The statement right after an if in its block: the failing side of a guard whose then-branch is the passing one.
        private static Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax? StatementAfter(Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax statement) =>
            statement.Parent is Microsoft.CodeAnalysis.CSharp.Syntax.BlockSyntax block
                ? block.Statements.ElementAtOrDefault(block.Statements.IndexOf(statement) + 1)
                : null;

        private static string MemberName(ISymbol symbol) =>
            ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();

        private static Diagnostic CreateGuardDiagnostic(GuardSite guard)
        {
            var kindName = GuardKinds.Name(guard.Kind);
            var lines = GuardKinds.NeedsTrace(guard.Kind) ? "Guard:, From:, Not fixed there:, Proof:, Trace:" : "Guard:, From:, Not fixed there:, Proof:";
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = GuardKinds.RequiredLines(guard.Kind);
            properties[DiagnosticProperties.SiteMember] = MemberName(guard.ContainingSymbol);
            properties[DiagnosticProperties.SiteKind] = kindName;
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(guard.ConditionText);
            properties[DiagnosticProperties.SiteCode] = DivertingCode(guard.Node, guard.FiresWhenConditionFalse);
            properties[DiagnosticProperties.SiteFailing] = guard.Columns.Failing;
            properties[DiagnosticProperties.SiteTrace] = guard.Columns.Trace;
            properties[DiagnosticProperties.SiteValue] = guard.Columns.Value;
            var id = GuardKinds.DiagnosticId(guard.Kind);
            var tier = DiagnosticIds.IsLoud(id) ? "[loud narrowing]" : "[silent narrowing]";
            return Diagnostic.Create(
                UggDescriptors.Find(id) ?? throw new System.Diagnostics.UnreachableException("Every narrowing ID has a descriptor."),
                guard.Location,
                properties.ToImmutable(),
                $"{tier} This {kindName} guard needs its explanation: '// UGG override: {id}' with {lines}.");
        }

        private static Diagnostic CreateDropDiagnostic(DropSite drop)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.RequiredLines] = "Drop:;Trace:";
            properties[DiagnosticProperties.SiteMember] = MemberName(drop.ContainingSymbol);
            properties[DiagnosticProperties.SiteKind] = "drop";
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(drop.ConditionText);
            properties[DiagnosticProperties.SiteCode] = DivertingCode(drop.Node, divertsWhenFalse: false);
            properties[DiagnosticProperties.SiteFailing] = drop.Columns.Failing;
            properties[DiagnosticProperties.SiteTrace] = drop.Columns.Trace;
            properties[DiagnosticProperties.SiteValue] = drop.Columns.Value;
            return Diagnostic.Create(
                UggDescriptors.DropWithoutOverride,
                drop.Location,
                properties.ToImmutable(),
                "[silent narrowing] This drop needs its explanation: '// UGG override: UGG3002' with Drop: and Trace:.");
        }
    }
}
