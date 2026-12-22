using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>One compiler-bound operation block batch recorded during <c>OperationBlockAction</c> for compilation-end analysis.</summary>
    internal sealed record RecordedOperationBlockBatch(
        ISymbol OwningSymbol,
        ImmutableArray<IOperation> OperationBlocks,
        SyntaxTree PrimaryTree,
        int PrimarySpanStart,
        int PrimarySpanLength);
}
