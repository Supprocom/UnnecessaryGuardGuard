using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The outcome of following a count or stored reason, with, when it is unproven, why, the callee that was passed it, and whether it
    /// was a count or a reason. Two outcomes are equal when their levels are.
    /// </summary>
    internal readonly record struct LoudSinkOutcome(LoudLevel Level, UnprovenReason? Reason = null, IMethodSymbol? Callee = null, UnprovenKind? Kind = null)
    {
        /// <summary>The callee as text, made once: what tells two unproven answers apart when nothing else does.</summary>
        public string? CalleeText { get; } = Callee?.ToDisplayString();

        public static LoudSinkOutcome ProvenSilent => new(LoudLevel.ProvenSilent);

        public static LoudSinkOutcome ProvenLoud => new(LoudLevel.ProvenLoud);

        public bool Equals(LoudSinkOutcome other) => Level == other.Level;

        public override int GetHashCode() => (int)Level;
    }
}
