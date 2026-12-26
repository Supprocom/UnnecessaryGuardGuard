using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnnecessaryGuardGuard.Cli;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// The ratchet of the self-check: SelfCheckBaseline.txt lists, one line per finding, the Errors and Warnings UGG still reports on its
    /// own source as ID, relative file and trimmed source line text (tab-separated; the text, not the number, so unrelated edits don't
    /// shift it). The list is a multiset. A finding not in it fails the test, and an entry that no longer occurs fails it too, so the list
    /// can only shrink. When the file is empty the self-check is the plain zero check: delete this mechanism and the file then. It is
    /// our gate only, not a UGG feature.
    /// </summary>
    internal static class SelfCheckBaseline
    {
        public const string FileName = "SelfCheckBaseline.txt";

        /// <summary>The baseline lines of a file: blank lines and lines starting with '#' are not entries.</summary>
        public static List<string> ReadEntries(string path) =>
            File.ReadAllLines(path).Where(line => line.Length > 0 && !line.StartsWith('#')).ToList();

        /// <summary>The entries of the Errors and Warnings among the findings; <paramref name="root"/> is the source copy the files lie in.</summary>
        public static List<string> EntriesOf(IEnumerable<ReportFinding> findings, string root)
        {
            var lineCache = new Dictionary<string, string[]?>(StringComparer.Ordinal);
            return findings.Where(IsErrorOrWarning).Select(finding => EntryOf(finding, root, lineCache)).OrderBy(entry => entry, StringComparer.Ordinal).ToList();
        }

        public static bool IsErrorOrWarning(ReportFinding finding) =>
            string.Equals(finding.Level, "error", StringComparison.Ordinal) || string.Equals(finding.Level, "warning", StringComparison.Ordinal);

        public static string EntryOf(ReportFinding finding, string root) => EntryOf(finding, root, lineCache: null);

        private static string EntryOf(ReportFinding finding, string root, Dictionary<string, string[]?>? lineCache)
        {
            var file = "-";
            var text = string.Empty;
            if (finding.File.Length > 0)
            {
                var relative = Path.GetRelativePath(root, finding.File).Replace('\\', '/');
                file = relative.StartsWith("..", StringComparison.Ordinal) ? Path.GetFileName(finding.File) : relative;
                if (finding.Line > 0)
                {
                    string[]? lines;
                    if (lineCache is null)
                    {
                        lines = File.Exists(finding.File) ? File.ReadAllLines(finding.File) : null;
                    }
                    else if (!lineCache.TryGetValue(finding.File, out lines))
                    {
                        lines = File.Exists(finding.File) ? File.ReadAllLines(finding.File) : null;
                        lineCache.Add(finding.File, lines);
                    }

                    if (lines is not null && finding.Line <= lines.Length)
                    {
                        text = lines[finding.Line - 1].Trim().Replace('\t', ' ');
                    }
                }
            }

            return string.Join('\t', finding.Id, file, text);
        }

        /// <summary>The failures of the comparison of the baseline with what UGG reports now; empty when they are the same multiset.</summary>
        public static List<string> Compare(IReadOnlyList<string> baseline, IReadOnlyList<string> current)
        {
            var problems = new List<string>();
            var remaining = baseline.GroupBy(entry => entry, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
            foreach (var entry in current)
            {
                if (remaining.TryGetValue(entry, out var count) && count > 0)
                {
                    remaining[entry] = count - 1;
                }
                else
                {
                    problems.Add("new finding on UGG's own source: " + entry);
                }
            }

            foreach (var pair in remaining.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                for (var i = 0; i < pair.Value; i++)
                {
                    problems.Add("fixed - remove from " + FileName + ": " + pair.Key);
                }
            }

            return problems;
        }

        public static string CountsPerId(IEnumerable<string> entries) =>
            string.Join(", ", entries.GroupBy(entry => entry.Split('\t')[0], StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group => group.Key + " x" + group.Count().ToString(CultureInfo.InvariantCulture)));
    }
}
