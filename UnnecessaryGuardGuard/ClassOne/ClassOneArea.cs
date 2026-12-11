using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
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

                var (guards, _) = GuardFinder.Find(block, model, context.OwningSymbol, state.Build.IsPackable, state.Facts);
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

            var statementGuards = new Dictionary<IOperation, GuardSite>();
            foreach (GuardSite guard in guards)
            {
                if (GuardScope.StatementOf(guard) is { } statement)
                {
                    statementGuards[statement] = guard;
                }
            }

            var engines = new Dictionary<IOperation, MethodFacts?>();

            // Once a guard of a member body has a finding, no later guard of that body gets one. The user may delete what
            // the finding names, and a later proof may rest on the facts that guard established, or be the very check
            // that covers it: so the later guards are judged again after the fix.
            var reported = new HashSet<IOperation>();
            foreach (GuardSite guard in guards)
            {
                IOperation function = EnclosingFunction(guard.Operation) ?? top;
                if (reported.Contains(function))
                {
                    continue;
                }

                if (!engines.TryGetValue(function, out MethodFacts? facts))
                {
                    facts = CreateFacts(function, context.OwningSymbol, state);
                    engines[function] = facts;
                }

                if (facts is null)
                {
                    continue;
                }

                ImmutableArray<ClassOneFinding> findings = Analyze(facts, guard, statementGuards);
                foreach (ClassOneFinding finding in findings)
                {
                    state.Sink.Report(CreateDiagnostic(finding), context.ReportDiagnostic);
                }

                if (!findings.IsEmpty)
                {
                    reported.Add(function);
                    // A clamp every side of which Class 1 reported changes no value: that is its one error, so its narrowing
                    // and a limits error at its bound are not reported (one cause, one error). A clamp with a side that
                    // still narrows keeps the errors of that side.
                    if (guard.Kind == GuardKind.Clamp && findings.Length == FireParts.Build(guard).Length)
                    {
                        state.MarkClassOneGuard(guard.Location);
                    }
                }
            }
        }

        private static ImmutableArray<ClassOneFinding> Analyze(MethodFacts facts, GuardSite guard, IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            ImmutableArray<FirePart> parts = FireParts.Build(guard);
            if (parts.IsEmpty || !PartsAreSafe(parts, guard.ThrowHelper is not null))
            {
                return ImmutableArray<ClassOneFinding>.Empty;
            }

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

        private static MethodFacts? CreateFacts(IOperation function, ISymbol owner, UggCompilationState state)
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

            MethodFacts? facts = MethodFacts.Create(symbol, function, state.Build.IsPackable, state.Facts, state.RefinementDepth);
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
            return Diagnostic.Create(descriptor, finding.Syntax.GetLocation(), finding.Message);
        }
    }
}
