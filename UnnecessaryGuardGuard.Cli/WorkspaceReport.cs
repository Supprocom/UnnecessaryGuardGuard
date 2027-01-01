using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.MSBuild;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// Loads a solution or project with <see cref="MSBuildWorkspace"/>, wires project references from workspace compilations
    /// with the analyzed marker (spec 18), counts unreported guards (spec 2.2), and runs UGG in process over projects the build
    /// did not reach.
    /// </summary>
    internal static class WorkspaceReport
    {
        internal const string ChildExecSkipVariable = "UNNECESSARYGUARDGUARD_CHILD_EXEC_SKIP";
        private const string MarkerFileName = "__UggAnalyzedMarker.g.cs";

        // The package version the tool was built with: what the targets write as the marker's value and as their own version.
        private static readonly string PackageVersion = typeof(WorkspaceReport).Assembly.GetName().Version?.ToString(3)
            ?? throw new InvalidOperationException("The tool assembly has no version.");
        private static readonly string MarkerSource = "[assembly: System.Reflection.AssemblyMetadata(\"UnnecessaryGuardGuard.Analyzed\", \"" + PackageVersion + "\")]\n";

        private static readonly string[] PropertyArgs =
        {
            "-getProperty:TargetFramework",
            "-getProperty:UnnecessaryGuardGuardTargets",
            "-getProperty:IsPackable",
            "-getProperty:IsTestProject",
            "-getProperty:UnnecessaryGuardGuardNarrowingLocked",
            "-getProperty:TreatWarningsAsErrors",
            "-getProperty:WarningsAsErrors",
            "-getProperty:WarningsNotAsErrors",
        };

        /// <summary>
        /// Holds an opened <see cref="MSBuildWorkspace"/> and its prepared projects so a follow-up in-process command
        /// on the same solution can reuse the loaded solution without running MSBuild design-time evaluation again.
        /// </summary>
        internal sealed class SharedWorkspace : IDisposable
        {
            private IDisposable? _workspace;
            private string? _injectTargetsFile;

            public Solution? Solution { get; private set; }

            public string? TargetFile { get; private set; }

            public bool HasInjectedTargets { get; private set; }

            public bool TreatWarningsAsErrorsFalse { get; private set; }

            public IReadOnlyDictionary<ProjectId, PreparedWorkspaceProject>? PreparedProjects { get; private set; }

            public void Set(
                string targetFile,
                bool hasInjectedTargets,
                bool treatWarningsAsErrorsFalse,
                IDisposable workspace,
                Solution solution,
                string? injectTargetsFile,
                IReadOnlyDictionary<ProjectId, PreparedWorkspaceProject> preparedProjects)
            {
                Dispose();
                TargetFile = targetFile;
                HasInjectedTargets = hasInjectedTargets;
                TreatWarningsAsErrorsFalse = treatWarningsAsErrorsFalse;
                _workspace = workspace;
                _injectTargetsFile = injectTargetsFile;
                Solution = solution;
                PreparedProjects = preparedProjects;
            }

            public Solution? SolutionFor(string fullPath, bool inject) =>
                string.Equals(TargetFile, fullPath, StringComparison.Ordinal) && HasInjectedTargets == inject
                    ? Solution
                    : null;

            public Dictionary<string, string> CreateProperties(bool treatWarningsAsErrorsFalse) =>
                CreateWorkspaceProperties(treatWarningsAsErrorsFalse, _injectTargetsFile);

            public void Dispose()
            {
                _workspace?.Dispose();
                _workspace = null;
                Solution = null;
                PreparedProjects = null;
                TargetFile = null;
                HasInjectedTargets = false;
                TreatWarningsAsErrorsFalse = false;
                DeleteIfExists(_injectTargetsFile);
                _injectTargetsFile = null;
            }
        }

        public static async Task<WorkspaceAnalysisResult> AnalyzeAsync(
            string path,
            bool inject,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            CancellationToken cancellationToken,
            TextWriter? error = null,
            IReadOnlyList<ReportFinding>? buildFindings = null,
            SharedWorkspace? sharedWorkspace = null,
            IReadOnlyDictionary<string, UnreportedGuards>? sarifUnreportedByCompilation = null,
            IReadOnlyDictionary<string, UnreportedGuards>? sarifUnreportedByProject = null,
            IReadOnlySet<string>? analyzersOffProjects = null)
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            return await AnalyzeRegisteredAsync(
                path,
                inject,
                reachedCompilations,
                reachedProjects,
                error,
                buildFindings ?? Array.Empty<ReportFinding>(),
                sharedWorkspace,
                sarifUnreportedByCompilation ?? ImmutableDictionary<string, UnreportedGuards>.Empty,
                sarifUnreportedByProject ?? ImmutableDictionary<string, UnreportedGuards>.Empty,
                analyzersOffProjects ?? ImmutableHashSet<string>.Empty,
                cancellationToken).ConfigureAwait(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<WorkspaceAnalysisResult> AnalyzeRegisteredAsync(
            string path,
            bool inject,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            TextWriter? error,
            IReadOnlyList<ReportFinding> buildFindings,
            SharedWorkspace? sharedWorkspace,
            IReadOnlyDictionary<string, UnreportedGuards> sarifUnreportedByCompilation,
            IReadOnlyDictionary<string, UnreportedGuards> sarifUnreportedByProject,
            IReadOnlySet<string> analyzersOffProjects,
            CancellationToken cancellationToken)
        {
            var targetFile = ResolveTargetFile(path);
            var isProject = targetFile.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
            var injectFile = inject ? WriteInjectTargetsFile() : null;
            MSBuildWorkspace? workspace = null;
            try
            {
                var properties = CreateWorkspaceProperties(treatWarningsAsErrorsFalse: true, injectFile);
                var openProperties = new Dictionary<string, string>(properties, StringComparer.Ordinal) { [ChildExecSkipVariable] = "0" };
                workspace = MSBuildWorkspace.Create(openProperties);
                var solution = isProject
                    ? (await workspace.OpenProjectAsync(targetFile, progress: null, cancellationToken).ConfigureAwait(false)).Solution
                    : await workspace.OpenSolutionAsync(targetFile, progress: null, cancellationToken).ConfigureAwait(false);
                await WorkspaceLoadCheck.EnsureLoadedAsync(workspace.Diagnostics, error).ConfigureAwait(false);
                var (result, prepared) = await AnalyzeSolutionCoreAsync(
                    solution,
                    targetFile,
                    isProject,
                    inject,
                    properties,
                    reachedCompilations,
                    reachedProjects,
                    buildFindings,
                    sarifUnreportedByCompilation,
                    sarifUnreportedByProject,
                    analyzersOffProjects,
                    cancellationToken).ConfigureAwait(false);
                if (sharedWorkspace is not null)
                {
                    sharedWorkspace.Set(targetFile, injectFile is not null, treatWarningsAsErrorsFalse: true, workspace, solution, injectFile, prepared);
                    workspace = null;
                    injectFile = null;
                }

                return result;
            }
            finally
            {
                workspace?.Dispose();
                DeleteIfExists(injectFile);
            }
        }

        internal static Dictionary<string, string> CreateWorkspaceProperties(bool treatWarningsAsErrorsFalse, string? customTargetsFile)
        {
            var properties = new Dictionary<string, string>(StringComparer.Ordinal) { ["Configuration"] = "Release" };
            if (treatWarningsAsErrorsFalse)
            {
                properties["TreatWarningsAsErrors"] = "false";
            }

            if (customTargetsFile is not null)
            {
                properties["CustomAfterMicrosoftCommonTargets"] = customTargetsFile;
            }

            return properties;
        }

        internal static string? WriteInjectTargetsFile(bool includeAnalyzer = true)
        {
            var analyzerPath = Path.Combine(AppContext.BaseDirectory, "UnnecessaryGuardGuard.dll");
            var uggTargets = Path.Combine(AppContext.BaseDirectory, "inject", "UnnecessaryGuardGuard.targets");
            if (!File.Exists(uggTargets) || (includeAnalyzer && !File.Exists(analyzerPath)))
            {
                return null;
            }

            var path = Path.Combine(Path.GetTempPath(), "ugg-ws-" + Guid.NewGuid().ToString("N") + ".targets");
            File.WriteAllText(path, InjectTargetsXml(includeAnalyzer ? analyzerPath : null, uggTargets));
            return path;
        }

        internal static string InjectTargetsXml(string? analyzerPath, string uggTargets)
        {
            var analyzerItem = analyzerPath is not null
                ? "<ItemGroup><Analyzer Include=\"" + SecurityElement.Escape(analyzerPath) + "\" /></ItemGroup>"
                : string.Empty;
            return "<Project>"
                + analyzerItem
                + "<Import Project=\"" + SecurityElement.Escape(uggTargets) + "\" Condition=\"'$(UnnecessaryGuardGuardTargets)' == ''\" />"
                + "<ItemGroup><CompilerVisibleProperty Include=\"UnnecessaryGuardGuardInjectedLock\" /></ItemGroup>"
                + "<PropertyGroup><UnnecessaryGuardGuardInjectedLock Condition=\"'$(UnnecessaryGuardGuardNarrowingLocked)' != 'true'\">true</UnnecessaryGuardGuardInjectedLock>"
                + "<UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked></PropertyGroup>"
                + "<Target Name=\"UnnecessaryGuardGuardForceInjectedLock\" BeforeTargets=\"GenerateMSBuildEditorConfigFileShouldRun;CoreCompile\"><PropertyGroup><UnnecessaryGuardGuardNarrowingLocked>true</UnnecessaryGuardGuardNarrowingLocked></PropertyGroup></Target>"
                + "</Project>";
        }

        internal static void DeleteIfExists(string? filePath)
        {
            if (filePath is not null && File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        private static async Task<(WorkspaceAnalysisResult Result, IReadOnlyDictionary<ProjectId, PreparedWorkspaceProject> Prepared)> AnalyzeSolutionCoreAsync(
            Solution solution,
            string targetFile,
            bool isProject,
            bool inject,
            IReadOnlyDictionary<string, string> workspaceProperties,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            IReadOnlyList<ReportFinding> buildFindings,
            IReadOnlyDictionary<string, UnreportedGuards> sarifUnreportedByCompilation,
            IReadOnlyDictionary<string, UnreportedGuards> sarifUnreportedByProject,
            IReadOnlySet<string> analyzersOffProjects,
            CancellationToken cancellationToken)
        {
            var ordered = OrderByDependencies(solution);
            var needTfmByProject = BuildNeedTfmMap(ordered);
            var prepared = await PrepareProjectsAsync(solution, ordered, workspaceProperties, forceTargets: inject, needTfmByProject, ProcessRunner.FolderOf(targetFile), cancellationToken).ConfigureAwait(false);
            var findings = new List<ReportFinding>();
            var analyzedProjects = new SortedSet<string>(StringComparer.Ordinal);
            var unreported = new SortedDictionary<string, UnreportedGuards>(StringComparer.Ordinal);
            var countedFiles = new HashSet<string>(StringComparer.Ordinal);
            var projects = new SortedDictionary<string, ProjectUse>(StringComparer.Ordinal);
            var unreachedTasks = new List<Task<(string ProjectPath, IReadOnlyList<ReportFinding> Findings)>>();
            var toCount = new List<(string ProjectPath, PreparedWorkspaceProject Ready)>();

            foreach (var project in ordered)
            {
                if (project.FilePath is not { } projectFile || !prepared.TryGetValue(project.Id, out var ready))
                {
                    continue;
                }

                var multiTargeted = needTfmByProject[project.Id];
                var projectPath = Path.GetFullPath(projectFile);
                bool hasAnalyzer = inject || HasUggAnalyzer(project) || (projects.TryGetValue(projectPath, out var seen) && seen.HasAnalyzer);
                projects[projectPath] = new ProjectUse(hasAnalyzer);
                var reached = multiTargeted && ready.TargetFramework.Length > 0
                    ? reachedCompilations.Contains(projectPath + SarifReader.FrameworkSeparator + ready.TargetFramework)
                    : reachedProjects.Contains(projectPath);
                if (!reached && (inject || (!analyzersOffProjects.Contains(projectPath) && (ready.Build.TargetsImported || HasUggAnalyzer(project)))))
                {
                    unreachedTasks.Add(RunAnalyzersForProjectAsync(ready.Compilation, ready.Options, projectPath, cancellationToken));
                }

                // Counted after the analysis: a site that has a finding is not counted as unreported as well.
                // Reached projects whose SARIF summary already carries unreported counts skip the second walk.
                if ((!isProject || string.Equals(projectPath, targetFile, StringComparison.Ordinal))
                    && !(ready.Build.IsTestProject && !ready.Build.IsPackable)
                    && countedFiles.Add(projectFile))
                {
                    RecordOrQueueUnreported(reached, multiTargeted, projectPath, ready, sarifUnreportedByCompilation, sarifUnreportedByProject, unreported, toCount);
                }
            }

            var unreachedResults = await Task.WhenAll(unreachedTasks).ConfigureAwait(false);
            foreach (var (projectPath, projectFindings) in unreachedResults)
            {
                findings.AddRange(projectFindings);
                analyzedProjects.Add(projectPath);
            }

            CountUnreportedGuards(toCount, findings, buildFindings, unreported);
            return (new WorkspaceAnalysisResult(findings, analyzedProjects, unreported, projects), prepared);
        }

        internal static UnreportedGuards? SarifUnreportedFor(
            bool multiTargeted,
            string targetFramework,
            string projectPath,
            IReadOnlyDictionary<string, UnreportedGuards> byCompilation,
            IReadOnlyDictionary<string, UnreportedGuards> byProject)
        {
            if (multiTargeted && targetFramework.Length > 0)
            {
                return byCompilation.TryGetValue(projectPath + SarifReader.FrameworkSeparator + targetFramework, out var perTfm) ? perTfm : null;
            }

            return byProject.TryGetValue(projectPath, out var perProject) ? perProject : null;
        }

        private static void RecordOrQueueUnreported(
            bool reached,
            bool multiTargeted,
            string projectPath,
            PreparedWorkspaceProject ready,
            IReadOnlyDictionary<string, UnreportedGuards> byCompilation,
            IReadOnlyDictionary<string, UnreportedGuards> byProject,
            SortedDictionary<string, UnreportedGuards> unreported,
            List<(string ProjectPath, PreparedWorkspaceProject Ready)> toCount)
        {
            if (reached && SarifUnreportedFor(multiTargeted, ready.TargetFramework, projectPath, byCompilation, byProject) is { } fromSarif)
            {
                unreported[projectPath] = fromSarif;
            }
            else
            {
                toCount.Add((projectPath, ready));
            }
        }

        private static Dictionary<ProjectId, bool> BuildNeedTfmMap(IReadOnlyList<Project> ordered)
        {
            var perFileCount = ordered.Select(p => p.FilePath)
                .OfType<string>()
                .GroupBy(p => p, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
            var needTfmByProject = new Dictionary<ProjectId, bool>();
            foreach (var project in ordered)
            {
                if (project.FilePath is { } projectFile)
                {
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the definition of multi-targeted: tfmCount is how many target frameworks this project file lists (perFileCount), and a project is multi-targeted exactly when it lists more than one, so 1 is the boundary between one framework and several by the definition of the term, not a limit; no symbol or API reports the multi-targeted fact, which is why the count is compared.
                    needTfmByProject[project.Id] = perFileCount.TryGetValue(projectFile, out var tfmCount) && tfmCount > 1;
                }
            }

            return needTfmByProject;
        }

        private static void CountUnreportedGuards(
            List<(string ProjectPath, PreparedWorkspaceProject Ready)> toCount,
            List<ReportFinding> findings,
            IReadOnlyList<ReportFinding> buildFindings,
            SortedDictionary<string, UnreportedGuards> unreported)
        {
            if (toCount.Count == 0)
            {
                return;
            }

            var reported = ReportedBy(findings.Concat(buildFindings));
            foreach (var (projectPath, ready) in toCount)
            {
                unreported[projectPath] = UnreportedGuardCounter.Count(
                    ready.Compilation,
                    tree => BuildProperties.IsCompileItem(ready.Options, tree) && !string.Equals(tree.FilePath, ready.MarkerPath, StringComparison.Ordinal),
                    reported);
            }
        }

        internal static async Task<IReadOnlyDictionary<ProjectId, PreparedWorkspaceProject>> PrepareProjectsAsync(
            Solution solution,
            IReadOnlyList<Project> ordered,
            IReadOnlyDictionary<string, string> workspaceProperties,
            bool forceTargets,
            IReadOnlyDictionary<ProjectId, bool>? needTfmByProject,
            string givenFolder,
            CancellationToken cancellationToken)
        {
            var configTasks = ordered
                .Where(project => project.FilePath is not null)
                .Select(async project => (project.Id, Configs: await LoadConfigSetAsync(project, cancellationToken).ConfigureAwait(false)))
                .ToArray();
            var loadedConfigs = (await Task.WhenAll(configTasks).ConfigureAwait(false))
                .ToDictionary(item => item.Id, item => item.Configs);

            var queriedByFile = await LoadMissingBuildPropertiesAsync(ordered, loadedConfigs, workspaceProperties, needTfmByProject, givenFolder, cancellationToken).ConfigureAwait(false);

            var compilations = new Dictionary<ProjectId, Compilation>();
            var prepared = new Dictionary<ProjectId, PreparedWorkspaceProject>();
            foreach (var project in ordered)
            {
                if (project.FilePath is not { } projectFile)
                {
                    continue;
                }

                var needTfm = needTfmByProject is not null && needTfmByProject.TryGetValue(project.Id, out var value) && value;
                var queried = queriedByFile.TryGetValue(projectFile, out var found) ? found : null;
                var ready = await PrepareProjectCoreAsync(
                    project,
                    solution,
                    compilations,
                    workspaceProperties,
                    forceTargets,
                    needTfm,
                    loadedConfigs[project.Id],
                    queried,
                    givenFolder,
                    cancellationToken).ConfigureAwait(false);
                if (ready is null)
                {
                    continue;
                }

                compilations[project.Id] = ready.Compilation;
                prepared[project.Id] = ready;
            }

            return prepared;
        }

        private static async Task<Dictionary<string, ImmutableDictionary<string, string>>> LoadMissingBuildPropertiesAsync(
            IReadOnlyList<Project> ordered,
            Dictionary<ProjectId, AnalyzerConfigSet> loadedConfigs,
            IReadOnlyDictionary<string, string> workspaceProperties,
            IReadOnlyDictionary<ProjectId, bool>? needTfmByProject,
            string givenFolder,
            CancellationToken cancellationToken)
        {
            var propertyFiles = new HashSet<string>(StringComparer.Ordinal);
            foreach (var project in ordered)
            {
                if (project.FilePath is not { } projectFile)
                {
                    continue;
                }

                var hasTargets = HasTargetsVersion(loadedConfigs[project.Id]);
                var needTfm = needTfmByProject is not null && needTfmByProject.TryGetValue(project.Id, out var value) && value;
                if ((!hasTargets || needTfm) && project.SupportsCompilation)
                {
                    propertyFiles.Add(projectFile);
                }
            }

            var propertyTasks = propertyFiles
                .Select(async file => (File: file, Properties: await ReadMsBuildPropertiesAsync(file, workspaceProperties, givenFolder, cancellationToken).ConfigureAwait(false)))
                .ToArray();
            return (await Task.WhenAll(propertyTasks).ConfigureAwait(false))
                .ToDictionary(item => item.File, item => item.Properties, StringComparer.Ordinal);
        }

        internal static Task<PreparedWorkspaceProject?> PrepareProjectAsync(
            Project project,
            Solution solution,
            IReadOnlyDictionary<ProjectId, Compilation> compilations,
            IReadOnlyDictionary<string, string> workspaceProperties,
            bool forceTargets,
            bool needTfm,
            CancellationToken cancellationToken) =>
            PrepareProjectCoreAsync(project, solution, compilations, workspaceProperties, forceTargets, needTfm, preloadedConfigs: null, preloadedProperties: null, solution.FilePath is { } solutionFile ? ProcessRunner.FolderOf(solutionFile) : null, cancellationToken);

        private static async Task<PreparedWorkspaceProject?> PrepareProjectCoreAsync(
            Project project,
            Solution solution,
            IReadOnlyDictionary<ProjectId, Compilation> compilations,
            IReadOnlyDictionary<string, string> workspaceProperties,
            bool forceTargets,
            bool needTfm,
            AnalyzerConfigSet? preloadedConfigs,
            ImmutableDictionary<string, string>? preloadedProperties,
            string? queryFolder,
            CancellationToken cancellationToken)
        {
            if (project.FilePath is not { } projectFile
                || await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } rawCompilation)
            {
                return null;
            }

            var configs = preloadedConfigs ?? await LoadConfigSetAsync(project, cancellationToken).ConfigureAwait(false);
            var hasGeneratedConfig = HasTargetsVersion(configs);
            var (overlays, tfm) = await BuildOverlaysAsync(project, solution, configs, workspaceProperties, forceTargets, needTfm, preloadedProperties, queryFolder, cancellationToken).ConfigureAwait(false);
            var compilation = WithWorkspaceReferences(rawCompilation, project, compilations);
            if (compilation.Options.SyntaxTreeOptionsProvider is null)
            {
                compilation = compilation.WithOptions(compilation.Options.WithSyntaxTreeOptionsProvider(new WorkspaceSyntaxTreeOptions(configs)));
            }

            var compilePaths = hasGeneratedConfig
                ? new List<string>()
                : project.Documents.Select(d => d.FilePath).OfType<string>().Where(p => !IsSdkGeneratedFile(p)).ToList();
            var preliminary = new WorkspaceOptionsProvider(configs, overlays, compilePaths, markCompileItems: true);
            var build = BuildProperties.Read(preliminary);
            string? markerPath = null;
            if (build.TargetsImported && !HasAnalyzedMarker(compilation.Assembly))
            {
                markerPath = Path.Combine(Path.GetDirectoryName(projectFile) ?? string.Empty, MarkerFileName);
                var parseOptions = compilation.SyntaxTrees.FirstOrDefault()?.Options as CSharpParseOptions ?? new CSharpParseOptions(LanguageVersion.Latest);
                var markerTree = CSharpSyntaxTree.ParseText(MarkerSource, parseOptions, markerPath, Encoding.UTF8, cancellationToken);
                compilation = compilation.AddSyntaxTrees(markerTree);
            }

            var options = new WorkspaceOptionsProvider(configs, overlays, compilePaths, markCompileItems: build.TargetsImported);
            return new PreparedWorkspaceProject(compilation, options, build, tfm, markerPath);
        }

        private static bool HasTargetsVersion(AnalyzerConfigSet configs) =>
            configs.GlobalConfigOptions.AnalyzerOptions.TryGetValue(BuildProperties.TargetsVersionKey, out var existingTargets)
            && !string.IsNullOrWhiteSpace(existingTargets);

        private static bool IsSdkGeneratedFile(string path) =>
            path.EndsWith(".AssemblyInfo.cs", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".AssemblyAttributes.cs", StringComparison.OrdinalIgnoreCase);

        internal static IReadOnlyList<Project> OrderByDependencies(Solution solution)
        {
            var ordered = new List<Project>();
            var visited = new HashSet<ProjectId>();
            var roots = solution.Projects
                .OrderBy(p => p.FilePath ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(p => p.Name, StringComparer.Ordinal);
            foreach (var project in roots)
            {
                VisitProject(project, solution, visited, ordered);
            }

            return ordered;
        }

        private static void VisitProject(Project project, Solution solution, HashSet<ProjectId> visited, List<Project> ordered)
        {
            if (!visited.Add(project.Id))
            {
                return;
            }

            foreach (var reference in project.ProjectReferences)
            {
                if (solution.GetProject(reference.ProjectId) is { } dependency)
                {
                    VisitProject(dependency, solution, visited, ordered);
                }
            }

            ordered.Add(project);
        }

        private static async Task<AnalyzerConfigSet> LoadConfigSetAsync(Project project, CancellationToken cancellationToken)
        {
            var parsed = new List<AnalyzerConfig>();
            foreach (var doc in project.AnalyzerConfigDocuments)
            {
                if (!string.IsNullOrEmpty(doc.FilePath))
                {
                    var text = await doc.GetTextAsync(cancellationToken).ConfigureAwait(false);
                    parsed.Add(AnalyzerConfig.Parse(text, doc.FilePath));
                }
            }

            return AnalyzerConfigSet.Create(parsed);
        }

        private static async Task<(ImmutableDictionary<string, string> Overlays, string TargetFramework)> BuildOverlaysAsync(
            Project project,
            Solution solution,
            AnalyzerConfigSet configs,
            IReadOnlyDictionary<string, string> workspaceProperties,
            bool forceTargets,
            bool needTfm,
            ImmutableDictionary<string, string>? preloadedProperties,
            string? queryFolder,
            CancellationToken cancellationToken)
        {
            var baseGlobal = configs.GlobalConfigOptions.AnalyzerOptions;
            var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.OrdinalIgnoreCase);
            var hasTargets = HasTargetsVersion(configs);
            var tfm = string.Empty;

            if ((!hasTargets || needTfm) && project.FilePath is { } projectFile)
            {
                var queried = preloadedProperties ?? await ReadMsBuildPropertiesAsync(projectFile, workspaceProperties, queryFolder, cancellationToken).ConfigureAwait(false);
                queried.TryGetValue("TargetFramework", out var readTfm);
                tfm = readTfm ?? string.Empty;
                CopyProperty(queried, "UnnecessaryGuardGuardTargets", BuildProperties.TargetsVersionKey, builder);
                CopyProperty(queried, "IsPackable", BuildProperties.IsPackableKey, builder);
                CopyProperty(queried, "IsTestProject", BuildProperties.IsTestProjectKey, builder);
                CopyProperty(queried, "UnnecessaryGuardGuardNarrowingLocked", BuildProperties.NarrowingLockedKey, builder);
                CopyProperty(queried, "TreatWarningsAsErrors", BuildProperties.TreatWarningsAsErrorsKey, builder);
                CopyProperty(queried, "WarningsAsErrors", BuildProperties.WarningsAsErrorsKey, builder);
                CopyProperty(queried, "WarningsNotAsErrors", BuildProperties.WarningsNotAsErrorsKey, builder);
            }

            if (forceTargets)
            {
                if (!hasTargets)
                {
                    builder[BuildProperties.TargetsVersionKey] = PackageVersion;
                }

                var hasOwnLock = (builder.TryGetValue(BuildProperties.NarrowingLockedKey, out var own)
                        || baseGlobal.TryGetValue(BuildProperties.NarrowingLockedKey, out own))
                    && string.Equals(own, "true", StringComparison.OrdinalIgnoreCase);
                if (!hasOwnLock)
                {
                    builder[BuildProperties.InjectedLockKey] = "true";
                }

                builder[BuildProperties.NarrowingLockedKey] = "true";
            }

            if (workspaceProperties.TryGetValue("TreatWarningsAsErrors", out var forcedWarningsAsErrors))
            {
                builder[BuildProperties.TreatWarningsAsErrorsKey] = forcedWarningsAsErrors;
            }

            builder[BuildProperties.ProjectReferenceAssembliesKey] = MergeProjectReferences(project, solution, baseGlobal);
            return (builder.ToImmutable(), tfm);
        }

        private static void CopyProperty(ImmutableDictionary<string, string> source, string msbuildName, string configKey, ImmutableDictionary<string, string>.Builder target)
        {
            if (source.TryGetValue(msbuildName, out var value) && value.Length > 0)
            {
                target[configKey] = value;
            }
        }

        private static string MergeProjectReferences(Project project, Solution solution, ImmutableDictionary<string, string> baseGlobal)
        {
            var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            if (baseGlobal.TryGetValue(BuildProperties.ProjectReferenceAssembliesKey, out var existing) && existing.Length > 0)
            {
                foreach (var part in existing.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    names.Add(part.Trim());
                }
            }

            foreach (var reference in project.ProjectReferences)
            {
                if (solution.GetProject(reference.ProjectId)?.AssemblyName is { Length: > 0 } assemblyName)
                {
                    names.Add(assemblyName);
                }
            }

            return string.Join(";", names);
        }

        private static async Task<ImmutableDictionary<string, string>> ReadMsBuildPropertiesAsync(
            string projectPath,
            IReadOnlyDictionary<string, string> workspaceProperties,
            string? queryFolder,
            CancellationToken cancellationToken)
        {
            var args = new List<string> { "msbuild", projectPath, "-nologo" };
            foreach (var pair in workspaceProperties)
            {
                args.Add("-p:" + pair.Key + "=" + pair.Value);
            }

            args.AddRange(PropertyArgs);
            using var text = new StringWriter(CultureInfo.InvariantCulture);
            var exitCode = await ProcessRunner.RunAsync("dotnet", args, text, cancellationToken, workingDirectory: queryFolder).ConfigureAwait(false);
            return PropertiesOfQuery(projectPath, exitCode, text.ToString());
        }

        /// <summary>The properties a <c>dotnet msbuild -getProperty</c> query printed; a failed query is not an empty answer.</summary>
        internal static ImmutableDictionary<string, string> PropertiesOfQuery(string projectPath, int exitCode, string text)
        {
            if (exitCode == 0)
            {
                return ProjectPropertyParser.ParseAll(text);
            }

            var failures = new List<string>
            {
                "The MSBuild property query of " + projectPath + " failed (exit code " + exitCode.ToString(CultureInfo.InvariantCulture) + ", properties "
                    + string.Join(", ", PropertyArgs.Select(arg => arg.Substring("-getProperty:".Length))) + "); the listing is incomplete.",
            };
            failures.AddRange(text.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Contains("error", StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.Ordinal));
            throw new WorkspaceIncompleteException(failures);
        }

        private static Compilation WithWorkspaceReferences(
            Compilation compilation,
            Project project,
            IReadOnlyDictionary<ProjectId, Compilation> compilations)
        {
            var updated = compilation;
            foreach (var reference in project.ProjectReferences)
            {
                if (!compilations.TryGetValue(reference.ProjectId, out var refCompilation))
                {
                    continue;
                }

                var existing = updated.References.FirstOrDefault(r => MatchesAssembly(r, refCompilation.AssemblyName));
                if (existing is CompilationReference cr && ReferenceEquals(cr.Compilation, refCompilation))
                {
                    continue;
                }

                var replacement = existing is not null
                    ? refCompilation.ToMetadataReference(existing.Properties.Aliases, existing.Properties.EmbedInteropTypes)
                    : refCompilation.ToMetadataReference();
                updated = existing is not null
                    ? updated.ReplaceReference(existing, replacement)
                    : updated.AddReferences(replacement);
            }

            return updated;
        }

        private static bool MatchesAssembly(MetadataReference reference, string? assemblyName)
        {
            if (string.IsNullOrEmpty(assemblyName))
            {
                return false;
            }

            return reference switch
            {
                CompilationReference cr => string.Equals(cr.Compilation.AssemblyName, assemblyName, StringComparison.OrdinalIgnoreCase),
                PortableExecutableReference pe => string.Equals(Path.GetFileNameWithoutExtension(pe.FilePath), assemblyName, StringComparison.OrdinalIgnoreCase),
                _ => false,
            };
        }

        private static bool HasAnalyzedMarker(IAssemblySymbol assembly) =>
            assembly.GetAttributes().Any(attribute =>
                string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.Reflection.AssemblyMetadataAttribute", StringComparison.Ordinal)
                && attribute.ConstructorArguments.Length > 0
                && string.Equals(ConstantReads.StringOf(attribute.ConstructorArguments[0]), "UnnecessaryGuardGuard.Analyzed", StringComparison.Ordinal));

        private static bool HasUggAnalyzer(Project project) =>
            project.AnalyzerReferences.Any(r =>
                string.Equals(r.Display, ReportCommand.AnalyzerAssemblyName, StringComparison.Ordinal)
                || string.Equals(Path.GetFileNameWithoutExtension(r.FullPath), ReportCommand.AnalyzerAssemblyName, StringComparison.Ordinal));

        private static async Task<(string ProjectName, IReadOnlyList<ReportFinding> Findings)> RunAnalyzersForProjectAsync(
            Compilation compilation,
            AnalyzerConfigOptionsProvider optionsProvider,
            string projectName,
            CancellationToken cancellationToken) =>
            (projectName, await RunAnalyzersAsync(compilation, optionsProvider, projectName, cancellationToken).ConfigureAwait(false));

        private static async Task<IReadOnlyList<ReportFinding>> RunAnalyzersAsync(
            Compilation compilation,
            AnalyzerConfigOptionsProvider optionsProvider,
            string projectName,
            CancellationToken cancellationToken)
        {
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer());
            var options = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, optionsProvider);
            var diagnostics = await compilation.WithAnalyzers(analyzers, options)
                .GetAnalyzerDiagnosticsAsync(cancellationToken)
                .ConfigureAwait(false);
            return diagnostics
                .Where(d => d.Id.StartsWith("UGG", StringComparison.Ordinal)
                    || (ReportFinding.IsAnalyzerCrashId(d.Id) && ReportFinding.IsFromUgg(d.GetMessage(CultureInfo.InvariantCulture))))
                .Select(d => ToFinding(projectName, d))
                .OrderBy(f => f.File, StringComparer.Ordinal)
                .ThenBy(f => f.Line)
                .ThenBy(f => f.Id, StringComparer.Ordinal)
                .ThenBy(f => f.Message, StringComparer.Ordinal)
                .ToList();
        }

        // True for a site whose null test one of these findings is about.
        internal static Func<UnreportedSite, bool> ReportedBy(IEnumerable<ReportFinding> findings)
        {
            var messages = findings.ToLookup(finding => (finding.File, finding.Line), finding => finding.Message);
            return site =>
            {
                var span = site.Node.GetLocation().GetMappedLineSpan();
                return !string.IsNullOrEmpty(span.Path)
                    && UnreportedGuardCounter.FindingStart(site) is { } start
                    && messages[(Path.GetFullPath(span.Path), span.StartLinePosition.Line + 1)].Any(message => message.StartsWith(start, StringComparison.Ordinal));
            };
        }

        internal static ReportFinding ToFinding(string projectName, Diagnostic diagnostic)
        {
            var span = diagnostic.Location.GetMappedLineSpan();
            var inSource = diagnostic.Location.IsInSource && !string.IsNullOrEmpty(span.Path);
            var file = inSource ? Path.GetFullPath(span.Path) : string.Empty;
            var line = inSource ? span.StartLinePosition.Line + 1 : 0;
            var level = diagnostic.Severity switch
            {
                DiagnosticSeverity.Error => "error",
                DiagnosticSeverity.Warning => "warning",
                DiagnosticSeverity.Info or DiagnosticSeverity.Hidden => "note",
                _ => throw new System.Runtime.CompilerServices.SwitchExpressionException(diagnostic.Severity),
            };
            return new ReportFinding(projectName, diagnostic.Id, level, file, line, diagnostic.GetMessage(CultureInfo.InvariantCulture));
        }

        internal static string ResolveTargetFile(string path)
        {
            var full = Path.GetFullPath(path);
            if (File.Exists(full))
            {
                return full;
            }

            if (Directory.Exists(full))
            {
                var solutions = Directory.GetFiles(full, "*.slnx").Concat(Directory.GetFiles(full, "*.sln")).ToArray();
                // UGG override: UGG7001
                // Why: the source of the 1 is the definition of an unambiguous solution file in a directory: a directory resolves automatically only when it contains a single solution file.
                if (solutions is [var onlySolution])
                {
                    return onlySolution;
                }

                var projects = Directory.GetFiles(full, "*.csproj");
                // UGG override: UGG7001
                // Why: the source of the 1 is the definition of an unambiguous project file in a directory: when no single solution exists, a directory resolves automatically only when it contains a single .csproj file.
                if (projects is [var onlyProject])
                {
                    return onlyProject;
                }
            }

            throw new InvalidOperationException("No unambiguous solution or project file found at " + full);
        }
    }
}
