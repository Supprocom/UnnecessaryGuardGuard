namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Why a trace could not be proven.</summary>
    internal enum UnprovenReason
    {
        /// <summary>The count or reason is passed to a call UGG can't see into.</summary>
        UnresolvedCall,

        /// <summary>The count or reason passes through more calls than the hop cap.</summary>
        HopCap,

        /// <summary>The call is to a helper that throws on some paths only, so it may return.</summary>
        ThrowsOnSomePaths,

        /// <summary>The helper-body depth stopped the read of the helpers a call reaches before UGG could tell whether they throw.</summary>
        HelperDepthCap,

        /// <summary>The call goes to a method that logs on some paths only.</summary>
        SomePaths,
    }
}
