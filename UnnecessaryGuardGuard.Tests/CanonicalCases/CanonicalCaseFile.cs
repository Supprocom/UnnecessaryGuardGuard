using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A case file, <c>CC-n.cs</c>: a header block for each of its cases, then the source they share. Every fault is a
    /// <see cref="FormatException"/> that names the file and the line.
    /// </summary>
    internal sealed partial record CanonicalCaseFile
    {
        private const string HeaderEnd = "//!";
        private const string HeaderStart = "//! ";
        private const string AreaOption = "Area=";

        /// <summary>One header block of the file.</summary>
        internal sealed record Case(string Number, int Line, CanonicalCaseHarness.Verdict Verdict, CanonicalCaseHarness.Expectation Expectation)
        {
            public string Id => "CC-" + Number;
        }

        /// <summary>The number in the file's name.</summary>
        public required string Number { get; init; }

        public required IReadOnlyList<Case> Cases { get; init; }

        public bool ExternAlias { get; init; }

        public bool IsPackable { get; init; }

        public bool RoslynReferences { get; init; }

        public bool EitherMarkedLine { get; init; }

        public bool IsExecutable { get; init; }

        public bool Scaffold { get; init; }

        public bool OwnUsings { get; init; }

        public string? Area { get; init; }

        public string Source { get; init; } = string.Empty;

        public string? ReferencingProject { get; init; }

        public string? ReferencedProject { get; init; }

        public IReadOnlyList<string> Libraries { get; init; } = Array.Empty<string>();

        // "<- CC-1 CC-2 MUST-FIRE here"; a file with one case names none.
        [GeneratedRegex("<- (?<cases>(?:CC-[0-9]+ )*)(?<mark>MUST-(?:NOT-)?FIRE here)", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 2000)]
        private static partial Regex FireMark();

        // Whatever stands between the arrow and the words.
        [GeneratedRegex("<- [^<]*MUST-(?:NOT-)?FIRE here", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 2000)]
        private static partial Regex AnyFireMark();

        [GeneratedRegex("^(?<mark>\\s*// (?:BEGIN|END)_CITED)(?<cases>(?: CC-[0-9]+)*)\\s*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 2000)]
        private static partial Regex CitedMark();

        public static CanonicalCaseFile Parse(string fileName, string text)
        {
            var number = fileName["CC-".Length..fileName.LastIndexOf('.')];
            var lines = (text.EndsWith('\n') ? text[..^1] : text).Split('\n');
            var end = Array.IndexOf(lines, HeaderEnd);
            if (end < 0)
            {
                // A line that is no comment stands where the header should have ended.
                var stray = Array.FindIndex(lines, static line => !line.StartsWith("//", StringComparison.Ordinal));
                throw Fault(fileName, stray < 0 ? lines.Length : stray + 1, "the header does not end with a line '//!'");
            }

            var file = ReadSources(ReadHeader(fileName, number, lines, end), fileName, lines, end + 1);
            file.CheckMarks(fileName, end + 1);
            return file;
        }

        /// <summary>The source as one case is judged on it: its own marks without names, the other cases' marks gone. Null keeps every mark.</summary>
        public string SourceFor(string? number) =>
            string.Join('\n', Source.Split('\n').Select(line => LineFor(line, number)));

        private static string LineFor(string line, string? number)
        {
            bool Names(Match match) =>
                number is null || match.Groups["cases"].Length == 0 || NumbersIn(match).Contains(number, StringComparer.Ordinal);

            var cited = CitedMark().Match(line);
            if (cited.Success)
            {
                return Names(cited) ? cited.Groups["mark"].Value : "//";
            }

            return FireMark().Replace(line, match => Names(match) ? "<- " + match.Groups["mark"].Value : "<- here");
        }

        private static IEnumerable<string> NumbersIn(Match match) =>
            match.Groups["cases"].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(static word => word["CC-".Length..]);

        private static FormatException Fault(string fileName, int line, string reason) =>
            new(string.Create(CultureInfo.InvariantCulture, $"{fileName}:{line}: {reason}"));

        private static CanonicalCaseFile ReadHeader(string fileName, string number, string[] lines, int end)
        {
            var cases = new List<Case>();
            var options = new List<string>();
            for (var index = 0; index < end; index++)
            {
                var line = lines[index];
                if (cases.Count > 0 && !line.StartsWith(HeaderStart, StringComparison.Ordinal))
                {
                    // A description line.
                    if (!line.StartsWith("//", StringComparison.Ordinal))
                    {
                        throw Fault(fileName, index + 1, "a header line starts with '//'; the header ends with a line '//!'");
                    }

                    continue;
                }

                var (read, own) = ReadCase(fileName, index + 1, line);
                if (cases.Exists(other => string.Equals(other.Number, read.Number, StringComparison.Ordinal)))
                {
                    throw Fault(fileName, index + 1, read.Id + " stands twice");
                }

                if (cases.Count > 0 && !string.Equals(own, string.Join(' ', options), StringComparison.Ordinal))
                {
                    throw Fault(fileName, index + 1, "the cases of one file have the same options");
                }

                if (cases.Count == 0)
                {
                    options.AddRange(own.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                }

                cases.Add(read);
            }

            if (cases.Count == 0 || !string.Equals(cases[0].Number, number, StringComparison.Ordinal))
            {
                throw Fault(fileName, 1, "the first line is the header of CC-" + number);
            }

            return options.Aggregate(new CanonicalCaseFile { Number = number, Cases = cases }, (file, option) => WithOption(file, fileName, option));
        }

        // The case of a header line and its options, in one order.
        private static (Case Read, string Options) ReadCase(string fileName, int line, string text)
        {
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words is not ["//!", var id, var verdict, var expectation, .. var options] || !id.StartsWith("CC-", StringComparison.Ordinal))
            {
                throw Fault(fileName, line, "a header line is '//! CC-<n> <Verdict> <Expectation> [option ...]'");
            }

            var read = new Case(
                id["CC-".Length..],
                line,
                NamedValue<CanonicalCaseHarness.Verdict>(fileName, line, verdict, "verdict"),
                NamedValue<CanonicalCaseHarness.Expectation>(fileName, line, expectation, "expectation"));
            return (read, string.Join(' ', options.Order(StringComparer.Ordinal)));
        }

        private static T NamedValue<T>(string fileName, int line, string word, string kind)
            where T : struct, Enum =>
            Enum.GetNames<T>().Contains(word, StringComparer.Ordinal)
                ? Enum.Parse<T>(word)
                : throw Fault(fileName, line, "unknown " + kind + " '" + word + "'");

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
                "scaffold" => file with { Scaffold = true },
                "ownUsings" => file with { OwnUsings = true },
                _ => throw Fault(fileName, 1, "unknown option '" + option + "'"),
            };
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

        // A mark names only cases of the header; in a shared file every mark names its cases and every case has one.
        private void CheckMarks(string fileName, int start)
        {
            var shared = Cases.Count > 1;
            var marked = new HashSet<string>(StringComparer.Ordinal);
            var lines = Source.Split('\n');
            for (var index = 0; index < lines.Length; index++)
            {
                var cited = CitedMark().Match(lines[index]);
                var marks = cited.Success ? new[] { cited } : FireMark().Matches(lines[index]).ToArray();
                if (shared && (marks.Any(static mark => mark.Groups["cases"].Length == 0)
                    || (!cited.Success && AnyFireMark().Count(lines[index]) != marks.Length)))
                {
                    throw Fault(fileName, start + index + 1, "a mark of a shared file names its cases, 'CC-<n>', and nothing else");
                }

                foreach (var number in marks.SelectMany(NumbersIn))
                {
                    if (!Cases.Any(one => string.Equals(one.Number, number, StringComparison.Ordinal)))
                    {
                        throw Fault(fileName, start + index + 1, "a mark names CC-" + number + ", which the header doesn't have");
                    }

                    marked.Add(number);
                }
            }

            if (shared && Cases.FirstOrDefault(one => !marked.Contains(one.Number)) is { } unmarked)
            {
                throw Fault(fileName, unmarked.Line, unmarked.Id + " shares its source and has no mark");
            }
        }
    }
}
