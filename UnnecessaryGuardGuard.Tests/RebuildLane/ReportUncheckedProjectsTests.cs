using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary><c>ugg report</c> says which projects UGG did not check, and never says "none" for them.</summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportUncheckedProjectsTests
    {
        private static readonly string[] RestoreArgs = { "restore", "Unchecked.slnx" };

        [Fact]
        public async Task ASolutionWithoutUggIsNotReportedAsCleanAsync()
        {
            var (exit, report) = await ReportAsync(("Plain", Kind.Without)).ConfigureAwait(true);

            Assert.True(exit == CommandLine.Findings, report);
            Assert.Contains(ReportFormatter.UncheckedHeading, report, StringComparison.Ordinal);
            Assert.Contains("  Plain: it doesn't reference UnnecessaryGuardGuard", report, StringComparison.Ordinal);
            Assert.Contains(ReportFormatter.InjectHint, report, StringComparison.Ordinal);
            Assert.Contains("  no project was checked", report, StringComparison.Ordinal);
            Assert.DoesNotContain("  none", report, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AMixedSolutionNamesOnlyTheProjectsNotCheckedAsync()
        {
            var (exit, report) = await ReportAsync(("Checked", Kind.With), ("Plain", Kind.Without), ("Off", Kind.AnalyzersOff)).ConfigureAwait(true);

            Assert.True(exit == CommandLine.Success, report);
            Assert.Contains("  Plain: it doesn't reference UnnecessaryGuardGuard", report, StringComparison.Ordinal);
            Assert.Contains("  Off: analyzers are switched off", report, StringComparison.Ordinal);
            Assert.DoesNotContain("  Checked: it", report, StringComparison.Ordinal);
            Assert.Contains("  Checked: UGG0001 x1", report, StringComparison.Ordinal);
        }

        private enum Kind
        {
            With,
            Without,
            AnalyzersOff,
        }

        private static async Task<(int Exit, string Report)> ReportAsync(params (string Name, Kind Kind)[] projects)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-report-unchecked-").FullName;
            try
            {
                Harness.ChildDotnet.WriteSdkGlobalJson(root);
                var targets = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets");
                var solution = "<Solution>\n";
                foreach (var (name, kind) in projects)
                {
                    var ugg = kind == Kind.Without
                        ? string.Empty
                        : "<ItemGroup><Analyzer Include=\"" + typeof(UggAnalyzer).Assembly.Location + "\" /></ItemGroup><Import Project=\"" + targets + "\" />";
                    var off = kind == Kind.AnalyzersOff ? "<RunAnalyzers>false</RunAnalyzers>" : string.Empty;
                    Directory.CreateDirectory(Path.Combine(root, name));
                    await File.WriteAllTextAsync(
                        Path.Combine(root, name, name + ".csproj"),
                        "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><IsPackable>false</IsPackable>"
                            + off + "</PropertyGroup>" + ugg + "</Project>",
                        cancellation).ConfigureAwait(false);
                    await File.WriteAllTextAsync(Path.Combine(root, name, "Code.cs"), "namespace " + name + "; public static class Code { public static int One() => 1; }", cancellation).ConfigureAwait(false);
                    solution += "<Project Path=\"" + name + "/" + name + ".csproj\" />\n";
                }

                var solutionPath = Path.Combine(root, "Unchecked.slnx");
                await File.WriteAllTextAsync(solutionPath, solution + "</Solution>\n", cancellation).ConfigureAwait(false);
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                Assert.True(await new DotnetProcess(log).RunAsync(root, RestoreArgs, cancellation).ConfigureAwait(false) == 0, log.ToString());

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ReportCommand.RunAsync(solutionPath, inject: false, output, error, cancellation).ConfigureAwait(false);
                return (exit, output.ToString() + error);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}
