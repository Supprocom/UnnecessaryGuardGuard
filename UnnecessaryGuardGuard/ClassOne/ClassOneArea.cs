using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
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
            var engines = new Dictionary<IOperation, MethodFacts?>();
            var assumedEngines = new Dictionary<IOperation, MethodFacts?>();
            var closedEngines = new Dictionary<IOperation, MethodFacts?>();

            // Once a guard of a member body has a finding, no later guard of that body gets one. The user may delete what
            // the finding names, and a later proof may rest on the facts that guard established, or be the very check
            // that covers it: so the later guards are judged again after the fix.
            var reported = new HashSet<IOperation>();
            foreach (GuardSite guard in guards)
            {
                IOperation function = EnclosingFunction(guard.Operation) ?? top;
                if (reported.Contains(function) || !CanAnalyzeGuard(guard, out ImmutableArray<FirePart> parts))
                {
                    continue;
                }

                if (!engines.TryGetValue(function, out MethodFacts? facts))
                {
                    facts = CreateFacts(function, context.OwningSymbol, state, state.ProofMode);
                    engines[function] = facts;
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
                        && ReportPotentiallyNecessary(context, state, guard, parts, function, assumedEngines, statementGuards);
                    if (!reportedInfo && state.Facts.HasClosedEntryCandidate(facts.Queried))
                    {
                        ReportEntriesClosedInfo(context, state, guard, parts, function, closedEngines, statementGuards);
                    }
                }

                if (reportedCount > 0)
                {
                    reported.Add(function);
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
            IOperation function,
            Dictionary<IOperation, MethodFacts?> assumedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            if (!assumedEngines.TryGetValue(function, out MethodFacts? assumedFacts))
            {
                assumedFacts = CreateFacts(function, context.OwningSymbol, state, RouteMode.AssumeUnresolvedMiss);
                assumedEngines[function] = assumedFacts;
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
            IOperation function,
            Dictionary<IOperation, MethodFacts?> closedEngines,
            IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            if (!closedEngines.TryGetValue(function, out MethodFacts? closedFacts))
            {
                closedFacts = CreateFacts(function, context.OwningSymbol, state, RouteMode.AssumeEntriesClosed);
                closedEngines[function] = closedFacts;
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
            if (start is null || start.IsBottom)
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
                    // Why: a killing call (one that writes state) only matters to a part when the fire has another part to be hurt by it, so the question is "more than one part"; the count is of this fire's parts, and no symbol or API gives it.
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

        private static MethodFacts? CreateFacts(IOperation function, ISymbol owner, UggCompilationState state, RouteMode mode)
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

            MethodFacts? facts = mode == RouteMode.Strict
                ? state.GetOrCreateStrictMethodFacts(symbol, function)
                : MethodFacts.Create(symbol, function, state.Build.IsPackable, state.FactsFor(mode));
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
