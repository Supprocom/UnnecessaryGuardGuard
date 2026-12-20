using System;
using UnnecessaryGuardGuard.Guards;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.OtherCodeFactSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Drop-side exclusion (i) (ruling 18:48Z): what becomes of the element a continue skips.</summary>
    public sealed class SkippedElementFateTests
    {
        private const string Tail = "static void Use(int x) { }\nList<int> kept = new();\nList<int> skipped = new();\nint count;\n";

        private static ElementFate F(string members) =>
            Fate(members.Contains("/*S*/", StringComparison.Ordinal) ? members : members.Insert(members.IndexOf("if (", StringComparison.Ordinal), "/*S*/ "));

        [Fact]
        public void TheBranchEmittingTheElementConsumesIt() =>
            Assert.Equal(ElementFate.ConsumedByTheBranch, F("void M(int[] a) { foreach (var k in a) { if (k < 0) { skipped.Add(k); continue; } kept.Add(k); } } " + Tail));

        [Fact]
        public void TheBranchWritingTheArgumentConsumesIt() =>
            Assert.Equal(ElementFate.ConsumedByTheBranch, F("void M(int[] a, int[] b) { foreach (var k in a) { if (k < 0) { b[0] = k; continue; } kept.Add(k); } } " + Tail));

        [Fact]
        public void ASiblingStatementConsumesIt() =>
            Assert.Equal(ElementFate.ConsumedBySibling, F("void M(int[] a) { foreach (var k in a) { Use(k); if (k < 0) continue; kept.Add(k); } } " + Tail));

        [Fact]
        public void AnotherLoopOverTheSameMembersConsumesIt() =>
            Assert.Equal(ElementFate.ConsumedByAnotherLoop, F("int[] items = new int[3]; void M() { foreach (var k in items) { if (k < 0) continue; kept.Add(k); } } void Other() { foreach (var k in items) { skipped.Add(k); } } " + Tail));

        [Fact]
        public void NoOtherLoopOverTheMembersLosesIt() =>
            Assert.Equal(ElementFate.Lost, F("int[] items = new int[3]; int[] more = new int[3]; void M() { foreach (var k in items) { if (k < 0) continue; kept.Add(k); } } void Other() { foreach (var k in more) { skipped.Add(k); } } " + Tail));

        [Fact]
        public void ACountThatIsThrownOnIsATrace() =>
            Assert.Equal(ElementFate.TracedByCount, F("void M(int[] a) { var n = 0; foreach (var k in a) { if (k < 0) { n++; continue; } kept.Add(k); } if (n > 0) throw new InvalidOperationException(); } " + Tail));

        [Fact]
        public void ACountThatIsPrintedIsATrace() =>
            Assert.Equal(ElementFate.TracedByCount, F("void M(int[] a) { var n = 0; foreach (var k in a) { if (k < 0) { n++; continue; } kept.Add(k); } Console.WriteLine(n); } " + Tail));

        [Fact]
        public void ACountOnlyStoredIsALoss() =>
            Assert.Equal(ElementFate.Lost, F("void M(int[] a) { foreach (var k in a) { if (k < 0) { count++; continue; } kept.Add(k); } } " + Tail));

        [Fact]
        public void ABareContinueIsALoss() =>
            Assert.Equal(ElementFate.Lost, F("void M(int[] a) { foreach (var k in a) { if (k < 0) continue; kept.Add(k); } } " + Tail));
    }
}
