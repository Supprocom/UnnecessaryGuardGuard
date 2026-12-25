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
        [InlineData("kept.Add(page.Seq);", "", false)]
        public async Task EverySpellingOfASkipGetsOneVerdictAsync(string body, string record, bool warns)
        {
            var otherwise = record.Length == 0 ? "" : " else { " + record + " }";
            var before = record.Length == 0 ? "" : record + " ";
            var throws = record.StartsWith("throw", System.StringComparison.Ordinal);
            var spellings = new[]
            {
                Loop("if (" + Keep + ") { " + body + " }" + otherwise),
                Loop("if (!(" + Keep + ")) { " + before + (throws ? "" : "continue; ") + "} " + body),
                Single("if (" + Keep + ") { " + body + " }" + otherwise),
                Single("if (!(" + Keep + ")) { " + before + (throws ? "" : "return kept; ") + "} " + body),
                Loop(body, "Enumerable.Where(pages, page => { if (!(" + Keep + ")) { " + before + "return false; } return true; })"),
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

            Assert.Equal(Enumerable.Repeat(warns, spellings.Length), verdicts);
        }

        private static string Loop(string statements, string over = "pages") =>
            Type("public static List<ulong> Observe(IReadOnlyList<Page> pages, Learner learner) { var kept = new List<ulong>(); foreach (var page in " + over + ") { " + statements + " } return kept; }");

        private static string Single(string statements) =>
            Type("public static List<ulong> Observe(Page page, Learner learner) { var kept = new List<ulong>(); " + statements + " return kept; }");

        private static string Type(string method) =>
            "using System;\nusing System.Collections.Generic;\nusing System.Linq;\npublic sealed record Page(ulong Seq, int Kind);\n"
            + "public sealed class Learner { private readonly List<ulong> _seen = new(); public void Offer(ulong seq) { _seen.Add(seq); } }\n"
            + "public static class C\n{\n" + method + "\n}\n";

        [Fact]
        public async Task PlainIfThatOnlyPrintsIsNoSkipAsync()
        {
            var source = Type("public static void M(Page page) { if (page.Kind == 2) { Console.WriteLine(page.Seq); } }");
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.False(all.Any(d => d.Id.StartsWith("UGG3", System.StringComparison.Ordinal)));
        }
    }
}
