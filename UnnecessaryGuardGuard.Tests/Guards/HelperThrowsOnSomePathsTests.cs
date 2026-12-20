using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A failing side that calls a helper which throws on some paths only is not proven to throw: the guard is reported as an Info.
    /// A helper that always throws is a trace; one that never throws leaves the guard as it was. Every guard of the method is still walked.
    /// </summary>
    public sealed class HelperThrowsOnSomePathsTests
    {
        private static async Task<Diagnostic[]> GuardsAsync(string source, string? config = null)
        {
            var all = await AnalyzerHarness.RunAsync(new HarnessOptions { AnalyzerConfig = config }, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG31", StringComparison.Ordinal)).ToArray();
        }

        private static async Task<string> SummaryAsync(string source, string? config)
        {
            var all = await AnalyzerHarness.RunAsync(new HarnessOptions { AnalyzerConfig = config }, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
        }

        // A fallback passed through a three-deep chain of helpers, none of which throws.
        private const string ThreeDeep =
            "using System;\n"
            + "public static class C\n{\n"
            + "    static void Leaf(string value) { _ = value.Length; }\n"
            + "    static void Middle(string value) => Leaf(value);\n"
            + "    static void Outer(string value) => Middle(value);\n"
            + "    public static void M(string? a)\n    {\n"
            + "        Outer(a ?? \"none\");\n    }\n}\n";

        private const string Shape =
            "using System;\n"
            + "public static class C\n{\n"
            + "    static void Require(bool ok) { if (!ok) { throw new InvalidOperationException(\"no\"); } }\n"
            + "    static void Fail() { throw new InvalidOperationException(\"no\"); }\n"
            + "    static void Quiet(bool ok) { _ = ok; }\n"
            + "    public static string M(string? a, string? b, string? c)\n    {\n"
            + "        if (a is null)\n        {\n            HELPER;\n            a = \"\";\n        }\n"
            + "        if (b is null)\n        {\n            HELPER;\n            b = \"\";\n        }\n"
            + "        if (c is null)\n        {\n            HELPER;\n            c = \"\";\n        }\n"
            + "        return a + b + c;\n    }\n}\n";

        [Fact]
        public async Task GuardsThatCallAHelperThrowingOnSomePathsAreInfoAndAllWalkedAsync()
        {
            var found = await GuardsAsync(Shape.Replace("HELPER", "Require(false)", StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.Equal(3, found.Length);
            Assert.All(found, diagnostic => Assert.Equal(DiagnosticSeverity.Info, diagnostic.Severity));
            Assert.All(found, diagnostic => Assert.Contains("throws on some paths only", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal));
        }

        [Fact]
        public async Task GuardsThatCallAHelperThatAlwaysThrowsAreTracedAsync()
        {
            var found = await GuardsAsync(Shape.Replace("HELPER", "Fail()", StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.Empty(found);
        }

        [Fact]
        public async Task GuardsThatCallAHelperThatNeverThrowsAreReportedAsBeforeAsync()
        {
            var found = await GuardsAsync(Shape.Replace("HELPER", "Quiet(false)", StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.Equal(3, found.Length);
            Assert.All(found, diagnostic => Assert.DoesNotContain("throws on some paths only", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal));
        }

        [Fact]
        public async Task HelpersThatCallEachOtherDoNotRecurseWithoutEndAsync()
        {
            var found = await GuardsAsync(
                "using System;\n"
                + "public static class C\n{\n"
                + "    static void Ping(int n) { if (n > 0) { Pong(n - 1); } else { throw new InvalidOperationException(\"no\"); } }\n"
                + "    static void Pong(int n) { if (n > 0) { Ping(n - 1); } else { throw new InvalidOperationException(\"no\"); } }\n"
                + "    public static string M(string? a)\n    {\n"
                + "        if (a is null)\n        {\n            Ping(3);\n            a = \"\";\n        }\n"
                + "        return a;\n    }\n}\n").ConfigureAwait(true);

            Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, found[0].Severity);
        }

        [Fact]
        public async Task HelpersThatCallEachOtherAndNeverThrowStayUnprovenAsync()
        {
            var found = await GuardsAsync(
                "using System;\n"
                + "public static class C\n{\n"
                + "    static void Ping(int n) { if (n > 0) { Pong(n - 1); } }\n"
                + "    static void Pong(int n) { if (n > 0) { Ping(n - 1); } }\n"
                + "    public static string M(string? a)\n    {\n"
                + "        if (a is null)\n        {\n            Ping(3);\n            a = \"\";\n        }\n"
                + "        return a;\n    }\n}\n").ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
            Assert.Contains("ugg_limit_helper_body_depth", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFallbackPassedToAHelperThatThrowsOnSomePathsIsInfoAsync()
        {
            var found = await GuardsAsync(
                "using System;\n"
                + "public static class C\n{\n"
                + "    static void Register(string name, string value) { if (value.Length > 99) { throw new InvalidOperationException(name); } }\n"
                + "    public static void M(string? a)\n    {\n"
                + "        Register(\"a\", a ?? \"absent\");\n    }\n}\n").ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
        }

        [Fact]
        public async Task AFallbackPassedToAHelperThatNeverThrowsStaysAWarningAsync()
        {
            var found = await GuardsAsync(
                "using System;\n"
                + "public static class C\n{\n"
                + "    static void Register(string name, string value) { _ = name; _ = value; }\n"
                + "    public static void M(string? a)\n    {\n"
                + "        Register(\"a\", a ?? \"absent\");\n    }\n}\n").ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, guard.Severity);
        }

        [Fact]
        public async Task AChainDeeperThanTheHelperBodyDepthIsAnInfoWithTheCapWordingAndADialHitAsync()
        {
            var found = await GuardsAsync(ThreeDeep).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
            var text = guard.GetMessage(CultureInfo.InvariantCulture);
            Assert.Contains("UGG stopped reading helpers at depth 2 (ugg_limit_helper_body_depth) before it could tell whether C.Outer throws", text, StringComparison.Ordinal);
            Assert.Contains("helper body depth", await SummaryAsync(ThreeDeep, null).ConfigureAwait(true), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AChainWithinTheRaisedHelperBodyDepthThatNeverThrowsIsAWarningAndNoDialHitAsync()
        {
            const string Config = "ugg_limit_helper_body_depth = 4";
            var found = await GuardsAsync(ThreeDeep, Config).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Warning, guard.Severity);
            Assert.DoesNotContain("helper body depth", await SummaryAsync(ThreeDeep, Config).ConfigureAwait(true), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheDialHitIsCountedOncePerDistinctSiteNotPerReadAsync()
        {
            const string Chain =
                "    static void Leaf(string value) { _ = value.Length; }\n"
                + "    static void Middle(string value) => Leaf(value);\n"
                + "    static void Outer(string value) => Middle(value);\n";
            var one = "using System;\npublic static class C\n{\n" + Chain
                + "    public static void M(string? a) { Outer(a ?? \"none\"); }\n}\n";
            var two = "using System;\npublic static class C\n{\n" + Chain
                + "    public static void M(string? a) { Outer(a ?? \"none\"); }\n"
                + "    public static void N(string? a) { Outer(a ?? \"other\"); }\n}\n";

            Assert.Contains("helper body depth 1", await SummaryAsync(one, null).ConfigureAwait(true), StringComparison.Ordinal);
            Assert.Contains("helper body depth 2", await SummaryAsync(two, null).ConfigureAwait(true), StringComparison.Ordinal);
            Assert.Equal(await SummaryAsync(two, null).ConfigureAwait(true), await SummaryAsync(two, null).ConfigureAwait(true));
        }

        [Fact]
        public async Task TwoHitSitesInOneMemberAreTwoRowsAndTwoInTheSummaryAsync()
        {
            const string Chain =
                "    static void Leaf(string value) { _ = value.Length; }\n"
                + "    static void Middle(string value) => Leaf(value);\n"
                + "    static void Outer(string value) => Middle(value);\n";
            var source = "using System;\npublic static class C\n{\n" + Chain
                + "    public static void M(string? a, string? b) { Outer(a ?? \"none\"); Outer(b ?? \"other\"); }\n}\n";
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue), source).ConfigureAwait(true);

            var rows = narrowings.Count(site => site.Dial is { Kind: DialKind.HelperBodyDepth });
            var summary = all.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Equal(2, rows);
            Assert.Contains("helper body depth " + rows.ToString(CultureInfo.InvariantCulture), summary, StringComparison.Ordinal);
            Assert.DoesNotContain("couldn't finish", summary, StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheDepthCutIsADialRowWithItsCapAndSettingAndIsNotUnfinishedAsync()
        {
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue), ThreeDeep).ConfigureAwait(true);

            var row = Assert.Single(narrowings, site => site.Dial is { Kind: DialKind.HelperBodyDepth });
            Assert.Equal("dial hit: helper body depth; the limit in force is 2 (ugg_limit_helper_body_depth)", row.Status);
            var summary = all.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Contains("helper body depth 1", summary, StringComparison.Ordinal);
            Assert.DoesNotContain("couldn't finish", summary, StringComparison.Ordinal);
        }
    }
}
