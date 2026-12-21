using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Another route to the skipped element that UGG sees but cannot decide: one positive and one negative per route.</summary>
    public sealed class OtherRouteToTheElementTests
    {
        private const string Tail = "static int _s; static void Use(int x) { _s += x; }\n";

        private static OtherRoute R(string members)
        {
            var site = OtherCodeFactSupport.Site(members.Contains("/*S*/", StringComparison.Ordinal) ? members : members.Insert(members.IndexOf("if (", StringComparison.Ordinal), "/*S*/ "));
            return OtherRouteToTheElement.Find(site.Compilation, site.Conditional, site.Region);
        }

        [Fact]
        public void AnOuterLoopThatChangesTheComparedValueRerunsTheElement() =>
            Assert.Equal(OtherRoute.EnclosingLoopRerunsIt, R("void M(int[] edges, int n) { for (var round = 0; round < n; round++) { var vertex = round; foreach (var edge in edges) { if (edge != vertex) continue; Use(edge); } } } " + Tail));

        [Fact]
        public void AnOuterLoopWhoseValueTheConditionDoesNotReadIsNoRoute() =>
            Assert.Equal(OtherRoute.None, R("void M(int[] edges, int n) { for (var round = 0; round < n; round++) { foreach (var edge in edges) { if (edge < 0) continue; Use(edge); } } } " + Tail));

        [Fact]
        public void AnEarlierLoopThatWritesTheSameOutputsIsARoute() =>
            Assert.Equal(OtherRoute.EarlierLoopWritesTheSameOutputs, R("void M(int[] output, int first, int end) { for (var row = 0; row < first; row++) { output[row] = 0; } for (var slot = 0; slot < end; slot++) { if (slot < first) continue; output[slot] = 1; } } " + Tail));

        [Fact]
        public void AnEarlierLoopThatWritesElsewhereIsNoRoute() =>
            Assert.Equal(OtherRoute.None, R("void M(int[] output, int[] other, int first, int end) { for (var row = 0; row < first; row++) { other[row] = 0; } for (var slot = 0; slot < end; slot++) { if (slot < first) continue; output[slot] = 1; } } " + Tail));

        [Fact]
        public void ACallerThatLoopsUntilNothingChangesIsARoute() =>
            Assert.Equal(OtherRoute.CallerLoopsToFixpoint, R("void Run(int[] a) { var changed = true; for (var pass = 0; pass < 9 && changed; pass++) { changed = false; for (var i = 0; i < a.Length; i++) { if (Merge(a, i)) changed = true; } } } bool Merge(int[] a, int i) { /*S*/ if (a[i] == 0) return false; a[i]--; return true; } " + Tail));

        [Fact]
        public void ACallerWithAPlainLoopIsNoRoute() =>
            Assert.Equal(OtherRoute.None, R("void Run(int[] a) { for (var i = 0; i < a.Length; i++) { Merge(a, i); } } bool Merge(int[] a, int i) { /*S*/ if (a[i] == 0) return false; a[i]--; return true; } " + Tail));

        [Fact]
        public void AnotherMethodLoopingOverTheSameCollectionIsARoute() =>
            Assert.Equal(OtherRoute.LaterMethodReadsTheSameCollection, R("List<int> items = new(); void M() { foreach (var k in items) { if (k < 0) continue; Use(k); } } void Complete() { foreach (var k in items) { Use(k + 1); } } " + Tail));

        [Fact]
        public void AnotherMethodLoopingOverAnotherCollectionIsNoRoute() =>
            Assert.Equal(OtherRoute.None, R("List<int> items = new(); List<int> more = new(); void M() { foreach (var k in items) { if (k < 0) continue; Use(k); } } void Complete() { foreach (var k in more) { Use(k + 1); } } " + Tail));
    }
}
