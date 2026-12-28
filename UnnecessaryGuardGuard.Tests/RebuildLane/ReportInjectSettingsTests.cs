using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary><c>ugg report --inject</c>: a project's settings do not hide a finding, and its project and config files stay as they were.</summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportInjectSettingsTests
    {
        private const string Source = "public static class One { public static int M(int x) { if (x < 0) throw new System.ArgumentException(); if (x < 0) throw new System.ArgumentException(); return x; } }\n"
            + "public static class Two { public static int M(int x) { if (x < 0) { return 0; } return x; } }\n";

        private const string PerId = "dotnet_diagnostic.UGG1001.severity = none\ndotnet_diagnostic.UGG3103.severity = none\n";

        private const string PerCategory = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = none\n"
            + "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Loud.severity = none\n"
            + "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = none\n";

        private const string EditorConfig = "root = true\n[*.cs]\n";

        private const string GlobalConfig = "is_global = true\n";

        private const string Bulk = "dotnet_analyzer_diagnostic.severity = none\n";

        private const string Ruleset = "<RuleSet Name=\"Off\" ToolsVersion=\"17.0\"><Rules AnalyzerId=\"UnnecessaryGuardGuard\" RuleNamespace=\"UnnecessaryGuardGuard\">"
            + "<Rule Id=\"UGG1001\" Action=\"None\" /><Rule Id=\"UGG3103\" Action=\"None\" /></Rules></RuleSet>";

        [Theory]
        [InlineData("<NoWarn>UGG1001;UGG3103</NoWarn>", null, null)]
        [InlineData("", ".editorconfig", EditorConfig + PerId)]
        [InlineData("", ".editorconfig", EditorConfig + PerCategory)]
        [InlineData("", ".globalconfig", GlobalConfig + PerId)]
        [InlineData("", ".globalconfig", GlobalConfig + PerCategory)]
        [InlineData("", ".editorconfig", EditorConfig + Bulk)]
        [InlineData("<CodeAnalysisRuleSet>Off.ruleset</CodeAnalysisRuleSet>", "Off.ruleset", Ruleset)]
        [InlineData("<RunAnalyzers>false</RunAnalyzers>", null, null)]
        [InlineData("<RunAnalyzersDuringBuild>false</RunAnalyzersDuringBuild>", null, null)]
        [InlineData("<WarningLevel>0</WarningLevel>", null, null)]
        [InlineData("<GenerateMSBuildEditorConfigFile>false</GenerateMSBuildEditorConfigFile>", null, null)]
        // Nullable off is not hidden: the report says it with UGG4003.
        [InlineData("<Nullable>disable</Nullable>", null, null, "UGG4003")]
        // The compiler runs no null analysis in a file the setting calls generated: UGG4003 says so.
        [InlineData("", ".editorconfig", EditorConfig + "generated_code = true\n", "UGG4003")]
        public async Task TheSettingHidesNoFindingAsync(string properties, string? configName, string? config, string? also = null)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-inject-settings-").FullName;
            try
            {
                Harness.ChildDotnet.WriteSdkGlobalJson(root);
                var project = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable>" + properties + "</PropertyGroup></Project>";
                await File.WriteAllTextAsync(Path.Combine(root, "Lib.csproj"), project, cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "Directory.Build.props"), "<Project />", cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "Directory.Build.targets"), "<Project />", cancellation).ConfigureAwait(true);
                await File.WriteAllTextAsync(Path.Combine(root, "Code.cs"), Source, cancellation).ConfigureAwait(true);
                if (configName is not null)
                {
                    await File.WriteAllTextAsync(Path.Combine(root, configName), config, cancellation).ConfigureAwait(true);
                }

                var before = Snapshot(root);
                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);

                await ReportCommand.RunAsync(Path.Combine(root, "Lib.csproj"), inject: true, output, error, cancellation).ConfigureAwait(true);

                var report = output.ToString();
                var line = Assert.Single(report.Split('\n'), entry => entry.StartsWith("  Lib", StringComparison.Ordinal) && entry.Contains("UGG0001", StringComparison.Ordinal));
                Assert.Contains("UGG1001", line, StringComparison.Ordinal);
                Assert.Contains("UGG3103", line, StringComparison.Ordinal);
                if (also is not null)
                {
                    Assert.Contains(also, line, StringComparison.Ordinal);
                }

                Assert.Equal(before, Snapshot(root));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        // Every file with its hash, but for what a build writes under obj and bin.
        private static List<string> Snapshot(string root) =>
            Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(root, file))
                .Where(file => !file.StartsWith("obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal) && !file.StartsWith("bin" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                .Select(file => file + " " + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, file)))))
                .OrderBy(entry => entry, StringComparer.Ordinal)
                .ToList();
    }
}
