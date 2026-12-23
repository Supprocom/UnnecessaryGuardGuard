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
        private static readonly string PackageVersion = typeof(WorkspaceReport).Assembly.GetName().Version!.ToString(3);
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

        public static async Task<WorkspaceAnalysisResult> AnalyzeAsync(
            string path,
            bool inject,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            CancellationToken cancellationToken,
            TextWriter? error = null,
            IReadOnlyList<ReportFinding>? buildFindings = null)
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            return await AnalyzeRegisteredAsync(path, inject, reachedCompilations, reachedProjects, error, buildFindings ?? Array.Empty<ReportFinding>(), cancellationToken).ConfigureAwait(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static async Task<WorkspaceAnalysisResult> AnalyzeRegisteredAsync(
            string path,
            bool inject,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            TextWriter? error,
            IReadOnlyList<ReportFinding> buildFindings,
            CancellationToken cancellationToken)
        {
            var targetFile = ResolveTargetFile(path);
            var isProject = targetFile.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
            var injectFile = inject ? WriteInjectTargetsFile() : null;
            try
            {
                var properties = CreateWorkspaceProperties(treatWarningsAsErrorsFalse: true, injectFile);
                var openProperties = new Dictionary<string, string>(properties, StringComparer.Ordinal) { [ChildExecSkipVariable] = "0" };
                using var workspace = MSBuildWorkspace.Create(openProperties);
                var solution = isProject
                    ? (await workspace.OpenProjectAsync(targetFile, progress: null, cancellationToken).ConfigureAwait(false)).Solution
                    : await workspace.OpenSolutionAsync(targetFile, progress: null, cancellationToken).ConfigureAwait(false);
                await WorkspaceLoadCheck.EnsureLoadedAsync(workspace.Diagnostics, error).ConfigureAwait(false);
                return await AnalyzeSolutionAsync(solution, targetFile, isProject, inject, properties, reachedCompilations, reachedProjects, buildFindings, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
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

        private static async Task<WorkspaceAnalysisResult> AnalyzeSolutionAsync(
            Solution solution,
            string targetFile,
            bool isProject,
            bool inject,
            IReadOnlyDictionary<string, string> workspaceProperties,
            IReadOnlySet<string> reachedCompilations,
            IReadOnlySet<string> reachedProjects,
            IReadOnlyList<ReportFinding> buildFindings,
            CancellationToken cancellationToken)
        {
            var ordered = OrderByDependencies(solution);
            var perFileCount = ordered.Select(p => p.FilePath)
                .OfType<string>()
                .GroupBy(p => p, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
            var compilations = new Dictionary<ProjectId, Compilation>();
            var findings = new List<ReportFinding>();
            var analyzedProjects = new SortedSet<string>(StringComparer.Ordinal);
            var unreported = new SortedDictionary<string, UnreportedGuards>(StringComparer.Ordinal);
            var countedFiles = new HashSet<string>(StringComparer.Ordinal);
            var projects = new SortedDictionary<string, ProjectUse>(StringComparer.Ordinal);

            foreach (var project in ordered)
            {
                if (project.FilePath is not { } projectFile)
                {
                    continue;
                }

                // UGG override: UGG7001
                // Why: the source of the 1 is the definition of multi-targeted: tfmCount is how many target frameworks this project file lists (perFileCount), and a project is multi-targeted exactly when it lists more than one, so 1 is the boundary between one framework and several by the definition of the term, not a limit; no symbol or API reports the multi-targeted fact, which is why the count is compared.
                var multiTargeted = perFileCount.TryGetValue(projectFile, out var tfmCount) && tfmCount > 1;
                var projectPath = Path.GetFullPath(projectFile);
                bool hasAnalyzer = inject || HasUggAnalyzer(project) || (projects.TryGetValue(projectPath, out var seen) && seen.HasAnalyzer);
                projects[projectPath] = new ProjectUse(hasAnalyzer, IsTestProject: false);
                var prepared = await PrepareProjectAsync(project, solution, compilations, workspaceProperties, forceTargets: inject, needTfm: multiTargeted, cancellationToken).ConfigureAwait(false);
                if (prepared is not { } ready)
                {
                    continue;
                }

                compilations[project.Id] = ready.Compilation;
                projects[projectPath] = new ProjectUse(hasAnalyzer, ready.Build.IsTestProject && !ready.Build.IsPackable);
                var reached = multiTargeted && ready.TargetFramework.Length > 0
                    ? reachedCompilations.Contains(projectPath + SarifReader.FrameworkSeparator + ready.TargetFramework)
                    : reachedProjects.Contains(projectPath);
                if (!reached && (inject || ready.Build.TargetsImported || HasUggAnalyzer(project)))
                {
                    var projectFindings = await RunAnalyzersAsync(ready.Compilation, ready.Options, projectPath, cancellationToken).ConfigureAwait(false);
                    findings.AddRange(projectFindings);
                    analyzedProjects.Add(projectPath);
                }

                // Counted after the analysis: a site that has a finding is not counted as unreported as well.
                if ((!isProject || string.Equals(Path.GetFullPath(projectFile), targetFile, StringComparison.Ordinal))
                    && !(ready.Build.IsTestProject && !ready.Build.IsPackable)
                    && countedFiles.Add(projectFile))
                {
                    unreported[projectPath] = UnreportedGuardCounter.Count(
                        ready.Compilation,
                        tree => BuildProperties.IsCompileItem(ready.Options, tree) && !string.Equals(tree.FilePath, ready.MarkerPath, StringComparison.Ordinal),
                        ReportedBy(findings.Concat(buildFindings)));
                }
            }

            return new WorkspaceAnalysisResult(findings, analyzedProjects, unreported, projects);
        }

        internal static async Task<PreparedWorkspaceProject?> PrepareProjectAsync(
            Project project,
            Solution solution,
            IReadOnlyDictionary<ProjectId, Compilation> compilations,
            IReadOnlyDictionary<string, string> workspaceProperties,
            bool forceTargets,
            bool needTfm,
            CancellationToken cancellationToken)
        {
            if (project.FilePath is not { } projectFile
                || await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false) is not { } rawCompilation)
            {
                return null;
            }

            var configs = await LoadConfigSetAsync(project, cancellationToken).ConfigureAwait(false);
            var hasGeneratedConfig = configs.GlobalConfigOptions.AnalyzerOptions.TryGetValue(BuildProperties.TargetsVersionKey, out var existingTargets)
                && !string.IsNullOrWhiteSpace(existingTargets);
            var (overlays, tfm) = await BuildOverlaysAsync(project, solution, configs, workspaceProperties, forceTargets, needTfm, cancellationToken).ConfigureAwait(false);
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
            CancellationToken cancellationToken)
        {
            var baseGlobal = configs.GlobalConfigOptions.AnalyzerOptions;
            var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.OrdinalIgnoreCase);
            var hasTargets = baseGlobal.TryGetValue(BuildProperties.TargetsVersionKey, out var existingTargets) && !string.IsNullOrWhiteSpace(existingTargets);
            var tfm = string.Empty;

            if ((!hasTargets || needTfm) && project.FilePath is { } projectFile)
            {
                var queried = await ReadMsBuildPropertiesAsync(projectFile, workspaceProperties, cancellationToken).ConfigureAwait(false);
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

                if (!builder.TryGetValue(BuildProperties.NarrowingLockedKey, out var own) || !string.Equals(own, "true", StringComparison.OrdinalIgnoreCase))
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
            CancellationToken cancellationToken)
        {
            var args = new List<string> { "msbuild", projectPath, "-nologo" };
            foreach (var pair in workspaceProperties)
            {
                args.Add("-p:" + pair.Key + "=" + pair.Value);
            }

            args.AddRange(PropertyArgs);
            using var text = new StringWriter(CultureInfo.InvariantCulture);
            var exitCode = await ProcessRunner.RunAsync("dotnet", args, text, cancellationToken).ConfigureAwait(false);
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
