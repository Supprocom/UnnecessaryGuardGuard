using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// The lines of <c>ugg report --sites</c>: every site in a fixed order (file, line, column, ID), and with an earlier
    /// listing each site marked new, changed (same identity, another ID, status or code) or unchanged, and each earlier site
    /// that is gone listed as removed. A site that is only counted has one status, the tool's own words for that, so the status
    /// says nothing about the site and isn't compared.
    /// </summary>
    internal static class SitesFormatter
    {
        public static IReadOnlyList<string> Format(IReadOnlyList<SiteRow> sites, IReadOnlyList<SiteRow>? previous)
        {
            var ordered = Ordered(sites);
            var lines = new List<string>
            {
                string.Format(CultureInfo.InvariantCulture, "Narrowing sites, reported, overridden, traced, assertions or counted: {0}", ordered.Count),
                "site\tmark\tlocation\tid\tkind\tform\tmember\tidentity\tstatus\tcode\tfailing\ttrace\tvalue\trule\tchain",
            };
            if (previous is null)
            {
                lines.AddRange(ordered.Select(site => site.Format("listed")));
                return lines;
            }

            var before = previous.GroupBy(site => site.Identity, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
            var now = new HashSet<string>(ordered.Select(site => site.Identity), StringComparer.Ordinal);
            int added = 0, changed = 0, unchanged = 0;
            foreach (var site in ordered)
            {
                string mark;
                if (!before.TryGetValue(site.Identity, out var earlier))
                {
                    mark = "new";
                    added++;
                }
                else if (string.Equals(earlier.Id, site.Id, StringComparison.Ordinal)
                    && (string.Equals(site.Rule, SiteRows.CountedRule, StringComparison.Ordinal) || string.Equals(earlier.Status, site.Status, StringComparison.Ordinal))
                    && string.Equals(earlier.Code, site.Code, StringComparison.Ordinal))
                {
                    mark = "unchanged";
                    unchanged++;
                }
                else
                {
                    mark = "changed";
                    changed++;
                }

                lines.Add(site.Format(mark));
            }

            var removed = Ordered(previous.Where(site => !now.Contains(site.Identity)).ToList());
            lines.AddRange(removed.Select(site => site.Format("removed")));
            lines.Add(string.Format(CultureInfo.InvariantCulture, "Against the earlier listing: {0} new, {1} changed, {2} unchanged, {3} removed.", added, changed, unchanged, removed.Count));
            return lines;
        }

        private static List<SiteRow> Ordered(IEnumerable<SiteRow> sites) =>
            sites.OrderBy(site => site.Path, StringComparer.Ordinal)
                .ThenBy(site => site.Line)
                .ThenBy(site => site.Column)
                .ThenBy(site => site.Id, StringComparer.Ordinal)
                .ThenBy(site => site.Form, StringComparer.Ordinal)
                .ToList();
    }
}
