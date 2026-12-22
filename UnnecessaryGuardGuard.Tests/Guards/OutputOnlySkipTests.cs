using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        private static async Task<string[]> SkipsAsync(string body)
        {
            var source = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\npublic sealed class Slot { public bool IsRetired; public int Size; public bool Ok; }\n"
                + "public static class C\n{\n" + body + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id is "UGG3105" or "UGG3002").Select(d => d.Id).ToArray();
        }

        [Fact]
        public async Task ARetiredSlotSkippedBeforeAStoreIntoTheTableIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static Slot[] Rehash(Slot[] slots) { var table = new Slot[slots.Length * 2]; var n = 0; foreach (var slot in slots) { if (slot.IsRetired) continue; table[n++] = slot; } return table; }").ConfigureAwait(true));

        [Fact]
        public async Task APrefixFilterSkippedBeforeAnAddOfAProjectionIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static List<string> Keys(IEnumerable<string> lines) { var keys = new List<string>(); foreach (var line in lines) { if (!line.StartsWith(\"key:\", StringComparison.Ordinal)) continue; keys.Add(line.Substring(4)); } return keys; }").ConfigureAwait(true));

        [Fact]
        public async Task ATryParseFilterSkippedBeforeAnAddOfTheParsedValueIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static List<int> Numbers(IEnumerable<string> items) { var numbers = new List<int>(); foreach (var s in items) { if (!int.TryParse(s, out var n)) continue; numbers.Add(n); } return numbers; }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterThatOnlyAddsToACollectionParameterIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static void Fill(IEnumerable<Slot> src, List<Slot> dst) { foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } }").ConfigureAwait(true));

        [Fact]
        public async Task AFilterThatOnlyAddsToAnOutParameterIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static void Fill(IEnumerable<Slot> src, out List<Slot> dst) { dst = new List<Slot>(); foreach (var x in src) { if (!x.Ok) continue; dst.Add(x); } }").ConfigureAwait(true));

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

        // A skip: a zero count also skips the two fields written by deconstruction.
        [Fact]
        public async Task AZeroCountThatSkipsAWriteOfFieldsIsANarrowingAsync() =>
            Assert.NotEmpty(await SkipsAsync("private static int _used; private static int _last; public static void Add(int count) { if (count == 0) return; (_used, _last) = (_used + 1, count); }").ConfigureAwait(true));

        // No narrowing: the same deconstruction writes locals, so nothing is lost at a count of zero.
        [Fact]
        public async Task AZeroCountThatSkipsOnlyAWriteOfLocalsIsNoNarrowingAsync() =>
            Assert.Empty(await SkipsAsync("public static void Add(int count) { if (count == 0) return; int used; int last; (used, last) = (1, count); Console.WriteLine(used + last); }").ConfigureAwait(true));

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
