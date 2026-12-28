namespace UnnecessaryGuardGuard
{
    /// <summary>Every diagnostic ID the main analyzer reports.</summary>
    internal static class DiagnosticIds
    {
        public const string Summary = "UGG0001";

        public const string NeverFires = "UGG1001";
        public const string CoveredByLaterCheck = "UGG1002";
        public const string CoveredInSomeCases = "UGG1003";

        /// <summary>A part of a guard's fire condition that is true in every state that reaches it (the mirror of UGG1001).</summary>
        public const string AlwaysTrue = "UGG1005";

        /// <summary>The Info where only a route whose target cannot be resolved keeps a guard from being proven unnecessary.</summary>
        public const string PotentiallyNecessary = "UGG1004";

        public const string LoopInvariant = "UGG2001";
        public const string SameGuardOnEveryPath = "UGG2002";
        public const string OutsideItsBoundary = "UGG2003";

        public const string RefuseWithoutOverride = "UGG3101";
        public const string RejectWithoutOverride = "UGG3102";
        public const string ReplaceWithoutOverride = "UGG3103";
        public const string ClampWithoutOverride = "UGG3104";
        public const string SkipWithoutOverride = "UGG3105";
        public const string SwallowWithoutOverride = "UGG3106";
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

        /// <summary>A limit that has only configuration, or only a log or a throw.</summary>
        public const string MissingLimitHalf = "UGG7006";

        /// <summary>A main path that throws away all its work.</summary>
        public const string ThrownAwayWork = "UGG8001";

        public const string ToolInputsMissing = "UGG9002";

        /// <summary>A limit setting (<c>ugg_limit_*</c>) that is not a non-negative integer or is below the shipped default, or an entry of <c>ugg_logger_methods</c> that names no method.</summary>
        public const string LimitSettingRejected = "UGG9007";

        /// <summary>The shape of every diagnostic ID: the prefix and four digits.</summary>
        private const string IdFormat = "UGG0000";

        /// <summary>True for Class 1 and Class 2 (UGG1001-UGG1003, UGG1005, UGG2001-UGG2003): errors in locked mode whatever a project asks (spec 5a). UGG1004 is an Info a project may raise, never lower.</summary>
        public static bool IsAlwaysError(string id) =>
            id.Length == IdFormat.Length && id.StartsWith("UGG", System.StringComparison.Ordinal) && (id[3] == '1' || id[3] == '2')
            && !string.Equals(id, PotentiallyNecessary, System.StringComparison.Ordinal);

        /// <summary>True for UGG7001-UGG7004, the limits (Class 7): at least a warning whatever a project asks (spec 5a). UGG7006 is an Info a project may raise or lower.</summary>
        public static bool IsLimits(string id) =>
            id.Length == IdFormat.Length && id.StartsWith("UGG7", System.StringComparison.Ordinal)
            && !string.Equals(id, MissingLimitHalf, System.StringComparison.Ordinal);

        /// <summary>True for UGG3101-UGG3106, the narrowing guards.</summary>
        public static bool IsGuardNarrowing(string id) =>
            id.Length == IdFormat.Length && id.StartsWith("UGG31", System.StringComparison.Ordinal) && id[5] == '0' && id[6] >= '1' && id[6] <= '6';

        /// <summary>True for the findings reported in a test project: UGG3105 and UGG3106.</summary>
        public static bool IsTestProjectFinding(string id) =>
            string.Equals(id, SkipWithoutOverride, System.StringComparison.Ordinal)
            || string.Equals(id, SwallowWithoutOverride, System.StringComparison.Ordinal);

        /// <summary>True for a narrowing diagnostic: UGG3101-UGG3106 and UGG3002 (spec 5).</summary>
        public static bool IsNarrowing(string id) => IsGuardNarrowing(id) || string.Equals(id, DropWithoutOverride, System.StringComparison.Ordinal);

        /// <summary>True for a finding that is at least a warning in locked mode: the narrowings and UGG8001.</summary>
        public static bool IsAtLeastAWarningWhenLocked(string id) => IsNarrowing(id) || string.Equals(id, ThrownAwayWork, System.StringComparison.Ordinal);

        /// <summary>Prefix of the optional listing analyzer's IDs: UGGO followed by the overridden ID's number.</summary>
        public const string ListingPrefix = "UGGO";
    }
}
