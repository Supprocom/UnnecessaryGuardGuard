using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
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
        private static async Task<Diagnostic[]> GuardsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG31", StringComparison.Ordinal)).ToArray();
        }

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
            Assert.Contains("throws on some paths only", guard.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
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
    }
}
