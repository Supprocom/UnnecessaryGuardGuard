using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.MSBuild;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// What the workspace of <c>ugg report --sites</c> hands the analyzer: the project's own options. With the injected targets and
    /// no analyzer among the project's analyzers, UGG9002 is reported; in locked mode it fails the design-time build and the compilation loses its nullable context.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class SitesWorkspaceOptionsTests
    {
        private const string Project =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n"
            + "    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n</Project>\n";

        private static readonly string[] TinyExpected = { "T failures=0 nullable=Enable" };

        private static readonly string[] OwnExpected =
        {
            "UnnecessaryGuardGuard failures=0 nullable=Enable",
            "UnnecessaryGuardGuard.Cli failures=0 nullable=Enable",
            "UnnecessaryGuardGuard.Tests failures=0 nullable=Enable",
        };

        [Fact]
        public async Task ATinyProjectIsLoadedWithItsNullableContextAndWithoutAFailureAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-sites-options-").FullName;
            try
            {
                var project = Path.Combine(root, "T.csproj");
                await File.WriteAllTextAsync(project, Project, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "T.cs"), "public static class T { }\n", cancellation).ConfigureAwait(true);
                var restore = await ProcessRunner.RunAsync("dotnet", new[] { "restore", project }, TextWriter.Null, cancellation).ConfigureAwait(true);
                Assert.Equal(0, restore);

                var seen = await OpenAsync(project, cancellation).ConfigureAwait(true);

                TestContext.Current.SendDiagnosticMessage(string.Join("; ", seen));
                Assert.Equal(TinyExpected, seen);
            }
            finally
            {
                TryDelete(root);
            }
        }

        [Fact]
        public async Task TheThreeProjectsOfUggItselfAreLoadedWithTheirNullableContextAndWithoutAFailureAsync()
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var solution = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard.slnx");

            var seen = await OpenAsync(solution, cancellation).ConfigureAwait(true);

            TestContext.Current.SendDiagnosticMessage(string.Join("; ", seen));
            Assert.Equal(OwnExpected, seen.OrderBy(line => line, StringComparer.Ordinal).ToArray());
        }

        // MSBuild types stay out of the test methods so the locator has registered before they load.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<IReadOnlyList<string>> OpenAsync(string path, CancellationToken cancellation)
        {
            var (targetsFile, properties) = SitesReport.WorkspaceSetup();
            try
            {
                using var workspace = MSBuildWorkspace.Create(properties);
                var solution = path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
                    ? (await workspace.OpenProjectAsync(path, progress: null, cancellation).ConfigureAwait(false)).Solution
                    : await workspace.OpenSolutionAsync(path, progress: null, cancellation).ConfigureAwait(false);
                var failures = workspace.Diagnostics.Count(d => d.Kind == WorkspaceDiagnosticKind.Failure);
                return solution.Projects
                    .Select(project => string.Create(
                        CultureInfo.InvariantCulture,
                        $"{project.Name} failures={failures} nullable={(project.CompilationOptions as CSharpCompilationOptions)?.NullableContextOptions}"))
                    .ToList();
            }
            finally
            {
                if (targetsFile is not null)
                {
                    File.Delete(targetsFile);
                }
            }
        }

        private static void TryDelete(string root)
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
