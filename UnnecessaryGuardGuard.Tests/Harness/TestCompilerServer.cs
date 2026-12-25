using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

[assembly: AssemblyFixture(typeof(UnnecessaryGuardGuard.Tests.Harness.TestCompilerServer))]

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// One compiler server for a test run, under a pipe name of its own, so that the builds the tests start load and compile UGG once and not
    /// each anew. It is shut down when the run ends. A test process started by a test uses its parent's and leaves it running.
    /// </summary>
#pragma warning disable CA1515 // xUnit creates it, so it has to be public.
    public sealed class TestCompilerServer : IAsyncDisposable
#pragma warning restore CA1515
    {
        // The MSBuild property the compiler task takes the pipe name from; an environment variable gives it to every build.
        private const string PipeName = "SharedCompilationId";

        private static string? _own;

        internal static void Claim()
        {
            if (Environment.GetEnvironmentVariable(PipeName) is not null)
            {
                return;
            }

            _own = "ugg-tests-" + Environment.ProcessId.ToString(CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N");
            Environment.SetEnvironmentVariable(PipeName, _own);
            Environment.SetEnvironmentVariable("UseSharedCompilation", "true");
        }

        public async ValueTask DisposeAsync()
        {
            if (_own is null)
            {
                return;
            }

            var server = Path.Combine(MsBuildRegistration.SdkDirectory, "Roslyn", "bincore", "VBCSCompiler.dll");
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { server, "-shutdown", "-pipename:" + _own }, log, CancellationToken.None).ConfigureAwait(false);
            if (exit != 0)
            {
                throw new InvalidOperationException("The compiler server of the test run did not shut down (exit " + exit.ToString(CultureInfo.InvariantCulture) + "):\n" + log);
            }
        }
    }
}
