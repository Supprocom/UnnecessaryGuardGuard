using System;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// A project whose build fails with a compile error (not a UGG error): the report must say the build failed and that its
    /// findings are incomplete, and must exit non-zero. It used to print "Findings by ID: none" and exit 0.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportBuildFailedTests
    {
        private const string Project =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n"
            + "    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n</Project>\n";

        private const string Source = "public static class G\n{\n    public static int Broken()\n    {\n        int x = \"text\";\n        return x;\n    }\n}\n";

        [Fact]
        public async Task ACompileErrorMakesTheReportSayIncompleteAndExitNonZeroAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-report-build-failed-").FullName;
            try
            {
                var project = Path.Combine(root, "F.csproj");
                await File.WriteAllTextAsync(project, Project, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "G.cs"), Source, cancellation).ConfigureAwait(true);
                Assert.Equal(0, await ProcessRunner.RunAsync("dotnet", new[] { "restore", project }, TextWriter.Null, cancellation).ConfigureAwait(true));

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ReportCommand.RunAsync(project, inject: false, output, error, cancellation).ConfigureAwait(true);

                var report = output.ToString() + error;
                Assert.NotEqual(0, exit);
                Assert.Contains("The build failed with 1 error(s) that are not UGG diagnostics; the findings above are incomplete.", report.Split('\n').Select(line => line.TrimEnd('\r')), StringComparer.Ordinal);
            }
            finally
            {
                try
                {
                    Directory.Delete(root, recursive: true);
                }
                catch (IOException)
                {
                }
            }
        }
    }
}
