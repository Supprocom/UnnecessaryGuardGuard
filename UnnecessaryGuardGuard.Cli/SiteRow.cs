using System;
using System.Globalization;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// One silent-kind site in <c>ugg report --sites</c> (spec 2.2, 5): a narrowing UGG reports or would report (replace,
    /// clamp, skip, swallow, drop), or a guard by the principle that 0.1.0 only counts (<c>??</c>, <c>??=</c> and its
    /// <c>if</c> form, <c>?.</c>, <c>Where</c>).
    /// </summary>
    /// <param name="Path">The file, relative to the solution's folder, with <c>/</c> separators.</param>
    /// <param name="Line">The 1-based line.</param>
    /// <param name="Column">The 1-based column.</param>
    /// <param name="Id">The diagnostic ID, or <c>-</c> for a site 0.1.0 only counts.</param>
    /// <param name="Kind">replace, clamp, skip, swallow or drop.</param>
    /// <param name="Form">guard or drop for a narrowing, else the counted form (<c>??</c>, <c>??=</c>, ...).</param>
    /// <param name="Member">The member that holds the site.</param>
    /// <param name="Hash">The stable hash of the site's condition or expression text.</param>
    /// <param name="Ordinal">Which of the sites with the same file, member, kind, form and hash, in source order (0-based).</param>
    /// <param name="Status">What became of the site: reported (and how), overridden, not reported (and why), or counted.</param>
    /// <param name="Code">The code that substitutes or drops the value.</param>
    /// <param name="Failing">known, unknown or n/a: whether the failing side of the site's condition is known.</param>
    /// <param name="Trace">throws, logs, counts, reason, result-reason or none: what the diverting branch does about the failure.</param>
    /// <param name="Value">constant, default, empty, computed or none: the value put in place of the tested one.</param>
    /// <param name="Rule">The trace or traceless rule that matched (<c>trace:logs</c>, <c>traceless:constant</c>, <c>own-meaning:not-an-input</c>, <c>assertion</c>, ...).</param>
    /// <param name="Root">For a replace by <c>??</c>: the root of the left operand, kind:name@declaration (kind: parameter, local, field, property, call or other); empty for any other site.</param>
    /// <param name="Chain">For a site traced by a call: <c>callee file:line &gt; logging call file:line</c>, one hop per callee; empty otherwise.</param>
    internal sealed record SiteRow(string Path, int Line, int Column, string Id, string Kind, string Form, string Member, string Hash, int Ordinal, string Status, string Code, string Failing, string Trace, string Value, string Rule = "", string Root = "", string Chain = "")
    {
        private const string Prefix = "site";
        /// <summary>The columns of a site line in order, as <see cref="Format"/> writes them: the one definition the parser reads its field counts and positions from.</summary>
        internal static readonly string[] Header = { "site", "mark", "location", "id", "kind", "form", "member", "identity", "status", "code", "failing", "trace", "value", "rule", "root", "chain" };

        // The listings of earlier versions end at one of these columns: the first columns, then failing/trace/value, then rule, then root, then chain.
        private static readonly int[] KnownFieldCounts = { Header.Length, FieldsThrough("root"), FieldsThrough("rule"), FieldsThrough("value"), FieldsThrough("code") };

        private static int FieldsThrough(string column) => Array.IndexOf(Header, column) + 1;

        /// <summary>What identifies a site from one run to the next: not its line, which moves when code above it changes.</summary>
        public string Identity => string.Join("|", Path, Member, Kind, Form, Hash, Ordinal.ToString(CultureInfo.InvariantCulture));

        /// <summary>The site's line of the listing, marked (listed, new, changed, unchanged or removed).</summary>
        public string Format(string mark) => string.Join(
            "\t",
            Prefix,
            mark,
            Path + ":" + Line.ToString(CultureInfo.InvariantCulture) + ":" + Column.ToString(CultureInfo.InvariantCulture),
            Id,
            Kind,
            Form,
            Clean(Member),
            Hash + "#" + Ordinal.ToString(CultureInfo.InvariantCulture),
            Clean(Status),
            Clean(Code),
            Failing,
            Trace,
            Value,
            Rule,
            Clean(Root),
            Clean(Chain));

        /// <summary>A site line of an earlier listing, or null for any other line (the listing's other text, a removed site).</summary>
        public static SiteRow? Parse(string line)
        {
            var fields = line.Split('\t');
            if (!Array.Exists(KnownFieldCounts, count => count == fields.Length) || !string.Equals(fields[0], Prefix, StringComparison.Ordinal) || string.Equals(fields[1], "removed", StringComparison.Ordinal))
            {
                return null;
            }

            var location = fields[2].Split(':');
            var identity = fields[7].Split('#');
            // UGG override: UGG7001
            // Why: the sources of 3 and 2 are the fixed UGG site-row syntax (<path>:<line>:<column>, where <path> has at least one segment and may contain a drive colon, and <name>#<ordinal> with two parts).
            if (location is not [_, .., var lineText, var columnText] || identity is not [var identityName, var ordinalText]
                || !int.TryParse(lineText, NumberStyles.None, CultureInfo.InvariantCulture, out var lineNumber)
                || !int.TryParse(columnText, NumberStyles.None, CultureInfo.InvariantCulture, out var column)
                || !int.TryParse(ordinalText, NumberStyles.None, CultureInfo.InvariantCulture, out var ordinal))
            {
                return null;
            }

            var path = string.Join(":", location, 0, location.Length - 2);
            return new SiteRow(path, lineNumber, column, fields[3], fields[4], fields[5], fields[6], identityName, ordinal, fields[8], fields[9], FieldOrEmpty(fields, Array.IndexOf(Header, "failing")), FieldOrEmpty(fields, Array.IndexOf(Header, "trace")), FieldOrEmpty(fields, Array.IndexOf(Header, "value")), FieldOrEmpty(fields, Array.IndexOf(Header, "rule")), FieldOrEmpty(fields, Array.IndexOf(Header, "root")), FieldOrEmpty(fields, Array.IndexOf(Header, "chain")));
        }

        // A listing from before the columns existed has none of them.
        private static string FieldOrEmpty(string[] fields, int index) => fields.Length > index ? fields[index] : string.Empty;

        private static string Clean(string text) => text.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
    }
}
