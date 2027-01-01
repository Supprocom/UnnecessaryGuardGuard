using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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
            state.EnsureOperationBlocksRegistered(context);

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            var batches = state.GetOrderedOperationBlockBatches();
            if (batches.Count == 0)
            {
                return;
            }

            _ = ProgramIndex.InParallel(batches, batch => PrecomputeBatch(batch, state));
            for (int i = 0; i < batches.Count; i++)
            {
                EmitBatch(batches[i], state, context.ReportDiagnostic);
            }
        }

        private static bool PrecomputeBatch(RecordedOperationBlockBatch batch, UggCompilationState state)
        {
            using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
            using var dials = state.Dials.Enter();
            foreach (IOperation block in batch.OperationBlocks)
            {
                if (state.IsAnalyzed(block.Syntax.SyntaxTree)
                    && block.SemanticModel is { } model
                    && (!state.IsTestProjectOnly || HasPotentialTestSkipOrSwallow(block.Syntax)))
                {
                    _ = state.FindAll(block, model, batch.OwningSymbol);
                }
            }

            return true;
        }

        private static void EmitBatch(RecordedOperationBlockBatch batch, UggCompilationState state, System.Action<Diagnostic> reportDiagnostic)
        {
            ISymbol owner = batch.OwningSymbol;
            using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
            using var dials = state.Dials.Enter();
            foreach (var block in batch.OperationBlocks)
            {
                if (state.IsAnalyzed(block.Syntax.SyntaxTree) && block.SemanticModel is { } model)
                {
                    EmitAnalyzedBlock(block, model, owner, state, reportDiagnostic);
                }
            }
        }

        private static void EmitAnalyzedBlock(
            IOperation block,
            SemanticModel model,
            ISymbol owner,
            UggCompilationState state,
            System.Action<Diagnostic> reportDiagnostic)
        {
            if (state.IsTestProjectOnly)
            {
                EmitTestProjectBlock(block, model, owner, state, reportDiagnostic);
                return;
            }

            if (state.HasBoundaryAttribute && owner is IMethodSymbol method && Boundaries.IsBoundary(method))
            {
                state.Boundaries.TryAdd(method.ToDisplayString(), value: 0);
            }

            var found = state.FindAll(block, model, owner);
            foreach (var guard in found.NarrowingOnly.IsDefault ? found.Guards : found.Guards.AddRange(found.NarrowingOnly))
            {
                if (guard.Columns.Reported && !guard.Exempt)
                {
                    ReportTraceless(CreateGuardDiagnostic(guard), guard, state, reportDiagnostic);
                }
                else
                {
                    CountNotReported(guard.Columns, state);
                    if (state.SiteObserver is { } guardObserver)
                    {
                        guardObserver(new NarrowingSite(CreateGuardDiagnostic(guard), StatusOf(guard.Columns.Rule), guard.Columns.Rule));
                    }
                }
            }

            foreach (var drop in found.Drops)
            {
                if (drop.Columns.Reported)
                {
                    state.Sink.Report(CreateDropDiagnostic(drop), reportDiagnostic);
                }
                else
                {
                    CountNotReported(drop.Columns, state);
                    if (state.SiteObserver is { } dropObserver)
                    {
                        dropObserver(new NarrowingSite(CreateDropDiagnostic(drop), StatusOf(drop.Columns.Rule), drop.Columns.Rule));
                    }
                }
            }

            foreach (var listed in found.Listed)
            {
                CountNotReported(listed.Columns, state);
                if (state.SiteObserver is { } listedObserver)
                {
                    listedObserver(new NarrowingSite(CreateListedDiagnostic(listed), StatusOf(listed.Columns.Rule), listed.Columns.Rule));
                }
            }
        }

        private static void EmitTestProjectBlock(
            IOperation block,
            SemanticModel model,
            ISymbol owner,
            UggCompilationState state,
            Action<Diagnostic> reportDiagnostic)
        {
            var earlyExits = owner is IMethodSymbol method
                ? TestProjectEarlyExits.Find(block, method, state)
                : ImmutableArray<TestProjectEarlyExitSite>.Empty;
            HashSet<SyntaxNode>? handledIfs = null;
            if (!earlyExits.IsEmpty)
            {
                handledIfs = new HashSet<SyntaxNode>();
                foreach (var exit in earlyExits)
                {
                    handledIfs.Add(exit.Syntax);
                    EmitTestProjectDiagnostic(CreateEarlyExitDiagnostic(exit, owner), isInfo: false, state, reportDiagnostic);
                }
            }

            if (HasPotentialTestSkipOrSwallow(block.Syntax))
            {
                var found = state.FindAll(block, model, owner);
                foreach (var guard in found.NarrowingOnly.IsDefault ? found.Guards : found.Guards.AddRange(found.NarrowingOnly))
                {
                    if (guard.Kind is GuardKind.Skip or GuardKind.Swallow
                        && (guard.Kind != GuardKind.Skip || handledIfs is null || !handledIfs.Contains(guard.Node)))
                    {
                        // A site that is found but not reported still takes its override, so the override is not called stale.
                        var silent = !guard.Columns.Reported || guard.Exempt || guard.Columns.UnprovenMaybe;
                        EmitTestProjectDiagnostic(CreateGuardDiagnostic(guard), isInfo: silent, state, reportDiagnostic);
                    }
                }
            }
        }

        private static void EmitTestProjectDiagnostic(
            Diagnostic diagnostic,
            bool isInfo,
            UggCompilationState state,
            Action<Diagnostic> reportDiagnostic)
        {
            var belowWarning = isInfo
                || state.Sink.EffectiveSeverity(diagnostic) is not { } severity
                || severity < DiagnosticSeverity.Warning;
            if (belowWarning)
            {
                _ = state.Sink.TryCoverOnly(diagnostic);
            }
            else
            {
                _ = state.Sink.Report(diagnostic, reportDiagnostic);
            }
        }

        private static Diagnostic CreateEarlyExitDiagnostic(TestProjectEarlyExitSite exit, ISymbol owner)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(StringComparer.Ordinal);
            properties[DiagnosticProperties.SiteMember] = MemberName(owner);
            properties[DiagnosticProperties.SiteKind] = GuardKinds.Name(GuardKind.Skip);
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(exit.Syntax.Condition.ToString());
            properties[DiagnosticProperties.SiteCode] = DivertingCode(exit.Syntax, DivertsInElse(exit.Syntax));
            properties[DiagnosticProperties.SiteFailing] = "unknown";
            properties[DiagnosticProperties.SiteTrace] = "none";
            properties[DiagnosticProperties.SiteChain] = string.Empty;
            properties[DiagnosticProperties.SiteValue] = "none";
            properties[DiagnosticProperties.SiteRule] = TraceRule.TracelessPrefix + "test-early-exit";
            return Diagnostic.Create(
                UggDescriptors.SkipWithoutOverride,
                exit.Location,
                properties.ToImmutable(),
                exit.IsContinue ? TestProjectEarlyExits.ContinueMessage : TestProjectEarlyExits.ReturnMessage);
        }

        private static bool HasPotentialTestSkipOrSwallow(SyntaxNode syntax)
        {
            bool hasForEach = false;
            bool hasWhere = false;
            foreach (var node in syntax.DescendantNodesAndSelf())
            {
                if (node is IfStatementSyntax or CatchClauseSyntax or SwitchStatementSyntax or SwitchExpressionSyntax or WhereClauseSyntax)
                {
                    return true;
                }

                if (node is ForEachStatementSyntax)
                {
                    hasForEach = true;
                }
                else if (node is SimpleNameSyntax { Identifier.ValueText: nameof(Enumerable.Where) })
                {
                    hasWhere = true;
                }

                if (hasForEach && hasWhere)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool DivertsInElse(IfStatementSyntax statement) =>
            statement.Else is { Statement: var elseBranch }
            && !IsBareEarlyExitBranchSyntax(statement.Statement)
            && IsBareEarlyExitBranchSyntax(elseBranch);

        private static bool IsBareEarlyExitBranchSyntax(StatementSyntax branch)
        {
            var last = branch is BlockSyntax block
                ? (block.Statements.Count > 0 ? block.Statements[block.Statements.Count - 1] : null)
                : branch;
            if (last is not (ReturnStatementSyntax or ContinueStatementSyntax))
            {
                return false;
            }

            foreach (var node in branch.DescendantNodes())
            {
                if (node is InvocationExpressionSyntax
                    or ObjectCreationExpressionSyntax
                    or ImplicitObjectCreationExpressionSyntax
                    or AwaitExpressionSyntax
                    or ThrowStatementSyntax
                    or ThrowExpressionSyntax)
                {
                    return false;
                }
            }

            return true;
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
            // UGG override: UGG7001
            // Why: the source of the 2 is the binary clamp shape (`Math.Min(a, b)` / `Math.Max(a, b)`), where one of the two arguments is constant and the other is the clamped expression.
            var operands = guard.Operation switch
            {
                IInvocationOperation invocation when ClampCalls.IsClamp(invocation) && invocation.Arguments is [var clampValue, ..] =>
                    new[] { clampValue.Value },
                IInvocationOperation invocation when invocation.Arguments is [var firstOperand, var secondOperand]
                    && firstOperand.Value.ConstantValue.HasValue != secondOperand.Value.ConstantValue.HasValue =>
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
            CountNotReported(columns, state);
            state.SiteObserver?.Invoke(new NarrowingSite(diagnostic, StatusOf(columns.Rule), columns.Rule));
        }

        private static void CountNotReported(SiteColumns columns, UggCompilationState state)
        {
            if (columns.Rule.StartsWith(TraceRule.TracedPrefix, System.StringComparison.Ordinal))
            {
                state.TracedCounts.AddOrUpdate(columns.Trace, 1, (_, count) => count + 1);
            }
            else if (string.Equals(columns.Rule, TraceRule.Assertion, System.StringComparison.Ordinal))
            {
                state.CountAssertion();
            }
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
            properties[DiagnosticProperties.SiteChain] = site.Columns.Chain?.ToString() ?? string.Empty;
            properties[DiagnosticProperties.SiteValue] = site.Columns.Value;
            properties[DiagnosticProperties.SiteRule] = site.Columns.Rule;
            properties[DiagnosticProperties.SiteFlow] = site.Columns.TraceVia;
            return Diagnostic.Create(
                DescriptorOf(GuardKinds.DiagnosticId(site.Kind)),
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

        private const string FixList = "throw; or log it; or count it or store the reason, and print, log or throw on that";

        private static string MethodNameOf(ISymbol symbol) => ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).Name;

        private static string NounOf(SyntaxNode node, GuardKind kind) => kind == GuardKind.Swallow || node is Microsoft.CodeAnalysis.CSharp.Syntax.CatchClauseSyntax
            ? "catch"
            : node is Microsoft.CodeAnalysis.CSharp.Syntax.SwitchSectionSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.SwitchExpressionArmSyntax ? "branch" : "check";

        // The Info text of a narrowing UGG can't show is a loss. One method chooses the form: (a) when the trace could not be followed
        // and it was a count, (b) otherwise. Form (c) has no source of its own yet.
        internal static string InfoText(string noun, string id, string? method, LoudSinkOutcome? unproven)
        {
            // The ending names the one line an override needs.
            const string Ending = " Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: ";
            if (unproven is { Kind: UnprovenKind.Call } call)
            {
                var goesTo = "the failure goes to " + CalleeName(call.Callee) + ", which "
                    + (call.Reason == UnprovenReason.SomePaths ? "logs only on some paths" : "UGG can't see into");
                return "[silent narrowing] UGG can't tell whether this " + noun + " leaves a record, because " + goesTo + "." + Ending + id + "' with Why:.";
            }

            if (unproven is { Kind: UnprovenKind.Count } count)
            {
                var because = count.Reason == UnprovenReason.HopCap
                    ? "the count passes through more than " + AnalysisLimits.Current.CrossMethodDepth.ToString(System.Globalization.CultureInfo.InvariantCulture) + " calls"
                    : "the count is passed to " + CalleeName(count.Callee) + ", which UGG can't see into";
                return "[silent narrowing] UGG can't tell whether this " + noun + " leaves a record, because " + because + "." + Ending + id + "' with Why:.";
            }

            if (unproven is { Kind: UnprovenKind.Throw } thrown)
            {
                return "[silent narrowing] UGG can't tell whether this " + noun + " throws: " + CalleeName(thrown.Callee) + " throws on some paths only." + Ending + id + "' with Why:.";
            }

            var answer = method is null ? "." : ": it may be " + method + "'s own answer, as this shape often is.";
            return "[silent narrowing] Nothing records this " + noun + ", but UGG can't show that anything is lost" + answer + Ending + id + "' with Why:.";
        }

        private static string CalleeName(IMethodSymbol? callee) =>
            callee is null ? "a call" : callee.ContainingType is { } type ? type.Name + "." + callee.Name : callee.Name;

        // The Warning text of each narrowing; null when the site has no words for what it replaces or clamps (today's text stands).
        internal static string? WarningText(GuardKind kind, bool switchForm, string? phrase, string id, string? oneSided = null, bool undocumentedFilter = false)
        {
            // The ending names the one line an override needs.
            string Override(string until) => " Only if " + until + ", explain it with '// UGG override: " + id + "' and Why:.";
            switch (kind)
            {
                case GuardKind.Replace when phrase is not null && switchForm:
                    return "[silent narrowing] Every value this switch doesn't list gets " + phrase + " and nothing records it. If the listed cases are all that can arrive, list the rest by name and make the default throw UnreachableException. Otherwise make it visible: " + FixList + "." + Override("it really can't");
                case GuardKind.Replace when phrase is not null:
                    return "[silent narrowing] When this check fails, " + phrase + " takes the tested value's place and nothing records it. Make the failure visible: " + FixList + "." + Override("this branch really can't do any of these");
                case GuardKind.Clamp when phrase is not null:
                    return "[silent narrowing] A value outside " + phrase + " is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: " + FixList + "." + Override("it really can't");
                case GuardKind.Clamp when oneSided is not null:
                    return "[silent narrowing] A value " + oneSided + " is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: " + FixList + "." + Override("it really can't");
                case GuardKind.Skip when undocumentedFilter:
                    return "[silent narrowing] When this check fails, the element is left out of the result and nothing says so. If picking these elements is what this method is for, say that in its XML documentation (a `<summary>`). Otherwise make it visible: " + FixList + "." + Override("this branch really can't do any of these");
                case GuardKind.Skip:
                    return "[silent narrowing] When this check fails, the input is passed over and nothing records it. Make it visible: " + FixList + "." + Override("this branch really can't do any of these");
                case GuardKind.Swallow:
                    return "[silent narrowing] This catch ends normally and nothing records the exception. Rethrow it; or log it; or count it or store it, and print, log or throw on that." + Override("this catch really can't do any of these");
                default:
                    return null;
            }
        }

        private static DiagnosticDescriptor DescriptorOf(string id) =>
            string.Equals(id, DiagnosticIds.RefuseWithoutOverride, System.StringComparison.Ordinal)
                ? UggDescriptors.ListedRefuse
                : UggDescriptors.Find(id) ?? throw new System.Diagnostics.UnreachableException("Every narrowing ID has a descriptor.");

        private static Diagnostic CreateGuardDiagnostic(GuardSite guard)
        {
            var kindName = GuardKinds.Name(guard.Kind);
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.SiteMember] = MemberName(guard.ContainingSymbol);
            properties[DiagnosticProperties.SiteKind] = kindName;
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(guard.ConditionText);
            properties[DiagnosticProperties.SiteCode] = DivertingCode(guard.Node, guard.FiresWhenConditionFalse);
            properties[DiagnosticProperties.SiteFailing] = guard.Columns.Failing;
            properties[DiagnosticProperties.SiteTrace] = guard.Columns.Trace;
            properties[DiagnosticProperties.SiteChain] = guard.Columns.Chain?.ToString() ?? string.Empty;
            properties[DiagnosticProperties.SiteValue] = guard.Columns.Value;
            properties[DiagnosticProperties.SiteRule] = guard.Columns.Rule;
            if (guard.Columns.Root is not null)
            {
                properties[DiagnosticProperties.SiteRoot] = guard.Columns.Root;
            }

            properties[DiagnosticProperties.SiteFlow] = guard.Columns.TraceVia;
            if (guard.Columns.CapReached)
            {
                properties[DiagnosticProperties.SiteCapReached] = "true";
            }

            var id = GuardKinds.DiagnosticId(guard.Kind);
            if (!guard.Columns.Reported || guard.Exempt)
            {
                return Diagnostic.Create(
                    DescriptorOf(id),
                    guard.Location,
                    properties.ToImmutable(),
                    "This site is listed, not reported.");
            }

            if (guard.Columns.UnprovenMaybe)
            {
                properties[DiagnosticProperties.UnprovenMaybe] = "true";
                return Diagnostic.Create(
                    UggDescriptors.For(id, DiagnosticSeverity.Info),
                    guard.Location,
                    properties.ToImmutable(),
                    InfoText(NounOf(guard.Node, guard.Kind), id, AnswerOf(guard.ContainingSymbol, guard.Operation), guard.Columns.TraceUnproven));
            }

            // A catch that loses the exception is a warning, in the swallow's words, however its handler ends and whatever the kind's
            // own default severity is.
            if (guard.Columns.LosesException)
            {
                return Diagnostic.Create(
                    UggDescriptors.For(id, DiagnosticSeverity.Warning),
                    guard.Location,
                    properties.ToImmutable(),
                    WarningText(GuardKind.Swallow, switchForm: false, phrase: null, id) ?? throw new System.Diagnostics.UnreachableException("A swallow has a Warning."));
            }

            return Diagnostic.Create(
                DescriptorOf(id),
                guard.Location,
                properties.ToImmutable(),
                WarningText(guard.Kind, guard.Node is Microsoft.CodeAnalysis.CSharp.Syntax.SwitchSectionSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.SwitchExpressionArmSyntax, guard.Columns.Phrase, id, guard.Columns.OneSided, guard.Columns.UndocumentedFilter) ?? throw new System.Diagnostics.UnreachableException("Only a replace by a hardcoded default and a skip over the method's own constants are reported as Warnings."));
        }

        // The method's name where it has an answer to give: a value it returns, an out or ref parameter, or a collection it was given and fills.
        // Null for a method with none (void, a plain Task or ValueTask, a constructor, a setter, an event accessor).
        private static string? AnswerOf(ISymbol containing, IOperation site)
        {
            if (containing is not IMethodSymbol method)
            {
                return MethodNameOf(containing);
            }

            if (method.MethodKind is MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.PropertySet or MethodKind.EventAdd or MethodKind.EventRemove)
            {
                return null;
            }

            var returns = !method.ReturnsVoid
                && !(method.ReturnType is INamedTypeSymbol { IsGenericType: false, Name: "Task" or "ValueTask" } task && string.Equals(task.ContainingNamespace?.ToDisplayString(), "System.Threading.Tasks", System.StringComparison.Ordinal));
            if (returns || method.Parameters.Any(parameter => parameter.RefKind is RefKind.Out or RefKind.Ref))
            {
                return MethodNameOf(containing);
            }

            var root = site;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => call.Instance is IParameterReferenceOperation && CollectionStores.IsStore(call))
                ? MethodNameOf(containing)
                : null;
        }

        private static Diagnostic CreateDropDiagnostic(DropSite drop)
        {
            var properties = ImmutableDictionary.CreateBuilder<string, string?>(System.StringComparer.Ordinal);
            properties[DiagnosticProperties.SiteMember] = MemberName(drop.ContainingSymbol);
            properties[DiagnosticProperties.SiteKind] = "drop";
            properties[DiagnosticProperties.SiteConditionHash] = StableHash.OfCondition(drop.ConditionText);
            properties[DiagnosticProperties.SiteCode] = DivertingCode(drop.Node, divertsWhenFalse: false);
            properties[DiagnosticProperties.SiteFailing] = drop.Columns.Failing;
            properties[DiagnosticProperties.SiteTrace] = drop.Columns.Trace;
            properties[DiagnosticProperties.SiteChain] = drop.Columns.Chain?.ToString() ?? string.Empty;
            properties[DiagnosticProperties.SiteValue] = drop.Columns.Value;
            properties[DiagnosticProperties.SiteRule] = drop.Columns.Rule;
            if (drop.Columns.UnprovenMaybe)
            {
                properties[DiagnosticProperties.UnprovenMaybe] = "true";
                return Diagnostic.Create(
                    UggDescriptors.For(DiagnosticIds.DropWithoutOverride, DiagnosticSeverity.Info),
                    drop.Location,
                    properties.ToImmutable(),
                    InfoText("loop exit", DiagnosticIds.DropWithoutOverride, AnswerOf(drop.ContainingSymbol, drop.Operation), drop.Columns.TraceUnproven));
            }

            return Diagnostic.Create(
                UggDescriptors.DropWithoutOverride,
                drop.Location,
                properties.ToImmutable(),
                "[silent narrowing] When this condition holds, " + (drop.LeavesTheMethod ? "the input" : "the loop's current element") + " is passed over and nothing records it. Make it visible: " + FixList + ". Only if this branch really can't, explain it with '// UGG override: UGG3002' and Why:.");
        }
    }
}
