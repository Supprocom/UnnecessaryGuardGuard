using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A skip written with its empty side first, and the words about a method's own answer, which stand only where it has one
    /// (CC-2600 through CC-2602).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesOpenRowsATests
    {
        // CC-2600: `if (!x) { } else { use(); }` is the skip that `if (!x) continue; use();` is.
        private const string Source2600 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2600
            {
                public sealed record Page(ulong Seq, int Kind);

                public sealed class Learner
                {
                    private readonly List<ulong> _seen = new();

                    public void Offer(ulong seq) { _seen.Add(seq); }
                }

                public static class C
                {
            // BEGIN_CITED
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        foreach (var page in pages)
                        {
                            if (page.Kind == 2) { }    // <- MUST-FIRE here
                            else { learner.Offer(page.Seq); }
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2600")]
        public Task CC2600Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2600", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2600);

        // CC-2601: twin of CC-2600, the side that was empty prints what it passes over.
        private const string Source2601 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2601
            {
                public sealed record Page(ulong Seq, int Kind);

                public sealed class Learner
                {
                    private readonly List<ulong> _seen = new();

                    public void Offer(ulong seq) { _seen.Add(seq); }
                }

                public static class C
                {
            // BEGIN_CITED
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        foreach (var page in pages)
                        {
                            if (page.Kind == 2) { Console.WriteLine(page.Seq); }    // <- MUST-NOT-FIRE here
                            else { learner.Offer(page.Seq); }
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2601")]
        public Task CC2601Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2601", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2601);

        // CC-2602: a plain Task, a constructor, a setter and an event accessor have no answer; a method that returns a value has one.
        [Theory(DisplayName = "CC-2602")]
        [InlineData("public static System.Threading.Tasks.Task A(List<Row> rows) { LOOP return System.Threading.Tasks.Task.CompletedTask; }", false)]
        [InlineData("public static System.Threading.Tasks.ValueTask A(List<Row> rows) { LOOP return default; }", false)]
        [InlineData("public C(List<Row> rows) { LOOP }", false)]
        [InlineData("public static List<Row> A { set { var rows = value; LOOP } }", false)]
        [InlineData("public static event System.Action A { add { var rows = Held; LOOP } remove { } }", false)]
        [InlineData("public static int A(List<Row> rows) { LOOP return rows.Count; }", true)]
        public async Task TheOwnAnswerIsNamedOnlyWhereThereIsOneAsync(string member, bool named)
        {
            const string Loop = "foreach (var row in rows) { if (row.IsPadding) continue; }";
            var source = "using System.Collections.Generic;\npublic sealed class Row { public bool IsPadding { get; init; } }\n"
                + "public class C\n{\npublic static List<Row> Held = new();\n" + member.Replace("LOOP", Loop, StringComparison.Ordinal) + "\n}\n";

            var all = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);

            var message = Assert.Single(all, d => string.Equals(d.Id, "UGG3002", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Equal(named, message.Contains("own answer", StringComparison.Ordinal));
        }
    }
}
