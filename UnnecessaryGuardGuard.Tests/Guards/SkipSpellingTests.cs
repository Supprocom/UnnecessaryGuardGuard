using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Owner, 23 Dec: a skip counts the same however it is written. One body, every spelling, one verdict.</summary>
    public sealed class SkipSpellingTests
    {
        private const string Keep = "page.Kind != 2";

        [Theory]
        [InlineData("learner.Offer(page.Seq);", "", true)]
        [InlineData("learner.Offer(page.Seq);", "Console.WriteLine(page.Seq);", false)]
        [InlineData("learner.Offer(page.Seq);", "throw new InvalidOperationException();", false)]
        [InlineData("kept.Add(page.Seq);", "", true)]
        public async Task EverySpellingOfASkipGetsOneVerdictAsync(string body, string record, bool warns)
        {
            var verdicts = await VerdictsOfAllSpellingsAsync(body, record, doc: string.Empty).ConfigureAwait(true);
            Assert.Equal(Enumerable.Repeat(warns, verdicts.Count), verdicts);
        }

        [Fact]
        public async Task EverySpellingOfADocumentedOutputOnlyFilterGetsNoVerdictAsync()
        {
            var verdicts = await VerdictsOfAllSpellingsAsync("kept.Add(page.Seq);", "", "/// <summary>Keeps pages with another kind.</summary>\n").ConfigureAwait(true);
            Assert.Equal(Enumerable.Repeat(false, verdicts.Count), verdicts);
        }

        private static async Task<System.Collections.Generic.List<bool>> VerdictsOfAllSpellingsAsync(string body, string record, string doc)
        {
            var otherwise = record.Length == 0 ? "" : " else { " + record + " }";
            var before = record.Length == 0 ? "" : record + " ";
            var throws = record.StartsWith("throw", System.StringComparison.Ordinal);
            var spellings = new[]
            {
                Loop("if (" + Keep + ") { " + body + " }" + otherwise, doc: doc),
                Loop("if (!(" + Keep + ")) { " + before + (throws ? "" : "continue; ") + "} " + body, doc: doc),
                Single("if (" + Keep + ") { " + body + " }" + otherwise, doc: doc),
                Single("if (!(" + Keep + ")) { " + before + (throws ? "" : "return kept; ") + "} " + body, doc: doc),
                Loop("if (!(" + Keep + ")) { " + record + " } else { " + body + " }", doc: doc),
                Single("if (!(" + Keep + ")) { " + record + " } else { " + body + " }", doc: doc),
                Loop(body, "Enumerable.Where(pages, page => { if (!(" + Keep + ")) { " + before + "return false; } return true; })", doc: doc),
            };
            if (throws)
            {
                spellings = spellings.Take(spellings.Length - 1).ToArray();
            }

            var verdicts = new System.Collections.Generic.List<bool>();
            foreach (var source in spellings)
            {
                var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
                verdicts.Add(all.Any(d => d.Id.StartsWith("UGG3", System.StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning));
            }

            return verdicts;
        }

        private static string Loop(string statements, string over = "pages", string doc = "") =>
            Type(doc + "public static List<ulong> Observe(IReadOnlyList<Page> pages, Learner learner) { var kept = new List<ulong>(); foreach (var page in " + over + ") { " + statements + " } return kept; }");

        private static string Single(string statements, string doc = "") =>
            Type(doc + "public static List<ulong> Observe(Page page, Learner learner) { var kept = new List<ulong>(); " + statements + " return kept; }");

        private static string Type(string method) =>
            "using System;\nusing System.Collections.Generic;\nusing System.Linq;\npublic sealed record Page(ulong Seq, int Kind);\n"
            + "public sealed class Learner { private readonly List<ulong> _seen = new(); public void Offer(ulong seq) { _seen.Add(seq); } }\n"
            + "public static class C\n{\n" + method + "\n}\n";

        [Theory]
        [InlineData("public static void Loop(int n) { if (n > 0) { Loop(n - 1); } }")]
        [InlineData("public static void Loop(int n) { if (n <= 0) return; Loop(n - 1); }")]
        [InlineData("public static void Walk(Node node) { if (node != null) { Walk(node.Left); Walk(node.Right); } }")]
        [InlineData("public static void Walk(Node node) { if (node is null) return; Walk(node.Left); }")]
        [InlineData("public static void Even(int n) { if (n > 0) { Odd(n - 1); } } private static void Odd(int n) { Even(n - 1); }")]
        [InlineData("public static void Walk(Node node, List<Node> found) { found.Add(node); if (node.Left is not null) Walk(node.Left, found); }")]
        [InlineData("public static void Walk(List<Node> nodes) { if (nodes is { Count: > 0 }) { foreach (var node in nodes) { Walk(node.Children); } } }")]
        public async Task TheEndOfARecursionIsNoSkipAsync(string method) =>
            Assert.Empty(await NarrowingsAsync(method).ConfigureAwait(true));

        [Theory]
        [InlineData("public static void Walk(Node node) { if (node.Kind != 2) { Walk(node.Left); } }")]
        [InlineData("public static void Walk(Node node) { if (node.Kind == 2) return; Walk(node.Left); }")]
        [InlineData("public static void Loop(int n, int x, Sink sink) { if (n > 0) { sink.Offer(x); Loop(n - 1, x, sink); } }")]
        [InlineData("public static void Walk(Node node, int depth, int most, List<Node> found) { found.Add(node); if (depth < most) foreach (var child in node.Children) Walk(child, depth + 1, most, found); }")]
        [InlineData("public static void Walk(List<Node> nodes) { if (nodes is { Count: > 3 }) { foreach (var node in nodes) { Walk(node.Children); } } }")]
        public async Task ARecursionThatPassesAnInputOverIsASkipAsync(string method) =>
            Assert.NotEmpty(await NarrowingsAsync(method).ConfigureAwait(true));

        [Theory]
        [InlineData("_seen.Add(seq); Console.WriteLine(seq);", true)]
        [InlineData("Console.WriteLine(seq);", false)]
        public async Task ACallThatWorksAndPrintsIsNoRecordOfTheSkippedInputAsync(string offer, bool warns)
        {
            var source = "using System;\nusing System.Collections.Generic;\npublic sealed class Teller { private readonly List<ulong> _seen = new(); public void Offer(ulong seq) { " + offer + " } }\n"
                + "public static class C { public static void M(ulong seq, int kind, Teller teller) { if (kind != 2) { teller.Offer(seq); } } }\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Equal(warns, all.Any(d => string.Equals(d.Id, "UGG3105", System.StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning));
        }

        [Theory]
        [InlineData("var kept = new List<ulong>(); if (page.Kind == 2) { return kept; } learner.Offer(page.Seq); return kept;", "UGG3105")]
        [InlineData("var kept = new List<ulong>(); if (page.Kind == 2) { return kept; } learner.Offer(page.Seq); kept = new List<ulong> { page.Seq }; return kept;", "UGG3103")]
        [InlineData("var kept = new List<ulong>(); if (page.Kind == 2) { kept = new List<ulong>(); return kept; } learner.Offer(page.Seq); return kept;", "UGG3103")]
        public async Task AnEarlyReturnOfTheKeptLocalStopsOnlyWhereTheLocalHasOneValueAsync(string statements, string id)
        {
            var source = Type("public static List<ulong> Observe(Page page, Learner learner) { " + statements + " }");
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Contains(all, d => string.Equals(d.Id, id, System.StringComparison.Ordinal));
        }

        [Fact]
        public async Task ANullTestOfAMemberGetsOneSeverityHoweverItIsWrittenAsync()
        {
            const string Head = "public readonly struct Target { public Target(string? symbol) { Symbol = symbol; } public string? Symbol { get; } }\n"
                + "public sealed class C { private readonly System.Collections.Generic.HashSet<string> _seen = new();\n"
                + "private void Register(Target target) { if (target.Symbol is null) { return; } _seen.Add(target.Symbol); }\n";
            var verdicts = new System.Collections.Generic.List<string>();
            foreach (var method in new[] { "public void A(Target target) { if (target.Symbol is not null) { Register(target); } }", "public void B(Target target) { if (target.Symbol is null) { return; } Register(target); }" })
            {
                var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), "#nullable enable\n" + Head + method + " }\n").ConfigureAwait(true);
                verdicts.Add(string.Join(";", all.Where(d => string.Equals(d.Id, "UGG3105", System.StringComparison.Ordinal)).Select(d => d.Severity + " " + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))));
            }

            Assert.Equal(verdicts[1], verdicts[0]);
        }

        private static async Task<Diagnostic[]> NarrowingsAsync(string method)
        {
            var source = "using System;\nusing System.Collections.Generic;\npublic sealed class Node { public int Kind; public Node Left; public Node Right; public List<Node> Children; }\n"
                + "public sealed class Sink { private readonly List<int> _seen = new(); public void Offer(int x) { _seen.Add(x); } }\npublic static class C\n{\n" + method + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG3", System.StringComparison.Ordinal)).ToArray();
        }

        [Fact]
        public async Task PlainIfThatOnlyPrintsIsNoSkipAsync()
        {
            var source = Type("public static void M(Page page) { if (page.Kind == 2) { Console.WriteLine(page.Seq); } }");
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.False(all.Any(d => d.Id.StartsWith("UGG3", System.StringComparison.Ordinal)));
        }
    }
}
