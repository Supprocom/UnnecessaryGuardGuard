using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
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
            diagnostics.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, System.StringComparison.Ordinal)).Select(d => d.Id).ToList();

        public static void AssertIds(IEnumerable<Diagnostic> diagnostics, params string[] expected) =>
            Assert.Equal(expected.OrderBy(id => id, StringComparer.Ordinal), Ids(diagnostics).OrderBy(id => id, StringComparer.Ordinal), StringComparer.Ordinal);

        public static string Summary(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, System.StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);

        public static string MessageOf(IEnumerable<Diagnostic> diagnostics, string id) =>
            diagnostics.Single(d => string.Equals(d.Id, id, System.StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
    }
}
