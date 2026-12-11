using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Turns what the analyzer saw in one compilation into the rows of <c>ugg report --sites</c>. Works in memory.</summary>
    internal static class SiteRows
    {
        private static readonly string[] SilentIds =
        {
            DiagnosticIds.ReplaceWithoutOverride, DiagnosticIds.ClampWithoutOverride, DiagnosticIds.SkipWithoutOverride,
            DiagnosticIds.SwallowWithoutOverride, DiagnosticIds.DropWithoutOverride,
        };

        /// <summary>
        /// The rows of the silent-kind narrowings among <paramref name="narrowings"/> and of the counted sites, with paths
        /// relative to <paramref name="root"/>.
        /// </summary>
        public static IReadOnlyList<SiteRow> From(Compilation compilation, IEnumerable<NarrowingSite> narrowings, IEnumerable<UnreportedSite> counted, string root)
        {
            var rows = new List<SiteRow>();
            foreach (var site in narrowings.Where(site => SilentIds.Contains(site.Diagnostic.Id, StringComparer.Ordinal)))
            {
                var diagnostic = site.Diagnostic;
                var span = diagnostic.Location.GetLineSpan();
                var kind = Property(diagnostic, DiagnosticProperties.SiteKind);
                rows.Add(new SiteRow(
                    Relative(root, span.Path),
                    span.StartLinePosition.Line + 1,
                    span.StartLinePosition.Character + 1,
                    diagnostic.Id,
                    kind,
                    string.Equals(kind, "drop", StringComparison.Ordinal) ? "drop" : "guard",
                    Property(diagnostic, DiagnosticProperties.SiteMember),
                    Property(diagnostic, DiagnosticProperties.SiteConditionHash),
                    0,
                    site.Status,
                    Property(diagnostic, DiagnosticProperties.SiteCode),
                    Property(diagnostic, DiagnosticProperties.SiteFailing),
                    Property(diagnostic, DiagnosticProperties.SiteTrace),
                    Property(diagnostic, DiagnosticProperties.SiteValue)));
            }

            foreach (var site in counted)
            {
                var span = site.Node.GetLocation().GetLineSpan();
                var model = compilation.GetSemanticModel(site.Node.SyntaxTree);
                rows.Add(new SiteRow(
                    Relative(root, span.Path),
                    span.StartLinePosition.Line + 1,
                    span.StartLinePosition.Character + 1,
                    "-",
                    GuardKinds.Name(site.Kind),
                    site.FormText,
                    MemberOf(model.GetEnclosingSymbol(site.Node.SpanStart)),
                    StableHash.OfCondition(site.Node.ToString()),
                    0,
                    "counted, not reported in 0.1.0",
                    SyntaxSnippet.Of(site.Diverting),
                    site.Columns.Failing,
                    site.Columns.Trace,
                    site.Columns.Value));
            }

            return Numbered(rows);
        }

        private static List<SiteRow> Numbered(List<SiteRow> rows)
        {
            var numbered = new List<SiteRow>(rows.Count);
            foreach (var group in rows.GroupBy(row => (row.Path, row.Member, row.Kind, row.Form, row.Hash)))
            {
                var ordinal = 0;
                foreach (var row in group.OrderBy(row => row.Line).ThenBy(row => row.Column))
                {
                    numbered.Add(row with { Ordinal = ordinal++ });
                }
            }

            return numbered;
        }

        private static string MemberOf(ISymbol? symbol) =>
            symbol is null ? string.Empty : ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();

        private static string Property(Diagnostic diagnostic, string key) =>
            diagnostic.Properties.TryGetValue(key, out var value) ? value ?? string.Empty : string.Empty;

        private static string Relative(string root, string path)
        {
            var normalizedRoot = root.Replace('\\', '/').TrimEnd('/') + "/";
            var normalized = path.Replace('\\', '/');
            return normalized.StartsWith(normalizedRoot, StringComparison.Ordinal) ? normalized.Substring(normalizedRoot.Length) : normalized;
        }
    }
}
