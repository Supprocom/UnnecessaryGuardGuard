using System;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.OtherCodeFactSupport;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Exclusion (i), "other code handles what it skips": one positive and one negative per shape.</summary>
    public sealed class OtherCodeHandlesTests
    {
        // The target is the if marked /*S*/, or the first if.
        private static string Mark(string members) =>
            members.Contains("/*S*/", System.StringComparison.Ordinal) ? members : members.Insert(members.IndexOf("if (", System.StringComparison.Ordinal), "/*S*/ ");

        private static HandledBy H(string members) => Handled(Mark(members));

        private const string Tail = "static void Use(int x) { }\n";

        [Fact]
        public void SetFilledByTheTestPositive() => Assert.Equal(HandledBy.SetFilledByTheTest, H("HashSet<int> seen = new(); void M(int x) { if (!seen.Add(x)) return; Use(x); } " + Tail));

        [Fact]
        public void SetFilledByTheTestNegative() => Assert.Equal(HandledBy.None, H("void M(int x) { if (x < 0) return; Use(x); } " + Tail));

        [Fact]
        public void AWatermarkTheMethodAdvancesHandlesIt() =>
            Assert.Equal(HandledBy.StateAdvancedByTheMethod, H("int done; void M(int n) { if (n <= done) return; Use(n); done = n; } " + Tail));

        [Fact]
        public void AWatermarkNothingAdvancesDoesNot() =>
            Assert.Equal(HandledBy.None, H("int limit; void M(int n) { if (n <= limit) return; Use(n); } " + Tail));

        [Fact]
        public void AFlagSetInTheLoopHandlesIt() =>
            Assert.Equal(HandledBy.StateAdvancedByTheMethod, H("void M(int[] a) { var done = false; foreach (var k in a) { if (done) continue; Use(k); done = true; } } " + Tail));

        [Fact]
        public void AFlagNeverSetDoesNot() =>
            Assert.Equal(HandledBy.None, H("void M(int[] a) { var done = false; foreach (var k in a) { if (done) continue; Use(k); } } " + Tail));

        [Fact]
        public void AMapFilledInTheLoopHandlesIt() =>
            Assert.Equal(HandledBy.StateAdvancedByTheMethod, H("void M(int[] a) { var seen = new Dictionary<int, int>(); foreach (var k in a) { if (seen.TryGetValue(k, out var v)) continue; seen[k] = 1; Use(k); } } " + Tail));

        [Fact]
        public void AMapNeverFilledDoesNot() =>
            Assert.Equal(HandledBy.None, H("void M(int[] a, Dictionary<int, int> seen) { foreach (var k in a) { if (seen.TryGetValue(k, out var v)) continue; Use(k); } } " + Tail));

        [Fact]
        public void AnArrayTheMethodStoresIntoHandlesIt() =>
            Assert.Equal(HandledBy.StateAdvancedByTheMethod, H("void M(int[] list, ref int n, int x) { for (var i = 0; i < n; i++) if (list[i] == x) return; list[n++] = x; } " + Tail));

        [Fact]
        public void AWatermarkWrittenByACalleeHandlesIt() =>
            Assert.Equal(HandledBy.StateAdvancedByTheMethod, H("int cap; void Grow(int n) { cap = n; } void M(int n) { if (n <= cap) return; Grow(n); } " + Tail));

        [Fact]
        public void TheConditionsOwnWorkHandlesIt() =>
            Assert.Equal(HandledBy.TheConditionDoesTheWork, H("int adopted; bool TryTake(int x) { adopted = x; return true; } void M(int x) { if (TryTake(x)) return; Use(x); } " + Tail));

        [Fact]
        public void APurePredicateDoesNot() =>
            Assert.Equal(HandledBy.None, H("bool IsBig(int x) { return x > 9; } void M(int x) { if (IsBig(x)) return; Use(x); } " + Tail));

        [Fact]
        public void TheBranchsOwnWorkHandlesIt() =>
            Assert.Equal(HandledBy.BranchOwnWork, H("void M(int x) { if (x < 0) { Use(x); return; } Use(x + 1); } " + Tail));

        [Fact]
        public void ABareExitIsNotOwnWork() =>
            Assert.Equal(HandledBy.None, H("void M(int x) { if (x < 0) { return; } Use(x + 1); } " + Tail));

        [Fact]
        public void ALaterLoopOverTheSameCollectionHandlesIt() =>
            Assert.Equal(HandledBy.LaterLoopOverTheSame, H("class S { public int Size; } S[] slots = new S[4]; void M() { foreach (var s in slots) { if (s.Size == 0) continue; Use(s.Size); } foreach (var s in slots) { if (s.Size != 0) Use(1); } } " + Tail));

        [Fact]
        public void ALaterLoopOverAnotherCollectionDoesNot() =>
            Assert.Equal(HandledBy.None, H("class S { public int Size; } S[] slots = new S[4]; S[] other = new S[4]; void M() { foreach (var s in slots) { if (s.Size == 0) continue; Use(s.Size); } foreach (var s in other) { if (s.Size != 0) Use(1); } } " + Tail));

        [Fact]
        public void ACountTakenBeforeTheExitHandlesIt() =>
            Assert.Equal(HandledBy.CountedBeforeTheExit, H("float M(int[] a) { var total = 0; var hit = 0; foreach (var k in a) { total++; if (k == 0) continue; hit++; } return (float)hit / total; } " + Tail));

        [Fact]
        public void ACountNeverReadAfterDoesNot() =>
            Assert.Equal(HandledBy.None, H("int M(int[] a) { var total = 0; var hit = 0; foreach (var k in a) { total++; if (k == 0) continue; hit++; } return hit; } " + Tail));

        [Fact]
        public void ABitmaskTheMethodSetsHandlesIt() =>
            Assert.Equal(HandledBy.BitmaskSetByTheMethod, H("void M(int n, int[] cost) { for (var mask = 0; mask < (1 << n); mask++) { for (var b = 0; b < n; b++) { if ((mask & (1 << b)) != 0) continue; cost[mask | (1 << b)] = cost[mask] + 1; } } } " + Tail));

        [Fact]
        public void ABitmaskNothingSetsDoesNot() =>
            Assert.Equal(HandledBy.None, H("void M(int n, int mask, int[] cost) { for (var b = 0; b < n; b++) { if ((mask & (1 << b)) != 0) continue; cost[b] = 1; } } " + Tail));

        [Fact]
        public void ALaterCallThatLoopsOverTheSameCollectionHandlesIt() =>
            Assert.Equal(HandledBy.LaterCallIteratesTheSame, H("static int CheckAll(int[] items, int count) { for (var i = 0; i < count; i++) if (items[i] < 0) return 1; return 0; } int M(int[] items, int mask, int count) { var kept = 0; for (var i = 0; i < count; i++) { /*S*/ if (((mask >> i) & 1) == 0) continue; kept += items[i]; } return kept + CheckAll(items, count); } " + Tail));

        [Fact]
        public void ALaterCallThatDoesNotLoopDoesNot() =>
            Assert.Equal(HandledBy.None, H("static int First(int[] items, int count) { return items[0]; } int M(int[] items, int flags, int count) { var kept = 0; for (var i = 0; i < count; i++) { /*S*/ if (flags == i) continue; kept += items[i]; } return kept + First(items, count); } " + Tail));

        [Fact]
        public void EntriesTheMethodWritesExplicitlyHandleIt() =>
            Assert.Equal(HandledBy.EntriesWrittenExplicitly, H("void M(float[] m, int n, int p) { m[p * n + p] = 1f; for (var i = 0; i < n; i++) { if (i == p) continue; m[i * n + p] = 2f; } } " + Tail));

        [Fact]
        public void EntriesNobodyWritesDoNot() =>
            Assert.Equal(HandledBy.None, H("void M(float[] m, int n, int p) { for (var i = 0; i < n; i++) { if (i == p) continue; m[i * n + p] = 2f; } } " + Tail));

        [Fact]
        public void AnotherMethodOfTheTypeThatHandlesTheKindHandlesIt() =>
            Assert.Equal(HandledBy.AnotherMethodHandlesTheKind, H("static bool IsMove(int x) { return x == 7; } public void Entry(int x) { if (IsMove(x)) { Fail(); } } static void Fail() { throw new InvalidOperationException(); } void M(int x) { /*S*/ if (IsMove(x)) return; Use(x); } " + Tail));

        [Fact]
        public void AnotherMethodThatDoesNotTestTheKindDoesNot() =>
            Assert.Equal(HandledBy.None, H("static bool IsMove(int x) { return x == 7; } static bool IsOther(int x) { return x == 8; } public void Entry(int x) { if (IsOther(x)) { Fail(); } } static void Fail() { throw new InvalidOperationException(); } void M(int x) { /*S*/ if (IsMove(x)) return; Use(x); } " + Tail));

        [Fact]
        public void AnotherMethodThatTestsTheSameTypeHandlesIt() =>
            Assert.Equal(HandledBy.AnotherMethodHandlesTheKind, H("public void Entry(object o) { if (o is string) { Use(1); } } void M(object o) { /*S*/ if (o is string) return; Use(2); } " + Tail));

        [Fact]
        public void AnotherMethodThatTestsAnotherTypeDoesNot() =>
            Assert.Equal(HandledBy.None, H("public void Entry(object o) { if (o is int) { Use(1); } } void M(object o) { /*S*/ if (o is string) return; Use(2); } " + Tail));

        [Fact]
        public void AHelperEveryCallerHasAlreadyProcessedInputForIsHandled() =>
            Assert.Equal(HandledBy.EveryCallerProcessedItFirst, H("void M(int x) { Use(x); Helper(x); } void Helper(int x) { /*S*/ if (x < 0) return; Use(x + 1); } " + Tail));

        [Fact]
        public void AHelperOneCallerCallsFirstIsNotHandled() =>
            Assert.Equal(HandledBy.None, H("void M(int x) { Use(x); Helper(x); } void N(int x) { Helper(x); } void Helper(int x) { /*S*/ if (x < 0) return; Use(x + 1); } " + Tail));

        [Fact]
        public void APublicHelperIsNotHandled() =>
            Assert.Equal(HandledBy.None, H("void M(int x) { Use(x); Helper(x); } public void Helper(int x) { /*S*/ if (x < 0) return; Use(x + 1); } " + Tail));

        [Fact]
        public void AnotherMethodThatConsumesTheSameCollectionHandlesIt() =>
            Assert.Equal(HandledBy.AnotherLoopConsumesTheElements, H("List<int> items = new(); List<int> done = new(); void M() { foreach (var k in items) { /*S*/ if (k < 0) continue; Use(k); } } void FreeAll() { foreach (var k in items) { done.Add(k); } } " + Tail));

        [Fact]
        public void AnotherMethodThatOnlyReadsTheCollectionDoesNotHandleIt() =>
            Assert.Equal(HandledBy.None, H("List<int> items = new(); void M() { foreach (var k in items) { /*S*/ if (k < 0) continue; Use(k); } } int Count() { var n = 0; foreach (var k in items) { n++; } return n; } " + Tail));
    }
}
