namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The form of code a narrowing site is, which the trace rule needs (spec 2.2, "Traces").</summary>
    internal enum SiteShape
    {
        /// <summary>An <c>if</c> or a conditional expression with a validity test.</summary>
        Condition,

        /// <summary>A <c>catch</c> clause.</summary>
        Catch,

        /// <summary>A <c>switch</c> statement with no <c>default</c> section.</summary>
        ImplicitDefault,

        /// <summary>The <c>default</c> section of a <c>switch</c> statement, or the discard arm of a switch expression.</summary>
        Arm,

        /// <summary>A coalesce, a throw helper call or a clamp: no test with a failing branch of its own.</summary>
        Expression,
    }
}
