using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A value picked from k and n - k is at most n; each twin fails that by one detail.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class ArgumentPickBoundTests
    {
        private const string Product = """
            public float M(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b) => a <= b ? a : b;
            """;

        [Fact]
        public async Task ABreakOnAProductThatStaysInfiniteIsReportedAsync() => Assert.True(await ReportsAsync(Product).ConfigureAwait(true));

        // One detail each: a return that is neither argument, a second argument above the total, no check that k is within the total.
        [Theory]
        [InlineData("a <= b ? a : b", "a <= b ? a : b + 1f")]
        [InlineData("Pick(k, n - k)", "Pick(k, n + k)")]
        [InlineData("if (k < 0 || k > n) return 0f;", "if (k < 0) return 0f;")]
        public async Task ABreakOnAProductWhoseFactorsMayBeNegativeIsKeptAsync(string from, string to)
        {
            var changed = Product.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Product, changed, StringComparer.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        // The same caller, and a second compilation where only the body of Pick differs.
        [Fact]
        public async Task TheAnswerAboutPickIsReadAgainWhenOnlyItsBodyChangesAsync()
        {
            var caller = Wrap(Product.Replace("Pick(k, n - k)", "Picker.Pick(k, n - k)", StringComparison.Ordinal));
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, caller, Picker("a <= b ? a : b"));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var pickTree = compilation.SyntaxTrees.Last();
            var changed = compilation.ReplaceSyntaxTree(
                pickTree,
                CSharpSyntaxTree.ParseText(Picker("a <= b ? a : b + 1f"), (CSharpParseOptions)pickTree.Options, pickTree.FilePath, cancellationToken: TestContext.Current.CancellationToken));

            var analyzer = new UggAnalyzer();
            var first = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            var second = await AnalyzerHarness.RunOnAsync(changed, HarnessOptions.Default, analyzer).ConfigureAwait(true);

            Assert.Contains(first, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
            Assert.DoesNotContain(second, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        private static string Picker(string body) => "public static class Picker { public static float Pick(float a, float b) => " + body + "; }";

        private static async Task<bool> ReportsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }
    }
}
