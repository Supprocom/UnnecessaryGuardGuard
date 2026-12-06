using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A literal default passed to a configuration read (<c>GetValue&lt;T&gt;(key, K)</c>), UGG7003.</summary>
    internal sealed record LiteralDefaultSite(Location At, string Text, ImmutableArray<IFieldSymbol> PendingFields);
}
