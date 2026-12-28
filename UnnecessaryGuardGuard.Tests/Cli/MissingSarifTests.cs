using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>
    /// A project whose SARIF file the build never wrote (the build stopped at an earlier project's UGG Errors, as a dead node would also leave it)
    /// is not dropped and not refused: ugg report analyses it in the tool and says so. A refusal for every missing file would refuse the normal
    /// report, because UGG Errors fail the build before the projects that depend on the failing one are compiled.
    /// </summary>
    [Trait("Slow", "true")]
    public sealed class MissingSarifTests
    {
        private const string TwoGuards = "{ if (x < 0) throw new System.ArgumentException(); if (x < 0) throw new System.ArgumentException(); return x; }";

        [Fact]
        public async Task AProjectWithNoSarifFileIsAnalysedInTheToolAndItsFindingsAreKeptAsync()
        {
            var directory = Directory.CreateTempSubdirectory("ugg-missing-sarif-");
            try
            {
                Harness.ChildDotnet.WriteSdkGlobalJson(directory.FullName);
                Directory.CreateDirectory(Path.Combine(directory.FullName, "A"));
                Directory.CreateDirectory(Path.Combine(directory.FullName, "B"));
                const string Project = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>{0}</Project>";
                await File.WriteAllTextAsync(Path.Combine(directory.FullName, "A", "A.csproj"), string.Format(CultureInfo.InvariantCulture, Project, string.Empty), TestContext.Current.CancellationToken).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(directory.FullName, "A", "A.cs"), "public static class A { public static int M(int x) " + TwoGuards + " }", TestContext.Current.CancellationToken).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(directory.FullName, "B", "B.csproj"), string.Format(CultureInfo.InvariantCulture, Project, "<ItemGroup><ProjectReference Include=\"../A/A.csproj\" /></ItemGroup>"), TestContext.Current.CancellationToken).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(directory.FullName, "B", "B.cs"), "public static class B { public static int M(int x) { if (x < 0) throw new System.ArgumentException(); if (x < 0) throw new System.ArgumentException(); return A.M(x); } }", TestContext.Current.CancellationToken).ConfigureAwait(true);
                var solution = Path.Combine(directory.FullName, "two.slnx");
                await File.WriteAllTextAsync(solution, "<Solution><Project Path=\"A/A.csproj\" /><Project Path=\"B/B.csproj\" /></Solution>", TestContext.Current.CancellationToken).ConfigureAwait(true);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var findings = new System.Collections.Generic.List<ReportFinding>();

                var exit = await ReportCommand.RunAsync(solution, inject: true, output, error, TestContext.Current.CancellationToken, findings).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Success, "exit " + exit.ToString(CultureInfo.InvariantCulture) + Environment.NewLine + error + output);
                var report = output.ToString();
                Assert.Contains("B (analyzed in tool; no compile-time share)", report, StringComparison.Ordinal);
                Assert.Contains(findings, finding => string.Equals(finding.Project, "A", StringComparison.Ordinal) && string.Equals(finding.Id, "UGG1001", StringComparison.Ordinal));
                Assert.Contains(findings, finding => string.Equals(finding.Project, "B", StringComparison.Ordinal) && string.Equals(finding.Id, "UGG1001", StringComparison.Ordinal));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }
    }
}
