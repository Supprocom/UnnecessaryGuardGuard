using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The one way an area reports a diagnostic. It applies overrides (spec section 5): a covered diagnostic is counted, not
    /// reported. UGG3003 and UGG3004 are about override blocks themselves and are never covered. Every finding is then
    /// reported at the severity the project chose (spec 5a, <see cref="SeverityPolicy"/>). A narrowing no override covers is
    /// kept back until the end of the compilation, where the finishing step drops those a limits or Class 1 error already
    /// stands for (one cause, one error) and reports the rest.
    /// </summary>
    internal sealed class UggDiagnosticSink
    {
        private readonly IOverrideIndex _overrides;
        private readonly SeverityPolicy? _policy;
        private readonly ConcurrentDictionary<string, int> _overrideCounts = new(StringComparer.Ordinal);
        private readonly ConcurrentQueue<Diagnostic> _deferred = new();
        private readonly ConcurrentQueue<Diagnostic> _overridden = new();
        private readonly ConcurrentQueue<(string File, int Line, string Message)> _reportedNeverFires = new();

        /// <summary>A sink that reports every finding at its default severity (for tests of the override rules).</summary>
        public UggDiagnosticSink(IOverrideIndex overrides)
            : this(overrides, policy: null)
        {
        }

        public UggDiagnosticSink(IOverrideIndex overrides, SeverityPolicy? policy)
        {
            _overrides = overrides;
            _policy = policy;
        }

        /// <summary>Overrides applied so far, by overridden ID.</summary>
        public ConcurrentDictionary<string, int> OverrideCounts => _overrideCounts;

        /// <summary>True when an override covers <paramref name="diagnostic"/>, without marking the override block as used.</summary>
        public bool IsCoveredByOverride(Diagnostic diagnostic) =>
            IsOverridable(diagnostic.Id) && diagnostic.Location.IsInSource && _overrides.WouldCover(diagnostic);

        /// <summary>Reports a finding unless an override covers it. Returns true when an override covered it (it is counted, not reported).</summary>
        public bool Report(Diagnostic diagnostic, Action<Diagnostic> report)
        {
            if (IsOverridable(diagnostic.Id) && diagnostic.Location.IsInSource && _overrides.TryCover(diagnostic))
            {
                _overrideCounts.AddOrUpdate(diagnostic.Id, 1, (_, count) => count + 1);
                if (DiagnosticIds.IsNarrowing(diagnostic.Id))
                {
                    _overridden.Enqueue(diagnostic);
                }

                return true;
            }

            if (DiagnosticIds.IsNarrowing(diagnostic.Id))
            {
                _deferred.Enqueue(diagnostic);
                return false;
            }

            if (WithChosenSeverity(diagnostic) is { } reported)
            {
                if (string.Equals(reported.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal))
                {
                    var span = reported.Location.GetMappedLineSpan();
                    if (!string.IsNullOrEmpty(span.Path))
                    {
                        _reportedNeverFires.Enqueue((Path.GetFullPath(span.Path), span.StartLinePosition.Line + 1, reported.GetMessage(CultureInfo.InvariantCulture)));
                    }
                }

                report(reported);
            }

            return false;
        }

        /// <summary>Reports a kept-back narrowing (see <see cref="Deferred"/>) at the severity the project chose, and returns what it reported.</summary>
        public Diagnostic ReportDeferred(Diagnostic diagnostic, Action<Diagnostic> report)
        {
            var reported = WithChosenSeverity(diagnostic) ?? diagnostic;
            report(reported);
            return reported;
        }

        /// <summary>The narrowings an override covered, in the order they arrived.</summary>
        public IReadOnlyList<Diagnostic> Overridden() => _overridden.ToArray();

        /// <summary>The narrowings no override covered, in the order they arrived.</summary>
        public IReadOnlyList<Diagnostic> Deferred() => _deferred.ToArray();

        /// <summary>Reported <c>UGG1001</c> findings (full path, 1-based line, message), for matching unreported guard sites.</summary>
        public IReadOnlyList<(string File, int Line, string Message)> ReportedNeverFires() => _reportedNeverFires.ToArray();

        public static bool IsOverridable(string id) =>
            !string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.OverrideMissingLine, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal)
            && !string.Equals(id, DiagnosticIds.LimitSettingRejected, StringComparison.Ordinal);

        private Diagnostic? WithChosenSeverity(Diagnostic diagnostic) => _policy is null ? diagnostic : _policy.Apply(diagnostic);
    }
}
