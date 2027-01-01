using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Owner, 20 Dec, via Overwatch 18:59Z: "If it has no branching paths then there is no narrowing". A skip whose bypassed code only puts the element,
    /// or a projection of it, into the method's result (the returned collection, an out parameter, or a collection parameter the method only adds to)
    /// is no narrowing at any severity. A skip whose bypassed code does more is still one.
    /// </summary>
    public sealed class OutputOnlySkipTests
    {
        private static async Task<string[]> SkipsAsync(string body) =>
            (await SkipDiagnosticsAsync(body).ConfigureAwait(true)).Select(d => d.Id).ToArray();

        private const string Filter = "public static List<string> Keys(IEnumerable<string> lines) { var keys = new List<string>(); foreach (var line in lines) { if (!line.StartsWith(\"key:\", StringComparison.Ordinal)) continue; keys.Add(line.Substring(4)); } return keys; }";

        // Owner, 20 Dec: the method says what it picks, or the skip is a narrowing that the documentation would clear.
        private static readonly string[] ExpectedSkipIds = { "UGG3105" };

        [Theory]
        [InlineData("")]
        [InlineData("/// <summary> </summary>\n")]
        [InlineData("// Picks the keys.\n")]
        [InlineData("/// <inheritdoc/>\n")]
        public async Task AFilterWithoutDocumentationIsANarrowingAsync(string comment) =>
            Assert.Equal(ExpectedSkipIds, await SkipsAsync(comment + Filter).ConfigureAwait(true));

        [Theory]
        [InlineData("/// <summary>The keys of the lines that have one.</summary>\n")]
        [InlineData("/** <summary>\n * The keys.\n * </summary> */\n")]
        [InlineData("/// <inheritdoc cref=\"string.Split(char[])\"/>\n")]
        public async Task ADocumentedFilterIsNoNarrowingAsync(string comment) =>
            Assert.Empty(await SkipsAsync(comment + Filter).ConfigureAwait(true));

        private static async Task<Diagnostic[]> SkipDiagnosticsAsync(string body)
        {
            var source = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\npublic sealed class Slot { public bool IsRetired; public int Size; public bool Ok; }\n"
                + "public static class C\n{\n" + body + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id is "UGG3105" or "UGG3002").ToArray();
        }

        [Fact]
        public async Task ARetiredSlotSkippedBeforeAStoreIntoTheTableIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("/// <summary>Picks elements.</summary> \npublic static Slot[] Rehash(Slot[] slots) { var table = new Slot[slots.Length * 2]; var n = 0; foreach (var slot in slots) { if (slot.IsRetired) continue; table[n++] = slot; } return table; }").ConfigureAwait(true));

        [Fact]
        public async Task APrefixFilterSkippedBeforeAnAddOfAProjectionIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("/// <summary>Picks elements.</summary> \npublic static List<string> Keys(IEnumerable<string> lines) { var keys = new List<string>(); foreach (var line in lines) { if (!line.StartsWith(\"key:\", StringComparison.Ordinal)) continue; keys.Add(line.Substring(4)); } return keys; }").ConfigureAwait(true));

        [Fact]
        public async Task ATryParseFilterSkippedBeforeAnAddOfTheParsedValueIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("/// <summary>Picks elements.</summary> \npublic static List<int> Numbers(IEnumerable<string> items) { var numbers = new List<int>(); foreach (var s in items) { if (!int.TryParse(s, out var n)) continue; numbers.Add(n); } return numbers; }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterThatOnlyAddsToACollectionParameterIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("/// <summary>Picks elements.</summary> \npublic static void Fill(IEnumerable<Slot> src, List<Slot> dst) { foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterThatOnlyAddsToAnOutParameterIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("/// <summary>Picks elements.</summary> \npublic static void Fill(IEnumerable<Slot> src, out List<Slot> dst) { dst = new List<Slot>(); foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterWhoseCollectionParameterIsAlsoReadIsStillANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("public static void Fill(IEnumerable<Slot> src, List<Slot> dst) { foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } if (dst.Count == 0) { throw new InvalidOperationException(); } }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterWhoseCollectionParameterIsAlsoClearedIsStillANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("public static void Fill(IEnumerable<Slot> src, List<Slot> dst) { dst.Clear(); foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } }").ConfigureAwait(true));

        [Fact]
        public async Task ASkipThatBypassesAWriteAReportAndATotalIsStillANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("public static int Total(IEnumerable<Slot> src, List<string> log) { var total = 0; foreach (var x in src) { if (x.IsRetired) continue; log.Add(x.Size.ToString()); total += x.Size; } return total; }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterWhoseCollectionParameterAlsoBypassesACountOrWriteIsStillANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("private static int _seen; public static void Fill(IEnumerable<Slot> src, List<Slot> dst) { foreach (var x in src) { if (!x.Ok) continue; _seen++; dst.Add(x); } }").ConfigureAwait(true));

        // ProvenLoss. A skip: a zero count also skips the two fields written by deconstruction.
        [Fact]
        public async Task AZeroCountThatSkipsAWriteOfFieldsIsANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("private static int _used; private static int _last; public static void Add(int count) { if (count == 0) return; (_used, _last) = (_used + 1, count); }").ConfigureAwait(true));

        // No Warning: what a count of zero skips writes only locals, by deconstruction, so no loss is shown; an Information says the check is unrecorded.
        [Fact]
        public async Task AZeroCountThatSkipsOnlyAWriteOfLocalsIsNoWarningAsync() =>
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(await SkipDiagnosticsAsync("public static void Add(int count) { if (count == 0) return; int used; int last; (used, last) = (1, count); _ = used + last; }").ConfigureAwait(true)).Severity);

        // A narrowing: the deconstruction writes only locals, but a count of zero also skips the print of them.
        [Fact]
        public async Task AZeroCountThatSkipsAPrintOfLocalsIsANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("public static void Add(int count) { if (count == 0) return; int used; int last; (used, last) = (1, count); Console.WriteLine(used + last); }").ConfigureAwait(true));

        // GuardWalker, writes read after the loop. No narrowing site: the leaving branch writes, by deconstruction, the flag and the value that are read after the loop.
        [Fact]
        public async Task ABreakThatHandsItsFindingToTheCodeAfterTheLoopIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static int Find(IEnumerable<int> xs) { var sum = 0; var at = 0; var bad = false; foreach (var x in xs) { if (x < 0) { (at, bad) = (x, true); break; } sum += x; } return bad ? at : sum; }").ConfigureAwait(true));

        // A narrowing: the same deconstruction writes locals nothing reads after the loop, so the rest of the input is dropped unsaid.
        [Fact]
        public async Task ABreakThatWritesOnlyUnreadLocalsIsANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("public static int Find(IEnumerable<int> xs) { var sum = 0; var at = 0; var bad = false; foreach (var x in xs) { if (x < 0) { (at, bad) = (x, true); break; } sum += x; } return sum; }").ConfigureAwait(true));

        // StateWrites. No Warning: what the skip bypasses moves, by deconstruction, the field a later throw is guarded by. The negatives are still passed over, so it stays an Info.
        [Fact]
        public async Task ASkipWhoseBypassedDeconstructionFeedsALaterThrowIsTracedAsync() =>
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(await SkipDiagnosticsAsync("private static int _kept; private static int _other; public static void Run(IEnumerable<int> xs) { foreach (var x in xs) { if (x < 0) continue; (_kept, _) = (_kept + 1, x); } if (_kept == 0) throw new InvalidOperationException(); }").ConfigureAwait(true)).Severity);

        // A narrowing: the same deconstruction moves another field, so the later throw says nothing about what was skipped.
        [Fact]
        public async Task ASkipWhoseBypassedDeconstructionFeedsNoLaterThrowIsANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("private static int _kept; private static int _other; public static void Run(IEnumerable<int> xs) { foreach (var x in xs) { if (x < 0) continue; (_other, _) = (_other + 1, x); } if (_kept == 0) throw new InvalidOperationException(); }").ConfigureAwait(true));

        private static readonly int[] AllFour = { 0, 1, 2, 3 };

        private static readonly int[] OnlyFirst = { 0 };

        // The run for CC-1392 (the same code as the case, executed): a flagged element followed by unflagged ones.
        private static void Process(bool[] flags, List<int> sink, bool guard)
        {
            for (var i = 0; i < flags.Length; i++)
            {
                if (guard && flags[i])
                {
                    return;
                }

                sink.Add(i);
            }
        }

        [Fact]
        public void AFlaggedElementFollowedByUnflaggedOnesIsLostWithTheGuard()
        {
            var flags = new[] { false, true, false, false };
            var without = new List<int>();
            var with = new List<int>();

            Process(flags, without, guard: false);
            Process(flags, with, guard: true);

            Assert.Equal(AllFour, without);
            Assert.Equal(OnlyFirst, with);
        }
    }
}
