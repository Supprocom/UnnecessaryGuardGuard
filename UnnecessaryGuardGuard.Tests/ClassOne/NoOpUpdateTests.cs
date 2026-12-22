using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// A guard on an empty mask is covered by updates that all add or OR zero when the mask is zero. Each twin breaks that by one
    /// detail: an update that adds something, or an element that may be outside its array.
    /// </summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class NoOpUpdateTests
    {
        private static string Method(string added, string index) =>
            $$"""
            public int M(uint[] masks, uint other)
            {
                var counts = new int[4];
                var seen = 0u;
                for (var k = 0; k < masks.Length; k++)
                {
                    var mask = masks[k];
                    if (mask == 0) continue;
                    seen |= mask;
                    var bits = System.Numerics.BitOperations.PopCount(mask);
                    counts[{{index}}] += {{added}};
                }
                return counts[0] + (int)seen;
            }
            """;

        // `a` was made from `b` before `b` changed: that `b` is zero now says nothing about `a`.
        [Fact]
        public async Task AZeroReadLaterSaysNothingAboutAnEarlierCopyAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public uint M(uint[] masks, uint other)
                {
                    var seen = 0u;
                    for (var k = 0; k < masks.Length; k++)
                    {
                        var b = masks[k];
                        var a = b;
                        b &= other;
                        if (b == 0) continue;
                        seen |= a;
                    }
                    return seen;
                }
                """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }

        [Theory]
        [InlineData("bits", "k & 3", true)]
        [InlineData("System.Numerics.BitOperations.PopCount(mask & other)", "k & 3", true)]
        [InlineData("bits + 1", "k & 3", false)]
        [InlineData("System.Numerics.BitOperations.PopCount(mask | other)", "k & 3", false)]
        [InlineData("bits", "k", false)]
        public async Task TheGuardOnAnEmptyMaskIsReportedOnlyWhenNothingChangesAsync(string added, string index, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method(added, index))).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1002"));
        }
    }
}
