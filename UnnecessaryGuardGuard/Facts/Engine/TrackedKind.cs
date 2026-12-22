namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What a <see cref="TrackedValue"/> stands for.</summary>
    internal enum TrackedKind
    {
        /// <summary>A local variable.</summary>
        Local,

        /// <summary>A parameter.</summary>
        Parameter,

        /// <summary>A field of <c>this</c>, or a static field.</summary>
        Field,

        /// <summary>An array element <c>a[i]</c>.</summary>
        Element,

        /// <summary>A temporary the control flow graph introduces.</summary>
        Capture,

        /// <summary>A get-only or init-only auto-property of a local or a parameter, or a readonly field of a struct a local holds: <c>x.P</c>, immutable while <c>x</c> is not written.</summary>
        Member,
    }
}
