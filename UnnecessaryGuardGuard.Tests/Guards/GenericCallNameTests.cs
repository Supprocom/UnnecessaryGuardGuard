using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A call written with type arguments is a call like any other: what it passes counts where the callers are asked.</summary>
    public sealed class GenericCallNameTests
    {
        private const string Checked =
            "private static int Take<T>(T value) where T : class { if (value == null) throw new ArgumentNullException(nameof(value)); return 1; }\n";

        // Every diagnostic: a check that is never true is no narrowing, so a list of the narrowings alone would never hold it.
        private static Task<ImmutableArray<Diagnostic>> AllDiagnosticsAsync(string members) =>
            AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members));

        [Theory]
        [InlineData("public int M() => Take(\"x\") + Take<string>(null!);")]
        [InlineData("public int M() => C.Take(\"x\") + C.Take<string>(null!);")]
        public async Task ACallWithTypeArgumentsThatPassesNullKeepsTheCheckAsync(string caller)
        {
            var diagnostics = await AllDiagnosticsAsync(Checked + caller).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, static d => d.Id.StartsWith("UGG1", StringComparison.Ordinal));
        }

        // The only call passes null: the check always throws, and it is found through the same name.
        [Fact]
        public async Task ACallWithTypeArgumentsThatIsTheOnlyOneAndPassesNullMakesTheCheckAlwaysTrueAsync()
        {
            var diagnostics = await AllDiagnosticsAsync(Checked + "public int M() => Take<string>(null!);").ConfigureAwait(true);
            Assert.Equal("UGG1005", Assert.Single(diagnostics, static d => d.Id.StartsWith("UGG1", StringComparison.Ordinal)).Id);
        }

        [Fact]
        public async Task TwinEveryCallPassesAValueSoTheCheckIsNeverTrueAsync()
        {
            var diagnostics = await AllDiagnosticsAsync(Checked + "public int M() => Take(\"x\") + Take<string>(\"y\");").ConfigureAwait(true);
            Assert.Contains(diagnostics, static d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }
    }
}
