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
    /// force, and the UGG0001 summary says UGG couldn't finish n method(s). A limit below its shipped default is a load-time error, so the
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

        private static async Task<(string[] Rows, string Summary)> RunAsync(AnalysisLimits limits)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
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
                "site\tlisted\tFile0.cs:4:5\t-\tdial\tcross-method budget\tC.Callee(int)\t67313b5b59c0675c#0\tdial hit: cross-method budget; the limit in force is 1 (ugg_limit_cross_method_steps)\t\tn/a\tnone\tnone\tdial:cross-method budget",
                Assert.Single(rows));
            Assert.EndsWith(" UGG couldn't finish 1 method(s); the findings are incomplete. [draft text]", summary, StringComparison.Ordinal);
            Assert.Equal("UGG couldn't finish 1 method(s); the findings are incomplete. [draft text]", UnnecessaryGuardGuard.Overrides.Finish.CouldNotFinish(1));
            Assert.Equal(1, SarifReader.UnfinishedFromMessage(summary));
            Assert.Equal("dial hits: cross-method 1", SarifReader.DialHitsFromMessage(summary)?.Split("; limits")[0]);
            Assert.DoesNotContain("couldn't", SarifReader.LimitsFromMessage(summary), StringComparison.Ordinal);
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
