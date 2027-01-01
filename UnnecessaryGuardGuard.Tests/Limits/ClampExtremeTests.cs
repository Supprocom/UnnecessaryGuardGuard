using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>E4 (spec 20.3): a clamp side equal to the extreme of the clamp's own operand type is not a bound.</summary>
    public sealed class ClampExtremeTests
    {
        [Theory]
        [InlineData("public int A(int x) => Math.Min(x, int.MaxValue);")]
        [InlineData("public int A(int x) => Math.Max(x, int.MinValue);")]
        [InlineData("public long A(long x) => Math.Min(x, long.MaxValue);")]
        [InlineData("public long A(int x) => Math.Min(x, long.MaxValue);")]
        [InlineData("public byte A(byte x) => Math.Min(x, byte.MaxValue);")]
        [InlineData("public double A(double d) => Math.Min(d, double.PositiveInfinity);")]
        [InlineData("public double A(double d) => Math.Max(d, double.NegativeInfinity);")]
        [InlineData("public float A(float f) => Math.Min(f, float.PositiveInfinity);")]
        [InlineData("public int A(int x) => x > int.MaxValue ? int.MaxValue : x;")]
        [InlineData("public double A(double d) => Math.Clamp(d, double.NegativeInfinity, double.PositiveInfinity);")]
        public async Task AClampAtItsOwnExtremesChangesNothingAndIsNoLimitErrorAsync(string member)
        {
            string ids = await IdsAsync(member).ConfigureAwait(true);
            var diagnostics = await RunAsync(member).ConfigureAwait(true);
            var named = diagnostics.Where(d => d.Id is "UGG7001").ToArray();

            Assert.Contains("UGG1001", ids, StringComparison.Ordinal);
            Assert.DoesNotContain("UGG3104", ids, StringComparison.Ordinal);
            // The extreme is a value .NET gives a meaning: an Information, never more.
            Assert.NotEmpty(named);
            Assert.All(named, d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }

        [Theory]
        [InlineData("public double A(double d) => Math.Min(d, double.MaxValue);", "UGG3104 UGG7001")]
        [InlineData("public double A(double d) => Math.Max(d, -double.MaxValue);", "UGG3104 UGG7001")]
        [InlineData("public float A(float f) => Math.Min(f, float.MaxValue);", "UGG3104 UGG7001")]
        [InlineData("public double A(double d) => Math.Clamp(d, -double.MaxValue, double.MaxValue);", "UGG3104 UGG7001 UGG7001")]
        public async Task AFloatClampAtMaxValueStaysAGuardAndIsNeitherALimitNorRemovableAsync(string member, string expected)
        {
            string ids = await IdsAsync(member).ConfigureAwait(true);

            // Each UGG7001 is the Information on a value .NET gives a meaning.
            Assert.Equal(expected, ids);
        }

        [Theory]
        [InlineData("public long A(long x) => {|UGG3104:Math.Min(x, int.MaxValue)|};")]
        [InlineData("public double A(double d) => {|UGG3104:Math.Min(d, float.MaxValue)|};")]
        [InlineData("public long A(long x) => {|UGG3104:Math.Max(x, int.MinValue)|};")]
        public Task AnotherTypesExtremeIsNamedSourceAndKeepsItsClampGuardAsync(string member) => VerifyAsync(member);

        [Fact]
        public async Task EachSideOfAClampIsJudgedByItselfAsync()
        {
            const string member = "public int A(int x) => Math.Clamp(x, int.MinValue, 100);";
            string ids = await IdsAsync(member).ConfigureAwait(true);
            var diagnostics = await RunAsync(member).ConfigureAwait(true);

            // One UGG7001 is the limit error on the 100, the other the Information on int.MinValue.
            Assert.Equal("UGG1001 UGG3104 UGG7001 UGG7001", ids);
            Assert.Single(diagnostics, d => d.Id is "UGG7001" && d.Severity == DiagnosticSeverity.Info);
        }

        [Fact]
        public async Task AClampWithAnotherLiteralSideKeepsBothItsClampAndLimitErrorsAsync()
        {
            string ids = await IdsAsync("public int A(int x) => Math.Clamp(x, 0, 100);").ConfigureAwait(true);

            // The second UGG7001 is the Information on the 0, where indexes start.
            Assert.Equal("UGG3104 UGG7001 UGG7001", ids);
        }

        private static async Task<string> IdsAsync(string member)
        {
            var diagnostics = await RunAsync(member).ConfigureAwait(true);
            return string.Join(" ", diagnostics.Select(d => d.Id).Where(id => id is "UGG1001" or "UGG1002" or "UGG3104" or "UGG7001").OrderBy(id => id, StringComparer.Ordinal));
        }
    }
}
