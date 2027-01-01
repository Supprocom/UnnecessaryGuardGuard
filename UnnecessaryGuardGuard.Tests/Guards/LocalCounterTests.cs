using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A counter in a local is a record of a skip, or of a default taken, when every path after the count prints or throws on it before it is set anew.</summary>
    public sealed class LocalCounterTests
    {
        private static async Task<Diagnostic[]> ReportedAsync(string body, string id)
        {
            var source = "#nullable enable\nusing System;\nusing System.Collections.Generic;\npublic static class C\n{\n" + body + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal) && d.Severity != DiagnosticSeverity.Hidden).ToArray();
        }

        private static string Skip(string declare, string after) =>
            "public static int Run(List<int> values, bool verbose) { var sum = 0; " + declare + " foreach (var value in values) { if (value > 100) { dropped++; continue; } sum += value; } " + after + " return sum; }";

        [Theory]
        [InlineData("Console.Error.WriteLine($\"{dropped} left out.\");")]
        [InlineData("if (dropped > 0) Console.Error.WriteLine($\"{dropped} left out.\");")]
        [InlineData("if (dropped > 0) throw new InvalidOperationException(\"left out\");")]
        [InlineData("if (dropped != 0) throw new InvalidOperationException($\"{dropped} left out\");")]
        public async Task ACountedSkipWhoseCountIsSaidIsRecordedAsync(string after) =>
            Assert.Empty(await ReportedAsync(Skip("var dropped = 0;", after), "UGG3105").ConfigureAwait(true));

        [Theory]
        [InlineData("")]
        // Returned is not printed, logged or thrown on.
        [InlineData("return sum + dropped;")]
        [InlineData("dropped = 0; Console.Error.WriteLine($\"{dropped} left out.\");")]
        [InlineData("if (verbose) Console.Error.WriteLine($\"{dropped} left out.\");")]
        [InlineData("if (verbose) return sum; Console.Error.WriteLine($\"{dropped} left out.\");")]
        public async Task ACountedSkipWhoseCountMayGoUnsaidIsReportedAsync(string after) =>
            Assert.NotEmpty(await ReportedAsync(Skip("var dropped = 0;", after), "UGG3105").ConfigureAwait(true));

        [Fact]
        public async Task ACountSetAnewForEveryRoundAndPrintedAfterwardsIsReportedAsync() =>
            Assert.NotEmpty(await ReportedAsync(
                "public static int Run(List<List<int>> groups) { var sum = 0; var dropped = 0; foreach (var group in groups) { dropped = 0; foreach (var value in group) { if (value > 100) { dropped++; continue; } sum += value; } } Console.Error.WriteLine($\"{dropped} left out.\"); return sum; }",
                "UGG3105").ConfigureAwait(true));

        private static string Sum(string count, string after) =>
            "private static int _missing; public static decimal Run(decimal?[] rates) { var sum = 0m; var missing = 0; foreach (var rate in rates) { " + count + " sum += rate ?? 0m; } " + after + " return sum; }";

        [Theory]
        [InlineData("if (rate is null) { missing++; }", "Console.Error.WriteLine($\"{missing} missing.\");")]
        [InlineData("if (rate is null) { _missing++; }", "Console.Error.WriteLine($\"{_missing} missing.\");")]
        [InlineData("if (rate == null) { missing += 1; }", "if (missing > 0) throw new InvalidOperationException(\"missing\");")]
        public async Task ADefaultCountedWhereItIsTakenAndSaidIsRecordedAsync(string count, string after) =>
            Assert.Empty(await ReportedAsync(Sum(count, after), "UGG3103").ConfigureAwait(true));

        [Theory]
        [InlineData("if (rate is null) { missing++; }", "")]
        [InlineData("missing++;", "Console.Error.WriteLine($\"{missing} rates.\");")]
        [InlineData("if (rate is null && sum > 0) { missing++; }", "Console.Error.WriteLine($\"{missing} missing.\");")]
        public async Task ADefaultNotCountedOnEveryNullPathIsReportedAsync(string count, string after) =>
            Assert.NotEmpty(await ReportedAsync(Sum(count, after), "UGG3103").ConfigureAwait(true));
    }
}
