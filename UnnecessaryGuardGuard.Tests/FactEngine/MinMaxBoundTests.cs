using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A bound on the smaller of two numbers from below, or on the larger from above, bounds each of the two.</summary>
    public sealed class MinMaxBoundTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005" };

        private const string Template = """
            using System;
            internal static class P {
                internal static int Sink;
                internal static void G(TYPE a, TYPE b, TYPE c) {
                    TYPE d = OF;
                    if (!(d CONDITION)) { return; }
                    if (CHECK) { Sink = 1; }
                }
            }
            """;

        [Theory]
        [InlineData("int", "Math.Min(a, b)", ">= 5", "a < 5", true)]
        [InlineData("int", "Math.Min(a, b)", ">= 5", "b < 5", true)]
        [InlineData("int", "Math.Max(a, b)", "<= 5", "b > 5", true)]
        [InlineData("int", "Math.Min(Math.Min(a, b), c)", ">= 5", "c < 5", true)]
        [InlineData("double", "Math.Min(a, b)", ">= 5", "a < 5", true)]
        [InlineData("double", "Math.Max(a, b)", "<= 5", "b > 5", true)]
        // The other way round says nothing of either one.
        [InlineData("int", "Math.Min(a, b)", "<= 5", "a > 5", false)]
        [InlineData("int", "Math.Max(a, b)", ">= 5", "a < 5", false)]
        [InlineData("int", "Math.Max(Math.Min(a, b), c)", "<= 5", "a > 5", false)]
        // A result that may be NaN bounds nothing: the `continue` on the other side of this test is taken for NaN too.
        [InlineData("double", "Math.Min(a, b)", ">= 5 || double.IsNaN(d)", "a < 5", false)]
        // The operand is written after the smaller one was taken.
        [InlineData("int", "Math.Min(a, b); a = c", ">= 5", "a < 5", false)]
        public async Task ABoundOfTheSmallerOrLargerReachesTheOperandsAsync(string type, string of, string condition, string check, bool unneeded)
        {
            string source = Template
                .Replace("TYPE", type, StringComparison.Ordinal)
                .Replace("OF", of, StringComparison.Ordinal)
                .Replace("CONDITION", condition, StringComparison.Ordinal)
                .Replace("CHECK", check, StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
