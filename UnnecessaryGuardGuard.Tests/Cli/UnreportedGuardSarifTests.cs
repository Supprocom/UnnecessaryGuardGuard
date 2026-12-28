using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>The analyzer writes unreported-guard counts onto UGG0001 properties so <c>ugg report</c> can read them from SARIF without walking the project again.</summary>
    public sealed class UnreportedGuardSarifTests
    {
        private const string AnalyzedSource = """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            public sealed class Node { public int Value { get; init; } }

            public static class Samples
            {
                private static string? _cached;

                public static string Coalesce(string? s) => s ?? "none";

                public static int? ConditionalAccess(Node? node) => node?.Value;

                public static int WhereCall(IEnumerable<int> items) => items.Where(item => item > 0).Count();

                public static string LazyInit()
                {
                    if (_cached == null)
                    {
                        _cached = "init";
                    }

                    return _cached;
                }

                public static string KnownNonNullCoalesce()
                {
                    string known = "hi";
                    return known ?? "fallback";
                }
            }
            """;

        private const string GeneratedSource = """
            public sealed class IgnoredNode { public int Value { get; init; } }

            public static class Ignored
            {
                public static string Coalesce(string? s) => s ?? "ignored";

                public static int? Access(IgnoredNode? node) => node?.Value;
            }
            """;

        [Fact]
        public async Task SummaryPropertiesRoundTripThroughSarifAndMatchCounterAsync()
        {
            var options = HarnessOptions.Default with { GeneratedTrees = new[] { 1 } };
            var compilation = AnalyzerHarness.Compile(options, AnalyzedSource, GeneratedSource);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);

            Assert.Contains(
                diagnostics,
                d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal)
                    && d.GetMessage(CultureInfo.InvariantCulture).StartsWith("'known is null' is never true here: ", StringComparison.Ordinal));

            var summary = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal));
            var findings = diagnostics.Select(d => WorkspaceReport.ToFinding("Lib", d)).ToList();
            var expected = UnreportedGuardCounter.Count(
                compilation,
                tree => !tree.FilePath.EndsWith("File1.cs", StringComparison.Ordinal),
                WorkspaceReport.ReportedBy(findings));
            Assert.Equal(new UnreportedGuards(1, 1, 1, 1), expected);

            var sarifJson = BuildSummarySarif(summary);
            var (parsedFindings, parsedUnreported) = SarifReader.ReadReport(sarifJson, "Lib");
            var parsedFinding = Assert.Single(parsedFindings);
            Assert.Equal(DiagnosticIds.Summary, parsedFinding.Id);
            Assert.Equal(summary.GetMessage(CultureInfo.InvariantCulture), parsedFinding.Message);
            Assert.Equal(expected, parsedUnreported);
            Assert.Equal(expected, SarifReader.ReadUnreportedGuards(sarifJson));
        }

        [Theory]
        [InlineData("""{"runs":[{"results":[{"ruleId":"UGG0001","level":"note","message":{"text":"old summary"}}]}]}""")]
        [InlineData("""{"runs":[{"results":[{"ruleId":"UGG0001","level":"note","message":{"text":"partial"},"properties":{"UggUnreportedCoalesceDefaults":"1","UggUnreportedConditionalAccesses":"2","UggUnreportedWhereCalls":"3"}}]}]}""")]
        [InlineData("""{"runs":[{"results":[{"ruleId":"UGG0001","level":"note","message":{"text":"negative"},"properties":{"UggUnreportedCoalesceDefaults":"-1","UggUnreportedConditionalAccesses":"0","UggUnreportedWhereCalls":"0","UggUnreportedLazyInits":"0"}}]}]}""")]
        [InlineData("""{"runs":[{"results":[{"ruleId":"UGG0001","level":"note","message":{"text":"bad"},"properties":{"UggUnreportedCoalesceDefaults":"abc","UggUnreportedConditionalAccesses":"0","UggUnreportedWhereCalls":"0","UggUnreportedLazyInits":"0"}}]}]}""")]
        [InlineData("""{"runs":[{"results":[{"ruleId":"UGG7001","level":"warning","message":{"text":"not summary"},"properties":{"UggUnreportedCoalesceDefaults":"1","UggUnreportedConditionalAccesses":"2","UggUnreportedWhereCalls":"3","UggUnreportedLazyInits":"4"}}]}]}""")]
        public void ReadUnreportedGuardsReturnsNullWhenMissingOrInvalid(string sarifJson) =>
            Assert.Null(SarifReader.ReadUnreportedGuards(sarifJson));

        [Fact]
        public async Task ReadSarifReportsAndLookupDistinguishSingleAndMultiTargetedProjectsAsync()
        {
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-sarif-unreported-").FullName;
            try
            {
                var libProject = Path.Combine(root, "Lib.csproj");
                var multiProject = Path.Combine(root, "Multi.csproj");
                await WriteSarifAsync(root, "Lib-0001@net10.0", libProject, new UnreportedGuards(2, 3, 4, 5), cancellation).ConfigureAwait(true);
                await WriteSarifAsync(root, "Multi-0002@net8.0", multiProject, new UnreportedGuards(1, 0, 0, 0), cancellation).ConfigureAwait(true);
                await WriteSarifAsync(root, "Multi-0002@net10.0", multiProject, new UnreportedGuards(0, 1, 0, 0), cancellation).ConfigureAwait(true);

                var (_, byCompilation, byProject) = await ReportCommand.ReadSarifReportsAsync(Directory.GetFiles(root, "*.sarif"), cancellation).ConfigureAwait(true);

                Assert.Equal(new UnreportedGuards(2, 3, 4, 5), WorkspaceReport.SarifUnreportedFor(multiTargeted: false, "net10.0", libProject, byCompilation, byProject));
                Assert.Equal(new UnreportedGuards(1, 0, 0, 0), WorkspaceReport.SarifUnreportedFor(multiTargeted: true, "net8.0", multiProject, byCompilation, byProject));
                Assert.Equal(new UnreportedGuards(0, 1, 0, 0), WorkspaceReport.SarifUnreportedFor(multiTargeted: true, "net10.0", multiProject, byCompilation, byProject));
                Assert.Null(WorkspaceReport.SarifUnreportedFor(multiTargeted: true, "netstandard2.0", multiProject, byCompilation, byProject));
                Assert.Null(WorkspaceReport.SarifUnreportedFor(multiTargeted: false, "net10.0", Path.Combine(root, "Other.csproj"), byCompilation, byProject));
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }

        private static string BuildSummarySarif(Diagnostic summary)
        {
            var properties = summary.Properties.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
            return JsonSerializer.Serialize(new
            {
                version = "2.1.0",
                runs = new[]
                {
                    new
                    {
                        results = new[]
                        {
                            new
                            {
                                ruleId = summary.Id,
                                level = "note",
                                message = new { text = summary.GetMessage(CultureInfo.InvariantCulture) },
                                properties,
                            },
                        },
                    },
                },
            });
        }

        private static async Task WriteSarifAsync(string folder, string stem, string projectPath, UnreportedGuards counts, System.Threading.CancellationToken cancellation)
        {
            var json = JsonSerializer.Serialize(new
            {
                version = "2.1.0",
                runs = new[]
                {
                    new
                    {
                        results = new[]
                        {
                            new
                            {
                                ruleId = DiagnosticIds.Summary,
                                level = "note",
                                message = new { text = "UnnecessaryGuardGuard: summary" },
                                properties = new Dictionary<string, string>(StringComparer.Ordinal)
                                {
                                    [DiagnosticProperties.UnreportedCoalesceDefaults] = counts.CoalesceDefaults.ToString(CultureInfo.InvariantCulture),
                                    [DiagnosticProperties.UnreportedConditionalAccesses] = counts.ConditionalAccesses.ToString(CultureInfo.InvariantCulture),
                                    [DiagnosticProperties.UnreportedWhereCalls] = counts.WhereCalls.ToString(CultureInfo.InvariantCulture),
                                    [DiagnosticProperties.UnreportedLazyInits] = counts.LazyInits.ToString(CultureInfo.InvariantCulture),
                                },
                            },
                        },
                    },
                },
            });
            await File.WriteAllTextAsync(Path.Combine(folder, stem + ".sarif"), json, cancellation).ConfigureAwait(true);
            await File.WriteAllTextAsync(Path.Combine(folder, stem + ProjectNames.PathExtension), projectPath, cancellation).ConfigureAwait(true);
        }
    }
}
