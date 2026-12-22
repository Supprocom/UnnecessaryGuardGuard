using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>Whether another analyzer's rule is shown in a file, in the compiler's order of precedence.</summary>
    internal static class RuleSeverity
    {
        public static bool IsShown(Compilation compilation, AnalyzerConfigOptionsProvider options, SyntaxTree tree, OtherRule rule) =>
            InForce(compilation, options, tree, rule) is ReportDiagnostic.Error or ReportDiagnostic.Warn or ReportDiagnostic.Info;

        private static ReportDiagnostic InForce(Compilation compilation, AnalyzerConfigOptionsProvider options, SyntaxTree tree, OtherRule rule)
        {
            var hasOption = compilation.Options.SpecificDiagnosticOptions.TryGetValue(rule.Id, out var fromOptions);
            if (hasOption && fromOptions == ReportDiagnostic.Suppress)
            {
                return ReportDiagnostic.Suppress;
            }

            var trees = compilation.Options.SyntaxTreeOptionsProvider;
            if (trees is not null
                && (trees.TryGetDiagnosticValue(tree, rule.Id, CancellationToken.None, out var configured)
                    || trees.TryGetGlobalDiagnosticValue(rule.Id, CancellationToken.None, out configured)))
            {
                return configured == ReportDiagnostic.Default ? Default(rule) : configured;
            }

            if (hasOption && fromOptions != ReportDiagnostic.Default)
            {
                return fromOptions;
            }

            // The bulk settings change rules that are on; they switch none on.
            if (!rule.EnabledByDefault)
            {
                return ReportDiagnostic.Suppress;
            }

            return Bulk(options, tree, "dotnet_analyzer_diagnostic.category-" + rule.Category + ".severity")
                ?? Bulk(options, tree, "dotnet_analyzer_diagnostic.severity")
                ?? Default(rule);
        }

        private static ReportDiagnostic Default(OtherRule rule) => rule.EnabledByDefault ? ReportDiagnostic.Warn : ReportDiagnostic.Suppress;

        private static ReportDiagnostic? Bulk(AnalyzerConfigOptionsProvider options, SyntaxTree tree, string key)
        {
            if (!options.GetOptions(tree).TryGetValue(key, out var value) && !options.GlobalOptions.TryGetValue(key, out value))
            {
                return null;
            }

            return value.Trim().ToUpperInvariant() switch
            {
                "ERROR" => ReportDiagnostic.Error,
                "WARNING" => ReportDiagnostic.Warn,
                "SUGGESTION" => ReportDiagnostic.Info,
                "SILENT" => ReportDiagnostic.Hidden,
                "NONE" => ReportDiagnostic.Suppress,
                _ => null,
            };
        }
    }
}
