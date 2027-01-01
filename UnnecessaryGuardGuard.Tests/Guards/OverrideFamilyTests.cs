using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Every place where one finding's report depends on another finding at the same site, with a row for whether an override of the
    /// subsuming ID leaves the subsumed one reported.
    /// </summary>
    public sealed class OverrideFamilyTests
    {
        private static string Wrap(string members) =>
            "using System;\nusing System.Collections.Generic;\npublic class C\n{\n    private static int _observed;\n    private static void Use() { _observed++; }\n\n" + members + "}\n";

        private static async Task<string> RunAsync(string members)
        {
            var seen = new ConcurrentQueue<NarrowingSite>();
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(seen.Enqueue), Wrap(members)).ConfigureAwait(true);
            var diagnostics = all
                .Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                .Select(d => string.Create(CultureInfo.InvariantCulture, $"{d.Id} {d.Severity} line {d.Location.GetLineSpan().StartLinePosition.Line + 1}"))
                .ToArray();
            var sites = seen
                .OrderBy(site => site.Diagnostic.Location.SourceSpan.Start)
                .Select(site => string.Create(CultureInfo.InvariantCulture, $"{site.Diagnostic.Id} line {site.Diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1}: {site.Status}"))
                .ToArray();
            return "diagnostics: [" + string.Join("; ", diagnostics) + "] sites: [" + string.Join("; ", sites) + "]";
        }

        private const string OverrideOf1001 = "        // UGG override: UGG1001\n        // Why: row\n";

        private const string OverrideOf1001And7001 = "        // UGG override: UGG1001, UGG7001\n        // Why: row\n";

        private const string OverrideOf7001 = "        // UGG override: UGG7001\n        // Why: row\n";

        private const string OverrideOf3104 = "        // UGG override: UGG3104\n        // Why: row\n";

        [Fact]
        public async Task RowClampWithAnOverriddenLimitsErrorKeepsItsUgg3104Async()
        {
            var text = await RunAsync("    public int M(int x)\n    {\n" + OverrideOf7001 + "        int y = Math.Min(x, 10);\n        return y;\n    }\n").ConfigureAwait(true);
            Assert.True(text.Contains("UGG3104 Error", StringComparison.Ordinal) || text.Contains("UGG3104 Info", StringComparison.Ordinal) || text.Contains("UGG3104 Info", StringComparison.Ordinal), "row 1 " + text);
        }

        [Fact]
        public async Task RowClassOneClampWithoutOverrideReportsOnlyClassOneAsync()
        {
            var text = await RunAsync("    public int M(int x)\n    {\n        if (x <= 0) { throw new ArgumentException(); }\n        Use();\n        int y = Math.Max(x, 1);\n        return y;\n    }\n").ConfigureAwait(true);
            // Line 10 is the Information for the zero .NET gives a meaning; the clamp on line 12 has no limit finding of its own.
            Assert.True(text.StartsWith("diagnostics: [UGG7001 Info line 10; UGG1001 Warning line 12]", StringComparison.Ordinal), "row 2 " + text);
        }

        [Fact]
        public async Task RowClassOneClampWithNoLimitsErrorKeepsItsUgg3104WhenClassOneIsOverriddenAsync()
        {
            var text = await RunAsync(
                "    public int M(int x)\n    {\n"
                + "        if (x < 0) { throw new ArgumentException(); }\n        Use();\n"
                + OverrideOf1001
                + "        int y = Math.Max(x, 0);\n        return y;\n    }\n").ConfigureAwait(true);
            // The UGG7001 Informations are for the zeros, which .NET gives a meaning.
            Assert.True(
                text.StartsWith("diagnostics: [UGG7001 Info line 10; UGG3104 Info line 14; UGG7001 Info line 14]", StringComparison.Ordinal)
                && text.Contains("reported as suggestion", StringComparison.Ordinal)
                && !text.Contains("UGG3004", StringComparison.Ordinal),
                "row 3a " + text);
        }

        [Fact]
        public async Task RowClassOneLiteralClampBehindAThrowingCheckLeavesOnlyUgg3104Async()
        {
            var onlyClassOneOverridden = await RunAsync("    public int M(int x)\n    {\n        if (x <= 0) { throw new ArgumentException(); }\n        Use();\n" + OverrideOf1001 + "        int y = Math.Max(x, 1);\n        return y;\n    }\n").ConfigureAwait(true);
            // The check above the clamp traces its limit, so the clamp's 1 is only a number in the code (UGG7006); line 10 is the zero .NET defines.
            Assert.True(
                onlyClassOneOverridden.StartsWith("diagnostics: [UGG7001 Info line 10; UGG3104 Info line 14; UGG7006 Info line 14]", StringComparison.Ordinal)
                && onlyClassOneOverridden.Contains("reported as suggestion", StringComparison.Ordinal),
                "row 3b " + onlyClassOneOverridden);

            var bothOverridden = await RunAsync("    public int M(int x)\n    {\n        if (x <= 0) { throw new ArgumentException(); }\n        Use();\n" + OverrideOf1001And7001 + "        int y = Math.Max(x, 1);\n        return y;\n    }\n").ConfigureAwait(true);
            // The throwing check above the clamp traces its limit, so there is no UGG7001 and the override that names it is stale.
            Assert.True(
                bothOverridden.StartsWith("diagnostics: [UGG7001 Info line 10; UGG3004 Warning line 12; UGG3104 Info line 14; UGG7006 Info line 14]", StringComparison.Ordinal)
                && bothOverridden.Contains("reported as suggestion", StringComparison.Ordinal),
                "row 3c " + bothOverridden);
        }

        [Fact]
        public async Task RowASecondClassOneFindingInTheSameFunctionIsReportedAfterTheFirstIsOverriddenAsync()
        {
            var text = await RunAsync(
                "    public void M(int x)\n    {\n"
                + "        if (x < 0) { throw new ArgumentException(); }\n"
                + "        Use();\n"
                + OverrideOf1001.Replace("row", "first", StringComparison.Ordinal)
                + "        if (x < 0) { throw new ArgumentException(); }\n"
                + "        Use();\n"
                + "        if (x < 0) { throw new ArgumentException(); }\n"
                + "        Use();\n"
                + "    }\n").ConfigureAwait(true);
            // The UGG7001 Informations are for the zeros, which .NET gives a meaning; the third check is the second Class 1 finding.
            Assert.True(
                text.StartsWith("diagnostics: [UGG7001 Info line 10; UGG7001 Info line 14; UGG1001 Warning line 16]", StringComparison.Ordinal)
                && !text.Contains("UGG3004", StringComparison.Ordinal),
                "row 4 " + text);
        }

        [Fact]
        public async Task RowAnOverrideOfTheGuardsOwnIdLeavesTheLimitsErrorAsync()
        {
            var text = await RunAsync("    public int M(int x)\n    {\n" + OverrideOf3104 + "        int y = Math.Min(x, 10);\n        return y;\n    }\n").ConfigureAwait(true);
            Assert.True(text.Contains("UGG7001 Warning", StringComparison.Ordinal), "row 5 " + text);
        }
    }
}
