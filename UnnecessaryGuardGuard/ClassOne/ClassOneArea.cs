using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// UGG1001, UGG1002 and UGG1003 (spec section 3): a part of a guard's fire condition that never fires, or is
    /// covered by a later check. The facts come from the engine, built only for member bodies that hold guards. Exempt
    /// guards are proven too. A body whose iteration did not converge, a guard that runs out of budget and a guard whose
    /// shape is not understood give no finding.
    /// </summary>
    internal sealed class ClassOneArea : UggArea
    {
        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        private static void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            if (context.OwningSymbol is not IMethodSymbol)
            {
                return;
            }

            using var dials = state.Dials.Enter();
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree) || block.SemanticModel is not { } model)
                {
                    continue;
                }

                var (guards, _) = state.FindGuards(block, model, context.OwningSymbol);
                if (guards.IsEmpty)
                {
                    continue;
                }

                AnalyzeGuards(context, state, block, guards);
            }
        }

        private static void AnalyzeGuards(OperationBlockAnalysisContext context, UggCompilationState state, IOperation block, ImmutableArray<GuardSite> guards)
        {
            IOperation top = block;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            Dictionary<IOperation, GuardSite> statementGuards = StatementGuardsOf(guards);
            var engines = new Dictionary<EngineKey, MethodFacts?>();
            var assumedEngines = new Dictionary<EngineKey, MethodFacts?>();
            var closedEngines = new Dictionary<EngineKey, MethodFacts?>();

            // A finding does not block the later guards of the body. The user may delete what the finding names, and a later
            // proof may rest on the facts that guard established, or be the very check that covers it. So each later guard is
            // judged as if every guard reported before it, in the same function, were already deleted: the facts of its
            // function are made with those checks taken out. It is reported only if it is still unnecessary then.
            var removed = new Dictionary<IOperation, List<TextSpan>>();
            foreach (GuardSite guard in guards)
            {
                IOperation function = EnclosingFunction(guard.Operation) ?? top;
                if (!CanAnalyzeGuard(guard, out ImmutableArray<FirePart> parts))
                {
                    continue;
                }

                removed.TryGetValue(function, out List<TextSpan>? removedSpans);
                var key = new EngineKey(function, removedSpans?.Count ?? 0);
                if (!engines.TryGetValue(key, out MethodFacts? facts))
                {
                    facts = CreateFacts(function, context.OwningSymbol, state, state.ProofMode, removedSpans);
                    engines[key] = facts;
                }

                if (facts is null)
                {
                    continue;
                }

                ImmutableArray<ClassOneFinding> findings = AnalyzeParts(facts, guard, parts, statementGuards);
                int reportedCount = ReportFindings(findings, guard, state, context.ReportDiagnostic);

                if (findings.IsEmpty && state.ProofMode == RouteMode.Strict)
                {
                    bool reportedInfo = state.Facts.Routes.HasUnresolved
                        && ReportPotentiallyNecessary(context, state, guard, parts, key, removedSpans, assumedEngines, statementGuards);
                    if (!reportedInfo && state.Facts.HasClosedEntryCandidate(facts.Queried))
                    {
                        ReportEntriesClosedInfo(context, state, guard, parts, key, removedSpans, closedEngines, statementGuards);
                    }
                }

                if (reportedCount > 0)
                {
                    NoteRemoved(removed, function, guard);
                    if (reportedCount == parts.Length)
                    {
                        state.MarkClassOneGuard(guard.Location);
                    }
                }
            }
        }

        private static Dictionary<IOperation, GuardSite> StatementGuardsOf(ImmutableArray<GuardSite> guards)
        {
            var statementGuards = new Dictionary<IOperation, GuardSite>();
            foreach (GuardSite guard in guards)
            {
                if (GuardScope.StatementOf(guard) is { } statement)
                {
                    statementGuards[statement] = guard;
                }
            }

            return statementGuards;
        }

        private static int ReportFindings(
            ImmutableArray<ClassOneFinding> findings,
            GuardSite guard,
            UggCompilationState state,
            System.Action<Diagnostic> report)
        {
            int reportedCount = 0;
            foreach (ClassOneFinding finding in findings)
            {
                if (!state.Sink.Report(CreateDiagnostic(finding), report))
                {
                    reportedCount++;
                    if (guard.Kind != GuardKind.Clamp)
                    {
                        state.MarkClassOnePart(finding.Syntax.GetLocation());
                    }
                }
            }

            return reportedCount;
        }

        // Prove(guard, AssumeUnresolvedMiss): a guard that no fact proves unnecessary because a route whose target cannot be resolved may reach
        // what the proof needs, but that the same proof finds unnecessary when those routes are taken to miss, is considered potentially
        // necessary: an Info names the routes the proof rested on. A guard no fact proves stays silent.
        private static bool ReportPotentiallyNecessary(
            OperationBlockAnalysisContext context,
            UggCompilationState state,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            Dictionary<EngineKey, MethodFacts?> assumedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            if (!assumedEngines.TryGetValue(key, out MethodFacts? assumedFacts))
            {
                assumedFacts = CreateFacts(key.Function, context.OwningSymbol, state, RouteMode.AssumeUnresolvedMiss, removedSpans);
                assumedEngines[key] = assumedFacts;
            }

            if (assumedFacts is null)
            {
                return false;
            }

            ImmutableArray<ClassOneFinding> assumed = AnalyzeParts(assumedFacts, guard, parts, statementGuards);
            if (assumed.IsEmpty)
            {
                return false;
            }

            IReadOnlyList<RouteSite> sites = state.FactsFor(RouteMode.AssumeUnresolvedMiss).UnresolvedConsulted(assumedFacts.Queried);
            if (sites.Count == 0)
            {
                return false;
            }

            string routes = string.Join(", and ", sites.Select(site => site.DescribeUnresolved()).Distinct(System.StringComparer.Ordinal));
            foreach (ClassOneFinding finding in assumed)
            {
                string text = "Guard " + finding.Part.Text + " here is considered potentially necessary because " + routes
                    + " and may be unnecessary; consider if " + routes + " is intended.";
                state.Sink.Report(Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), text), context.ReportDiagnostic);
            }

            return true;
        }

        private static void ReportEntriesClosedInfo(
            OperationBlockAnalysisContext context,
            UggCompilationState state,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            EngineKey key,
            IReadOnlyList<TextSpan>? removedSpans,
            Dictionary<EngineKey, MethodFacts?> closedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            if (!closedEngines.TryGetValue(key, out MethodFacts? closedFacts))
            {
                closedFacts = CreateFacts(key.Function, context.OwningSymbol, state, RouteMode.AssumeEntriesClosed, removedSpans);
                closedEngines[key] = closedFacts;
            }

            if (closedFacts is null)
            {
                return;
            }

            ImmutableArray<ClassOneFinding> closed = AnalyzeParts(closedFacts, guard, parts, statementGuards);
            if (closed.IsEmpty)
            {
                return;
            }

            IReadOnlyList<string> reasons = state.Facts.OpenEntriesConsulted(closedFacts.Queried, state.FactsFor(RouteMode.AssumeEntriesClosed));
            if (reasons.Count == 0)
            {
                return;
            }

            string entries = string.Join(", and ", reasons);
            foreach (ClassOneFinding finding in closed)
            {
                string text = "Guard " + finding.Part.Text + " here is considered potentially necessary because " + entries
                    + " and may be unnecessary; consider if " + entries + " is intended.";
                state.Sink.Report(Diagnostic.Create(UggDescriptors.PotentiallyNecessary, finding.Syntax.GetLocation(), text), context.ReportDiagnostic);
            }
        }

        private static bool CanAnalyzeGuard(GuardSite guard, out ImmutableArray<FirePart> parts)
        {
            parts = FireParts.Build(guard);
            return !parts.IsEmpty && PartsAreSafe(parts, guard.ThrowHelper is not null);
        }

        private static ImmutableArray<ClassOneFinding> AnalyzeParts(
            MethodFacts facts,
            GuardSite guard,
            ImmutableArray<FirePart> parts,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            FactState? start = facts.FactsBefore(guard.Operation);
            if (start is null)
            {
                return ImmutableArray<ClassOneFinding>.Empty;
            }

            return GuardProof.Run(facts, new GuardScope(guard, parts, statementGuards), start);
        }

        // The proof tests each part in the state before the guard, as if every part were a value of that state. That holds
        // when no part writes anything, and, when there is more than one part, when no part calls code that could change a
        // field or an element before the next part is read.
        private static bool PartsAreSafe(ImmutableArray<FirePart> parts, bool isHelperCall)
        {
            foreach (FirePart part in parts)
            {
                foreach (IOperation node in part.Source.DescendantsAndSelf().Where(node => !(isHelperCall && ReferenceEquals(node, part.Source))))
                {
                    bool writes = node is IAssignmentOperation or IIncrementOrDecrementOperation or IDeconstructionAssignmentOperation or IAwaitOperation
                        || node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out };
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the meaning of "another part": a killing call (one that writes state) only matters to a part when the fire has a second part to be hurt by it, so the number is the first part itself; the count is parts.Length of this fire, and no symbol or API gives that fact.
                    if (writes || (parts.Length > 1 && FactCalls.IsKillingCall(node)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static IOperation? EnclosingFunction(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return parent;
                }
            }

            return null;
        }

        // The condition of a guard, whose branch the facts leave out when the guard is taken as deleted: the condition of an if, the
        // whole expression of a coalesce, a conditional or a call.
        private static TextSpan RemovedConditionSpan(GuardSite guard) =>
            guard.Node is IfStatementSyntax ifStatement ? ifStatement.Condition.Span : guard.Node.Span;

        private static void NoteRemoved(Dictionary<IOperation, List<TextSpan>> removed, IOperation function, GuardSite guard)
        {
            if (!removed.TryGetValue(function, out List<TextSpan>? spans))
            {
                spans = new List<TextSpan>();
                removed[function] = spans;
            }

            spans.Add(RemovedConditionSpan(guard));
        }

        private readonly record struct EngineKey(IOperation Function, int Removed);

        private static MethodFacts? CreateFacts(IOperation function, ISymbol owner, UggCompilationState state, RouteMode mode, IReadOnlyList<TextSpan>? removedConditions)
        {
            IMethodSymbol? symbol = function switch
            {
                IAnonymousFunctionOperation lambda => lambda.Symbol,
                ILocalFunctionOperation local => local.Symbol,
                _ => owner as IMethodSymbol,
            };
            if (symbol is null)
            {
                return null;
            }

            TextSpan[]? removedCopy = removedConditions?.ToArray();
            bool anyRemoved = removedCopy is { Length: > 0 };
            MethodFacts? facts = mode == RouteMode.Strict
                ? anyRemoved ? state.CreateStrictMethodFactsWithout(symbol, function, removedCopy!) : state.GetOrCreateStrictMethodFacts(symbol, function)
                : MethodFacts.Create(symbol, function, state.Build.IsPackable, state.FactsFor(mode), stepLimit: null, removedCopy);
            return facts is { Converged: true } ? facts : null;
        }

        private static Diagnostic CreateDiagnostic(ClassOneFinding finding)
        {
            DiagnosticDescriptor descriptor = finding.Id switch
            {
                DiagnosticIds.NeverFires => UggDescriptors.NeverFires,
                DiagnosticIds.CoveredByLaterCheck => UggDescriptors.CoveredByLaterCheck,
                DiagnosticIds.CoveredInSomeCases => UggDescriptors.CoveredInSomeCases,
                _ => throw new System.Diagnostics.UnreachableException(),
            };
            return Diagnostic.Create(descriptor, finding.Syntax.GetLocation(), finding.Properties, finding.Message);
        }
    }
}
