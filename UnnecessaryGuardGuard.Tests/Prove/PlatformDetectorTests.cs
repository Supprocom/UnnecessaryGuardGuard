using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class PlatformDetectorTests
    {
        [Theory]
        [InlineData("""{ "sdk": { "version": "10.0.100" }, "test": { "runner": "Microsoft.Testing.Platform" } }""", true)]
        [InlineData("""{ "test": { "runner": "microsoft.testing.platform" } }""", true)]
        [InlineData("""{ "sdk": { "version": "10.0.100" } }""", false)]
        [InlineData("""{ "test": { "runner": "VSTest" } }""", false)]
        [InlineData("""{ "test": "x" }""", false)]
        public void GlobalJsonRunner(string json, bool expected)
        {
            Assert.Equal(expected, PlatformDetector.GlobalJsonUsesMicrosoftTestingPlatform(json));
        }

        [Fact]
        public void WithoutTheMtpRunnerEveryFrameworkRunsUnderVsTest()
        {
            Assert.Equal(TestPlatform.VsTest, PlatformDetector.Detect(TestAssert.Lines("xunit.v3", "Microsoft.NET.Test.Sdk"), false));
            Assert.Equal(TestPlatform.VsTest, PlatformDetector.Detect(TestAssert.Lines("NUnit"), false));
        }

        [Fact]
        public void MtpWithXunitV3UsesTheXunitPlatform()
        {
            Assert.Equal(TestPlatform.MicrosoftTestingPlatformXunitV3, PlatformDetector.Detect(TestAssert.Lines("xunit.v3", "xunit.runner.visualstudio"), true));
            Assert.Equal(TestPlatform.MicrosoftTestingPlatformXunitV3, PlatformDetector.Detect(TestAssert.Lines("xunit.v3.mtp-v2"), true));
        }

        [Fact]
        public void MtpWithOtherFrameworksUsesTheBridge()
        {
            Assert.Equal(TestPlatform.MicrosoftTestingPlatform, PlatformDetector.Detect(TestAssert.Lines("MSTest"), true));
            Assert.Equal(TestPlatform.MicrosoftTestingPlatform, PlatformDetector.Detect(TestAssert.Lines("NUnit", "Microsoft.Testing.Extensions.TrxReport"), true));
        }
    }
}
