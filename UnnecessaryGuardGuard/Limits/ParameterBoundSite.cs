using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>A bound that is a parameter. What every analyzed caller passes is a bound too (spec 20.4).</summary>
    /// <param name="Value">The bound's provenance; its parameters are the ones callers pass to.</param>
    /// <param name="Position">Where the bound is.</param>
    /// <param name="FixedSizes">Sizes that make a literal bound a fixed shape.</param>
    /// <param name="At">The bound itself, where a bound whose callers cannot all be followed is reported.</param>
    /// <param name="IsNameAssumption">True when the bound position was matched only by a member or parameter name on a non-BCL type.</param>
    internal sealed record ParameterBoundSite(Provenance Value, string Position, ImmutableArray<long> FixedSizes, Microsoft.CodeAnalysis.Location At, bool IsNameAssumption = false);
}
