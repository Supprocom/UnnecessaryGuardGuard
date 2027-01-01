using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>The failing, trace and value columns of <c>ugg report --sites</c> (spec 2.2, 19).</summary>
    public sealed class SiteColumnTests
    {
        private const string Helpers =
            "public sealed class Slot { public int valid; }\n"
            + "public sealed class QuietSlot { public int valid; }\n"
            + "public enum Outcome { Ok, Failed }\n"
            + "public sealed class Logger { public void LogWarning(string m) { Console.Error.WriteLine(m); } public void LogDebug(string m) { } public void LogTrace(string m) { } }\n"
            + "private readonly Logger _logger = new Logger();\n"
            + "private int _seen;\n"
            + "private int _unprinted;\n"
            + "private int _lost;\n"
            + "private string _reason = string.Empty;\n"
            + "private string _quietReason = string.Empty;\n"
            + "private readonly List<string> _problems = new List<string>();\n"
            + "private readonly List<string> _quietProblems = new List<string>();\n"
            + "public int Unprinted => _unprinted;\n"
            + "public string QuietReason => _quietReason;\n"
            + "public int QuietProblemCount => _quietProblems.Count;\n"
            + "public void FlushRecorded(Slot s) { _logger.LogWarning(_seen.ToString(System.Globalization.CultureInfo.InvariantCulture)); _logger.LogWarning(_reason); Console.WriteLine(string.Join(\",\", _problems)); _logger.LogWarning(s.valid.ToString(System.Globalization.CultureInfo.InvariantCulture)); }\n";

        [Theory]
        [InlineData("public int M(object? o) { if (o == null) { return 0; } return 1; }", "known")]
        [InlineData("public int M(int x) { if (x < 0) { return 0; } return x; }", "unknown")]
        [InlineData("public int M(int x) { switch (x) { case 1: return 1; default: return 0; } }", "known")]
        [InlineData("public int M(string s) { try { return int.Parse(s); } catch (FormatException) { return 0; } }", "known")]
        public async Task TheFailingColumnAsync(string member, string expected) =>
            Assert.Equal(expected, (await ColumnsAsync(member).ConfigureAwait(true)).Failing);

        [Theory]
        [InlineData("public int M(int x) { if (x < 0) { throw new ArgumentException(); } return x; }", "throws")]
        // The throw is not on the path to the exit: the continue is reached when xs.Length <= 5, and nothing traces there.
        [InlineData("public void M(int[] xs) { foreach (var x in xs) { if (x < 0) { if (xs.Length > 5) { throw new ArgumentException(); } continue; } Use(); } }", "none")]
        [InlineData("public Outcome M(object? o) { if (o == null) { return Outcome.Failed; } return Outcome.Ok; }", "none")]
        [InlineData("public bool M(object? o) { if (o == null) { return false; } return true; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _logger.LogWarning(\"none\"); return 0; } return 1; }", "logs")]
        [InlineData("public int M(object? o) { if (o == null) { Console.WriteLine(\"none\"); return 0; } return 1; }", "logs")]
        [InlineData("public int M(object? o) { if (o == null) { Math.Log(2); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _logger.LogDebug(\"none\"); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _logger.LogTrace(\"none\"); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { Debug.WriteLine(\"none\"); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _seen++; return 0; } return 1; }", "counts")]
        [InlineData("public int M(object? o) { if (o == null) { _unprinted++; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _lost++; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { System.Threading.Interlocked.Increment(ref _seen); return 0; } return 1; }", "counts")]
        [InlineData("public int M(object? o) { if (o == null) { System.Threading.Interlocked.Increment(ref _unprinted); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _reason = \"none\"; return 0; } return 1; }", "reason")]
        [InlineData("public int M(object? o) { if (o == null) { _quietReason = \"none\"; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { _problems.Add(\"none\"); return 0; } return 1; }", "reason")]
        [InlineData("public int M(object? o) { if (o == null) { _quietProblems.Add(\"none\"); return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o, out string error) { error = string.Empty; if (o == null) { error = \"none\"; return 0; } return 1; } public void Caller(object? o) { M(o, out var e); Console.WriteLine(e); }", "reason")]
        [InlineData("public int M(object? o, out string error) { error = string.Empty; if (o == null) { error = \"none\"; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o, Slot output) { if (o == null) { output.valid = -1; return 0; } return 1; }", "reason")]
        [InlineData("public int M(object? o, Slot output) { if (o == null) { output.valid = 0; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o, QuietSlot output) { if (o == null) { output.valid = 0; return 0; } return 1; }", "none")]
        [InlineData("public int M(object? o) { if (o == null) { return 0; } return 1; }", "none")]
        public async Task TheTraceColumnAsync(string member, string expected) =>
            Assert.Equal(expected, (await ColumnsAsync(member).ConfigureAwait(true)).Trace);

        [Theory]
        [InlineData("public int M(object? o) { if (o == null) { return 0; } return 1; }", "constant")]
        [InlineData("public string? M(object? o) { if (o == null) { return null; } return \"x\"; }", "constant")]
        [InlineData("public int M(object? o) { if (o == null) { return default; } return 1; }", "default")]
        [InlineData("public int[] M(object? o) { if (o == null) { return Array.Empty<int>(); } return new int[1]; }", "empty")]
        [InlineData("public int[] M(object? o) { if (o == null) { return []; } return new int[1]; }", "empty")]
        [InlineData("public string M(object? o) { if (o == null) { return string.Empty; } return \"x\"; }", "empty")]
        [InlineData("public List<int> M(object? o) { if (o == null) { return new List<int>(); } return new List<int> { 1 }; }", "empty")]
        [InlineData("public List<int> M(object? o) { if (o == null) { return new List<int> { 1 }; } return new List<int>(); }", "computed")]
        [InlineData("public int M(int[] xs, object? o) { if (o == null) { return xs.Length + 1; } return 1; }", "computed")]
        [InlineData("public void M(object? o) { if (o == null) { throw new ArgumentException(); } Use(); }", "none")]
        [InlineData("public void M(int[] xs) { foreach (var x in xs) { if (x < 0) continue; Use(); } }", "none")]
        [InlineData("public void M(object? o) { if (o == null) { return; } Use(); }", "none")]
        [InlineData("public int M(string s) { try { return int.Parse(s); } catch (FormatException) { return 0; } }", "constant")]
        [InlineData("public void M(string s) { try { Use(); } catch (FormatException) { } }", "none")]
        [InlineData("public int M(object? o) { var n = 1; if (o is not string) { n = 0; } return n; }", "constant")]
        public async Task TheValueColumnAsync(string member, string expected) =>
            Assert.Equal(expected, (await ColumnsAsync(member).ConfigureAwait(true)).Value);

        [Theory]
        [InlineData("public int M(int x) => Math.Min(x, 10);", "n/a", "none", "constant")]
        [InlineData("public int M(int x) => Math.Clamp(x, 0, x + 1);", "n/a", "none", "computed")]
        [InlineData("public int M(int x) { if (x < 0) { return 0; } return x; }", "unknown", "none", "constant")]
        [InlineData("public int M(object? o) { if (o == null) { return 0; } return 1; }", "known", "none", "constant")]
        public async Task SilentRowsCarryTheColumnsAsync(string member, string failing, string trace, string value)
        {
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            var compilation = Harness.AnalyzerHarness.Compile(Harness.HarnessOptions.Default, Wrap(member));
            await Harness.AnalyzerHarness.RunOnAsync(compilation, Harness.HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue)).ConfigureAwait(true);
            var row = UnnecessaryGuardGuard.Cli.SiteRows.From(compilation, narrowings, System.Linq.Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src").Single();
            Assert.Equal((failing, trace, value), (row.Failing, row.Trace, row.Value));
            Assert.Contains("\t" + failing + "\t" + trace + "\t" + value + "\t", row.Format("listed"), System.StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("public string M(string? s) => s ?? \"none\";", "known", "none", "constant")]
        [InlineData("public int? M(string? s) => s?.Length;", "known", "none", "none")]
        [InlineData("public List<int> M(List<int>? l) => l ?? new List<int>();", "known", "none", "empty")]
        public void CountedSitesCarryTheColumns(string member, string failing, string trace, string value)
        {
            var compilation = Harness.AnalyzerHarness.Compile(Harness.HarnessOptions.Default, Wrap(member));
            var site = UnnecessaryGuardGuard.Guards.UnreportedGuardCounter.Sites(compilation, _ => true).First();
            Assert.Equal((failing, trace, value), (site.Columns.Failing, site.Columns.Trace, site.Columns.Value));
        }

        private static async Task<(string Failing, string Trace, string Value)> ColumnsAsync(string member)
        {
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            await Harness.AnalyzerHarness.RunAsync(Harness.HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue), Wrap(Helpers + member)).ConfigureAwait(true);
            var properties = narrowings.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start).First().Diagnostic.Properties;
            return (
                properties[DiagnosticProperties.SiteFailing] ?? string.Empty,
                properties[DiagnosticProperties.SiteTrace] ?? string.Empty,
                properties[DiagnosticProperties.SiteValue] ?? string.Empty);
        }
    }
}
