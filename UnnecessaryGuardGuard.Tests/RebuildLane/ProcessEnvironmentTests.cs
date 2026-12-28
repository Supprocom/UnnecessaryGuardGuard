using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// The report commands run inside the test host beside other tests, so none of them may change the environment of the
    /// process: a parallel <c>dotnet build</c> inherits it, and a flip of UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP between two
    /// builds of the same code makes the second one run CoreCompile again (RunAnalyzers changes).
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ProcessEnvironmentTests
    {
        private const string Source = "namespace N;\npublic static class G\n{\n    public static int Zero(int x)\n    {\n        if (x < 0)\n        {\n            return 0;\n        }\n\n        return x;\n    }\n}\n";

        [Fact]
        public async Task SitesNeverSetsTheChildExecSkipVariableInTheProcessAsync()
        {
            var seen = await ObserveAsync(restore: false, command: (root, output, error, cancellation) =>
                SitesReport.RunAsync(Path.Combine(root, "One.csproj"), previousPath: null, output, error, cancellation)).ConfigureAwait(true);
            Assert.False(seen, "UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP was set in the test process while ugg report --sites ran.");
        }

        [Fact]
        public async Task TheWorkspaceReportNeverSetsTheChildExecSkipVariableInTheProcessAsync()
        {
            // The workspace report does not build, so the folder is restored for it; the two commands below restore with their own build.
            var seen = await ObserveAsync(restore: true, command: async (root, output, error, cancellation) =>
            {
                var empty = new HashSet<string>(StringComparer.Ordinal);
                await WorkspaceReport.AnalyzeAsync(Path.Combine(root, "One.csproj"), inject: false, empty, empty, cancellation).ConfigureAwait(false);
                return 0;
            }).ConfigureAwait(true);
            Assert.False(seen, "UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP was set in the test process while the workspace report ran.");
        }

        [Fact]
        public async Task TheReportCommandNeverSetsTheChildExecSkipVariableInTheProcessAsync()
        {
            var seen = await ObserveAsync(restore: false, command: (root, output, error, cancellation) =>
                ReportCommand.RunAsync(Path.Combine(root, "One.csproj"), inject: false, output, error, cancellation)).ConfigureAwait(true);
            Assert.False(seen, "UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP was set in the test process while ugg report ran.");
        }

        // Runs the command on a one-project folder, restored first if asked, and reports whether the variable was ever "1" in this process meanwhile.
        private static async Task<bool> ObserveAsync(bool restore, Func<string, StringWriter, StringWriter, CancellationToken, Task<int>> command)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-env-").FullName;
            try
            {
                ChildDotnet.WriteSdkGlobalJson(root);
                await File.WriteAllTextAsync(Path.Combine(root, "One.csproj"), ProjectXml(), cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "G.cs"), Source, cancellation).ConfigureAwait(true);
                if (restore)
                {
                    await ChildDotnet.RestoreAsync(Path.Combine(root, "One.csproj"), cancellation).ConfigureAwait(true);
                }

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var seen = false;
                using var stop = new CancellationTokenSource();
                var watcher = Task.Run(
                    () =>
                    {
                        while (!stop.IsCancellationRequested)
                        {
                            if (string.Equals(Environment.GetEnvironmentVariable(WorkspaceReport.ChildExecSkipVariable), "1", StringComparison.Ordinal))
                            {
                                seen = true;
                            }

                            Thread.Sleep(1);
                        }
                    },
                    CancellationToken.None);
                await command(root, output, error, cancellation).ConfigureAwait(true);
                await stop.CancelAsync().ConfigureAwait(true);
                await watcher.ConfigureAwait(true);
                return seen;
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

        private static string ProjectXml() =>
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <Nullable>enable</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n  </PropertyGroup>\n"
            + "  <ItemGroup>\n    <Analyzer Include=\"" + typeof(UggAnalyzer).Assembly.Location + "\" />\n  </ItemGroup>\n  <Import Project=\""
            + Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets") + "\" />\n</Project>\n";
    }
}
