using System;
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
    /// A project whose design-time build fails (the way the workspace builds it) but whose normal build works: every command that
    /// loads a workspace stops with exit code 2 and says so, and reports nothing from the compilation it would have been left with.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class WorkspaceFailureTests
    {
        private const string Refusal = "design-time build refused on purpose";

        private const string Prefix = "ugg: the project could not be loaded as the compiler builds it: ";

        private const string Project =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n"
            + "    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n"
            + "  <Target Name=\"RefuseTheDesignTimeBuild\" BeforeTargets=\"CoreCompile\" Condition=\"'$(DesignTimeBuild)' == 'true'\">\n"
            + "    <Error Text=\"" + Refusal + "\" />\n  </Target>\n</Project>\n";

        private const string Source = "public static class G\n{\n    public static int Zero(int x)\n    {\n        if (x < 0)\n        {\n            return 0;\n        }\n\n        return x;\n    }\n}\n";

        [Fact]
        public async Task TheListingStopsWithExitCodeTwoAndTheMessageAsync()
        {
            using var folder = await CreateAsync().ConfigureAwait(true);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);

            var exit = await SitesReport.RunAsync(folder.Project, previousPath: null, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

            Assert.Equal(2, exit);
            Assert.Contains(Prefix, error.ToString(), StringComparison.Ordinal);
            Assert.Contains(Refusal, error.ToString(), StringComparison.Ordinal);
            Assert.DoesNotContain("site\tlisted\t", output.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheInjectedReportStopsWithExitCodeTwoAndTheMessageAsync()
        {
            using var folder = await CreateAsync().ConfigureAwait(true);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);

            var exit = await ReportCommand.RunAsync(folder.Project, inject: true, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

            Assert.Equal(2, exit);
            Assert.Contains(Prefix, error.ToString(), StringComparison.Ordinal);
            Assert.Contains(Refusal, error.ToString(), StringComparison.Ordinal);
            Assert.DoesNotContain("Findings by ID", output.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheProofRunStopsWithExitCodeTwoAndTheMessageAsync()
        {
            using var folder = await CreateAsync().ConfigureAwait(true);
            var solution = Path.Combine(folder.Root, "F.slnx");
            await File.WriteAllTextAsync(solution, "<Solution>\n  <Project Path=\"F.csproj\" />\n</Solution>\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var progress = new StringWriter(CultureInfo.InvariantCulture);

            var exit = await ProveCommand.RunAsync(solution, new ProveOptions(SkipDeletionTest: true), output, runner: null, progress, TestContext.Current.CancellationToken).ConfigureAwait(true);

            Assert.Equal(2, exit);
            Assert.Contains(Prefix, progress.ToString() + output.ToString(), StringComparison.Ordinal);
            Assert.Contains(Refusal, progress.ToString() + output.ToString(), StringComparison.Ordinal);
            Assert.DoesNotContain("guard(s) proven", output.ToString(), StringComparison.Ordinal);
        }

        private static async Task<Folder> CreateAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var folder = new Folder(Directory.CreateTempSubdirectory("ugg-workspace-failure-").FullName);
            await File.WriteAllTextAsync(folder.Project, Project, cancellation).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(folder.Root, "G.cs"), Source, cancellation).ConfigureAwait(true);
            var restore = await ProcessRunner.RunAsync("dotnet", new[] { "restore", folder.Project }, TextWriter.Null, cancellation).ConfigureAwait(true);
            Assert.Equal(0, restore);
            return folder;
        }

        private sealed class Folder : IDisposable
        {
            public Folder(string root)
            {
                Root = root;
            }

            public string Root { get; }

            public string Project => Path.Combine(Root, "F.csproj");

            public void Dispose()
            {
                try
                {
                    Directory.Delete(Root, recursive: true);
                }
                catch (IOException)
                {
                }
            }
        }
    }
}
