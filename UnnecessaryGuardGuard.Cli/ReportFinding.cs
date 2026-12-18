namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>One UGG or UGGO diagnostic result for a project: rule ID, SARIF level, file path (empty when none), 1-based line (0 when none) and message.</summary>
    internal sealed record ReportFinding(string Project, string Id, string Level, string File, int Line, string Message)
    {
        /// <summary>True for the compiler's analyzer-exception diagnostics (AD0001, AD0002).</summary>
        public static bool IsAnalyzerCrashId(string id) =>
            string.Equals(id, "AD0001", System.StringComparison.Ordinal) || string.Equals(id, "AD0002", System.StringComparison.Ordinal);

        /// <summary>True when the analyzer-exception message names one of UGG's analyzers.</summary>
        public static bool IsFromUgg(string message) =>
            message.Contains("UnnecessaryGuardGuard", System.StringComparison.Ordinal);

        /// <summary>True when this finding is a crash of one of UGG's analyzers.</summary>
        public bool IsAnalyzerCrash => IsAnalyzerCrashId(Id) && IsFromUgg(Message);
    }
}
