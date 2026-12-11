namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Which value of a condition is the failing side: the one on which the tested value is bad (spec 2.2).</summary>
    internal enum FailSide
    {
        /// <summary>The side is not known (an order comparison, or no validity test in the condition).</summary>
        Unknown,

        /// <summary>The condition is true when the value fails: <c>x == null</c>, <c>x is not T</c>, <c>string.IsNullOrEmpty(s)</c>.</summary>
        WhenTrue,

        /// <summary>The condition is false when the value fails: <c>x != null</c>, <c>x is T</c>, <c>int.TryParse(s, out _)</c>.</summary>
        WhenFalse,
    }
}
