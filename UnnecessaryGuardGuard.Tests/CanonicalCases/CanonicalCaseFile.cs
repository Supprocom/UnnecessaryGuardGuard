using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// One canonical case read from its file: <c>CC-n.cs</c> holds the whole case, <c>CC-n.twin</c> names a full case and the lines that
    /// differ. Every fault is a <see cref="FormatException"/> that names the file and the line.
    /// </summary>
    internal sealed record CanonicalCaseFile
    {
        private const string HeaderEnd = "//!";
        private const string HeaderStart = "//! ";
        private const string AreaOption = "Area=";

        public required string Number { get; init; }

        public string Id => "CC-" + Number;

        public required string HeaderLine { get; init; }

        public required CanonicalCaseHarness.Verdict Verdict { get; init; }

        public required CanonicalCaseHarness.Expectation Expectation { get; init; }

        public bool ExternAlias { get; init; }

        public bool IsPackable { get; init; }

        public bool RoslynReferences { get; init; }

        public bool EitherMarkedLine { get; init; }

        public bool IsExecutable { get; init; }

        public string? Area { get; init; }

        /// <summary>The number of the full case a twin is made from.</summary>
        public string? BaseNumber { get; init; }

        public IReadOnlyList<string> Description { get; init; } = Array.Empty<string>();

        public string Source { get; init; } = string.Empty;

        public string? ReferencingProject { get; init; }

        public string? ReferencedProject { get; init; }

        public IReadOnlyList<string> Libraries { get; init; } = Array.Empty<string>();

        /// <summary>Reads the text of a case file. <paramref name="textOf"/> gives the text of another file by name, or null.</summary>
        public static CanonicalCaseFile Parse(string fileName, string text, Func<string, string?> textOf)
        {
            var isTwin = fileName.EndsWith(".twin", StringComparison.Ordinal);
            var number = fileName["CC-".Length..fileName.LastIndexOf('.')];
            var lines = (text.EndsWith('\n') ? text[..^1] : text).Split('\n');
            var header = ParseHeader(fileName, number, lines[0]);
            if (isTwin != (header.BaseNumber is not null))
            {
                throw Fault(fileName, 1, isTwin ? "a twin names its case: 'of CC-<n>'" : "only a .twin file may have 'of CC-<n>'");
            }

            var end = Array.IndexOf(lines, HeaderEnd, 1);
            if (end < 0)
            {
                // A line that is no comment stands where the header should have ended.
                var stray = Array.FindIndex(lines, 1, static line => !line.StartsWith("//", StringComparison.Ordinal));
                throw Fault(fileName, stray < 0 ? lines.Length : stray + 1, "the header does not end with a line '//!'");
            }

            header = header with { Description = DescriptionOf(fileName, lines, end) };
            return isTwin
                ? PutTogether(header, fileName, lines, end + 1, textOf)
                : ReadSources(header, fileName, lines, end + 1);
        }

        private static FormatException Fault(string fileName, int line, string reason) =>
            new(string.Create(CultureInfo.InvariantCulture, $"{fileName}:{line}: {reason}"));

        private static CanonicalCaseFile ParseHeader(string fileName, string number, string line)
        {
            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (!line.StartsWith(HeaderStart, StringComparison.Ordinal) || words.Length < 3)
            {
                throw Fault(fileName, 1, "the first line is '//! <Verdict> <Expectation> [option ...]'");
            }

            var file = new CanonicalCaseFile
            {
                Number = number,
                HeaderLine = line,
                Verdict = NamedValue<CanonicalCaseHarness.Verdict>(fileName, words[1], "verdict"),
                Expectation = NamedValue<CanonicalCaseHarness.Expectation>(fileName, words[2], "expectation"),
            };
            var index = 3;
            while (index < words.Length && !string.Equals(words[index], "of", StringComparison.Ordinal))
            {
                file = WithOption(file, fileName, words[index]);
                index++;
            }

            if (index == words.Length)
            {
                return file;
            }

            if (index + 2 != words.Length || !words[index + 1].StartsWith("CC-", StringComparison.Ordinal))
            {
                throw Fault(fileName, 1, "'of' is followed by one case, 'of CC-<n>', at the end of the line");
            }

            return file with { BaseNumber = words[index + 1]["CC-".Length..] };
        }

        private static T NamedValue<T>(string fileName, string word, string kind)
            where T : struct, Enum =>
            Enum.GetNames<T>().Contains(word, StringComparer.Ordinal)
                ? Enum.Parse<T>(word)
                : throw Fault(fileName, 1, "unknown " + kind + " '" + word + "'");

        private static CanonicalCaseFile WithOption(CanonicalCaseFile file, string fileName, string option)
        {
            if (option.StartsWith(AreaOption, StringComparison.Ordinal) && option.Length > AreaOption.Length)
            {
                return file with { Area = option[AreaOption.Length..] };
            }

            return option switch
            {
                "externAlias" => file with { ExternAlias = true },
                "isPackable" => file with { IsPackable = true },
                "roslynReferences" => file with { RoslynReferences = true },
                "eitherMarkedLine" => file with { EitherMarkedLine = true },
                "isExecutable" => file with { IsExecutable = true },
                _ => throw Fault(fileName, 1, "unknown option '" + option + "'"),
            };
        }

        private static List<string> DescriptionOf(string fileName, string[] lines, int end)
        {
            var description = new List<string>();
            for (var index = 1; index < end; index++)
            {
                var line = lines[index];
                if (!line.StartsWith("//", StringComparison.Ordinal))
                {
                    throw Fault(fileName, index + 1, "a header line starts with '//'; the header ends with a line '//!'");
                }

                description.Add(line.StartsWith("// ", StringComparison.Ordinal) ? line["// ".Length..] : line["//".Length..]);
            }

            return description;
        }

        private static CanonicalCaseFile ReadSources(CanonicalCaseFile header, string fileName, string[] lines, int start)
        {
            var sections = new List<(string Kind, int Line, List<string> Lines)> { (string.Empty, start, new List<string>()) };
            for (var index = start; index < lines.Length; index++)
            {
                if (lines[index].StartsWith(HeaderEnd, StringComparison.Ordinal))
                {
                    sections.Add((lines[index], index + 1, new List<string>()));
                }
                else
                {
                    sections[^1].Lines.Add(lines[index]);
                }
            }

            var file = header with { Source = string.Join('\n', sections[0].Lines) };
            var libraries = new List<string>();
            foreach (var (kind, line, content) in sections.Skip(1))
            {
                var source = string.Join('\n', content);
                switch (kind)
                {
                    case "//! referencingProject" when file.ReferencingProject is null:
                        file = file with { ReferencingProject = source };
                        break;
                    case "//! referencedProject" when file.ReferencedProject is null:
                        file = file with { ReferencedProject = source };
                        break;
                    case "//! library":
                        libraries.Add(source);
                        break;
                    default:
                        throw Fault(fileName, line, "unknown or repeated section '" + kind + "'");
                }
            }

            return file with { Libraries = libraries };
        }

        private static CanonicalCaseFile PutTogether(CanonicalCaseFile twin, string fileName, string[] lines, int start, Func<string, string?> textOf)
        {
            var baseName = "CC-" + twin.BaseNumber + ".cs";
            var baseText = textOf(baseName);
            if (baseText is null)
            {
                var isTwin = textOf("CC-" + twin.BaseNumber + ".twin") is not null;
                throw Fault(fileName, 1, isTwin ? "the base CC-" + twin.BaseNumber + " is a twin" : "the base " + baseName + " is missing");
            }

            var full = Parse(baseName, baseText, textOf);
            if (full.ReferencingProject is not null || full.ReferencedProject is not null || full.Libraries.Count > 0)
            {
                throw Fault(fileName, 1, "the base " + baseName + " has further sources: write this case in full");
            }

            var baseLines = full.Source
                .Replace("CanonicalCase_" + full.Number, "CanonicalCase_" + twin.Number, StringComparison.Ordinal)
                .Split('\n');
            return twin with { Source = string.Join('\n', Changed(baseLines, fileName, lines, start)) };
        }

        private static List<string> Changed(string[] baseLines, string fileName, string[] lines, int start)
        {
            var result = new List<string>();
            var taken = 0;
            var previous = 0;
            var index = start;
            while (index < lines.Length)
            {
                var at = ChangeLine(fileName, lines[index], index + 1);
                if (at <= previous || at <= taken || at > baseLines.Length + 1)
                {
                    throw Fault(fileName, index + 1, "changes are in ascending order and within the base's lines");
                }

                previous = at;
                result.AddRange(baseLines[taken..(at - 1)]);
                taken = at - 1;
                var first = ++index;
                while (index < lines.Length && lines[index].StartsWith('-'))
                {
                    if (taken >= baseLines.Length || !string.Equals(lines[index][1..], baseLines[taken], StringComparison.Ordinal))
                    {
                        throw Fault(fileName, index + 1, string.Create(CultureInfo.InvariantCulture, $"the '-' line differs from line {taken + 1} of the base"));
                    }

                    taken++;
                    index++;
                }

                while (index < lines.Length && lines[index].StartsWith('+'))
                {
                    result.Add(lines[index][1..]);
                    index++;
                }

                if (index == first)
                {
                    throw Fault(fileName, first, "a change has no '-' or '+' line");
                }
            }

            result.AddRange(baseLines[taken..]);
            return result;
        }

        private static int ChangeLine(string fileName, string line, int fileLine) =>
            line.StartsWith("@ ", StringComparison.Ordinal)
                && int.TryParse(line.AsSpan("@ ".Length), NumberStyles.None, CultureInfo.InvariantCulture, out var at)
                    ? at
                    : throw Fault(fileName, fileLine, "expected '@ <line>', '-<line of the base>' or '+<line>'");
    }
}
