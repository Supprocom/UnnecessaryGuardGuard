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

            public string? FileName { get; init; }

            public string Analyzer { get; init; } = "Microsoft.CodeAnalysis.NetAnalyzers";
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
            if (settings.FileName is { } name)
            {
                var tree = compilation.SyntaxTrees.Single();
                compilation = compilation.ReplaceSyntaxTree(tree, tree.WithFilePath("/src/" + name));
            }

            var loaded = settings.Loaded ? settings.Analyzer : "Other";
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
        public static readonly TheoryData<string, string, string, string> Rows = new()
        {
            {
                "static bool IsNullOrMissing(string? text) => text == null;\n" + Member("if (IsNullOrMissing(name)) { return 0; }\nreturn name.Length;"),
                "static bool IsNullOrMissing(string? text) => text == null;\n" + Member("return name.Length;"),
                "IsNullOrMissing(name)", string.Empty
            },
            { Require + Member("Require(name);\nreturn name.Length;") + Marker, Require + Member("return name.Length;") + Marker, "Require(name)", string.Empty },
            {
                "public int M([ValidatedNotNull] string name)\n{\n" + Get + "\nreturn name.Length;\n}\n" + Marker,
                "public int M([ValidatedNotNull] string name)\n{\nreturn name.Length;\n}\n" + Marker,
                "name == null", string.Empty
            },
            { Ensure + Member("Ensure(name);\nreturn name.Length;"), Ensure + Member("return name.Length;"), "Ensure(name)", "dotnet_code_quality.CA1062.null_check_validation_methods = Ensure\n" },
            { Ensure + Member("Ensure(name);\nreturn name.Length;"), Ensure + Member("return name.Length;"), "Ensure(name)", "dotnet_code_quality.null_check_validation_methods = M:C.Ensure(System.String)\n" },
            // a check inside try, the use in the handler
            {
                Member("try { " + Get + " System.GC.KeepAlive(this); }\ncatch (System.Exception) { return name.Length; }\nreturn 1;"),
                Member("try { System.GC.KeepAlive(this); }\ncatch (System.Exception) { return name.Length; }\nreturn 1;"),
                "name == null", string.Empty
            },
            {
                Member("try { " + Get + " System.GC.KeepAlive(this); }\nfinally { System.GC.KeepAlive(name.Length); }\nreturn 1;"),
                Member("try { System.GC.KeepAlive(this); }\nfinally { System.GC.KeepAlive(name.Length); }\nreturn 1;"),
                "name == null", string.Empty
            },
            // a check before try, the use in the handler
            {
                Member(Get + "\ntry { System.GC.KeepAlive(this); }\ncatch (System.Exception) { return name.Length; }\nreturn 1;"),
                Member("try { System.GC.KeepAlive(this); }\ncatch (System.Exception) { return name.Length; }\nreturn 1;"),
                "name == null", string.Empty
            },
            {
                Member(Get + "\ntry { System.GC.KeepAlive(this); }\nfinally { System.GC.KeepAlive(name.Length); }\nreturn 1;"),
                Member("try { System.GC.KeepAlive(this); }\nfinally { System.GC.KeepAlive(name.Length); }\nreturn 1;"),
                "name == null", string.Empty
            },
            // a check in a finally, the use after it
            {
                Member("try { System.GC.KeepAlive(this); }\nfinally { if (name == null) { throw new System.ArgumentNullException(nameof(name)); } }\nreturn name.Length;"),
                Member("try { System.GC.KeepAlive(this); }\nfinally { }\nreturn name.Length;"),
                "name == null", string.Empty
            },
            // a lambda: passed on, and invoked
            {
                "static int Run(System.Func<int> read) => read();\n" + Member(Get + "\nreturn Run(() => name.Length);"),
                "static int Run(System.Func<int> read) => read();\n" + Member("return Run(() => name.Length);"),
                "name == null", string.Empty
            },
            {
                Member(Get + "\nSystem.Func<int> read = () => name.Length;\nreturn read();"),
                Member("System.Func<int> read = () => name.Length;\nreturn read();"),
                "name == null", string.Empty
            },
            // a base constructor call
            {
                "public C(int length) { }\npublic class D : C\n{\npublic D(string name) : base((" + Or + ").Length) { }\n}\n",
                "public C(int length) { }\npublic class D : C\n{\npublic D(string name) : base(name.Length) { }\n}\n",
                Or, string.Empty
            },
            {
                "public C(int length) { }\npublic class D : C\n{\npublic D(string name) : base(name.Length)\n{\nif (name == null) { return; }\n}\n}\n",
                "public C(int length) { }\npublic class D : C\n{\npublic D(string name) : base(name.Length)\n{\n}\n}\n",
                "name == null", string.Empty
            },
            // a null test that belongs to "?.", "??" or "??=" after the check
            {
                Member(Get + "\nvar u = name?.Length;\nreturn name.Length;"),
                Member("var u = name?.Length;\nreturn name.Length;"),
                "name == null", string.Empty
            },
            {
                Member(Get + "\nreturn name?.Length ?? name.Length;"),
                Member("return name?.Length ?? name.Length;"),
                "name == null", string.Empty
            },
            {
                Member(Get + "\nname ??= \"a\";\nreturn name.Length;"),
                Member("name ??= \"a\";\nreturn name.Length;"),
                "name == null", string.Empty
            },
            // a property setter's value
            {
                "private int _length;\npublic string Name\n{\nset\n{\nif (value == null) { return; }\n_length = value.Length;\n}\n}\n",
                "private int _length;\npublic string Name\n{\nset\n{\n_length = value.Length;\n}\n}\n",
                "value == null", string.Empty
            },
        };

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task TheMirrorAgreesWithTheRealRuleAsync(string with, string without, string check, string setting)
        {
            await AssertAgreesAsync(Lead + with + "}\n", Lead + without + "}\n", check, setting).ConfigureAwait(true);
        }

        // S3900 is asked about the same shapes: its model has to follow its own real rule.
        [Theory]
        [MemberData(nameof(Rows))]
        public async Task TheS3900MirrorAgreesWithTheRealRuleAsync(string with, string without, string check, string setting)
        {
            var settings = new Settings { EditorConfig = "[*.cs]\ndotnet_diagnostic.S3900.severity = warning\n" + setting, Analyzer = "SonarAnalyzer.CSharp" };
            var rule = RealAnalyzers.Reporting("S3900");
            var realWith = await ReportsAsync(Lead + with + "}\n", settings, rule, "S3900").ConfigureAwait(true);
            var realWithout = await ReportsAsync(Lead + without + "}\n", settings, rule, "S3900").ConfigureAwait(true);
            var (compilation, options) = Prepare(Lead + with + "}\n", settings);
            var demanded = Demands(new S3900(compilation, options, each => compilation.GetSemanticModel(each)), compilation, Lead + with + "}\n", check);

            Assert.True(demanded == (realWithout && !realWith), $"S3900 with the check: {realWith}, without: {realWithout}; UGG's model demands it: {demanded}");
            if (demanded)
            {
                Assert.Empty(await UggAsync(Lead + with + "}\n", settings).ConfigureAwait(true));
            }
        }

        private static async Task<bool> ReportsAsync(string source, Settings settings, ImmutableArray<DiagnosticAnalyzer> analyzers, string id)
        {
            var (compilation, options) = Prepare(source, settings);
            var found = await compilation.WithAnalyzers(analyzers, options).GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
            Assert.DoesNotContain(found, diagnostic => diagnostic.Id is "AD0001" or "AD0002");
            return found.Any(diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal) && diagnostic.Severity != DiagnosticSeverity.Hidden);
        }

        [Fact]
        public async Task AGeneratedFileIsNotCoveredAsync()
        {
            const string Header = "// <auto-generated/>\n";

            await AssertAgreesAsync(Header + Lead + Member(Get + "\nreturn name.Length;") + "}\n", Header + Lead + Member("return name.Length;") + "}\n", "name == null", string.Empty).ConfigureAwait(true);
        }

        // The compiler tells a generated file by its name or by a comment at its head, and the rule does not look into one.
        // File name, header, and whether the compiler takes the file for generated.
        public static readonly TheoryData<string, string, bool> GeneratedFiles = new()
        {
            { "Form.designer.cs", "", true },
            { "Form.Designer.cs", "", true },
            { "Api.generated.cs", "", true },
            { "Api.g.cs", "", true },
            { "Api.g.i.cs", "", true },
            { "Api.cs", "// <auto-generated/>\n", true },
            { "Api.cs", "// <autogenerated />\n", true },
            { "TemporaryGeneratedFile_1.cs", "", true },
            { "Mydesigner.cs", "", false },
        };

        [Theory]
        [MemberData(nameof(GeneratedFiles))]
        public async Task OnlyAFileTheRuleTakesForGeneratedIsNotCoveredAsync(string fileName, string header, bool generated)
        {
            var settings = new Settings { FileName = fileName };
            var with = header + Lead + Member(Get + "\nreturn name.Length;") + "}\n";
            var without = header + Lead + Member("return name.Length;") + "}\n";

            Assert.False(await RealReportsAsync(with, settings).ConfigureAwait(true));
            Assert.Equal(!generated, await RealReportsAsync(without, settings).ConfigureAwait(true));
            Assert.Equal(!generated, Mirror(with, "name == null", settings));
        }

        // S3900 has its own idea of a generated file, so its model is held to what its real rule does on the same files.
        [Theory]
        [MemberData(nameof(GeneratedFiles))]
        public async Task TheS3900MirrorTakesTheSameFilesForGeneratedAsTheRealRuleAsync(string fileName, string header, bool generated)
        {
            var settings = new Settings { EditorConfig = "[*.cs]\ndotnet_diagnostic.S3900.severity = warning\n", Analyzer = "SonarAnalyzer.CSharp", FileName = fileName };
            var rule = RealAnalyzers.Reporting("S3900");
            var with = header + Lead + Member(Get + "\nreturn name.Length;") + "}\n";
            var without = header + Lead + Member("return name.Length;") + "}\n";
            var realWith = await ReportsAsync(with, settings, rule, "S3900").ConfigureAwait(true);
            var realWithout = await ReportsAsync(without, settings, rule, "S3900").ConfigureAwait(true);
            var (compilation, options) = Prepare(with, settings);
            var demanded = Demands(new S3900(compilation, options, each => compilation.GetSemanticModel(each)), compilation, with, "name == null");

            // A file nobody takes for generated has to be reported, or the row shows nothing.
            Assert.True(generated || realWithout, "S3900 reports nothing on a file that is not generated");
            Assert.True(demanded == (realWithout && !realWith), $"S3900 with the check: {realWith}, without: {realWithout}; UGG's model demands it: {demanded}");
        }

        // The check is demanded exactly when the real rule is silent with it and reports without it.
        private static async Task AssertAgreesAsync(string with, string without, string check, string setting)
        {
            var settings = new Settings { EditorConfig = On + setting };
            var realWith = await RealReportsAsync(with, settings).ConfigureAwait(false);
            var realWithout = await RealReportsAsync(without, settings).ConfigureAwait(false);
            var demanded = Mirror(with, check, settings);

            Assert.True(demanded == (realWithout && !realWith), $"CA1062 with the check: {realWith}, without: {realWithout}; UGG's model demands it: {demanded}");
            if (demanded)
            {
                Assert.Empty(await UggAsync(with, settings).ConfigureAwait(false));
            }
        }

        private static bool Mirror(string source, string check, Settings settings)
        {
            var (compilation, options) = Prepare(source, settings);
            return Demands(new Ca1062(compilation, options, each => compilation.GetSemanticModel(each)), compilation, source, check);
        }

        private static bool Demands(OtherRule rule, Compilation compilation, string source, string check)
        {
            var tree = compilation.SyntaxTrees.Single();
            var start = source.IndexOf(check, StringComparison.Ordinal);
            var node = tree.GetRoot(TestContext.Current.CancellationToken).FindNode(new TextSpan(start, check.Length), getInnermostNodeForTie: true);
            return rule.WouldReportAt(new Place(compilation.GetSemanticModel(tree), node, node)) is not null;
        }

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
