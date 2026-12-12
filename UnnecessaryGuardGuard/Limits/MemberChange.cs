using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A method that steps a field or property with <c>++</c>, <c>--</c>, <c>+= c</c> or <c>-= c</c>.</summary>
    /// <param name="Owner">The method (a local function or lambda counts as the method that holds it).</param>
    /// <param name="Member">The field or property.</param>
    internal sealed record MemberChange(IMethodSymbol Owner, ISymbol Member);
}
