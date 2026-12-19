using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// A narrowing UGG found, with what became of it: reported (and at which severity), covered by an override, traced or
    /// traced by its own meaning (not reported), or not reported because another error stands for the same cause.
    /// <c>ugg report --sites</c> lists them (spec 5).
    /// </summary>
    /// <param name="Diagnostic">The narrowing diagnostic as UGG made it, with its site properties.</param>
    /// <param name="Status">What became of it, in words.</param>
    /// <param name="Rule">The rule that decided it, when it is not the one in the diagnostic's properties.</param>
    /// <param name="Dial">Set for a row that is not a narrowing: a place where a dial was hit and the analysis stopped (spec 14). The diagnostic then only carries the location and the member.</param>
    internal sealed record NarrowingSite(Diagnostic Diagnostic, string Status, string? Rule = null, DialHit? Dial = null);
}
