namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Keys of <see cref="Microsoft.CodeAnalysis.Diagnostic.Properties"/> that areas set for other areas.</summary>
    internal static class DiagnosticProperties
    {
        /// <summary>For the narrowing IDs: the containing member, part of the site's identity in <c>ugg report --sites</c>.</summary>
        public const string SiteMember = "UggSiteMember";

        /// <summary>For the narrowing IDs: the guard kind (refuse, reject, replace, clamp, skip, swallow) or <c>drop</c>.</summary>
        public const string SiteKind = "UggSiteKind";

        /// <summary>For a replace by <c>??</c>: how the value was followed (traced to a sink, dropped, unfollowable, exposed) and where it ended.</summary>
        public const string SiteFlow = "UggSiteFlow";

        /// <summary>For the narrowing IDs: <see cref="StableHash.OfCondition(string)"/> of the condition's text.</summary>
        public const string SiteConditionHash = "UggSiteConditionHash";

        /// <summary>For the narrowing IDs: the code that runs instead of the normal path (what substitutes or drops the value), as a short snippet.</summary>
        public const string SiteCode = "UggSiteCode";

        /// <summary>For the narrowing IDs: whether the failing side of the condition is known (known, unknown or n/a).</summary>
        public const string SiteFailing = "UggSiteFailing";

        /// <summary>For the narrowing IDs: what the diverting branch does about the failure (throws, logs, counts, reason, result-reason or none).</summary>
        public const string SiteTrace = "UggSiteTrace";

        /// <summary>For the narrowing IDs: the value put in place of the tested one (constant, default, empty, computed or none).</summary>
        public const string SiteValue = "UggSiteValue";

        /// <summary>The chain from the site's trace call to the logging call, for a site traced by a call (<c>ugg report --sites</c>).</summary>
        public const string SiteChain = "UggSiteChain";

        /// <summary>For the narrowing IDs: the name of the trace or traceless rule that matched (for example <c>trace:logs</c>, <c>traceless:constant</c>).</summary>
        public const string SiteRule = "UggSiteRule";

        /// <summary>For a replace by <c>??</c>: the root of the left operand as the guard walker read it (kind:name@declaration, kind one of parameter, local, field, property, call or other).</summary>
        public const string SiteRoot = "UggSiteRoot";

        /// <summary>For a skip: "true" when the input test stopped at its depth cap and counted a local as an input.</summary>
        public const string SiteCapReached = "UggSiteCapReached";

        /// <summary>For UGG1003: the C# condition under which the arms the message names as covered are taken, so a tool need not read it from the words.</summary>
        public const string CoveredWhen = "UggCoveredWhen";

        /// <summary>For UGG1003: the C# condition under which the arms the message names as needed are taken.</summary>
        public const string NeededWhen = "UggNeededWhen";

        /// <summary>"true" when a finding rests on an unchecked assumption (Owner's Bar): reported as Info ("consider") unless the Uncertainty category is raised.</summary>
        public const string UnprovenMaybe = "UggUnprovenMaybe";

        /// <summary>For UGG0001: count of unreported <c>??</c> default and <c>??=</c> guards (invariant integer).</summary>
        public const string UnreportedCoalesceDefaults = "UggUnreportedCoalesceDefaults";

        /// <summary>For UGG0001: count of unreported <c>?.</c> guards (invariant integer).</summary>
        public const string UnreportedConditionalAccesses = "UggUnreportedConditionalAccesses";

        /// <summary>For UGG0001: count of unreported LINQ <c>Where</c> calls (invariant integer).</summary>
        public const string UnreportedWhereCalls = "UggUnreportedWhereCalls";

        /// <summary>For UGG0001: count of unreported lazy initializations (invariant integer).</summary>
        public const string UnreportedLazyInits = "UggUnreportedLazyInits";

        /// <summary>"true" on the Information for a value that is no finding because .NET gives it its meaning.</summary>
        public const string DotNetValue = "UggDotNetValue";
    }
}
