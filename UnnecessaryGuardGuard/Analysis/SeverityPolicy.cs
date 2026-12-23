using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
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

            if (_build.InjectedLock)
            {
                return AsTheBuildSays(descriptor, tree);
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

            if (DiagnosticIds.IsAtLeastAWarningWhenLocked(id) && severity is DiagnosticSeverity.Hidden or DiagnosticSeverity.Info)
            {
                severity = RaisedByWarningsAsErrors(id) ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
            }

            return severity;
        }

        // The severity the project's own build would give; a finding the project switched off is still shown, at its default severity.
        private DiagnosticSeverity AsTheBuildSays(DiagnosticDescriptor descriptor, SyntaxTree? tree)
        {
            DiagnosticSeverity severity = SwitchedOff(descriptor, tree)
                ? descriptor.DefaultSeverity
                : Requested(descriptor, tree) ?? descriptor.DefaultSeverity;
            return severity == DiagnosticSeverity.Warning && RaisedByWarningsAsErrors(descriptor.Id) ? DiagnosticSeverity.Error : severity;
        }

        // NoWarn, or none or silent in the setting that counts for the ID: its own line first, then its category or all analyzers.
        private bool SwitchedOff(DiagnosticDescriptor descriptor, SyntaxTree? tree)
        {
            string id = descriptor.Id;
            if (_compilation.Options.SpecificDiagnosticOptions.TryGetValue(id, out ReportDiagnostic specific) && specific == ReportDiagnostic.Suppress)
            {
                return true;
            }

            if (tree is null)
            {
                return ProjectSetting(descriptor) is ReportDiagnostic.Suppress or ReportDiagnostic.Hidden;
            }

            SyntaxTreeOptionsProvider? trees = _compilation.Options.SyntaxTreeOptionsProvider;
            if (trees is not null
                && (trees.TryGetDiagnosticValue(tree, id, CancellationToken.None, out ReportDiagnostic own) || trees.TryGetGlobalDiagnosticValue(id, CancellationToken.None, out own))
                && own != ReportDiagnostic.Default)
            {
                return own is ReportDiagnostic.Suppress or ReportDiagnostic.Hidden;
            }

            return Said(tree, "dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity") is { } grouped
                ? grouped == ReportDiagnostic.Suppress || IsSilent(tree, "dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity")
                : Said(tree, BulkKey) == ReportDiagnostic.Suppress || IsSilent(tree, BulkKey);
        }

        private bool IsSilent(SyntaxTree tree, string key) =>
            string.Equals((_options.GetOptions(tree).TryGetValue(key, out string? inTree) ? inTree : RawGlobal(key))?.Trim(), "silent", StringComparison.OrdinalIgnoreCase);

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
                switch (ProjectSetting(descriptor))
                {
                    case ReportDiagnostic.Suppress:
                        return null;
                    case { } said when Map(said) is { } severity:
                        return Recreate(diagnostic, UggDescriptors.For(diagnostic.Id, severity));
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

        // The one place that says which setting counts for a finding on the whole project, which has no file: the strictest of what
        // .editorconfig and global settings say for the project's files, where a file they say nothing for counts at the default.
        // A generated file says nothing about the project while there is another one. The summary is no finding: a setting for its
        // category or for all analyzers can switch it off and never raise it; only its own ID's line does.
        // Null when nothing is said for any. NoWarn and global per-ID settings are the compiler's, and it applies them itself.
        private ReportDiagnostic? ProjectSetting(DiagnosticDescriptor descriptor)
        {
            SyntaxTreeOptionsProvider? perId = _compilation.Options.SyntaxTreeOptionsProvider;
            string category = "dotnet_analyzer_diagnostic.category-" + descriptor.Category + ".severity";
            List<SyntaxTree> trees = _compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(_options, tree)).ToList();
            if (trees.Count == 0)
            {
                trees = _compilation.SyntaxTrees.ToList();
            }

            List<SyntaxTree> written = trees.Where(tree => !GeneratedFiles.Is(_compilation, tree)).ToList();
            if (written.Count > 0)
            {
                trees = written;
            }

            bool summary = string.Equals(descriptor.Id, DiagnosticIds.Summary, StringComparison.Ordinal);
            ReportDiagnostic? Grouped(SyntaxTree? tree) =>
                (Said(tree, category) ?? Said(tree, BulkKey)) is { } grouped && (!summary || grouped == ReportDiagnostic.Suppress) ? grouped : null;

            if (trees.Count == 0)
            {
                return Grouped(tree: null);
            }

            ReportDiagnostic? strictest = null;
            bool silentSomewhere = false;
            foreach (SyntaxTree tree in trees)
            {
                ReportDiagnostic? said = perId is not null
                    && perId.TryGetDiagnosticValue(tree, descriptor.Id, CancellationToken.None, out ReportDiagnostic own)
                    && own != ReportDiagnostic.Default
                        ? own
                        : Grouped(tree);
                if (said is { } value)
                {
                    strictest = Stricter(strictest, value);
                }
                else
                {
                    silentSomewhere = true;
                }
            }

            return strictest is { } set && silentSomewhere ? Stricter(set, ReportOf(descriptor.DefaultSeverity)) : strictest;
        }

        private ReportDiagnostic? Said(SyntaxTree? tree, string key)
        {
            string? raw = tree is not null && _options.GetOptions(tree).TryGetValue(key, out string? inTree) ? inTree : RawGlobal(key);
            return raw?.Trim().ToUpperInvariant() switch
            {
                "ERROR" => ReportDiagnostic.Error,
                "WARNING" => ReportDiagnostic.Warn,
                "SUGGESTION" or "SILENT" => ReportDiagnostic.Info,
                "NONE" => ReportDiagnostic.Suppress,
                _ => null,
            };
        }

        // From the least strict.
        private static readonly ReportDiagnostic[] Strictness =
        {
            ReportDiagnostic.Suppress,
            ReportDiagnostic.Hidden,
            ReportDiagnostic.Info,
            ReportDiagnostic.Warn,
            ReportDiagnostic.Error,
        };

        private static ReportDiagnostic Stricter(ReportDiagnostic? first, ReportDiagnostic second) =>
            first is { } held && Array.IndexOf(Strictness, held) > Array.IndexOf(Strictness, second) ? held : second;

        private static ReportDiagnostic ReportOf(DiagnosticSeverity severity) => severity switch
        {
            DiagnosticSeverity.Error => ReportDiagnostic.Error,
            DiagnosticSeverity.Warning => ReportDiagnostic.Warn,
            DiagnosticSeverity.Info => ReportDiagnostic.Info,
            DiagnosticSeverity.Hidden => ReportDiagnostic.Hidden,
            _ => throw new UnreachableException("A DiagnosticSeverity member has no branch here."),
        };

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
                DiagnosticSeverity maybeSeverity = Configured(
                    diagnostic.Location.SourceTree,
                    "dotnet_analyzer_diagnostic.category-" + UggDescriptors.UncertaintyCategory + ".severity") is { } configured
                    ? configured
                    : DiagnosticSeverity.Info;
                if (maybeSeverity == DiagnosticSeverity.Hidden)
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

            if (tree is null)
            {
                return ProjectSetting(descriptor) is { } said ? Map(said) : null;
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
