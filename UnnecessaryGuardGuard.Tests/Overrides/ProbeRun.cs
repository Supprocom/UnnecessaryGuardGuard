using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Overrides
{
    /// <summary>Small helpers to run a <see cref="ProbeAnalyzer"/> over test sources.</summary>
    internal static class ProbeRun
    {
        public static Task VerifyAsync(string markup, ProbeAnalyzer analyzer, string? baseline = null) =>
            AnalyzerHarness.VerifyAsync(markup, new HarnessOptions { Baseline = baseline }, analyzer);

        public static Task<ImmutableArray<Diagnostic>> RunAsync(string source, ProbeAnalyzer analyzer, string? baseline = null) =>
            AnalyzerHarness.RunAsync(new HarnessOptions { Baseline = baseline }, analyzer, source);

        /// <summary>The IDs reported, without the summary, in report order.</summary>
        public static IReadOnlyList<string> Ids(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Where(d => d.Id != DiagnosticIds.Summary).Select(d => d.Id).ToList();

        public static string Summary(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Single(d => d.Id == DiagnosticIds.Summary).GetMessage(CultureInfo.InvariantCulture);

        public static string MessageOf(IEnumerable<Diagnostic> diagnostics, string id) =>
            diagnostics.Single(d => d.Id == id).GetMessage(CultureInfo.InvariantCulture);
    }
}
