using System;
using System.Globalization;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Summary
{
    /// <summary>The UGG0001 summary names the two properties to set for a project that references a test framework but is not skipped as a test project.</summary>
    public sealed class TestFrameworkSummaryTests
    {
        private const string Text =
            "not skipped as a test project: it references a test framework, but IsTestProject is not true or IsPackable is not false. "
            + "To skip it, set `<IsTestProject>true</IsTestProject>` and `<IsPackable>false</IsPackable>` in its project file.";

        private const string Source = "namespace N { public class C { public int M(int x) => x; } }\n";

        private static async Task<string> SummaryAsync(HarnessOptions options)
        {
            var all = await AnalyzerHarness.RunAsync(options, null, Source).ConfigureAwait(true);
            return Assert.Single(all, d => string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
        }

        [Theory]
        [InlineData("xunit.v3")]
        [InlineData("xunit")]
        [InlineData("NUnit")]
        [InlineData("MSTest.TestFramework")]
        [InlineData("Microsoft.NET.Test.Sdk")]
        [InlineData("Microsoft.Testing.Platform")]
        public async Task AProjectThatReferencesATestFrameworkWithoutBeingSkippedGetsTheTextAsync(string package)
        {
            var summary = await SummaryAsync(new HarnessOptions { PackageReferences = "Newtonsoft.Json;" + package }).ConfigureAwait(true);

            Assert.EndsWith(" " + Text, summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ATestProjectThatIsMarkedButPackableGetsTheTextAsync()
        {
            var summary = await SummaryAsync(new HarnessOptions { PackageReferences = "xunit.v3", IsTestProject = true, IsPackable = true }).ConfigureAwait(true);

            Assert.Contains(Text, summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ATestProjectThatIsSkippedGetsNoTextAsync()
        {
            var summary = await SummaryAsync(new HarnessOptions { PackageReferences = "xunit.v3", IsTestProject = true, IsPackable = false }).ConfigureAwait(true);

            Assert.Equal("UnnecessaryGuardGuard: skipped as a test project.", summary);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Newtonsoft.Json;Serilog")]
        [InlineData("Contoso.Xunit.Helpers")]
        public async Task AProjectWithNoTestFrameworkGetsNoTextAsync(string packages)
        {
            var summary = await SummaryAsync(new HarnessOptions { PackageReferences = packages }).ConfigureAwait(true);

            Assert.DoesNotContain("not skipped as a test project", summary, StringComparison.Ordinal);
            Assert.Contains("generated files not analyzed: 0; limits: ", summary, StringComparison.Ordinal);
            Assert.EndsWith("snippet-length 60 (default), hardcoded-value-depth 8 (default), throw-helper-depth 3 (default), helper-body-depth 2 (default).", summary, StringComparison.Ordinal);
        }

        [Fact]
        public void ThePackageIdsAreMatchedByPrefixAndCase()
        {
            Assert.True(UnnecessaryGuardGuard.Analysis.TestFrameworkPackages.IsTestFramework("XUnit.Core"));
            Assert.False(UnnecessaryGuardGuard.Analysis.TestFrameworkPackages.IsTestFramework("Newtonsoft.Json"));
        }
    }
}
