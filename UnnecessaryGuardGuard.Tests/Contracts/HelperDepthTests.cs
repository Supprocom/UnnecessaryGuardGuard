using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>A proof follows helpers to the depth of ugg_limit_cross_method_depth (8); past it, it is unfinished, not failed.</summary>
    public class HelperDepthTests
    {
        private static string Chain(int helpers, string last) =>
            "static float M([PropagatesNonFinite] float p) => H1(p);\n" + Helpers(helpers, last);

        private static string Helpers(int helpers, string last) =>
            string.Concat(Enumerable.Range(1, helpers - 1).Select(i => $"private static float H{i}(float x) => H{i + 1}(x) + 1f;\n"))
            + $"private static float H{helpers}(float x) => {last};\n";

        private static async Task<Diagnostic[]> RunAsync(string members)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, ContractTestSupport.Wrap(members));
            var found = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);
            return found.Where(d => string.Equals(d.Id, "UGG6003", System.StringComparison.Ordinal)).ToArray();
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(8)]
        public async Task AChainWithinTheDepthIsProvenAsync(int helpers) =>
            Assert.Empty(await RunAsync(Chain(helpers, "x + 1f")));

        [Fact]
        public async Task AChainPastTheDepthIsUnprovenNotAnErrorAsync()
        {
            var finding = Assert.Single(await RunAsync(Chain(9, "x + 1f")));
            Assert.Equal(DiagnosticSeverity.Info, finding.Severity);
            Assert.Contains("ugg_limit_cross_method_depth = 8", finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AChainThatLosesTheNonFiniteValueStillFiresAsync()
        {
            var finding = Assert.Single(await RunAsync(Chain(4, "0f")));
            Assert.NotEqual(DiagnosticSeverity.Info, finding.Severity);
        }

        [Theory]
        [InlineData("_ = H1(p);")]
        [InlineData("_ = Walk(3);")]
        public async Task AChainThatDoesNotFlowIntoTheResultHidesNothingAsync(string unrelated)
        {
            var finding = Assert.Single(await RunAsync(
                "static float M([PropagatesNonFinite] float p) { " + unrelated + " return 0f; }\n"
                + "private static int Walk(int n) => n > 0 ? Walk(n - 1) : 0;\n"
                + Helpers(9, "x + 1f")));
            Assert.NotEqual(DiagnosticSeverity.Info, finding.Severity);
        }

        [Fact]
        public async Task AChainThatFlowsThroughLocalsIsUnprovenAsync()
        {
            var finding = Assert.Single(await RunAsync(
                "static float M([PropagatesNonFinite] float p) { var a = H1(p); var b = a; return b; }\n" + Helpers(9, "x + 1f")));
            Assert.Equal(DiagnosticSeverity.Info, finding.Severity);
        }

        [Fact]
        public async Task AFieldAndAnOutValueAreFollowedToTheSameDepthAsync()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, ContractTestSupport.Wrap(
                "private float _v;\n"
                + "public void Set(float v) { _v = v; }\n"
                + "static void Take([InRange(0, 1)] float v) { }\n"
                + "public void Field() { if (_v >= 0f && _v <= 1f) Take(Get1()); }\n"
                + "public static void Out(float q) { Put1(q, out var y); Take(y); }\n"
                + "private float Get1() => Get2();\nprivate float Get2() => Get3();\nprivate float Get3() => Get4();\nprivate float Get4() => _v;\n"
                + "private static void Put1(float x, out float r) { Put2(x, out r); }\nprivate static void Put2(float x, out float r) { Put3(x, out r); }\n"
                + "private static void Put3(float x, out float r) { Put4(x, out r); }\nprivate static void Put4(float x, out float r) { r = 0.5f; }\n"));
            var found = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(found, d => string.Equals(d.Id, "UGG6001", System.StringComparison.Ordinal));
        }
    }
}
