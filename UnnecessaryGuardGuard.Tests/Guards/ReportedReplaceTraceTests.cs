using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A replaced value that flows into the message of a diagnostic that is reported is on record: the reader sees the replacement
    /// in the report. It is traced, whether the value is read from a local, returned from a helper or formatted into the text.
    /// </summary>
    public sealed class ReportedReplaceTraceTests
    {
        private const string Stubs =
            "private static readonly Microsoft.CodeAnalysis.DiagnosticDescriptor Rule = new Microsoft.CodeAnalysis.DiagnosticDescriptor(\"X0001\", \"t\", \"m\", \"c\", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, true);\n"
            + "private static string? First(string[] xs) => xs.Length > 0 ? xs[0] : null;\n"
            + "private static readonly Microsoft.CodeAnalysis.Location Where = Microsoft.CodeAnalysis.Location.None;\n";

        [Theory]
        [InlineData("public void M(AnalysisContext ctx, string[] xs) { var r = First(xs) ?? \"none\"; ctx.ReportDiagnostic(Diagnostic.Create(Rule, Where, r)); }")]
        [InlineData("public void M(AnalysisContext ctx, string[] xs) { ctx.ReportDiagnostic(Diagnostic.Create(Rule, Where, Reason(xs))); }\nprivate static string Reason(string[] xs) { return First(xs) ?? \"none\"; }")]
        [InlineData("public void M(AnalysisContext ctx, string[] xs) { ctx.ReportDiagnostic(Diagnostic.Create(Rule, Where, string.Format(\"Override of {0}: {1}\", 1, Reason(xs)))); }\nprivate static string Reason(string[] xs) { return First(xs) ?? \"none\"; }")]
        [InlineData("public void M(AnalysisContext ctx, string[] xs, bool locked) { var message = string.Format(\"Override of {0}: {1}\", 1, Reason(xs)); var d = locked ? Diagnostic.Create(Rule, Where, message) : Diagnostic.Create(Rule, Where, message + \"!\"); ctx.ReportDiagnostic(d); }\nprivate static string Reason(string[] xs) { return First(xs) ?? \"none\"; }")]
        public async Task AReplaceThatFlowsIntoAReportedDiagnosticIsTracedAsync(string member)
        {
            var diagnostics = await GuardDiagnosticsAsync(Real(Stubs + member), RoslynOptions).ConfigureAwait(true);
            Assert.Empty(diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)));
        }

        [Theory]
        [InlineData("public void M(AnalysisContext ctx, string? p) { var r = p ?? \"none\"; Use(); }", "UGG3103", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)]
        [InlineData("public void M(AnalysisContext ctx, string? p) { var r = p ?? \"none\"; ctx.ReportDiagnostic(Diagnostic.Create(Rule, Where, 1)); }", "UGG3103", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)]
        [InlineData("public void M(AnalysisContext ctx, string? p) { ctx.ReportDiagnostic(Diagnostic.Create(Rule, Where, Reason(p))); var dropped = Reason(p); Use(); }\nprivate static string Reason(string? p) { return p ?? \"none\"; }", "UGG3103", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)]
        public async Task AReplaceThatIsNotRecordedByEveryCallerIsNotTracedAsync(string member, string id, Microsoft.CodeAnalysis.DiagnosticSeverity severity)
        {
            var diagnostics = await GuardDiagnosticsAsync(Real(Stubs + member), RoslynOptions).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, id, StringComparison.Ordinal));
            Assert.Equal(severity, found.Severity);
        }

        // A value handed to a method that only tests it, then hashes it: the hash, not the value, flows on. It is no trace, and UGG can't follow it to its end: Info.
        [Theory]
        [InlineData("public void Append(FingerprintBuilder builder, Node node) { builder.Add(node.Reference ?? \"null\"); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Info)]
        [InlineData("public void Append(Checker checker, string? reference) { checker.Check(reference ?? \"null\"); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)]
        [InlineData("public void Append(Checker checker, Node node) { checker.Check(node.Reference ?? \"null\"); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Info)]
        [InlineData("public void Append(Printer printer, Node node) { printer.Show(node.Reference ?? \"null\"); }", null)]
        [InlineData("public void Append(Printer printer, Node node) { printer.ShowWhen(node.Reference ?? \"null\"); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Info)]
        public async Task AValueThatIsOnlyTestedOrHashedIsNotTracedAsync(string member, Microsoft.CodeAnalysis.DiagnosticSeverity? expected)
        {
            const string types =
                "public sealed class Node { public string? Reference { get; set; } }\n"
                + "public sealed class FingerprintBuilder { private int _hash; public void Add(string value) { ArgumentNullException.ThrowIfNull(value); _hash = HashCode.Combine(_hash, System.Text.Encoding.UTF8.GetByteCount(value)); } }\n"
                + "public sealed class Checker { public void Check(string value) { ArgumentNullException.ThrowIfNull(value); if (value.Length > 8) { return; } } }\n"
                + "public sealed class Printer { public bool Verbose { get; set; } public void Show(string value) { Console.WriteLine(value); } public void ShowWhen(string value) { if (Verbose) { Console.WriteLine(value); } } }\n";
            var diagnostics = await GuardDiagnosticsAsync(types + member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (expected is null)
            {
                Assert.Empty(found);
                return;
            }

            Assert.Equal(expected, Assert.Single(found).Severity);
        }

        // A source type that keeps the argument is followed through its members, a positional record included.
        [Theory]
        [InlineData("public void M(string[] xs) { var held = new Held(First(xs) ?? \"none\"); Console.WriteLine(held.Text); }", null)]
        [InlineData("public void M(string? p) { var held = new Held(p ?? \"none\"); Use(); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning)]
        public async Task AValueKeptByASourceRecordIsFollowedThroughItsMembersAsync(string member, Microsoft.CodeAnalysis.DiagnosticSeverity? expected)
        {
            const string types =
                "private sealed record Held(string? Text);\n"
                + "private static string? First(string[] xs) => xs.Length > 0 ? xs[0] : null;\n";
            var diagnostics = await GuardDiagnosticsAsync(types + member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (expected is null)
            {
                Assert.Empty(found);
                return;
            }

            Assert.Equal(expected, Assert.Single(found).Severity);
        }

        // Every Info the follower gives says where it stopped: the call, or the kind of consumer, never an empty "paths end differently".
        [Theory]
        [InlineData("public void Append(FingerprintBuilder builder, Node node) { builder.Add(node.Reference ?? \"null\"); }", "stopped at Encoding.GetByteCount (no source)")]
        [InlineData("public void Append(Printer printer, Node node) { printer.ShowWhen(node.Reference ?? \"null\"); }", "reached only under a condition")]
        [InlineData("public string Append(Node node) { return node.Reference ?? \"null\"; }", "returned from a member visible outside the assembly")]
        public async Task EveryStopIsNamedAsync(string member, string expectedText)
        {
            const string types =
                "public sealed class Node { public string? Reference { get; set; } }\n"
                + "public sealed class FingerprintBuilder { private int _hash; public void Add(string value) { ArgumentNullException.ThrowIfNull(value); _hash = HashCode.Combine(_hash, System.Text.Encoding.UTF8.GetByteCount(value)); } }\n"
                + "public sealed class Printer { public bool Verbose { get; set; } public void ShowWhen(string value) { if (Verbose) { Console.WriteLine(value); } } }\n";
            var diagnostics = await GuardDiagnosticsAsync(types + member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Contains(expectedText, found.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }

        // The language operations that keep the value, each followed on to where the value ends.
        [Theory]
        [InlineData("public void M(string[] xs, int mode) { var text = mode switch { 1 => First(xs) ?? \"none\", _ => throw new ArgumentOutOfRangeException(nameof(mode)) }; Console.WriteLine(text); }", null, "")]
        [InlineData("public void M(string[]? a) { foreach (var s in a ?? Array.Empty<string>()) { Use(); } }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("public int M(string[] xs) { return (First(xs) ?? \"none\").Trim().Length; }", Microsoft.CodeAnalysis.DiagnosticSeverity.Info, "stopped at String.Trim (no source)")]
        [InlineData("private sealed class Receipt { public string Tag { get; } public Receipt(string tag) { Tag = tag; } }\npublic void M(string[] xs) { var r = new Receipt(First(xs) ?? \"none\"); Receipt? p = r; Console.WriteLine(p?.Tag); }", Microsoft.CodeAnalysis.DiagnosticSeverity.Info, "reached only under a condition [p?. ...] (reaches print or log")]
        [InlineData("private static bool TryGet(string[] xs, out string v) { v = First(xs) ?? \"none\"; return true; }\npublic void M(string[] xs) { TryGet(xs, out var got); Console.WriteLine(got); }", null, "")]
        [InlineData("public string M(string? p) { var s = p ?? \"a\"; var n = nameof(s); return n; }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("public int M(int[] arr, int? i) { return arr[i ?? 0]; }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, "flow=dropped")]
        [InlineData("public int M(int[] arr, int? i) { var k = i ?? 0; return arr[k]; }", Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, "flow=dropped")]
        public async Task AnOperationThatKeepsTheValueIsFollowedAsync(string member, Microsoft.CodeAnalysis.DiagnosticSeverity? expected, string expectedText)
        {
            const string common = "private static string? First(string[] xs) => xs.Length > 0 ? xs[0] : null;\n";
            var diagnostics = await GuardDiagnosticsAsync(common + member).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (expected is null)
            {
                Assert.True(found.Count == 0, string.Join(" | ", found.Select(d => d.Severity + " " + d.Properties["UggSiteFlow"] + " " + d.Location.GetLineSpan().StartLinePosition)));
                return;
            }

            var one = Assert.Single(found);
            Assert.Equal(expected, one.Severity);
            Assert.Contains(expectedText, one.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }

        // Printing the replaced value records nothing: a printed 0 looks like a real 0. A text of the branch's own does.
        [Theory]
        [InlineData(OutputKind.DynamicallyLinkedLibrary, "public static decimal Fee(decimal? rate) => TakerFee(rate);\nprivate static decimal TakerFee(decimal? rate) => rate ?? 0m;", "", true)]
        [InlineData(OutputKind.ConsoleApplication, "public static decimal Fee(decimal? rate) => TakerFee(rate);\nprivate static decimal TakerFee(decimal? rate) => rate ?? 0m;", "Console.WriteLine(Fees.Fee(null));", true)]
        [InlineData(OutputKind.ConsoleApplication, "public static int Count(int? count) => count ?? 0;", "Console.WriteLine(Fees.Count(null));", true)]
        [InlineData(OutputKind.ConsoleApplication, "private static void Show(int value) { Console.WriteLine(value); }\npublic static void Run(int? count) => Show(count ?? 0);", "Fees.Run(null);", true)]
        [InlineData(OutputKind.ConsoleApplication, "public static string Fee(decimal? rate) => rate?.ToString() ?? \"no rate is known\";", "Console.WriteLine(Fees.Fee(null));", false)]
        [InlineData(OutputKind.ConsoleApplication, "public static decimal Fee(decimal? rate) { if (rate is null) { Console.WriteLine(\"no rate is known\"); } return rate ?? 0m; }", "Console.WriteLine(Fees.Fee(null));", false)]
        public async Task APrintedReplacementIsNotARecordAsync(OutputKind outputKind, string members, string program, bool reported)
        {
            var source = "using System;\n" + program + "\npublic static class Fees\n{\n" + members + "\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default with { OutputKind = outputKind }, null, source).ConfigureAwait(true);
            var found = diagnostics.Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)).ToList();
            if (reported)
            {
                Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, Assert.Single(found).Severity);
                return;
            }

            Assert.Empty(found);
        }
    }
}
