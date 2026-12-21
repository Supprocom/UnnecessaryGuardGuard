using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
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
            if (!state.HasContractAttributes || _blocks.IsEmpty)
            {
                return;
            }

            using var dials = state.Dials.Enter();
            foreach (var (block, owningSymbol) in _blocks
                .OrderBy(item => item.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(item => item.Block.Syntax.SpanStart))
            {
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(block.Syntax.SyntaxTree));
                var checker = new ContractChecker(state, owningSymbol, block, context.ReportDiagnostic);
                checker.Run();
                if (owningSymbol is IMethodSymbol method && block.Kind is OperationKind.Block or OperationKind.MethodBody or OperationKind.ConstructorBody && _propagationChecked.TryAdd(method, 0))
                {
                    NonFiniteProof.Run(state, method, block, context.ReportDiagnostic);
                }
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
