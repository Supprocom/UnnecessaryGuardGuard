using System.Collections.Generic;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One part's reason as built: whether its operands' facts decide it, and the tracked values named otherwise.</summary>
    /// <param name="Part">The part.</param>
    /// <param name="State">The state the facts were read from.</param>
    /// <param name="Facts">The method's facts.</param>
    /// <param name="DecidedByOperands">True when the operands' facts alone make the part impossible.</param>
    /// <param name="NamedKeys">The tracked values the reason names besides the operands.</param>
    internal sealed record ProofReason(FirePart Part, FactState State, MethodFacts Facts, bool DecidedByOperands, IReadOnlyList<TrackedValue> NamedKeys);
}
