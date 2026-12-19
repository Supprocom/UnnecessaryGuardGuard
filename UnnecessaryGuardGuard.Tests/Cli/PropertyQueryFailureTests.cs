using System;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>A failed <c>dotnet msbuild -getProperty</c> query is not an empty answer: it names the project and the properties and stops the command (exit 1).</summary>
    public sealed class PropertyQueryFailureTests
    {
        [Fact]
        public void AFailedQueryThrowsWithTheProjectThePropertiesAndTheErrorLines()
        {
            var problem = Assert.Throws<WorkspaceIncompleteException>(() =>
                WorkspaceReport.PropertiesOfQuery("/src/App.csproj", 1, "MSBUILD : error MSB1009: Project file does not exist.\nignored line\n"));

            Assert.Contains("/src/App.csproj", problem.Failures[0], StringComparison.Ordinal);
            Assert.Contains("IsTestProject", problem.Failures[0], StringComparison.Ordinal);
            Assert.EndsWith("the listing is incomplete. [draft text]", problem.Failures[0], StringComparison.Ordinal);
            Assert.Contains("error MSB1009", problem.Failures[1], StringComparison.Ordinal);
        }

        [Fact]
        public void ASuccessfulQueryIsParsed()
        {
            var properties = WorkspaceReport.PropertiesOfQuery("/src/App.csproj", 0, "{\n  \"Properties\": {\n    \"IsTestProject\": \"true\"\n  }\n}\n");
            Assert.Equal("true", properties["IsTestProject"]);
        }
    }
}
