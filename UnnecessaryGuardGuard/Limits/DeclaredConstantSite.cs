using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A <c>const</c> declared from a literal, a quantity that any use may make a bound, size, count, step, cap, clamp or default (reported at the declaration).</summary>
    internal sealed record DeclaredConstantSite(ISymbol Symbol, Location At, string Text, IOperation Initializer);
}
