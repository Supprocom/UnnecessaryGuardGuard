using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// What a count reaches is a fact of the code: the order of the source files, and so the order the reads and calls are found in,
    /// changes no finding. A circle of copies under a method that two callers must both record, and a copy reached both by a long way
    /// past the depth limit and by a short one, each give the same answer in both orders.
    /// </summary>
    public sealed class SymbolReadOrderTests
    {
        private const string Head = "using System;\npublic static partial class C\n{\n";

        // The count is returned by Get(); one caller keeps it in a, the other in n; a and n copy each other, and only a is printed.
        private static string[] Circle(string sink) => new[]
        {
            Head
            + "private static int r, a, n;\n"
            + "public static void M(int x) { if (x < 0) { r++; return; } Console.WriteLine(x); }\n"
            + "private static int Get() { return r; }\n"
            + "public static void One() { a = Get(); }\n"
            + "public static void CopyA() { n = a; }\n"
            + "public static void PrintA() { " + sink + " }\n"
            + "}\n",
            Head
            + "public static void Two() { n = Get(); }\n"
            + "public static void CopyN() { a = n; }\n"
            + "}\n",
        };

        // With a depth limit of 2 the way r, p, q, s is one step too long to reach the print, and the way r, q, s reaches it.
        private static string[] Depth(string sink) => new[]
        {
            Head
            + "private static int r, p, q, s;\n"
            + "public static void M(int x) { if (x < 0) { r++; return; } Console.WriteLine(x); }\n"
            + "public static void Long() { p = r; }\n"
            + "public static void CopyP() { q = p; }\n"
            + "public static void CopyQ() { s = q; }\n"
            + "public static void PrintS() { " + sink + " }\n"
            + "}\n",
            Head
            + "public static void Short() { q = r; }\n"
            + "}\n",
        };

        // The same circle with a replaced value in place of a count: its way goes through RecordedFlow.
        private static string[] ValueCircle(string sink) => Circle(sink)
            .Select(source => source.Replace("public static void M(int x) { if (x < 0) { r++; return; } Console.WriteLine(x); }", "public static void M(int? x) { r = x ?? 7; }", StringComparison.Ordinal))
            .ToArray();

        private static async Task<string> FindingsAsync(int depth, string[] sources)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, sources);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var analyzer = new UggAnalyzer(_ => { }, AnalysisLimits.Defaults with { CrossMethodDepth = depth });
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            return string.Join(
                "\n",
                diagnostics
                    .Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                    // The Information on the 0 of `x < 0` says nothing about what a count reaches.
                    .Where(d => !(string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info))
                    .Select(d => d.Id + "|" + d.Severity + "|" + d.GetMessage(CultureInfo.InvariantCulture))
                    .OrderBy(finding => finding, StringComparer.Ordinal));
        }

        private static async Task<(string Forward, string Backward)> BothOrdersAsync(int depth, string[] sources) =>
            (await FindingsAsync(depth, sources).ConfigureAwait(true), await FindingsAsync(depth, sources.Reverse().ToArray()).ConfigureAwait(true));

        [Fact]
        public async Task ACircleOfCopiesThatIsPrintedRecordsTheCountInBothFileOrdersAsync()
        {
            var (forward, backward) = await BothOrdersAsync(8, Circle("Console.WriteLine(a);")).ConfigureAwait(true);

            Assert.Equal(forward, backward);
            Assert.Empty(forward);
        }

        [Fact]
        public async Task ACircleOfCopiesThatIsNeverPrintedFiresInBothFileOrdersAsync()
        {
            var (forward, backward) = await BothOrdersAsync(8, Circle(string.Empty)).ConfigureAwait(true);

            Assert.Equal(forward, backward);
            Assert.NotEmpty(forward);
        }

        [Fact]
        public async Task TheShortWayUnderTheDepthLimitRecordsTheCountInBothFileOrdersAsync()
        {
            var (forward, backward) = await BothOrdersAsync(2, Depth("Console.WriteLine(s);")).ConfigureAwait(true);

            Assert.Equal(forward, backward);
            Assert.Empty(forward);
        }

        [Fact]
        public async Task ACountNeverPrintedUnderTheDepthLimitFiresInBothFileOrdersAsync()
        {
            var (forward, backward) = await BothOrdersAsync(2, Depth(string.Empty)).ConfigureAwait(true);

            Assert.Equal(forward, backward);
            Assert.NotEmpty(forward);
        }

        [Theory]
        [InlineData("Console.WriteLine(a);")]
        [InlineData("")]
        public async Task AReplacedValueInACircleOfCopiesGivesTheSameFindingsInBothFileOrdersAsync(string sink)
        {
            var sources = ValueCircle(sink);
            Assert.Contains("x ?? 7", sources[0], StringComparison.Ordinal);

            var (forward, backward) = await BothOrdersAsync(8, sources).ConfigureAwait(true);

            Assert.Equal(forward, backward);
        }
    }
}
