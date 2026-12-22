using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.Build.Evaluation;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>
    /// The owner's off switch (13 Dec 12:37:59Z): ONE property turns UGG off entirely, with no error, and UGG9002, UGG9004 and UGG9005 are
    /// defaults a developer can turn off. Defaults stay as they are when nothing is set; the opt-in locked mode keeps its floors.
    /// The property name is a DRAFT until the owner approves it.
    /// </summary>
    public sealed class OffSwitchTests
    {
        private const string Switch = "UnnecessaryGuardGuardDisabled";

        private const string Locked = "UnnecessaryGuardGuardNarrowingLocked";

        private const string AnalyzerPath = "/packages/ugg/analyzers/dotnet/cs/UnnecessaryGuardGuard.dll";

        public OffSwitchTests() => MsBuildRegistration.EnsureRegistered();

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

            Assert.False(outcome.Success);
            Assert.Contains(id, outcome.ErrorCodes);
        }

        [Theory]
        [InlineData("UGG9002")]
        [InlineData("UGG9004")]
        [InlineData("UGG9005")]
        public void TheSwitchTurnsEachIdOffWithoutAnError(string id)
        {
            var outcome = Raise(id, p => p.Property(Switch, "true"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
        }

        [Theory]
        [InlineData("RunAnalyzers", "false")]
        [InlineData("RunAnalyzersDuringBuild", "false")]
        public void TheSwitchSilencesAllWaysOfSwitchingAnalyzersOff(string name, string value)
        {
            var outcome = Build(Analyzed("Off9002Ways").Property(name, value).Property(Switch, "true"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
        }

        [Fact]
        public void TheSwitchSilencesAMissingAnalyzer()
        {
            var project = new InMemoryProject(Collection, "OffNoAnalyzer").Item("Compile", "A.cs").Property(Switch, "true").ImportTargets();

            var outcome = Build(project);

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
        }

        [Theory]
        [InlineData("false")]
        [InlineData("")]
        public void TheSwitchSetToFalseOrEmptyChangesNothing(string value)
        {
            foreach (var id in new[] { "UGG9002", "UGG9004", "UGG9005" })
            {
                var outcome = Raise(id, p => p.Property(Switch, value));

                Assert.False(outcome.Success);
                Assert.Contains(id, outcome.ErrorCodes);
            }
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

            Assert.False(outcome.Success);
            Assert.Contains(raised, outcome.ErrorCodes);
        }

        [Theory]
        [InlineData("UGG9002")]
        [InlineData("UGG9004")]
        [InlineData("UGG9005")]
        public void LockedModeKeepsTheFloorAgainstNoWarn(string id)
        {
            var outcome = Raise(id, p => p.Property(Locked, "true").Property("NoWarn", id));

            Assert.False(outcome.Success);
            Assert.Contains(id, outcome.ErrorCodes);
        }

        [Fact]
        public void TheSwitchIsCompilerVisibleSoTheAnalyzerCanReadIt()
        {
            var outcome = Build(Analyzed("Visible"));

            var properties = outcome.Project.GetItems("CompilerVisibleProperty").Select(i => i.EvaluatedInclude).ToList();
            Assert.Contains(Switch, properties, StringComparer.Ordinal);
        }

        private const string FindingSource = "using System;\npublic sealed class Order { }\npublic static class C\n{\n    public static void Go() => Submit(new Order());\n\n    private static void Submit(Order order)\n    {\n        if (order is null)\n        {\n            throw new ArgumentNullException(nameof(order));\n        }\n    }\n\n    public static decimal Fee(decimal? rate)\n    {\n        return rate ?? 0m;\n    }\n\n    public static decimal Fee2(decimal? rate)\n    {\n        // UGG override: UGG3103\n        // Why: a draft reason.\n        return rate ?? 0m;\n    }\n}\n";

        private static async Task<ImmutableArray<Diagnostic>> RunBothAsync(HarnessOptions options)
        {
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer());
            return await AnalyzerHarness.RunAsync(options, analyzers, FindingSource).ConfigureAwait(false);
        }

        [Fact]
        public async Task WithoutTheSwitchTheAnalyzersReportFindingsAsync()
        {
            var found = await RunBothAsync(HarnessOptions.Default).ConfigureAwait(false);

            Assert.Contains(found, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
            Assert.Contains(found, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Contains(found, d => d.Id.StartsWith("UGGO", StringComparison.Ordinal));
            Assert.Contains(found, d => string.Equals(d.Id, "UGG0001", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task WithTheSwitchTheAnalyzersReportNothingAtAllAsync(bool locked)
        {
            var options = HarnessOptions.Default with { NarrowingLocked = locked, AnalyzerConfig = "build_property." + Switch + " = true" };

            var found = await RunBothAsync(options).ConfigureAwait(false);

            Assert.Empty(found.Select(d => d.Id + " " + d.Severity).ToArray());
        }

        [Fact]
        public async Task TheSwitchSetToFalseChangesNothingAsync()
        {
            var baseline = await RunBothAsync(HarnessOptions.Default).ConfigureAwait(false);

            var found = await RunBothAsync(HarnessOptions.Default with { AnalyzerConfig = "build_property." + Switch + " = false" }).ConfigureAwait(false);

            Assert.Equal(
                baseline.Select(d => d.Id + " " + d.Severity + " " + d.Location.SourceSpan).OrderBy(s => s, StringComparer.Ordinal).ToArray(),
                found.Select(d => d.Id + " " + d.Severity + " " + d.Location.SourceSpan).OrderBy(s => s, StringComparer.Ordinal).ToArray());
        }
    }
}
