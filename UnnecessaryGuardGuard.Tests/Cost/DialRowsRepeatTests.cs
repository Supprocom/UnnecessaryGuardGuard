using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// The same input analyzed again gives the same dial-hit rows and the same dial-hit count in the compilation's summary (item 8: a
    /// build-mode run of one corpus once printed 438 and 439 cross-method hits where the in-process listing had 437). The summary's count is
    /// the number of rows, so the two cannot differ within one run; and between runs nothing may change either.
    /// </summary>
    public sealed class DialRowsRepeatTests
    {
        private const int Chains = 40;
        private const int Depth = 4;
        private const int Runs = 6;

        // Many callees fed by two callers each, over chains longer than the depth, so that a good number of hits is made by concurrent requests.
        private static string Source()
        {
            var text = new StringBuilder("using System;\nclass C\n{\n");
            for (var c = 0; c < Chains; c++)
            {
                var n = c.ToString(CultureInfo.InvariantCulture);
                text.Append(CultureInfo.InvariantCulture, $"static void Callee{n}(int x) {{ if (x < 0) throw new ArgumentException(\"x\"); }}\n");
                text.Append(CultureInfo.InvariantCulture, $"static void Caller{n}() {{ Callee{n}(Short{n}()); Callee{n}(Long{n}()); }}\n");
                text.Append(CultureInfo.InvariantCulture, $"static int Short{n}() => K{n}();\nstatic int Long{n}() => Mid{n}();\nstatic int Mid{n}() => K{n}();\n");
                text.Append(CultureInfo.InvariantCulture, $"static int K{n}() => J{n}a();\nstatic int J{n}a() => J{n}b();\nstatic int J{n}b() => J{n}c();\nstatic int J{n}c() => J{n}d();\nstatic int J{n}d() => 5;\n");
            }

            return text.Append("}\n").ToString();
        }

        private static async Task<(string Rows, string Summary, int RowCount)> RunAsync(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { OwnReferences = true }, source);
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, AnalysisLimits.Defaults with { CrossMethodDepth = Depth });
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            var rows = SiteRows.From(compilation, seen, Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src")
                .Where(row => string.Equals(row.Kind, "dial", StringComparison.Ordinal))
                .Select(row => row.Form + "|" + row.Member + "|" + row.Path + ":" + row.Line.ToString(CultureInfo.InvariantCulture) + ":" + row.Column.ToString(CultureInfo.InvariantCulture))
                .OrderBy(row => row, StringComparer.Ordinal)
                .ToList();
            var summary = string.Join("\n", diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).Select(d => d.GetMessage(CultureInfo.InvariantCulture)));
            return (string.Join("\n", rows), summary, rows.Count);
        }

        [Fact]
        public async Task TheSameInputAnalyzedAgainGivesTheSameDialRowsAndTheSameSummaryAsync()
        {
            var source = Source();
            var first = await RunAsync(source).ConfigureAwait(true);
            Assert.True(first.RowCount > 0, "the input hits no dial; the test proves nothing");
            Assert.Contains("cross-method depth " + first.RowCount.ToString(CultureInfo.InvariantCulture), first.Summary, StringComparison.Ordinal);
            for (var run = 1; run < Runs; run++)
            {
                var again = await RunAsync(source).ConfigureAwait(true);
                Assert.Equal(first.Rows, again.Rows);
                Assert.Equal(first.Summary, again.Summary);
            }
        }
    }
}
