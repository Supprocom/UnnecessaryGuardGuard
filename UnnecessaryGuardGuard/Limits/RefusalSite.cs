using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A refusal of a value from properties against literals (UGG7005 when a limit property has two or more).</summary>
    internal sealed record RefusalSite(Location At, string Literals, ImmutableArray<IFieldSymbol> PendingFields, ImmutableArray<IPropertySymbol> From);
}
