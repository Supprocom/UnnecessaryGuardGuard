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
    /// report anything but the UGG0001 summary. Run alone with --filter-trait "Lane=SelfCheck". The packing step also runs
    /// <c>Lane=Packing</c>, which fails on a non-empty self-baseline (the baseline is for development only).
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

                var exit = await ReportCommand.RunAsync(Path.Combine(target, SolutionFile), inject: true, output, error, TestContext.Current.CancellationToken).ConfigureAwait(true);

                var report = output.ToString();
                Assert.True(exit == 0, "ugg report did not run: " + error + report);
                var ids = FindingIds(report);
                Assert.True(ids.Count > 0 || report.Contains("none", StringComparison.Ordinal), "the report has no findings section: " + report);
                var found = ids.Where(id => !string.Equals(id, SummaryId, StringComparison.Ordinal)).ToList();
                Assert.True(found.Count == 0, "UGG reports on its own source (" + string.Join(", ", found) + "):" + Environment.NewLine + report);
            }
            finally
            {
                TryDelete(target);
            }
        }

        /// <summary>The IDs of the "Findings by ID" block of a report: lines of the form "  UGG1234: 5".</summary>
        internal static List<string> FindingIds(string report)
        {
            var ids = new List<string>();
            foreach (var line in report.Split('\n'))
            {
                var text = line.TrimEnd();
                var colon = text.IndexOf(':', StringComparison.Ordinal);
                if (text.StartsWith("  UGG", StringComparison.Ordinal) && colon == 9 && text.Skip(colon + 1).All(c => c == ' ' || char.IsAsciiDigit(c)))
                {
                    ids.Add(text.Substring(2, 7));
                }
            }

            return ids;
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
