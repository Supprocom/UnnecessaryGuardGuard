using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// A fresh copy of the repository's source, built once with UGG injected. Both checks of the lane read it: building and analyzing
    /// the same source a second time only to list its sites cost as much again.
    /// </summary>
    public sealed class BuiltOwnSource : IAsyncLifetime
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "ugg-self-" + Guid.NewGuid().ToString("N"));

        public int Exit { get; private set; }

        public string Report { get; private set; } = string.Empty;

        public string Errors { get; private set; } = string.Empty;

        internal List<ReportFinding> Findings { get; } = new();

        public async ValueTask InitializeAsync()
        {
            UnnecessaryGuardGuard.Tests.Targets.MsBuildRegistration.EnsureRegistered();
            SelfCheckLaneTests.CopySource(SelfCheckLaneTests.RepositoryRoot(), Root);
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);
            Exit = await ReportCommand.RunAsync(Path.Combine(Root, SelfCheckLaneTests.SolutionFile), inject: true, output, error, CancellationToken.None, Findings).ConfigureAwait(false);
            Report = output.ToString();
            Errors = error.ToString();
        }

        public ValueTask DisposeAsync()
        {
            SelfCheckLaneTests.TryDelete(Root);
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>
    /// UGG runs on its own source: a fresh copy of the repository's source is built with UGG injected, and no project may
    /// report anything but the UGG0001 summary. Run alone with --filter-trait "Lane=SelfCheck".
    /// </summary>
    [Trait("Lane", "SelfCheck")]
    [Trait("Slow", "true")]
    public sealed class SelfCheckLaneTests : IClassFixture<BuiltOwnSource>
    {
        internal const string SolutionFile = "UnnecessaryGuardGuard.slnx";
        private const string SummaryId = "UGG0001";

        private static readonly string[] SkippedFolders = { "bin", "obj", ".git", ".claude" };

        private readonly BuiltOwnSource _source;

        public SelfCheckLaneTests(BuiltOwnSource source) => _source = source;

        [Fact]
        public void UggReportsNothingOnItsOwnSource()
        {
            var findings = _source.Findings;
            var report = _source.Report;
            Assert.True(_source.Exit == 0, "ugg report did not run: " + _source.Errors + report);
            Assert.True(findings.Count > 0 || report.Contains("none", StringComparison.Ordinal), "the report has no findings section: " + report);
            var current = SelfCheckBaseline.EntriesOf(findings.Where(finding => !string.Equals(finding.Id, SummaryId, StringComparison.Ordinal)), _source.Root);
            var infos = findings.Count(finding => !SelfCheckBaseline.IsErrorOrWarning(finding) && !string.Equals(finding.Id, SummaryId, StringComparison.Ordinal));
            TestContext.Current.TestOutputHelper?.WriteLine("Infos on UGG's own source (not failed): " + infos.ToString(CultureInfo.InvariantCulture)
                + "; Errors and Warnings: " + current.Count.ToString(CultureInfo.InvariantCulture) + " (" + SelfCheckBaseline.CountsPerId(current) + ")");

            // The ratchet: SelfCheckBaseline.txt lists what is still reported; delete the baseline mechanism when the file is empty (our gate only, not a UGG feature).
            var baseline = SelfCheckBaseline.ReadEntries(Path.Combine(RepositoryRoot(), "UnnecessaryGuardGuard.Tests", "SelfCheck", SelfCheckBaseline.FileName));
            var problems = SelfCheckBaseline.Compare(baseline, current);
            Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems) + Environment.NewLine + "Infos not failed: " + infos.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// No cut is silent: on UGG's own source every place a dial was hit (`ugg report --sites` dial rows) names the dial, the limit in force
        /// and its ugg_limit_* setting, and the listing runs (exit 0): a depth cut is an Info row, not a failure.
        /// </summary>
        [Fact]
        public async Task EveryCutOnItsOwnSourceIsListedWithItsCapAndSettingAsync()
        {
            using var output = new StringWriter(CultureInfo.InvariantCulture);
            using var error = new StringWriter(CultureInfo.InvariantCulture);

            // The fixture has restored and built this copy.
            var exit = await SitesReport.RunAsync(Path.Combine(_source.Root, SolutionFile), previousPath: null, output, error, TestContext.Current.CancellationToken, build: false).ConfigureAwait(true);

            Assert.True(exit == 0, "ugg report --sites did not run: " + error);
            var cuts = AssertEveryCutNamesItsLimit(output.ToString());
            TestContext.Current.TestOutputHelper?.WriteLine("Dial rows on UGG's own source: " + cuts.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Fails unless <paramref name="listing"/> is a whole listing (its first line states as many sites as it has rows, so an empty
        /// one is told apart from a listing that never ran) and every dial row names the limit in force and its setting. Returns the dial rows.
        /// </summary>
        internal static int AssertEveryCutNamesItsLimit(string listing)
        {
            var lines = listing.Split('\n').Select(static line => line.TrimEnd('\r')).ToList();
            var rows = lines.Where(static line => line.StartsWith("site\t", StringComparison.Ordinal)).Select(static line => line.Split('\t')).ToList();
            var sites = rows.Count(static row => !string.Equals(row[1], "mark", StringComparison.Ordinal));
            Assert.StartsWith("Narrowing sites", lines[0], StringComparison.Ordinal);
            Assert.EndsWith(": " + sites.ToString(CultureInfo.InvariantCulture), lines[0], StringComparison.Ordinal);
            var cuts = rows.Where(static row => row.Length > 4 && string.Equals(row[4], "dial", StringComparison.Ordinal)).ToList();
            foreach (var row in cuts)
            {
                Assert.Contains("the limit in force is ", row[8], StringComparison.Ordinal);
                Assert.Contains("(ugg_limit_", row[8], StringComparison.Ordinal);
            }

            return cuts.Count;
        }

        internal static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, SolutionFile)))
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? throw new InvalidOperationException("The repository root (the folder with " + SolutionFile + ") is not above " + AppContext.BaseDirectory);
        }

        internal static void CopySource(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var file in Directory.GetFiles(from))
            {
                File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
            }

            foreach (var directory in Directory.GetDirectories(from).Where(d => !SkippedFolders.Contains(Path.GetFileName(d), StringComparer.Ordinal)))
            {
                CopySource(directory, Path.Combine(to, Path.GetFileName(directory)));
            }
        }

        internal static void TryDelete(string path)
        {
            try
            {
                Directory.Delete(path, recursive: true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
