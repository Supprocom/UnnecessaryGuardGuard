using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One guard ready to be proven: its resolved tests, cache key and switch number.</summary>
    /// <param name="Guard">The guard.</param>
    /// <param name="Project">The production project that holds it.</param>
    /// <param name="Tests">The resolved tests, with the name as written in the <c>Proof:</c> line.</param>
    /// <param name="Key">The cache key.</param>
    /// <param name="Number">The switch number, from 1.</param>
    internal sealed record ProofTarget(
        ProofGuard Guard,
        LoadedProject Project,
        ImmutableArray<(string Name, ResolvedTest Test)> Tests,
        string Key,
        int Number);
}
