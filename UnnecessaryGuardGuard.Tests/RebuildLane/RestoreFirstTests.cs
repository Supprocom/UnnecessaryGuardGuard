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
    /// <c>ugg report --sites</c> restores first (the build step); a restore that fails stops it with a message and exit code 1, not a
    /// workspace failure (exit 2) after the fact.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class RestoreFirstTests
    {
        private const string LibProject =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n  </PropertyGroup>\n</Project>\n";

        private const string Source = "public static class G\n{\n    public static int Zero(int x)\n    {\n        if (x < 0)\n        {\n            return 0;\n        }\n\n        return x;\n    }\n}\n";

        [Fact]
        public async Task AFailedRestoreStopsTheListingWithTheMessageAndExitCodeOneAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-restore-fail-").FullName;
            try
            {
                Harness.ChildDotnet.WriteSdkGlobalJson(root);
                var project = LibProject.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Ugg.Does.Not.Exist.Anywhere\" Version=\"9.9.9\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal);
                await File.WriteAllTextAsync(Path.Combine(root, "F.csproj"), project, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "G.cs"), Source, cancellation).ConfigureAwait(true);

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(Path.Combine(root, "F.csproj"), previousPath: null, output, error, cancellation).ConfigureAwait(true);

                Assert.Equal(1, exit);
                Assert.Contains("The restore failed; the listing is incomplete.", error.ToString(), StringComparison.Ordinal);
                Assert.DoesNotContain("site\tlisted\t", output.ToString(), StringComparison.Ordinal);
            }
            finally
            {
                Delete(root);
            }
        }

        private static void Delete(string root)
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
