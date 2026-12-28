using System;
using System.Globalization;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Summary
{
    /// <summary>
    /// Test-project mode rests on the SDK's IsTestProject and IsPackable only (no package-id list); the summary has no hint about test
    /// framework packages.
    /// </summary>
    public sealed class TestFrameworkSummaryTests
    {
        private const string Source = "namespace N { public class C { public int M(int x) => x; } }\n";

        private static async Task<string> SummaryAsync(HarnessOptions options)
        {
            var all = await AnalyzerHarness.RunAsync(options, null, Source).ConfigureAwait(true);
            return Assert.Single(all, d => string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task ATestProjectGetsItsOwnSummaryAsync()
        {
            var summary = await SummaryAsync(new HarnessOptions { IsTestProject = true, IsPackable = false }).ConfigureAwait(true);

            Assert.Equal("UnnecessaryGuardGuard: test project, checked only for silent skips and swallowed exceptions: skip 0, swallow 0; overrides: none.", summary);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task AProjectThatIsNotSkippedGetsTheSummaryWithoutAnyTestFrameworkHintAsync(bool isTestProject, bool isPackable)
        {
            var summary = await SummaryAsync(new HarnessOptions { IsTestProject = isTestProject, IsPackable = isPackable }).ConfigureAwait(true);

            Assert.DoesNotContain("test project, checked only for", summary, StringComparison.Ordinal);
            Assert.Contains("generated files not analyzed: 0; limits: ", summary, StringComparison.Ordinal);
            Assert.EndsWith("snippet-length 60 (default), hardcoded-value-depth 8 (default), throw-helper-depth 3 (default), solve-entries-per-body 16 (default).", summary, StringComparison.Ordinal);
        }
    }
}
