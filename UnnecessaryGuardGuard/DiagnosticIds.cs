namespace UnnecessaryGuardGuard
{
    /// <summary>Every diagnostic ID the main analyzer reports.</summary>
    internal static class DiagnosticIds
    {
        public const string Summary = "UGG0001";

        public const string NeverFires = "UGG1001";
        public const string CoveredByLaterCheck = "UGG1002";
        public const string CoveredInSomeCases = "UGG1003";

        public const string LoopInvariant = "UGG2001";
        public const string SameGuardOnEveryPath = "UGG2002";
        public const string OutsideItsBoundary = "UGG2003";

        public const string GuardWithoutOverride = "UGG3001";
        public const string DropWithoutOverride = "UGG3002";
        public const string OverrideMissingLine = "UGG3003";
        public const string StaleOverride = "UGG3004";

        public const string DynamicDispatch = "UGG4001";
        public const string UntypedRead = "UGG4002";
        public const string TypeCheckingOff = "UGG4003";

        public const string MaybeNullDereference = "UGG5001";
        public const string MaybeNullWrite = "UGG5002";
        public const string NonNullMemberUnset = "UGG5003";

        public const string ArgumentContractUnproven = "UGG6001";
        public const string MemberContractUnproven = "UGG6002";
        public const string PropagatesNonFiniteUnproven = "UGG6003";

        public const string LiteralBound = "UGG7001";
        public const string LiteralParameterDefaultBound = "UGG7002";
        public const string LiteralWrittenIntoLimit = "UGG7003";
        public const string ConfiguredValueNarrowed = "UGG7004";
        public const string LimitRefusedAtSeveralSites = "UGG7005";

        public const string StaleBaselineEntry = "UGG9001";
        public const string ToolInputsMissing = "UGG9002";

        /// <summary>Prefix of the optional listing analyzer's IDs: UGGO followed by the overridden ID's number.</summary>
        public const string ListingPrefix = "UGGO";
    }
}
