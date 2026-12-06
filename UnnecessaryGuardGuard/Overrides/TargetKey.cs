using System.Runtime.InteropServices;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>Identifies the statement, member declaration or directive an override block targets, by span and kind.</summary>
    [StructLayout(LayoutKind.Auto)]
    internal readonly record struct TargetKey(int Start, int End, int Kind);
}
