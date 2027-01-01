using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.RebuildLane;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>How the tests start <c>dotnet</c>.</summary>
    internal static class ChildDotnet
    {
        private const int ReasonLines = 20;
        private const int EndCharacters = 6000;

        // The lines of a diagnostic log that report an error or an SDK that did not resolve. A code alone is not one: properties such
        // as NoWarn hold codes too.
        private static readonly Regex Reported = new(
            @"(\berror\s+[A-Z]+\d+\s*:|\bErrors?:\s*[A-Z]+\d+\s*:|failed to resolve SDK)",
            RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
            TimeSpan.FromSeconds(1));

        private static readonly string[] ListSdksArguments = { "--list-sdks" };

        private static readonly string[] LocatorVariables = { "MSBUILD_EXE_PATH", "MSBuildExtensionsPath", "MSBuildSDKsPath" };

        // What sends a child dotnet, or its SDK resolver, to another installation than the one this run uses.
        private static readonly string[] OtherInstallationVariables =
        {
            "DOTNET_ROOT_X64", "DOTNET_ROOT_X86", "DOTNET_ROOT_ARM64", "DOTNET_ROOT(x86)",
            "DOTNET_MSBUILD_SDK_RESOLVER_CLI_DIR", "DOTNET_MSBUILD_SDK_RESOLVER_SDKS_DIR", "DOTNET_MSBUILD_SDK_RESOLVER_SDKS_VER",
        };

        private static readonly JsonSerializerOptions GlobalJsonOptions = new() { WriteIndented = true };

        /// <summary>
        /// Every <c>dotnet</c> the test process starts, the ones the CLI under test starts among them, inherits these: no MSBuild
        /// server, no MSBuild node that outlives its build, the compiler server of this test run (<see cref="TestCompilerServer"/>) and
        /// the SDK and host of the run (<see cref="UseTheRunningSdk"/>).
        /// Set before any test runs, so no build sees them change.
        /// </summary>
        [ModuleInitializer]
        internal static void UseNoBuildServer()
        {
            Environment.SetEnvironmentVariable("DOTNET_CLI_USE_MSBUILD_SERVER", "0");
            Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", "1");
            TestCompilerServer.Claim();
            UseTheRunningSdk();

            // What every dotnet start and restore would do over the network or on the side, and no test is about.
            Environment.SetEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1");
            Environment.SetEnvironmentVariable("DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE", "1");
            Environment.SetEnvironmentVariable("DOTNET_NOLOGO", "1");
            Environment.SetEnvironmentVariable("NuGetAudit", "false");
        }

        // A dotnet command takes its SDK from the global.json of its working directory or above, not of the project it is given. This
        // process therefore works in a folder that pins the running SDK, which every child without a working directory of its own
        // inherits, and finds the running host first on PATH.
        private static void UseTheRunningSdk()
        {
            var sdk = MsBuildRegistration.SdkDirectory;
            var pinned = Path.Combine(AppContext.BaseDirectory, "sdk-" + TestCompilerServer.SdkVersionFromDirectory(sdk));
            WriteSdkGlobalJson(pinned);
            Environment.CurrentDirectory = pinned;

            var root = Path.GetFullPath(Path.Combine(sdk, "..", ".."));
            Environment.SetEnvironmentVariable("PATH", root + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH"));
            Environment.SetEnvironmentVariable("DOTNET_ROOT", root);
            Environment.SetEnvironmentVariable("DOTNET_HOST_PATH", Path.Combine(root, OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet"));
            foreach (var name in OtherInstallationVariables)
            {
                Environment.SetEnvironmentVariable(name, null);
            }
        }

        /// <summary>
        /// The reasons a diagnostic log gives, each once, and how many more were left out; then the end of the output.
        /// </summary>
        internal static string FailureOf(string output)
        {
            var reasons = output.Split('\n').Where(static line => Reported.IsMatch(line)).Select(static line => line.Trim()).Distinct(StringComparer.Ordinal).ToList();
            var shown = string.Join("\n", reasons.Take(ReasonLines));
            var left = reasons.Count > ReasonLines ? "\n(" + (reasons.Count - ReasonLines).ToString(CultureInfo.InvariantCulture) + " more such lines left out)" : string.Empty;
            return shown + left + "\n...\n" + (output.Length <= EndCharacters ? output : output.Substring(output.Length - EndCharacters));
        }

        /// <summary>
        /// Why a restore that has just failed in <paramref name="workingDirectory"/> failed: it is run once more at diagnostic
        /// verbosity, beside the SDKs that are installed there and what MSBuildLocator's variables hold in this process.
        /// </summary>
        internal static async Task<string> WhyRestoreFailedAsync(string workingDirectory, string project, CancellationToken cancellationToken)
        {
            using var sdks = new StringWriter(CultureInfo.InvariantCulture);
            await new DotnetProcess(sdks).RunAsync(workingDirectory, ListSdksArguments, cancellationToken).ConfigureAwait(false);
            using var diagnostic = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await new DotnetProcess(diagnostic).RunAsync(workingDirectory, new[] { "restore", project, "-v:diag" }, cancellationToken).ConfigureAwait(false);
            var variables = string.Join("\n", LocatorVariables.Select(static name => name + "=" + Environment.GetEnvironmentVariable(name)));
            return sdks + variables + "\nRun again with -v:diag: exit " + exit.ToString(CultureInfo.InvariantCulture) + "\n" + FailureOf(diagnostic.ToString());
        }

        /// <summary>
        /// Writes a <c>global.json</c> pinning the running SDK version into <paramref name="directory"/> unless one already exists,
        /// so child <c>dotnet</c> commands run inside a temp workspace use the same SDK as the test runner's compiler server.
        /// </summary>
        internal static void WriteSdkGlobalJson(string directory)
        {
            var path = Path.Combine(directory, "global.json");
            if (File.Exists(path))
            {
                return;
            }

            Directory.CreateDirectory(directory);
            var version = TestCompilerServer.SdkVersionFromDirectory(MsBuildRegistration.SdkDirectory);
            var json = JsonSerializer.Serialize(new { sdk = new { version, rollForward = "disable" } }, GlobalJsonOptions);
            File.WriteAllText(path, json + Environment.NewLine);
        }

        /// <summary>Restores <paramref name="project"/> and fails the test with the exit code, all dotnet wrote and why.</summary>
        public static async Task RestoreAsync(string project, CancellationToken cancellationToken)
        {
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { "restore", project, "-v:normal" }, log, cancellationToken).ConfigureAwait(true);
            if (exit != 0)
            {
                var why = await WhyRestoreFailedAsync(Environment.CurrentDirectory, project, cancellationToken).ConfigureAwait(true);
                Assert.Fail("dotnet restore " + project + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + log + why);
            }
        }
    }
}
