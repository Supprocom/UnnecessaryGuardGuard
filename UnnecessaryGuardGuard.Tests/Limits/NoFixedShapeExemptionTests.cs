using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A bound that happens to equal a size or a bit width is still a bound: the developer writes the source (the collection's own
    /// Length, sizeof(T) * 8), makes it configurable, or overrides it. A shift or mask amount, and a divisor that converts units, are
    /// operands by position and are not bounds.
    /// </summary>
    public sealed class NoFixedShapeExemptionTests
    {
        private static async Task<string[]> LimitTextsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(d.Location.SourceSpan))
                .ToArray();
        }

        [Fact]
        public async Task ALoopBoundThatEqualsThePlainCreationSizeIsAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    public static double Run()
                    {
                        var v = new double[3];
                        for (var i = 0; i < 3; i++)
                        {
                            v[i] = 1.5;
                        }

                        return v[0];
                    }
                }
                """).ConfigureAwait(true);

            Assert.Equal(2, texts.Count(text => string.Equals(text, "3", StringComparison.Ordinal)));
        }

        [Fact]
        public async Task ALoopBoundThatIsTheCollectionsLengthIsNotAFindingAsync()
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    public static double Run(double[] v)
                    {
                        var total = 0.0;
                        for (var i = 0; i < v.Length; i++)
                        {
                            total += v[i];
                        }

                        return total;
                    }
                }
                """).ConfigureAwait(true);

            Assert.Empty(texts);
        }

        [Fact]
        public async Task ABitWidthLoopBoundIsAFindingUnlessWrittenAsItsSourceAsync()
        {
            var literal = await LimitTextsAsync("""
                public static class C
                {
                    public static int Count(uint mask)
                    {
                        var total = 0;
                        for (var bit = 0; bit < 32; bit++)
                        {
                            if (((mask >> bit) & 1U) != 0U)
                            {
                                total++;
                            }
                        }

                        return total;
                    }
                }
                """).ConfigureAwait(true);
            var source = await LimitTextsAsync("""
                public static class C
                {
                    public static int Count(uint mask)
                    {
                        var total = 0;
                        for (var bit = 0; bit < sizeof(uint) * 8; bit++)
                        {
                            if (((mask >> bit) & 1U) != 0U)
                            {
                                total++;
                            }
                        }

                        return total;
                    }
                }
                """).ConfigureAwait(true);

            Assert.Contains("32", literal, StringComparer.Ordinal);
            Assert.Empty(source);
        }

        [Fact]
        public async Task AModulusInAShiftIsABoundAndADivisorThatConvertsUnitsIsNotAsync()
        {
            var texts = await LimitTextsAsync("""
                public static class C
                {
                    public static void Set(ulong[] words, int count)
                    {
                        for (var i = 0; i < count; i++)
                        {
                            words[i / 64] |= 1UL << (i % 64);
                        }
                    }
                }
                """).ConfigureAwait(true);

            Assert.Equal(1, texts.Count(text => string.Equals(text, "64", StringComparison.Ordinal)));
        }
    }
}
