using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>One diagnostic of a build, as the build's SARIF error log has it.</summary>
    internal sealed record BuiltFinding(string Id, string Severity, int Line, string Message, string File)
    {
        /// <summary>The line the README shows: ID, severity, line and message.</summary>
        public string PageLine => Id + " " + Severity + " line " + Line.ToString(CultureInfo.InvariantCulture) + ": " + Message;
    }

    internal sealed record BuiltProject(int ExitCode, string Log, IReadOnlyList<BuiltFinding> Findings, IReadOnlyList<string> CompilerErrors);

    /// <summary>
    /// The package as a user gets it: <c>dotnet pack</c> of the analyzer project into a scratch feed once per test run, and one-file projects that
    /// reference it with a PackageReference and are built with <c>dotnet build</c>.
    /// </summary>
    internal static class PackedConsumer
    {
        public const string PackageId = "Supprocom.UnnecessaryGuardGuard";

        private static readonly Lazy<Task<string>> Feed = new(PackAsync);

        private static readonly string Root = Directory.CreateTempSubdirectory("ugg-consumers-").FullName;

        private static int _counter;

        public static Task<string> FeedAsync() => Feed.Value;

        private static async Task<string> PackAsync()
        {
            var feed = Path.Combine(Root, "feed");
            Directory.CreateDirectory(feed);
            var project = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "UnnecessaryGuardGuard.csproj");
            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", new[] { "pack", project, "-c", "Release", "-o", feed, "-p:UseSharedCompilation=false", "-nodeReuse:false", "-nologo" }, log, CancellationToken.None).ConfigureAwait(false);
            if (exit != 0)
            {
                throw new InvalidOperationException("dotnet pack failed:\n" + log);
            }

            return feed;
        }

        /// <summary>Builds one project holding <paramref name="files"/> against the packed package. <paramref name="extra"/> is added inside the project element.</summary>
        public static async Task<BuiltProject> BuildAsync(
            IReadOnlyDictionary<string, string> files,
            string extra = "",
            string nullable = "enable",
            IReadOnlyDictionary<string, string>? environment = null,
            IReadOnlyList<string>? arguments = null,
            string? sharedFolder = null)
        {
            var feed = await FeedAsync().ConfigureAwait(false);
            var folder = sharedFolder ?? Path.Combine(Root, "p" + Interlocked.Increment(ref _counter).ToString(CultureInfo.InvariantCulture));
            Directory.CreateDirectory(folder);
            var packages = Path.Combine(Root, "packages");
            await File.WriteAllTextAsync(
                Path.Combine(folder, "App.csproj"),
                "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <PropertyGroup>\n    <TargetFramework>net10.0</TargetFramework>\n    <OutputType>Library</OutputType>\n    <Nullable>" + nullable + "</Nullable>\n    <ImplicitUsings>disable</ImplicitUsings>\n    <IsPackable>false</IsPackable>\n"
                + "    <NuGetAudit>false</NuGetAudit>\n    <RestoreSources>" + feed + "</RestoreSources>\n    <RestorePackagesPath>" + packages + "</RestorePackagesPath>\n    <ErrorLog>" + Path.Combine(folder, "app.sarif") + ",version=2.1</ErrorLog>\n  </PropertyGroup>\n"
                + "  <ItemGroup>\n    <PackageReference Include=\"" + PackageId + "\" Version=\"0.1.0\" PrivateAssets=\"all\" />\n  </ItemGroup>\n" + extra + "</Project>\n").ConfigureAwait(false);
            foreach (var file in files)
            {
                await File.WriteAllTextAsync(Path.Combine(folder, file.Key), file.Value).ConfigureAwait(false);
            }

            var sarif = Path.Combine(folder, "app.sarif");
            File.Delete(sarif);
            var args = new List<string> { "build", Path.Combine(folder, "App.csproj"), "--no-incremental", "-p:UseSharedCompilation=false", "-nodeReuse:false", "-nologo", "-v:q" };
            if (arguments is not null)
            {
                args.AddRange(arguments);
            }

            using var log = new StringWriter(CultureInfo.InvariantCulture);
            var exit = await ProcessRunner.RunAsync("dotnet", args, log, CancellationToken.None, environment).ConfigureAwait(false);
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

            return new BuiltProject(exit, log.ToString(), findings, compilerErrors);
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
