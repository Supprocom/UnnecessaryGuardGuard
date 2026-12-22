using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A shortcut for tiny doubles that the code below gives anyway; each twin fails that by one detail.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class BitBoundedShortcutTests
    {
        private const string Shortcut = """
            public static double M(double x)
            {
                var high = High(x);
                var magnitude = high & 0x7fffffff;
                if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d;
                var r = R(x * x);
                return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
            }
            private static int High(double v) { return (int)(System.BitConverter.DoubleToInt64Bits(v) >> 32); }
            private static double R(double z) { var p = z * (0.16 + z * -0.32); var q = 1.0 + z * -2.4; return p / q; }
            """;

        [Fact]
        public async Task AShortcutTheCodeBelowGivesAnywayIsReportedAsync() => Assert.True(await ReportsAsync(Shortcut).ConfigureAwait(true));

        // One detail each: a bound wide enough to change the result, another constant, a result that follows the argument,
        // a test that is not on the magnitude, and an argument written between the test and its use.
        [Theory]
        [InlineData("magnitude <= 0x3c600000", "magnitude <= 0x3e400000")]
        [InlineData("return 1.5707963267948966d + 6.123233995736766E-17d;", "return 1.5d;")]
        [InlineData("return 1.5707963267948966d - (x -", "return x + 1.5707963267948966d * (x -")]
        [InlineData("var magnitude = high & 0x7fffffff;", "var magnitude = high;")]
        [InlineData("var r = R(x * x);", "x = x + 1.0; var r = R(x * x);")]
        public async Task AShortcutThatDecidesSomethingIsKeptAsync(string from, string to)
        {
            var changed = Shortcut.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Shortcut, changed, StringComparer.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        private static async Task<bool> ReportsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }
    }
}
