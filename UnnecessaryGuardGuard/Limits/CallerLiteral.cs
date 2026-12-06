using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A literal an analyzed caller passes to a parameter that holds a bound.</summary>
    /// <param name="Origin">The literal in the caller (reported there).</param>
    /// <param name="PendingFields">The <c>static readonly</c> fields the literal depends on.</param>
    internal sealed record CallerLiteral(IOperation Origin, ImmutableArray<IFieldSymbol> PendingFields);
}
