using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>The probe's diagnostics as the two CompilationWithAnalyzers queries return them.</summary>
    internal sealed record RouteOutcome(ImmutableArray<Diagnostic> AnalyzerDiagnostics, ImmutableArray<Diagnostic> AllDiagnostics, ImmutableArray<Diagnostic> ResultDiagnostics)
    {
        /// <summary>True when each query (and the analysis result) returned exactly one diagnostic, an Error that nothing suppressed.</summary>
        public bool IsUnsuppressedErrorFromBoth => IsUnsuppressedError(AnalyzerDiagnostics) && IsUnsuppressedError(AllDiagnostics) && IsUnsuppressedError(ResultDiagnostics);

        /// <summary>Every observable property of what both queries returned, as one comparable string.</summary>
        public string Summary => "analyzer=[" + Describe(AnalyzerDiagnostics) + "] all=[" + Describe(AllDiagnostics) + "] result=[" + Describe(ResultDiagnostics) + "]";

        public static bool IsUnsuppressedError(ImmutableArray<Diagnostic> diagnostics) =>
            diagnostics.Length == 1
            && diagnostics[0].Severity == DiagnosticSeverity.Error
            && !diagnostics[0].IsSuppressed
            && !diagnostics[0].IsWarningAsError;

        private static string Describe(ImmutableArray<Diagnostic> diagnostics) =>
            string.Join(
                ",",
                diagnostics.Select(d => string.Create(
                    CultureInfo.InvariantCulture,
                    $"{d.Id}:{d.Severity}:default={d.DefaultSeverity}:suppressed={d.IsSuppressed}:warnAsError={d.IsWarningAsError}:enabled={d.Descriptor.IsEnabledByDefault}:level={d.WarningLevel}")));
    }
}
