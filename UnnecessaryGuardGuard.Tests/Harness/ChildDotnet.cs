using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>How the tests start <c>dotnet</c>.</summary>
    internal static class ChildDotnet
    {
        private const int ReasonLines = 20;
        private const int EndCharacters = 6000;
        private static readonly Regex Code = new(@"\bMSB\d{4}\b", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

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

        /// <summary>
        /// What a failed dotnet run wrote that says why: every line with an MSBuild code, which a restore that fails without an error
        /// only writes at diagnostic verbosity, then the end of the output.
        /// </summary>
        internal static string FailureOf(string output)
        {
            var reasons = output.Split('\n').Where(static line => Code.IsMatch(line)).Distinct(StringComparer.Ordinal).Take(ReasonLines);
            return string.Join("\n", reasons) + "\n...\n" + (output.Length <= EndCharacters ? output : output.Substring(output.Length - EndCharacters));
        }

        /// <summary>Restores <paramref name="project"/> and fails the test with the exit code and everything dotnet wrote, stderr included.</summary>
        public static async Task RestoreAsync(string project, CancellationToken cancellationToken)
        {
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { "restore", project, "-v:diag" }, log, cancellationToken).ConfigureAwait(true);
            Assert.True(exit == 0, "dotnet restore " + project + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + FailureOf(log.ToString()));
        }
    }
}
