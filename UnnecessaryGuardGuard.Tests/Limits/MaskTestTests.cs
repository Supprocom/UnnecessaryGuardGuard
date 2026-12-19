using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A mask tested with & (against zero, itself or a pattern) is not a limit finding. The arm that once said so (IsMaskTest) was removed: with it forced off, every one of these stayed green.</summary>
    public sealed class MaskTestTests
    {
        [Theory]
        [InlineData("(flags & Mask) != 0")]
        [InlineData("(flags & Mask) == Mask")]
        [InlineData("(flags & Mask) != Mask")]
        [InlineData("(flags & Mask) is Mask")]
        [InlineData("(flags & Mask) is not 0")]
        [InlineData("(Mask & flags) == Mask")]
        [InlineData("((flags & Mask)) == Mask")]
        [InlineData("(flags & Mask) > 0")]
        [InlineData("(flags & Mask) == (Mask & 0x10)")]
        public async Task MaskTestIsNotAFindingAsync(string condition)
        {
            var source = "public static class C\n{\n    private const int Mask = 0x30;\n    public static bool M(int flags) { return " + condition + "; }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var n = all.Count(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            Assert.True(n == 0, "UGG7001 count " + n + " for " + condition);
        }
    }
}
