using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A constant that only multiplies or divides a value that varies is its coefficient, not the bound it later meets (OSN-1).</summary>
    public sealed class CoefficientConstantTests
    {
        private static async Task<int> WarningsAsync(string members) =>
            (await RunAsync(members).ConfigureAwait(true))
                .Count(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);

        [Theory]
        [InlineData("private const double Scale = 0.2; public int M(double x, int parts) => Math.Min((int)(x * Scale * parts), parts);")]
        [InlineData("private const double Scale = 0.2; public int M(double x, int parts) { var scaled = x + (x * Scale); return Math.Min((int)scaled, parts); }")]
        [InlineData("private const uint Mix = 0xD256D193u; private static void Round(ref uint b, uint word) { ulong product = (ulong)word * Mix; b = unchecked((uint)product); } public uint M(uint word) { uint b = word; Round(ref b, word); return b; }")]
        [InlineData("private const double Scale = 0.2; public bool M(double x) => x * Scale > double.Epsilon;")]
        [InlineData("private const double Scale = 0.2; public bool M(double x, double other) { var scaled = x + (x * Scale); return scaled < other; }")]
        [InlineData("private const double Scale = 0.2; private static double Part(double x) => x * Scale; public double M(double x, double low, double high) => Math.Clamp(Part(x), low, high);")]
        public async Task ACoefficientOfWhatIsBoundedIsNoSiteAsync(string members) =>
            Assert.Equal(0, await WarningsAsync(members).ConfigureAwait(true));

        // A known limit of the rule: nothing in the code tells which argument of Math.Min is the value and which the limit, and the
        // same literal written there is no finding.
        [Fact]
        public async Task AFactorInAnArgumentOfMinIsNotReportedAsync() =>
            Assert.Equal(0, await WarningsAsync("private const int Factor = 256; public int M(int count, int perPage) => Math.Min(count, perPage * Factor);").ConfigureAwait(true));

        [Theory]
        [InlineData("private const int Cap = 64; public int M(int x) => Math.Min(x, Cap);")]
        [InlineData("private const int Factor = 256; public bool M(int count, int blocks) => count < blocks * Factor;")]
        [InlineData("private const int Factor = 256; public int M(int blocks) { var limit = blocks * Factor; var n = 0; for (var i = 0; i < limit; i++) { n++; } return n; }")]
        [InlineData("private const int Factor = 256; public bool M(int count, int perPage) { var limit = perPage * Factor; if (count > limit) { return true; } return false; }")]
        [InlineData("private const int Factor = 256; public byte[] M(int blocks) => new byte[blocks * Factor];")]
        [InlineData("private const int Factor = 256; public int M(int x, int low, int blocks) => Math.Clamp(x, low, blocks * Factor);")]
        [InlineData("private const int Cap = 64; public byte[] M(int x, int y) { var scaled = x * Cap; return scaled > y ? new byte[Cap] : Array.Empty<byte>(); }")]
        public async Task TheBoundItselfAFactorOfTheLimitAndAUseBothWaysStayAWarningAsync(string members) =>
            Assert.Equal(1, await WarningsAsync(members).ConfigureAwait(true));
    }
}
