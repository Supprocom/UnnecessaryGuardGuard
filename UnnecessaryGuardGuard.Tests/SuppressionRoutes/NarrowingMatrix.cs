using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>The routes of spec 12 plus the severity routes of the narrowing tiers, aimed at one narrowing descriptor.</summary>
    internal static class NarrowingMatrix
    {
        public static readonly string[] Ids = { "UGG3101", "UGG3102", "UGG3103", "UGG3104", "UGG3105", "UGG3106", "UGG3002" };

        private static readonly Dictionary<string, Func<DiagnosticDescriptor, RouteSetup>> Extra = new(StringComparer.Ordinal)
        {
            ["TreatWarningsAsErrors (general Error)"] = d => new RouteSetup(Plain, o => o.WithGeneralDiagnosticOption(ReportDiagnostic.Error)),
            ["WarningsAsErrors naming the ID (specific Error)"] = d => new RouteSetup(
                Plain,
                o => o.WithSpecificDiagnosticOptions(ImmutableDictionary<string, ReportDiagnostic>.Empty.Add(d.Id, ReportDiagnostic.Error))),
            ["editorconfig ID severity error"] = d => new RouteSetup(Plain, EditorConfig: "root = true\n[*.cs]\ndotnet_diagnostic." + d.Id + ".severity = error\n"),
            ["globalconfig Silent category severity error"] = d => new RouteSetup(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-" + UggDescriptors.SilentCategory + ".severity = error\n"),
            ["globalconfig Silent category severity warning"] = d => new RouteSetup(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-" + UggDescriptors.SilentCategory + ".severity = warning\n"),
            ["globalconfig Silent category severity none"] = d => new RouteSetup(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-" + UggDescriptors.SilentCategory + ".severity = none\n"),
            ["globalconfig Loud category severity error"] = d => new RouteSetup(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-" + UggDescriptors.LoudCategory + ".severity = error\n"),
            ["globalconfig Loud category severity none"] = d => new RouteSetup(Plain, GlobalConfig: "is_global = true\ndotnet_analyzer_diagnostic.category-" + UggDescriptors.LoudCategory + ".severity = none\n"),
        };

        private const string Plain = "class C\n{\n    void M(int x)\n    {\n        if (x > 0)\n        {\n        }\n    }\n}\n";

        public static IEnumerable<string> RouteNames => Routes.AllNames.Concat(Extra.Keys);

        public static RouteSetup Setup(string route, DiagnosticDescriptor descriptor) =>
            Extra.TryGetValue(route, out var make) ? make(descriptor) : Routes.For(route, descriptor);

        public static DiagnosticDescriptor Descriptor(string id, bool locked) => UggDescriptors.ForNarrowing(id, locked);

        /// <summary>What the three queries returned for the probe, as one word per query result.</summary>
        public static async Task<string> OutcomeAsync(string route, string id, bool locked)
        {
            var descriptor = Descriptor(id, locked);
            var outcome = await RouteRunner.RunAsync(Setup(route, descriptor), descriptor).ConfigureAwait(false);
            var words = new[] { outcome.AnalyzerDiagnostics, outcome.AllDiagnostics, outcome.ResultDiagnostics }.Select(Word).Distinct(StringComparer.Ordinal).ToList();
            return string.Join("/", words);
        }

        private static string Word(ImmutableArray<Diagnostic> diagnostics) =>
            diagnostics.IsEmpty ? "none" : string.Join("+", diagnostics.Select(d => d.IsSuppressed ? "suppressed" : d.Severity.ToString()));
    }
}
