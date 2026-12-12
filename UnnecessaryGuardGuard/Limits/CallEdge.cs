using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A call from one method to another, to find which methods are under recursion.</summary>
    /// <param name="From">The caller (a local function or lambda counts as the method that holds it).</param>
    /// <param name="To">The callee.</param>
    internal sealed record CallEdge(IMethodSymbol From, IMethodSymbol To);
}
