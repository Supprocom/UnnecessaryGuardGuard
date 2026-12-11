using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>The build of the proof copy switches analyzers and warnings-as-errors off and stands in for the analyzer check target.</summary>
    public sealed class ProveCopyBuildTests
    {
        private static readonly string[] Expected =
        {
            "build",
            "/copy/App.slnx",
            "--configuration",
            "Release",
            "--disable-build-servers",
            "-nodeReuse:false",
            "-p:TreatWarningsAsErrors=false",
            "-p:WarningsAsErrors=",
            "-p:RunAnalyzers=false",
            "-p:CustomAfterMicrosoftCommonTargets=/copy/ugg-prove.targets",
        };

        [Fact]
        public void TheCopyBuildSwitchesAnalyzersAndWarningsAsErrorsOffAndStubsTheAnalyzerCheck()
        {
            var arguments = ProveCommand.CopyBuildArguments("/copy/App.slnx", "Release", "/copy/ugg-prove.targets");

            Assert.Equal(Expected, arguments);
        }
    }
}
