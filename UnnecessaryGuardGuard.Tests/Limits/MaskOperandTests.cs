using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A mask whose result is only compared is an operand; one that is kept cuts the value and is a limit.</summary>
    public sealed class MaskOperandTests
    {
        [Theory]
        [InlineData("static bool M(int word, int count) => (word & 0xffff) < count;", "0xffff", null)]
        [InlineData("static bool M(int word, int count) => (word & 0xffff) >= count;", "0xffff", null)]
        [InlineData("static bool M(ulong bits, ulong limit) => (bits & 0x7ffffffffffffffful) > limit;", "0x7ffffffffffffffful", null)]
        [InlineData("static bool M(int word) => (word & 0xffff) is > 5;", "0xffff", "5")]
        public async Task AMaskThatIsOnlyComparedIsNoLimitAsync(string method, string mask, string? expectedBound)
        {
            var (source, limits) = await LimitWarningsAsync(method).ConfigureAwait(true);
            var maskStart = source.IndexOf(mask, StringComparison.Ordinal);
            Assert.True(maskStart >= 0);
            var maskSpan = new TextSpan(maskStart, mask.Length);

            Assert.DoesNotContain(limits, d => d.Location.SourceSpan.IntersectsWith(maskSpan));
            if (expectedBound is null)
            {
                Assert.Empty(limits);
                return;
            }

            var finding = Assert.Single(limits);
            Assert.Equal(DiagnosticIds.LiteralBound, finding.Id);
            Assert.Equal(expectedBound, await TextOfAsync(finding).ConfigureAwait(true));
        }

        // `> field` asks whether all of the mask's upper bits are set; `> 0x10` cuts off in the middle of what the mask lets through.
        [Theory]
        [InlineData("static bool M(ulong bits) => (bits & 0x7ffffffffffffffful) > 0x7ff0000000000000ul;", false)]
        [InlineData("static bool M(int word) => (word & 0xff) > 0xf0;", false)]
        [InlineData("static bool M(int word) => (word & 0xff) > 0x10;", true)]
        [InlineData("static bool M(int word) => (word & 0xff) > 0x70;", true)]
        public async Task OnlyAllOfTheMasksUpperBitsAreNoBoundAsync(string method, bool fires)
        {
            var (_, limits) = await LimitWarningsAsync(method).ConfigureAwait(true);
            Assert.Equal(fires, limits.Length != 0);
        }

        [Fact]
        public async Task AMaskThatIsKeptIsALimitAsync()
        {
            var (_, limits) = await LimitWarningsAsync("static int M(int word, int count) { var low = word & 0xffff; return low + count; }").ConfigureAwait(true);
            Assert.NotEmpty(limits);
        }

        private static async Task<(string Source, Diagnostic[] Limits)> LimitWarningsAsync(string method)
        {
            var source = "public static class C { public " + method + " }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            var limits = diagnostics
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .ToArray();
            return (source, limits);
        }

        private static async Task<string> TextOfAsync(Diagnostic diagnostic) =>
            diagnostic.Location.SourceTree is { } tree
                ? (await tree.GetTextAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ToString(diagnostic.Location.SourceSpan)
                : string.Empty;
    }
}
