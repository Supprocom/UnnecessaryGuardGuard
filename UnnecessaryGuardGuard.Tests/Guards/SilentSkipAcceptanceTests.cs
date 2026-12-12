using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A reduced copy of a method that dropped data silently: three bare returns, each a traceless skip. Each is reported
    /// (UGG3105) and stops being reported once a count, a log line or a stored reason sits before it.
    /// </summary>
    [Trait("Area", "SilentSkip")]
    public sealed class SilentSkipAcceptanceTests
    {
        private const string SkipId = "UGG3105";

        private static readonly string[] Names = { "tree-null", "region-mismatch", "no-region" };

        // The reduced method; T0, T1 and T2 mark where a trace goes right before each return.
        private const string Members = """
            public sealed class Tree { public void OfferSignature(string region, byte[] signature) { } }
            public readonly struct Entry { public string Name { get; init; } }

            private Tree? tree = new Tree();
            private int _skipped;
            private string _skipReason = string.Empty;
            public int Skipped => _skipped;
            public string SkipReason => _skipReason;

            private static string RegionOf(in Entry entry) => entry.Name;

            private void ObserveWorkListEvidenceMap(ReadOnlySpan<Entry> entries, bool hasReferenceAtZero)
            {
                if (tree is null)
                    /*T0*/return;
                string? sharedRegion = null;
                foreach (ref readonly var entry in entries[(hasReferenceAtZero ? 1 : 0)..])
                {
                    var entryRegion = RegionOf(entry);
                    if (sharedRegion is null)
                        sharedRegion = entryRegion;
                    else if (!string.Equals(sharedRegion, entryRegion, StringComparison.Ordinal))
                        /*T1*/return;
                }
                if (sharedRegion is null)
                    /*T2*/return;
                tree.OfferSignature(sharedRegion, new byte[1]);
            }
            """;

        // The three trace forms SiteColumnRules.TraceOf accepts: a count (IsCount, a ++ of an observed field), a log line
        // (IsLogging, Console.WriteLine) and a stored reason (IsReasonWrite, an observed field whose name has "Reason").
        private static string TraceFor(string form) => form switch
        {
            "counts" => "_skipped++;",
            "logs" => "Console.WriteLine(\"skipped\");",
            "reason" => "_skipReason = \"skipped\";",
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task EachBareReturnIsATracelessSkipAsync(int which)
        {
            var (source, diagnostics) = await RunAsync(Members).ConfigureAwait(true);
            var listing = Print(Names[which] + " bare", source, diagnostics) + await SiteListingAsync(Members).ConfigureAwait(true);
            Assert.True(HasSkipAt(source, diagnostics, which), listing);
        }

        [Theory]
        [InlineData(0, "counts")]
        [InlineData(0, "logs")]
        [InlineData(0, "reason")]
        [InlineData(1, "counts")]
        [InlineData(1, "logs")]
        [InlineData(1, "reason")]
        [InlineData(2, "counts")]
        [InlineData(2, "logs")]
        [InlineData(2, "reason")]
        public async Task ATraceBeforeAReturnClearsOnlyThatReturnAsync(int which, string form)
        {
            var member = Members;
            for (var i = 0; i < 3; i++)
            {
                var marker = "/*T" + i.ToString(CultureInfo.InvariantCulture) + "*/return;";
                member = member.Replace(
                    marker,
                    i == which ? "{ " + TraceFor(form) + " return; }" : "return;",
                    StringComparison.Ordinal);
            }

            var (source, diagnostics) = await RunAsync(member).ConfigureAwait(true);
            var listing = Print(Names[which] + " " + form, source, diagnostics) + await SiteListingAsync(member).ConfigureAwait(true);
            Assert.False(HasSkipAt(source, diagnostics, which), "still reported: " + listing);
            for (var other = 0; other < 3; other++)
            {
                if (other != which)
                {
                    Assert.True(HasSkipAt(source, diagnostics, other), "not reported at " + Names[other] + ": " + listing);
                }
            }
        }

        private static async Task<(string Source, ImmutableArray<Diagnostic> Diagnostics)> RunAsync(string members)
        {
            var source = Wrap(members);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(false);
            return (source, diagnostics);
        }

        // The diagnostic of a skip sits on the if of the guard whose branch is the return.
        private static bool HasSkipAt(string source, ImmutableArray<Diagnostic> diagnostics, int which)
        {
            var start = which switch
            {
                0 => source.IndexOf("if (tree is null)", StringComparison.Ordinal),
                1 => source.IndexOf("if (!string.Equals(sharedRegion, entryRegion, StringComparison.Ordinal))", StringComparison.Ordinal),
                _ => source.LastIndexOf("if (sharedRegion is null)", StringComparison.Ordinal),
            };
            Assert.True(start >= 0, "the if of " + Names[which] + " is not in the source");
            return diagnostics.Any(d => string.Equals(d.Id, SkipId, StringComparison.Ordinal) && d.Location.SourceSpan.Start == start);
        }

        [Theory]
        [InlineData("V1", "foreach (var e in items) { if (e < 0) return; _sum += e; }")]
        [InlineData("V2", "foreach (var e in items) { if (e == 1) _sum++; else if (e < 0) return; _sum += e; }")]
        [InlineData("V3", "int e = items[0]; if (e == 1) _sum++; else if (e < 0) return; _sum += e;")]
        [InlineData("V4", "foreach (var e in items) { var k = e * 2; if (k < 0) return; _sum += e; }")]
        [InlineData("V5", "foreach (var e in items) { var k = Key(e); if (_first is null) _first = k; else if (_first != k) return; _sum += e; }")]
        [InlineData("V6", "foreach (var e in items) { if (e == 1) _sum++; else if (e < 0) continue; _sum += e; }")]
        [InlineData("V7", "foreach (var e in items) { if (e == 1) _sum++; else if (e < 0) break; _sum += e; }")]
        [InlineData("V8", "if (_ready) return; foreach (var e in items) { _sum += e; }")]
        public async Task SiteDiscoveryVariantsAsync(string name, string body)
        {
            var members = "private int _sum;\nprivate bool _ready;\nprivate string? _first;\n"
                + "private static string Key(int e) => e.ToString(System.Globalization.CultureInfo.InvariantCulture);\n"
                + "private void M(int[] items)\n{\n" + body + "\n}\n";
            var seen = new System.Collections.Concurrent.ConcurrentQueue<UnnecessaryGuardGuard.Analysis.NarrowingSite>();
            await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(seen.Enqueue), Wrap(members)).ConfigureAwait(true);
            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"variant {name}: {body}");
            report.AppendLine(CultureInfo.InvariantCulture, $"  sites: {seen.Count}");
            foreach (var site in seen.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start))
            {
                var d = site.Diagnostic;
                var position = d.Location.GetLineSpan().StartLinePosition;
                report.AppendLine(CultureInfo.InvariantCulture, $"    {d.Id} line {position.Line + 1}:{position.Character + 1} kind={d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteKind]} code={d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteCode]} trace={d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteTrace]} rule={site.Rule ?? d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteRule]} status={site.Status}");
            }

            TestContext.Current.TestOutputHelper?.WriteLine(report.ToString());
        }

        // Every narrowing site the way ugg report --sites sees it: id, kind, rule and status.
        private static async Task<string> SiteListingAsync(string members)
        {
            var sites = await SitesAsync(members).ConfigureAwait(false);
            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"  sites: {sites.Count}");
            foreach (var site in sites)
            {
                report.AppendLine(CultureInfo.InvariantCulture, $"    {site.Id} kind={site.Kind} rule={site.Rule} status={site.Status}");
            }

            TestContext.Current.TestOutputHelper?.WriteLine(report.ToString());
            return report.ToString();
        }

        private static string Print(string row, string source, ImmutableArray<Diagnostic> diagnostics)
        {
            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"row {row}: {diagnostics.Length} diagnostics");
            foreach (var d in diagnostics)
            {
                var line = d.Location.GetLineSpan().StartLinePosition.Line + 1;
                report.AppendLine(CultureInfo.InvariantCulture, $"  {d.Id} line {line} [{d.Location.SourceSpan.Start}..{d.Location.SourceSpan.End}) '{source.AsSpan(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length)}': {d.GetMessage(CultureInfo.InvariantCulture)}");
            }

            TestContext.Current.TestOutputHelper?.WriteLine(report.ToString());
            return report.ToString();
        }
    }
}
