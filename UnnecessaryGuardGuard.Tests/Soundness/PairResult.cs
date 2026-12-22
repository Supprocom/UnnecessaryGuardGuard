using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The result of a paired check, with the text of the failure when there is one and the 1-based index of the first input that reached the guard (0 when none did).</summary>
    internal sealed record PairResult(PairOutcome Outcome, string? Failure, int FirstReached = 0, IReadOnlyDictionary<int, int>? HitTotals = null, IReadOnlyDictionary<int, int>? FireTotals = null);
}
