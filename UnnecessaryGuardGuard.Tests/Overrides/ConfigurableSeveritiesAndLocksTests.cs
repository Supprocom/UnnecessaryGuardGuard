using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    public sealed class ConfigurableSeveritiesAndLocksTests
    {
        public static TheoryData<string> AllUggIds()
        {
            var data = new TheoryData<string>();
            foreach (var id in UggDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal))
            {
                data.Add(id);
            }

            return data;
        }

        public static TheoryData<string> AllUggoIds()
        {
            var data = new TheoryData<string>();
            foreach (var id in ListingDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal))
            {
                data.Add(id);
            }

            return data;
        }

        [Fact]
        public void AllIdsCoverEveryMainAndListingDiagnostic()
        {
            Assert.Equal(34, UggDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal).Count());
            Assert.Equal(29, ListingDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal).Count());
        }

        [Theory]
        [MemberData(nameof(AllUggIds))]
        public async Task UnlockedUggIdHonoursEditorconfigGlobalRulesetNoWarnAndWarningsAsErrorsAsync(string id)
        {
            var descriptor = UggDescriptors.Find(id)!;
            Assert.Equal(descriptor.DefaultSeverity, await SingleSeverityAsync(id, isListing: false, HarnessOptions.Default).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "error")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "warning")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "suggestion")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Hidden, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "silent")).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: false, WithIdConfig(id, "none")).ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: false, WithCategoryConfig(descriptor.Category, "suggestion")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: false, WithCategoryConfig(descriptor.Category, "warning")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, WithCategoryConfig(descriptor.Category, "error")).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: false, WithCategoryConfig(descriptor.Category, "none")).ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Info, await GlobalOnlySeverityAsync(id, isListing: false, $"dotnet_diagnostic.{id}.severity = suggestion").ConfigureAwait(true));
            Assert.Empty(await RunGlobalOnlyAsync(id, isListing: false, $"dotnet_diagnostic.{id}.severity = none").ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, WithRuleset(id, ReportDiagnostic.Error)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: false, WithRuleset(id, ReportDiagnostic.Warn)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: false, WithRuleset(id, ReportDiagnostic.Info)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Hidden, await SingleSeverityAsync(id, isListing: false, WithRuleset(id, ReportDiagnostic.Hidden)).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: false, WithRuleset(id, ReportDiagnostic.Suppress)).ConfigureAwait(true));

            var warnThenTreatAll = new HarnessOptions { AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = warning", TreatWarningsAsErrors = true };
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, warnThenTreatAll).ConfigureAwait(true));
            var warnThenNamed = new HarnessOptions { AnalyzerConfig = $"dotnet_analyzer_diagnostic.category-{descriptor.Category}.severity = warning", WarningsAsErrors = id };
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, warnThenNamed).ConfigureAwait(true));
        }

        [Theory]
        [MemberData(nameof(AllUggIds))]
        public async Task UnlockedUggIdHonoursFileEditorconfigPragmaAndSuppressMessageAsync(string id)
        {
            var descriptor = UggDescriptors.Find(id)!;
            var assemblySuppressed = $"[assembly: System.Diagnostics.CodeAnalysis.SuppressMessage(\"{descriptor.Category}\", \"{id}\")]\n" + BaseSourceFor(id, isListing: false);
            Assert.Empty(await RunRawAsync(id, isListing: false, OptionsFor(id, HarnessOptions.Default), assemblySuppressed).ConfigureAwait(true));

            if (IsLocationNoneId(id))
            {
                return;
            }

            Assert.Equal(DiagnosticSeverity.Info, await FileEditorconfigSeverityAsync(id, isListing: false, $"dotnet_diagnostic.{id}.severity = suggestion").ConfigureAwait(true));
            Assert.Empty(await RunFileEditorconfigAsync(id, isListing: false, $"dotnet_diagnostic.{id}.severity = none").ConfigureAwait(true));

            var pragmaSource = $"#pragma warning disable {id}\n" + BaseSourceFor(id, isListing: false) + $"\n#pragma warning restore {id}\n";
            Assert.Empty(await RunRawAsync(id, isListing: false, OptionsFor(id, HarnessOptions.Default), pragmaSource).ConfigureAwait(true));

            var memberSuppressed = MemberSuppressedSourceFor(id, descriptor.Category, isListing: false);
            Assert.Empty(await RunRawAsync(id, isListing: false, OptionsFor(id, HarnessOptions.Default), memberSuppressed).ConfigureAwait(true));
        }

        [Theory]
        [MemberData(nameof(AllUggoIds))]
        public async Task UnlockedUggoIdHonoursAllSettingsAsync(string id)
        {
            var descriptor = ListingDescriptors.All.Single(d => string.Equals(d.Id, id, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: true, HarnessOptions.Default).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: true, WithIdConfig(id, "error")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: true, WithIdConfig(id, "warning")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: true, WithIdConfig(id, "suggestion")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Hidden, await SingleSeverityAsync(id, isListing: true, WithIdConfig(id, "silent")).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: true, WithIdConfig(id, "none")).ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: true, WithCategoryConfig(descriptor.Category, "warning")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: true, WithCategoryConfig(descriptor.Category, "error")).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: true, WithCategoryConfig(descriptor.Category, "none")).ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Warning, await GlobalOnlySeverityAsync(id, isListing: true, $"dotnet_diagnostic.{id}.severity = warning").ConfigureAwait(true));
            Assert.Empty(await RunGlobalOnlyAsync(id, isListing: true, $"dotnet_diagnostic.{id}.severity = none").ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await FileEditorconfigSeverityAsync(id, isListing: true, $"dotnet_diagnostic.{id}.severity = warning").ConfigureAwait(true));
            Assert.Empty(await RunFileEditorconfigAsync(id, isListing: true, $"dotnet_diagnostic.{id}.severity = none").ConfigureAwait(true));

            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: true, WithRuleset(id, ReportDiagnostic.Error)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: true, WithRuleset(id, ReportDiagnostic.Warn)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: true, WithRuleset(id, ReportDiagnostic.Info)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Hidden, await SingleSeverityAsync(id, isListing: true, WithRuleset(id, ReportDiagnostic.Hidden)).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: true, WithRuleset(id, ReportDiagnostic.Suppress)).ConfigureAwait(true));

            var pragmaSource = $"#pragma warning disable {id}\n" + BaseSourceFor(id, isListing: true) + $"\n#pragma warning restore {id}\n";
            Assert.Empty(await RunRawAsync(id, isListing: true, HarnessOptions.Default, pragmaSource).ConfigureAwait(true));
            Assert.Empty(await RunRawAsync(id, isListing: true, HarnessOptions.Default, MemberSuppressedSourceFor(id, descriptor.Category, isListing: true)).ConfigureAwait(true));

            var warnThenTreatAll = new HarnessOptions { AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = warning", TreatWarningsAsErrors = true };
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: true, warnThenTreatAll).ConfigureAwait(true));
            var warnThenNamed = new HarnessOptions { AnalyzerConfig = $"dotnet_analyzer_diagnostic.category-{descriptor.Category}.severity = warning", WarningsAsErrors = id };
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: true, warnThenNamed).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("UGG1001", DiagnosticSeverity.Error)]
        [InlineData("UGG1004", DiagnosticSeverity.Info)]
        [InlineData("UGG2001", DiagnosticSeverity.Error)]
        [InlineData("UGG3002", DiagnosticSeverity.Warning)]
        [InlineData("UGG3105", DiagnosticSeverity.Warning)]
        [InlineData("UGG3004", DiagnosticSeverity.Error)]
        [InlineData("UGG4002", DiagnosticSeverity.Info)]
        [InlineData("UGG5001", DiagnosticSeverity.Info)]
        [InlineData("UGG6001", DiagnosticSeverity.Info)]
        [InlineData("UGG7001", DiagnosticSeverity.Warning)]
        [InlineData("UGG7006", DiagnosticSeverity.Info)]
        [InlineData("UGG8001", DiagnosticSeverity.Warning)]
        [InlineData("UGGO1001", DiagnosticSeverity.Info)]
        public async Task LockedModePreservesEveryLockedClassFloorAgainstSuppressionAsync(string id, DiagnosticSeverity expectedFloor)
        {
            var isListing = id.StartsWith("UGGO", StringComparison.Ordinal);
            var category = isListing
                ? ListingDescriptors.All.Single(d => string.Equals(d.Id, id, StringComparison.Ordinal)).Category
                : UggDescriptors.Find(id)!.Category;
            var lockedNone = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = none" };
            Assert.Equal(expectedFloor, await SingleSeverityAsync(id, isListing, lockedNone).ConfigureAwait(true));

            var lockedNoWarn = new HarnessOptions
            {
                NarrowingLocked = true,
                SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal) { [id] = ReportDiagnostic.Suppress },
            };
            Assert.Equal(expectedFloor, await SingleSeverityAsync(id, isListing, lockedNoWarn).ConfigureAwait(true));

            var pragmaAndSuppress = $"#pragma warning disable {id}\n" + MemberSuppressedSourceFor(id, category, isListing) + $"\n#pragma warning restore {id}\n";
            var lockedDefault = new HarnessOptions { NarrowingLocked = true };
            var expectedDefault = isListing ? DiagnosticSeverity.Info
                : DiagnosticIds.IsLimits(id) || DiagnosticIds.IsAlwaysError(id) || string.Equals(id, DiagnosticIds.StaleOverride, StringComparison.Ordinal) ? DiagnosticSeverity.Error
                : UggDescriptors.Find(id)!.DefaultSeverity;
            var matched = await RunRawAsync(id, isListing, lockedDefault, pragmaAndSuppress).ConfigureAwait(true);
            Assert.Equal(expectedDefault, Assert.Single(matched).Severity);
        }

        [Theory]
        [InlineData("UGG3002")]
        [InlineData("UGG3103")]
        [InlineData("UGG3105")]
        [InlineData("UGG8001")]
        public async Task TheNarrowingFloorIsALockedModeFloorAndNeverOverADevelopersSettingInTheDefaultConfigurationAsync(string id)
        {
            // Default configuration: raising, lowering and none are all honoured.
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "error")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "warning")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "suggestion")).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Hidden, await SingleSeverityAsync(id, isListing: false, WithIdConfig(id, "silent")).ConfigureAwait(true));
            Assert.Empty(await RunForIdAsync(id, isListing: false, WithIdConfig(id, "none")).ConfigureAwait(true));

            // Locked mode (opt-in): a raise is kept, and a lowering or none meets the Warning floor.
            var locked = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = error" };
            Assert.Equal(DiagnosticSeverity.Error, await SingleSeverityAsync(id, isListing: false, locked).ConfigureAwait(true));
            foreach (var lowered in new[] { "suggestion", "silent", "none" })
            {
                var lockedLowered = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = {lowered}" };
                Assert.Equal(DiagnosticSeverity.Warning, await SingleSeverityAsync(id, isListing: false, lockedLowered).ConfigureAwait(true));
            }
        }

        [Fact]
        public async Task RealUggAnalyzerInUnlockedModeHonoursSuggestionAndNoneOnUgg7001AndClass1Async()
        {
            const string source =
                "using System;\nusing System.Collections.Generic;\nusing System.Linq;\n"
                + "public class Sample {\n"
                + "    public void Check(int x, IEnumerable<int> items) {\n"
                + "        if (x < 0) throw new ArgumentException();\n"
                + "        if (x < 0) throw new ArgumentException();\n"
                + "        var top = items.Take(16).ToList();\n"
                + "    }\n}\n";

            var suggestionConfig = new HarnessOptions
            {
                AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = suggestion\ndotnet_diagnostic.UGG1001.severity = suggestion",
            };
            var asSuggestion = await AnalyzerHarness.RunAsync(suggestionConfig, new UggAnalyzer(), source).ConfigureAwait(true);
            // Take(16), and the Information on the 0 of the first check, where indexes start.
            Assert.Equal(
                new[] { DiagnosticSeverity.Info, DiagnosticSeverity.Info },
                asSuggestion.Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).Select(d => d.Severity));
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(asSuggestion, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)).Severity);

            var noneConfig = new HarnessOptions
            {
                AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = none\ndotnet_diagnostic.UGG1001.severity = none",
            };
            var asNone = await AnalyzerHarness.RunAsync(noneConfig, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(asNone, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            Assert.DoesNotContain(asNone, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        private static bool IsLocationNoneId(string id) =>
            string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)
            || string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal)
            || string.Equals(id, DiagnosticIds.LimitSettingRejected, StringComparison.Ordinal);

        private static HarnessOptions WithIdConfig(string id, string severity) =>
            OptionsFor(id, new HarnessOptions { AnalyzerConfig = $"dotnet_diagnostic.{id}.severity = {severity}" });

        private static HarnessOptions WithCategoryConfig(string category, string severity) =>
            new() { AnalyzerConfig = $"dotnet_analyzer_diagnostic.category-{category}.severity = {severity}" };

        private static HarnessOptions WithRuleset(string id, ReportDiagnostic value) =>
            OptionsFor(id, new HarnessOptions { SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal) { [id] = value } });

        private static HarnessOptions OptionsFor(string id, HarnessOptions options)
        {
            if (string.Equals(id, DiagnosticIds.ToolInputsMissing, StringComparison.Ordinal))
            {
                return options with { TargetsImported = false };
            }

            if (string.Equals(id, DiagnosticIds.LimitSettingRejected, StringComparison.Ordinal))
            {
                var extra = "ugg_limit_cross_method_steps = -1";
                var combined = string.IsNullOrEmpty(options.AnalyzerConfig) ? extra : options.AnalyzerConfig + "\n" + extra;
                return options with { AnalyzerConfig = combined };
            }

            return options;
        }

        private static DiagnosticAnalyzer AnalyzerFor(string id, bool isListing) =>
            isListing ? new OverrideListingAnalyzer()
            : IsLocationNoneId(id) ? new UggAnalyzer()
            : ProbeAnalyzer.OnIfConditions(id);

        private static string BaseSourceFor(string id, bool isListing)
        {
            if (!isListing)
            {
                return "public class C { public void M(int x) { if (x > 0) { } } }";
            }

            var targetId = string.Concat("UGG", id.AsSpan(4));
            return $"public class C {{\npublic void M(int x) {{\n// UGG override: {targetId}\n// Why: test\nif (x > 0) {{ }}\n}}\n}}";
        }

        private static string MemberSuppressedSourceFor(string id, string category, bool isListing)
        {
            var attr = $"[System.Diagnostics.CodeAnalysis.SuppressMessage(\"{category}\", \"{id}\")]";
            if (!isListing)
            {
                return $"public class C {{ {attr} public void M(int x) {{ if (x > 0) {{ }} }} }}";
            }

            var targetId = string.Concat("UGG", id.AsSpan(4));
            return $"public class C {{\n{attr}\npublic void M(int x) {{\n// UGG override: {targetId}\n// Why: test\nif (x > 0) {{ }}\n}}\n}}";
        }

        private static async Task<DiagnosticSeverity> SingleSeverityAsync(string id, bool isListing, HarnessOptions options)
        {
            var found = await RunForIdAsync(id, isListing, OptionsFor(id, options)).ConfigureAwait(false);
            return Assert.Single(found).Severity;
        }

        private static Task<ImmutableArray<Diagnostic>> RunForIdAsync(string id, bool isListing, HarnessOptions options) =>
            RunRawAsync(id, isListing, OptionsFor(id, options), BaseSourceFor(id, isListing));

        private static async Task<ImmutableArray<Diagnostic>> RunRawAsync(string id, bool isListing, HarnessOptions options, string source)
        {
            var all = await AnalyzerHarness.RunAsync(options, AnalyzerFor(id, isListing), source).ConfigureAwait(false);
            return all.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).ToImmutableArray();
        }

        private static async Task<DiagnosticSeverity> GlobalOnlySeverityAsync(string id, bool isListing, string configLine) =>
            Assert.Single(await RunGlobalOnlyAsync(id, isListing, configLine).ConfigureAwait(false)).Severity;

        private static Task<ImmutableArray<Diagnostic>> RunGlobalOnlyAsync(string id, bool isListing, string configLine) =>
            RunWithExplicitConfigSetAsync(id, isListing, isGlobalConfig: true, configLine);

        private static async Task<DiagnosticSeverity> FileEditorconfigSeverityAsync(string id, bool isListing, string configLine) =>
            Assert.Single(await RunFileEditorconfigAsync(id, isListing, configLine).ConfigureAwait(false)).Severity;

        private static Task<ImmutableArray<Diagnostic>> RunFileEditorconfigAsync(string id, bool isListing, string configLine) =>
            RunWithExplicitConfigSetAsync(id, isListing, isGlobalConfig: false, configLine);

        private static async Task<ImmutableArray<Diagnostic>> RunWithExplicitConfigSetAsync(string id, bool isListing, bool isGlobalConfig, string configLine)
        {
            var baseOptions = OptionsFor(id, HarnessOptions.Default);
            var extraLines = string.IsNullOrEmpty(baseOptions.AnalyzerConfig) ? string.Empty : "\n" + baseOptions.AnalyzerConfig;
            var configText = isGlobalConfig
                ? "is_global = true\n" + configLine + extraLines
                : "root = true\n[*.cs]\n" + configLine + extraLines;
            var configPath = isGlobalConfig ? "/src/.globalconfig" : "/src/.editorconfig";
            var configSet = AnalyzerConfigSet.Create(new[] { AnalyzerConfig.Parse(configText, configPath) });
            var fileResult = configSet.GetOptionsForSourcePath("/src/File0.cs");
            var globalResult = configSet.GlobalConfigOptions;

            var tree = CSharpSyntaxTree.ParseText(BaseSourceFor(id, isListing), new CSharpParseOptions(LanguageVersion.Latest), path: "/src/File0.cs");
            var baseCompilation = AnalyzerHarness.Compile(HarnessOptions.Default, BaseSourceFor(id, isListing));
            var treeProvider = new SplitSyntaxTreeOptions(fileResult.TreeOptions, globalResult.TreeOptions);
            var compilation = CSharpCompilation.Create(
                "TestAssembly",
                new[] { tree },
                baseCompilation.References,
                ((CSharpCompilationOptions)baseCompilation.Options).WithSyntaxTreeOptionsProvider(treeProvider));

            var baseAnalyzerOptions = AnalyzerHarness.AnalyzerOptionsFor(compilation, baseOptions with { AnalyzerConfig = null });
            var provider = new SplitOptionsProvider(baseAnalyzerOptions.AnalyzerConfigOptionsProvider, tree, fileResult.AnalyzerOptions, globalResult.AnalyzerOptions);
            var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create(AnalyzerFor(id, isListing)), new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, provider));
            var diagnostics = await withAnalyzers.GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
            return diagnostics.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).ToImmutableArray();
        }

        private sealed class SplitSyntaxTreeOptions : SyntaxTreeOptionsProvider
        {
            private readonly ImmutableDictionary<string, ReportDiagnostic> _tree;
            private readonly ImmutableDictionary<string, ReportDiagnostic> _global;

            public SplitSyntaxTreeOptions(ImmutableDictionary<string, ReportDiagnostic> tree, ImmutableDictionary<string, ReportDiagnostic> global)
            {
                _tree = tree.WithComparers(StringComparer.OrdinalIgnoreCase);
                _global = global.WithComparers(StringComparer.OrdinalIgnoreCase);
            }

            public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) => GeneratedKind.Unknown;

            public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
                _tree.TryGetValue(diagnosticId, out severity);

            public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
                _global.TryGetValue(diagnosticId, out severity);
        }

        private sealed class SplitOptionsProvider : AnalyzerConfigOptionsProvider
        {
            private readonly AnalyzerConfigOptions _global;
            private readonly AnalyzerConfigOptions _tree;

            public SplitOptionsProvider(AnalyzerConfigOptionsProvider baseProvider, SyntaxTree sampleTree, ImmutableDictionary<string, string> treeConfig, ImmutableDictionary<string, string> globalConfig)
            {
                _global = new OverlayOptions(baseProvider.GlobalOptions, globalConfig);
                _tree = new OverlayOptions(baseProvider.GetOptions(sampleTree), treeConfig);
            }

            public override AnalyzerConfigOptions GlobalOptions => _global;

            public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _tree;

            public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _global;
        }

        private sealed class OverlayOptions : AnalyzerConfigOptions
        {
            private readonly AnalyzerConfigOptions _inner;
            private readonly ImmutableDictionary<string, string> _overlay;

            public OverlayOptions(AnalyzerConfigOptions inner, ImmutableDictionary<string, string> overlay)
            {
                _inner = inner;
                _overlay = overlay.WithComparers(StringComparer.OrdinalIgnoreCase);
            }

            public override bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? value) =>
                _overlay.TryGetValue(key, out value) || _inner.TryGetValue(key, out value);
        }
    }
}
