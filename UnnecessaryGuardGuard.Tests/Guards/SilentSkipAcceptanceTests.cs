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
            var rows = await SiteRowsAsync(Fields + "private void M(int[] items)\n{\n" + body + "\n}\n", name + ": " + body).ConfigureAwait(true);
            var row = Assert.Single(rows);
            Assert.Equal(SkipId, row.Id);
            Assert.Equal("skip", row.Kind);
            Assert.Equal("traceless:input-skip", row.Rule);
            Assert.StartsWith("reported as", row.Status, StringComparison.Ordinal);
        }

        private const string Fields =
            "private int _sum;\nprivate int _n;\nprivate bool _ready;\nprivate bool _stop;\nprivate string? _first;\nprivate int _cache;\nprivate int _counted;\n"
            + "public int Counted => _counted;\n"
            + "private readonly System.Collections.Generic.List<(int, int)> _pairs = new System.Collections.Generic.List<(int, int)>();\n"
            + "private object? _obj;\n"
            + "private static (int, int) Pair() => (1, 2);\n"
            + "private readonly System.Collections.Generic.List<int> _pending = new System.Collections.Generic.List<int>();\n"
            + "private bool _disconnected;\n"
            + "private static string Key(int e) => e.ToString(System.Globalization.CultureInfo.InvariantCulture);\n"
            + "private static int Build() => 1;\n"
            + "private static int DrawMove() => 1;\n"
            + "private static (System.Collections.Generic.List<int>, int) Find(int[] x) => (new System.Collections.Generic.List<int>(x), 0);\n"
            + "private static void Take(int[] x) { }\n"
            + "private static void Send(int[] x) { }\n"
            + "private const string Mode = \"a\";\n";

        // Pairs for the bypassed-code rule: the same condition, flagged or not by what the skip bypasses.
        [Theory]
        [InlineData("private void M(int[] items) { if (_ready) return; foreach (var e in items) _sum += e; }", "traceless:input-skip")]
        [InlineData("private void M() { if (_ready) return; _ready = true; _cache = Build(); }", "own-meaning:not-an-input")]
        [InlineData("private void M(int[] items) { foreach (var e in items) { if (_stop) continue; _sum += e; } }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { foreach (var e in items) { _sum += e; if (_stop) continue; _n++; } }", "own-meaning:not-an-input")]
        [InlineData("private void M(int[] items) { var (g, _) = Find(items); if (g.Count == 0) return; Take(items); }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { var (g, _) = Find(items); if (g.Count == 0) return; _n++; }", "traceless:input-skip")]
        // R2: an exit that bypasses nothing is no skip.
        // (A validity test such as g.Count == 0 stays on the validity path, which keeps an empty-region exit as a site: its tests would change.)
        [InlineData("private void M(int[] items) { var (g, _) = Find(items); if (g.Count == 0) return; }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { if (_stop) return; }", "no site")]
        [InlineData("private void M(int[] items) { foreach (var e in items) { _sum += e; if (_stop) continue; } }", "no site")]
        [InlineData("private void M(int[] items) { _sum += items[0]; if (_stop) return; }", "no site")]
        // An exit that is not a skip makes no UGG3105 site; an exit in the else branch is the same skip as one in the then branch.
        [InlineData("private void M(int[] items) { if (_ready) throw new InvalidOperationException(); Take(items); }", "no site")]
        [InlineData("private void M(int[] items) { if (_ready) { _n++; } else return; _sum += items[0]; }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { if (_ready) { _n++; } else return; }", "no site")]
        // R3: the iterations not run read what the loop iterates over.
        // The loop of ResearchGuidanceFormulaSearch.Variation.cs:240 reduced: only the for-loop condition (budget, a parameter) reads an input.
        [InlineData("private void M(int budget) { var opened = 0; for (var attempt = 0; opened < budget && attempt < budget * 8; attempt++) { var move = DrawMove(); if (move < 0) break; opened++; } }", "traceless:input-skip")]
        // With the budget a field the loop condition still reads `attempt`, the loop's own variable, which counts as an input; without a loop variable nothing in the region reads one.
        [InlineData("private void M() { var opened = 0; for (var attempt = 0; opened < _n && attempt < _n * 8; attempt++) { var move = DrawMove(); if (move < 0) break; opened++; } }", "traceless:input-skip")]
        [InlineData("private void M() { var opened = 0; for (; opened < _n;) { var move = DrawMove(); if (move < 0) break; opened++; } }", "own-meaning:not-an-input")]
        [InlineData("private void M(int[] items) { foreach (var e in items) { if (_stop) return; _n++; } }", "traceless:input-skip")]
        [InlineData("private void M() { foreach (var e in _pending) { if (_stop) return; _n++; } }", "own-meaning:not-an-input")]
        [InlineData("private void M(int[] items) { if (_ready) { _counted++; return; } Send(items); }", "trace:counts")]
        // C1: a chain of writes deeper than the cap counts as an input and says so.
        [InlineData("private void M(int[] items) { var a = items[0]; if (_ready) return; _sum += a; }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { var a = items[0]; var b = a; var c = b; var d = c; var f = d; var g = f; if (_ready) return; _sum += g; }", "traceless:input-skip; cap reached")]
        // C2: a local that carries a field's content, where the field is destroyed before the exit, is an input.
        [InlineData("private void M() { var batch = _pending.ToArray(); _pending.Clear(); if (_disconnected) return; Send(batch); }", "traceless:input-skip")]
        [InlineData("private void M() { var batch = _pending.ToArray(); if (_disconnected) return; _pending.Clear(); Send(batch); }", "own-meaning:not-an-input")]
        // G1: every local the harness can produce resolves to its writes, so none says "input source unknown": an out variable, a
        // pattern variable, a local of a lambda. A local with no declaring syntax, or declared in another tree or outside the body,
        // cannot be written in C# source, so that answer has no row (see GuardWalker.DeclaredInBody).
        [InlineData("private void M(string s) { if (_ready) return; if (int.TryParse(s, out var v)) _sum += v; }", "traceless:input-skip")]
        [InlineData("private void M(int[] items) { if (items is { } arr) { if (_ready) return; _sum += arr[0]; } }", "traceless:input-skip")]
        [InlineData("private void M() { if (_ready) return; try { Take(null!); } catch (Exception ex) { _n += ex.Message.Length; } }", "own-meaning:not-an-input")]
        [InlineData("private void M() { if (_ready) return; if (_first is string t) _n += t.Length; }", "own-meaning:not-an-input")]
        [InlineData("private void M() { if (_ready) return; System.Action a = () => { var z = 1; _n += z; }; a(); }", "own-meaning:not-an-input")]
        public async Task BypassedCodeDecidesAsync(string member, string expected)
        {
            var rows = (await SiteRowsAsync(Fields + member, member).ConfigureAwait(true)).Where(site => string.Equals(site.Id, SkipId, StringComparison.Ordinal)).ToList();
            if (string.Equals(expected, "no site", StringComparison.Ordinal))
            {
                Assert.Empty(rows);
                return;
            }

            var row = Assert.Single(rows);
            Assert.Equal(SkipId, row.Id);
            var actual = row.Status.StartsWith("reported as", StringComparison.Ordinal)
                ? row.Rule + (row.Status.EndsWith("; cap reached", StringComparison.Ordinal) ? "; cap reached" : string.Empty)
                : row.Rule;
            Assert.Equal(expected, actual);
        }

        // Forms of local whose writes could be thought missing: each has a source that reads no input, so all of them must be
        // resolved to their write (own-meaning), never counted as "input source unknown".
        [Theory]
        [InlineData("private void M() { if (_ready) return; if (int.TryParse(_first, out var v)) _sum += v; }")]
        [InlineData("private void M() { if (_ready) return; var (a, b) = Pair(); _sum += a + b; }")]
        [InlineData("private void M() { if (_ready) return; foreach (var (a, b) in _pairs) { _sum += a + b; } }")]
        [InlineData("private void M() { if (_ready) return; using var d = new System.IO.StringReader(\"x\"); _sum += d.Read(); }")]
        [InlineData("private unsafe void M() { if (_ready) return; fixed (int* p = &_sum) { *p = 1; _n += *p; } }")]
        [InlineData("private void M() { if (_ready) return; ref int r = ref _sum; r++; _n += r; }")]
        [InlineData("private void M() { if (_ready) return; switch (_obj) { case int n when n > 0: _sum += n; break; } }")]
        [InlineData("private void M() { if (_ready) return; for (int i = 0, j = 10; i < j; i++, j--) { _sum += j; } }")]
        // A local of the enclosing method read inside a lambda, a local function and a nested block.
        [InlineData("private void M() { var limit = _n; System.Action a = () => { if (_ready) return; _sum += limit; }; a(); }")]
        [InlineData("private void M() { var limit = _n; void Run() { if (_ready) return; _sum += limit; } Run(); }")]
        [InlineData("private void M() { { var limit = _n; { if (_ready) return; _sum += limit; } } }")]
        [InlineData("private System.Action<int> _handler => x => { var limit = _n; if (_ready) return; _sum += limit; };")]
        public async Task EveryFormOfLocalIsResolvedToItsWriteAsync(string member)
        {
            var rows = (await SiteRowsAsync(Fields + member, member).ConfigureAwait(true)).Where(site => string.Equals(site.Id, SkipId, StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(rows);
            Assert.All(rows, row => Assert.Equal("own-meaning:not-an-input", row.Rule));
            Assert.All(rows, row => Assert.DoesNotContain("input source unknown", row.Status, StringComparison.Ordinal));
        }

        // The narrowing-only site of an exit-only branch never reaches Class 1 or Class 2.
        [Theory]
        [InlineData("private void M(int[] items) { foreach (var e in items) { var k = Key(e); if (_first is null) _first = k; else if (_first != k) return; _sum += e; } }")]
        [InlineData("private void M(int[] items) { if (Mode != \"b\") return; Take(items); }")]
        public async Task ExitOnlySkipSitesGetNoClassOneOrTwoDiagnosticAsync(string member)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Fields + member)).ConfigureAwait(true);
            TestContext.Current.TestOutputHelper?.WriteLine(string.Join("\n", diagnostics.Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture))));
            Assert.Contains(diagnostics, d => string.Equals(d.Id, SkipId, StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG1", StringComparison.Ordinal) || d.Id.StartsWith("UGG2", StringComparison.Ordinal));
        }

        // G1: a local of another tree, or of another member, is not declared in the walked body (its source cannot be told).
        [Fact]
        public void ALocalOfAnotherTreeOrMemberIsNotDeclaredInTheWalkedBody()
        {
            var first = AnalyzerHarness.Compile(HarnessOptions.Default, "class A { void M() { int z = 1; } }");
            var second = AnalyzerHarness.Compile(HarnessOptions.Default, "class B { void N() { int y = 2; } void O() { int w = 3; } }");
            var other = LocalNamed(first, "z");
            var model = second.GetSemanticModel(second.SyntaxTrees[0]);
            var method = second.SyntaxTrees[0].GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax>().First(m => string.Equals(m.Identifier.Text, "N", StringComparison.Ordinal));
            var walker = new UnnecessaryGuardGuard.Guards.GuardWalker(model, model.GetDeclaredSymbol(method, TestContext.Current.CancellationToken)!, insideBoundary: false);
            walker.Walk(model.GetOperation(method, TestContext.Current.CancellationToken)!);
            Assert.True(walker.DeclaredInBody(LocalNamed(second, "y")));
            Assert.False(walker.DeclaredInBody(LocalNamed(second, "w")));
            Assert.False(walker.DeclaredInBody(other));
        }

        private static ILocalSymbol LocalNamed(Microsoft.CodeAnalysis.CSharp.CSharpCompilation compilation, string name)
        {
            var tree = compilation.SyntaxTrees[0];
            var declarator = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax>().First(v => string.Equals(v.Identifier.Text, name, StringComparison.Ordinal));
            return (ILocalSymbol)compilation.GetSemanticModel(tree).GetDeclaredSymbol(declarator, TestContext.Current.CancellationToken)!;
        }

        private sealed record Row(string Id, string Kind, string Rule, string Status);

        private static async Task<System.Collections.Generic.List<Row>> SiteRowsAsync(string members, string title)
        {
            var seen = new System.Collections.Concurrent.ConcurrentQueue<UnnecessaryGuardGuard.Analysis.NarrowingSite>();
            await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(seen.Enqueue), Wrap(members)).ConfigureAwait(false);
            var rows = new System.Collections.Generic.List<Row>();
            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"{title}\n  sites: {seen.Count}");
            foreach (var site in seen.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start))
            {
                var d = site.Diagnostic;
                var position = d.Location.GetLineSpan().StartLinePosition;
                var row = new Row(
                    d.Id,
                    d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteKind] ?? string.Empty,
                    site.Rule ?? d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteRule] ?? string.Empty,
                    site.Status);
                rows.Add(row);
                report.AppendLine(CultureInfo.InvariantCulture, $"    {d.Id} line {position.Line + 1}:{position.Character + 1} kind={row.Kind} code={d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteCode]} trace={d.Properties[UnnecessaryGuardGuard.Analysis.DiagnosticProperties.SiteTrace]} rule={row.Rule} status={row.Status}");
            }

            TestContext.Current.TestOutputHelper?.WriteLine(report.ToString());
            return rows;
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
