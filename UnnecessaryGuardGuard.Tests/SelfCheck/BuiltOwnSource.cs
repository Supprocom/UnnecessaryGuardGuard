using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// A fresh copy of the repository's source, built once with UGG injected. Both checks of the lane read it: building and analyzing
    /// the same source a second time only to list its sites cost as much again.
    /// </summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class BuiltOwnSource : IAsyncLifetime, IDisposable
#pragma warning restore CA1515
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "ugg-self-" + Guid.NewGuid().ToString("N"));

        public int Exit { get; private set; }

        public string Report { get; private set; } = string.Empty;

        public string Errors { get; private set; } = string.Empty;

        internal List<ReportFinding> Findings { get; } = new();

        internal WorkspaceReport.SharedWorkspace Workspace { get; } = new();

        public async ValueTask InitializeAsync()
        {
            UnnecessaryGuardGuard.Tests.Targets.MsBuildRegistration.EnsureRegistered();
            SelfCheckLaneTests.CopySource(SelfCheckLaneTests.RepositoryRoot(), Root);
            TakeOutOtherAnalyzers(Root);
            LeaveOneFileOfTheTestProject(Root);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            using (await HeavyTestGate.AcquireAsync(CancellationToken.None).ConfigureAwait(false))
            {
                Exit = await ReportCommand.RunAsync(Path.Combine(Root, SelfCheckLaneTests.SolutionFile), inject: true, output, error, CancellationToken.None, Findings, Workspace).ConfigureAwait(false);
            }

            Report = output.ToString();
            Errors = error.ToString();
        }

        // Both checks judge only what UGG reports; the strict build judges what every other analyzer does. In the copy the other
        // analyzer packages, the SDK's analyzers and the code style are off: they cost more than UGG and nothing here reads them. Nothing here runs the copy's tests,
        // so they are not compiled ahead either.
        private static void TakeOutOtherAnalyzers(string root)
        {
            var projects = new List<string>(Directory.GetFiles(root, "*.csproj", SearchOption.AllDirectories));
            var properties = Path.Combine(root, "Directory.Build.props");
            projects.Add(properties);
            var removed = 0;
            foreach (var file in projects)
            {
                var text = File.ReadAllText(file);
                removed += AnalyzerPackage.Count(text);
                text = AnalyzerPackage.Replace(text, string.Empty);
                text = BannedList.Replace(text, string.Empty);
                File.WriteAllText(file, text.Replace("<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>", "<EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild><EnableNETAnalyzers>false</EnableNETAnalyzers><TestReadyToRun>false</TestReadyToRun>", StringComparison.Ordinal));
            }

            Assert.True(removed > 0 && File.ReadAllText(properties).Contains("<EnableNETAnalyzers>false</EnableNETAnalyzers>", StringComparison.Ordinal),
                "the copy still builds with the other analyzers: the project files no longer name them as expected");
        }

        private static readonly Regex AnalyzerPackage = new("<PackageReference Include=\"[^\"]*Analyzers?\"[^>]*/>", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

        private static readonly Regex BannedList = new("<AdditionalFiles Include=\"[^\"]*BannedSymbols\\.txt\"[^>]*/>", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

        // The test project stays in the copy and in the solution, with its project file and what that file names, so that the
        // build shows that the targets' errors about test projects (UGG9004, UGG9005) do not fire on ours. Its code is not for
        // that: in a test project UGG checks only for silent skips and swallowed exceptions, the site listing skips test projects,
        // and the full test suite is several times the size of the other projects. One small file that needs no other stands for it.
        private static void LeaveOneFileOfTheTestProject(string root)
        {
            var project = Path.Combine(root, "UnnecessaryGuardGuard.Tests");
            var kept = Path.Combine(project, "Cost", "SplitMix64.cs");
            Assert.True(File.Exists(kept), "the file that stands for the test project's code is not there: " + kept);
            foreach (var file in Directory.GetFiles(project, "*.cs", SearchOption.AllDirectories))
            {
                if (!string.Equals(file, kept, StringComparison.Ordinal))
                {
                    File.Delete(file);
                }
            }
        }

        public void Dispose()
        {
            Workspace.Dispose();
            SelfCheckLaneTests.TryDelete(Root);
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
