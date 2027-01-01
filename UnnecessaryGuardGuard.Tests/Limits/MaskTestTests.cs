using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A mask tested with & (against zero, itself or a pattern) is not a limit finding. The arm that once said so (IsMaskTest) was removed: with it forced off, every one of these stayed green. What keeps them findings-free now is LimitsCollector.IsBitTest (with it forced false, 2 of the 9 go red). The rule is the owner's of 15 Dec 14:34:45Z (decisions.md, 2026-12-18T23:14Z): composing or testing flag consts with | and & is identity over a set, the consts are only operands.</summary>
    public sealed class MaskTestTests
    {
        [Theory]
        [InlineData("(flags & Mask) != 0", "")]
        [InlineData("(flags & Mask) == Mask", "")]
        [InlineData("(flags & Mask) != Mask", "")]
        [InlineData("(flags & Mask) is Mask", "")]
        [InlineData("(flags & Mask) is not 0", "")]
        [InlineData("(Mask & flags) == Mask", "")]
        [InlineData("((flags & Mask)) == Mask", "")]
        [InlineData("(flags & Mask) > 0", "Info: This is 0, where indexes start, a value .NET gives a meaning here; consider whether that meaning is the one you intend.")]
        [InlineData("(flags & Mask) == (Mask & 0x10)", "")]
        public async Task MaskTestIsNoLimitAsync(string condition, string expected)
        {
            var source = "public static class C\n{\n    private const int Mask = 0x30;\n    public static bool M(int flags) { return " + condition + "; }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal))
                .Select(d => d.Severity + ": " + d.GetMessage(CultureInfo.InvariantCulture));
            Assert.Equal(expected, string.Join("\n", found));
        }
    }
}
