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
        /// <summary>The rule column of a site that is only counted.</summary>
        public const string CountedRule = "counted";

        /// <summary>
        /// The rows of every narrowing site among <paramref name="narrowings"/> (reported, overridden, traced, traced by its own
        /// meaning, assertions and dispatching arms) and of the counted sites, with paths relative to <paramref name="root"/>.
        /// </summary>
        public static IReadOnlyList<SiteRow> From(Compilation compilation, IEnumerable<NarrowingSite> narrowings, IEnumerable<UnreportedSite> counted, string root)
        {
            var rows = new List<SiteRow>();
            var coveredSpans = new HashSet<(string Path, int Start)>();
            foreach (var site in narrowings)
            {
                var diagnostic = site.Diagnostic;
                if (site.Dial is { } dial)
                {
                    rows.Add(DialRow(site, dial, root));
                    continue;
                }

                var row = NarrowingRow(site, root);
                coveredSpans.Add((row.Path, diagnostic.Location.SourceSpan.Start));
                rows.Add(row);
            }

            foreach (var site in counted)
            {
                var span = site.Node.GetLocation().GetLineSpan();
                var relPath = Relative(root, span.Path);
                if (coveredSpans.Contains((relPath, site.Node.SpanStart)))
                {
                    continue;
                }

                var model = compilation.GetSemanticModel(site.Node.SyntaxTree);
                rows.Add(new SiteRow(
                    relPath,
                    span.StartLinePosition.Line + 1,
                    span.StartLinePosition.Character + 1,
                    "-",
                    GuardKinds.Name(site.Kind),
                    site.FormText,
                    MemberOf(model.GetEnclosingSymbol(site.Node.SpanStart)),
                    StableHash.OfCondition(site.Node.ToString()),
                    0,
                    "counted, not reported",
                    SyntaxSnippet.Of(site.Diverting),
                    site.Columns.Failing,
                    site.Columns.Trace,
                    site.Columns.Value,
                    CountedRule));
            }

            return Numbered(rows);
        }

        private static SiteRow NarrowingRow(NarrowingSite site, string root)
        {
            var diagnostic = site.Diagnostic;
            var rule = RuleOf(site);
            var span = diagnostic.Location.GetLineSpan();
            var kind = Property(diagnostic, DiagnosticProperties.SiteKind);
            return new SiteRow(
                Relative(root, span.Path),
                span.StartLinePosition.Line + 1,
                span.StartLinePosition.Character + 1,
                IsNotAGuard(rule) ? "-" : diagnostic.Id,
                kind,
                string.Equals(kind, "drop", StringComparison.Ordinal) ? "drop" : "guard",
                Property(diagnostic, DiagnosticProperties.SiteMember),
                Property(diagnostic, DiagnosticProperties.SiteConditionHash),
                0,
                site.Status,
                Property(diagnostic, DiagnosticProperties.SiteCode),
                Property(diagnostic, DiagnosticProperties.SiteFailing),
                Property(diagnostic, DiagnosticProperties.SiteTrace),
                Property(diagnostic, DiagnosticProperties.SiteValue),
                rule,
                Property(diagnostic, DiagnosticProperties.SiteRoot),
                RelativeChain(root, Property(diagnostic, DiagnosticProperties.SiteChain)));
        }

        // A place where a dial was hit: not a guard, so no ID; the status says which limit was in force.
        private static SiteRow DialRow(NarrowingSite site, DialHit dial, string root)
        {
            var span = site.Diagnostic.Location.GetLineSpan();
            return new SiteRow(
                Relative(root, span.Path),
                span.StartLinePosition.Line + 1,
                span.StartLinePosition.Character + 1,
                "-",
                "dial",
                dial.DialName,
                Property(site.Diagnostic, DiagnosticProperties.SiteMember),
                StableHash.OfCondition(dial.DialName + "|" + dial.LimitKey),
                0,
                site.Status,
                string.Empty,
                "n/a",
                "none",
                "none",
                "dial:" + dial.DialName);
        }

        // An assertion or a dispatching arm is listed but is no guard, so it has no ID.
        private static bool IsNotAGuard(string rule) =>
            string.Equals(rule, TraceRule.Assertion, StringComparison.Ordinal) || rule.StartsWith("dispatch:", StringComparison.Ordinal);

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

        // The rule that matched and, for a replace by ??, how its value was followed.
        private static string RuleOf(NarrowingSite site)
        {
            var rule = site.Rule ?? Property(site.Diagnostic, DiagnosticProperties.SiteRule);
            var flow = Property(site.Diagnostic, DiagnosticProperties.SiteFlow);
            return flow.Length > 0 ? rule + " | " + flow : rule;
        }

        // The chain's places are "path:line", one per hop, joined by " > "; the paths become relative to the solution's folder like the site's own.
        private static readonly string[] ChainSeparator = { " > " };

        private static string RelativeChain(string root, string chain) =>
            string.Join(" > ", chain.Split(ChainSeparator, StringSplitOptions.RemoveEmptyEntries).Select(place => RelativePlace(root, place)));

        private static string RelativePlace(string root, string place)
        {
            var colon = place.LastIndexOf(':');
            return colon > 0 ? string.Concat(Relative(root, place.Substring(0, colon)), place.AsSpan(colon)) : place;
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
