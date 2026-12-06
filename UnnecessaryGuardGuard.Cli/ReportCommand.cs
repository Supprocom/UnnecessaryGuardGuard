using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// <c>ugg report</c> (spec 10.1): builds with the analyzer and prints every UGG finding by ID and by project, with
    /// UGG's share of the compile time. UGG errors don't fail the command.
    /// </summary>
    internal static class ReportCommand
    {
        /// <summary>The analyzer assembly's name in the compiler's analyzer report.</summary>
        public const string AnalyzerAssemblyName = "UnnecessaryGuardGuard";

        /// <summary>The arguments of the build: one SARIF file per project, set by a targets file the build imports at the end of the common targets.</summary>
        public static IReadOnlyList<string> BuildArguments(string path, string reportTargetsFile) => new List<string>
        {
            "build",
            path,
            "-c",
            "Release",
            "--no-incremental",
            "-v:d",
            "-clp:PerformanceSummary",
            "-p:ReportAnalyzer=true",
            "-p:TreatWarningsAsErrors=false",
            "-p:CustomAfterMicrosoftCommonTargets=" + reportTargetsFile,
        };

        /// <summary>
        /// The text of the targets file that gives each project its own SARIF file in <paramref name="directory"/>. One
        /// <c>-p:ErrorLog</c> for a whole solution would make every project overwrite the same file.
        /// </summary>
        public static string ReportTargets(string directory) => ReportTargets(directory, injectAnalyzerPath: null, injectTargetsPath: null);

        /// <summary>
        /// The same file for a code base that doesn't reference UGG: with the analyzer assembly and UGG's targets file given, it adds
        /// the analyzer as an <c>Analyzer</c> item and imports the targets, as the package's assets would.
        /// </summary>
        public static string ReportTargets(string directory, string? injectAnalyzerPath, string? injectTargetsPath) =>
            "<Project>"
            + (injectAnalyzerPath is null || injectTargetsPath is null
                ? string.Empty
                : "<ItemGroup><Analyzer Include=\"" + SecurityElement.Escape(injectAnalyzerPath) + "\" /></ItemGroup><Import Project=\"" + SecurityElement.Escape(injectTargetsPath) + "\" />")
            + "<PropertyGroup><ErrorLog>"
            + SecurityElement.Escape(directory.TrimEnd('/', '\\') + "/")
            + "$(MSBuildProjectName)" + SarifReader.FrameworkSeparator + "$(TargetFramework).sarif,version=2.1</ErrorLog></PropertyGroup></Project>";

        /// <summary>Runs the report and returns the exit code: 0 when the build ran, 1 when it produced no SARIF at all, 2 when the path doesn't exist.</summary>
        public static async Task<int> RunAsync(string path, bool inject, TextWriter output, TextWriter error, CancellationToken cancellationToken)
        {
            var full = Path.GetFullPath(path);
            if (!File.Exists(full) && !Directory.Exists(full))
            {
                await error.WriteLineAsync("ugg report: not found: " + full).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            var work = Path.Combine(Path.GetTempPath(), "ugg-report-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            var targetsFile = Path.Combine(work, "ugg-report.targets");
            var logFile = Path.Combine(work, "build.log");
            var analyzerPath = Path.Combine(AppContext.BaseDirectory, "UnnecessaryGuardGuard.dll");
            var uggTargets = Path.Combine(AppContext.BaseDirectory, "inject", "UnnecessaryGuardGuard.targets");
            if (inject && !(File.Exists(analyzerPath) && File.Exists(uggTargets)))
            {
                await error.WriteLineAsync("ugg report --inject: the analyzer or its targets file is missing beside the tool: " + analyzerPath + ", " + uggTargets).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            await File.WriteAllTextAsync(targetsFile, inject ? ReportTargets(work, analyzerPath, uggTargets) : ReportTargets(work), cancellationToken).ConfigureAwait(false);

            int exitCode;
            using (var log = new StreamWriter(logFile, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
            {
                exitCode = await ProcessRunner.RunAsync("dotnet", BuildArguments(full, targetsFile), log, cancellationToken).ConfigureAwait(false);
            }

            var sarifFiles = Directory.GetFiles(work, "*.sarif");
            if (sarifFiles.Length == 0)
            {
                await error.WriteLineAsync(string.Format(
                    CultureInfo.InvariantCulture,
                    "ugg report: the build (exit code {0}) wrote no SARIF file. Its log is {1}",
                    exitCode,
                    logFile)).ConfigureAwait(false);
                return CommandLine.Findings;
            }

            var findings = await ReadFindingsAsync(sarifFiles, cancellationToken).ConfigureAwait(false);
            var dialHits = await ReadDialHitsAsync(sarifFiles, cancellationToken).ConfigureAwait(false);
            var log2 = await File.ReadAllTextAsync(logFile, cancellationToken).ConfigureAwait(false);
            var lines = ReportFormatter.Format(
                findings,
                BuildLogParser.AnalyzerTimes(log2, AnalyzerAssemblyName),
                BuildLogParser.CoreCompileMilliseconds(log2),
                dialHits);
            foreach (var line in lines)
            {
                await output.WriteLineAsync(line).ConfigureAwait(false);
            }

            await WriteUnreportedAsync(full, output, cancellationToken).ConfigureAwait(false);
            await output.WriteLineAsync(string.Format(
                CultureInfo.InvariantCulture,
                "Build exit code {0} (UGG errors fail the build; the report is report-only).",
                exitCode)).ConfigureAwait(false);
            Directory.Delete(work, recursive: true);
            return CommandLine.Success;
        }

        private static async Task WriteUnreportedAsync(string path, TextWriter output, CancellationToken cancellationToken)
        {
            try
            {
                var counts = await UnreportedGuardsReport.CollectAsync(path, cancellationToken).ConfigureAwait(false);
                foreach (var line in ReportFormatter.FormatUnreported(counts))
                {
                    await output.WriteLineAsync(line).ConfigureAwait(false);
                }
            }
            catch (InvalidOperationException problem)
            {
                await output.WriteLineAsync("Guards by the principle that 0.1.0 does not report yet: not counted (" + problem.Message + ").").ConfigureAwait(false);
            }
        }

        private static async Task<IReadOnlyDictionary<string, string>> ReadDialHitsAsync(IEnumerable<string> sarifFiles, CancellationToken cancellationToken)
        {
            var hits = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var file in sarifFiles.OrderBy(f => f, StringComparer.Ordinal))
            {
                if (SarifReader.DialHits(await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false)) is { } text)
                {
                    hits[SarifReader.ProjectOf(file)] = text;
                }
            }

            return hits;
        }

        private static async Task<IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>> ReadFindingsAsync(
            IEnumerable<string> sarifFiles,
            CancellationToken cancellationToken)
        {
            var byProject = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
            foreach (var file in sarifFiles.OrderBy(f => f, StringComparer.Ordinal))
            {
                var counts = SarifReader.CountUggFindings(await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false));
                var project = SarifReader.ProjectOf(file);
                if (!byProject.TryGetValue(project, out var total))
                {
                    total = new Dictionary<string, int>(StringComparer.Ordinal);
                    byProject.Add(project, total);
                }

                foreach (var pair in counts)
                {
                    total[pair.Key] = total.TryGetValue(pair.Key, out var count) ? count + pair.Value : pair.Value;
                }
            }

            return byProject.ToDictionary(pair => pair.Key, pair => (IReadOnlyDictionary<string, int>)pair.Value, StringComparer.Ordinal);
        }
    }
}
