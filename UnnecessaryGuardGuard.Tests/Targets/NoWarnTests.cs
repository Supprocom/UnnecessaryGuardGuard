using System;
using Microsoft.Build.Evaluation;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>UGG9002, UGG9004 and UGG9005 are defaults a developer can turn off, each alone, by naming it in NoWarn (owner 13 Dec 12:33Z). Defaults stay when nothing is set; locked mode keeps its floors.</summary>
    public sealed class NoWarnTests
    {
        private const string Locked = "UnnecessaryGuardGuardNarrowingLocked";

        private const string AnalyzerPath = "/packages/ugg/analyzers/dotnet/cs/UnnecessaryGuardGuard.dll";

        public NoWarnTests() => MsBuildRegistration.EnsureRegistered();

        private static ProjectCollection Collection => ProjectCollection.GlobalProjectCollection;

        private static InMemoryProject Analyzed(string name) =>
            new InMemoryProject(Collection, name).Item("Analyzer", AnalyzerPath).Item("Compile", "A.cs").ImportTargets();

        /// <summary>A project that, with no setting, raises exactly the given ID.</summary>
        private static BuildOutcome Raise(string id, Func<InMemoryProject, InMemoryProject> configure)
        {
            switch (id)
            {
                case "UGG9002":
                    return Build(configure(Analyzed("Off9002").Property("RunAnalyzers", "false")));
                case "UGG9005":
                    return Build(configure(Analyzed("Off9005").Property("IsTestProject", "true").Property("IsPackable", "true")));
                case "UGG9004":
                    using (var folder = new ReferencedProjectFolder())
                    {
                        var test = folder.Write("TestOne", "true", importTargets: true);
                        return Build(configure(Analyzed("Off9004").Item("ProjectReference", test)));
                    }

                default:
                    throw new ArgumentOutOfRangeException(nameof(id), id, null);
            }
        }

        private static BuildOutcome Build(InMemoryProject project) => project.Build(Collection, "CoreCompile");

        [Theory]
        [InlineData("UGG9002")]
        [InlineData("UGG9004")]
        [InlineData("UGG9005")]
        public void EachIdIsRaisedWhenNothingIsSet(string id)
        {
            var outcome = Raise(id, p => p);

            Assert.True(outcome.Success);
            Assert.Contains(outcome.WarningCodes, code => string.Equals(code, id, StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("UGG9002", "UGG9002")]
        [InlineData("UGG9004", "UGG9004")]
        [InlineData("UGG9005", "UGG9005")]
        public void NoWarnTurnsOffTheNamedIdAlone(string noWarn, string raised)
        {
            var outcome = Raise(raised, p => p.Property("NoWarn", "CS1591;" + noWarn));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void NoWarnForUgg9004SkipsTheCheckAndKeepsTheProjectReference()
        {
            using var folder = new ReferencedProjectFolder();
            var test = folder.Write("TestOne", "true", importTargets: true);

            var outcome = Build(Analyzed("Off9004Ref").Item("ProjectReference", test).Property("NoWarn", "UGG9004"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
            Assert.Single(outcome.Project.GetItems("ProjectReference"));
        }

        [Theory]
        [InlineData("UGG9002", "UGG9004")]
        [InlineData("UGG9002", "UGG9005")]
        [InlineData("UGG9004", "UGG9002")]
        [InlineData("UGG9004", "UGG9005")]
        [InlineData("UGG9005", "UGG9002")]
        [InlineData("UGG9005", "UGG9004")]
        public void NoWarnForOneIdLeavesTheOthersRaised(string noWarn, string raised)
        {
            var outcome = Raise(raised, p => p.Property("NoWarn", "CS1591;" + noWarn));

            Assert.True(outcome.Success);
            Assert.Contains(outcome.WarningCodes, code => string.Equals(code, raised, StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("UGG9002")]
        [InlineData("UGG9004")]
        [InlineData("UGG9005")]
        public void LockedModeKeepsTheFloorAgainstNoWarn(string id)
        {
            var outcome = Raise(id, p => p.Property(Locked, "true").Property("NoWarn", id));

            Assert.False(outcome.Success);
            Assert.Contains(outcome.ErrorCodes, code => string.Equals(code, id, StringComparison.Ordinal));
        }
    }
}
