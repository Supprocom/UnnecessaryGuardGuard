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
    /// <param name="GuardLocation">For the bound of a guard (B5), the guard's UGG3101-UGG3106 location, which the limits error replaces.</param>
    /// <param name="WrittenProperty">For a literal assigned to a property, that property.</param>
    /// <param name="IsNameAssumption">True when the bound position was matched only by a member or parameter name on a non-BCL type.</param>
    /// <param name="IsRefusal">True when the literal sits in a check that throws (spec 20.2 rule (a)).</param>
    /// <param name="ContainingType">For a refusal check, the enclosing type so load-time checks inside a configuration type stay exempt.</param>
    /// <param name="Origin">The underlying literal or constant operation for message formatting.</param>
    /// <param name="ComparedParameter">When compared directly with an unwritten parameter, that parameter's original definition.</param>
    /// <param name="LiteralValue">When the literal has an integer value, that value.</param>
    /// <param name="IsUnprovenChoice">True for a literal zero in an equality whose value is neither proven a quantity nor proven a non-quantity: reported as an Info.</param>
    /// <param name="IsEquality">True when the literal is a switch label or the operand of <c>==</c> or <c>!=</c> (an equality, not an ordering).</param>
    internal sealed record LiteralBoundSite(
        Location At,
        string Text,
        string Position,
        ImmutableArray<IFieldSymbol> PendingFields,
        Provenance NarrowedFrom,
        Location? GuardLocation,
        IPropertySymbol? WrittenProperty,
        bool IsNameAssumption = false,
        bool IsRefusal = false,
        INamedTypeSymbol? ContainingType = null,
        IOperation? Origin = null,
        IParameterSymbol? ComparedParameter = null,
        long? LiteralValue = null,
        bool IsEquality = false,
        bool IsUnprovenChoice = false);
}
