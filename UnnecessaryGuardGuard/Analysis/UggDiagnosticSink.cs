using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The one way an area reports a diagnostic. It applies overrides (spec section 5): a covered diagnostic is counted,
    /// not reported. UGG3003 and UGG3004 are about override blocks themselves and are never covered. An uncovered UGG3001
    /// or UGG3002 is kept back for the baseline (spec section 9), which the finishing area applies.
    /// </summary>
    internal sealed class UggDiagnosticSink
    {
        private readonly IOverrideIndex _overrides;
        private readonly ConcurrentDictionary<string, int> _overrideCounts = new(StringComparer.Ordinal);
        private readonly ConcurrentQueue<Diagnostic> _deferred = new();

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

            if (IsBaselineable(diagnostic.Id))
            {
                _deferred.Enqueue(diagnostic);
                return;
            }

            report(diagnostic);
        }

        /// <summary>The UGG3001 and UGG3002 diagnostics no override covered, in the order they arrived.</summary>
        public IReadOnlyList<Diagnostic> Deferred() => _deferred.ToArray();

        public static bool IsOverridable(string id) =>
            !string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.OverrideMissingLine, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.StaleBaselineEntry, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.SuppressionAttribute, StringComparison.Ordinal);

        private static bool IsBaselineable(string id) =>
            string.Equals(id, DiagnosticIds.GuardWithoutOverride, StringComparison.Ordinal)
            || string.Equals(id, DiagnosticIds.DropWithoutOverride, StringComparison.Ordinal);
    }
}
