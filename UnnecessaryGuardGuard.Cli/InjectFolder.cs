using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// <c>ugg report --inject</c> and <c>--sites</c> build into a temporary folder (<c>ArtifactsPath</c>), so that the user's folder
    /// gets no <c>obj</c> or <c>bin</c> with UGG's marker. Each project has its own subfolders there, named after its full path, and
    /// its own output, documentation, generated-source and package paths are moved into them. Before anything is built, every project
    /// is asked where it would write; an intermediate path of its own, or an SDK without <c>ArtifactsPath</c>, shows there.
    /// </summary>
    internal static class InjectFolder
    {
        private const string ProjectExtension = "proj";

        private const string SolutionFilterExtension = ".slnf";

        private const string BeforeProps = "ugg-before.props";

        private const string BeforeTargets = "ugg-before.targets";

        // Read before Directory.Build.props: the folder's name, and the hook that runs after the project's body and before the
        // common targets work the paths out. A project's or Directory.Build file's own value of either still wins, and then shows.
        private const string Props =
            "<Project><PropertyGroup>"
            + "<ArtifactsProjectName>" + ProjectNames.Key + "</ArtifactsProjectName>"
            + "<CustomBeforeMicrosoftCommonTargets>{0}</CustomBeforeMicrosoftCommonTargets>"
            + "<CustomBeforeMicrosoftCommonCrossTargetingTargets>{0}</CustomBeforeMicrosoftCommonCrossTargetingTargets>"
            + "</PropertyGroup></Project>";

        // The old output and generated-source folders stay out of the compile, as in the user's own build.
        private const string Targets =
            "<Project><PropertyGroup>"
            + "<_UggOwn>$(ArtifactsPath)/own/$(ArtifactsProjectName)/</_UggOwn>"
            + "<DefaultItemExcludes Condition=\"'$(OutputPath)' != ''\">$(DefaultItemExcludes);$(OutputPath)/**</DefaultItemExcludes>"
            + "<_UggGenerated>$(CompilerGeneratedFilesOutputPath)</_UggGenerated>"
            + "<OutputPath>$(_UggOwn)bin/$(ArtifactsPivots)/</OutputPath>"
            + "<OutDir Condition=\"'$(OutDir)' != ''\">$(OutputPath)</OutDir>"
            + "<DocumentationFile Condition=\"'$(DocumentationFile)' != ''\">$(_UggOwn)doc/$(ArtifactsPivots)/$([System.IO.Path]::GetFileName('$(DocumentationFile.Replace('\\', '/'))'))</DocumentationFile>"
            + "<CompilerGeneratedFilesOutputPath Condition=\"'$(CompilerGeneratedFilesOutputPath)' != ''\">$(_UggOwn)generated/$(ArtifactsPivots)/</CompilerGeneratedFilesOutputPath>"
            + "<PackageOutputPath>$(_UggOwn)package/</PackageOutputPath>"
            + "</PropertyGroup>"
            + "<ItemGroup><Compile Remove=\"$(_UggGenerated)/**/*.cs\" Condition=\"'$(_UggGenerated)' != ''\" /></ItemGroup>"
            + "</Project>";

        // Where every build writes.
        private static readonly string[] OutputProperties = { "MSBuildProjectExtensionsPath", "BaseIntermediateOutputPath", "IntermediateOutputPath", "OutputPath" };

        private static readonly string[] QueriedProperties =
        {
            "MSBuildProjectExtensionsPath", "BaseIntermediateOutputPath", "IntermediateOutputPath", "OutputPath",
            "TargetFramework", "TargetFrameworks", "DocumentationFile",
            "EmitCompilerGeneratedFiles", "CompilerGeneratedFilesOutputPath",
            "GeneratePackageOnBuild", "PackageOutputPath",
            "RestorePackagesWithLockFile", "NuGetLockFilePath",
        };

        // What the walk over the projects has seen.
        private sealed class Visited
        {
            public Queue<string> Pending { get; } = new();

            public HashSet<string> Projects { get; } = new(StringComparer.Ordinal);

            public Dictionary<string, string> Intermediates { get; } = new(StringComparer.Ordinal);

            public List<(string Project, string Path)> Hints { get; } = new();
        }

        private sealed record Evaluation(IReadOnlyDictionary<string, string> Properties, IReadOnlyList<string> References, IReadOnlyList<string> Hints);

        /// <summary>The global properties that keep a build, or a design-time build, inside <paramref name="artifacts"/>.</summary>
        public static IReadOnlyDictionary<string, string> GlobalProperties(string artifacts) => new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ArtifactsPath"] = artifacts,
            ["CustomBeforeDirectoryBuildProps"] = Path.Combine(artifacts, BeforeProps),
        };

        /// <summary>
        /// Makes <paramref name="artifacts"/> ready and returns why the build can't be kept inside it, in one line, or null when it can.
        /// </summary>
        public static async Task<string?> RefusalAsync(string path, string artifacts, CancellationToken cancellationToken)
        {
            await WriteHooksAsync(artifacts, cancellationToken).ConfigureAwait(false);
            string target;
            try
            {
                target = WorkspaceReport.ResolveTargetFile(path);
            }
            catch (InvalidOperationException problem)
            {
                return problem.Message;
            }

            if (await ProjectsOfAsync(target, cancellationToken).ConfigureAwait(false) is not { } listed)
            {
                return "the projects of " + target + " could not be listed";
            }

            var visited = new Visited();
            foreach (var project in listed)
            {
                visited.Pending.Enqueue(project);
            }

            while (visited.Pending.TryDequeue(out var project))
            {
                if (visited.Projects.Add(project)
                    && await VisitAsync(project, artifacts, visited, cancellationToken).ConfigureAwait(false) is { } refusal)
                {
                    return refusal;
                }
            }

            return MissingOutput(visited);
        }

        private static async Task WriteHooksAsync(string artifacts, CancellationToken cancellationToken)
        {
            Directory.CreateDirectory(artifacts);
            var targetsFile = SecurityElement.Escape(Path.Combine(artifacts, BeforeTargets));
            await File.WriteAllTextAsync(Path.Combine(artifacts, BeforeTargets), Targets, cancellationToken).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(artifacts, BeforeProps), string.Format(CultureInfo.InvariantCulture, Props, targetsFile), cancellationToken).ConfigureAwait(false);
        }

        // The project itself, a solution's projects or a filter's; null when they could not be listed.
        private static async Task<IReadOnlyList<string>?> ProjectsOfAsync(string target, CancellationToken cancellationToken)
        {
            if (target.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
            {
                return new[] { target };
            }

            // dotnet sln list takes a filter, but gives its paths relative to the filtered solution; the file says both.
            if (target.EndsWith(SolutionFilterExtension, StringComparison.OrdinalIgnoreCase))
            {
                return FilteredProjects(target, await File.ReadAllTextAsync(target, cancellationToken).ConfigureAwait(false));
            }

            using var list = new StringWriter(CultureInfo.InvariantCulture);
            if (await ProcessRunner.RunAsync("dotnet", new[] { "sln", target, "list" }, list, cancellationToken).ConfigureAwait(false) != 0)
            {
                return null;
            }

            var folder = Path.GetDirectoryName(target) ?? string.Empty;
            return list.ToString().Split('\n')
                .Select(line => line.Trim())
                .Where(line => line.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
                .Select(line => Path.GetFullPath(line.Replace('\\', '/'), folder))
                .ToList();
        }

        // One project: why it can't be built into the folder, or null; its references and the files it reads are noted.
        private static async Task<string?> VisitAsync(string project, string artifacts, Visited visited, CancellationToken cancellationToken)
        {
            if (await EvaluateAsync(project, artifacts, targetFramework: null, cancellationToken).ConfigureAwait(false) is not { } outer)
            {
                return project + " could not be read";
            }

            var evaluations = new List<Evaluation> { outer };
            foreach (var framework in Value(outer, "TargetFrameworks").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (await EvaluateAsync(project, artifacts, framework, cancellationToken).ConfigureAwait(false) is not { } inner)
                {
                    return project + " could not be read for " + framework;
                }

                evaluations.Add(inner);
            }

            var intermediate = Value(outer, "MSBuildProjectExtensionsPath");
            if (!visited.Intermediates.TryAdd(intermediate, project))
            {
                return "two projects would share the obj folder " + intermediate + " (" + visited.Intermediates[intermediate] + ", " + project + ")";
            }

            var folder = Path.GetDirectoryName(project) ?? string.Empty;
            foreach (var evaluation in evaluations)
            {
                if (OutsideOf(evaluation, folder, artifacts) is { } outside)
                {
                    return project + " would write to " + outside + ", which its own settings or its SDK choose";
                }

                foreach (var reference in evaluation.References)
                {
                    visited.Pending.Enqueue(Path.GetFullPath(reference));
                }

                visited.Hints.AddRange(evaluation.Hints.Select(hint => (project, Path.GetFullPath(hint.Replace('\\', '/'), folder))));
            }

            return null;
        }

        // Another project's output that is there from the user's own build is only read; one that is missing is named.
        private static string? MissingOutput(Visited visited)
        {
            var built = visited.Projects
                .Select(project => Path.GetDirectoryName(project) ?? string.Empty)
                .SelectMany(folder => new[] { Path.Combine(folder, "bin"), Path.Combine(folder, "obj") })
                .ToList();
            return visited.Hints
                .Where(hint => !File.Exists(hint.Path) && built.Any(folder => Within(hint.Path, folder)))
                .Select(hint => hint.Project + " reads " + hint.Path + " from another project's output, and it isn't there; build the solution yourself first")
                .FirstOrDefault();
        }

        [GuardBoundary]
        private static List<string> FilteredProjects(string filter, string json)
        {
            using var document = JsonDocument.Parse(json);
            var solution = document.RootElement.GetProperty("solution");
            var solutionFile = Path.GetFullPath((solution.GetProperty("path").GetString() ?? string.Empty).Replace('\\', '/'), Path.GetDirectoryName(filter) ?? string.Empty);
            var folder = Path.GetDirectoryName(solutionFile) ?? string.Empty;
            return solution.GetProperty("projects").EnumerateArray()
                .Select(project => Path.GetFullPath((project.GetString() ?? string.Empty).Replace('\\', '/'), folder))
                .ToList();
        }

        // The first place this evaluation would write outside the temporary folder.
        private static string? OutsideOf(Evaluation evaluation, string projectFolder, string artifacts)
        {
            var places = OutputProperties.Select(property => Value(evaluation, property)).ToList();
            var missing = OutputProperties.Where(property => Value(evaluation, property).Length == 0).ToList();
            if (missing.Count > 0)
            {
                return "an unknown " + missing[0];
            }

            places.Add(Value(evaluation, "DocumentationFile"));
            if (IsTrue(evaluation, "EmitCompilerGeneratedFiles"))
            {
                places.Add(Value(evaluation, "CompilerGeneratedFilesOutputPath"));
            }

            if (IsTrue(evaluation, "GeneratePackageOnBuild"))
            {
                places.Add(Value(evaluation, "PackageOutputPath"));
            }

            // A lock file that is there is left as it is (RestoreLockedMode); a missing one would be created.
            if (IsTrue(evaluation, "RestorePackagesWithLockFile"))
            {
                var named = Value(evaluation, "NuGetLockFilePath");
                var lockFile = Path.GetFullPath(named.Length == 0 ? "packages.lock.json" : named.Replace('\\', '/'), projectFolder);
                if (!File.Exists(lockFile))
                {
                    return lockFile;
                }
            }

            return places
                .Where(place => place.Length > 0)
                .Select(place => Path.GetFullPath(place.Replace('\\', '/'), projectFolder))
                .FirstOrDefault(place => !Within(place, artifacts));
        }

        private static bool Within(string path, string folder) =>
            path.StartsWith(Path.GetFullPath(folder) + Path.DirectorySeparatorChar, StringComparison.Ordinal);

        private static string Value(Evaluation evaluation, string property) =>
            evaluation.Properties.TryGetValue(property, out var value) ? value : string.Empty;

        private static bool IsTrue(Evaluation evaluation, string property) =>
            string.Equals(Value(evaluation, property), "true", StringComparison.OrdinalIgnoreCase);

        private static async Task<Evaluation?> EvaluateAsync(string project, string artifacts, string? targetFramework, CancellationToken cancellationToken)
        {
            var arguments = new List<string> { "msbuild", project, "-nologo", "-p:Configuration=Release" };
            arguments.AddRange(GlobalProperties(artifacts).Select(property => "-p:" + property.Key + "=" + property.Value));
            if (targetFramework is not null)
            {
                arguments.Add("-p:TargetFramework=" + targetFramework);
            }

            arguments.AddRange(QueriedProperties.Select(property => "-getProperty:" + property));
            arguments.Add("-getItem:ProjectReference");
            arguments.Add("-getItem:Reference");
            using var text = new StringWriter(CultureInfo.InvariantCulture);
            return await ProcessRunner.RunAsync("dotnet", arguments, text, cancellationToken).ConfigureAwait(false) == 0
                ? Read(text.ToString())
                : null;
        }

        // The JSON of dotnet msbuild -getProperty and -getItem, read from the process; it is untyped, and this is where it is read.
        [GuardBoundary]
        private static Evaluation Read(string json)
        {
            using var document = JsonDocument.Parse(json);
            var items = document.RootElement.GetProperty("Items");
            return new Evaluation(
                ProjectPropertyParser.ParseAll(json),
                Metadata(items, "ProjectReference", "FullPath"),
                Metadata(items, "Reference", "HintPath"));
        }

        [GuardBoundary]
        private static List<string> Metadata(JsonElement items, string itemType, string name) =>
            items.GetProperty(itemType).EnumerateArray()
                .Select(item => item.TryGetProperty(name, out var value) ? value.GetString() ?? string.Empty : string.Empty)
                .Where(value => value.Length > 0)
                .ToList();
    }
}
