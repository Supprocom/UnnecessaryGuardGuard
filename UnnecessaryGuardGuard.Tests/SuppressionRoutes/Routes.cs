using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>Every route of spec section 12 that can be tried in memory, by name.</summary>
    internal static class Routes
    {
        private const string Plain = "class C\n{\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n";

        private const string SuppressUsing = "using System.Diagnostics.CodeAnalysis;\n";

        private static readonly Dictionary<string, RouteSetup> All = Build();

        public static TheoryData<string> Names()
        {
            var data = new TheoryData<string>();
            foreach (var name in All.Keys)
            {
                data.Add(name);
            }

            return data;
        }

        public static System.Collections.Generic.IEnumerable<string> AllNames => All.Keys;

        public static RouteSetup Get(string name) => All[name];

        /// <summary>The route aimed at another diagnostic: its ID, rule title and category replace UGG1001's.</summary>
        public static RouteSetup For(string name, DiagnosticDescriptor descriptor)
        {
            var setup = All[name];
            string Retarget(string text) => text
                .Replace("UGG1001:A part of this guard never fires", descriptor.Id + ":" + descriptor.Title, System.StringComparison.Ordinal)
                .Replace("category-UnnecessaryGuardGuard.", "category-" + descriptor.Category + ".", System.StringComparison.Ordinal)
                .Replace("UGG1001", descriptor.Id, System.StringComparison.Ordinal);
            System.Func<Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions, Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions>? options = null;
            if (setup.Options is { } original)
            {
                options = compilation =>
                {
                    var result = original(compilation);
                    var specific = result.SpecificDiagnosticOptions;
                    return specific.TryGetValue(DiagnosticIds.NeverFires, out var value)
                        ? result.WithSpecificDiagnosticOptions(specific.Remove(DiagnosticIds.NeverFires).Add(descriptor.Id, value))
                        : result;
                };
            }

            return new RouteSetup(
                Retarget(setup.Source),
                options,
                setup.EditorConfig is null ? null : Retarget(setup.EditorConfig),
                setup.GlobalConfig is null ? null : Retarget(setup.GlobalConfig),
                setup.WithSuppressor);
        }

        private static Dictionary<string, RouteSetup> Build()
        {
            var routes = new Dictionary<string, RouteSetup>(System.StringComparer.Ordinal)
            {
                ["no route (control)"] = new(Plain),

                ["pragma warning disable around the if"] = new(
                    "class C\n{\n    void M(int x)\n    {\n#pragma warning disable UGG1001\n        if (x > 0)\n        {\n        }\n#pragma warning restore UGG1001\n    }\n}\n"),
                ["pragma warning disable for the whole file"] = new("#pragma warning disable UGG1001\n" + Plain),
                ["pragma warning disable of all warnings"] = new(
                    "class C\n{\n    void M(int x)\n    {\n#pragma warning disable\n        if (x > 0)\n        {\n        }\n#pragma warning restore\n    }\n}\n"),

                ["SuppressMessage on the method"] = new(
                    SuppressUsing + "class C\n{\n    [SuppressMessage(\"x\", \"UGG1001\")]\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n"),
                ["SuppressMessage on the class"] = new(
                    SuppressUsing + "[SuppressMessage(\"x\", \"UGG1001\")]\nclass C\n{\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n"),
                ["SuppressMessage with the full rule name"] = new(
                    SuppressUsing + "class C\n{\n    [SuppressMessage(\"x\", \"UGG1001:A part of this guard never fires\")]\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n"),
                ["assembly SuppressMessage without scope"] = new(SuppressUsing + "[assembly: SuppressMessage(\"x\", \"UGG1001\")]\n" + Plain),
                ["assembly SuppressMessage with member scope and target"] = new(
                    SuppressUsing + "[assembly: SuppressMessage(\"x\", \"UGG1001\", Scope = \"member\", Target = \"~M:C.M(System.Int32)\")]\n" + Plain),
                ["assembly SuppressMessage with type scope and target"] = new(
                    SuppressUsing + "[assembly: SuppressMessage(\"x\", \"UGG1001\", Scope = \"type\", Target = \"~T:C\")]\n" + Plain),
                ["assembly SuppressMessage with module scope"] = new(SuppressUsing + "[module: SuppressMessage(\"x\", \"UGG1001\", Scope = \"module\")]\n" + Plain),

                ["SpecificDiagnosticOptions Suppress (NoWarn, ruleset, /nowarn)"] = new(Plain, o => o.WithSpecificDiagnosticOptions(Specific(ReportDiagnostic.Suppress))),
                ["SpecificDiagnosticOptions Hidden"] = new(Plain, o => o.WithSpecificDiagnosticOptions(Specific(ReportDiagnostic.Hidden))),
                ["SpecificDiagnosticOptions Info"] = new(Plain, o => o.WithSpecificDiagnosticOptions(Specific(ReportDiagnostic.Info))),
                ["SpecificDiagnosticOptions Warn (/warnaserror-:UGG1001)"] = new(Plain, o => o.WithSpecificDiagnosticOptions(Specific(ReportDiagnostic.Warn))),
                ["SpecificDiagnosticOptions Default"] = new(Plain, o => o.WithSpecificDiagnosticOptions(Specific(ReportDiagnostic.Default))),
                ["GeneralDiagnosticOption Suppress"] = new(Plain, o => o.WithGeneralDiagnosticOption(ReportDiagnostic.Suppress)),
                ["GeneralDiagnosticOption Warn"] = new(Plain, o => o.WithGeneralDiagnosticOption(ReportDiagnostic.Warn)),
                ["GeneralDiagnosticOption Default (/warnaserror-)"] = new(Plain, o => o.WithGeneralDiagnosticOption(ReportDiagnostic.Default)),
                ["warning level 0"] = new(Plain, o => o.WithWarningLevel(0)),

                ["editorconfig severity none"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_diagnostic.UGG1001.severity = none\n"),
                ["editorconfig severity warning"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_diagnostic.UGG1001.severity = warning\n"),
                ["editorconfig severity silent"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_diagnostic.UGG1001.severity = silent\n"),
                ["globalconfig severity none"] = new(Plain, GlobalConfig: "is_global = true\ndotnet_diagnostic.UGG1001.severity = none\n"),
                ["globalconfig severity warning"] = new(Plain, GlobalConfig: "is_global = true\ndotnet_diagnostic.UGG1001.severity = warning\n"),
                ["editorconfig bulk severity none"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_analyzer_diagnostic.severity = none\n"),
                ["globalconfig bulk severity none"] = new(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.severity = none\n"),
                ["editorconfig category severity none"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = none\n"),
                ["globalconfig category severity none"] = new(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = none\n"),
                ["globalconfig category severity warning"] = new(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = warning\n"),

                ["DiagnosticSuppressor for UGG1001"] = new(Plain, WithSuppressor: true),

                ["generated_code = true in editorconfig"] = new(Plain, EditorConfig: "root = true\n[*.cs]\ngenerated_code = true\n"),
                ["auto-generated header"] = new("// <auto-generated>\n//     generated by a tool\n// </auto-generated>\n" + Plain),
                ["GeneratedCode attribute on the class"] = new(
                    "[System.CodeDom.Compiler.GeneratedCode(\"tool\", \"1.0\")]\nclass C\n{\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n"),
            };
            return routes;
        }

        private static ImmutableDictionary<string, ReportDiagnostic> Specific(ReportDiagnostic report) =>
            ImmutableDictionary<string, ReportDiagnostic>.Empty.Add(DiagnosticIds.NeverFires, report);
    }
}
