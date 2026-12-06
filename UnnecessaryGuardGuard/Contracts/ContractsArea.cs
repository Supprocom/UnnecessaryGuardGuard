using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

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

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => Analyze(blockContext, state));

        private void Analyze(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree))
                {
                    continue;
                }

                var checker = new ContractChecker(state, context.OwningSymbol, block, context.ReportDiagnostic);
                checker.Run();
                if (context.OwningSymbol is IMethodSymbol method && block.Kind is OperationKind.Block or OperationKind.MethodBody or OperationKind.ConstructorBody && _propagationChecked.TryAdd(method, 0))
                {
                    NonFiniteProof.Run(state, method, block, context.ReportDiagnostic);
                }
            }
        }
    }
}
