namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Counts of the guards by the principle (spec 2.2) that 0.1.0 does not report: the <c>??</c> default (kind replace),
    /// <c>?.</c> and LINQ <c>Where</c> (kind skip).
    /// </summary>
    /// <param name="CoalesceDefaults">A <c>??</c> whose right side is a default, not a throw (kind replace).</param>
    /// <param name="ConditionalAccesses">A <c>?.</c> (kind skip).</param>
    /// <param name="WhereCalls">A call of <c>Enumerable.Where</c> or <c>Queryable.Where</c> (kind skip).</param>
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
    internal readonly record struct UnreportedGuards(int CoalesceDefaults, int ConditionalAccesses, int WhereCalls)
    {
        public static UnreportedGuards None => default;

        /// <summary>All three kinds together.</summary>
        public int Total => CoalesceDefaults + ConditionalAccesses + WhereCalls;

        /// <summary>The guards of the replace kind.</summary>
        public int Replaces => CoalesceDefaults;

        /// <summary>The guards of the skip kind.</summary>
        public int Skips => ConditionalAccesses + WhereCalls;

        public static UnreportedGuards operator +(UnreportedGuards left, UnreportedGuards right) =>
            new(left.CoalesceDefaults + right.CoalesceDefaults, left.ConditionalAccesses + right.ConditionalAccesses, left.WhereCalls + right.WhereCalls);
    }
}
