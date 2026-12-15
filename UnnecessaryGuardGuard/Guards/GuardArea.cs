using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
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

                if (state.HasBoundaryAttribute && owner is IMethodSymbol method && Boundaries.IsBoundary(method))
                {
                    state.Boundaries.TryAdd(method.ToDisplayString(), value: 0);
                }

                var found = state.FindAll(block, model, owner);
                foreach (var guard in found.NarrowingOnly.IsDefault ? found.Guards : found.Guards.AddRange(found.NarrowingOnly))
                {
                    var diagnostic = CreateGuardDiagnostic(guard);
                    if (guard.Columns.Reported && !guard.Exempt)
                    {
                        ReportTraceless(diagnostic, guard, state, context.ReportDiagnostic);
                    }
                    else
                    {
                        NotReported(diagnostic, guard.Columns, state);
                    }
                }

                foreach (var drop in found.Drops)
                {
                    var diagnostic = CreateDropDiagnostic(drop);
                    if (drop.Columns.Reported)
                    {
                        state.Sink.Report(diagnostic, context.ReportDiagnostic);
                    }
                    else
                    {
                        NotReported(diagnostic, drop.Columns, state);
                    }
                }

                foreach (var listed in found.Listed)
                {
                    NotReported(CreateListedDiagnostic(listed), listed.Columns, state);
                }
            }
        }

        // A traceless clamp waits for the end of the compilation, when the configuration types are known; the rest are reported now.
        private static void ReportTraceless(Diagnostic diagnostic, GuardSite guard, UggCompilationState state, System.Action<Diagnostic> report)
        {
            if (guard.Kind == GuardKind.Clamp)
            {
                state.PendingClamps.Enqueue(new PendingClamp(diagnostic, ClampedProperties(guard)));
            }
            else
            {
                state.Sink.Report(diagnostic, report);
            }
        }

        // The properties the clamped value reads: the first argument of Clamp, or the non-constant operand of a constant Min/Max.
        private static ImmutableArray<IPropertySymbol> ClampedProperties(GuardSite guard)
        {
            var operands = guard.Operation switch
            {
                IInvocationOperation invocation when string.Equals(invocation.TargetMethod.Name, "Clamp", System.StringComparison.Ordinal) && invocation.Arguments.Length >= 1 =>
                    new[] { invocation.Arguments[0].Value },
                IInvocationOperation invocation when invocation.Arguments.Length == 2
                    && invocation.Arguments[0].Value.ConstantValue.HasValue != invocation.Arguments[1].Value.ConstantValue.HasValue =>
                    invocation.Arguments.Select(argument => argument.Value).Where(value => !value.ConstantValue.HasValue),
                IConditionalOperation { Condition: var condition } => condition.DescendantsAndSelf(),
                _ => Enumerable.Empty<IOperation>(),
            };
            return operands
                .Where(operand => !operand.ConstantValue.HasValue)
                .SelectMany(operand => operand.DescendantsAndSelf())
                .OfType<IPropertyReferenceOperation>()
                .Select(reference => reference.Property)
                .ToImmutableArray();
        }

        // A narrowing that is not reported: traced, traced by its own meaning, an assertion or a dispatching arm. It is counted for
        // the summary and listed by ugg report --sites; no override covers it, so an override at it is stale (UGG3004).
        internal static void NotReported(Diagnostic diagnostic, SiteColumns columns, UggCompilationState state)
        {
            if (columns.Rule.StartsWith(TraceRule.TracedPrefix, System.StringComparison.Ordinal))
            {
                state.TracedCounts.AddOrUpdate(columns.Trace, 1, (_, count) => count + 1);
            }
            else if (string.Equals(columns.Rule, TraceRule.Assertion, System.StringComparison.Ordinal))
            {
                state.CountAssertion();
            }

            state.SiteObserver?.Invoke(new NarrowingSite(diagnostic, StatusOf(columns.Rule), columns.Rule));
        }

        private static string StatusOf(string rule) =>
            rule.StartsWith(TraceRule.TracedPrefix, System.StringComparison.Ordinal) ? "traced, not reported"
            : rule.StartsWith(TraceRule.OwnMeaningPrefix, System.StringComparison.Ordinal) ? "not reported: traced by its own meaning"
            : string.Equals(rule, TraceRule.Assertion, System.StringComparison.Ordinal) ? "assertion, not a guard"
            : "dispatch, not a guard";

        private static Diagnostic CreateListedDiagnostic(ListedSite site)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.SiteMember] = MemberName(site.ContainingSymbol);
            properties[DiagnosticProperties.SiteKind] = GuardKinds.Name(site.Kind);
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(site.ConditionText);
            properties[DiagnosticProperties.SiteCode] = DivertingCode(site.Node, divertsWhenFalse: false);
            properties[DiagnosticProperties.SiteFailing] = site.Columns.Failing;
            properties[DiagnosticProperties.SiteTrace] = site.Columns.Trace;
            properties[DiagnosticProperties.SiteValue] = site.Columns.Value;
            properties[DiagnosticProperties.SiteRule] = site.Columns.Rule;
            return Diagnostic.Create(
                UggDescriptors.Find(GuardKinds.DiagnosticId(site.Kind)) ?? throw new System.Diagnostics.UnreachableException("Every narrowing ID has a descriptor."),
                site.Location,
                properties.ToImmutable(),
                "This site is listed, not reported.");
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
            properties[DiagnosticProperties.SiteRule] = guard.Columns.Rule;
            if (guard.Columns.CapReached)
            {
                properties[DiagnosticProperties.SiteCapReached] = "true";
            }

            var id = GuardKinds.DiagnosticId(guard.Kind);
            if (guard.Columns.UnprovenMaybe)
            {
                properties[DiagnosticProperties.UnprovenMaybe] = "true";
                return Diagnostic.Create(
                    UggDescriptors.For(id, DiagnosticSeverity.Info),
                    guard.Location,
                    properties.ToImmutable(),
                    $"[silent narrowing] This {kindName} guard may narrow silently under an unchecked assumption; consider whether '// UGG override: {id}' with {lines} is needed. [draft text]");
            }

            return Diagnostic.Create(
                UggDescriptors.Find(id) ?? throw new System.Diagnostics.UnreachableException("Every narrowing ID has a descriptor."),
                guard.Location,
                properties.ToImmutable(),
                $"[silent narrowing] This {kindName} guard needs its explanation: '// UGG override: {id}' with {lines}.");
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
            properties[DiagnosticProperties.SiteRule] = drop.Columns.Rule;
            if (drop.Columns.UnprovenMaybe)
            {
                properties[DiagnosticProperties.UnprovenMaybe] = "true";
                return Diagnostic.Create(
                    UggDescriptors.For(DiagnosticIds.DropWithoutOverride, DiagnosticSeverity.Info),
                    drop.Location,
                    properties.ToImmutable(),
                    "[silent narrowing] This loop exit may drop elements silently if the sequence holds inputs; consider whether '// UGG override: UGG3002' with Drop: and Trace: is needed. [draft text]");
            }

            return Diagnostic.Create(
                UggDescriptors.DropWithoutOverride,
                drop.Location,
                properties.ToImmutable(),
                "[silent narrowing] This drop needs its explanation: '// UGG override: UGG3002' with Drop: and Trace:.");
        }
    }
}
