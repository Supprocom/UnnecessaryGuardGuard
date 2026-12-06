using System.Collections.Generic;
using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What <c>prove</c> will do: the guards behind switches, the guards to delete one per copy, and what is already cached.</summary>
    internal sealed record ProofPlan(
        ImmutableArray<ProofTarget> Switched,
        ImmutableArray<ProofTarget> Deleted,
        IReadOnlyList<LoadedProject> TestProjects,
        IReadOnlyDictionary<string, TestPlatform> Platforms,
        IReadOnlyDictionary<string, ProofCache> Caches,
        int AlreadyProven);
}
