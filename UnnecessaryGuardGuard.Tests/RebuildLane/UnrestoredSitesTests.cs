using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;
using UnnecessaryGuardGuard.Tests.Harness;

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

        private const string GeneratorProject = "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>netstandard2.0</TargetFramework>\n    <LangVersion>latest</LangVersion>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n  <ItemGroup>\n    <PackageReference Include=\"Microsoft.CodeAnalysis.CSharp\" Version=\"4.14.0\" PrivateAssets=\"all\" />\n  </ItemGroup>\n</Project>\n";

        private const string GeneratorSource = "using Microsoft.CodeAnalysis;\n[Generator]\npublic sealed class ThingGenerator : IIncrementalGenerator\n{\n    public void Initialize(IncrementalGeneratorInitializationContext context)\n        => context.RegisterPostInitializationOutput(output => output.AddSource(\"Thing.g.cs\", \"namespace Gen { public sealed class Thing { public static int Max => 10; } }\"));\n}\n";

        private const string AppProject = "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n  <ItemGroup>\n    <ProjectReference Include=\"../Gen/Gen.csproj\" OutputItemType=\"Analyzer\" ReferenceOutputAssembly=\"false\" />\n  </ItemGroup>\n</Project>\n";

        private const string AppSource = "namespace N\n{\n    public static class G\n    {\n        public static int Zero(int x)\n        {\n            if (x < 0)\n            {\n                return 0;\n            }\n\n            return Gen.Thing.Max + x;\n        }\n    }\n}\n";

        [Fact]
        public async Task AGeneratedTypeResolvesOnlyAfterTheBuildStepAsync()
        {
            var withoutBuild = await RunGeneratorFixtureAsync(build: false).ConfigureAwait(true);
            Assert.Equal(1, withoutBuild.Exit);
            Assert.Contains("ugg report --sites: App: 1 compiler error(s) the build does not have: CS0103 ", withoutBuild.Error, StringComparison.Ordinal);
            Assert.EndsWith("UGG analysed a project whose compilation has errors the build does not have; the findings are wrong. Restore and build it first.\n", withoutBuild.Error.Replace("\r", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);

            var withBuild = await RunGeneratorFixtureAsync(build: true).ConfigureAwait(true);
            Assert.True(withBuild.Exit == 0, "with the build step: exit " + withBuild.Exit + ", stderr: " + withBuild.Error);
            Assert.Equal(string.Empty, withBuild.Error);
            Assert.Contains("site\tlisted\tApp/App.cs:7:13\tUGG3103\t", withBuild.Output, StringComparison.Ordinal);
        }

        private static async Task<(int Exit, string Output, string Error)> RunGeneratorFixtureAsync(bool build)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-generated-").FullName;
            try
            {
                ChildDotnet.WriteSdkGlobalJson(root);
                Directory.CreateDirectory(Path.Combine(root, "Gen"));
                Directory.CreateDirectory(Path.Combine(root, "App"));
                await File.WriteAllTextAsync(Path.Combine(root, "Two.slnx"), "<Solution>\n  <Project Path=\"Gen/Gen.csproj\" />\n  <Project Path=\"App/App.csproj\" />\n</Solution>\n", cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "Gen", "Gen.csproj"), GeneratorProject, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "Gen", "ThingGenerator.cs"), GeneratorSource, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "App", "App.csproj"), AppProject, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "App", "App.cs"), AppSource, cancellation).ConfigureAwait(true);
                // The build step restores by itself; without it the project is restored here, so that only the build is missing.
                if (!build)
                {
                    await ChildDotnet.RestoreAsync(Path.Combine(root, "Two.slnx"), cancellation).ConfigureAwait(true);
                }

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(Path.Combine(root, "Two.slnx"), previousPath: null, output, error, cancellation, build).ConfigureAwait(true);
                return (exit, output.ToString(), error.ToString());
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
                catch (UnauthorizedAccessException)
                {
                    // Windows keeps the built generator's DLL while this process has it loaded; it stays in the temp folder.
                }
            }
        }

        [Fact]
        public async Task TheBuildStepRestoresARestorableProjectAsync()
        {
            var (exit, _, error) = await RunUnrestoredAsync(build: true).ConfigureAwait(true);
            Assert.True(exit == 0, "exit " + exit + ", stderr: " + error);
            Assert.Equal(string.Empty, error);
        }

        [Fact]
        public async Task AnUnrestoredProjectIsReportedAndFailsAsync()
        {
            var (exit, output, error) = await RunUnrestoredAsync(build: false).ConfigureAwait(true);
            var root = RootOf(error);
            Assert.Equal(1, exit);
            var lines = error.Replace("\r", string.Empty, StringComparison.Ordinal).TrimEnd('\n').Split('\n');
            Assert.Equal(2, lines.Length);
            Assert.Equal("ugg report --sites: A: 2 compiler error(s) the build does not have: CS0246 " + Path.Combine(root, "A", "A.cs") + ":1:7, CS0103 " + Path.Combine(root, "A", "A.cs") + ":6:45", lines[0]);
            Assert.Equal("UGG analysed a project whose compilation has errors the build does not have; the findings are wrong. Restore and build it first.", lines[1]);
            Assert.StartsWith("Narrowing sites", output, StringComparison.Ordinal);
        }

        private static string RootOf(string error)
        {
            const string Marker = "CS0246 ";
            var start = error.IndexOf(Marker, StringComparison.Ordinal) + Marker.Length;
            var end = error.IndexOf(Path.DirectorySeparatorChar + Path.Combine("A", "A.cs"), start, StringComparison.Ordinal);
            return error.Substring(start, end - start);
        }

        private static async Task<(int Exit, string Output, string Error)> RunUnrestoredAsync(bool build)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-unrestored-").FullName;
            try
            {
                ChildDotnet.WriteSdkGlobalJson(root);
                await File.WriteAllTextAsync(Path.Combine(root, "One.slnx"), "<Solution>\n  <Project Path=\"A/A.csproj\" />\n</Solution>\n", cancellation).ConfigureAwait(true);
                Directory.CreateDirectory(Path.Combine(root, "A"));
                await File.WriteAllTextAsync(
                    Path.Combine(root, "A", "A.csproj"),
                    "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n  <ItemGroup>\n    <PackageReference Include=\"Newtonsoft.Json\" Version=\"13.0.3\" />\n  </ItemGroup>\n</Project>\n",
                    cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "A", "A.cs"), Source, cancellation).ConfigureAwait(true);

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await SitesReport.RunAsync(Path.Combine(root, "One.slnx"), previousPath: null, output, error, cancellation, build).ConfigureAwait(true);
                return (exit, output.ToString(), error.ToString());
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
