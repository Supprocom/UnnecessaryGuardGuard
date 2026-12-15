using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// A project whose nullable context comes from <c>&lt;Nullable&gt;enable&lt;/Nullable&gt;</c> must get the same verdict from
    /// <c>ugg report --sites</c> (workspace mode) as from the compile: a null default arm of a nullable return is a reject
    /// (UGG3102, reported as a traceless constant narrowing), not a replace (UGG3103).
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class WorkspaceNullableSitesTests
    {
        private const string Source =
            "using System.Collections.Generic;\n"
            + "public static class T\n{\n"
            + "    public static List<object>? M(object? o)\n    {\n"
            + "        return o switch { int => new List<object>(), string => new List<object> { o }, _ => null };\n"
            + "    }\n}\n";

        [Fact]
        public async Task ANullDefaultArmOfAProjectLevelNullableReturnIsReportedAsARejectInWorkspaceModeAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-nullable-sites-").FullName;
            try
            {
                var project = Path.Combine(root, "T.csproj");
                await File.WriteAllTextAsync(project, ProjectXml(), cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "T.cs"), Source, cancellation).ConfigureAwait(true);

                var restore = await ProcessRunner.RunAsync("dotnet", new[] { "restore", project }, TextWriter.Null, cancellation).ConfigureAwait(true);
                Assert.Equal(0, restore);

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(project, previousPath: null, output, error, cancellation).ConfigureAwait(true);

                Assert.True(exit == 0, "sites failed: " + error);
                var narrowings = output.ToString().Split('\n').Where(line => line.StartsWith("site\tlisted\t", StringComparison.Ordinal)).ToList();
                Assert.DoesNotContain(narrowings, line => line.Contains("\tUGG3103\t", StringComparison.Ordinal));
                Assert.Contains(narrowings, line => line.Contains("\tUGG3102\t", StringComparison.Ordinal) && line.Contains("\ttraceless:constant", StringComparison.Ordinal));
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

        // A project that does not reference UGG: the tool analyzes it without a package, as for a code base that never adopted UGG.
        private static string ProjectXml() =>
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n</Project>\n";
    }
}
