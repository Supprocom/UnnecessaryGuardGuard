using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A literal written into a property in code (UGG7003 when the property is a limit property).</summary>
    internal sealed record LiteralWriteSite(IPropertySymbol Property, Location At, string Text, ImmutableArray<IFieldSymbol> PendingFields, IOperation? Origin = null);
}
