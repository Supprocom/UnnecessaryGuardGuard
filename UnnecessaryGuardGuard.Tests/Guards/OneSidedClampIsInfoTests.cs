using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A one-sided data clamp (Math.Min or Math.Max of a value read from an object against a literal) has no range phrase, so there are no words for a Warning
    /// yet: the owner's text for UGG3104 one-sided is awaited (Overwatch 21 Dec, ruling-2026-12-21-clampb.md). It stays an Info as on dev, and the analyzer
    /// throws nothing: no clamp reaches WarningText without words for it.
    /// </summary>
    public sealed class OneSidedClampIsInfoTests
    {
        private const string Source = """
            using System;

            public sealed class Settings
            {
                public int GridsRemeasured { get; init; }
                public int Capacity { get; init; }
            }

            public static class Holder
            {
                public static int FloorOfAMember(Settings settings) => Math.Max(1, settings.GridsRemeasured);

                public static int CapOfAMember(Settings settings) => Math.Min(settings.Capacity, 6);
            }
            """;

        [Fact]
        public async Task AOneSidedMathMinAndMathMaxOfADataValueAreInfoAndTheAnalyzerThrowsNothingAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));

            // RunOnAsync fails the test when the analyzer threw (FailOnAnalyzerCrash).
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);

            var clamps = diagnostics.Where(d => string.Equals(d.Id, "UGG3104", StringComparison.Ordinal)).ToList();
            Assert.Equal(2, clamps.Count);
            Assert.All(clamps, clamp => Assert.Equal(DiagnosticSeverity.Info, clamp.Severity));
        }
    }
}
