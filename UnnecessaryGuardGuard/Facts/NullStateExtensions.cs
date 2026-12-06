namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>The lattice operations of <see cref="NullState"/>.</summary>
    internal static class NullStateExtensions
    {
        /// <summary>What is known when both facts hold; <see cref="NullState.Empty"/> when Null meets NotNull.</summary>
        public static NullState Meet(this NullState state, NullState other) => state & other;

        /// <summary>What is known when either fact may hold.</summary>
        public static NullState Join(this NullState state, NullState other) => state | other;

        /// <summary>True when no value is possible.</summary>
        public static bool IsEmpty(this NullState state) => state == NullState.Empty;
    }
}
