using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A sum with an addend that is 0 is the other addend, so nothing lies between the two.</summary>
    public sealed class ZeroSumTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Template = """
            internal static class P {
                internal static int Sink;
                internal static void G(int first, int count) {
                    if (count != ADDEND) { return; }
                    int end = SUM;
                    if (first < end) { Sink = 1; }
                }
            }
            """;

        [Theory]
        [InlineData("0", "first + count", true)]
        [InlineData("0", "count + first", true)]
        [InlineData("0", "first - count", true)]
        [InlineData("1", "first + count", false)]
        [InlineData("0", "count - first", false)]
        [InlineData("0", "first + (first = count)", false)]
        public async Task ALoopBoundOfAZeroSumIsEmptyAsync(string addend, string sum, bool unneeded)
        {
            string source = Template.Replace("ADDEND", addend, StringComparison.Ordinal).Replace("SUM", sum, StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
