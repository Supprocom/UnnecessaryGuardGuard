using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>
    /// The package as a user gets it: <c>dotnet pack</c> of the analyzer project into a scratch feed once per test run, and one-file projects that
    /// reference it with a PackageReference and are built with <c>dotnet build</c>.
    /// </summary>
    internal static class PackedConsumer
    {
        public const string PackageId = "Supprocom.UnnecessaryGuardGuard";

#if DEBUG
        private const string Configuration = "Debug";
#else
        private const string Configuration = "Release";
#endif

        private static readonly SemaphoreSlim FeedGate = new(1, 1);

        private static string? _feed;

        private static readonly string Root = Directory.CreateTempSubdirectory("ugg-consumers-").FullName;

        public static async Task<string> FeedAsync()
        {
            await FeedGate.WaitAsync().ConfigureAwait(false);
            try
            {
                _feed ??= await PackAsync().ConfigureAwait(false);
                return _feed;
            }
            finally
            {
                FeedGate.Release();
            }
        }

        private static async Task<string> PackAsync()
        {
            var feed = Path.Combine(Root, "feed");
            Directory.CreateDirectory(feed);
            Harness.ChildDotnet.WriteSdkGlobalJson(Root);
            var project = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "UnnecessaryGuardGuard.csproj");
            // The analyzer the tests run on is built already, in the configuration of this assembly: it is packed as it is, not compiled again.
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { "pack", project, "--no-build", "-c", Configuration, "-o", feed, "-nologo" }, log, CancellationToken.None).ConfigureAwait(false);
            if (exit != 0)
            {
                throw new InvalidOperationException("dotnet pack failed:\n" + log);
            }

            return feed;
        }

        public static async Task<BuiltProject> BuildAsync(IReadOnlyDictionary<string, string> files, string nullable = "enable", string extra = "", string? editorConfig = null)
        {
            var name = "P" + Guid.NewGuid().ToString("N");
            var built = await BuildAllAsync(new Dictionary<string, Example>(StringComparer.Ordinal) { [name] = new(files, extra, nullable, editorConfig) }, name).ConfigureAwait(false);
            return built[name];
        }

        /// <summary>
        /// Builds every example, each a project of its own, against the packed package in one <c>dotnet build</c> of one solution: one restore, and a
        /// project that fails to build does not stop the others. Every example's result is read from its own folder and its own lines of the log.
        /// </summary>
        public static async Task<IReadOnlyDictionary<string, BuiltProject>> BuildAllAsync(IReadOnlyDictionary<string, Example> examples, string folderName = "examples")
        {
            var feed = await FeedAsync().ConfigureAwait(false);
            var root = Path.Combine(Root, folderName);
            var packages = Path.Combine(Root, "packages");
            var solution = new StringBuilder("<Solution>\n");
            foreach (var (name, example) in examples)
            {
                var folder = Path.Combine(root, name);
                Directory.CreateDirectory(folder);
                await File.WriteAllTextAsync(
                    Path.Combine(folder, name + ".csproj"),
                    "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <OutputType>Library</OutputType>\n    <AssemblyName>App</AssemblyName>\n    <Nullable>" + example.Nullable + "</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n    <EnableNETAnalyzers>false</EnableNETAnalyzers>\n"
                    + "    <NuGetAudit>false</NuGetAudit>\n    <RestoreSources>" + feed + "</RestoreSources>\n    <RestorePackagesPath>" + packages + "</RestorePackagesPath>\n    <ErrorLog>" + Path.Combine(folder, "app.sarif") + ",version=2.1</ErrorLog>\n  </PropertyGroup>\n"
                    + "  <ItemGroup>\n    <PackageReference Include=\"" + PackageId + "\" Version=\"0.1.3\" PrivateAssets=\"all\" />\n  </ItemGroup>\n" + example.Extra + "</Project>\n").ConfigureAwait(false);
                foreach (var file in example.Files)
                {
                    await File.WriteAllTextAsync(Path.Combine(folder, file.Key), file.Value).ConfigureAwait(false);
                }

                if (example.EditorConfig is not null)
                {
                    await File.WriteAllTextAsync(Path.Combine(folder, ".editorconfig"), "root = true\n\n" + example.EditorConfig).ConfigureAwait(false);
                }

                solution.Append("  <Project Path=\"").Append(name).Append('/').Append(name).Append(".csproj\" />\n");
            }

            var solutionPath = Path.Combine(root, "Examples.slnx");
            await File.WriteAllTextAsync(solutionPath, solution.Append("</Solution>\n").ToString()).ConfigureAwait(false);
            var args = new[] { "build", solutionPath, "--no-incremental", "-nodeReuse:false", "-nologo", "-v:q" };
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            _ = await ProcessRunner.RunAsync("dotnet", args, log, CancellationToken.None).ConfigureAwait(false);
            var lines = log.ToString().Split('\n');
            var built = new Dictionary<string, BuiltProject>(StringComparer.Ordinal);
            foreach (var name in examples.Keys)
            {
                built[name] = await ReadAsync(Path.Combine(root, name), name, lines, log.ToString()).ConfigureAwait(false);
            }

            return built;
        }

        private static async Task<BuiltProject> ReadAsync(string folder, string name, string[] lines, string log)
        {
            var project = Path.Combine(folder, name + ".csproj");
            var own = lines.Where(line => line.Contains(project, StringComparison.Ordinal)).ToList();

            // A project that did not build has no assembly; an error line of its own fails it as well.
            var failed = !File.Exists(Path.Combine(folder, "bin", "Debug", "net10.0", "App.dll")) || own.Exists(static line => line.Contains(": error ", StringComparison.Ordinal));
            var sarif = Path.Combine(folder, "app.sarif");
            var findings = new List<BuiltFinding>();
            var compilerErrors = new List<string>();
            if (File.Exists(sarif))
            {
                using var document = JsonDocument.Parse(await File.ReadAllTextAsync(sarif).ConfigureAwait(false));
                foreach (var run in document.RootElement.GetProperty("runs").EnumerateArray())
                {
                    if (!run.TryGetProperty("results", out var results))
                    {
                        continue;
                    }

                    foreach (var result in results.EnumerateArray())
                    {
                        var id = result.GetProperty("ruleId").GetString() ?? string.Empty;
                        var level = result.GetProperty("level").GetString() ?? string.Empty;
                        var message = result.GetProperty("message").GetProperty("text").GetString() ?? string.Empty;
                        var location = result.TryGetProperty("locations", out var locations) && locations.GetArrayLength() > 0 ? locations[0].GetProperty("physicalLocation") : default;
                        var line = location.ValueKind == JsonValueKind.Object ? location.GetProperty("region").GetProperty("startLine").GetInt32() : 0;
                        var file = location.ValueKind == JsonValueKind.Object ? Path.GetFileName(location.GetProperty("artifactLocation").GetProperty("uri").GetString() ?? string.Empty) : string.Empty;
                        if (id.StartsWith("UGG", StringComparison.Ordinal))
                        {
                            findings.Add(new BuiltFinding(id, SeverityWord(level), line, message, file));
                        }
                        else if (string.Equals(level, "error", StringComparison.Ordinal))
                        {
                            compilerErrors.Add(id + ": " + message);
                        }
                    }
                }
            }

            return new BuiltProject(failed ? 1 : 0, own.Count == 0 ? log : string.Join("\n", own), findings, compilerErrors);
        }

        private static string SeverityWord(string level) => level switch
        {
            "error" => "Error",
            "warning" => "Warning",
            "note" => "Info",
            _ => level,
        };
    }
}
