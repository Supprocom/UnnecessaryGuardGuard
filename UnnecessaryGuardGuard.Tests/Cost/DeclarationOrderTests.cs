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
    /// The three shapes where one callee is fed by Short() and Long1(), which both reach K, whose chain of J methods is one, two and three
    /// long at depth 4, 5 and 6: the order the methods are declared in changes no finding and no dial-hit row, and neither does the order of
    /// the two calls inside Caller (a finding blocks no later guard: G6, ruling 68b0e5ef7).
    /// </summary>
    public sealed class DeclarationOrderTests
    {
        private static string Chain(int length)
        {
            var text = new StringBuilder("static int K() => " + (length == 0 ? "5" : "J1()") + ";\n");
            for (var i = 1; i <= length; i++)
            {
                text.Append(CultureInfo.InvariantCulture, $"static int J{i}() => {(i == length ? "5" : "J" + (i + 1).ToString(CultureInfo.InvariantCulture) + "()")};\n");
            }

            return text.ToString();
        }

        private static string[] Members(int chain, bool shortFirst) => new[]
        {
            "static void Callee(int x) { if (x < 0) throw new ArgumentException(\"x\"); }\n",
            shortFirst ? "static void Caller() { Callee(Short()); Callee(Long1()); }\n" : "static void Caller() { Callee(Long1()); Callee(Short()); }\n",
            "static int Short() => K();\n",
            "static int Long1() => Long2();\n",
            "static int Long2() => K();\n",
            Chain(chain),
        };

        private static readonly int[][] Orders =
        {
            new[] { 0, 1, 2, 3, 4, 5 },
            new[] { 5, 4, 3, 2, 1, 0 },
            new[] { 0, 1, 3, 2, 4, 5 },
            new[] { 2, 0, 1, 3, 4, 5 },
            new[] { 3, 4, 0, 1, 2, 5 },
            new[] { 5, 3, 4, 2, 0, 1 },
        };

        private static async Task<(string Findings, string Rows)> RunAsync(int depth, string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { OwnReferences = true }, source);
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, AnalysisLimits.Defaults with { CrossMethodDepth = depth });
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            var rows = SiteRows.From(compilation, seen, Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src")
                .Where(row => string.Equals(row.Kind, "dial", StringComparison.Ordinal))
                .Select(row => row.Form + "|" + row.Member)
                .OrderBy(row => row, StringComparer.Ordinal);
            var findings = diagnostics
                .Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                .Select(d => d.Id + "|" + d.Severity + "|" + d.GetMessage(CultureInfo.InvariantCulture))
                .OrderBy(finding => finding, StringComparer.Ordinal);
            return (string.Join("\n", findings), string.Join("\n", rows));
        }

        [Theory]
        [InlineData(4, 1, true)]
        [InlineData(5, 2, true)]
        [InlineData(6, 3, true)]
        [InlineData(4, 1, false)]
        [InlineData(5, 2, false)]
        [InlineData(6, 3, false)]
        public async Task TheOrderTheMethodsAreDeclaredInChangesNeitherAFindingNorADialHitRowAsync(int depth, int chain, bool shortFirst)
        {
            var parts = Members(chain, shortFirst);
            string? findings = null;
            string? rows = null;
            foreach (var order in Orders)
            {
                var source = "using System;\nclass C\n{\n" + string.Concat(order.Select(index => parts[index])) + "}\n";
                var (foundHere, rowsHere) = await RunAsync(depth, source).ConfigureAwait(true);
                findings ??= foundHere;
                rows ??= rowsHere;
                Assert.NotEmpty(rowsHere);
                Assert.Equal(findings, foundHere);
                Assert.Equal(rows, rowsHere);
            }
        }

        [Theory]
        [InlineData(4, 1)]
        [InlineData(5, 2)]
        [InlineData(6, 3)]
        public async Task TheOrderOfTheTwoCallsChangesNoFindingAsync(int depth, int chain)
        {
            var (shortFirst, _) = await RunAsync(depth, "using System;\nclass C\n{\n" + string.Concat(Members(chain, shortFirst: true)) + "}\n").ConfigureAwait(true);
            var (longFirst, _) = await RunAsync(depth, "using System;\nclass C\n{\n" + string.Concat(Members(chain, shortFirst: false)) + "}\n").ConfigureAwait(true);

            Assert.NotEmpty(shortFirst);
            Assert.Equal(shortFirst, longFirst);
        }

        [Theory]
        [InlineData(4, 1)]
        [InlineData(5, 2)]
        [InlineData(6, 3)]
        public async Task TheOrderOfTheTwoCallsChangesNeitherAFindingNorADialHitRowAsync(int depth, int chain)
        {
            var (shortFirst, shortRows) = await RunAsync(depth, "using System;\nclass C\n{\n" + string.Concat(Members(chain, shortFirst: true)) + "}\n").ConfigureAwait(true);
            var (longFirst, longRows) = await RunAsync(depth, "using System;\nclass C\n{\n" + string.Concat(Members(chain, shortFirst: false)) + "}\n").ConfigureAwait(true);

            Assert.NotEmpty(shortRows);
            Assert.Equal(shortFirst, longFirst);
            Assert.Equal(shortRows, longRows);
        }
    }
}
