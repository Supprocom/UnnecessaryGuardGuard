using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A call that passes its parameter on as <c>p ± c</c> or as <c>p</c>: the depth of the caller becomes the depth of the callee.</summary>
    /// <param name="From">The caller's parameter.</param>
    /// <param name="To">The callee's parameter.</param>
    /// <param name="Steps">True for <c>p ± c</c>; false when the parameter is passed on as it is. A cycle is a recursion depth only when it has a step.</param>
    internal sealed record DepthEdge(IParameterSymbol From, IParameterSymbol To, bool Steps);
}
