using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A call written with type arguments is a call like any other: what it passes counts where the callers are asked.</summary>
    public sealed class GenericCallNameTests
    {
        private const string Checked =
            "private static int Take<T>(T value) where T : class { if (value == null) throw new ArgumentNullException(nameof(value)); return 1; }\n";

        [Theory]
        [InlineData("public int M() => Take(\"x\") + Take<string>(null!);")]
        [InlineData("public int M() => C.Take(\"x\") + C.Take<string>(null!);")]
        [InlineData("public int M() => Take<string>(null!);")]
        public async Task ACallWithTypeArgumentsThatPassesNullKeepsTheCheckAsync(string caller)
        {
            var diagnostics = await GuardDiagnosticsAsync(Checked + caller).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, static d => d.Id.StartsWith("UGG1", StringComparison.Ordinal));
        }

        [Fact]
        public async Task TwinEveryCallPassesAValueSoTheCheckIsNeverTrueAsync()
        {
            var diagnostics = await GuardDiagnosticsAsync(Checked + "public int M() => Take(\"x\") + Take<string>(\"y\");").ConfigureAwait(true);
            Assert.Contains(diagnostics, static d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }
    }
}
