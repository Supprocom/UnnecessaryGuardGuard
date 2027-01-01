using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A canonical case ID names one case, and a recorded miss names a MUST-FIRE case that exists (a duplicate ID passed silently once).</summary>
    public sealed partial class CanonicalIdUniquenessTests
    {
        // A case that stays in its class: a test named by the case's ID alone, and the call that states its verdict.
        [GeneratedRegex("DisplayName = \"(?<id>CC-\\d+)\"\\)", RegexOptions.CultureInvariant, 2000)]
        private static partial Regex TestPattern();

        [GeneratedRegex("\"(?<id>CC-\\d+)\",\\s*CanonicalCaseHarness\\.Verdict\\.(?<verdict>\\w+)", RegexOptions.CultureInvariant, 2000)]
        private static partial Regex CallPattern();

        /// <summary>One entry for each test in the sources that is named by a case ID; the verdict is empty where no call states one.</summary>
        internal static IReadOnlyList<(string Id, string Verdict)> CasesIn(IEnumerable<string> sources) =>
            sources.SelectMany(static source =>
            {
                var verdicts = CallPattern().Matches(source)
                    .DistinctBy(static call => call.Groups["id"].Value, StringComparer.Ordinal)
                    .ToDictionary(static call => call.Groups["id"].Value, static call => call.Groups["verdict"].Value, StringComparer.Ordinal);
                return TestPattern().Matches(source)
                    .Select(test => (test.Groups["id"].Value, verdicts.GetValueOrDefault(test.Groups["id"].Value, string.Empty)));
            }).ToList();

        internal static IReadOnlyList<string> Problems(IReadOnlyList<(string Id, string Verdict)> cases, IEnumerable<string> recordedMisses)
        {
            var problems = new List<string>();
            problems.AddRange(cases.GroupBy(c => c.Id, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key + " occurs " + g.Count() + " times"));
            var verdicts = cases.GroupBy(c => c.Id, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().Verdict, StringComparer.Ordinal);
            foreach (var id in recordedMisses)
            {
                if (!verdicts.TryGetValue(id, out var verdict))
                {
                    problems.Add(id + " is in RecordedMisses.txt but names no case");
                }
                else if (!string.Equals(verdict, "MustFire", StringComparison.Ordinal))
                {
                    problems.Add(id + " is in RecordedMisses.txt but is " + verdict + ", not MustFire");
                }
            }

            return problems;
        }

        private static string CasesFolder()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "UnnecessaryGuardGuard.Tests.csproj")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            return Path.Combine(directory.FullName, "CanonicalCases");
        }

        [Fact]
        public void EveryCanonicalIdOccursOnceAndEveryRecordedMissNamesAMustFireCase()
        {
            var folder = CasesFolder();
            var files = new CanonicalCaseFolder(Path.Combine(folder, "Cases")).ReadAll();
            var cases = CasesIn(Directory.GetFiles(folder, "*.cs").Select(File.ReadAllText))
                .Concat(files.Select(static file => (file.Id, file.Verdict.ToString())))
                .ToList();
            var recorded = File.ReadAllLines(Path.Combine(folder, "RecordedMisses.txt"))
                .Select(line => line.Trim())
                .Where(line => line.Length > 0 && !line.StartsWith('#'));

            Assert.True(cases.Count > 1000, "found " + cases.Count + " cases");
            Assert.Empty(Problems(cases, recorded));
        }

        private static readonly string[] StaleIds = { "CC-3", "CC-2", "CC-9" };

        [Fact]
        public void ADuplicateIdAndAStaleRecordedMissAreReported()
        {
            var cases = new List<(string, string)> { ("CC-1", "MustFire"), ("CC-1", "MustNotFire"), ("CC-2", "MustNotFire"), ("CC-3", "MustFire") };

            var problems = Problems(cases, StaleIds);

            Assert.Equal(3, problems.Count);
            Assert.Contains(problems, p => p.StartsWith("CC-1 occurs 2", StringComparison.Ordinal));
            Assert.Contains(problems, p => p.Contains("CC-2 is in RecordedMisses.txt but is MustNotFire", StringComparison.Ordinal));
            Assert.Contains(problems, p => p.Contains("CC-9 is in RecordedMisses.txt but names no case", StringComparison.Ordinal));
        }
    }
}
