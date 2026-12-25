using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The one place that tells a braced block of one statement from every other block.</summary>
    internal static class BlockShapes
    {
        /// <summary>The statement of a block that holds exactly one; null for anything else (no block, an empty block, a block of several statements).</summary>
        internal static IOperation? LoneStatementOf(IOperation? operation)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the meaning of "a block of one statement": a braced single-statement branch unwraps to its lone statement; no .NET symbol or setting defines this AST shape. This is the one place that writes it.
            return operation is IBlockOperation { Operations: [var only] } ? only : null;
        }
    }
}
