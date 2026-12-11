using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// End-to-end checks on a real three-project solution (<c>LibA -&gt; LibB -&gt; App</c>) for <c>ugg report</c> and
    /// <c>ugg report --sites</c>: the in-process workspace route agrees with the <c>dotnet build</c> SARIF route line for
    /// line, and when a referenced project fails its compile with a UGG error the report still lists the findings of all
    /// three projects.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportEndToEndTests
    {
        private static readonly HashSet<string> EmptySet = new(StringComparer.Ordinal);
        private static readonly string[] RestoreArgs = { "restore", "Three.slnx" };

        [Fact]
        public async Task InToolFindingsEqualBuildFindingsLineForLineOnAThreeProjectSolutionAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            using var fixture = new ThreeProjectFixture(includeErrors: false);
            await fixture.RestoreAsync(cancellation).ConfigureAwait(true);

            var workspace = await WorkspaceReport.AnalyzeAsync(fixture.SolutionPath, inject: false, EmptySet, EmptySet, cancellation).ConfigureAwait(true);
            var buildFindings = await fixture.RunBuildSarifFindingsAsync(cancellation).ConfigureAwait(true);

            var buildLines = FormatFindings(buildFindings);
            var inToolLines = FormatFindings(workspace.Findings);
            Assert.NotEmpty(buildLines);
            Assert.Equal(buildLines, inToolLines);
        }

        [Fact]
        public async Task ReportReachesAllThreeProjectsWhenAReferencedProjectHasAClassOneErrorAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            using var fixture = new ThreeProjectFixture(includeErrors: true);
            await fixture.RestoreAsync(cancellation).ConfigureAwait(true);

            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ReportCommand.RunAsync(fixture.SolutionPath, inject: false, output, error, cancellation).ConfigureAwait(true);

            var report = output.ToString();
            Assert.True(exit == 0, "ugg report failed: " + error + report);
            Assert.True(report.Contains("Build exit code 1", StringComparison.Ordinal), report);
            Assert.True(report.Contains("  LibA: UGG0001 x1, UGG1001 x1, UGG3101 x1, UGG3103 x1, UGGO3105 x1", StringComparison.Ordinal), report);
            Assert.True(report.Contains("  LibB (analyzed in tool; no compile-time share): UGG0001 x1, UGG3103 x1", StringComparison.Ordinal), report);
            Assert.True(report.Contains("  App (analyzed in tool; no compile-time share): UGG0001 x1, UGG1001 x1, UGG3002 x1, UGG3102 x1, UGG3103 x1", StringComparison.Ordinal), report);
            Assert.False(report.Contains("UGG6002", StringComparison.Ordinal), report);
        }

        [Fact]
        public async Task SitesReportListsAndDiffsAcrossAThreeProjectSolutionAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            using var fixture = new ThreeProjectFixture(includeErrors: true);
            await fixture.RestoreAsync(cancellation).ConfigureAwait(true);

            using var firstOut = new StringWriter(CultureInfo.InvariantCulture);
            using var firstErr = new StringWriter(CultureInfo.InvariantCulture);
            var firstExit = await SitesReport.RunAsync(fixture.SolutionPath, previousPath: null, firstOut, firstErr, cancellation).ConfigureAwait(true);
            Assert.True(firstExit == 0, "sites failed: " + firstErr);
            Assert.Contains("\tUGG3103\treplace\t", firstOut.ToString(), StringComparison.Ordinal);

            var earlierPath = Path.Combine(fixture.Root, "earlier-sites.txt");
            await File.WriteAllTextAsync(earlierPath, firstOut.ToString(), cancellation).ConfigureAwait(true);

            using var diffOut = new StringWriter(CultureInfo.InvariantCulture);
            using var diffErr = new StringWriter(CultureInfo.InvariantCulture);
            var diffExit = await SitesReport.RunAsync(fixture.SolutionPath, earlierPath, diffOut, diffErr, cancellation).ConfigureAwait(true);
            Assert.True(diffExit == 0, "sites --diff failed: " + diffErr);
            Assert.Contains("0 new, 0 changed,", diffOut.ToString(), StringComparison.Ordinal);
        }

        private static List<string> FormatFindings(IEnumerable<ReportFinding> findings) =>
            findings
                .OrderBy(f => f.Project, StringComparer.Ordinal)
                .ThenBy(f => f.File, StringComparer.Ordinal)
                .ThenBy(f => f.Line)
                .ThenBy(f => f.Id, StringComparer.Ordinal)
                .ThenBy(f => f.Message, StringComparer.Ordinal)
                .Select(f => string.Create(CultureInfo.InvariantCulture, $"{f.Project} | {f.Id} | {f.Level} | {f.File}:{f.Line} | {f.Message}"))
                .ToList();

        private sealed class ThreeProjectFixture : IDisposable
        {
            private const string Slnx = """
                <Solution>
                  <Project Path="LibA/LibA.csproj" />
                  <Project Path="LibB/LibB.csproj" />
                  <Project Path="App/App.csproj" />
                </Solution>
                """;

            private const string AttributesSource = """
                using System;

                namespace UnnecessaryGuardGuard
                {
                    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
                    public sealed class GuardBoundaryAttribute : Attribute { }

                    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                    public sealed class InRangeAttribute : Attribute
                    {
                        public InRangeAttribute(long minimum, long maximum)
                        {
                            Minimum = minimum;
                            Maximum = maximum;
                        }

                        public long Minimum { get; }
                        public long Maximum { get; }
                    }
                }
                """;

            private readonly StringWriter _log = new(CultureInfo.InvariantCulture);
            private readonly ProcessDotnetRunner _runner;

            public ThreeProjectFixture(bool includeErrors)
            {
                Root = Directory.CreateTempSubdirectory("ugg-report-e2e-").FullName;
                _runner = new ProcessDotnetRunner(_log);
                Write("Three.slnx", Slnx);
                Write("LibA/LibA.csproj", ProjectXml(null));
                Write("LibB/LibB.csproj", ProjectXml("../LibA/LibA.csproj"));
                Write("App/App.csproj", ProjectXml("../LibB/LibB.csproj"));
                Write("LibA/Contracts.cs", AttributesSource);
                Write("LibA/Numbers.cs", LibASource(includeErrors));
                Write("LibB/.editorconfig", "root = true\n\n[*.cs]\ndotnet_diagnostic.UGG3103.severity = suggestion\n");
                Write("LibB/Doubler.cs", LibBSource);
                Write("App/Program.cs", AppSource(includeErrors));
            }

            public string Root { get; }

            public string SolutionPath => Path.Combine(Root, "Three.slnx");

            private const string LibBSource = """
                namespace LibB;

                public static class Doubler
                {
                    [return: UnnecessaryGuardGuard.InRange(2, 20)]
                    public static int TwiceCount() => LibA.Numbers.PositiveCount() * 2;

                    public static int NonNegativeOrZero(int x)
                    {
                        if (x < 0)
                        {
                            return 0;
                        }

                        return x;
                    }
                }
                """;

            public async Task RestoreAsync(CancellationToken cancellation)
            {
                var exit = await _runner.RunAsync(Root, RestoreArgs, cancellation).ConfigureAwait(false);
                if (exit != 0)
                {
                    throw new InvalidOperationException("dotnet restore failed:\n" + _log);
                }
            }

            public async Task<IReadOnlyList<ReportFinding>> RunBuildSarifFindingsAsync(CancellationToken cancellation)
            {
                var sarifDir = Path.Combine(Root, "sarif-out");
                Directory.CreateDirectory(sarifDir);
                var targetsFile = Path.Combine(sarifDir, "ugg-report.targets");
                await File.WriteAllTextAsync(targetsFile, ReportCommand.ReportTargets(sarifDir), cancellation).ConfigureAwait(false);
                var logFile = Path.Combine(sarifDir, "build.log");
                int exit;
                using (var writer = new StreamWriter(logFile, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
                {
                    exit = await ProcessRunner.RunAsync("dotnet", ReportCommand.BuildArguments(SolutionPath, targetsFile), writer, cancellation).ConfigureAwait(false);
                }

                Assert.True(exit == 0, "Clean 3-project build exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + await File.ReadAllTextAsync(logFile, cancellation).ConfigureAwait(false));
                var sarifFiles = Directory.GetFiles(sarifDir, "*.sarif");
                Assert.Equal(3, sarifFiles.Length);
                return await ReportCommand.ReadSarifFindingsAsync(sarifFiles, cancellation).ConfigureAwait(false);
            }

            public void Dispose()
            {
                _log.Dispose();
                try
                {
                    Directory.Delete(Root, recursive: true);
                }
                catch (IOException)
                {
                }
            }

            private const string LibABody = """
                using System;

                namespace LibA;

                public static class Numbers
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static int ParseBox(object value) => value is int n ? n : throw new ArgumentException("not int");

                    [return: UnnecessaryGuardGuard.InRange(1, 10)]
                    public static int PositiveCount() => 5;

                    public static int RefuseNegative(int x)
                    {
                        if (x < 0)
                        {
                            throw new InvalidOperationException("negative");
                        }

                        return x;
                    }

                    public static int SumNonNegative(int[] items)
                    {
                        var sum = 0;
                        foreach (var item in items)
                        {
                            // UGG override: UGG3105
                            // Guard: skips negative values.
                            // From: caller array.
                            // Not fixed there: test fixture.
                            // Proof: NumbersTests.SkipsNegative
                            // Trace: none.
                            if (item < 0)
                            {
                                continue;
                            }

                            sum += item;
                        }

                        return sum;
                    }

                    public static string Fallback(string? text) => text ?? "none";
                """;

            private static string LibASource(bool includeError) =>
                LibABody
                + (includeError
                    ? """

                    public static int DeadCheck()
                    {
                        var count = PositiveCount();
                        if (count < 0)
                        {
                            return 0;
                        }

                        return count;
                    }
                }
                """
                    : "\n}\n");

            private static string AppSource(bool includeContractDeadCheck) =>
                """
                using System.Collections.Generic;

                namespace App;

                public sealed record Item(bool IsPadding, int Value);

                public static class ProgramEntry
                {
                    [return: UnnecessaryGuardGuard.InRange(2, 20)]
                    public static int AppCount() => LibB.Doubler.TwiceCount();

                    public static int? RejectNegative(int x)
                    {
                        if (x < 0)
                        {
                            return null;
                        }

                        return x;
                    }

                    public static int TotalActive(List<Item> items)
                    {
                        var sum = 0;
                        foreach (var item in items)
                        {
                            if (item.IsPadding)
                            {
                                continue;
                            }

                            sum += item.Value;
                        }

                        return sum;
                    }
                """
                + (includeContractDeadCheck
                    ? """

                    public static int DeadAcrossProjects()
                    {
                        var twice = LibB.Doubler.TwiceCount();
                        if (twice < 0)
                        {
                            return 0;
                        }

                        return twice;
                    }
                }
                """
                    : "\n}\n");

            private static string ProjectXml(string? reference)
            {
                var references = reference is null ? string.Empty : $"""
                      <ItemGroup>
                        <ProjectReference Include="{reference}" />
                      </ItemGroup>

                    """;
                return $"""
                    <Project Sdk="Microsoft.NET.Sdk">
                      <PropertyGroup>
                        <TargetFramework>net10.0</TargetFramework>
                        <Nullable>enable</Nullable>
                        <ImplicitUsings>disable</ImplicitUsings>
                        <IsPackable>false</IsPackable>
                      </PropertyGroup>
                    {references}  <ItemGroup>
                        <Analyzer Include="{typeof(UggAnalyzer).Assembly.Location}" />
                      </ItemGroup>
                      <Import Project="{TargetsPath()}" />
                    </Project>
                    """;
            }

            private static string TargetsPath() =>
                Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets");

            private void Write(string relativePath, string content)
            {
                var path = Path.Combine(Root, relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? Root);
                File.WriteAllText(path, content);
            }
        }
    }
}
