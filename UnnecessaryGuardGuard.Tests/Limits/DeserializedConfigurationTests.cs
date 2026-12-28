using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A type that only a deserializer loads may be settings or a stored record: UGG can't tell, so the Class 7 findings that rest on it
    /// (UGG7002, UGG7004, and a literal written into it, UGG7003) are Info, never a Warning. A binding API or
    /// [UnnecessaryGuardGuard.Configuration] proves configuration and keeps the Warning.
    /// </summary>
    public sealed class DeserializedConfigurationTests
    {
        private static readonly string[] AllInfo = { "UGG7002:Info", "UGG7004:Info" };
        private static readonly string[] AllWarning = { "UGG7002:Warning", "UGG7004:Warning" };

        private static async Task<Diagnostic[]> ClassSevenAsync(string marker, string load)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), $$"""
                using System;
                using System.Text.Json;

                namespace UnnecessaryGuardGuard { [AttributeUsage(AttributeTargets.Class)] public sealed class ConfigurationAttribute : Attribute { } }

                {{marker}}
                public sealed class Settings
                {
                    public int? Limit { get; set; }
                    public Settings(int step = 4) { Step = step; }
                    public Settings() { }
                    public int Step { get; set; }
                }

                public static class Use
                {
                    private static Settings Made(string json) => new Settings();

                    public static int Run(string json, int[] items)
                    {
                        var settings = {{load}};
                        var max = settings.Limit ?? 3;
                        var total = 0;
                        for (var i = 0; i < max && i < items.Length; i++) { total += items[i]; }
                        if (settings.Limit > 10) { throw new InvalidOperationException("a"); }
                        if (settings.Limit > 20) { throw new InvalidOperationException("b"); }
                        return total;
                    }
                }
                """).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) || d.Id.StartsWith("UGG3", StringComparison.Ordinal)).ToArray();
        }

        [Fact]
        public async Task ATypeOnlyADeserializerLoadsGivesInfoAndNoWarningAsync()
        {
            var found = await ClassSevenAsync(string.Empty, "JsonSerializer.Deserialize<Settings>(json)!").ConfigureAwait(true);

            // UGG7006 (Information) reports the two traced literals (`settings.Limit > 10` and `settings.Limit > 20`) not from configuration.
            var ids = found
                .Where(d => !(string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info))
                .Select(d => d.Id + ":" + d.Severity)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            Assert.Equal(AllInfo, ids);
            Assert.Equal(2, found.Count(d => string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info));
        }

        [Fact]
        public async Task ATypeMarkedAsConfigurationKeepsItsWarningsAsync()
        {
            var found = await ClassSevenAsync("[UnnecessaryGuardGuard.Configuration]", "Made(json)").ConfigureAwait(true);

            // UGG7006 (Information) reports the proven [Configuration] loop bound `max` without a log or throw; UGG7001..7004 keep their exact Warnings.
            var ids = found
                .Where(d => !(string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info))
                .Select(d => d.Id + ":" + d.Severity)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            Assert.Equal(AllWarning, ids);
            Assert.Contains(found, d => string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info);
        }

        [Fact]
        public async Task ATypeMarkedAndDeserializedIsProvenConfigurationAsync()
        {
            var found = await ClassSevenAsync("[UnnecessaryGuardGuard.Configuration]", "JsonSerializer.Deserialize<Settings>(json)!").ConfigureAwait(true);

            // UGG7006 (Information) reports the proven [Configuration] loop bound `max` without a log or throw; no other Class 3 or Class 7 finding is Info.
            Assert.DoesNotContain(found, d => d.Severity == DiagnosticSeverity.Info && !string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal));
            Assert.Contains(found, d => string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info);
            Assert.Contains(found, d => string.Equals(d.Id, "UGG7004", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }
    }
}
