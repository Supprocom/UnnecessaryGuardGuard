using System;
using System.Linq;
using Microsoft.Build.Evaluation;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>The package's targets file, evaluated and run through the MSBuild API from in-memory projects.</summary>
    public sealed class TargetsTests
    {
        public TargetsTests() => MsBuildRegistration.EnsureRegistered();

        private const string AnalyzerPath = "/packages/ugg/analyzers/dotnet/cs/UnnecessaryGuardGuard.dll";

        // The MSBuild task finds a referenced project in the global collection's cache, so the in-memory projects live there.
        private static readonly string[] ExpectedUgg9004 = { "UGG9004", "UGG9004" };

        private static ProjectCollection Collection => ProjectCollection.GlobalProjectCollection;

        private static InMemoryProject Analyzed(string name = "App") =>
            new InMemoryProject(Collection, name)
                .Item("Analyzer", AnalyzerPath)
                .Item("Compile", "A.cs")
                .ImportTargets();

        private static BuildOutcome Compile(InMemoryProject project) => project.Build(Collection, "CoreCompile");

        // Every <Error> in the file hangs on its ID's error switch, and its <Warning> twin, the same condition with the switch reversed,
        // is on where the error is off.
        [Fact]
        public void EveryErrorInTheTargetsHangsOnItsSwitchAndIsAWarningOtherwise()
        {
            var file = System.Xml.Linq.XDocument.Load(System.IO.Path.Combine(AppContext.BaseDirectory, "Targets", "UnnecessaryGuardGuard.targets"));
            var errors = file.Descendants("Error").ToList();
            var warnings = file.Descendants("Warning").ToList();

            Assert.NotEmpty(errors);
            Assert.All(errors, error =>
            {
                var condition = (string?)error.Attribute("Condition") ?? string.Empty;
                var code = (string?)error.Attribute("Code") ?? string.Empty;
                var on = string.Concat("'$(_UnnecessaryGuardGuardError", code.AsSpan(3), ")' == 'true' and ");
                var off = string.Concat("'$(_UnnecessaryGuardGuardError", code.AsSpan(3), ")' != 'true' and ");
                Assert.StartsWith(on, condition, StringComparison.Ordinal);
                Assert.DoesNotContain(" or ", condition, StringComparison.OrdinalIgnoreCase);
                Assert.Single(warnings, warning =>
                    string.Equals((string?)warning.Attribute("Code"), (string?)error.Attribute("Code"), StringComparison.Ordinal)
                    && string.Equals((string?)warning.Attribute("Condition"), string.Concat(off, condition.AsSpan(on.Length)), StringComparison.Ordinal));
            });
        }

        // Locked, TreatWarningsAsErrors, WarningsAsErrors, WarningsNotAsErrors ({0} is the ID, {1} the ID in lower case), and whether the check is an error.
        private static readonly (string Locked, string Treat, string AsErrors, string NotAsErrors, bool Error)[] SwitchRows =
        {
            ("", "", "", "", false),
            ("", "false", "", "", false),
            ("true", "", "", "", true),
            ("", "true", "", "", true),
            ("", "TRUE", "", "", true),
            ("", "", "{0}", "", true),
            ("", "", "CS1591, {1} ,CS0168", "", true),
            ("", "", "CS1591;\n\t {0} ;\r\n", "", true),
            ("", "", "{0}0;X{0};UGG900", "", false),
            ("", "true", "", "{0}", false),
            ("", "true", "", "CS1591, {1}", false),
            ("", "true", "", "{0}0", true),
            ("", "", "{0}", "{0}", false),
            ("true", "true", "", "{0}", true),
        };

        public static TheoryData<string, int> Switches()
        {
            var data = new TheoryData<string, int>();
            foreach (var id in new[] { "UGG9002", "UGG9004", "UGG9005" })
            {
                for (var row = 0; row < SwitchRows.Length; row++)
                {
                    data.Add(id, row);
                }
            }

            return data;
        }

        [Theory]
        [MemberData(nameof(Switches))]
        public void ABuildCheckIsAnErrorWhenLockedOrRaisedAndAWarningOtherwise(string id, int row)
        {
            var (locked, treat, asErrors, notAsErrors, error) = SwitchRows[row];
            string Named(string list) => list.Replace("{0}", id, StringComparison.Ordinal).Replace("{1}", id.Replace("UGG", "ugg", StringComparison.Ordinal), StringComparison.Ordinal);
            using var folder = new ReferencedProjectFolder();
            var app = Analyzed("Switch")
                .Property("UnnecessaryGuardGuardNarrowingLocked", locked)
                .Property("TreatWarningsAsErrors", treat)
                .Property("WarningsAsErrors", Named(asErrors))
                .Property("WarningsNotAsErrors", Named(notAsErrors));
            switch (id)
            {
                case "UGG9002":
                    app.Property("RunAnalyzers", "false");
                    break;
                case "UGG9004":
                    app.Item("ProjectReference", folder.Write("Tested", "true", importTargets: true));
                    break;
                default:
                    app.Property("IsTestProject", "true").Property("IsPackable", "true");
                    break;
            }

            var outcome = Compile(app);

            Assert.Equal(error ? new[] { id } : Array.Empty<string>(), outcome.ErrorCodes);
            Assert.Equal(error ? Array.Empty<string>() : new[] { id }, outcome.WarningCodes);
            Assert.Equal(!error, outcome.Success);
        }

        [Fact]
        public void AnalyzedProjectBuildsWithoutErrors()
        {
            var outcome = Compile(Analyzed());

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void TargetsVersionIsSetAndTheInputsAreCompilerVisible()
        {
            var outcome = Compile(Analyzed());

            Assert.Equal(typeof(UggAnalyzer).Assembly.GetName().Version!.ToString(3), outcome.Project.GetPropertyValue("UnnecessaryGuardGuardTargets"));
            var properties = outcome.Project.GetItems("CompilerVisibleProperty").Select(i => i.EvaluatedInclude).ToList();
            foreach (var name in new[] { "UnnecessaryGuardGuardTargets", "IsPackable", "IsTestProject", "UnnecessaryGuardGuardProjectReferences", "UnnecessaryGuardGuardNarrowingLocked", "TreatWarningsAsErrors", "WarningsAsErrors", "WarningsNotAsErrors" })
            {
                Assert.Contains(name, properties, StringComparer.Ordinal);
            }

            var metadata = Assert.Single(outcome.Project.GetItems("CompilerVisibleItemMetadata"));
            Assert.Equal("Compile", metadata.EvaluatedInclude);
            Assert.Equal("UnnecessaryGuardGuardSource", metadata.GetMetadataValue("MetadataName"));
        }

        [Fact]
        public void EveryCompileItemIsMarkedBeforeTheEditorConfigIsGenerated()
        {
            var project = Analyzed().Item("Compile", "B.cs").Item("Compile", "Sub/C.cs");

            var outcome = Compile(project);

            // SeenCompile is copied by the stub of GenerateMSBuildEditorConfigFileCore, so the mark was there by then.
            var seen = outcome.Project.GetItems("SeenCompile").ToList();
            Assert.Equal(3, seen.Count);
            Assert.All(seen, item => Assert.Equal("true", item.GetMetadataValue("UnnecessaryGuardGuardSource")));
        }

        [Fact]
        public void OnlyProjectReferencesAreListedByAssemblyName()
        {
            var project = Analyzed()
                .Reference("/repo/Lib/bin/Core.Lib.dll", "ProjectReference")
                .Reference("/repo/Other/bin/Other.dll", "ProjectReference")
                .Reference("/nuget/Some.Package.dll", "ResolvePackageAssets")
                .Reference("/sdk/System.Runtime.dll", null);

            var outcome = Compile(project);

            Assert.Equal("Core.Lib;Other", outcome.Project.GetPropertyValue("SeenProjectReferences"));
        }

        [Fact]
        public void NoProjectReferencesGiveAnEmptyList()
        {
            var outcome = Compile(Analyzed().Reference("/nuget/Some.Package.dll", "ResolvePackageAssets"));

            Assert.Equal(string.Empty, outcome.Project.GetPropertyValue("SeenProjectReferences"));
        }

        [Fact]
        public void AnalyzedMarkerIsAnAssemblyMetadataItemWithTheTargetsVersion()
        {
            var outcome = Compile(Analyzed());

            var marker = Assert.Single(outcome.Project.GetItems("AssemblyMetadata"));
            Assert.Equal("UnnecessaryGuardGuard.Analyzed", marker.EvaluatedInclude);
            Assert.Equal(typeof(UggAnalyzer).Assembly.GetName().Version!.ToString(3), marker.GetMetadataValue("Value"));
        }

        [Fact]
        public void RunAnalyzersFalseRaisesUgg9002()
        {
            var outcome = Compile(Analyzed().Property("RunAnalyzers", "false"));

            Assert.True(outcome.Success);
            var error = Assert.Single(outcome.Warnings);
            Assert.Equal("UGG9002", error.Code);
            Assert.Equal("analyzers are switched off (RunAnalyzers=false); UnnecessaryGuardGuard can't run. Switch analyzers back on.", error.Message);
        }

        [Fact]
        public void RunAnalyzersDuringBuildFalseRaisesUgg9002WhenRunAnalyzersIsEmpty()
        {
            var outcome = Compile(Analyzed().Property("RunAnalyzersDuringBuild", "false"));

            Assert.True(outcome.Success);
            var error = Assert.Single(outcome.Warnings);
            Assert.Equal("UGG9002", error.Code);
            Assert.Equal("analyzers are switched off for builds (RunAnalyzersDuringBuild=false); UnnecessaryGuardGuard can't run. Switch analyzers back on.", error.Message);
        }

        [Fact]
        public void RunAnalyzersTrueOverridesRunAnalyzersDuringBuildFalse()
        {
            var outcome = Compile(Analyzed().Property("RunAnalyzers", "true").Property("RunAnalyzersDuringBuild", "false"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void MissingAnalyzerRaisesUgg9002()
        {
            var project = new InMemoryProject(Collection, "NoAnalyzer")
                .Item("Compile", "A.cs")
                .Item("Analyzer", "/packages/other/Other.Analyzer.dll")
                .Item("Analyzer", "/packages/ugg/analyzers/UnnecessaryGuardGuard.Cli.dll")
                .ImportTargets();

            var outcome = Compile(project);

            Assert.True(outcome.Success);
            var error = Assert.Single(outcome.Warnings);
            Assert.Equal("UGG9002", error.Code);
            Assert.Contains("UnnecessaryGuardGuard.dll", error.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("RunAnalyzers", "false")]
        [InlineData("RunAnalyzersDuringBuild", "false")]
        public void ImplicitlyTriggeredBuildIsExemptFromUgg9002(string name, string value)
        {
            var outcome = Compile(Analyzed().Property(name, value).Property("IsImplicitlyTriggeredBuild", "true"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void ImplicitlyTriggeredBuildIsExemptWhenTheAnalyzerIsMissing()
        {
            var project = new InMemoryProject(Collection, "ImplicitNoAnalyzer")
                .Item("Compile", "A.cs")
                .Property("IsImplicitlyTriggeredBuild", "true")
                .ImportTargets();

            var outcome = Compile(project);

            Assert.True(outcome.Success);
        }

        [Theory]
        [InlineData("RunAnalyzers", "false")]
        [InlineData("RunAnalyzersDuringBuild", "false")]
        public void DesignTimeBuildIsExemptFromUgg9002(string name, string value)
        {
            var outcome = Compile(Analyzed().Property(name, value).Property("DesignTimeBuild", "true"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void DesignTimeBuildIsExemptWhenTheAnalyzerIsMissing()
        {
            var project = new InMemoryProject(Collection, "DesignTimeNoAnalyzer")
                .Item("Compile", "A.cs")
                .Property("DesignTimeBuild", "true")
                .ImportTargets();

            var outcome = Compile(project);

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void TestProjectThatIsPackableRaisesUgg9005()
        {
            var outcome = Compile(Analyzed().Property("IsTestProject", "true").Property("IsPackable", "true"));

            Assert.True(outcome.Success);
            var error = Assert.Single(outcome.Warnings);
            Assert.Equal("UGG9005", error.Code);
            Assert.Equal("this project has IsTestProject=true and IsPackable=true; a packable project is not a test project. Remove the IsTestProject setting or set IsPackable to false.", error.Message);
        }

        [Theory]
        [InlineData("true", "false")]
        [InlineData("false", "true")]
        [InlineData("false", "false")]
        [InlineData("", "true")]
        public void Ugg9005NeedsBothSettings(string isTestProject, string isPackable)
        {
            var project = Analyzed().Property("IsPackable", isPackable);
            if (isTestProject.Length > 0)
            {
                project.Property("IsTestProject", isTestProject);
            }

            var outcome = Compile(project);

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void TestProjectStateTargetReturnsTheProjectsIsTestProject()
        {
            var project = Analyzed("Callee").Property("IsTestProject", "true");

            var outcome = project.Build(Collection, "UnnecessaryGuardGuardGetTestProjectState");

            Assert.True(outcome.Success);
            var state = Assert.Single(outcome.Project.GetItems("UnnecessaryGuardGuardTestProjectState"));
            Assert.Equal(project.Path, state.EvaluatedInclude);
            Assert.Equal("true", state.GetMetadataValue("IsTestProject"));
        }

        [Fact]
        public void ReferencingATestProjectRaisesUgg9004ForEachOne()
        {
            using var folder = new ReferencedProjectFolder();
            var firstTest = folder.Write("TestOne", "true", importTargets: true);
            var production = folder.Write("Production", null, importTargets: true);
            var notTest = folder.Write("NotTest", "false", importTargets: true);
            var secondTest = folder.Write("TestTwo", "true", importTargets: true);
            var app = Analyzed("Referencing")
                .Item("ProjectReference", firstTest)
                .Item("ProjectReference", production)
                .Item("ProjectReference", notTest)
                .Item("ProjectReference", secondTest);

            var outcome = Compile(app);

            Assert.True(outcome.Success);
            Assert.Equal(ExpectedUgg9004, outcome.WarningCodes);
            Assert.Contains(outcome.Warnings, e => e.Message.Contains(firstTest, StringComparison.Ordinal));
            Assert.Contains(outcome.Warnings, e => e.Message.Contains(secondTest, StringComparison.Ordinal));
            Assert.DoesNotContain(outcome.Warnings, e => e.Message.Contains(production, StringComparison.Ordinal));
            Assert.DoesNotContain(outcome.Warnings, e => e.Message.Contains(notTest, StringComparison.Ordinal));
            Assert.Equal(
                new[]
                {
                    "Referencing is not a test project but references the test project " + firstTest + ". Move the shared code to a project that isn't a test project.",
                    "Referencing is not a test project but references the test project " + secondTest + ". Move the shared code to a project that isn't a test project.",
                },
                outcome.Warnings.Select(e => e.Message).ToArray());
        }

        [Fact]
        public void ReferenceToProjectWithoutTheTargetsFileAnswersNothing()
        {
            using var folder = new ReferencedProjectFolder();
            var plain = folder.Write("Plain", "true", importTargets: false);
            var app = Analyzed("ReferencingPlain").Item("ProjectReference", plain);

            var outcome = Compile(app);

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void TestProjectMayReferenceATestProject()
        {
            using var folder = new ReferencedProjectFolder();
            var otherTest = folder.Write("OtherTest", "true", importTargets: true);
            var test = Analyzed("TestProject").Property("IsTestProject", "true").Item("ProjectReference", otherTest);

            var outcome = Compile(test);

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
        }

        [Fact]
        public void PackageTargetsPathsMatchPackageId()
        {
            var csprojPath = System.IO.Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "UnnecessaryGuardGuard.csproj");
            var doc = System.Xml.Linq.XDocument.Load(csprojPath);
            var packageId = doc.Descendants("PackageId").Select(e => e.Value).Single();
            var packagePaths = doc.Descendants("None")
                .Where(e => string.Equals((string?)e.Attribute("Pack"), "true", StringComparison.OrdinalIgnoreCase))
                .Select(e => ((string?)e.Attribute("PackagePath") ?? string.Empty).Replace("$(PackageId)", packageId, StringComparison.Ordinal))
                .ToList();

            Assert.Contains("build/" + packageId + ".targets", packagePaths, StringComparer.Ordinal);
            Assert.Contains("buildTransitive/" + packageId + ".targets", packagePaths, StringComparer.Ordinal);
        }

        [Fact]
        public void ChildExecSkipPropertyDisablesAnalyzersWithoutRaisingUgg9002()
        {
            var outcome = Compile(Analyzed().Property("UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP", "1"));

            Assert.True(outcome.Success);
            Assert.Empty(outcome.Errors);
            Assert.Empty(outcome.Warnings);
            Assert.Equal("false", outcome.Project.GetPropertyValue("RunAnalyzers"));
        }
    }
}
