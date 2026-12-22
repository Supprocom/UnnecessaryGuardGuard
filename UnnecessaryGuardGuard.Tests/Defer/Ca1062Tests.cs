using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Defer;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>UGG defers to CA1062: each case runs UGG and, where asked, the SDK's own CA1062 with the same settings.</summary>
    public sealed class Ca1062Tests
    {
        private const string On = "[*.cs]\ndotnet_diagnostic.CA1062.severity = warning\n";

        private const string Caller = "internal static class Caller { internal static int Use() => new C().M(\"a\"); }\n";

        private const string Check = "if (name == null) { return 0; }";

        private const string Throw = "if (name == null) { throw new System.ArgumentNullException(nameof(name)); }";

        private static readonly Lazy<DiagnosticAnalyzer> RealRule = new(LoadRealRule);

        private static string SdkAnalyzers => Path.Combine(MsBuildRegistration.SdkDirectory, "Sdks", "Microsoft.NET.Sdk", "analyzers");

        private static DiagnosticAnalyzer LoadRealRule()
        {
            var assembly = Assembly.LoadFrom(Path.Combine(SdkAnalyzers, "Microsoft.CodeAnalysis.NetAnalyzers.dll"));
            var type = assembly.GetType("Microsoft.CodeQuality.Analyzers.QualityGuidelines.ValidateArgumentsOfPublicMethods", throwOnError: true)!;
            return (DiagnosticAnalyzer)Activator.CreateInstance(type)!;
        }

        private static string Source(string body, string method = "public int M(string name)", string before = "") =>
            "#nullable enable\n" + before + "public class C\n{\n    " + method + "\n    {\n        " + body + "\n    }\n}\n" + Caller;

        private sealed record Settings
        {
            public string EditorConfig { get; init; } = On;

            public string GlobalConfig { get; init; } = string.Empty;

            public bool NoWarn { get; init; }

            public bool Loaded { get; init; } = true;
        }

        private static async Task<ImmutableArray<Diagnostic>> RunAsync(string source, Settings settings, DiagnosticAnalyzer analyzer)
        {
            var (compilation, analyzerOptions) = Prepare(source, settings);
            var found = await compilation.WithAnalyzers(ImmutableArray.Create(analyzer), analyzerOptions)
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            Assert.DoesNotContain(found, diagnostic => diagnostic.Id is "AD0001" or "AD0002");
            return found;
        }

        private static (Compilation Compilation, AnalyzerOptions Options) Prepare(string source, Settings settings)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var loaded = settings.Loaded ? "Microsoft.CodeAnalysis.NetAnalyzers" : "Other";
            var global = "is_global = true\nbuild_property.UnnecessaryGuardGuardTargets = 0.1.0\nbuild_property.IsPackable = false\n"
                + "build_property.UnnecessaryGuardGuardAnalyzers = " + loaded + "\n" + settings.GlobalConfig;
            var set = AnalyzerConfigSet.Create(new[]
            {
                AnalyzerConfig.Parse(SourceText.From("root = true\n" + settings.EditorConfig, Encoding.UTF8), "/src/.editorconfig"),
                AnalyzerConfig.Parse(SourceText.From(global, Encoding.UTF8), "/src/.globalconfig"),
            });
            var options = compilation.Options.WithSyntaxTreeOptionsProvider(new ConfigTreeOptions(set));
            if (settings.NoWarn)
            {
                options = options.WithSpecificDiagnosticOptions(options.SpecificDiagnosticOptions.SetItem("CA1062", ReportDiagnostic.Suppress));
            }

            var provider = new WorkspaceOptionsProvider(set, ImmutableDictionary<string, string>.Empty, compilation.SyntaxTrees.Select(tree => tree.FilePath), markCompileItems: true);
            return (compilation.WithOptions(options), new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, provider));
        }

        // The findings that call code unnecessary.
        private static async Task<List<string>> UggAsync(string source, Settings settings) =>
            (await RunAsync(source, settings, new UggAnalyzer()).ConfigureAwait(false))
                .Where(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal) || d.Id.StartsWith("UGG2", StringComparison.Ordinal))
                .Select(d => d.Id + " line " + (d.Location.GetLineSpan().StartLinePosition.Line + 1) + ": " + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))
                .ToList();

        private static async Task<bool> RealReportsAsync(string source, Settings settings) =>
            (await RunAsync(source, settings, RealRule.Value).ConfigureAwait(false)).Any(d => string.Equals(d.Id, "CA1062", StringComparison.Ordinal) && d.Severity != DiagnosticSeverity.Hidden);

        public static TheoryData<string, string, bool, bool> SettingCases() => new()
        {
            // .editorconfig, global config, NoWarn, CA1062 shown
            { string.Empty, string.Empty, false, false },
            { On, string.Empty, false, true },
            { "[File0.cs]\ndotnet_diagnostic.CA1062.severity = warning\n", string.Empty, false, true },
            { "[Other.cs]\ndotnet_diagnostic.CA1062.severity = warning\n", string.Empty, false, false },
            { string.Empty, "dotnet_diagnostic.CA1062.severity = warning\n", false, true },
            { "[*.cs]\ndotnet_diagnostic.CA1062.severity = none\n", "dotnet_diagnostic.CA1062.severity = warning\n", false, false },
            { On, string.Empty, true, false },
            { string.Empty, "dotnet_diagnostic.CA1062.severity = warning\n", true, false },
            { "[*.cs]\ndotnet_diagnostic.CA1062.severity = silent\n", string.Empty, false, false },
            { "[*.cs]\ndotnet_diagnostic.CA1062.severity = suggestion\n", string.Empty, false, true },
            { "[*.cs]\ndotnet_diagnostic.CA1062.severity = default\n", string.Empty, false, false },
            { "[*.cs]\ndotnet_analyzer_diagnostic.severity = warning\n", string.Empty, false, false },
            { "[*.cs]\ndotnet_analyzer_diagnostic.category-Design.severity = warning\n", string.Empty, false, false },
            { On + "dotnet_analyzer_diagnostic.severity = none\n", string.Empty, false, true },
        };

        [Theory]
        [MemberData(nameof(SettingCases))]
        public async Task UggIsSilentExactlyWhereTheRealRuleIsShownAsync(string editorConfig, string globalConfig, bool noWarn, bool shown)
        {
            var settings = new Settings { EditorConfig = editorConfig, GlobalConfig = globalConfig, NoWarn = noWarn };

            Assert.Equal(shown, await RealReportsAsync(Source("return name.Length;"), settings).ConfigureAwait(true));
            var ugg = await UggAsync(Source(Check + "\n        return name.Length;"), settings).ConfigureAwait(true);
            Assert.Equal(!shown, ugg.Count > 0);
        }

        [Fact]
        public async Task AnalysisModeAllIsTheSdksGlobalConfigAsync()
        {
            var path = Path.Combine(SdkAnalyzers, "build", "config", "analysislevel_10_all.globalconfig");
            var all = string.Join("\n", (await File.ReadAllLinesAsync(path, TestContext.Current.CancellationToken).ConfigureAwait(true))
                .Where(line => !line.StartsWith("is_global", StringComparison.Ordinal) && !line.StartsWith("global_level", StringComparison.Ordinal)));
            var settings = new Settings { EditorConfig = string.Empty, GlobalConfig = all };

            Assert.True(await RealReportsAsync(Source("return name.Length;"), settings).ConfigureAwait(true));
            Assert.Empty(await UggAsync(Source(Check + "\n        return name.Length;"), settings).ConfigureAwait(true));
        }

        [Fact]
        public async Task AnAnalyzerThatIsNotLoadedDemandsNothingAsync() =>
            Assert.NotEmpty(await UggAsync(Source(Check + "\n        return name.Length;"), new Settings { Loaded = false }).ConfigureAwait(true));

        public static TheoryData<string, string> DemandedBodies() => new()
        {
            { Check + "\n        return name.Length;", "return name.Length;" },
            { Throw + "\n        return name.Length;", "return name.Length;" },
            { "System.ArgumentNullException.ThrowIfNull(name);\n        return name.Length;", "return name.Length;" },
            { "return name != null && name.Length > 0 ? name.Length : 0;", "return name.Length > 0 ? name.Length : 0;" },
            { "if (name is null) { return 0; }\n        foreach (var c in name) { return c; }\n        return 1;", "foreach (var c in name) { return c; }\n        return 1;" },
            { Check + "\n        return Inner(name);\n    }\n    private static int Inner(string text)\n    {\n        return text.Length;", "return Inner(name);\n    }\n    private static int Inner(string text)\n    {\n        return text.Length;" },
            { "var copy = name;\n        " + Check + "\n        return copy.Length;", "var copy = name;\n        return copy.Length;" },
        };

        [Theory]
        [MemberData(nameof(DemandedBodies))]
        public async Task TheCheckIsDemandedSoNeitherWayGetsBothReportsAsync(string with, string without)
        {
            Assert.Empty(await UggAsync(Source(with), new Settings()).ConfigureAwait(true));
            Assert.False(await RealReportsAsync(Source(with), new Settings()).ConfigureAwait(true));
            Assert.True(await RealReportsAsync(Source(without), new Settings()).ConfigureAwait(true));
        }

        public static TheoryData<string> NotDemandedBodies() => new()
        {
            // no use that needs it
            Check + "\n        return 1;",
            Check + "\n        return name?.Length ?? 0;",
            // the parameter is used before the check
            "var n = name.Length;\n        " + Check + "\n        return n;",
        };

        [Theory]
        [MemberData(nameof(NotDemandedBodies))]
        public async Task ACheckNoUseNeedsIsStillReportedAsync(string body)
        {
            var off = await UggAsync(Source(body), new Settings { EditorConfig = string.Empty }).ConfigureAwait(true);
            Assert.Equal(off, await UggAsync(Source(body), new Settings()).ConfigureAwait(true));
        }

        // The real rule says which side a body is on: demanded when it reports the body without the check.
        [Theory]
        [InlineData("var u = name?.Length;\n        return name.Length;")]
        [InlineData("return name?.Length ?? name.Length;")]
        public async Task ANullTestOfAnAccessIsNoRepeatOfTheCheckAsync(string body)
        {
            var source = Source(Check + "\n        " + body);
            var demanded = await RealReportsAsync(Source(body), new Settings()).ConfigureAwait(true);
            var off = await UggAsync(source, new Settings { EditorConfig = string.Empty }).ConfigureAwait(true);
            var on = await UggAsync(source, new Settings()).ConfigureAwait(true);

            Assert.NotEmpty(off);
            Assert.Equal(demanded ? new List<string>() : off, on);
        }

        [Fact]
        public async Task OfTwoChecksTheSecondAloneIsReportedAsync()
        {
            var source = Source(Throw + "\n        " + Check + "\n        return name.Length;");

            var ugg = await UggAsync(source, new Settings()).ConfigureAwait(true);

            var finding = Assert.Single(ugg);
            Assert.Contains(" line 7: ", finding, StringComparison.Ordinal);
            Assert.False(await RealReportsAsync(source, new Settings()).ConfigureAwait(true));
            Assert.False(await RealReportsAsync(Source(Throw + "\n        return name.Length;"), new Settings()).ConfigureAwait(true));
        }

        public static TheoryData<string, string, string> UncoveredCases() => new()
        {
            // method, settings added to .editorconfig, text before the class
            { "public int M(string name)", "dotnet_code_quality.CA1062.api_surface = private\n", string.Empty },
            { "internal int M(string name)", string.Empty, string.Empty },
            { "public int M(string name)", "dotnet_code_quality.CA1062.excluded_symbol_names = M\n", string.Empty },
            { "public int M(string name)", "dotnet_code_quality.excluded_type_names_with_derived_types = T:C\n", string.Empty },
            { "public int M(string name)", string.Empty, "#pragma warning disable CA1062\n" },
            { "[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Design\", \"CA1062:Validate\")]\n    public int M(string name)", string.Empty, string.Empty },
        };

        [Theory]
        [MemberData(nameof(UncoveredCases))]
        public async Task WhereTheRuleDoesNotCoverThePlaceUggReportsAsync(string method, string setting, string before)
        {
            var settings = new Settings { EditorConfig = On + setting };

            Assert.False(await RealReportsAsync(Source("return name.Length;", method, before), settings).ConfigureAwait(true));
            Assert.NotEmpty(await UggAsync(Source(Check + "\n        return name.Length;", method, before), settings).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("internal", "dotnet_code_quality.CA1062.api_surface = internal\n")]
        [InlineData("private", "dotnet_code_quality.Design.api_surface = private, public\n")]
        public async Task TheConfiguredApiSurfaceIsCoveredAsync(string access, string setting)
        {
            var settings = new Settings { EditorConfig = On + setting };
            var before = access + " int M(string name)";
            var source = "#nullable enable\npublic class C\n{\n    " + before + "\n    {\n        BODY\n    }\n    internal static int Use() => new C().M(\"a\");\n}\n";

            Assert.True(await RealReportsAsync(source.Replace("BODY", "return name.Length;", StringComparison.Ordinal), settings).ConfigureAwait(true));
            Assert.Empty(await UggAsync(source.Replace("BODY", Check + " return name.Length;", StringComparison.Ordinal), settings).ConfigureAwait(true));
        }

        private const string Lead = "#nullable enable\npublic class C\n{\n";

        private const string Get = "if (name == null) { return 0; }";

        private const string Or = "name ?? throw new System.ArgumentNullException(nameof(name))";

        private const string Ensure = "private static void Ensure(string? text) { }\n";

        private const string Require = "private static void Require([ValidatedNotNull] string? text) { if (text == null) { throw new System.ArgumentNullException(); } }\n";

        private const string Marker = "}\ninternal sealed class ValidatedNotNullAttribute : System.Attribute { }\npublic class Unused\n{\n";

        private static string Member(string body) => "public int M(string name)\n{\n" + body + "\n}\n";

        // The class body with the check, the same without it, the check's text, and an .editorconfig line.
        private sealed class ConfigTreeOptions : SyntaxTreeOptionsProvider
        {
            private readonly AnalyzerConfigSet _set;

            public ConfigTreeOptions(AnalyzerConfigSet set) => _set = set;

            public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) => GeneratedKind.Unknown;

            public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
                _set.GetOptionsForSourcePath(tree.FilePath).TreeOptions.TryGetValue(diagnosticId, out severity);

            public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity) =>
                _set.GlobalConfigOptions.TreeOptions.TryGetValue(diagnosticId, out severity);
        }
    }
}
