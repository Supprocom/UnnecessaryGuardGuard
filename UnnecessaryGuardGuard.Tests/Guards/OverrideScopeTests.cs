using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>An override covers only the ID it names: overriding the limits error (UGG7001) of a guard must not decide the guard's own UGG3105.</summary>
    public sealed class OverrideScopeTests
    {
        private const string LimitsOverride =
            "        // UGG override: UGG7001\n"
            + "        // Why: the field count of the format\n";

        private const string LiteralLimitOverride =
            "        // UGG override: UGG7006\n"
            + "        // Why: the field count of the format\n";

        private const string BothOverrides =
            "        // UGG override: UGG7001, UGG3105\n"
            + "        // Why: the field count of the format; skips a line with the wrong field count\n";

        private static string Source(string overrideBlock, string skipBody) =>
            "using System;\nusing System.Collections.Generic;\npublic class C\n{\n"
            + "    private static int _observed;\n    private static void Use(string[] f) { _observed += f.Length; }\n    private int _counted;\n    public void PrintCounted() => Console.WriteLine(_counted);\n\n"
            + "    public void M(string[] lines, List<int> malformed)\n    {\n"
            + "        var number = 0;\n        foreach (var line in lines)\n        {\n"
            + "            number++;\n            var f = line.Split(',');\n"
            + overrideBlock
            + "            if (f.Length != 3)\n            {\n"
            + "                " + skipBody + "\n                continue;\n            }\n\n"
            + "            Use(f);\n        }\n    }\n}\n";

        private sealed record Outcome(string[] Diagnostics, string[] Sites, string[] Listed)
        {
            public string Text => "diagnostics: " + string.Join(" | ", Diagnostics) + "\n    sites: " + string.Join(" | ", Sites) + "\n    listed: " + string.Join(" | ", Listed);

            public string StatusOf(string id) =>
                Sites.Where(s => s.StartsWith(id + " ", StringComparison.Ordinal)).Select(s => s[(s.IndexOf("status=", StringComparison.Ordinal) + 7)..]).SingleOrDefault() ?? "no site";
        }

        private static async Task<Outcome> RunAsync(string source)
        {
            var seen = new ConcurrentQueue<NarrowingSite>();
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(seen.Enqueue), source).ConfigureAwait(true);
            var listed = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new OverrideListingAnalyzer(), source).ConfigureAwait(true);
            return new Outcome(
                all.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                    .Select(d => string.Create(CultureInfo.InvariantCulture, $"{d.Id} {d.Severity}"))
                    .ToArray(),
                seen.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start)
                    .Select(site => string.Create(CultureInfo.InvariantCulture, $"{site.Diagnostic.Id} rule={site.Rule ?? site.Diagnostic.Properties[DiagnosticProperties.SiteRule]} status={site.Status}"))
                    .ToArray(),
                listed.Select(d => d.Id).Where(id => id.StartsWith("UGGO", StringComparison.Ordinal)).OrderBy(id => id, StringComparer.Ordinal).ToArray());
        }

        [Fact]
        public async Task OverridingTheLimitsErrorLeavesTheGuardsOwnUgg3105ReportedAsync()
        {
            var outcome = await RunAsync(Source(LimitsOverride, string.Empty)).ConfigureAwait(true);
            Assert.True(outcome.Diagnostics.Any(d => d.StartsWith("UGG3105", StringComparison.Ordinal)), "(a) the UGG7001 override hid the UGG3105:\n    " + outcome.Text);
            Assert.DoesNotContain(outcome.Diagnostics, d => d.StartsWith("UGG7001", StringComparison.Ordinal));
            Assert.StartsWith("reported", outcome.StatusOf("UGG3105"), StringComparison.Ordinal);
            Assert.Contains("UGGO7001", outcome.Listed, StringComparer.Ordinal);
        }

        private static readonly string[] ExpectedWithoutOverride = { "UGG3105 Warning", "UGG7001 Warning" };

        [Fact]
        public async Task WithoutAnOverrideBothTheLimitsErrorAndTheGuardAreReportedAsync()
        {
            var outcome = await RunAsync(Source(string.Empty, string.Empty)).ConfigureAwait(true);
            Assert.True(outcome.Diagnostics.OrderBy(d => d, StringComparer.Ordinal).SequenceEqual(ExpectedWithoutOverride, StringComparer.Ordinal), "(b) " + outcome.Text);
            Assert.Equal("reported as warning", outcome.StatusOf("UGG3105"));
        }

        [Fact]
        public async Task OverridingTheLimitsErrorOfATracedGuardLeavesItTracedAsync()
        {
            var outcome = await RunAsync(Source(LiteralLimitOverride, "_counted++;")).ConfigureAwait(true);
            // The skip is counted, so the limit is traced: what is left is its number in the code (UGG7006), which the override covers.
            Assert.True(outcome.Diagnostics.Length == 0, "(c) " + outcome.Text);
            Assert.True(outcome.StatusOf("UGG3105").StartsWith("traced", StringComparison.Ordinal), "(c) " + outcome.Text);
        }

        [Fact]
        public async Task OverridingBothIdsReportsNothingAndListsBothAsync()
        {
            var outcome = await RunAsync(Source(BothOverrides, string.Empty)).ConfigureAwait(true);
            Assert.True(outcome.Diagnostics.Length == 0, "(d) " + outcome.Text);
            Assert.True(string.Equals(outcome.StatusOf("UGG3105"), "overridden", StringComparison.Ordinal), "(d) " + outcome.Text);
            Assert.Contains("UGGO7001", outcome.Listed, StringComparer.Ordinal);
            Assert.Contains("UGGO3105", outcome.Listed, StringComparer.Ordinal);
        }
    }
}
