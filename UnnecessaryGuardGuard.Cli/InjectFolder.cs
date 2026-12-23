using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// <c>ugg report --inject</c> builds into a temporary folder (<c>ArtifactsPath</c>), so that a solution it is only tried on gets
    /// no <c>obj</c> or <c>bin</c> with UGG's marker. Before anything is built, every project is asked where it would write with that
    /// folder set; a path of its own, or an SDK without <c>ArtifactsPath</c>, shows there.
    /// </summary>
    internal static class InjectFolder
    {
        private const string ProjectExtension = "proj";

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

        private sealed record Evaluation(IReadOnlyDictionary<string, string> Properties, IReadOnlyList<string> References, IReadOnlyList<string> Hints);

        /// <summary>Why the build can't be kept inside <paramref name="artifacts"/>, in one line, or null when it can.</summary>
        public static async Task<string?> RefusalAsync(string path, string artifacts, CancellationToken cancellationToken)
        {
            string target;
            try
            {
                target = WorkspaceReport.ResolveTargetFile(path);
            }
            catch (InvalidOperationException problem)
            {
                return problem.Message;
            }

            var pending = new Queue<string>();
            if (target.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
            {
                pending.Enqueue(target);
            }
            else
            {
                using var list = new StringWriter(CultureInfo.InvariantCulture);
                if (await ProcessRunner.RunAsync("dotnet", new[] { "sln", target, "list" }, list, cancellationToken).ConfigureAwait(false) != 0)
                {
                    return "the projects of " + target + " could not be listed";
                }

                var folder = Path.GetDirectoryName(target) ?? string.Empty;
                foreach (var line in list.ToString().Split('\n').Select(line => line.Trim()).Where(line => line.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase)))
                {
                    pending.Enqueue(Path.GetFullPath(line.Replace('\\', '/'), folder));
                }
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var hints = new List<(string Project, string Path)>();
            while (pending.TryDequeue(out var project))
            {
                if (seen.Add(project))
                {
                    var name = Path.GetFileNameWithoutExtension(project);
                    if (!names.TryAdd(name, project))
                    {
                        return "two projects are named " + name + " and would share one folder (" + names[name] + ", " + project + ")";
                    }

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

                    var folder = Path.GetDirectoryName(project) ?? string.Empty;
                    foreach (var evaluation in evaluations)
                    {
                        if (OutsideOf(evaluation, folder, artifacts) is { } outside)
                        {
                            return project + " would write to " + outside + ", which its own settings or its SDK choose";
                        }

                        foreach (var reference in evaluation.References)
                        {
                            pending.Enqueue(Path.GetFullPath(reference));
                        }

                        hints.AddRange(evaluation.Hints.Select(hint => (project, Path.GetFullPath(hint.Replace('\\', '/'), folder))));
                    }
                }
            }

            var built = names.Values
                .Select(project => Path.GetDirectoryName(project) ?? string.Empty)
                .SelectMany(folder => new[] { Path.Combine(folder, "bin"), Path.Combine(folder, "obj") })
                .ToList();
            var read = hints.Where(hint => built.Any(folder => Within(hint.Path, folder))).ToList();
            return read.Select(hint => hint.Project + " reads " + hint.Path + " from another build's output").FirstOrDefault();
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
            var arguments = new List<string> { "msbuild", project, "-nologo", "-p:Configuration=Release", "-p:ArtifactsPath=" + artifacts };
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
