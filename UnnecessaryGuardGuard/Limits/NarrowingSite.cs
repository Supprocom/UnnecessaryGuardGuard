using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A value from properties narrowed or replaced by a literal (UGG7004 when one of the properties is a limit property).</summary>
    internal sealed record NarrowingSite(Location At, string Text, string How, ImmutableArray<IFieldSymbol> PendingFields, Provenance From, IOperation? Origin = null, Location? GuardLocation = null, bool ZeroExempt = false, bool ZeroUnproven = false);
}
