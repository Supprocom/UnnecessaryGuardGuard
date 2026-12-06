using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What to do to one guard, found by its node's start and kind in the original tree.</summary>
    /// <param name="Number">The switch number N.</param>
    /// <param name="Mode">Switch or delete.</param>
    /// <param name="Kind">The guard's kind (spec 2.2); a clamp keeps its input.</param>
    /// <param name="FiresWhenConditionFalse">True when the diverting branch runs on the false side of the condition.</param>
    /// <param name="NodeStart">Start of the guard's node in the original tree.</param>
    /// <param name="NodeRawKind">Syntax kind of the guard's node.</param>
    /// <param name="InputStart">Start of a clamp's input operand, or -1.</param>
    /// <param name="InputEnd">End of a clamp's input operand, or -1.</param>
    internal sealed record SwitchSpec(
        int Number,
        SwitchMode Mode,
        GuardKind Kind,
        bool FiresWhenConditionFalse,
        int NodeStart,
        int NodeRawKind,
        int InputStart = -1,
        int InputEnd = -1);
}
