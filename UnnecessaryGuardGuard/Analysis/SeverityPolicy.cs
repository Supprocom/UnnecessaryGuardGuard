using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The severity of each finding (spec 5a). Every descriptor is NotConfigurable, so Roslyn applies no project setting to
    /// it; UGG reads the setting the project asks for and applies it itself. <c>error</c>, <c>warning</c> and
    /// <c>suggestion</c> are honoured; a request that would hide a finding (<c>none</c>, <c>silent</c>, a ruleset's or
    /// <c>NoWarn</c>'s suppression) gives a suggestion; warnings-as-errors raises a warning; Class 1, Class 2 and UGG3004 are always
    /// errors; Class 7 (UGG7001-UGG7005) is at least a warning; in locked mode (spec 5) a silent narrowing is at least a warning.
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

        /// <summary>The severity a finding with this default descriptor is reported at, in this tree (null: no tree).</summary>
        public DiagnosticSeverity SeverityOf(DiagnosticDescriptor descriptor, SyntaxTree? tree)
        {
            string id = descriptor.Id;
            if (DiagnosticIds.IsAlwaysError(id) || string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal))
            {
                return DiagnosticSeverity.Error;
            }

            DiagnosticSeverity? requested = Requested(descriptor, tree);
            DiagnosticSeverity severity = requested.GetValueOrDefault(descriptor.DefaultSeverity);
            if (DiagnosticIds.IsLimits(id))
            {
                // A limits finding is never below a warning; with no request, WarningsNotAsErrors naming it keeps it a warning.
                if (severity < DiagnosticSeverity.Warning || (requested is null && _build.WarningsNotAsErrors.Contains(id)))
                {
                    severity = DiagnosticSeverity.Warning;
                }
            }

            if (severity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(id))
            {
                severity = DiagnosticSeverity.Error;
            }

            if (_build.NarrowingLocked && DiagnosticIds.IsNarrowing(id) && !DiagnosticIds.IsLoud(id) && severity < DiagnosticSeverity.Warning)
            {
                severity = RaisedByWarningsAsErrors(id) ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
            }

            return severity;
        }

        /// <summary>True when the diagnostic is marked as resting on an unchecked assumption (Owner's Bar: Info by default).</summary>
        public static bool IsUnprovenMaybe(Diagnostic diagnostic) =>
            diagnostic.Properties.TryGetValue(DiagnosticProperties.UnprovenMaybe, out string? value)
            && string.Equals(value, "true", StringComparison.Ordinal);

        /// <summary>The same finding, reported through the descriptor of the severity the project chose.</summary>
        public Diagnostic Apply(Diagnostic diagnostic)
        {
            if (UggDescriptors.Find(diagnostic.Id) is not { } descriptor || string.Equals(diagnostic.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
            {
                return diagnostic;
            }

            if (IsUnprovenMaybe(diagnostic))
            {
                DiagnosticSeverity maybeSeverity = Configured(
                    diagnostic.Location.SourceTree,
                    "dotnet_analyzer_diagnostic.category-" + UggDescriptors.UncertaintyCategory + ".severity")
                    ?? DiagnosticSeverity.Info;
                if (maybeSeverity < DiagnosticSeverity.Info)
                {
                    maybeSeverity = DiagnosticSeverity.Info;
                }
                else if (maybeSeverity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(diagnostic.Id))
                {
                    maybeSeverity = DiagnosticSeverity.Error;
                }

                return maybeSeverity == diagnostic.Severity
                    ? diagnostic
                    : Diagnostic.Create(
                        UggDescriptors.For(diagnostic.Id, maybeSeverity),
                        diagnostic.Location,
                        diagnostic.AdditionalLocations,
                        diagnostic.Properties,
                        diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
            }

            DiagnosticSeverity severity = SeverityOf(descriptor, diagnostic.Location.SourceTree);
            if (severity == diagnostic.Severity)
            {
                return diagnostic;
            }

            return Diagnostic.Create(
                UggDescriptors.For(diagnostic.Id, severity),
                diagnostic.Location,
                diagnostic.AdditionalLocations,
                diagnostic.Properties,
                diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        // The project's request for this ID, in the compiler's order: a NoWarn or ruleset suppression, the ID in the file's
        // editorconfig, the ID in a global config, the ID in a ruleset or command-line option, the category, and the bulk key.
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

        // MSBuild translates WarningsNotAsErrors into /warnaserror-:ID (SpecificDiagnosticOptions[ID] = Warn) and
        // WarningsAsErrors into /warnaserror+:ID (SpecificDiagnosticOptions[ID] = Error). Those options act only on warnings,
        // so they must not lower an error to a warning or override a category severity that chose a suggestion.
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
