using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A value found in a bound position (spec 20.2), before its provenance is looked at.</summary>
    /// <param name="Value">The expression that is the bound.</param>
    /// <param name="Position">A short name of the position for messages, for example <c>Take</c> or <c>timeout</c>.</param>
    /// <param name="WrittenProperty">For a value assigned to a property, that property.</param>
    /// <param name="IsNameAssumption">True when the bound position was matched only by a member or parameter name on a non-BCL type.</param>
    internal sealed record BoundCandidate(IOperation Value, string Position, IPropertySymbol? WrittenProperty, bool IsNameAssumption = false);
}
