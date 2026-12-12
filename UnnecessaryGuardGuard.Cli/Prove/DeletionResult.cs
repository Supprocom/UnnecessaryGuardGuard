using System.Collections.Immutable;
using System.Globalization;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What the deletion test found.</summary>
    /// <param name="Tested">Traced branches tested.</param>
    /// <param name="Defended">Branches some test turned red without.</param>
    /// <param name="CacheHits">Defended branches that reran only the tests that went red last time.</param>
    /// <param name="Timeouts">Runs that timed out, twice.</param>
    /// <param name="Undefended">One <c>No test fails without this branch</c> line per undefended branch.</param>
    internal sealed record DeletionResult(int Tested, int Defended, int CacheHits, int Timeouts, ImmutableArray<string> Undefended)
    {
        public static DeletionResult None { get; } = new(0, 0, 0, 0, ImmutableArray<string>.Empty);

        public string Summary() => string.Create(
            CultureInfo.InvariantCulture,
            $"ugg prove: deletion test: {Tested} traced branch(es) tested, {Defended} defended ({CacheHits} by cached tests), {Undefended.Length} undefended, {Timeouts} timeout(s).");
    }
}
