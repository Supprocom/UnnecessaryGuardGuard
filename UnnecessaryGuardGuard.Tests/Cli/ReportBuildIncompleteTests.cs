using System;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>When a report's build counts as failed, so that its findings are incomplete: a non-UGG error line (coded or not), or a non-zero exit with no UGG error line.</summary>
    public sealed class ReportBuildIncompleteTests
    {
        private const string UggErrorLine = "/src/A.cs(3,9): error UGG7001: This refusal bound is the literal 1. [/src/A.csproj]";

        [Fact]
        public void ACodedCompilerErrorIsIncomplete()
        {
            Assert.NotNull(ReportCommand.IncompleteBuildLine(1, "/src/A.cs(3,9): error CS0029: Cannot convert type 'string' to 'int' [/src/A.csproj]"));
        }

        [Fact]
        public void AnUncodedErrorLineIsIncomplete()
        {
            Assert.NotNull(ReportCommand.IncompleteBuildLine(1, "/src/A.csproj : error : the custom task failed [/src/A.csproj]"));
        }

        [Fact]
        public void ANonZeroExitWithNoErrorLineIsIncomplete()
        {
            Assert.NotNull(ReportCommand.IncompleteBuildLine(137, "Build started\nCoreCompile\n"));
        }

        [Fact]
        public void ANonZeroExitWithOnlyUggErrorLinesIsComplete()
        {
            Assert.Null(ReportCommand.IncompleteBuildLine(1, UggErrorLine + "\n" + UggErrorLine.Replace("UGG7001", "UGGO3105", StringComparison.Ordinal)));
        }

        [Fact]
        public void AZeroExitIsComplete()
        {
            Assert.Null(ReportCommand.IncompleteBuildLine(0, "Build succeeded.\n    0 Error(s)\n"));
        }

        [Fact]
        public void AUggErrorLineDoesNotHideACodedCompilerError()
        {
            Assert.NotNull(ReportCommand.IncompleteBuildLine(1, UggErrorLine + "\n/src/B.cs(1,1): error CS1002: ; expected [/src/B.csproj]"));
        }
    }
}
