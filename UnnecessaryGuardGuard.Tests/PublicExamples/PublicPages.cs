using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>The README and the docs pages as the repository holds them: their fenced blocks and the finding lines they show.</summary>
    internal static class PublicPages
    {
        public const string Readme = "README.md";

        public const string Narrowings = "docs/narrowings-and-limits.md";

        public const string Boundaries = "docs/boundaries-and-overrides.md";

        public const string UggCommand = "docs/the-ugg-command.md";

        private static readonly Regex FindingLine = new(@"^(?<id>UGG[O0-9]\d{3,4}) (?<severity>Error|Warning|Info|Information) line (?<line>\d+): (?<text>.*)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5));

        private static string PathOf(string page) => Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), page.Replace('/', Path.DirectorySeparatorChar));

        public static IReadOnlyList<string> Lines(string page) => File.ReadAllLines(PathOf(page));

        /// <summary>Every fenced block: its info string, its text, and the page line of its first content line.</summary>
        public static IReadOnlyList<(string Language, string Text, int FirstLine)> Blocks(string page)
        {
            var lines = Lines(page);
            var blocks = new List<(string, string, int)>();
            for (var i = 0; i < lines.Count; i++)
            {
                var trimmed = lines[i].TrimStart();
                if (!trimmed.StartsWith("```", StringComparison.Ordinal))
                {
                    continue;
                }

                var language = trimmed.Substring(3).Trim();
                var indent = lines[i].Length - trimmed.Length;
                var body = new List<string>();
                var j = i + 1;
                while (j < lines.Count && !lines[j].TrimStart().StartsWith("```", StringComparison.Ordinal))
                {
                    body.Add(lines[j].Length >= indent ? lines[j].Substring(indent) : lines[j].TrimStart());
                    j++;
                }

                blocks.Add((language, string.Join("\n", body) + "\n", i + 2));
                i = j;
            }

            return blocks;
        }

        /// <summary>The one fenced block of the page that contains <paramref name="marker"/>.</summary>
        public static string Block(string page, string marker, string language = "csharp") =>
            Blocks(page).Single(b => string.Equals(b.Language, language, StringComparison.Ordinal) && b.Text.Contains(marker, StringComparison.Ordinal)).Text;

        public static int BlockLine(string page, string marker, string language = "csharp") =>
            Blocks(page).Single(b => string.Equals(b.Language, language, StringComparison.Ordinal) && b.Text.Contains(marker, StringComparison.Ordinal)).FirstLine;

        /// <summary>The finding line the page shows for this ID (the page's own line, e.g. "UGG1001 Error line 14: ..."), with the page line it is on.</summary>
        public static (string Line, int Number, int ShownLine) Shown(string page, string id)
        {
            var lines = Lines(page);
            var hits = lines.Select((text, index) => (text, index)).Where(x => FindingLine.IsMatch(x.text) && x.text.StartsWith(id + " ", StringComparison.Ordinal)).ToList();
            var hit = hits.Single();
            var match = FindingLine.Match(hit.text);
            return (hit.text, hit.index + 1, int.Parse(match.Groups["line"].Value, System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>The setting lines of the first block of the given language that contains the marker, as a file's text.</summary>
        public static string Setting(string page, string marker, string language) => Block(page, marker, language);
    }
}
