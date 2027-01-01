using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>What <c>ugg report</c> says is what the build says: its exit code, its SDK, its limits and its count of unreported guards.</summary>
    public sealed class ReportRowsTests
    {
        private const string MaskKept = "public static class C { public static int M(int word, int count) { var low = word & 0xffff; return low + count; } }";

        [Fact]
        public async Task OfAMaskedComparisonTheNamedConstantIsReportedAndTheMaskIsNotAsync()
        {
            const string Source = "public static class C { private const ulong ExponentMask = 0x7ff0000000000000ul; public static bool M(ulong bits) => (bits & 0x7ffffffffffffffful) > ExponentMask; }";

            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);

            var finding = Assert.Single(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);
            var mask = new TextSpan(Source.IndexOf("0x7fff", StringComparison.Ordinal), "0x7ffffffffffffffful".Length);
            Assert.False(finding.Location.SourceSpan.IntersectsWith(mask));
        }

        [Fact]
        public async Task AKeptMaskIsReportedAsALiteralBoundAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(MaskKept).ConfigureAwait(true);

            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            var mask = new TextSpan(MaskKept.IndexOf("0xffff", StringComparison.Ordinal), "0xffff".Length);
            Assert.True(finding.Location.SourceSpan.IntersectsWith(mask));
        }

        // The compiler writes a diagnostic's own properties under customProperties.
        [Fact]
        public void TheCountsAreReadWhereTheCompilerWritesThem()
        {
            const string Sarif = """{"runs":[{"results":[{"ruleId":"UGG0001","level":"note","message":{"text":"summary"},"properties":{"warningLevel":1,"customProperties":{"UggUnreportedCoalesceDefaults":"1","UggUnreportedConditionalAccesses":"2","UggUnreportedWhereCalls":"3","UggUnreportedLazyInits":"4"}}}]}]}""";

            Assert.Equal(new UnreportedGuards(1, 2, 3, 4), SarifReader.ReadUnreportedGuards(Sarif));
        }

        [Fact]
        [Trait("Lane", "Rebuild")]
        [Trait("Slow", "true")]
        public async Task AnInjectedReportOfALimitWithoutASettingEndsItsBuildWithZeroAsync()
        {
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-report-exit-").FullName;
            try
            {
                var project = await WriteProjectAsync(root, MaskKept, cancellation).ConfigureAwait(true);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                await ReportCommand.RunAsync(project, inject: true, output, error, cancellation).ConfigureAwait(true);

                var report = output.ToString();
                Assert.Contains("UGG7001", report, StringComparison.Ordinal);
                Assert.Contains("Build exit code 0 ", report, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        // The global.json asks for an SDK no machine has: the build fails only if it starts in the project's folder.
        [Fact]
        [Trait("Lane", "Rebuild")]
        [Trait("Slow", "true")]
        public async Task TheReportsBuildTakesTheGlobalJsonBesideTheProjectAsync()
        {
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-report-sdk-").FullName;
            try
            {
                var project = await WriteProjectAsync(root, MaskKept, cancellation).ConfigureAwait(true);
                const string GlobalJson = """{"sdk":{"version":"99.0.100","rollForward":"disable"}}""";
                await File.WriteAllTextAsync(Path.Combine(root, "global.json"), GlobalJson, cancellation).ConfigureAwait(true);

                Assert.NotEqual(0, await ReportCommand.BuildOnlyAsync(project, cancellation).ConfigureAwait(true));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        // The counts come out of the build's own log; given those, the analysis in the tool hands them on and does not count again.
        [Fact]
        [Trait("Lane", "Rebuild")]
        [Trait("Slow", "true")]
        public async Task TheBuildsLogCarriesTheCountAndTheProjectIsNotCountedAgainAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-report-count-").FullName;
            try
            {
                const string Source = "#nullable enable\npublic static class C { public static string M(string? s) => s ?? \"none\"; }\n";
                var project = await WriteProjectAsync(root, Source, cancellation).ConfigureAwait(true);
                var fromBuild = await BuildAndReadCountsAsync(root, project, cancellation).ConfigureAwait(true);
                Assert.True(fromBuild.ContainsKey(project), "The build's SARIF log carries no count.");

                // A count no analysis of this source gives, so that a second count would show.
                var given = new UnreportedGuards(7, 7, 7, 7);
                var reached = new HashSet<string>(StringComparer.Ordinal) { project };
                var result = await WorkspaceReport.AnalyzeAsync(
                    project,
                    inject: true,
                    reached,
                    reached,
                    cancellation,
                    sarifUnreportedByProject: new Dictionary<string, UnreportedGuards>(StringComparer.Ordinal) { [project] = given }).ConfigureAwait(true);

                Assert.Equal(given, result.UnreportedByProject[project]);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        private static async Task<IReadOnlyDictionary<string, UnreportedGuards>> BuildAndReadCountsAsync(string root, string project, CancellationToken cancellation)
        {
            var work = Directory.CreateDirectory(Path.Combine(root, "log")).FullName;
            var targets = Path.Combine(work, "ugg-report.targets");
            var analyzer = Path.Combine(AppContext.BaseDirectory, "UnnecessaryGuardGuard.dll");
            var uggTargets = Path.Combine(AppContext.BaseDirectory, "inject", "UnnecessaryGuardGuard.targets");
            await File.WriteAllTextAsync(targets, ReportCommand.ReportTargets(work, analyzer, uggTargets), cancellation).ConfigureAwait(true);
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", ReportCommand.BuildArguments(project, targets, inject: true), log, cancellation, workingDirectory: root).ConfigureAwait(true);
            Assert.True(exit == 0, log.ToString());
            var (_, _, byProject) = await ReportCommand.ReadSarifReportsAsync(Directory.GetFiles(work, "*.sarif"), cancellation).ConfigureAwait(true);
            return byProject;
        }

        private static async Task<string> WriteProjectAsync(string root, string source, CancellationToken cancellation)
        {
            ChildDotnet.WriteSdkGlobalJson(root);
            const string Project = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup></Project>";
            var path = Path.Combine(root, "Lib.csproj");
            await File.WriteAllTextAsync(path, Project, cancellation).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(root, "Directory.Build.props"), "<Project />", cancellation).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(root, "Directory.Build.targets"), "<Project />", cancellation).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(root, "Code.cs"), source, cancellation).ConfigureAwait(true);
            return path;
        }
    }
}
