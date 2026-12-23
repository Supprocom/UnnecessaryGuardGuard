using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;
using System.Linq;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// Contract attributes (Class 6, spec section 18): UGG6001 for an argument not proven to meet its parameter's contract,
    /// UGG6002 for a return or a write not proven to meet a return value's, field's or property's contract, UGG6003 for a
    /// <c>PropagatesNonFinite</c> parameter the body does not prove. The contracts become facts through the compilation's
    /// symbol facts.
    /// </summary>
    internal sealed class ContractsArea : UggArea
    {
        private readonly ConcurrentDictionary<ISymbol, byte> _propagationChecked = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentBag<(IOperation Block, ISymbol OwningSymbol)> _blocks = new();

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state)
        {
            if (!state.HasContractAttributes)
            {
                return;
            }

            context.RegisterOperationBlockAction(blockContext => Collect(blockContext, state));
        }

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            // UGG override: UGG3105
            // Why: a compilation without contracts or without bodies has nothing to check.
            if (!state.HasContractAttributes || _blocks.IsEmpty)
            {
                return;
            }

            using var dials = state.Dials.Enter();
            var ordered = _blocks
                .OrderBy(item => item.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(item => item.Block.Syntax.SpanStart)
                .ToList();

            // Which block proves a method's propagating parameters is chosen in order, before the blocks are checked in parallel.
            var proofs = ordered
                .Select(item => item.OwningSymbol is IMethodSymbol method
                    && item.Block.Kind is OperationKind.Block or OperationKind.MethodBody or OperationKind.ConstructorBody
                    && _propagationChecked.TryAdd(method, 0))
                .ToArray();
            var found = ProgramIndex.InParallel(Enumerable.Range(0, ordered.Count).ToList(), index =>
            {
                var (block, owningSymbol) = ordered[index];
                var diagnostics = new List<Diagnostic>();
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(block.Syntax.SyntaxTree));
                new ContractChecker(state, owningSymbol, block, diagnostics.Add).Run();
                if (proofs[index])
                {
                    NonFiniteProof.Run(state, (IMethodSymbol)owningSymbol, block, diagnostics.Add);
                }

                return diagnostics;
            });
            foreach (var diagnostic in found.SelectMany(diagnostics => diagnostics))
            {
                context.ReportDiagnostic(diagnostic);
            }
        }

        private void Collect(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            foreach (var block in context.OperationBlocks.Where(block => state.IsAnalyzed(block.Syntax.SyntaxTree)))
            {
                _blocks.Add((block, context.OwningSymbol));
            }
        }
    }
}
