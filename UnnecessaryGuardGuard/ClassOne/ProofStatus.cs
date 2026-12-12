namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>What the proof found about one part of a guard.</summary>
    internal enum ProofStatus
    {
        /// <summary>Some execution needs the part.</summary>
        Needed,

        /// <summary>The part is never true (UGG1001).</summary>
        Never,

        /// <summary>The other parts of the same condition cover it (UGG1002).</summary>
        CoveredByParts,

        /// <summary>A later guard with the same action covers it (UGG1002).</summary>
        CoveredByGuard,

        /// <summary>A later guard with the same action covers it and reads only values that exist here (UGG1002, advice: move it up).</summary>
        CoveredByMovableGuard,
    }
}
