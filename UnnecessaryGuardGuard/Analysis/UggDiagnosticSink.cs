using System;
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The one way an area reports a diagnostic. It applies overrides (spec section 5): a covered diagnostic is counted,
    /// not reported. UGG3003 and UGG3004 are about override blocks themselves and are never covered.
    /// </summary>
    internal sealed class UggDiagnosticSink
    {
        private readonly IOverrideIndex _overrides;
        private readonly ConcurrentDictionary<string, int> _overrideCounts = new(StringComparer.Ordinal);

        public UggDiagnosticSink(IOverrideIndex overrides) => _overrides = overrides;

        /// <summary>Overrides applied so far, by overridden ID.</summary>
        public ConcurrentDictionary<string, int> OverrideCounts => _overrideCounts;

        public void Report(Diagnostic diagnostic, Action<Diagnostic> report)
        {
            if (IsOverridable(diagnostic.Id) && diagnostic.Location.IsInSource && _overrides.TryCover(diagnostic))
            {
                _overrideCounts.AddOrUpdate(diagnostic.Id, 1, (_, count) => count + 1);
                return;
            }

            report(diagnostic);
        }

        public static bool IsOverridable(string id) =>
            !string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.OverrideMissingLine, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.StaleBaselineEntry, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.SuppressionAttribute, StringComparison.Ordinal);
    }
}
