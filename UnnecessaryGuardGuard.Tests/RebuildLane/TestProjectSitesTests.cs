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
    /// <c>ugg report --sites</c> on a three-project solution (<c>Core</c>, <c>App</c>, <c>Core.Tests</c>) where one project is a test
    /// project (spec 2.6: <c>IsTestProject</c> true and not packable): its sites are not listed, the others' are.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class TestProjectSitesTests
    {
        private const string Replace = "namespace N;\npublic static class G\n{\n    public static int Zero{0}(int x)\n    {\n        if (x < 0)\n        {\n            return 0;\n        }\n\n        return x;\n    }\n}\n";

        [Fact]
        public async Task ASiteOfATestProjectIsNotListedAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-sites-tests-").FullName;
            try
            {
                Write(root, "Three.slnx", "<Solution>\n  <Project Path=\"Core/Core.csproj\" />\n  <Project Path=\"App/App.csproj\" />\n  <Project Path=\"Core.Tests/Core.Tests.csproj\" />\n</Solution>\n");
                Write(root, "Core/Core.csproj", ProjectXml(reference: null, testProject: false));
                Write(root, "App/App.csproj", ProjectXml("../Core/Core.csproj", testProject: false));
                Write(root, "Core.Tests/Core.Tests.csproj", ProjectXml("../Core/Core.csproj", testProject: true));
                Write(root, "Core/Core.cs", Replace.Replace("{0}", "Core", StringComparison.Ordinal));
                Write(root, "App/App.cs", Replace.Replace("{0}", "App", StringComparison.Ordinal));
                Write(root, "Core.Tests/Fake.cs", Replace.Replace("{0}", "Fake", StringComparison.Ordinal));

                var restore = await ProcessRunner.RunAsync("dotnet", new[] { "restore", Path.Combine(root, "Three.slnx") }, TextWriter.Null, cancellation).ConfigureAwait(true);
                Assert.Equal(0, restore);

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(Path.Combine(root, "Three.slnx"), previousPath: null, output, error, cancellation).ConfigureAwait(true);

                Assert.True(exit == 0, "sites failed: " + error);
                var listing = output.ToString();
                Assert.Contains("Core/Core.cs", listing, StringComparison.Ordinal);
                Assert.Contains("App/App.cs", listing, StringComparison.Ordinal);
                Assert.DoesNotContain("Core.Tests/", listing, StringComparison.Ordinal);
                Assert.Equal(2, listing.Split('\n').Count(line => line.StartsWith("site\tlisted\t", StringComparison.Ordinal)));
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

        private static string ProjectXml(string? reference, bool testProject)
        {
            var references = reference is null ? string.Empty : "  <ItemGroup>\n    <ProjectReference Include=\"" + reference + "\" />\n  </ItemGroup>\n";
            var testFlags = testProject ? "    <IsTestProject>true</IsTestProject>\n" : string.Empty;
            return "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n"
                + testFlags + "  </PropertyGroup>\n" + references
                + "  <ItemGroup>\n    <Analyzer Include=\"" + typeof(UggAnalyzer).Assembly.Location + "\" />\n  </ItemGroup>\n  <Import Project=\""
                + Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets") + "\" />\n</Project>\n";
        }

        private static void Write(string root, string relativePath, string content)
        {
            var path = Path.Combine(root, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? root);
            File.WriteAllText(path, content);
        }
    }
}
