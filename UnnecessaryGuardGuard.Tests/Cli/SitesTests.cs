using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary><c>ugg report --sites</c> (spec 2.2, 5): every silent-kind site, overridden or not, deterministic, with a diff form.</summary>
    public sealed class SitesTests
    {
        private const string Members =
            "public int Replace(int x) { if (x < 0) { return 0; } return x; }\n"
            + "public void Skip(int[] values)\n{\n    foreach (var v in values)\n    {\n        // UGG override: UGG3105\n        // Why: skips negative values.\n        if (v < 0) continue;\n        Use();\n    }\n}\n"
            + "public int Clamp(int x) => Math.Min(x, 10);\n"
            + "public string Coalesce(string? s) => s ?? \"none\";\n"
            + "public int? Access(string? s) => s?.Length;\n"
            + "public int Count(List<int> values) => System.Linq.Enumerable.Count(System.Linq.Enumerable.Where(values, v => v > 0));\n"
            + "private List<int>? _cache;\n"
            + "public List<int> Lazy() { if (_cache == null) _cache = new List<int>(); return _cache; }\n"
            + "public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n";

        [Fact]
        public async Task EverySilentSiteIsListedWithWhatBecameOfItAsync()
        {
            var rows = await RowsAsync(Wrap(Members)).ConfigureAwait(true);
            string Describe(SiteRow row) => row.Id + " " + row.Kind + " " + row.Form + " | " + row.Status + " | " + row.Code;
            var described = rows.OrderBy(row => row.Line).Select(Describe).ToList();

            Assert.Contains("UGG3103 replace guard | reported as suggestion | { return 0; }", described, StringComparer.Ordinal);
            Assert.Contains("UGG3105 skip guard | overridden | continue;", described, StringComparer.Ordinal);
            Assert.Contains("UGG3104 clamp guard | reported as suggestion | Math.Min(x, 10)", described, StringComparer.Ordinal);
            Assert.Contains("UGG3103 replace guard | reported as warning | s ?? \"none\"", described, StringComparer.Ordinal);
            Assert.Contains("- skip ?. | counted, not reported | .Length", described, StringComparer.Ordinal);
            Assert.Contains("- skip Where | counted, not reported | (values, v => v > 0)", described, StringComparer.Ordinal);
            Assert.Contains("- replace if (x == null) x = ... | counted, not reported | _cache = new List<int>();", described, StringComparer.Ordinal);
            Assert.Contains("UGG3101 refuse guard | traced, not reported | throw new ArgumentException();", described, StringComparer.Ordinal);
            Assert.Equal("trace:throws", rows.Single(row => string.Equals(row.Id, "UGG3101", StringComparison.Ordinal)).Rule);
            Assert.All(rows.Where(row => string.Equals(row.Id, "UGG3103", StringComparison.Ordinal)), row => Assert.StartsWith("traceless:constant", row.Rule, StringComparison.Ordinal));
            Assert.Equal(8, rows.Count);
        }

        [Fact]
        public async Task ATracedRefuseSiteKeepsItsIdWhileNoSupportedDiagnosticHasIt()
        {
            Assert.DoesNotContain(new UggAnalyzer().SupportedDiagnostics, descriptor => string.Equals(descriptor.Id, "UGG3101", StringComparison.Ordinal));
            Assert.DoesNotContain(UggDescriptors.All, descriptor => string.Equals(descriptor.Id, "UGG3101", StringComparison.Ordinal));

            var rows = await RowsAsync(Wrap("public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n")).ConfigureAwait(true);

            var refuse = Assert.Single(rows, row => string.Equals(row.Kind, "refuse", StringComparison.Ordinal));
            Assert.Equal("UGG3101", refuse.Id);
            Assert.Equal("traced, not reported", refuse.Status);
        }

        [Fact]
        public async Task TheListingIsTheSameOnEveryRunAsync()
        {
            var first = SitesFormatter.Format(await RowsAsync(Wrap(Members)).ConfigureAwait(true), previous: null);
            var second = SitesFormatter.Format(await RowsAsync(Wrap(Members)).ConfigureAwait(true), previous: null);
            Assert.Equal(first, second);
        }

        [Fact]
        public async Task ASiteThatOnlyMovedIsUnchangedAndTheOthersAreMarkedAsync()
        {
            var before = await RowsAsync(Wrap(Members)).ConfigureAwait(true);
            var edited = Members
                .Replace("public int Replace(int x)", "public int Unrelated() => 1;\npublic int Replace(int x)", StringComparison.Ordinal)
                .Replace("s ?? \"none\"", "s ?? \"empty\"", StringComparison.Ordinal)
                .Replace("public int? Access(string? s) => s?.Length;\n", string.Empty, StringComparison.Ordinal)
                .Replace("// UGG override: UGG3105", "// not an override", StringComparison.Ordinal)
                + "public string Other(string? s) => s ?? \"x\";\n";
            var after = await RowsAsync(Wrap(edited)).ConfigureAwait(true);

            var lines = SitesFormatter.Format(after, before);
            string MarkOf(string code) => lines.Single(line => string.Equals(line.Split('\t').ElementAtOrDefault(9), code, StringComparison.Ordinal)).Split('\t')[1];

            Assert.Equal("unchanged", MarkOf("{ return 0; }"));
            Assert.Equal("changed", MarkOf("continue;"));
            Assert.Equal("new", MarkOf("s ?? \"empty\""));
            Assert.Equal("new", MarkOf("s ?? \"x\""));
            Assert.Equal("removed", MarkOf(".Length"));
            Assert.Equal("removed", MarkOf("s ?? \"none\""));
            Assert.Contains("Against the earlier listing: 2 new, 1 changed, 5 unchanged, 2 removed.", lines, StringComparer.Ordinal);
        }

        [Fact]
        public void TheStatusOfACountedSiteIsNotComparedButItsCodeIs()
        {
            var counted = new SiteRow("a.cs", 1, 1, "-", "replace", "??", "C.M()", "h1", 0, "counted, not reported", "0", "known", "none", "computed", SiteRows.CountedRule);
            var rewritten = counted with { Line = 2, Hash = "h2" };
            var dial = counted with { Line = 3, Hash = "h3", Kind = "dial", Status = "now", Rule = "dial:path-cap" };
            SiteRow[] earlier =
            [
                counted with { Status = "counted, not reported in 0.1.0" },
                rewritten with { Status = "counted, not reported in 0.1.0", Code = "1" },
                dial with { Status = "before" },
            ];

            var lines = SitesFormatter.Format([counted, rewritten, dial], earlier);

            Assert.Equal(["unchanged", "changed", "changed"], lines.Skip(2).Take(3).Select(line => line.Split('\t')[1]).ToArray());
        }

        [Fact]
        public void ASiteLineReadsBackAsTheSameSite()
        {
            var row = new SiteRow("src/A.cs", 12, 5, "UGG3105", "skip", "guard", "C.M(int)", "abc123", 2, "overridden", "continue;", "known", "none", "none", "traceless:input-skip");
            Assert.Equal(row, SiteRow.Parse(row.Format("listed")));
            Assert.Null(SiteRow.Parse(row.Format("removed")));
            Assert.Null(SiteRow.Parse("Narrowing sites, reported, overridden, traced, assertions or counted: 3"));
        }

        [Fact]
        public void TheWriterWritesEveryColumnOfTheHeaderAndTheParserReadsEachEarlierListing()
        {
            var row = new SiteRow("src/A.cs", 12, 5, "UGG3103", "replace", "guard", "C.M(int)", "abc123", 0, "reported as error", "x ?? 0", "known", "none", "constant", "traceless:constant", "parameter:x@src/A.cs:12", "src/A.cs:30 > src/A.cs:34");
            var fields = row.Format("listed").Split('\t');
            Assert.Equal(SiteRow.Header.Length, fields.Length);
            var byName = SiteRow.Header.Zip(fields, (name, field) => (name, field)).ToDictionary(pair => pair.name, pair => pair.field, StringComparer.Ordinal);
            var distinct = new SiteRow("PATH.cs", 1, 2, "ID", "KIND", "FORM", "MEMBER", "HASH", 3, "STATUS", "CODE", "FAILING", "TRACE", "VALUE", "RULE", "ROOT", "CHAIN").Format("MARK").Split('\t');
            var expected = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["site"] = "site", ["mark"] = "MARK", ["location"] = "PATH.cs:1:2", ["id"] = "ID", ["kind"] = "KIND", ["form"] = "FORM", ["member"] = "MEMBER",
                ["identity"] = "HASH#3", ["status"] = "STATUS", ["code"] = "CODE", ["failing"] = "FAILING", ["trace"] = "TRACE", ["value"] = "VALUE", ["rule"] = "RULE", ["root"] = "ROOT", ["chain"] = "CHAIN",
            };
            for (var index = 0; index < SiteRow.Header.Length; index++)
            {
                Assert.Equal(expected[SiteRow.Header[index]], distinct[index]);
            }

            Assert.Equal(SiteRow.Header.Length, byName.Count);
            var parsed = SiteRow.Parse(string.Join("\t", distinct))!;
            Assert.Equal(("FAILING", "TRACE", "VALUE", "RULE", "ROOT", "CHAIN"), (parsed.Failing, parsed.Trace, parsed.Value, parsed.Rule, parsed.Root, parsed.Chain));
            Assert.Equal(row, SiteRow.Parse(string.Join("\t", fields)));
            foreach (var last in new[] { "root", "rule", "value", "code" })
            {
                var through = Array.IndexOf(SiteRow.Header, last) + 1;
                Assert.NotNull(SiteRow.Parse(string.Join("\t", fields.Take(through))));
            }

            Assert.Null(SiteRow.Parse(string.Join("\t", fields.Take(Array.IndexOf(SiteRow.Header, "code")))));
        }

        [Fact]
        public void ASiteLineCarriesTheChainOfItsTraceAndAnEarlierListingReadsWithoutIt()
        {
            var row = new SiteRow("src/A.cs", 12, 5, "-", "skip", "guard", "C.M(int)", "abc123", 0, "traced, not reported", "continue;", "known", "logs", "none", "trace:logs", string.Empty, "src/A.cs:30 > src/A.cs:34");
            Assert.Equal(row, SiteRow.Parse(row.Format("listed")));
            var withoutChain = string.Join("\t", row.Format("listed").Split('\t').Take(Array.IndexOf(SiteRow.Header, "chain")));
            Assert.Equal(row with { Chain = string.Empty }, SiteRow.Parse(withoutChain));
        }

        private static async Task<IReadOnlyList<SiteRow>> RowsAsync(string source)
        {
            var narrowings = new ConcurrentQueue<NarrowingSite>();
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { OwnReferences = true }, source);
            await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue)).ConfigureAwait(true);
            var counted = UnreportedGuardCounter.Sites(compilation, _ => true);
            return SiteRows.From(compilation, narrowings, counted, "/src");
        }
    }
}
