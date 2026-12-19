using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// A dial that stops the analysis of a method is never silent: <c>ugg report --sites</c> lists the place with the dial and the limit in
    /// force, and the UGG0001 summary says UGG couldn't finish n method(s) (a depth cut is listed and counted but does not say it). A limit below its shipped default is a load-time error, so the
    /// tests use the analyzer's test-limits seam (values are not checked against the defaults).
    /// </summary>
    public sealed class DialHitRowsTests
    {
        private const string Source = """
            using System;
            class C
            {
                static void Callee(int x) { if (x < 0) throw new ArgumentException("x"); }
                static void Caller() { Callee(5); Callee(7); }
            }
            """;

        private static readonly string[] DepthRows = new[]
            {
                "site\tlisted\tFile0.cs:6:5\t-\tdial\tcross-method depth\tC.Step1()\t00ea6215e0e9dff4#0\tdial hit: cross-method depth; the limit in force is 1 (ugg_limit_cross_method_depth)\t\tn/a\tnone\tnone\tdial:cross-method depth\t\t",
                "site\tlisted\tFile0.cs:7:5\t-\tdial\tcross-method depth\tC.Callee(int)\t00ea6215e0e9dff4#0\tdial hit: cross-method depth; the limit in force is 1 (ugg_limit_cross_method_depth)\t\tn/a\tnone\tnone\tdial:cross-method depth\t\t",
            };

        private const string ChainSource = """
            using System;
            class C
            {
                static int Step3() => 5;
                static int Step2() => Step3();
                static int Step1() => Step2();
                static void Callee(int x) { if (x < 0) throw new ArgumentException("x"); }
                static void Caller() { Callee(Step1()); }
            }
            """;

        // The same methods, in the opposite order of declaration.
        private const string ChainSourceReversed = """
            using System;
            class C
            {
                static void Caller() { Callee(Step1()); }
                static void Callee(int x) { if (x < 0) throw new ArgumentException("x"); }
                static int Step1() => Step2();
                static int Step2() => Step3();
                static int Step3() => 5;
            }
            """;

        private static Task<(string[] Rows, string Summary)> RunAsync(AnalysisLimits limits) => RunAsync(limits, Source);

        private static async Task<(string[] Rows, string Summary)> RunAsync(AnalysisLimits limits, string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, limits);
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            var rows = SiteRows.From(compilation, seen, Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src")
                .Where(row => string.Equals(row.Kind, "dial", StringComparison.Ordinal))
                .Select(row => row.Format("listed"))
                .ToArray();
            var summary = diagnostics.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            return (rows, summary);
        }

        [Fact]
        public async Task ADialHitIsListedWithItsLimitAndTheSummarySaysTheMethodIsUnfinished()
        {
            var (rows, summary) = await RunAsync(AnalysisLimits.Defaults with { CrossMethodSteps = 1 }).ConfigureAwait(true);

            Assert.Equal(
                "site\tlisted\tFile0.cs:4:5\t-\tdial\tcross-method budget\tC.Callee(int)\t67313b5b59c0675c#0\tdial hit: cross-method budget; the limit in force is 1 (ugg_limit_cross_method_steps)\t\tn/a\tnone\tnone\tdial:cross-method budget\t\t",
                Assert.Single(rows));
            Assert.EndsWith(" UGG couldn't finish 1 method(s); the findings are incomplete. [draft text]", summary, StringComparison.Ordinal);
            Assert.Equal("UGG couldn't finish 1 method(s); the findings are incomplete. [draft text]", UnnecessaryGuardGuard.Overrides.Finish.CouldNotFinish(1));
            Assert.Equal(1, SarifReader.UnfinishedFromMessage(summary));
            Assert.Equal("dial hits: cross-method 1", SarifReader.DialHitsFromMessage(summary)?.Split("; limits")[0]);
            Assert.DoesNotContain("couldn't", SarifReader.LimitsFromMessage(summary), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ACrossMethodDepthHitIsListedToo()
        {
            var (rows, summary) = await RunAsync(AnalysisLimits.Defaults with { CrossMethodDepth = 1 }, ChainSource).ConfigureAwait(true);

            Assert.Equal(DepthRows, rows);
            Assert.Contains("; dial hits: cross-method depth 2; limits: ", summary, StringComparison.Ordinal);
            // The Info of a depth cut: the row names the cap and its setting; the summary counts it; it does not stop `ugg report` (the guards below it are unproven, not dropped).
            Assert.DoesNotContain("couldn't finish", summary, StringComparison.Ordinal);
        }

        // A row without its position: the member, the dial and the limit in force say what was hit; the line moves with the order of the methods.
        private static string[] WithoutPosition(string[] rows) =>
            rows.Select(row => string.Join("\t", row.Split('\t').Skip(4).Where((_, index) => index != 3))).OrderBy(row => row, StringComparer.Ordinal).ToArray();

        [Fact]
        public async Task TheHitsAreTheSameWhenTheSameSourceIsAnalyzedAgainAndWhenItsMethodsComeInAnotherOrder()
        {
            var limits = AnalysisLimits.Defaults with { CrossMethodDepth = 1, CrossMethodSteps = 3 };
            var (first, firstSummary) = await RunAsync(limits, ChainSource).ConfigureAwait(true);
            var (again, againSummary) = await RunAsync(limits, ChainSource).ConfigureAwait(true);
            var (reversed, reversedSummary) = await RunAsync(limits, ChainSourceReversed).ConfigureAwait(true);

            Assert.NotEmpty(first);
            Assert.Equal(first, again);
            Assert.Equal(firstSummary, againSummary);
            Assert.Equal(WithoutPosition(first), WithoutPosition(reversed));
            Assert.Equal(firstSummary, reversedSummary);
        }

        [Fact]
        public async Task TheSummaryCountsTheDistinctMembersTheRowsList()
        {
            foreach (var (limits, source, expectedHits) in new[]
            {
                (AnalysisLimits.Defaults with { CrossMethodSteps = 1 }, Source, "dial hits: cross-method 1; limits: "),
                (AnalysisLimits.Defaults with { CrossMethodDepth = 1 }, ChainSource, "dial hits: cross-method depth 2; limits: "),
            })
            {
                var (rows, summary) = await RunAsync(limits, source).ConfigureAwait(true);
                var members = rows.Select(row => row.Split('\t')[6]).Distinct(StringComparer.Ordinal).Count();

                Assert.Contains("; " + expectedHits, summary, StringComparison.Ordinal);
                if (string.Equals(source, ChainSource, StringComparison.Ordinal))
                {
                    Assert.DoesNotContain("couldn't finish", summary, StringComparison.Ordinal);
                }
                else
                {
                    Assert.EndsWith(" UGG couldn't finish " + members.ToString(CultureInfo.InvariantCulture) + " method(s); the findings are incomplete. [draft text]", summary, StringComparison.Ordinal);
                }

                var counted = int.Parse(expectedHits.Split(' ')[^3].TrimEnd(';'), CultureInfo.InvariantCulture);
                Assert.Equal(members, counted);
            }
        }

        [Fact]
        public async Task NoDialHitListsNothingAndTheSummarySaysNothingExtra()
        {
            var (rows, summary) = await RunAsync(AnalysisLimits.Defaults).ConfigureAwait(true);

            Assert.Empty(rows);
            Assert.DoesNotContain("couldn't finish", summary, StringComparison.Ordinal);
        }
    }
}
