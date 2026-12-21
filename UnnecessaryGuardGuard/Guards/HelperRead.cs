using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A call to a helper that may return: it was read to its end and throws on some paths only.</summary>
    /// <param name="Helper">The helper the call reaches.</param>
    /// <param name="Site">The call at the site that reached the helper.</param>
    internal readonly record struct HelperRead(IMethodSymbol Helper, Microsoft.CodeAnalysis.SyntaxNode? Site = null);
}
