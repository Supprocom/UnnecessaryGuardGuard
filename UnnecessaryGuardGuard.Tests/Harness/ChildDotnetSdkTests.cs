using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.RebuildLane;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>A child <c>dotnet</c> of a test runs the SDK of the test run, whatever else is installed.</summary>
    public sealed class ChildDotnetSdkTests
    {
        private static readonly string[] VersionArguments = { "--version" };

        // A start info or a start that names dotnet itself, and so goes past the helpers that leave out MSBuildLocator's variables.
        private static readonly Regex OwnStart = new(
            @"(ProcessStartInfo(\s+\w+\s*=\s*new)?|Process\.Start)\s*\(\s*""dotnet""",
            RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
            TimeSpan.FromSeconds(1));

        [Fact]
        public async Task DotnetStartedInAFreshSolutionFolderIsTheRunningSdkAsync()
        {
            var root = Directory.CreateTempSubdirectory("ugg-sdk-").FullName;
            try
            {
                ChildDotnet.WriteSdkGlobalJson(root);
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await new DotnetProcess(log).RunAsync(root, VersionArguments, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.True(exit == 0, log.ToString());
                Assert.Equal(RunningVersion(), LastLine(log.ToString()));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        [Fact]
        public async Task DotnetStartedWithoutAWorkingDirectoryIsTheRunningSdkAsync()
        {
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", VersionArguments, log, TestContext.Current.CancellationToken).ConfigureAwait(true);

            Assert.True(exit == 0, log.ToString());
            Assert.Equal(RunningVersion(), LastLine(log.ToString()));
        }

        [Fact]
        public void NoTestMakesItsOwnStartOfDotnet()
        {
            var tests = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard.Tests");
            var own = new List<string>();
            foreach (var file in Directory.EnumerateFiles(tests, "*.cs", SearchOption.AllDirectories))
            {
                if (OwnStart.IsMatch(File.ReadAllText(file)))
                {
                    own.Add(file);
                }
            }

            Assert.Empty(own);
        }

        private static string RunningVersion() => TestCompilerServer.SdkVersionFromDirectory(MsBuildRegistration.SdkDirectory);

        private static string LastLine(string output) => output.Split('\n').Select(static line => line.Trim()).Last(static line => line.Length > 0);
    }
}
