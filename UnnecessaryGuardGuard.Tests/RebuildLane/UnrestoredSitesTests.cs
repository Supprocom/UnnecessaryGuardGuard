using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// <c>ugg report --sites</c> on a project whose package was never restored: the compilation has unresolved types, so the findings are
    /// about a different program. The listing is still written, one line per project names the errors, and the exit code is 1.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class UnrestoredSitesTests
    {
        private const string Source = "using Newtonsoft.Json;\nnamespace N\n{\n    public static class G\n    {\n        public static string S(object o) => JsonConvert.SerializeObject(o);\n    }\n}\n";

        [Fact]
        public async Task AnUnrestoredProjectIsReportedAndFailsAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-unrestored-").FullName;
            try
            {
                await File.WriteAllTextAsync(Path.Combine(root, "One.slnx"), "<Solution>\n  <Project Path=\"A/A.csproj\" />\n</Solution>\n", cancellation).ConfigureAwait(true);
                Directory.CreateDirectory(Path.Combine(root, "A"));
                await File.WriteAllTextAsync(
                    Path.Combine(root, "A", "A.csproj"),
                    "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n  <ItemGroup>\n    <PackageReference Include=\"Newtonsoft.Json\" Version=\"13.0.3\" />\n  </ItemGroup>\n</Project>\n",
                    cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "A", "A.cs"), Source, cancellation).ConfigureAwait(true);

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(Path.Combine(root, "One.slnx"), previousPath: null, output, error, cancellation).ConfigureAwait(true);

                Assert.Equal(1, exit);
                var lines = error.ToString().Replace("\r", string.Empty, StringComparison.Ordinal).TrimEnd('\n').Split('\n');
                Assert.Equal(2, lines.Length);
                Assert.Equal("ugg report --sites: A: 1 unresolved reference error(s): CS0246 " + Path.Combine(root, "A", "A.cs") + ":1:7", lines[0]);
                Assert.Equal("UGG analysed a project whose references don't resolve; the findings are wrong. Restore and build it first. [draft text]", lines[1]);
                Assert.StartsWith("Narrowing sites", output.ToString(), StringComparison.Ordinal);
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
