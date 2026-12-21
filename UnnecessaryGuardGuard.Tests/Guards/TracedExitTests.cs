using System;
using UnnecessaryGuardGuard.Guards;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.OtherCodeFactSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Exclusion (iv), "the exit is traced": one positive and one negative per shape.</summary>
    public sealed class TracedExitTests
    {
        private const string Tail = "static int _s; static void Use(int x) { _s += x; }\n";

        private static TracedBy T(string members) =>
            Traced(members.Contains("/*S*/", StringComparison.Ordinal) ? members : members.Insert(members.IndexOf("if (", StringComparison.Ordinal), "/*S*/ "));

        [Fact]
        public void ABranchThatLogsIsTraced() =>
            Assert.Equal(TracedBy.TheBranch, T("void M(int x) { if (x < 0) { Console.WriteLine(x); return; } Use(x); } " + Tail));

        [Fact]
        public void ABareReturnIsNotTraced() =>
            Assert.Equal(TracedBy.None, T("void M(int x) { if (x < 0) { return; } Use(x); } " + Tail));

        [Fact]
        public void ALogJustBeforeTheIfIsATrace() =>
            Assert.Equal(TracedBy.LoggedBefore, T("void M(int x) { Console.WriteLine(x); if (x < 0) return; Use(x); } " + Tail));

        [Fact]
        public void ALogAfterTheIfIsNotATraceBefore() =>
            Assert.Equal(TracedBy.None, T("void M(int x) { if (x < 0) return; Console.WriteLine(x); Use(x); } " + Tail));

        [Fact]
        public void AFastPathWhoseFallThroughThrowsIsTraced() =>
            Assert.Equal(TracedBy.FallThroughTraces, T("int ok; static void Validate(int x) { throw new InvalidOperationException(); } void M(int x) { /*S*/ if (ok == x) return; Validate(x); } " + Tail));

        [Fact]
        public void AFastPathWhoseFallThroughValidatesAndMayThrowIsTraced() =>
            Assert.Equal(TracedBy.FallThroughTraces, T("int ok; static void Validate(int x) { if (x < 0) throw new InvalidOperationException(); } void M(int x) { /*S*/ if (ok == x) return; Validate(x); } " + Tail));

        [Fact]
        public void ADiscardedValidatorThatMayThrowIsTraced() =>
            Assert.Equal(TracedBy.FallThroughTraces, T("int ok; static int Get(int x) { if (x < 0) throw new InvalidOperationException(); return x; } void M(int x) { /*S*/ if (ok == x) return; _ = Get(x); } " + Tail));

        [Fact]
        public void AFallThroughHelperThatNeverThrowsIsNotATrace() =>
            Assert.Equal(TracedBy.None, T("int ok; static void Check(int x) { if (x < 0) { Use(x); } } void M(int x) { /*S*/ if (ok == x) return; Check(x); } " + Tail));

        [Fact]
        public void AFallThroughThatDoesNotThrowIsNotATrace() =>
            Assert.Equal(TracedBy.None, T("int ok; void M(int x) { if (ok == x) return; Use(x); } " + Tail));

        [Fact]
        public void ACountThrownOnAfterTheLoopIsAStatusTrace() =>
            Assert.Equal(TracedBy.StatusTraced, T("void M(int[] a, int want) { var n = 0; foreach (var k in a) { if (k == 0) continue; n++; } if (n != want) throw new InvalidOperationException(); } " + Tail));

        [Fact]
        public void ACountNobodyChecksIsNotATrace() =>
            Assert.Equal(TracedBy.None, T("int M(int[] a) { var n = 0; foreach (var k in a) { if (k == 0) continue; n++; } return n; } " + Tail));

        [Fact]
        public void ALoopThatThrowsWhenExhaustedIsTraced() =>
            Assert.Equal(TracedBy.ExhaustionTraced, T("void M(int[] a) { foreach (var k in a) { if (k != 0) continue; Use(k); return; } throw new InvalidOperationException(); } " + Tail));

        [Fact]
        public void ALoopFollowedByNothingIsNotTraced() =>
            Assert.Equal(TracedBy.None, T("void M(int[] a) { foreach (var k in a) { if (k != 0) continue; Use(k); return; } Use(0); } " + Tail));
    }
}
