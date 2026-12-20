namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Counts of the guards by the principle (spec 2.2) that 0.1.0 does not report: the <c>??</c> default (kind replace),
    /// <c>?.</c> and LINQ <c>Where</c> (kind skip).
    /// </summary>
    /// <param name="CoalesceDefaults">A <c>??</c> whose right side is a default, not a throw, or a <c>??=</c> (kind replace).</param>
    /// <param name="ConditionalAccesses">A <c>?.</c> (kind skip).</param>
    /// <param name="WhereCalls">A call of <c>Enumerable.Where</c> or <c>Queryable.Where</c> (kind skip).</param>
    /// <param name="LazyInits">An <c>if (x == null) x = ...;</c>, the shape of <c>??=</c> (kind replace).</param>
    // UGG override: UGG7002
    // Why: the source of the 0 is the count itself: a result without lazy initializations counts none, and none is 0 of them; the field is a count in a record, not a bound.
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
    internal readonly record struct UnreportedGuards(int CoalesceDefaults, int ConditionalAccesses, int WhereCalls, int LazyInits = 0)
    {
        public static UnreportedGuards None => default;

        /// <summary>All three kinds together.</summary>
        public int Total => CoalesceDefaults + ConditionalAccesses + WhereCalls + LazyInits;

        /// <summary>The guards of the replace kind.</summary>
        public int Replaces => CoalesceDefaults + LazyInits;

        /// <summary>The guards of the skip kind.</summary>
        public int Skips => ConditionalAccesses + WhereCalls;

        public static UnreportedGuards operator +(UnreportedGuards left, UnreportedGuards right) =>
            new(
                left.CoalesceDefaults + right.CoalesceDefaults,
                left.ConditionalAccesses + right.ConditionalAccesses,
                left.WhereCalls + right.WhereCalls,
                left.LazyInits + right.LazyInits);
    }
}
