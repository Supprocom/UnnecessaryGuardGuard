using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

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
        private readonly Compilation? _compilation;
        private readonly AnalyzerConfigOptionsProvider? _options;
        private readonly BuildProperties? _build;
        private readonly ConcurrentDictionary<string, int> _overrideCounts = new(StringComparer.Ordinal);
        private readonly ConcurrentQueue<Diagnostic> _deferred = new();
        private readonly ConcurrentQueue<Diagnostic> _overridden = new();
        private readonly ConcurrentQueue<(string File, int Line, string Message)> _reportedNeverFires = new();

        /// <summary>A sink that reports every finding at its default severity (for tests of the override rules).</summary>
        public UggDiagnosticSink(IOverrideIndex overrides)
            : this(overrides, policy: null, compilation: null, options: null, build: null)
        {
        }

        public UggDiagnosticSink(IOverrideIndex overrides, SeverityPolicy? policy)
            : this(overrides, policy, compilation: null, options: null, build: null)
        {
        }

        public UggDiagnosticSink(
            IOverrideIndex overrides,
            SeverityPolicy? policy,
            Compilation? compilation,
            AnalyzerConfigOptionsProvider? options,
            BuildProperties? build)
        {
            _overrides = overrides;
            _policy = policy;
            _compilation = compilation;
            _options = options;
            _build = build;
        }

        /// <summary>Overrides applied so far, by overridden ID.</summary>
        public ConcurrentDictionary<string, int> OverrideCounts => _overrideCounts;

        /// <summary>True when an override covers <paramref name="diagnostic"/>, without marking the override block as used.</summary>
        public bool IsCoveredByOverride(Diagnostic diagnostic) =>
            IsOverridable(diagnostic.Id) && diagnostic.Location.IsInSource && _overrides.WouldCover(diagnostic);

        /// <summary>Covers <paramref name="diagnostic"/> with an override if one matches, without reporting or queuing it when none does.</summary>
        public bool TryCoverOnly(Diagnostic diagnostic)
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

            return false;
        }

        /// <summary>The severity <paramref name="diagnostic"/> would have in this build, or <see langword="null"/> when suppressed.</summary>
        public DiagnosticSeverity? EffectiveSeverity(Diagnostic diagnostic)
        {
            if (WithChosenSeverity(diagnostic) is not { } reported)
            {
                return null;
            }

            if (_build is { NarrowingLocked: false } build
                && _compilation is { } compilation
                && UggDescriptors.Find(reported.Id) is { } descriptor)
            {
                return UnlockedSeverityOf(reported, descriptor, compilation, build, _options);
            }

            return reported.Severity;
        }

        /// <summary>Reports a finding unless an override covers it. Returns true when an override covered it (it is counted, not reported).</summary>
        public bool Report(Diagnostic diagnostic, Action<Diagnostic> report)
        {
            if (TryCoverOnly(diagnostic))
            {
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

        private static DiagnosticSeverity? UnlockedSeverityOf(
            Diagnostic reported,
            DiagnosticDescriptor descriptor,
            Compilation compilation,
            BuildProperties build,
            AnalyzerConfigOptionsProvider? options)
        {
            string id = reported.Id;
            SyntaxTree? tree = reported.Location.SourceTree;
            var specific = compilation.Options.SpecificDiagnosticOptions;
            bool hasSpecific = specific.TryGetValue(id, out ReportDiagnostic fromOptions);
            if (hasSpecific && fromOptions == ReportDiagnostic.Suppress)
            {
                return null;
            }

            SyntaxTreeOptionsProvider? trees = compilation.Options.SyntaxTreeOptionsProvider;
            if (tree is not null && trees is not null
                && trees.TryGetDiagnosticValue(tree, id, CancellationToken.None, out ReportDiagnostic inTree)
                && inTree != ReportDiagnostic.Default)
            {
                return MapReportDiagnostic(inTree);
            }

            if (trees is not null
                && trees.TryGetGlobalDiagnosticValue(id, CancellationToken.None, out ReportDiagnostic global)
                && global != ReportDiagnostic.Default)
            {
                return MapReportDiagnostic(global);
            }

            if (hasSpecific && !FromWarningsAsErrorsOption(id, fromOptions, build) && fromOptions != ReportDiagnostic.Default)
            {
                return MapReportDiagnostic(fromOptions);
            }

            if (SeverityPolicy.IsUnprovenMaybe(reported) && reported.Severity > DiagnosticSeverity.Info)
            {
                return reported.Severity;
            }

            if (options is not null
                && (TryConfiguredSeverity(options, tree, "dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity", out var categorySeverity)
                    || TryConfiguredSeverity(options, tree, "dotnet_analyzer_diagnostic.severity", out categorySeverity)))
            {
                return categorySeverity;
            }

            return reported.Severity;
        }

        private static bool FromWarningsAsErrorsOption(string id, ReportDiagnostic option, BuildProperties build) =>
            (option == ReportDiagnostic.Warn && build.WarningsNotAsErrors.Contains(id))
            || (option == ReportDiagnostic.Error && build.WarningsAsErrors.Contains(id));

        private static bool TryConfiguredSeverity(AnalyzerConfigOptionsProvider options, SyntaxTree? tree, string key, out DiagnosticSeverity? severity)
        {
            if (tree is not null && options.GetOptions(tree).TryGetValue(key, out string? inTree) && TryParseSeverity(inTree, out severity))
            {
                return true;
            }

            if (options.GlobalOptions.TryGetValue(key, out string? global) && TryParseSeverity(global, out severity))
            {
                return true;
            }

            severity = null;
            return false;
        }

        private static DiagnosticSeverity? MapReportDiagnostic(ReportDiagnostic value) => value switch
        {
            ReportDiagnostic.Error => DiagnosticSeverity.Error,
            ReportDiagnostic.Warn => DiagnosticSeverity.Warning,
            ReportDiagnostic.Info => DiagnosticSeverity.Info,
            ReportDiagnostic.Hidden => DiagnosticSeverity.Hidden,
            ReportDiagnostic.Suppress or ReportDiagnostic.Default => null,
            _ => throw new System.Diagnostics.UnreachableException("A ReportDiagnostic member has no branch here."),
        };

        private static bool TryParseSeverity(string? value, out DiagnosticSeverity? severity)
        {
            switch (value?.Trim().ToUpperInvariant())
            {
                case "ERROR":
                    severity = DiagnosticSeverity.Error;
                    return true;
                case "WARNING":
                    severity = DiagnosticSeverity.Warning;
                    return true;
                case "SUGGESTION":
                    severity = DiagnosticSeverity.Info;
                    return true;
                case "SILENT":
                    severity = DiagnosticSeverity.Hidden;
                    return true;
                case "NONE":
                    severity = null;
                    return true;
                default:
                    severity = null;
                    return false;
            }
        }
    }
}
