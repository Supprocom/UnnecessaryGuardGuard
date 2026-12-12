using System;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class TestCommandLineTests
    {
        [Theory]
        [InlineData("VsTest", "--filter", "FullyQualifiedName~Ns.Class.")]
        [InlineData("MicrosoftTestingPlatform", "--filter", "FullyQualifiedName~Ns.Class.")]
        [InlineData("MicrosoftTestingPlatformXunitV3", "--filter-query", "/*/Ns/Class")]
        public void ClassFilterPerPlatform(string platform, string option, string value)
        {
            TestAssert.SameStrings(TestCommandLine.ClassFilter(Enum.Parse<TestPlatform>(platform), "Ns.Class"), option, value);
        }

        [Theory]
        [InlineData("Ns.Class", "/*/Ns/Class")]
        [InlineData("A.B.Class", "/*/A.B/Class")]
        [InlineData("Ns.Outer+Inner", "/*/Ns/Outer+Inner")]
        [InlineData("A.B.Outer+Mid+Inner", "/*/A.B/Outer+Mid+Inner")]
        [InlineData("Global", "/*/*/Global")]
        public void XunitQuerySplitsNamespaceFromTheOutermostClass(string className, string expected)
        {
            Assert.Equal(expected, TestCommandLine.XunitQuery(className));
        }

        [Fact]
        public void VsTestPutsTheProjectFirstAndUsesTheTrxLogger()
        {
            var args = TestCommandLine.Build(TestPlatform.VsTest, "/p/T.csproj", "Ns.Class", "Release", "/r", "ugg.trx", switchOff: null);

            TestAssert.SameStrings(args, "test", "/p/T.csproj", "--no-build", "--configuration", "Release", "--filter", "FullyQualifiedName~Ns.Class.", "--logger", "trx;LogFileName=ugg.trx", "--results-directory", "/r");
        }

        [Fact]
        public void NoClassSelectsTheWholeProject()
        {
            var args = TestCommandLine.Build(TestPlatform.VsTest, "/p/T.csproj", null, "Release", "/r", "ugg.trx", switchOff: 3);

            TestAssert.SameStrings(args, "test", "/p/T.csproj", "--no-build", "--configuration", "Release", "--logger", "trx;LogFileName=ugg.trx", "--results-directory", "/r", "-e", "UGG_SWITCH_OFF=3");
        }

        [Fact]
        public void MicrosoftTestingPlatformUsesProjectOptionAndTrxReport()
        {
            var args = TestCommandLine.Build(TestPlatform.MicrosoftTestingPlatform, "/p/T.csproj", "Ns.Class", "Debug", "/r", "ugg.trx", switchOff: 7);

            TestAssert.SameStrings(args, "test", "--project", "/p/T.csproj", "--no-build", "--configuration", "Debug", "--filter", "FullyQualifiedName~Ns.Class.", "--report-trx", "--report-trx-filename", "ugg.trx", "--results-directory", "/r", "-e", "UGG_SWITCH_OFF=7");
        }

        [Fact]
        public void XunitV3UsesTheQueryAndItsOwnTrxReport()
        {
            var args = TestCommandLine.Build(TestPlatform.MicrosoftTestingPlatformXunitV3, "/p/T.csproj", "Ns.Outer+Inner", "Release", "/r", "ugg.trx", switchOff: 12);

            TestAssert.SameStrings(args, "test", "--project", "/p/T.csproj", "--no-build", "--configuration", "Release", "--filter-query", "/*/Ns/Outer+Inner", "--report-xunit-trx", "--report-xunit-trx-filename", "ugg.trx", "--results-directory", "/r", "-e", "UGG_SWITCH_OFF=12");
        }

        [Fact]
        public void WithNoSwitchTheEnvironmentIsNotSet()
        {
            var args = TestCommandLine.Build(TestPlatform.VsTest, "/p/T.csproj", "Ns.Class", "Release", "/r", "ugg.trx", switchOff: null);

            Assert.DoesNotContain("-e", args, StringComparer.Ordinal);
        }
    }
}
