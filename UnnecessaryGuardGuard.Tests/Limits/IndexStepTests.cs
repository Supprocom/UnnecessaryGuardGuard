using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A 1 added to or taken from a value that varies is the step between a count and an index: UGG7001 is an Info there (PR-3, MB-6).</summary>
    public sealed class IndexStepTests
    {
        private static async Task<(int Warnings, int Infos)> CountAsync(string members)
        {
            var diagnostics = (await RunAsync(members).ConfigureAwait(true)).Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).ToList();
            return (diagnostics.Count(d => d.Severity == DiagnosticSeverity.Warning), diagnostics.Count(d => d.Severity == DiagnosticSeverity.Info));
        }

        [Theory]
        [InlineData("public byte[] M(int lag) => new byte[lag + 1];")]
        [InlineData("public byte[] M(int lag) => new byte[1 + lag];")]
        [InlineData("public byte[] M(int bins) => new byte[bins - 1];")]
        [InlineData("public byte[] M(int lag) => new byte[lag + (2 - 1)];")]
        [InlineData("public byte[] M(int min, int max) => new byte[max - min + 1];")]
        public async Task AOneNextToAValueThatVariesIsAnInfoAsync(string members) =>
            Assert.Equal((0, 1), await CountAsync(members).ConfigureAwait(true));

        [Theory]
        [InlineData("public byte[] M(int lag) => new byte[lag + 2];")]
        [InlineData("public byte[] M(int lag) => new byte[lag * 1];")]
        [InlineData("public byte[] M(int lag) => new byte[1 - lag];")]
        [InlineData("public byte[] M() => new byte[1];")]
        public async Task AnotherNumberAFactorOrABoundThatIsOneStaysAWarningAsync(string members) =>
            Assert.Equal((1, 0), await CountAsync(members).ConfigureAwait(true));
    }
}
