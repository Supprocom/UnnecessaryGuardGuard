using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What the guard finder found in one operation block.</summary>
    /// <param name="Guards">The guards.</param>
    /// <param name="Drops">The drops.</param>
    /// <param name="Listed">The sites that are listed in <c>ugg report --sites</c> but are no guard.</param>
    internal sealed record GuardFindings(ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops, ImmutableArray<ListedSite> Listed);
}
