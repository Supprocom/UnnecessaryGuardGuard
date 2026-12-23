using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary><c>ugg report --inject</c> builds in a temporary folder: the user's folder has the same files before and after.</summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportInjectFolderTests
    {
        private const string TwoGuards = "{ if (x < 0) throw new System.ArgumentException(); if (x < 0) throw new System.ArgumentException(); return x; }";

        private static readonly string[] BuildArgs = { "build", "Two.slnx", "-c", "Release" };

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task TheFolderIsTheSameAfterwardsAsync(bool builtBefore)
        {
            var cancellation = TestContext.Current.CancellationToken;
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            try
            {
                if (builtBefore)
                {
                    using var log = new StringWriter(CultureInfo.InvariantCulture);
                    Assert.True(await new DotnetProcess(log).RunAsync(root, BuildArgs, cancellation).ConfigureAwait(true) == 0, log.ToString());
                }

                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await ReportCommand.RunAsync(Path.Combine(root, "Two.slnx"), inject: true, output, error, cancellation).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Success, error.ToString() + output);
                Assert.Contains("UGG1001", output.ToString(), StringComparison.Ordinal);
                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Fact]
        public async Task AProjectWithItsOwnIntermediateFolderIsNotBuiltAsync()
        {
            var cancellation = TestContext.Current.CancellationToken;
            var root = await CreateAsync(libProperties: "<BaseIntermediateOutputPath>own-obj/</BaseIntermediateOutputPath>").ConfigureAwait(true);
            try
            {
                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await ReportCommand.RunAsync(Path.Combine(root, "Two.slnx"), inject: true, output, error, cancellation).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Findings, error.ToString() + output);
                Assert.Contains("ugg report --inject built nothing", error.ToString(), StringComparison.Ordinal);
                Assert.Contains("own-obj", error.ToString(), StringComparison.Ordinal);
                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        // Lib, and App that references it; neither references UGG.
        private static async Task<string> CreateAsync(string libProperties)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-inject-folder-").FullName;
            const string Project = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable>{0}</PropertyGroup>{1}</Project>";
            Directory.CreateDirectory(Path.Combine(root, "Lib"));
            Directory.CreateDirectory(Path.Combine(root, "App"));
            await File.WriteAllTextAsync(Path.Combine(root, "Lib", "Lib.csproj"), string.Format(CultureInfo.InvariantCulture, Project, libProperties, string.Empty), cancellation).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(root, "Lib", "Lib.cs"), "public static class Lib { public static int M(int x) " + TwoGuards + " }", cancellation).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(root, "App", "App.csproj"), string.Format(CultureInfo.InvariantCulture, Project, string.Empty, "<ItemGroup><ProjectReference Include=\"../Lib/Lib.csproj\" /></ItemGroup>"), cancellation).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(root, "App", "App.cs"), "public static class App { public static int M(int x) => Lib.M(x); }", cancellation).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(root, "Two.slnx"), "<Solution><Project Path=\"Lib/Lib.csproj\" /><Project Path=\"App/App.csproj\" /></Solution>", cancellation).ConfigureAwait(false);
            return root;
        }

        // Every folder and every file with its hash.
        private static List<string> Snapshot(string root) =>
            Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories)
                .Select(folder => Path.GetRelativePath(root, folder) + "/")
                .Concat(Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                    .Select(file => Path.GetRelativePath(root, file) + " " + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))))
                .OrderBy(entry => entry, StringComparer.Ordinal)
                .ToList();
    }
}
