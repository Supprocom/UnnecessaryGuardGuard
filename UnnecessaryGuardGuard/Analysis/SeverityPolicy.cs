using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// Selects the descriptor through which a finding is reported. Without <c>UnnecessaryGuardGuardNarrowingLocked=true</c>,
    /// findings use configurable descriptors at their default severities so standard compiler and editorconfig severity and
    /// suppression settings apply. With <c>UnnecessaryGuardGuardNarrowingLocked=true</c>, findings use locked descriptors
    /// (NotConfigurable and Compiler-tagged) at the locked severity floors.
    /// </summary>
    internal sealed class SeverityPolicy
    {
        private const string BulkKey = "dotnet_analyzer_diagnostic.severity";

        private readonly Compilation _compilation;
        private readonly AnalyzerConfigOptionsProvider _options;
        private readonly BuildProperties _build;

        public SeverityPolicy(Compilation compilation, AnalyzerConfigOptionsProvider options, BuildProperties build)
        {
            _compilation = compilation;
            _options = options;
            _build = build;
        }

        /// <summary>True when the diagnostic is marked as resting on an unchecked assumption (Owner's Bar: Info by default).</summary>
        public static bool IsUnprovenMaybe(Diagnostic diagnostic) =>
            diagnostic.Properties.TryGetValue(DiagnosticProperties.UnprovenMaybe, out string? value)
            && string.Equals(value, "true", StringComparison.Ordinal);

        /// <summary>The locked severity of a finding with this default descriptor in this tree (used when <see cref="BuildProperties.NarrowingLocked"/> is true).</summary>
        public DiagnosticSeverity LockedSeverityOf(DiagnosticDescriptor descriptor, SyntaxTree? tree)
        {
            string id = descriptor.Id;
            if (DiagnosticIds.IsAlwaysError(id)
                || string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal)
                || string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal)
                || string.Equals(id, DiagnosticIds.LimitSettingRejected, StringComparison.Ordinal))
            {
                return DiagnosticSeverity.Error;
            }

            DiagnosticSeverity? requested = Requested(descriptor, tree);
            DiagnosticSeverity severity = requested.GetValueOrDefault(DiagnosticIds.IsLimits(id) ? DiagnosticSeverity.Error : descriptor.DefaultSeverity);
            if (DiagnosticIds.IsLimits(id) && (severity < DiagnosticSeverity.Warning || (requested is null && _build.WarningsNotAsErrors.Contains(id))))
            {
                severity = DiagnosticSeverity.Warning;
            }

            if (severity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(id))
            {
                severity = DiagnosticSeverity.Error;
            }

            // UGG override: UGG7001
            // Why: a narrowing is at least a Warning: the comparison is Roslyn's own order of DiagnosticSeverity (Hidden, Info, Warning, Error), a floor and not a limit.
            if (DiagnosticIds.IsNarrowing(id) && severity < DiagnosticSeverity.Warning)
            {
                severity = RaisedByWarningsAsErrors(id) ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
            }

            return severity;
        }

        /// <summary>Reports the finding through a configurable descriptor by default (returning null when suppressed at <see cref="Location.None"/>), or through a locked descriptor when <see cref="BuildProperties.NarrowingLocked"/> is true.</summary>
        public Diagnostic? Apply(Diagnostic diagnostic)
        {
            if (!_build.NarrowingLocked)
            {
                return ApplyUnlocked(diagnostic);
            }

            return ApplyLocked(diagnostic);
        }

        /// <summary>Creates a locked override-listing diagnostic (at least Info, never hidden).</summary>
        public Diagnostic CreateLockedListing(DiagnosticDescriptor listingDescriptor, Location location, string message)
        {
            DiagnosticSeverity? requested = Requested(listingDescriptor, location.SourceTree);
            DiagnosticSeverity severity = requested.GetValueOrDefault(DiagnosticSeverity.Info);
            if (severity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(listingDescriptor.Id))
            {
                severity = DiagnosticSeverity.Error;
            }

            return Diagnostic.Create(ListingDescriptors.ForLocked(listingDescriptor.Id, severity), location, message);
        }

        private Diagnostic? ApplyUnlocked(Diagnostic diagnostic)
        {
            if (UggDescriptors.Find(diagnostic.Id) is not { } descriptor)
            {
                return diagnostic;
            }

            if (diagnostic.Location == Location.None && !HasPerIdOption(diagnostic.Id, tree: null))
            {
                string? raw = RawGlobal("dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity") ?? RawGlobal(BulkKey);
                switch (raw?.Trim().ToUpperInvariant())
                {
                    case "NONE":
                        return null;
                    case "ERROR":
                        return Recreate(diagnostic, UggDescriptors.For(diagnostic.Id, DiagnosticSeverity.Error));
                    case "WARNING":
                        return Recreate(diagnostic, UggDescriptors.For(diagnostic.Id, DiagnosticSeverity.Warning));
                    case "SUGGESTION":
                    case "SILENT":
                        return Recreate(diagnostic, UggDescriptors.For(diagnostic.Id, DiagnosticSeverity.Info));
                    default:
                        break;
                }
            }

            if (!IsUnprovenMaybe(diagnostic) || string.Equals(diagnostic.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
            {
                return diagnostic;
            }

            SyntaxTree? tree = diagnostic.Location.SourceTree;
            string uncertaintyKey = "dotnet_analyzer_diagnostic.category-" + UggDescriptors.UncertaintyCategory + ".severity";
            if (!HasPerIdOption(diagnostic.Id, tree) && Configured(tree, uncertaintyKey) is { } raised && raised > DiagnosticSeverity.Info)
            {
                return Recreate(diagnostic, UggDescriptors.For(diagnostic.Id, raised));
            }

            return diagnostic;
        }

        private static Diagnostic Recreate(Diagnostic diagnostic, DiagnosticDescriptor descriptor) =>
            Diagnostic.Create(
                descriptor,
                diagnostic.Location,
                diagnostic.AdditionalLocations,
                diagnostic.Properties,
                diagnostic.GetMessage(CultureInfo.InvariantCulture));

        private string? RawGlobal(string key) =>
            _options.GlobalOptions.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value) ? value : null;

        private Diagnostic ApplyLocked(Diagnostic diagnostic)
        {
            if (string.Equals(diagnostic.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
            {
                return Recreate(diagnostic, UggDescriptors.ForLocked(DiagnosticIds.Summary, DiagnosticSeverity.Info));
            }

            if (UggDescriptors.Find(diagnostic.Id) is not { } descriptor)
            {
                return diagnostic;
            }

            if (IsUnprovenMaybe(diagnostic))
            {
                // UGG override: UGG7001
                // Why: an unproven maybe is at least an Info: the default and the floor below are Roslyn's own DiagnosticSeverity order (Hidden, Info, Warning, Error), not a limit.
                DiagnosticSeverity maybeSeverity = Configured(
                    diagnostic.Location.SourceTree,
                    "dotnet_analyzer_diagnostic.category-" + UggDescriptors.UncertaintyCategory + ".severity")
                    ?? DiagnosticSeverity.Info;
                // UGG override: UGG7001
                // Why: the floor of an unproven maybe is Info, in Roslyn's own DiagnosticSeverity order (Hidden, Info, Warning, Error).
                if (maybeSeverity < DiagnosticSeverity.Info)
                {
                    maybeSeverity = DiagnosticSeverity.Info;
                }
                else if (maybeSeverity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(diagnostic.Id))
                {
                    maybeSeverity = DiagnosticSeverity.Error;
                }

                return Diagnostic.Create(
                    UggDescriptors.ForLocked(diagnostic.Id, maybeSeverity),
                    diagnostic.Location,
                    diagnostic.AdditionalLocations,
                    diagnostic.Properties,
                    diagnostic.GetMessage(CultureInfo.InvariantCulture));
            }

            DiagnosticSeverity severity = LockedSeverityOf(descriptor, diagnostic.Location.SourceTree);
            return Diagnostic.Create(
                UggDescriptors.ForLocked(diagnostic.Id, severity),
                diagnostic.Location,
                diagnostic.AdditionalLocations,
                diagnostic.Properties,
                diagnostic.GetMessage(CultureInfo.InvariantCulture));
        }

        private bool HasPerIdOption(string id, SyntaxTree? tree)
        {
            if (_compilation.Options.SpecificDiagnosticOptions.ContainsKey(id))
            {
                return true;
            }

            SyntaxTreeOptionsProvider? trees = _compilation.Options.SyntaxTreeOptionsProvider;
            return trees is not null
                && ((tree is not null && trees.TryGetDiagnosticValue(tree, id, CancellationToken.None, out _))
                    || trees.TryGetGlobalDiagnosticValue(id, CancellationToken.None, out _));
        }

        private DiagnosticSeverity? Requested(DiagnosticDescriptor descriptor, SyntaxTree? tree)
        {
            string id = descriptor.Id;
            ImmutableDictionary<string, ReportDiagnostic> specific = _compilation.Options.SpecificDiagnosticOptions;
            if (specific.TryGetValue(id, out ReportDiagnostic fromOptions) && fromOptions == ReportDiagnostic.Suppress)
            {
                return DiagnosticSeverity.Info;
            }

            SyntaxTreeOptionsProvider? trees = _compilation.Options.SyntaxTreeOptionsProvider;
            if (tree is not null && trees is not null && trees.TryGetDiagnosticValue(tree, id, CancellationToken.None, out ReportDiagnostic inTree) && Map(inTree) is { } treeSeverity)
            {
                return treeSeverity;
            }

            if (trees is not null && trees.TryGetGlobalDiagnosticValue(id, CancellationToken.None, out ReportDiagnostic global) && Map(global) is { } globalSeverity)
            {
                return globalSeverity;
            }

            if (specific.ContainsKey(id) && !FromWarningsAsErrorsOption(id, fromOptions) && Map(fromOptions) is { } optionSeverity)
            {
                return optionSeverity;
            }

            return Configured(tree, "dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity") ?? Configured(tree, BulkKey);
        }

        private bool FromWarningsAsErrorsOption(string id, ReportDiagnostic option) =>
            (option == ReportDiagnostic.Warn && _build.WarningsNotAsErrors.Contains(id))
            || (option == ReportDiagnostic.Error && _build.WarningsAsErrors.Contains(id));

        private DiagnosticSeverity? Configured(SyntaxTree? tree, string key)
        {
            if (tree is not null && _options.GetOptions(tree).TryGetValue(key, out string? inTree) && Parse(inTree) is { } treeSeverity)
            {
                return treeSeverity;
            }

            return _options.GlobalOptions.TryGetValue(key, out string? global) ? Parse(global) : null;
        }

        private bool RaisedByWarningsAsErrors(string id)
        {
            if (_build.WarningsNotAsErrors.Contains(id))
            {
                return false;
            }

            if (_build.TreatWarningsAsErrors || _build.WarningsAsErrors.Contains(id))
            {
                return true;
            }

            return _compilation.Options.GeneralDiagnosticOption == ReportDiagnostic.Error
                && !(_compilation.Options.SpecificDiagnosticOptions.TryGetValue(id, out ReportDiagnostic specific) && specific == ReportDiagnostic.Warn);
        }

        private static DiagnosticSeverity? Map(ReportDiagnostic value) => value switch
        {
            ReportDiagnostic.Error => DiagnosticSeverity.Error,
            ReportDiagnostic.Warn => DiagnosticSeverity.Warning,
            ReportDiagnostic.Info or ReportDiagnostic.Hidden or ReportDiagnostic.Suppress => DiagnosticSeverity.Info,
            ReportDiagnostic.Default => null,
            _ => throw new UnreachableException("A ReportDiagnostic member has no branch here."),
        };

        private static DiagnosticSeverity? Parse(string? value)
        {
            switch (value?.Trim().ToUpperInvariant())
            {
                case "ERROR":
                    return DiagnosticSeverity.Error;
                case "WARNING":
                    return DiagnosticSeverity.Warning;
                case "SUGGESTION":
                case "SILENT":
                case "NONE":
                    return DiagnosticSeverity.Info;
                default:
                    return null;
            }
        }
    }
}
