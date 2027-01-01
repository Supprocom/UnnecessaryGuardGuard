using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>The folder of case files. A file that can't be read is still a case of its own: it fails with the reason.</summary>
    internal sealed partial class CanonicalCaseFolder
    {
        /// <summary>The number of test classes the cases are spread over.</summary>
        public const int Shards = 16;

        private static readonly Lazy<CanonicalCaseFolder> Copied = new(static () => new CanonicalCaseFolder(Path.Combine(AppContext.BaseDirectory, "CanonicalCases", "Cases")));

        private readonly string _path;

        /// <summary>File names by case number; a file that is no case file stands under its own name.</summary>
        private readonly Lazy<ILookup<string, string>> _files;

        public CanonicalCaseFolder(string path)
        {
            _path = path;
            _files = new Lazy<ILookup<string, string>>(FilesByNumber);
        }

        /// <summary>The copy of the case files beside the test assembly.</summary>
        public static CanonicalCaseFolder Output => Copied.Value;

        [GeneratedRegex("^CC-(?<number>[0-9]+)\\.(cs|twin)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 2000)]
        private static partial Regex CaseFileName();

        private ILookup<string, string> FilesByNumber()
        {
            var names = Directory.Exists(_path)
                ? Directory.GetFiles(_path).Select(static file => Path.GetFileName(file)).Order(StringComparer.Ordinal)
                : Enumerable.Empty<string>();
            return names.ToLookup(
                static name => CaseFileName().Match(name) is { Success: true } match ? match.Groups["number"].Value : name,
                StringComparer.Ordinal);
        }

        public bool Contains(string number) => _files.Value.Contains(number);

        public IReadOnlyList<CanonicalCaseFile> ReadAll() =>
            _files.Value.Select(group => Read(group.Key)).ToList();

        public CanonicalCaseFile Read(string number)
        {
            var names = _files.Value[number].ToList();
            if (names.Count == 0)
            {
                throw new FormatException(_path + ":1: " + (number.Length == 0 ? "there is no case file" : "there is no case " + number));
            }

            if (names.Count > 1)
            {
                throw new FormatException(names[1] + ":1: two files for one number: " + string.Join(" and ", names));
            }

            if (!CaseFileName().IsMatch(names[0]))
            {
                throw new FormatException(names[0] + ":1: not a case file: the name is CC-<n>.cs or CC-<n>.twin");
            }

            return CanonicalCaseFile.Parse(names[0], File.ReadAllText(Path.Combine(_path, names[0])), TextOf);
        }

        private string? TextOf(string fileName)
        {
            var path = Path.Combine(_path, fileName);
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        /// <summary>The rows of one test class: the cases whose number leaves this remainder. An empty folder gives every class one row, which fails.</summary>
        public IEnumerable<TheoryDataRow<string>> Rows(int remainder)
        {
            if (_files.Value.Count == 0)
            {
                return new[] { Row(string.Empty) };
            }

            return _files.Value
                .Select(static group => group.Key)
                .Where(key => RemainderOf(key) == remainder)
                .Select(Row);
        }

        private static int RemainderOf(string key) =>
            int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number % Shards : 0;

        private TheoryDataRow<string> Row(string number)
        {
            // An empty label keeps the argument list out of the display name.
            var row = new TheoryDataRow<string>(number) { TestDisplayName = "CC-" + number, Label = string.Empty };
            row.WithTrait("Lane", "Canonical");
            return AreaOf(number) is { } area ? row.WithTrait("Area", area) : row;
        }

        private string? AreaOf(string number)
        {
            if (!Contains(number))
            {
                return null;
            }

            try
            {
                return Read(number).Area;
            }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                // The row fails with this message when it runs.
                return null;
            }
        }

        public Task VerifyAsync(string number)
        {
            var file = Read(number);
            return CanonicalCaseHarness.VerifyAsync(
                file.Id,
                file.Verdict,
                file.Expectation,
                file.Source,
                referencingProjectSource: file.ReferencingProject,
                externAlias: file.ExternAlias,
                isPackable: file.IsPackable,
                roslynReferences: file.RoslynReferences,
                eitherMarkedLine: file.EitherMarkedLine,
                isExecutable: file.IsExecutable,
                libraries: file.Libraries.ToArray(),
                referencedProjectSource: file.ReferencedProject);
        }
    }
}
