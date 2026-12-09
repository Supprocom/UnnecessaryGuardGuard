namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The forms of the guards by the principle that 0.1.0 counts but does not report (spec 2.2).</summary>
    internal enum UnreportedForm
    {
        /// <summary><c>x ?? y</c>: a replace.</summary>
        Coalesce,

        /// <summary><c>x ??= y</c>: a replace.</summary>
        CoalesceAssignment,

        /// <summary><c>if (x == null) x = y;</c>, the shape of <c>??=</c>: a replace.</summary>
        LazyInit,

        /// <summary><c>x?.M()</c>: a skip.</summary>
        ConditionalAccess,

        /// <summary><c>Enumerable.Where</c> or <c>Queryable.Where</c>: a skip.</summary>
        Where,
    }
}
