using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// The trace rule (spec 2.2, "Traces"; 5): a traced narrowing raises no diagnostic; a traceless one is reported in the four
    /// shapes of the spec; anything else is traced by its own meaning. One must-flag and one must-not-flag row per trace and shape.
    /// </summary>
    public sealed class TraceRuleTests
    {
        private const string Helpers =
            "public sealed class Slot { public int valid; }\n"
            + "public sealed class QuietSlot { public int valid; }\n"
            + "public enum Outcome { Ok, Failed }\n"
            + "public interface ISink { void Send(int count); }\n"
            + "public sealed class Logger { public void LogWarning(string m) { } public void LogInformation(string m) { } public void LogDebug(string m) { } }\n"
            + "private readonly Logger _logger = new Logger();\n"
            + "private int _seen;\n"
            + "private int _unprinted;\n"
            + "private int _lost;\n"
            + "private string _reason = string.Empty;\n"
            + "private string _storedOnly = string.Empty;\n"
            + "public int Unprinted => _unprinted;\n"
            + "public string StoredOnly => _storedOnly;\n"
            + "public void ReportRecorded(Slot s) { _logger.LogInformation(_seen.ToString(System.Globalization.CultureInfo.InvariantCulture)); _logger.LogWarning(_reason); _logger.LogWarning(s.valid.ToString(System.Globalization.CultureInfo.InvariantCulture)); }\n"
            + "public static int One(int x) => x;\n"
            + "public static int Compute(string s) => s.Length * 2;\n";

        // member, the narrowing IDs reported, the rules of every site in source order.
        public static TheoryData<string, string, string> Rows() => new()
        {
            // throws
            { "public void M(int[] xs) { foreach (var x in xs) { if (x < 0) throw new ArgumentException(); Use(); } }", "", "trace:throws" },
            // returned failure values (15 Dec reversal): false, null, a failure member and Try-pattern false are not traces; IsPositive is the answer itself
            { "public bool M(object? o) { if (o == null) return false; return true; }", "UGG3102", "traceless:constant" },
            { "public bool TryRead(object? o, out int v) { v = 0; if (o == null) return false; v = 1; return true; }", "UGG3102", "traceless:constant" },
            { "public string? Find(object? o) { if (o == null) return null; return \"ok\"; }", "UGG3102", "traceless:constant" },
            { "public bool IsPositive(int x) { if (x <= 0) return false; return true; }", "", "own-meaning:answer-itself" },
            { "public Outcome M(object? o) { if (o == null) return Outcome.Failed; return Outcome.Ok; }", "UGG3103", "traceless:constant" },
            { "public Outcome M(object? o) { if (o == null) return Outcome.Ok; return Outcome.Failed; }", "UGG3103", "traceless:constant" },
            // logs: Information and above traces, Debug and a [Conditional] method do not
            { "public int M(object? o) { if (o == null) { _logger.LogWarning(\"none\"); return 0; } return 1; }", "", "trace:logs" },
            { "public int M(object? o) { if (o == null) { _logger.LogInformation(\"none\"); return 0; } return 1; }", "", "trace:logs" },
            { "public int M(object? o) { if (o == null) { _logger.LogDebug(\"none\"); return 0; } return 1; }", "UGG3103", "traceless:constant" },
            { "public int M(object? o) { if (o == null) { Debug.WriteLine(\"none\"); return 0; } return 1; }", "UGG3103", "traceless:constant" },
            { "public int M(object? o) { if (o == null) { Math.Log(2); return 0; } return 1; }", "UGG3103", "traceless:constant" },
            // counts: only a count that the code then logs, prints or throws on
            { "public int M(object? o) { if (o == null) { _seen++; return 0; } return 1; }", "", "trace:counts" },
            { "public int M(object? o) { if (o == null) { _unprinted++; return 0; } return 1; }", "UGG3103", "traceless:constant" },
            { "public int M(object? o) { if (o == null) { _lost++; return 0; } return 1; }", "UGG3103", "traceless:constant" },
            // reason: only a stored reason that the code then logs, prints or throws on
            { "public int M(object? o) { if (o == null) { _reason = \"none\"; return 0; } return 1; }", "", "trace:reason" },
            { "public int M(object? o) { if (o == null) { _storedOnly = \"none\"; return 0; } return 1; }", "UGG3103", "traceless:constant" },
            { "public int M(object? o, Slot output) { if (o == null) { output.valid = 0; return 0; } return 1; }", "", "trace:reason" },
            { "public int M(object? o, QuietSlot output) { if (o == null) { output.valid = 0; return 0; } return 1; }", "UGG3103", "traceless:constant" },
            // shape 1: a constant, default or empty value in place; a computed one only in a default or discard arm
            { "public int M(object? o) { if (o == null) return 0; return 1; }", "UGG3103", "traceless:constant" },
            { "public int M(object? o) { if (o == null) return default; return 1; }", "UGG3103", "traceless:default" },
            { "public int[] M(object? o) { if (o == null) return []; return new int[1]; }", "UGG3103", "traceless:empty" },
            { "public int M(string s, object? o) { if (o == null) return Compute(s); return 1; }", "", "own-meaning:computed-in-if" },
            { "public int M(string kind) => kind switch { \"a\" => 1, _ => One(Compute(\"b\")) };", "UGG3103", "traceless:computed-in-arm" },
            { "public int M(string kind) => kind switch { \"a\" => 1, _ => One(kind.Length) };", "", "dispatch:reads-switched-value" },
            { "public int M(string kind) => kind switch { \"a\" => 1, _ => throw new UnreachableException(\"listed\") };", "", "assertion" },
            { "public int[] M(string kind) => kind switch { \"a\" => new[] { 1 }, _ => [] };", "UGG3103", "traceless:empty" },
            { "public int M(string kind) { switch (kind) { case \"a\": return 1; default: return Compute(\"b\"); } }", "UGG3103", "traceless:computed-in-arm" },
            { "public int M(string kind) { switch (kind) { case \"a\": return 1; default: return One(kind.Length); } }", "", "dispatch:reads-switched-value" },
            // assertions
            { "public int M(string? s) { if (s == null) throw new UnreachableException(\"never\"); return s.Length; }", "", "assertion" },
            { "public int M(string? s) => (s ?? throw new UnreachableException(\"never\")).Length;", "", "assertion" },
            // shape 2: a skip of an input; a drop; a skip of a value that is not an input
            { "public void M(int x) { if (x < 0) return; Use(); }", "UGG3105", "traceless:input-skip" },
            { "public void M(int[] xs) { foreach (var x in xs) { if (x < 0) continue; Use(); } }", "UGG3105", "traceless:input-skip" },
            { "public void M(Row[] rows) { foreach (var row in rows) { if (row.IsPadding) continue; Use(); } }", "UGG3002", "traceless:drop" },
            { "public void M(Row[] rows) { foreach (var row in rows) { if (row.IsPadding) { _seen++; continue; } Use(); } }", "", "trace:counts" },
            { "public void M() { var pending = new List<int>(); if (pending.Count == 0) return; Use(); }", "", "own-meaning:not-an-input" },
            { "public void M(int n) { var work = new List<int>(n); if (work.Count == 0) return; Use(); }", "UGG3105", "traceless:input-skip" },
            { "public void M(List<int> xs) { var work = xs; if (work.Count == 0) return; Use(); }", "UGG3105", "traceless:input-skip" },
            // shape 3: a catch that records nothing, whatever it returns
            { "public void M() { try { Use(); } catch (FormatException) { } }", "UGG3106", "traceless:swallow" },
            { "public void M() { try { Use(); } catch (FormatException) { _logger.LogWarning(\"x\"); } }", "", "trace:logs" },
            { "public int M(string s) { try { return int.Parse(s); } catch (FormatException) { return Compute(s); } }", "UGG3103", "traceless:catch-replace" },
            { "public int M(string s) { try { return int.Parse(s); } catch (FormatException) { _logger.LogInformation(\"x\"); return Compute(s); } }", "", "trace:logs" },
            { "public int M(string s) { try { return int.Parse(s); } catch (FormatException) { return 0; } }", "UGG3103", "traceless:catch-replace" },
            { "public bool M(string s) { try { return int.Parse(s) > 0; } catch (FormatException) { return false; } }", "UGG3106", "traceless:swallow" },
            // shape 4: a clamp of a value that is not a configuration limit
            { "public int M(int x, int hi) => Math.Clamp(x, 0, hi);", "UGG3104", "traceless:clamp" },
            { "public int M(int x, int hi) { _seen++; return Math.Clamp(x, 0, hi); }", "UGG3104", "traceless:clamp" },
        };

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task EveryTraceAndShapeIsDecidedByItsRuleAsync(string member, string reported, string rules)
        {
            var diagnostics = await GuardDiagnosticsAsync(Helpers + member).ConfigureAwait(true);
            var sites = await SitesAsync(Helpers + member).ConfigureAwait(true);
            Assert.Equal(reported, string.Join(",", diagnostics.Select(d => d.Id)));
            Assert.Equal(rules, string.Join(",", sites.Select(site => site.Rule)));
        }

        [Fact]
        public async Task AClampOfAConfigurationLimitIsNotReportedAsync()
        {
            const string members =
                "public int M(Options o, int hi) => Math.Clamp(o.Max, 0, hi);\n"
                + "public int N(int x, int hi) => Math.Clamp(x, 0, hi);\n"
                + "}\n[UnnecessaryGuardGuard.Configuration] public sealed class Options { public int Max { get; set; } }\n"
                + "namespace UnnecessaryGuardGuard { public sealed class ConfigurationAttribute : Attribute { } }\n"
                + "public class Unused\n{\n";
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("UGG3104", Assert.Single(diagnostics).Id);
            Assert.Equal("own-meaning:configuration-limit,traceless:clamp", string.Join(",", sites.Select(site => site.Rule)));
        }

        [Fact]
        public async Task ARefusingCallerDoesNotTraceTheArmThatSubstitutedAnEmptyListAsync()
        {
            const string members =
                "public int[] ReadIdList(string kind) => kind switch { \"a\" => new[] { 1 }, _ => [] };\n"
                + "public int[] Caller(string kind) { var ids = ReadIdList(kind); if (ids.Length == 0) throw new ArgumentException(\"no ids\"); return ids; }\n";
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            Assert.Equal("UGG3103", Assert.Single(diagnostics).Id);
        }

        [Fact]
        public async Task ATracedSiteIsListedWithItsTraceAndNeedsNoOverrideAsync()
        {
            var sites = await SitesAsync(Helpers + "public int M(object? o) { if (o == null) { _logger.LogWarning(\"none\"); return 0; } return 1; }").ConfigureAwait(true);
            var site = Assert.Single(sites);
            Assert.Equal("traced, not reported", site.Status);
            Assert.Equal("trace:logs", site.Rule);
        }

        // An override at a narrowing that is traced matches no finding: UGG3004.
        [Theory]
        [InlineData("int", "if (o == null) { _logger.LogWarning(\"none\"); return 0; }", "UGG3103")]
        [InlineData("int", "if (o == null) { _seen++; return 0; }", "UGG3103")]
        [InlineData("int", "if (o == null) throw new ArgumentException();", "UGG3101")]
        [InlineData("bool", "if (o == null) { _logger.LogWarning(\"none\"); return false; }", "UGG3102")]
        public async Task AnOverrideAtATracedNarrowingIsStaleAsync(string returnType, string statement, string id)
        {
            var member =
                "public " + returnType + " M(object? o)\n{\n"
                + "    // UGG override: " + id + "\n"
                + "    // Guard: g\n    // From: f\n    // Not fixed there: n\n    // Proof: T.M\n    // Trace: t\n"
                + "    " + statement + "\n    return default!;\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Helpers + member)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, id, StringComparison.Ordinal));
        }

        [Fact]
        public async Task AnOverrideAtASkipOfAValueThatIsNoInputIsStaleAsync()
        {
            const string member =
                "public void M()\n{\n    var pending = new List<int>();\n"
                + "    // UGG override: UGG3105\n    // Guard: g\n    // From: f\n    // Not fixed there: n\n    // Proof: T.M\n    // Trace: t\n"
                + "    if (pending.Count == 0) return;\n    Use();\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(member)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AnOverrideAtATracelessNarrowingStaysUsedAsync()
        {
            const string member =
                "public int M(object? o)\n{\n"
                + "    // UGG override: UGG3103\n    // Guard: g\n    // From: f\n    // Not fixed there: n\n    // Proof: T.M\n    // Trace: t\n"
                + "    if (o == null) return 0;\n    return 1;\n}\n"
                + "public bool N(object? o)\n{\n"
                + "    // UGG override: UGG3102\n    // Guard: g\n    // From: f\n    // Not fixed there: n\n    // Proof: T.N\n"
                + "    if (o == null) return false;\n    return true;\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(member)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3102", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ACountSentToAnUnresolvableSinkReportsAnInfoWordedConsiderAsync()
        {
            const string member =
                "private int _forwarded;\n"
                + "public void Forward(ISink sink) => sink.Send(_forwarded);\n"
                + "public int M(object? o) { if (o == null) { _forwarded++; return 0; } return 1; }\n";
            var diagnostics = await GuardDiagnosticsAsync(Helpers + member).ConfigureAwait(true);
            var finding = Assert.Single(diagnostics);
            Assert.Equal("UGG3103", finding.Id);
            Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Info, finding.Severity);
            Assert.Contains("consider", finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("Error", "", "trace:reason")]
        [InlineData("Warning", "", "trace:reason")]
        [InlineData("Info", "", "trace:reason")]
        [InlineData("Hidden", "UGG3105", "traceless:input-skip")]
        public async Task AReportedDiagnosticTracesWhenItsDefaultSeverityIsNotHiddenAsync(string severity, string expectedId, string expectedRule)
        {
            var member =
                "public enum DiagnosticSeverity { Hidden = 0, Info = 1, Warning = 2, Error = 3 }\n"
                + "public sealed class DiagnosticDescriptor { public DiagnosticDescriptor(string id, DiagnosticSeverity defaultSeverity) { DefaultSeverity = defaultSeverity; } public DiagnosticSeverity DefaultSeverity { get; } }\n"
                + "public sealed class Diagnostic { public static Diagnostic Create(DiagnosticDescriptor d) => new Diagnostic(); }\n"
                + "public sealed class AnalysisContext { public void ReportDiagnostic(Diagnostic d) { } }\n"
                + "private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(\"X0001\", DiagnosticSeverity." + severity + ");\n"
                + "public void Check(AnalysisContext ctx, string? s) { if (s is null) { ctx.ReportDiagnostic(Diagnostic.Create(Rule)); return; } Use(); }\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var sites = await SitesAsync(member).ConfigureAwait(true);
            Assert.Equal(expectedId, string.Join(",", diagnostics.Select(d => d.Id)));
            Assert.Equal(expectedRule, string.Join(",", sites.Select(site => site.Rule)));
        }

        [Fact]
        public async Task TheSummaryCountsTracelessTracedAndAssertionsAsync()
        {
            const string members =
                "public int A(object? o) { if (o == null) return 0; return 1; }\n"
                + "public void B(int x) { if (x < 0) return; Use(); }\n"
                + "public void Cc(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n"
                + "public bool D(object? o) { if (o == null) return false; return true; }\n"
                + "public int E(string? s) { if (s == null) throw new UnreachableException(\"never\"); return s.Length; }\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var summary = Assert.Single(all, d => string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("silent narrowings reported: reject 1, replace 1, skip 1; narrowings that leave a record: throws 1; assertions: 1;", summary, StringComparison.Ordinal);
        }
    }
}
