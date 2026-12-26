using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
            var cases = sources
                .SelectMany(static source => Regex.Matches(source, "\"(?<id>CC-\\d+)\",\\s*CanonicalCaseHarness\\.Verdict\\.MustNotFireNeededGuard\\b", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, MatchTime))
                .Select(static match => match.Groups["id"].Value)
                .Distinct(StringComparer.Ordinal)
                .Count();

            // A case that names the verdict in another way than the one counted above must not slip past the count.
            var verdicts = sources.Sum(static source => Regex.Count(source, "\\bVerdict\\.MustNotFireNeededGuard,", RegexOptions.CultureInvariant, MatchTime));
            var harness = File.ReadAllText(Path.Combine(root, "UnnecessaryGuardGuard.Tests", "CanonicalCases", "CanonicalCaseHarness.cs"));
            Assert.Equal(verdicts - Regex.Count(harness, "\\bVerdict\\.MustNotFireNeededGuard,", RegexOptions.CultureInvariant, MatchTime), cases);

            var stated = Regex.Match(File.ReadAllText(Path.Combine(root, "README.md")), "(?<count>\\d+) test cases contain a guard that is needed", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, MatchTime);
            Assert.True(stated.Success, "README.md no longer says how many test cases contain a needed guard.");
            Assert.Equal(cases.ToString(CultureInfo.InvariantCulture), stated.Groups["count"].Value);
        }
    }
}
