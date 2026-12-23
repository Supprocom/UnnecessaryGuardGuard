using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>How the tests start <c>dotnet</c>.</summary>
    internal static class ChildDotnet
    {
        /// <summary>
        /// Every <c>dotnet</c> the test process starts, the ones the CLI under test starts among them, inherits these: no MSBuild
        /// server and no MSBuild node that outlives its build. Set before any test runs, so no build sees them change.
        /// </summary>
        [ModuleInitializer]
        internal static void UseNoBuildServer()
        {
            Environment.SetEnvironmentVariable("DOTNET_CLI_USE_MSBUILD_SERVER", "0");
            Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", "1");
        }

        /// <summary>Restores <paramref name="project"/> and fails the test with the exit code and everything dotnet wrote, stderr included.</summary>
        public static async Task RestoreAsync(string project, CancellationToken cancellationToken)
        {
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { "restore", project, "-v:normal" }, log, cancellationToken).ConfigureAwait(true);
            Assert.True(exit == 0, "dotnet restore " + project + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + log);
        }
    }
}
