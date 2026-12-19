using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// UGG runs on its own source: a fresh copy of the repository's source is built with UGG injected, and no project may
    /// report anything but the UGG0001 summary. Run alone with --filter-trait "Lane=SelfCheck".
    /// </summary>
    [Trait("Lane", "SelfCheck")]
    [Trait("Slow", "true")]
    public sealed class SelfCheckLaneTests
    {
        private const string SolutionFile = "UnnecessaryGuardGuard.slnx";
        private const string SummaryId = "UGG0001";

        private static readonly string[] SkippedFolders = { "bin", "obj", ".git", ".claude" };

        [Fact]
        public async Task UggReportsNothingOnItsOwnSourceAsync()
        {
            var target = Path.Combine(Path.GetTempPath(), "ugg-self-" + Guid.NewGuid().ToString("N"));
            try
            {
                CopySource(RepositoryRoot(), target);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                var findings = new List<ReportFinding>();

                var exit = await ReportCommand.RunAsync(Path.Combine(target, SolutionFile), inject: true, output, error, TestContext.Current.CancellationToken, findings).ConfigureAwait(true);

                var report = output.ToString();
                Assert.True(exit == 0, "ugg report did not run: " + error + report);
                Assert.True(findings.Count > 0 || report.Contains("none", StringComparison.Ordinal), "the report has no findings section: " + report);
                var current = SelfCheckBaseline.EntriesOf(findings.Where(finding => !string.Equals(finding.Id, SummaryId, StringComparison.Ordinal)), target);
                var infos = findings.Count(finding => !SelfCheckBaseline.IsErrorOrWarning(finding) && !string.Equals(finding.Id, SummaryId, StringComparison.Ordinal));
                TestContext.Current.TestOutputHelper?.WriteLine("Infos on UGG's own source (not failed): " + infos.ToString(CultureInfo.InvariantCulture)
                    + "; Errors and Warnings: " + current.Count.ToString(CultureInfo.InvariantCulture) + " (" + SelfCheckBaseline.CountsPerId(current) + ")");

                // The ratchet: SelfCheckBaseline.txt lists what is still reported; delete the baseline mechanism when the file is empty (our gate only, not a UGG feature).
                var baseline = SelfCheckBaseline.ReadEntries(Path.Combine(RepositoryRoot(), "UnnecessaryGuardGuard.Tests", "SelfCheck", SelfCheckBaseline.FileName));
                var problems = SelfCheckBaseline.Compare(baseline, current);
                Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems) + Environment.NewLine + "Infos not failed: " + infos.ToString(CultureInfo.InvariantCulture));
            }
            finally
            {
                TryDelete(target);
            }
        }

        /// <summary>
        /// No cut is silent: on UGG's own source every place a dial was hit (`ugg report --sites` dial rows) names the dial, the limit in force
        /// and its ugg_limit_* setting, and the listing runs (exit 0): a depth cut is an Info row, not a failure.
        /// </summary>
        [Fact]
        public async Task EveryCutOnItsOwnSourceIsListedWithItsCapAndSettingAsync()
        {
            UnnecessaryGuardGuard.Tests.Targets.MsBuildRegistration.EnsureRegistered();
            var target = Path.Combine(Path.GetTempPath(), "ugg-self-cuts-" + Guid.NewGuid().ToString("N"));
            try
            {
                CopySource(RepositoryRoot(), target);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                var exit = await SitesReport.RunAsync(Path.Combine(target, SolutionFile), previousPath: null, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                Assert.True(exit == 0, "ugg report --sites did not run: " + error);
                var rows = output.ToString().Split('\n').Where(line => line.StartsWith("site\t", StringComparison.Ordinal) && line.Split('\t').Length > 5 && string.Equals(line.Split('\t')[4], "dial", StringComparison.Ordinal)).ToList();
                TestContext.Current.TestOutputHelper?.WriteLine("Dial rows on UGG's own source: " + rows.Count.ToString(CultureInfo.InvariantCulture));
                foreach (var row in rows)
                {
                    var status = row.Split('\t')[8];
                    Assert.Contains("the limit in force is ", status, StringComparison.Ordinal);
                    Assert.Contains("(ugg_limit_", status, StringComparison.Ordinal);
                }
            }
            finally
            {
                TryDelete(target);
            }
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

        private static void CopySource(string from, string to)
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

        private static void TryDelete(string path)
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
