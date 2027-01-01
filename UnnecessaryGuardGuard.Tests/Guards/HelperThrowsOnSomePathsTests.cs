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
            var found = await GuardsAsync(Shape.Replace("HELPER", "Require(DateTime.Now.Ticks > 0)", StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.Equal(3, found.Length);
            Assert.All(found, diagnostic => Assert.Equal(DiagnosticSeverity.Info, diagnostic.Severity));
            Assert.All(found, diagnostic => Assert.Contains("throws on some paths only", diagnostic.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal));
        }

        // Where what holds at the call implies the condition the helper throws on, the call is a trace.
        [Theory]
        [InlineData("if (x < 0) { Check(x); return; }", "if (value < 0)")]
        [InlineData("if (x < -5) { Check(x); return; }", "if (value < 0)")]
        [InlineData("if (x < 0) { Check(1); return; }", "if (value > 0)")]
        public async Task ACallWhoseThrowConditionIsImpliedIsATraceAsync(string branch, string test) =>
            Assert.Empty(await GuardsAsync(Implied(branch, test)).ConfigureAwait(true));

        [Theory]
        [InlineData("if (x < 0) { Check(x); return; }", "if (value < -5)")]
        [InlineData("if (x < 0) { Check(y); return; }", "if (value < 0)")]
        public async Task ACallWhoseThrowConditionIsNotImpliedStaysAnInfoAsync(string branch, string test)
        {
            var guard = Assert.Single(await GuardsAsync(Implied(branch, test)).ConfigureAwait(true));
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
        }

        // The implied condition records nothing where the call may not run or what it throws is dropped.
        [Theory]
        [InlineData("if (x < 0) { for (var i = 0; i < y; i++) { Check(x); } return; }", 0)]
        [InlineData("if (x < 0) { try { Check(x); } catch (InvalidOperationException) { } return; }", 1)]
        [InlineData("try { if (x < 0) { Check(x); return; } } catch (InvalidOperationException) { }", 1)]
        public async Task AnImpliedThrowThatMayNotRecordStaysAnInfoAsync(string branch, int emptyCatches)
        {
            var found = await GuardsAsync(Implied(branch, "if (value < 0)")).ConfigureAwait(true);

            var guard = Assert.Single(found, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
            Assert.Equal(emptyCatches, found.Count(d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal)));
            Assert.Equal(1 + emptyCatches, found.Length);
        }

        private static string Implied(string branch, string test) =>
            "using System;\npublic static class C\n{\n"
            + "    static void Check(int value) { " + test + " { throw new InvalidOperationException(\"no\"); } }\n"
            + "    static void Use() { }\n"
            + "    public static void M(int x, int y)\n    {\n        " + branch + "\n        Use();\n    }\n}\n";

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
        public async Task HelpersThatCallEachOtherAndNeverThrowAreReadToTheirEndAndAreNotThrowsOnSomePathsAsync()
        {
            var found = await GuardsAsync(
                "using System;\n"
                + "public static class C\n{\n"
                + "    static void Ping(int n) { if (n > 0) { Pong(n - 1); } }\n"
                + "    static void Pong(int n) { if (n > 0) { Ping(n - 1); } }\n"
                + "    public static string M(string? a)\n    {\n"
                + "        if (a is null)\n        {\n            Ping(3);\n            a = \"\";\n        }\n"
                + "        return a;\n    }\n}\n").ConfigureAwait(true);

            var guard = Assert.Single(found, d => !string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.DoesNotContain("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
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
        public async Task AChainOfHelpersThatNeverThrowsIsReadToItsEndWithNoDialHitAsync()
        {
            var found = await GuardsAsync(ThreeDeep).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.DoesNotContain("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.DoesNotContain("dial hit", await SummaryAsync(ThreeDeep, null).ConfigureAwait(true), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AChainOfSixHelpersWithAThrowAtItsEndIsReadToItsEndAndTheGuardIsAnInfoAsync()
        {
            var chain = new System.Text.StringBuilder("using System;\npublic static class C\n{\n");
            chain.Append("    static void H6(string value) { if (value.Length > 99) { throw new InvalidOperationException(\"no\"); } }\n");
            for (var i = 5; i >= 1; i--)
            {
                chain.Append(CultureInfo.InvariantCulture, $"    static void H{i}(string value) => H{i + 1}(value);\n");
            }

            chain.Append("    public static void M(string? a) { H1(a ?? \"none\"); }\n}\n");
            var found = await GuardsAsync(chain.ToString()).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
            Assert.Contains("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        private static string FiftyDeep(string leaf)
        {
            var source = new System.Text.StringBuilder("using System;\npublic static class C\n{\n");
            source.Append("    static void H50(int n) { " + leaf + " }\n");
            for (var i = 49; i >= 1; i--)
            {
                source.Append(CultureInfo.InvariantCulture, $"    static void H{i}(int n) => H{i + 1}(n);\n");
            }

            source.Append("    public static string M(string? a)\n    {\n        if (a is null)\n        {\n            H1(3);\n            a = \"\";\n        }\n        return a;\n    }\n}\n");
            return source.ToString();
        }

        [Fact]
        public async Task AFiftyDeepChainThatEndsInAConditionalThrowIsAnInfoAsync()
        {
            var found = await GuardsAsync(FiftyDeep("if (n > 9) { throw new InvalidOperationException(\"no\"); }")).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.Equal(DiagnosticSeverity.Info, guard.Severity);
            Assert.Contains("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFiftyDeepChainThatNeverThrowsIsNotAThrowsOnSomePathsFindingAsync()
        {
            var found = await GuardsAsync(FiftyDeep("_ = n;")).ConfigureAwait(true);

            var guard = Assert.Single(found);
            Assert.DoesNotContain("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ASelfRecursiveHelperThatNeverThrowsIsNotReadAsThrowingAndOneThatThrowsOnSomePathsIsAsync()
        {
            const string Template = "using System;\npublic static class C\n{\n    static void Loop(int n) { BODY }\n"
                + "    public static string M(string? a)\n    {\n        if (a is null)\n        {\n            Loop(3);\n            a = \"\";\n        }\n        return a;\n    }\n}\n";

            var quiet = await GuardsAsync(Template.Replace("BODY", "if (n > 0) { Loop(n - 1); }", StringComparison.Ordinal)).ConfigureAwait(true);
            var some = await GuardsAsync(Template.Replace("BODY", "if (n > 0) { Loop(n - 1); } else { throw new InvalidOperationException(\"no\"); }", StringComparison.Ordinal)).ConfigureAwait(true);

            Assert.DoesNotContain("throws on some paths only", Assert.Single(quiet).GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.Contains("throws on some paths only", Assert.Single(some, d => !string.Equals(d.Id, "UGG3105", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }
    }
}
