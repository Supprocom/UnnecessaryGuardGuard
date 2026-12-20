using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>Hitting a dial is never silent (spec 14): the hits are counted, shown in the UGG0001 summary and in <c>ugg report</c>.</summary>
    public sealed class DialHitsTests
    {
        private const string CalleeAndCaller = """
            using System;
            class C
            {
                static void Callee(int x) { if (x < 0) throw new ArgumentException("x"); }
                static void Caller() { Callee(5); Callee(7); }
            }
            """;

        [Fact]
        public void ADialCounterNothingHitReadsZeroSoNoCounterIsZeroHitsToo()
        {
            // CompilationFacts.Requests reads (DialHits.Current?.RefinementDepth ?? 0): with no counter the hits are 0, which is what a counter that was never hit reads.
            var fresh = new DialHits();
            Assert.Equal(0, fresh.RefinementDepth);
            Assert.Equal(0, fresh.NonConvergence);
            fresh.AddRefinementDepth();
            Assert.Equal(1, fresh.RefinementDepth);
            Assert.Equal(0, fresh.NonConvergence);
        }

        private static async Task<string> SummaryAsync(int? crossMethodSteps)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, CalleeAndCaller);
            var analyzer = new AreaProbeAnalyzer(() => new UggArea[] { new ClassOneArea() }, finish: true, crossMethodSteps);

            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);

            return diagnostics.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task ATinyCrossMethodBudgetShowsInTheSummary()
        {
            var summary = await SummaryAsync(crossMethodSteps: 1);

            Assert.Contains("; dial hits: cross-method ", summary, StringComparison.Ordinal);
            Assert.EndsWith("the findings are incomplete.", summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task NoHitPrintsNothingExtra()
        {
            var summary = await SummaryAsync(crossMethodSteps: null);

            Assert.DoesNotContain("dial hits", summary, StringComparison.Ordinal);
        }

        [Fact]
        public void TheTextNamesOnlyTheDialsThatWereHit()
        {
            var hits = new DialHits();
            Assert.Equal(string.Empty, hits.Describe(crossMethod: 0));

            using (hits.Enter())
            {
                Budgets.CountClassOneExhausted();
                Budgets.CountClassOneExhausted();
                Budgets.CountPathCapHit();
                Budgets.CountRefinementDepth();
            }

            Assert.Equal("dial hits: class-1 steps 2, path cap 1, cross-method 3, refinement depth 1", hits.Describe(crossMethod: 3));
            Assert.Equal("dial hits: class-1 steps 2, path cap 1, refinement depth 1", hits.Describe(crossMethod: 0));
        }

        [Fact]
        public void CountsGoToTheCompilationBeingAnalyzedOnThisThread()
        {
            var first = new DialHits();
            var second = new DialHits();

            using (first.Enter())
            {
                Budgets.CountPathCapHit();
                using (second.Enter())
                {
                    Budgets.CountPathCapHit();
                    Budgets.CountPathCapHit();
                }

                Budgets.CountPathCapHit();
            }

            Budgets.CountPathCapHit();

            Assert.Equal(2, first.PathCap);
            Assert.Equal(2, second.PathCap);
            Assert.Null(DialHits.Current);
        }

        [Fact]
        public void TheRefinementDepthDialHasItsSlot()
        {
            Assert.Equal(64, AnalysisLimits.Defaults.RefinementDepth);
        }

        [Fact]
        public void TheReportReadsTheDialHitsOfASarifSummary()
        {
            const string Sarif = """
                {"runs":[{"results":[
                  {"ruleId":"UGG3101","message":{"text":"a guard"}},
                  {"ruleId":"UGG0001","message":{"text":"UnnecessaryGuardGuard: narrowings: loud 1, silent 0; overrides none; boundaries 0; generator files not analyzed 0; dial hits: class-1 steps 2, cross-method 7."}}]}]}
                """;
            const string Quiet = """
                {"runs":[{"results":[{"ruleId":"UGG0001","message":{"text":"UnnecessaryGuardGuard: narrowings: loud 1, silent 0; overrides none; boundaries 0; generator files not analyzed 0."}}]}]}
                """;

            Assert.Equal("dial hits: class-1 steps 2, cross-method 7", SarifReader.DialHits(Sarif));
            Assert.Null(SarifReader.DialHits(Quiet));
        }

        [Fact]
        public void TheReportListsDialHitsPerProjectAndNothingWhenThereAreNone()
        {
            var findings = new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal);
            var hits = new Dictionary<string, string>(StringComparer.Ordinal) { ["Zeta"] = "dial hits: path cap 1", ["Alpha"] = "dial hits: class-1 steps 3" };

            var with = ReportFormatter.Format(findings, Array.Empty<AnalyzerTime>(), null, hits);
            var without = ReportFormatter.Format(findings, Array.Empty<AnalyzerTime>(), null, new Dictionary<string, string>(StringComparer.Ordinal));

            var lines = with.ToList();
            Assert.True(lines.FindIndex(l => string.Equals(l, "  Alpha: dial hits: class-1 steps 3", StringComparison.Ordinal)) < lines.FindIndex(l => string.Equals(l, "  Zeta: dial hits: path cap 1", StringComparison.Ordinal)));
            Assert.DoesNotContain(without, line => line.Contains("dial", StringComparison.OrdinalIgnoreCase));
        }
    }
}
