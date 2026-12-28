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
        private const string TestProjectSource =
            "namespace Checks;\n"
            + "[System.AttributeUsage(System.AttributeTargets.Method)]\n"
            + "public sealed class CheckAttribute : System.Attribute { }\n"
            + "public sealed class Sample\n"
            + "{\n"
            + "    [Check]\n"
            + "    public void EarlyReturn(object? order)\n"
            + "    {\n"
            + "        if (order is null) return;\n"
            + "        System.Console.WriteLine(order);\n"
            + "    }\n"
            + "}\n";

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

        [Fact]
        public async Task InjectChecksATestProjectWithoutUggAsync()
        {
            var (exit, report) = await ReportAsync(inject: true, ("Checks", Kind.TestProject)).ConfigureAwait(true);

            Assert.True(exit == CommandLine.Success, report);
            Assert.Contains("  Checks: UGG0001 x1, UGG3105 x1", report, StringComparison.Ordinal);
            Assert.DoesNotContain(ReportFormatter.UncheckedHeading, report, StringComparison.Ordinal);
        }

        [Fact]
        public async Task ATestProjectWithoutUggAndWithoutInjectIsReportedAsNotReferencedAsync()
        {
            var (exit, report) = await ReportAsync(inject: false, ("Checks", Kind.TestProject)).ConfigureAwait(true);

            Assert.True(exit == CommandLine.Findings, report);
            Assert.Contains("  Checks: it doesn't reference UnnecessaryGuardGuard", report, StringComparison.Ordinal);
            Assert.Contains(ReportFormatter.InjectHint, report, StringComparison.Ordinal);
            Assert.DoesNotContain("it is a test project", report, StringComparison.Ordinal);
        }

        private enum Kind
        {
            With,
            Without,
            AnalyzersOff,
            TestProject,
        }

        private static Task<(int Exit, string Report)> ReportAsync(params (string Name, Kind Kind)[] projects) =>
            ReportAsync(inject: false, projects);

        private static async Task<(int Exit, string Report)> ReportAsync(bool inject, params (string Name, Kind Kind)[] projects)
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
                    var ugg = kind is Kind.Without or Kind.TestProject
                        ? string.Empty
                        : "<ItemGroup><Analyzer Include=\"" + typeof(UggAnalyzer).Assembly.Location + "\" /></ItemGroup><Import Project=\"" + targets + "\" />";
                    var extra = kind switch
                    {
                        Kind.AnalyzersOff => "<RunAnalyzers>false</RunAnalyzers>",
                        Kind.TestProject => "<IsTestProject>true</IsTestProject>",
                        _ => string.Empty,
                    };
                    var source = kind == Kind.TestProject
                        ? TestProjectSource
                        : "namespace " + name + "; public static class Code { public static int One() => 1; }";
                    Directory.CreateDirectory(Path.Combine(root, name));
                    await File.WriteAllTextAsync(
                        Path.Combine(root, name, name + ".csproj"),
                        "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><IsPackable>false</IsPackable>"
                            + extra + "</PropertyGroup>" + ugg + "</Project>",
                        cancellation).ConfigureAwait(false);
                    await File.WriteAllTextAsync(Path.Combine(root, name, "Code.cs"), source, cancellation).ConfigureAwait(false);
                    solution += "<Project Path=\"" + name + "/" + name + ".csproj\" />\n";
                }

                var solutionPath = Path.Combine(root, "Unchecked.slnx");
                await File.WriteAllTextAsync(solutionPath, solution + "</Solution>\n", cancellation).ConfigureAwait(false);
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                Assert.True(await new DotnetProcess(log).RunAsync(root, RestoreArgs, cancellation).ConfigureAwait(false) == 0, log.ToString());

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ReportCommand.RunAsync(solutionPath, inject, output, error, cancellation).ConfigureAwait(false);
                return (exit, output.ToString() + error);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}
