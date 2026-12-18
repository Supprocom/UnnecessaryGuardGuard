using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What the deletion test found for one branch.</summary>
    /// <param name="Defended">True when some test went red without the branch.</param>
    /// <param name="CacheHit">True when only the tests that went red last time ran, and one still did.</param>
    /// <param name="Red">The tests that went red (empty for a crash or a timeout).</param>
    /// <param name="TimedOut">True when a run timed out twice.</param>
    /// <param name="TestsRun">How many tests ran; -1 when whole test projects ran.</param>
    /// <param name="How">cached, traced, whole project or not hit by any test.</param>
    /// <param name="Fallback">True when an unattributed hit sent the branch to the whole referencing projects.</param>
    /// <param name="Unknown">True when no test went red and a run timed out twice: neither defended nor undefended.</param>
    /// <param name="Rechecked">True when a run timed out once and its recheck finished: counted as a run that timed out, with no change to the verdict.</param>
    /// <param name="NotRun">True when a run wrote no test result: no verdict, neither defended nor undefended.</param>
    internal sealed record DeletionOutcome(bool Defended, bool CacheHit, ImmutableArray<RedTest> Red, bool TimedOut, int TestsRun, string How, bool Fallback, bool Unknown = false, bool NotRun = false, bool Rechecked = false)
    {
        public static DeletionOutcome NoResult(string how) => new(false, false, ImmutableArray<RedTest>.Empty, false, 0, how, false, NotRun: true);

        public static DeletionOutcome Undefended(string how) => new(false, false, ImmutableArray<RedTest>.Empty, false, 0, how, false);
    }
}
