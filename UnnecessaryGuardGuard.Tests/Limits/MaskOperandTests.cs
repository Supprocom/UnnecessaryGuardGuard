using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A mask whose result is only compared is an operand; one that is kept cuts the value and is a limit.</summary>
    public sealed class MaskOperandTests
    {
        [Theory]
        [InlineData("static bool M(int word, int count) => (word & 0xffff) < count;")]
        [InlineData("static bool M(int word, int count) => (word & 0xffff) >= count;")]
        [InlineData("static bool M(ulong bits, ulong limit) => (bits & 0x7ffffffffffffffful) > limit;")]
        [InlineData("static bool M(int word) => (word & 0xffff) is > 5;")]
        public async Task AMaskThatIsOnlyComparedIsNoLimitAsync(string method) =>
            Assert.False(await ReportedAsync(method).ConfigureAwait(true));

        [Fact]
        public async Task AMaskThatIsKeptIsALimitAsync() =>
            Assert.True(await ReportedAsync("static int M(int word, int count) { var low = word & 0xffff; return low + count; }").ConfigureAwait(true));

        private static async Task<bool> ReportedAsync(string method)
        {
            var diagnostics = await AnalyzerHarness.RunAsync("public static class C { public " + method + " }").ConfigureAwait(true);
            return diagnostics.Any(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);
        }
    }
}
