using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A call that passes its parameter on as <c>p ± c</c>: the depth of the caller becomes the depth of the callee.</summary>
    /// <param name="From">The caller's parameter.</param>
    /// <param name="To">The callee's parameter.</param>
    internal sealed record DepthEdge(IParameterSymbol From, IParameterSymbol To);
}
