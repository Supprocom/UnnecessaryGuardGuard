namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>What the use of a size shows about the bound.</summary>
    internal enum SizeofVerdict
    {
        /// <summary>The bound is about the bytes or bits of the type: the size is its source.</summary>
        Connected,

        /// <summary>The use doesn't show what the bound counts.</summary>
        Unshown,

        /// <summary>The bound counts something else.</summary>
        Other,
    }
}
