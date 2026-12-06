using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// A literal in a bound position. At the end it becomes UGG7001, or UGG7004 when the narrowed value is from a limit property, or
    /// UGG7003 when it is written into a limit property.
    /// </summary>
    /// <param name="At">The literal (or the use of the constant).</param>
    /// <param name="Text">The literal's source text.</param>
    /// <param name="Position">Where the literal is: <c>Take</c>, <c>timeout</c>, <c>clamp</c> and the like.</param>
    /// <param name="PendingFields">The <c>static readonly</c> fields the literal depends on.</param>
    /// <param name="NarrowedFrom">For the bound of a guard (B5), the properties the guarded value is read from.</param>
    /// <param name="GuardLocation">For the bound of a guard (B5), the guard's UGG3001 location, which the limits error replaces.</param>
    /// <param name="WrittenProperty">For a literal assigned to a property, that property.</param>
    internal sealed record LiteralBoundSite(
        Location At,
        string Text,
        string Position,
        ImmutableArray<IFieldSymbol> PendingFields,
        ImmutableArray<IPropertySymbol> NarrowedFrom,
        Location? GuardLocation,
        IPropertySymbol? WrittenProperty);
}
