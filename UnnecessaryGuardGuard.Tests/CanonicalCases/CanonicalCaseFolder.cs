using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>The folder of case files. A file that can't be read is still a case of its own: it fails with the reason.</summary>
    internal sealed partial class CanonicalCaseFolder
    {
        /// <summary>The number of test classes the cases are spread over.</summary>
        public const int Shards = 16;

        private const string UsingsName = "Usings.cs";
        private const string ScaffoldName = "Scaffold.cs";
        private const string ScaffoldNamespace = "namespace CanonicalCase;";

        private static readonly Lazy<CanonicalCaseFolder> Copied = new(static () => new CanonicalCaseFolder(Path.Combine(AppContext.BaseDirectory, "CanonicalCases", "Cases")));

        private readonly string _path;

        /// <summary>By case number; a file that is no case file stands under its own name.</summary>
        private readonly Lazy<Dictionary<string, Entry>> _cases;

        /// <summary>By file number: the one analysis that the cases of a file share.</summary>
        private readonly ConcurrentDictionary<string, Lazy<Task<ImmutableArray<Diagnostic>>>> _runs = new(StringComparer.Ordinal);

        private sealed record Entry(string FileName, int Remainder, CanonicalCaseFile? File, string? Fault);

        public CanonicalCaseFolder(string path)
        {
            _path = path;
            _cases = new Lazy<Dictionary<string, Entry>>(Index);
        }

        /// <summary>The copy of the case files beside the test assembly.</summary>
        public static CanonicalCaseFolder Output => Copied.Value;

        [GeneratedRegex("^CC-(?<number>[0-9]+)\\.cs$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 2000)]
        private static partial Regex CaseFileName();

        [GeneratedRegex("^\\s*namespace\\s+(?<name>[\\w.]+)", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.Multiline, 2000)]
        private static partial Regex NamespaceLine();

        private Dictionary<string, Entry> Index()
        {
            var cases = new Dictionary<string, Entry>(StringComparer.Ordinal);
            var names = Directory.Exists(_path)
                ? Directory.GetFiles(_path).Select(static file => Path.GetFileName(file)).Order(StringComparer.Ordinal)
                : Enumerable.Empty<string>();
            foreach (var name in names.Where(static name => name is not (UsingsName or ScaffoldName)))
            {
                Add(cases, name);
            }

            return cases;
        }

        private void Add(Dictionary<string, Entry> cases, string name)
        {
            if (CaseFileName().Match(name) is not { Success: true } match)
            {
                cases[name] = new Entry(name, 0, null, name + ":1: not a case file: the name is CC-<n>.cs");
                return;
            }

            var number = match.Groups["number"].Value;
            var remainder = int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value % Shards : 0;
            try
            {
                var file = CanonicalCaseFile.Parse(name, File.ReadAllText(Path.Combine(_path, name)));
                foreach (var one in file.Cases)
                {
                    cases[one.Number] = cases.TryGetValue(one.Number, out var first)
                        ? first with { File = null, Fault = string.Create(CultureInfo.InvariantCulture, $"{name}:{one.Line}: {one.Id} stands in two files: {first.FileName} and {name}") }
                        : new Entry(name, remainder, file, null);
                }
            }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                // The row fails with this message when it runs.
                cases[number] = new Entry(name, remainder, null, exception.Message);
            }
        }

        public bool Contains(string number) => _cases.Value.ContainsKey(number);

        public IReadOnlyList<CanonicalCaseFile.Case> ReadAll() =>
            _cases.Value.Keys.Order(StringComparer.Ordinal).Select(number => CaseOf(Read(number), number)).ToList();

        /// <summary>The file that holds the case.</summary>
        public CanonicalCaseFile Read(string number)
        {
            if (!_cases.Value.TryGetValue(number, out var entry))
            {
                throw new FormatException(_path + ":1: " + (number.Length == 0 ? "there is no case file" : "there is no case " + number));
            }

            return entry.File ?? throw new FormatException(entry.Fault);
        }

        public string PathOf(string number) => Path.Combine(_path, _cases.Value[number].FileName);

        private static CanonicalCaseFile.Case CaseOf(CanonicalCaseFile file, string number) =>
            file.Cases.Single(one => string.Equals(one.Number, number, StringComparison.Ordinal));

        /// <summary>A case's sources for a compilation of another test: each carries the shared usings itself, the main source first.</summary>
        public IReadOnlyList<string> SourcesOf(string number)
        {
            var file = Read(number);
            var usings = file.OwnUsings
                ? string.Empty
                : File.ReadAllText(Path.Combine(_path, UsingsName)).Replace("global using ", "using ", StringComparison.Ordinal);
            var sources = new List<string> { usings + file.SourceFor(number) };
            if (file.Scaffold)
            {
                sources.Add(usings + ScaffoldOf(file));
            }

            return sources;
        }

        private string ScaffoldOf(CanonicalCaseFile file)
        {
            var scaffold = File.ReadAllText(Path.Combine(_path, ScaffoldName));
            var match = NamespaceLine().Match(file.Source);
            if (!match.Success || !scaffold.Contains(ScaffoldNamespace, StringComparison.Ordinal))
            {
                throw new FormatException("CC-" + file.Number + ".cs:1: 'scaffold' needs a namespace here and '" + ScaffoldNamespace + "' in " + ScaffoldName);
            }

            return scaffold.Replace(ScaffoldNamespace, "namespace " + match.Groups["name"].Value + ";", StringComparison.Ordinal);
        }

        private CanonicalCaseHarness.Input InputOf(CanonicalCaseFile file)
        {
            var further = new List<string>();
            if (!file.OwnUsings)
            {
                further.Add(File.ReadAllText(Path.Combine(_path, UsingsName)));
            }

            if (file.Scaffold)
            {
                further.Add(ScaffoldOf(file));
            }

            return new CanonicalCaseHarness.Input
            {
                Source = file.SourceFor(null),
                FurtherSources = further,
                ReferencingProject = file.ReferencingProject,
                ReferencedProject = file.ReferencedProject,
                Libraries = file.Libraries,
                ExternAlias = file.ExternAlias,
                IsPackable = file.IsPackable,
                RoslynReferences = file.RoslynReferences,
                IsExecutable = file.IsExecutable,
            };
        }

        /// <summary>The rows of one test class: the cases of the files that leave this remainder. An empty folder gives every class one row, which fails.</summary>
        public IEnumerable<TheoryDataRow<string>> Rows(int remainder)
        {
            if (_cases.Value.Count == 0)
            {
                return new[] { Row(string.Empty, null) };
            }

            return _cases.Value
                .Where(pair => pair.Value.Remainder == remainder)
                .OrderBy(static pair => pair.Key, StringComparer.Ordinal)
                .Select(static pair => Row(pair.Key, pair.Value.File?.Area));
        }

        private static TheoryDataRow<string> Row(string number, string? area)
        {
            // An empty label keeps the argument list out of the display name.
            var row = new TheoryDataRow<string>(number) { TestDisplayName = "CC-" + number, Label = string.Empty };
            row.WithTrait("Lane", "Canonical");
            return area is null ? row : row.WithTrait("Area", area);
        }

        public async Task VerifyAsync(string number)
        {
            var file = Read(number);
            var one = CaseOf(file, number);
            CanonicalCaseHarness.CheckNeededGuard(one.Id, one.Verdict, one.Expectation);

            // The first case of a file that runs makes the analysis; a failed one is kept and fails them all alike.
            var run = _runs.GetOrAdd(
                file.Number,
                _ => new Lazy<Task<ImmutableArray<Diagnostic>>>(() => CanonicalCaseHarness.AnalyzeAsync("[CC-" + file.Number + ".cs]", InputOf(file))));
            var diagnostics = await run.Value.ConfigureAwait(false);
            CanonicalCaseHarness.Conclude(one.Id, one.Verdict, one.Expectation, diagnostics, file.SourceFor(number), CanonicalCaseHarness.RecordedMissIds.Value, file.EitherMarkedLine);
        }
    }
}
