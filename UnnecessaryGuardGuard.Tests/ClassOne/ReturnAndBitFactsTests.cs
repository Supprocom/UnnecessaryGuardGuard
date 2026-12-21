using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>What a call gives a clamp: the return of a method with parameters, and the range of System.Numerics.BitOperations.Log2.</summary>
    [Trait("Area", "ReturnAndBitFacts")]
    public sealed class ReturnAndBitFactsTests
    {
        private static async Task<bool> NeverTrueAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1001", System.StringComparison.Ordinal));
        }

        [Fact]
        public async Task AClampBelowWhatLog2PlusOneGivesIsNeverTrueAsync() =>
            Assert.True(await NeverTrueAsync("""
            public int M(uint v) => System.Math.Max(1, System.Numerics.BitOperations.Log2(v) + 1);
            """).ConfigureAwait(true));

        [Fact]
        public async Task AClampAtWhatLog2MinusOneCanGiveIsKeptAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(uint v) => System.Math.Max(1, System.Numerics.BitOperations.Log2(v) - 1);
            """).ConfigureAwait(true));

        [Fact]
        public async Task ALog2OfOneOwnTypeIsNotTheLibraryOneAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(uint v) => System.Math.Max(1, Mine.Log2(v) + 1);
            private static class Mine { public static int Log2(uint v) => (int)v - 100; }
            """).ConfigureAwait(true));

        [Fact]
        public async Task AClampBelowTheReturnOfAMethodWithAParameterIsNeverTrueAsync() =>
            Assert.True(await NeverTrueAsync("""
            public int M(bool b) { int t = Pick(b); return System.Math.Max(1, t); }
            private static int Pick(bool b) => b ? 5 : 7;
            """).ConfigureAwait(true));

        [Fact]
        public async Task AClampAboveAReturnThatCanBeBelowItIsKeptAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(bool b) { int t = Pick(b); return System.Math.Max(1, t); }
            private static int Pick(bool b) => b ? 5 : -7;
            """).ConfigureAwait(true));

        [Fact]
        public async Task AReturnThatDependsOnTheParameterIsKeptAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(int x) { int t = Echo(x); return System.Math.Max(1, t); }
            private static int Echo(int x) => x;
            """).ConfigureAwait(true));

        [Fact]
        public async Task AClampBelowTheArmsOfASwitchExpressionIsNeverTrueAsync() =>
            Assert.True(await NeverTrueAsync("""
            public int M(int v) { int t = Pick(v); return System.Math.Max(1, t); }
            private static int Pick(int v) => v switch { <= 64 => 400_000, <= 1024 => 150_000, _ => 32_000 };
            """).ConfigureAwait(true));

        [Fact]
        public async Task AClampAboveAnArmThatCanBeBelowItIsKeptAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(int v) { int t = Pick(v); return System.Math.Max(1, t); }
            private static int Pick(int v) => v switch { <= 64 => 400_000, <= 1024 => -150_000, _ => 32_000 };
            """).ConfigureAwait(true));

        [Fact]
        public async Task ADivisionTruncatesTowardZeroSoNegativeDividendsAboveMinusTheDivisorGiveZeroAsync() =>
            Assert.True(await NeverTrueAsync("""
            public int M(int ix) { int r = 0; if (ix >= 0x413921fc) { int e0 = (ix >> 20) - 1046; int jv = (e0 - 3) / 24; if (jv < 0) { jv = 0; } r = jv; } return r; }
            """).ConfigureAwait(true));

        [Fact]
        public async Task ADivisionOfADividendThatCanBeBelowMinusTheDivisorIsKeptAsync() =>
            Assert.False(await NeverTrueAsync("""
            public int M(int ix) { int r = 0; if (ix >= 0x413921fc) { int e0 = (ix >> 20) - 1100; int jv = (e0 - 3) / 24; if (jv < 0) { jv = 0; } r = jv; } return r; }
            """).ConfigureAwait(true));
    }
}
