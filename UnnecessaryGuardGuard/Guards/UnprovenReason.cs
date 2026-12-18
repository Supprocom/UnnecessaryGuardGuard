namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Why a trace could not be proven.</summary>
    internal enum UnprovenReason
    {
        /// <summary>The count or reason is passed to a call UGG can't see into.</summary>
        UnresolvedCall,

        /// <summary>The count or reason passes through more calls than the hop cap.</summary>
        HopCap,
    }
}
