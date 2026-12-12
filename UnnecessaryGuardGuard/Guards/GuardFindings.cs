using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What the guard finder found in one operation block.</summary>
    /// <param name="Guards">The guards.</param>
    /// <param name="Drops">The drops.</param>
    /// <param name="Listed">The sites that are listed in <c>ugg report --sites</c> but are no guard.</param>
    /// <param name="NarrowingOnly">The skips of exit-only branches: narrowing sites that Class 1 and Class 2 never see.</param>
    internal sealed record GuardFindings(ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops, ImmutableArray<ListedSite> Listed, ImmutableArray<GuardSite> NarrowingOnly = default);
}
