using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// A field or property compared with a literal or a constant (B6, recursion depth). It is a bound when a method under recursion
    /// steps it, which is only known at the end of the compilation.
    /// </summary>
    /// <param name="Member">The compared field or property.</param>
    /// <param name="At">The literal (or the use of the constant).</param>
    /// <param name="Text">The literal's source text.</param>
    /// <param name="PendingFields">The <c>static readonly</c> fields the literal depends on.</param>
    /// <param name="Origin">The literal or constant operation.</param>
    internal sealed record MemberBoundSite(ISymbol Member, Location At, string Text, ImmutableArray<IFieldSymbol> PendingFields, IOperation? Origin = null);
}
