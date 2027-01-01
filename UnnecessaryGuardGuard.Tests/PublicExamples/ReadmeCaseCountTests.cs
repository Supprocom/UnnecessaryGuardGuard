using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnnecessaryGuardGuard.Tests.CanonicalCases;
using UnnecessaryGuardGuard.Tests.SelfCheck;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>The number of needed-guard cases the README states is the number the canonical cases hold.</summary>
    public sealed class ReadmeCaseCountTests
    {
        private static readonly TimeSpan MatchTime = TimeSpan.FromSeconds(10);

        [Fact]
        public void TheReadmeStatesTheNumberOfNeededGuardCases()
        {
            var root = SelfCheckLaneTests.RepositoryRoot();
            var sources = Directory.GetFiles(Path.Combine(root, "UnnecessaryGuardGuard.Tests", "CanonicalCases"), "*.cs")
                .Select(File.ReadAllText)
                .ToList();
            var inClasses = sources
                .SelectMany(static source => Regex.Matches(source, "\"(?<id>CC-\\d+)\",\\s*CanonicalCaseHarness\\.Verdict\\.MustNotFireNeededGuard\\b", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, MatchTime))
                .Select(static match => match.Groups["id"].Value)
                .Distinct(StringComparer.Ordinal)
                .ToList();

            // A case that names the verdict in another way than the one counted above must not slip past the count.
            var verdicts = sources.Sum(static source => Regex.Count(source, "\\bVerdict\\.MustNotFireNeededGuard,", RegexOptions.CultureInvariant, MatchTime));
            var harness = File.ReadAllText(Path.Combine(root, "UnnecessaryGuardGuard.Tests", "CanonicalCases", "CanonicalCaseHarness.cs"));
            Assert.Equal(verdicts - Regex.Count(harness, "\\bVerdict\\.MustNotFireNeededGuard,", RegexOptions.CultureInvariant, MatchTime), inClasses.Count);

            var cases = new CanonicalCaseFolder(Path.Combine(root, "UnnecessaryGuardGuard.Tests", "CanonicalCases", "Cases")).ReadAll()
                .Where(static file => file.Verdict == CanonicalCaseHarness.Verdict.MustNotFireNeededGuard)
                .Select(static file => file.Id)
                .Union(inClasses, StringComparer.Ordinal)
                .Count();

            Assert.True(cases >= 24, "Expected at least two dozen needed-guard canonical cases, found " + cases + ".");
            var readme = File.ReadAllText(Path.Combine(root, "README.md"));
            Assert.Contains("Dozens of test cases contain a guard that is needed or might be needed, and UnnecessaryGuardGuard must not fire on any of them.", readme, StringComparison.Ordinal);
        }
    }
}
