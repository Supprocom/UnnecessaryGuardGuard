namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How the value ends: in a print, a log, a throw or a reported diagnostic, in a language operation that uses it without recording it, or somewhere UGG can't follow.</summary>
    internal enum FlowEnd
    {
        /// <summary>Every path the value takes ends in a sink, with the value itself as what is printed, logged, thrown or reported.</summary>
        Loud,

        /// <summary>Every path ends in a language operation that consumes the value without recording it (a comparison, arithmetic, a condition), or in a store that is never read.</summary>
        Silent,

        /// <summary>One path can't be followed to its end, or the paths end differently.</summary>
        Unfollowable,
    }
}
