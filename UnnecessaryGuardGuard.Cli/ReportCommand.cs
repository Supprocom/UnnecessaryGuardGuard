using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// <c>ugg report</c> (spec 10.1): builds with the analyzer and prints every UGG finding by ID and by project, with
    /// UGG's share of the compile time. Projects the build does not reach are analyzed in process. UGG errors don't fail the command.
    /// </summary>
    internal static class ReportCommand
    {
        /// <summary>The analyzer assembly's name in the compiler's analyzer report.</summary>
        public const string AnalyzerAssemblyName = "UnnecessaryGuardGuard";

        // What --inject sets over the project's own settings, so that they cannot keep UGG from running: analyzers on, and the
        // generated editorconfig that carries the build properties and marks the Compile items.
        private static readonly string[] InjectedProperties =
        {
            "-p:RunAnalyzers=true",
            "-p:RunAnalyzersDuringBuild=true",
            "-p:GenerateMSBuildEditorConfigFile=true",
        };

        /// <summary>The arguments of the build: one SARIF file per project, set by a targets file the build imports at the end of the common targets.</summary>
        public static IReadOnlyList<string> BuildArguments(string path, string reportTargetsFile) => BuildArguments(path, reportTargetsFile, inject: false);

        /// <summary>The same arguments; with <paramref name="inject"/>, also what a project's settings cannot switch off.</summary>
        public static IReadOnlyList<string> BuildArguments(string path, string reportTargetsFile, bool inject) => new List<string>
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
            "-p:" + WorkspaceReport.ChildExecSkipVariable + "=0",
            "-p:CustomAfterMicrosoftCommonTargets=" + reportTargetsFile,
        }.Concat(inject ? InjectedProperties : Array.Empty<string>()).ToList();

        /// <summary>
        /// The text of the targets file that gives each project its own SARIF file in <paramref name="directory"/>. One
        /// <c>-p:ErrorLog</c> for a whole solution would make every project overwrite the same file.
        /// </summary>
        public static string ReportTargets(string directory) => ReportTargets(directory, injectAnalyzerPath: null, injectTargetsPath: null);

        /// <summary>
        /// The same file for a code base that doesn't reference UGG: with the analyzer assembly and UGG's targets file given, it adds
        /// the analyzer as an <c>Analyzer</c> item, imports the targets, and sets <c>UnnecessaryGuardGuardNarrowingLocked=true</c>.
        /// </summary>
        public static string ReportTargets(string directory, string? injectAnalyzerPath, string? injectTargetsPath)
        {
            var folder = SecurityElement.Escape(directory.TrimEnd('/', '\\') + "/");
            var compilation = ProjectNames.Key + SarifReader.FrameworkSeparator + "$(TargetFramework)";
            return "<Project>"
                + (injectAnalyzerPath is null || injectTargetsPath is null
                    ? string.Empty
                    : "<ItemGroup><Analyzer Include=\"" + SecurityElement.Escape(injectAnalyzerPath) + "\" /></ItemGroup>"
                        + "<Import Project=\"" + SecurityElement.Escape(injectTargetsPath) + "\" />"
                        + "<ItemGroup><CompilerVisibleProperty Include=\"UnnecessaryGuardGuardInjectedLock\" /></ItemGroup>"
                        + "<PropertyGroup><UnnecessaryGuardGuardInjectedLock Condition=\"'$(UnnecessaryGuardGuardNarrowingLocked)' != 'true'\">true</UnnecessaryGuardGuardInjectedLock>"
                        + "<UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked></PropertyGroup>"
                        + "<Target Name=\"UnnecessaryGuardGuardForceInjectedLock\" BeforeTargets=\"GenerateMSBuildEditorConfigFileShouldRun;CoreCompile\"><PropertyGroup><UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked></PropertyGroup></Target>")
                + "<PropertyGroup><ErrorLog>" + folder + compilation + ".sarif,version=2.1</ErrorLog></PropertyGroup>"
                + "<Target Name=\"UnnecessaryGuardGuardProjectPath\" BeforeTargets=\"CoreCompile\"><WriteLinesToFile File=\"" + folder + compilation + ProjectNames.PathExtension
                + "\" Lines=\"$([MSBuild]::Escape($(MSBuildProjectFullPath)))\" Overwrite=\"true\" /></Target></Project>";
        }

        /// <summary>Runs the report (when <paramref name="collectedFindings"/> is given, every finding of every project is also added to it; when <paramref name="sharedWorkspace"/> is given, the opened workspace is retained in it for reuse) and returns the exit code: 0 when the build or workspace ran and its only build errors are UGG diagnostics, 1 when nothing could be analyzed, UGG checked no project or the build failed with an error that is not a UGG diagnostic, 2 when the path doesn't exist.</summary>
        public static async Task<int> RunAsync(
            string path,
            bool inject,
            TextWriter output,
            TextWriter error,
            CancellationToken cancellationToken,
            List<ReportFinding>? collectedFindings = null,
            WorkspaceReport.SharedWorkspace? sharedWorkspace = null)
        {
            var full = Path.GetFullPath(path);
            if (!File.Exists(full) && !Directory.Exists(full))
            {
                await error.WriteLineAsync("ugg report: not found: " + full).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            var analyzerPath = Path.Combine(AppContext.BaseDirectory, "UnnecessaryGuardGuard.dll");
            var uggTargets = Path.Combine(AppContext.BaseDirectory, "inject", "UnnecessaryGuardGuard.targets");
            if (inject && !(File.Exists(analyzerPath) && File.Exists(uggTargets)))
            {
                await error.WriteLineAsync("ugg report --inject: the analyzer or its targets file is missing beside the tool: " + analyzerPath + ", " + uggTargets).ConfigureAwait(false);
                return CommandLine.UsageError;
            }

            var work = Path.Combine(Path.GetTempPath(), "ugg-report-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            var targetsFile = Path.Combine(work, "ugg-report.targets");
            await File.WriteAllTextAsync(targetsFile, inject ? ReportTargets(work, analyzerPath, uggTargets) : ReportTargets(work), cancellationToken).ConfigureAwait(false);
            return await BuildAndReportAsync(full, inject, work, output, error, collectedFindings, sharedWorkspace, cancellationToken).ConfigureAwait(false);
        }

        // The build, the analysis in the tool and the report, in the work folder.
        private static async Task<int> BuildAndReportAsync(
            string full,
            bool inject,
            string work,
            TextWriter output,
            TextWriter error,
            List<ReportFinding>? collectedFindings,
            WorkspaceReport.SharedWorkspace? sharedWorkspace,
            CancellationToken cancellationToken)
        {
            var targetsFile = Path.Combine(work, "ugg-report.targets");
            var logFile = Path.Combine(work, "build.log");
            var exitCode = await RunBuildAsync(full, targetsFile, logFile, inject, cancellationToken).ConfigureAwait(false);
            var sarifFiles = Directory.GetFiles(work, "*.sarif");
            if (await RefuseOnEmptySarifAsync(sarifFiles, exitCode, logFile, error, cancellationToken).ConfigureAwait(false) is { } refused)
            {
                return refused;
            }
            var (buildFindings, unreportedByCompilation, unreportedByProject) = await ReadSarifReportsAsync(sarifFiles, cancellationToken).ConfigureAwait(false);
            var buildLog = await File.ReadAllTextAsync(logFile, cancellationToken).ConfigureAwait(false);
            WorkspaceAnalysisResult? workspaceResult;
            try
            {
                (workspaceResult, _) = await TryAnalyzeWorkspaceAsync(full, inject, sarifFiles, buildFindings, unreportedByCompilation, unreportedByProject, buildLog, error, sharedWorkspace, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception problem) when (problem is WorkspaceLoadException or WorkspaceIncompleteException)
            {
                return await WriteWorkspaceFailureAsync(problem, error).ConfigureAwait(false);
            }

            if (sarifFiles.Length == 0 && (workspaceResult is null || workspaceResult.AnalyzedProjects.Count == 0))
            {
                await error.WriteLineAsync(string.Format(
                    CultureInfo.InvariantCulture,
                    "ugg report: the build (exit code {0}) wrote no SARIF file. Its log is {1}",
                    exitCode,
                    logFile)).ConfigureAwait(false);
                return CommandLine.Findings;
            }

            var found = workspaceResult is null ? buildFindings : buildFindings.Concat(workspaceResult.Findings).ToList();
            var builtProjects = sarifFiles.Select(ProjectNames.Of).Distinct(StringComparer.Ordinal).ToList();
            var labels = ProjectNames.Labels(
                builtProjects.Concat(found.Select(finding => finding.Project)).Concat(workspaceResult?.Projects.Keys ?? Enumerable.Empty<string>()),
                File.Exists(full) ? Path.GetDirectoryName(full) ?? full : full);
            collectedFindings?.AddRange(found.Select(finding => finding with { Project = labels[finding.Project] }));
            var otherErrors = await WriteReportOutputAsync(output, found, workspaceResult, builtProjects, labels, buildLog, exitCode).ConfigureAwait(false);
            Directory.Delete(work, recursive: true);
            return otherErrors > 0 ? CommandLine.Findings : CommandLine.Success;
        }

        /// <summary>
        /// The refusal when the build left a SARIF file empty, before any SARIF is read. A build that failed (a non-zero exit code) is refused as
        /// a failed build: its exit code, the empty file and its log. A build that succeeded and still left an empty file (the compile stopped
        /// while it wrote it) is refused as an empty SARIF file. Returns the findings exit code, or null when no file is empty. A failed build
        /// whose SARIF files are all complete is not refused: a project may raise UGG's findings to errors, which fails the build on purpose, and the report says when it is incomplete.
        /// </summary>
        internal static async Task<int?> RefuseOnEmptySarifAsync(IEnumerable<string> sarifFiles, int exitCode, string logFile, TextWriter error, CancellationToken cancellationToken)
        {
            foreach (var file in sarifFiles.OrderBy(f => f, StringComparer.Ordinal))
            {
                var text = await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false);
                if (text.Trim().Length == 0)
                {
                    await error.WriteLineAsync(string.Format(
                        CultureInfo.InvariantCulture,
                        exitCode != 0
                            ? "ugg report: the build failed (exit code {1}) and left the SARIF file {0} empty, so no findings were read. Its log is {2}"
                            : "ugg report: the SARIF file {0} is empty although the build (exit code {1}) did not fail: the compile stopped before it finished writing it, so the findings are incomplete. Its log is {2}",
                        file,
                        exitCode,
                        logFile)).ConfigureAwait(false);
                    return CommandLine.Findings;
                }
            }

            return null;
        }

        // A project the workspace could not load exits 2; a listing that cannot be complete (restore, property query) exits 1.
        private static async Task<int> WriteWorkspaceFailureAsync(Exception problem, TextWriter error)
        {
            var failures = problem is WorkspaceIncompleteException incomplete ? incomplete.Failures : ((WorkspaceLoadException)problem).Failures;
            foreach (var failure in failures)
            {
                await error.WriteLineAsync(failure).ConfigureAwait(false);
            }

            return problem is WorkspaceIncompleteException ? CommandLine.Findings : CommandLine.UsageError;
        }

        /// <summary>Reads every UGG and UGGO finding from the SARIF files a report build wrote.</summary>
        internal static async Task<IReadOnlyList<ReportFinding>> ReadSarifFindingsAsync(IEnumerable<string> sarifFiles, CancellationToken cancellationToken) =>
            (await ReadSarifReportsAsync(sarifFiles, cancellationToken).ConfigureAwait(false)).Findings;

        /// <summary>Reads every UGG and UGGO finding and any unreported-guard counts carried on <c>UGG0001</c> from the SARIF files a report build wrote.</summary>
        internal static async Task<(IReadOnlyList<ReportFinding> Findings, IReadOnlyDictionary<string, UnreportedGuards> UnreportedByCompilation, IReadOnlyDictionary<string, UnreportedGuards> UnreportedByProject)> ReadSarifReportsAsync(
            IEnumerable<string> sarifFiles,
            CancellationToken cancellationToken)
        {
            var findings = new List<ReportFinding>();
            var byCompilation = new Dictionary<string, UnreportedGuards>(StringComparer.Ordinal);
            var byProject = new Dictionary<string, UnreportedGuards>(StringComparer.Ordinal);
            foreach (var file in sarifFiles.OrderBy(f => f, StringComparer.Ordinal))
            {
                var json = await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false);
                var project = ProjectNames.Of(file);
                var (fileFindings, unreported) = SarifReader.ReadReport(json, project);
                findings.AddRange(fileFindings);
                if (unreported is { } counts)
                {
                    byCompilation[ProjectNames.CompilationOf(file)] = counts;
                    byProject.TryAdd(project, counts);
                }
            }

            return (findings, byCompilation, byProject);
        }

        /// <summary>
        /// The build step of <c>ugg report</c> for a command that reads the workspace afterwards (<c>--sites</c>): the same <c>dotnet build</c> (so a
        /// project is restored and its source generators are built before the workspace opens). Returns its exit code; what a failed build leaves
        /// unresolved is judged afterwards by <see cref="CompilationErrors"/>.
        /// </summary>
        internal static async Task<int> BuildOnlyAsync(string fullPath, CancellationToken cancellationToken)
        {
            var work = Path.Combine(Path.GetTempPath(), "ugg-build-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(work);
            try
            {
                var targetsFile = Path.Combine(work, "ugg-report.targets");
                await File.WriteAllTextAsync(targetsFile, ReportTargets(work), cancellationToken).ConfigureAwait(false);
                var logFile = Path.Combine(work, "build.log");
                var exitCode = await RunBuildAsync(fullPath, targetsFile, logFile, inject: false, cancellationToken).ConfigureAwait(false);
                if (exitCode != 0)
                {
                    var log = await File.ReadAllTextAsync(logFile, cancellationToken).ConfigureAwait(false);
                    var restoreErrors = BuildErrorLine.Matches(log).Cast<Match>()
                        .Where(match => match.Groups["code"].Value.StartsWith("NU", StringComparison.Ordinal))
                        .Select(match => match.Value)
                        .Distinct(StringComparer.Ordinal)
                        .ToList();
                    if (restoreErrors.Count > 0)
                    {
                        restoreErrors.Insert(0, "The restore failed; the listing is incomplete.");
                        throw new WorkspaceIncompleteException(restoreErrors);
                    }
                }

                return exitCode;
            }
            finally
            {
                Directory.Delete(work, recursive: true);
            }
        }

        private static async Task<int> RunBuildAsync(string fullPath, string targetsFile, string logFile, bool inject, CancellationToken cancellationToken)
        {
            // The variable is for the build's own children (a project that runs another dotnet build); the build's projects get it as the property =0 (BuildArguments).
            var childEnvironment = new Dictionary<string, string>(StringComparer.Ordinal) { [WorkspaceReport.ChildExecSkipVariable] = "1" };
            using var log = new StreamWriter(logFile, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return await ProcessRunner.RunAsync("dotnet", BuildArguments(fullPath, targetsFile, inject), log, cancellationToken, childEnvironment, ProcessRunner.FolderOf(fullPath)).ConfigureAwait(false);
        }

        private static async Task<(WorkspaceAnalysisResult? Result, string? Problem)> TryAnalyzeWorkspaceAsync(
            string fullPath,
            bool inject,
            string[] sarifFiles,
            IReadOnlyList<ReportFinding> buildFindings,
            IReadOnlyDictionary<string, UnreportedGuards> unreportedByCompilation,
            IReadOnlyDictionary<string, UnreportedGuards> unreportedByProject,
            string buildLog,
            TextWriter error,
            WorkspaceReport.SharedWorkspace? sharedWorkspace,
            CancellationToken cancellationToken)
        {
            var reachedCompilations = new HashSet<string>(sarifFiles.Select(ProjectNames.CompilationOf), StringComparer.Ordinal);
            var reachedProjects = new HashSet<string>(sarifFiles.Select(ProjectNames.Of), StringComparer.Ordinal);
            HashSet<string>? analyzersOffProjects = inject ? null : UncheckedProjects.SwitchedOffPaths(buildLog);
            try
            {
                var result = await WorkspaceReport.AnalyzeAsync(
                    fullPath,
                    inject,
                    reachedCompilations,
                    reachedProjects,
                    cancellationToken,
                    error,
                    buildFindings,
                    sharedWorkspace,
                    unreportedByCompilation,
                    unreportedByProject,
                    analyzersOffProjects).ConfigureAwait(false);
                return (result, null);
            }
            catch (InvalidOperationException problem)
            {
                return (null, problem.Message);
            }
        }

        // "error CS0029:" (coded) or "error :" (uncoded). NonBacktracking: no timeout is needed; lookarounds are not available, so the UGG code is filtered after the match.
        private static readonly Regex BuildErrorLine = new(@"\berror (?<code>[A-Za-z]+\d+)? ?:[^\r\n]*", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.NonBacktracking);

        /// <summary>The report's "incomplete" line, or null when the build is complete: incomplete when a non-UGG error line exists, or the build exit code is non-zero and no UGG error line explains it.</summary>
        internal static string? IncompleteBuildLine(int exitCode, string buildLog)
        {
            var other = new HashSet<string>(StringComparer.Ordinal);
            var uggLines = 0;
            foreach (Match match in BuildErrorLine.Matches(buildLog))
            {
                if (match.Groups["code"].Value.StartsWith("UGG", StringComparison.Ordinal))
                {
                    uggLines++;
                }
                else
                {
                    other.Add(match.Value);
                }
            }

            if (other.Count > 0)
            {
                return string.Format(CultureInfo.InvariantCulture, "The build failed with {0} error(s) that are not UGG diagnostics; the findings above are incomplete.", other.Count);
            }

            return exitCode != 0 && uggLines == 0
                ? string.Format(CultureInfo.InvariantCulture, "The build exited with code {0} and wrote no error line; the findings above are incomplete.", exitCode)
                : null;
        }

        /// <summary>The analyzer, the exception and its message, and the syntax it crashed on, from the compiler's analyzer-exception message.</summary>
        internal static string CrashSummary(string message)
        {
            var lines = message.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
            var first = lines.Count > 0 ? lines[0] : message;
            var node = lines.FirstOrDefault(line => line.StartsWith("SyntaxNode:", StringComparison.Ordinal) || line.StartsWith("Symbol:", StringComparison.Ordinal));
            return node is null ? first : first + " (" + node + ")";
        }

        private static async Task<int> WriteReportOutputAsync(
            TextWriter output,
            IReadOnlyList<ReportFinding> everything,
            WorkspaceAnalysisResult? workspaceResult,
            IReadOnlyList<string> builtProjects,
            IReadOnlyDictionary<string, string> labels,
            string buildLog,
            int exitCode)
        {
            var crashes = everything.Where(f => f.IsAnalyzerCrash).ToList();
            var combined = everything.Where(f => !f.IsAnalyzerCrash).ToList();
            var (byProject, dialHits, limits) = TallyFindings(combined);
            var notChecked = UncheckedProjects.Find(workspaceResult?.Projects, builtProjects, combined, buildLog).Labelled(labels);
            var lines = ReportFormatter.Format(
                Labelled(byProject, labels),
                BuildLogParser.AnalyzerTimes(buildLog, AnalyzerAssemblyName),
                BuildLogParser.CoreCompileMilliseconds(buildLog),
                Labelled(dialHits, labels),
                workspaceResult?.AnalyzedProjects.Select(project => labels[project]).ToHashSet(StringComparer.Ordinal),
                Labelled(limits, labels),
                notChecked);
            foreach (var line in lines)
            {
                await output.WriteLineAsync(line).ConfigureAwait(false);
            }

            await output.WriteLineAsync(string.Format(
                CultureInfo.InvariantCulture,
                "Build exit code {0} (the report is report-only).",
                exitCode)).ConfigureAwait(false);
            var incomplete = IncompleteBuildLine(exitCode, buildLog);
            if (incomplete is not null)
            {
                await output.WriteLineAsync(incomplete).ConfigureAwait(false);
            }

            var unfinished = await WriteIncompleteLinesAsync(output, crashes.ConvertAll(crash => crash with { Project = labels[crash.Project] }), combined).ConfigureAwait(false);
            return notChecked.AnyChecked && incomplete is null && crashes.Count == 0 && unfinished == 0 ? 0 : 1;
        }

        // The same entries under what the user reads for each project.
        private static Dictionary<string, TValue> Labelled<TValue>(IReadOnlyDictionary<string, TValue> byProject, IReadOnlyDictionary<string, string> labels) =>
            byProject.ToDictionary(pair => labels[pair.Key], pair => pair.Value, StringComparer.Ordinal);

        // The lines that say the findings are incomplete because UGG crashed or a dial stopped it; returns how many methods a dial stopped.
        private static async Task<int> WriteIncompleteLinesAsync(TextWriter output, List<ReportFinding> crashes, List<ReportFinding> combined)
        {
            foreach (var crash in crashes)
            {
                await output.WriteLineAsync("UGG analyzer crash in " + crash.Project + ": " + CrashSummary(crash.Message)).ConfigureAwait(false);
            }

            if (crashes.Count > 0)
            {
                await output.WriteLineAsync(string.Format(
                    CultureInfo.InvariantCulture,
                    "UGG crashed on {0} method(s); the findings are incomplete.",
                    crashes.Count)).ConfigureAwait(false);
            }

            var unfinished = combined.Sum(finding => SarifReader.UnfinishedFromMessage(finding.Message));
            if (unfinished > 0)
            {
                await output.WriteLineAsync(UnnecessaryGuardGuard.Overrides.Finish.CouldNotFinish(unfinished)).ConfigureAwait(false);
            }

            return unfinished;
        }

        private static (IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> Counts, IReadOnlyDictionary<string, string> DialHits, IReadOnlyDictionary<string, string> Limits) TallyFindings(
            IEnumerable<ReportFinding> findings)
        {
            var byProject = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
            var dialHits = new Dictionary<string, string>(StringComparer.Ordinal);
            var limits = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var finding in findings)
            {
                if (!byProject.TryGetValue(finding.Project, out var counts))
                {
                    counts = new Dictionary<string, int>(StringComparer.Ordinal);
                    byProject.Add(finding.Project, counts);
                }

                counts[finding.Id] = counts.TryGetValue(finding.Id, out var count) ? count + 1 : 1;
                if (SarifReader.DialHitsFromMessage(finding.Message) is { } hits)
                {
                    dialHits[finding.Project] = hits;
                }

                if (SarifReader.LimitsFromMessage(finding.Message) is { } resolved)
                {
                    limits[finding.Project] = resolved;
                }
            }

            var readOnlyCounts = byProject.ToDictionary(pair => pair.Key, pair => (IReadOnlyDictionary<string, int>)pair.Value, StringComparer.Ordinal);
            return (readOnlyCounts, dialHits, limits);
        }
    }
}
