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

        // What a project may set for itself and is moved into the temporary folder.
        [Theory]
        [InlineData("<OutputPath>out/</OutputPath>")]
        [InlineData("<OutDir>out2/</OutDir>")]
        [InlineData("<DocumentationFile>docs\\Lib.xml</DocumentationFile>")]
        [InlineData("<EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles><CompilerGeneratedFilesOutputPath>Generated</CompilerGeneratedFilesOutputPath>")]
        [InlineData("<GeneratePackageOnBuild>true</GeneratePackageOnBuild><PackageOutputPath>packages</PackageOutputPath>")]
        public async Task AProjectsOwnOutputPathIsMovedAsync(string libProperties)
        {
            var root = await CreateAsync(libProperties).ConfigureAwait(true);
            await AssertReportsAndLeavesTheFolderAsync(root, "Two.slnx").ConfigureAwait(true);
        }

        [Fact]
        public async Task TwoProjectsOfOneNameHaveTheirOwnFoldersAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            Directory.CreateDirectory(Path.Combine(root, "Other"));
            File.Copy(Path.Combine(root, "Lib", "Lib.csproj"), Path.Combine(root, "Other", "Lib.csproj"));
            File.Copy(Path.Combine(root, "Lib", "Lib.cs"), Path.Combine(root, "Other", "Lib.cs"));
            await File.WriteAllTextAsync(Path.Combine(root, "Two.slnx"), "<Solution><Project Path=\"Lib/Lib.csproj\" /><Project Path=\"Other/Lib.csproj\" /></Solution>", TestContext.Current.CancellationToken).ConfigureAwait(true);
            await AssertReportsAndLeavesTheFolderAsync(root, "Two.slnx").ConfigureAwait(true);
        }

        [Fact]
        public async Task ASolutionFilterInAnotherFolderIsReadAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            Directory.CreateDirectory(Path.Combine(root, "filters"));
            await File.WriteAllTextAsync(Path.Combine(root, "filters", "One.slnf"), "{ \"solution\": { \"path\": \"..\\\\Two.slnx\", \"projects\": [ \"Lib\\\\Lib.csproj\" ] } }", TestContext.Current.CancellationToken).ConfigureAwait(true);
            await AssertReportsAndLeavesTheFolderAsync(root, Path.Combine("filters", "One.slnf")).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnotherProjectsOutputFromTheUsersBuildIsReadAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            await ReferTheFileAsync(root).ConfigureAwait(true);
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var build = new[] { "build", "Lib/Lib.csproj", "-c", "Release" };
            Assert.True(await new DotnetProcess(log).RunAsync(root, build, TestContext.Current.CancellationToken).ConfigureAwait(true) == 0, log.ToString());
            await AssertReportsAndLeavesTheFolderAsync(root, "Two.slnx").ConfigureAwait(true);
        }

        [Fact]
        public async Task AnotherProjectsOutputThatIsMissingIsNamedAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            await ReferTheFileAsync(root).ConfigureAwait(true);
            await AssertBuildsNothingAsync(root, "Lib.dll").ConfigureAwait(true);
        }

        [Theory]
        [InlineData("<BaseIntermediateOutputPath>own-obj/</BaseIntermediateOutputPath>", "own-obj")]
        [InlineData("<RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>", "packages.lock.json")]
        public async Task WhatCannotBeMovedIsNotBuiltAsync(string libProperties, string named)
        {
            var root = await CreateAsync(libProperties).ConfigureAwait(true);
            await AssertBuildsNothingAsync(root, named).ConfigureAwait(true);
        }

        // UseArtifactsOutput=false, read where the SDK chooses obj, stands in for an SDK that ignores ArtifactsPath.
        [Fact]
        public async Task AnSdkThatIgnoresTheFolderIsNotBuiltWithAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(root, "Lib", "Directory.Build.props"), "<Project><PropertyGroup><UseArtifactsOutput>false</UseArtifactsOutput></PropertyGroup></Project>", TestContext.Current.CancellationToken).ConfigureAwait(true);
            await AssertBuildsNothingAsync(root, "would write to").ConfigureAwait(true);
        }

        [Fact]
        public async Task TheListingLeavesTheFolderAsItWasAsync()
        {
            var root = await CreateAsync(libProperties: string.Empty).ConfigureAwait(true);
            try
            {
                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await SitesReport.RunAsync(Path.Combine(root, "Two.slnx"), previousPath: null, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Success, error.ToString() + output);
                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        private static Task ReferTheFileAsync(string root) =>
            File.WriteAllTextAsync(
                Path.Combine(root, "App", "App.csproj"),
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>"
                    + "<ItemGroup><Reference Include=\"Lib\"><HintPath>../Lib/bin/Release/net10.0/Lib.dll</HintPath></Reference></ItemGroup></Project>",
                TestContext.Current.CancellationToken);

        private static async Task AssertReportsAndLeavesTheFolderAsync(string root, string solution)
        {
            try
            {
                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await ReportCommand.RunAsync(Path.Combine(root, solution), inject: true, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Success, error.ToString() + output);
                Assert.Contains("UGG1001", output.ToString(), StringComparison.Ordinal);
                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        private static async Task AssertBuildsNothingAsync(string root, string named)
        {
            try
            {
                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await ReportCommand.RunAsync(Path.Combine(root, "Two.slnx"), inject: true, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.True(exit == CommandLine.Findings, error.ToString() + output);
                Assert.Contains("ugg report --inject built nothing", error.ToString(), StringComparison.Ordinal);
                Assert.Contains(named, error.ToString(), StringComparison.Ordinal);
                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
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
