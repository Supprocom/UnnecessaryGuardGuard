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
            "static float M([PropagatesNonFinite] float p) => H1(p);\n"
            + string.Concat(Enumerable.Range(1, helpers - 1).Select(i => $"private static float H{i}(float x) => H{i + 1}(x) + 1f;\n"))
            + $"private static float H{helpers}(float x) => {last};\n";

        private static async Task<Diagnostic[]> RunAsync(string members)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, ContractTestSupport.Wrap(members));
            var found = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);
            return found.Where(d => d.Id == "UGG6003").ToArray();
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
            Assert.Contains("ugg_limit_cross_method_depth = 8", finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task AChainThatLosesTheNonFiniteValueStillFiresAsync()
        {
            var finding = Assert.Single(await RunAsync(Chain(4, "0f")));
            Assert.NotEqual(DiagnosticSeverity.Info, finding.Severity);
        }
    }
}
