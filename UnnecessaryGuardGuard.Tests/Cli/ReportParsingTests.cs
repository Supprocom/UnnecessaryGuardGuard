using System;
using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    public sealed class ReportParsingTests
    {
        private const string Sarif = """
            {
              "$schema": "https://json.schemastore.org/sarif-2.1.0.json",
              "version": "2.1.0",
              "runs": [
                {
                  "results": [
                    { "ruleId": "UGG3101", "level": "error", "message": { "text": "a" } },
                    { "ruleId": "UGG3101", "level": "error", "message": { "text": "b" } },
                    { "ruleId": "UGG3002", "level": "error", "message": { "text": "c" } },
                    { "ruleId": "CA1822", "level": "warning", "message": { "text": "d" } },
                    { "ruleId": "UGG0001", "level": "note", "message": { "text": "e" } }
                  ]
                },
                { "results": [ { "ruleId": "UGG3101", "level": "error", "message": { "text": "f" } } ] },
                { "tool": { "driver": { "name": "no results here" } } }
              ]
            }
            """;

        private const string AnalyzerReport = """
            Microsoft (R) Visual C# Compiler version 5.9.0-1.26523.112 (5a2162bea6845eabc1fc721624a43568c65db3b1)
            Copyright (C) Microsoft Corporation. All rights reserved.

            Compilation request Core (netstandard2.0), PathToTool=/usr/share/dotnet/sdk/10.0.403/Roslyn/bincore/csc
            NOTE: Elapsed time may be less than analyzer execution time because analyzers can run concurrently.

            Total analyzer execution time: 0,500 seconds.

            Time (s)    %   Analyzer
                0,300   60   UnnecessaryGuardGuard, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
                0,250   50      UnnecessaryGuardGuard.UggAnalyzer (UGG1001, UGG3101)
                0,200   40   Microsoft.CodeAnalysis.CSharp.CodeStyle, Version=5.9.15.2412, Culture=neutral, PublicKeyToken=31bf3856ad364e35
                0,100   20      Microsoft.CodeAnalysis.CSharp.UseCollectionInitializer.CSharpUseCollectionInitializerDiagnosticAnalyzer (IDE0028)
            Compilation request App (net10.0), PathToTool=/usr/share/dotnet/sdk/10.0.403/Roslyn/bincore/csc
            Total analyzer execution time: 1.100 seconds.

            Time (s)    %   Analyzer
                0.100  <1   UnnecessaryGuardGuard, Version=0.1.0.0, Culture=neutral, PublicKeyToken=null
                0.001  <1      UnnecessaryGuardGuard.UggAnalyzer (UGG3101)
                0.800   72   Meziantou.Analyzer, Version=3.0.290.0, Culture=neutral, PublicKeyToken=4c6c3d1b6f0e2e8b
            """;

        private const string PerformanceSummary = """
            Project Performance Summary:
                 6410 ms  /w/Core/Core.csproj  12 calls
                          500 ms  CoreCompile                                1 calls
                11295 ms  /w/App/App.csproj   7 calls

            Target Performance Summary:
                    0 ms  ResGen                                     3 calls
                 6319 ms  ResolveProjectReferences                   3 calls
                 4000 ms  CoreCompile                                3 calls
                22263 ms  Rebuild                                    4 calls

            Task Performance Summary:
                 4000 ms  Csc                                        3 calls
            """;

        [Fact]
        public void SarifCountsOnlyUggRulesAcrossAllRuns()
        {
            var counts = SarifReader.CountUggFindings(Sarif);
            Assert.Equal(3, counts.Count);
            Assert.Equal(3, counts["UGG3101"]);
            Assert.Equal(1, counts["UGG3002"]);
            Assert.Equal(1, counts["UGG0001"]);
        }

        [Fact]
        public void SarifWithoutRunsHasNoFindings() => Assert.Empty(SarifReader.CountUggFindings("{ \"version\": \"2.1.0\" }"));

        [Theory]
        [InlineData("/tmp/x/App@net10.0.sarif", "App")]
        [InlineData("App.sarif", "App")]
        [InlineData("C:\\tmp\\Core.Lib@netstandard2.0.sarif", "Core.Lib")]
        public void ProjectNameComesFromTheReportFileName(string file, string expected) =>
            Assert.Equal(expected, SarifReader.ProjectOf(file));

        [Fact]
        public void AnalyzerTimeIsReadPerCompilationWithEitherDecimalSeparator()
        {
            var times = BuildLogParser.AnalyzerTimes(AnalyzerReport, "UnnecessaryGuardGuard");
            Assert.Equal(2, times.Count);
            Assert.Equal("Core", times[0].Project);
            Assert.Equal(0.3, times[0].Seconds, 6);
            Assert.Equal("App", times[1].Project);
            Assert.Equal(0.1, times[1].Seconds, 6);
        }

        [Fact]
        public void OnlyAssemblyLinesAreReadNotAnalyzerClassLines()
        {
            Assert.Single(BuildLogParser.AnalyzerTimes(AnalyzerReport, "Meziantou.Analyzer"));
            Assert.Empty(BuildLogParser.AnalyzerTimes(AnalyzerReport, "UnnecessaryGuardGuard.UggAnalyzer"));
        }

        [Fact]
        public void CoreCompileTimeComesFromTheTargetSummaryOnly()
        {
            Assert.Equal(4000, BuildLogParser.CoreCompileMilliseconds(PerformanceSummary));
        }

        [Fact]
        public void NoTotalYetCountsAsZeroMillisecondsSoOneLineIsItsOwnValueAndSeveralAreTheirSum()
        {
            // 0 is the neutral element of the sum that BuildLogParser.CoreCompileMilliseconds starts from: nothing added is zero, a first line is 0 + itself.
            var log = "Target Performance Summary:\n     1000 ms  CoreCompile  1 calls\n     2500 ms  CoreCompile  1 calls\n\nTask Performance Summary:\n";
            Assert.Equal(3500, BuildLogParser.CoreCompileMilliseconds(log));
            Assert.Equal(1000, BuildLogParser.CoreCompileMilliseconds("Target Performance Summary:\n     1000 ms  CoreCompile  1 calls\n\nTask Performance Summary:\n"));
        }

        [Fact]
        public void LogWithoutASummaryHasNoCoreCompileTime() => Assert.Null(BuildLogParser.CoreCompileMilliseconds(AnalyzerReport));

        [Fact]
        public void ReportListsFindingsByIdAndByProjectAndTheShare()
        {
            var byProject = new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal)
            {
                ["Core"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["UGG3101"] = 2, ["UGG3002"] = 1 },
                ["App"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["UGG3101"] = 1 },
            };
            var times = new List<AnalyzerTime> { new("Core", "UnnecessaryGuardGuard", 0.3), new("App", "UnnecessaryGuardGuard", 0.1) };

            var lines = ReportFormatter.Format(byProject, times, 8000);

            Assert.Contains("  UGG3101: 3", lines, StringComparer.Ordinal);
            Assert.Contains("  UGG3002: 1", lines, StringComparer.Ordinal);
            Assert.Contains("  App: UGG3101 x1", lines, StringComparer.Ordinal);
            Assert.Contains("  Core: UGG3002 x1, UGG3101 x2", lines, StringComparer.Ordinal);
            Assert.Contains("Analyzer time (UnnecessaryGuardGuard, the compiler's analyzer report): 0.400 s over 2 compilation(s).", lines, StringComparer.Ordinal);
            Assert.Contains("CoreCompile time (target performance summary): 8.000 s.", lines, StringComparer.Ordinal);
            Assert.Contains("UnnecessaryGuardGuard share of compile time: 5.0% (target: at most 100%)", lines, StringComparer.Ordinal);
        }

        [Fact]
        public void ShareOverTheTargetIsSaid()
        {
            var times = new List<AnalyzerTime> { new("Core", "UnnecessaryGuardGuard", 1.0) };
            var lines = ReportFormatter.Format(new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal), times, 500);
            Assert.Contains("UnnecessaryGuardGuard share of compile time: 200.0% (target: at most 100%) - over the target", lines, StringComparer.Ordinal);
        }

        // --inject helps a project that doesn't reference UGG, and no other: the hint is printed for that reason only.
        [Theory]
        [InlineData(nameof(UncheckedReason.NotReferenced), true)]
        [InlineData(nameof(UncheckedReason.AssetsNotImported), false)]
        [InlineData(nameof(UncheckedReason.AnalyzersOff), false)]
        public void TheInjectHintIsPrintedOnlyForAProjectThatDoesNotReferenceUgg(string reason, bool hinted)
        {
            var notChecked = new UncheckedProjects([("App", Enum.Parse<UncheckedReason>(reason))], AnyChecked: false);

            var lines = ReportFormatter.Format(new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal), [], 500, notChecked: notChecked);

            Assert.Contains(ReportFormatter.UncheckedHeading, lines, StringComparer.Ordinal);
            Assert.Equal(hinted, lines.Contains(ReportFormatter.InjectHint, StringComparer.Ordinal));
        }

        [Fact]
        public void MissingTimingSourcesAreSaidAndNoShareIsPrinted()
        {
            var lines = ReportFormatter.Format(new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal), new List<AnalyzerTime>(), null);
            Assert.Contains("  none", lines, StringComparer.Ordinal);
            Assert.Contains(lines, line => line.StartsWith("Analyzer time: not reported", StringComparison.Ordinal));
            Assert.Contains(lines, line => line.StartsWith("CoreCompile time: not found", StringComparison.Ordinal));
            Assert.DoesNotContain(lines, line => line.Contains("share of compile time", StringComparison.Ordinal));
        }

        [Fact]
        public void BuildArgumentsAskForTheAnalyzerReportAndOneSarifFilePerProject()
        {
            var arguments = ReportCommand.BuildArguments("My.slnx", "/tmp/ugg/ugg-report.targets");
            Assert.Equal("build", arguments[0]);
            Assert.Equal("My.slnx", arguments[1]);
            Assert.Contains("-p:ReportAnalyzer=true", arguments, StringComparer.Ordinal);
            Assert.Contains("-p:TreatWarningsAsErrors=false", arguments, StringComparer.Ordinal);
            Assert.Contains("-clp:PerformanceSummary", arguments, StringComparer.Ordinal);
            Assert.Contains("-p:CustomAfterMicrosoftCommonTargets=/tmp/ugg/ugg-report.targets", arguments, StringComparer.Ordinal);

            var targets = ReportCommand.ReportTargets("/tmp/a&b");
            Assert.Contains("/tmp/a&amp;b/" + ProjectNames.Key + "@$(TargetFramework).sarif,version=2.1", targets, StringComparison.Ordinal);
        }

        [Fact]
        public void ProjectPropertiesAreReadFromMsBuildJson()
        {
            Assert.Equal((true, false), ProjectPropertyParser.Parse("{ \"Properties\": { \"IsPackable\": \"true\", \"IsTestProject\": \"\" } }"));
            Assert.Equal((false, true), ProjectPropertyParser.Parse("{ \"Properties\": { \"IsPackable\": \"false\", \"IsTestProject\": \"True\" } }"));
            Assert.Equal((false, false), ProjectPropertyParser.Parse("{ }"));

            var all = ProjectPropertyParser.ParseAll("{ \"Properties\": { \"TargetFramework\": \"net10.0\", \"WarningsAsErrors\": \"UGG3103;UGG3002\" } }");
            Assert.Equal("net10.0", all["TargetFramework"]);
            Assert.Equal("UGG3103;UGG3002", all["warningsaserrors"]);
        }

        [Fact]
        public void SarifReadsFindingLocationsLevelsAndMessages()
        {
            const string DetailedSarif = """
                {
                  "version": "2.1.0",
                  "runs": [
                    {
                      "results": [
                        {
                          "ruleId": "UGG3101",
                          "level": "warning",
                          "message": { "text": "refuse message" },
                          "locations": [
                            {
                              "physicalLocation": {
                                "artifactLocation": { "uri": "file:///tmp/proj/File.cs" },
                                "region": { "startLine": 14, "startColumn": 9 }
                              }
                            }
                          ]
                        },
                        {
                          "ruleId": "UGG0001",
                          "level": "note",
                          "message": { "text": "summary line" }
                        }
                      ]
                    }
                  ]
                }
                """;

            var findings = SarifReader.ReadFindings(DetailedSarif, "Core");
            Assert.Equal(2, findings.Count);
            Assert.Equal(new ReportFinding("Core", "UGG3101", "warning", System.IO.Path.GetFullPath("/tmp/proj/File.cs"), 14, "refuse message"), findings[0]);
            Assert.Equal(new ReportFinding("Core", "UGG0001", "note", string.Empty, 0, "summary line"), findings[1]);
        }

        [Fact]
        public void AnAnalyzerCrashOfUggIsReadAndOneOfAnotherAnalyzerIsNot()
        {
            const string CrashSarif = """
                {
                  "version": "2.1.0",
                  "runs": [
                    {
                      "results": [
                        {
                          "ruleId": "AD0001",
                          "level": "warning",
                          "message": { "text": "Analyzer 'UnnecessaryGuardGuard.UggAnalyzer' threw an exception of type 'System.ArgumentException' with message 'SyntaxTree is not part of the compilation'." }
                        },
                        {
                          "ruleId": "AD0001",
                          "level": "warning",
                          "message": { "text": "Analyzer 'Meziantou.Analyzer.SomeAnalyzer' threw an exception of type 'System.InvalidOperationException'." }
                        }
                      ]
                    }
                  ]
                }
                """;

            var findings = SarifReader.ReadFindings(CrashSarif, "Core");

            var crash = Assert.Single(findings);
            Assert.True(crash.IsAnalyzerCrash);
            Assert.Equal("AD0001", crash.Id);
        }

        [Fact]
        public void InToolProjectsAreMarkedWithNoCompileTimeShare()
        {
            var byProject = new Dictionary<string, IReadOnlyDictionary<string, int>>(StringComparer.Ordinal)
            {
                ["Core"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["UGG0001"] = 1, ["UGG1001"] = 1 },
                ["App"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["UGG0001"] = 1, ["UGG3101"] = 2 },
            };
            var times = new List<AnalyzerTime> { new("Core", "UnnecessaryGuardGuard", 0.25) };
            var inTool = new HashSet<string>(StringComparer.Ordinal) { "App" };

            var lines = ReportFormatter.Format(byProject, times, 1000, dialHits: null, inToolProjects: inTool);

            Assert.Contains("  Core: UGG0001 x1, UGG1001 x1", lines, StringComparer.Ordinal);
            Assert.Contains("  App (analyzed in tool; no compile-time share): UGG0001 x1, UGG3101 x2", lines, StringComparer.Ordinal);
        }
    }
}
