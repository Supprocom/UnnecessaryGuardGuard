namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Keys of <see cref="Microsoft.CodeAnalysis.Diagnostic.Properties"/> that areas set for other areas.</summary>
    internal static class DiagnosticProperties
    {
        /// <summary>Semicolon-separated line keys an override of this diagnostic needs, e.g. <c>Guard:;From:;Not fixed there:;Proof:;Trace:</c>. Absent means <c>Why:</c>.</summary>
        public const string RequiredLines = "UggRequiredLines";

        /// <summary>For the narrowing IDs: the containing member, as the baseline writes it.</summary>
        public const string BaselineMember = "UggBaselineMember";

        /// <summary>For the narrowing IDs: the guard kind (refuse, reject, replace, clamp, skip, swallow) or <c>drop</c>.</summary>
        public const string BaselineKind = "UggBaselineKind";

        /// <summary>For the narrowing IDs: <see cref="StableHash.OfCondition(string)"/> of the condition's text.</summary>
        public const string BaselineConditionHash = "UggBaselineConditionHash";
    }
}
