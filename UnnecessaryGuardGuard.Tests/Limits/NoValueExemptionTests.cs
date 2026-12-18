using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A literal is never exempt by its value: a 1, a 2 or a -1 that is a modulus, a char bound or a clamp step is a finding like any
    /// other. What stays exempt is 0 where an index starts, a literal that is only an operand, and what .NET defines.
    /// </summary>
    public sealed class NoValueExemptionTests
    {
        private static async Task<string[]> LimitTextsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var hits = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning).ToArray();
            var texts = hits.Select(d => d.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(d.Location.SourceSpan)).ToArray();
            return texts;
        }

        [Theory]
        [InlineData("2")]
        [InlineData("1")]
        [InlineData("-1")]
        public async Task AModulusInALoopIsAFindingWhateverItsValueAsync(string modulus)
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    public static int Run(int n)
                    {
                        var total = 0;
                        for (var i = 0; i < n; i++)
                        {
                            if (i % MODULUS == 0)
                            {
                                total += i;
                            }
                        }

                        return total;
                    }
                }
                """.Replace("MODULUS", modulus, StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.Contains(modulus, texts, StringComparer.Ordinal);
        }

        [Fact]
        public async Task ACharBoundOfOneIsAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    public static bool Run(string s) => s.Length > '\u0001';
                }
                """).ConfigureAwait(true);

            Assert.Contains("'\\u0001'", texts, StringComparer.Ordinal);
        }

        [Fact]
        public async Task AClampStepOfOneIsAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                using System;

                public static class C
                {
                    public static int Run(int x, int lo, int hi) => Math.Clamp(x + 1, lo, hi);
                }
                """).ConfigureAwait(true);

            Assert.Contains("1", texts, StringComparer.Ordinal);
        }
    }
}
