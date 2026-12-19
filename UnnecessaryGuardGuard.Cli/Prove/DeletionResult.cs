using System.Collections.Immutable;
using System.Globalization;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What the deletion test found.</summary>
    /// <param name="Tested">Traced branches tested.</param>
    /// <param name="Defended">Branches some test turned red without.</param>
    /// <param name="CacheHits">Defended branches that reran only the tests that went red last time.</param>
    /// <param name="Timeouts">Branches with a run that timed out twice (a branch some test turned red can have one too).</param>
    /// <param name="Undefended">One <c>No test fails without this branch</c> line per undefended branch.</param>
    /// <param name="Fallbacks">Branches whose unattributed hit sent them to whole test projects.</param>
    /// <param name="Breakdown">Lines for the progress output: undefended, unknown and fallbacks by kind and project.</param>
    /// <param name="Unknown">Branches whose runs timed out and no test went red: neither defended nor undefended.</param>
    /// <param name="UnknownBranches">One <c>Unknown</c> line per such branch.</param>
    /// <param name="RunNotes">Lines about the runs themselves, each on its own line: not counts of branches.</param>
    /// <param name="NotRun">Branches whose test runs wrote no result: neither defended nor undefended.</param>
    /// <param name="CacheNotes">One line per deletion cache that had malformed lines: how many, where the first is, and that those sites are tested again.</param>
    // UGG override: UGG7002
    // Why: a result with no fallbacks, no unknowns and no not-run branches counts none: none is zero.
    internal sealed record DeletionResult(int Tested, int Defended, int CacheHits, int Timeouts, ImmutableArray<string> Undefended, int Fallbacks = 0, ImmutableArray<string> Breakdown = default, int Unknown = 0, ImmutableArray<string> UnknownBranches = default, ImmutableArray<string> CacheNotes = default, int NotRun = 0, ImmutableArray<string> RunNotes = default)
    {
        public static DeletionResult None { get; } = new(0, 0, 0, 0, ImmutableArray<string>.Empty);

        public string Summary() => string.Create(
            CultureInfo.InvariantCulture,
            $"ugg prove: deletion test: {Tested} traced branch(es): {Defended} defended ({CacheHits} by cached tests), {Undefended.Length} undefended, {Unknown} unknown (timed out, no test went red), {NotRun} not run (no test result); {Timeouts} had a run that timed out.");
    }
}
