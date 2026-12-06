using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class UnreportedGuardCounterTests
    {
        private const string Header = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nclass Node { public Node? Next; public int Value; public string? Name; }\n";

        private static UnreportedGuards Count(string members, params string[] extraSources)
        {
            var sources = new[] { Header + "class C\n{\n" + members + "\n}\n" }.Concat(extraSources).ToArray();
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, sources);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            return UnreportedGuardCounter.Count(compilation, tree => !tree.FilePath.EndsWith("File1.cs", System.StringComparison.Ordinal));
        }

        [Fact]
        public void CoalesceWithADefaultIsAReplace()
        {
            var counts = Count("string A(string? s) => s ?? \"none\"; int B(int? n) => n ?? 0; string C2(string? s, string? t) => s ?? t ?? \"x\";");

            Assert.Equal(4, counts.CoalesceDefaults);
            Assert.Equal(4, counts.Replaces);
            Assert.Equal(0, counts.Skips);
        }

        [Fact]
        public void CoalesceWithAThrowIsAlreadyAGuardAndNotCounted()
        {
            var counts = Count("string A(string? s) => s ?? throw new ArgumentNullException(nameof(s));");

            Assert.Equal(UnreportedGuards.None, counts);
        }

        [Fact]
        public void CoalesceAssignmentIsCountedWithTheCoalesceDefaults()
        {
            var counts = Count("void A(ref string? s) { s ??= \"x\"; } int B(int? n) => n ?? 0;");

            Assert.Equal(2, counts.CoalesceDefaults);
            Assert.Equal(2, counts.Replaces);
        }

        [Fact]
        public void LazyInitializationIsCountedAsAReplace()
        {
            var counts = Count(
                "string? _a; List<int>? _b; Node? _c;\n"
                + "string A() { if (_a == null) _a = \"x\"; return _a; }\n"
                + "List<int> B() { if (_b is null) { _b = new List<int>(); } return _b; }\n"
                + "Node Third() { if (null == _c) { Console.Write(1); _c = new Node(); } return _c; }");

            Assert.Equal(3, counts.LazyInits);
            Assert.Equal(3, counts.Replaces);
            Assert.Equal(0, counts.CoalesceDefaults);
        }

        [Fact]
        public void AnIfThatIsNotALazyInitializationIsNotCounted()
        {
            var counts = Count(
                "string? _a; string? _b;\n"
                + "string A() { if (_a == null) _b = \"x\"; return _a ?? string.Empty; }\n"
                + "string B() { if (_a == null) { _a = \"x\"; } else { _a = \"y\"; } return _a; }\n"
                + "void D() { if (_a == null) throw new InvalidOperationException(); }");

            Assert.Equal(0, counts.LazyInits);
            Assert.Equal(1, counts.CoalesceDefaults);
        }

        [Fact]
        public void EachConditionalAccessIsASkip()
        {
            var counts = Count("int? A(Node? n) => n?.Next?.Value; string? B(Node? n) => n?.Name; int C2(Node? n) => n?.Value ?? 0;");

            Assert.Equal(4, counts.ConditionalAccesses);
            Assert.Equal(1, counts.CoalesceDefaults);
            Assert.Equal(4, counts.Skips);
        }

        [Fact]
        public void LinqWhereIsASkip()
        {
            var counts = Count("int A(IEnumerable<int> xs) => xs.Where(x => x > 0).Count(); int B(int[] xs) => Enumerable.Where(xs, x => x > 1).Sum(); int C2(IQueryable<int> q) => q.Where(x => x > 2).Count();");

            Assert.Equal(3, counts.WhereCalls);
            Assert.Equal(3, counts.Skips);
        }

        [Fact]
        public void AWhereThatIsNotLinqIsNotCounted()
        {
            var counts = Count("int A(Mine m) => m.Where(1); int B(Mine m) => Mine.Where2(m);", "class Mine { public int Where(int x) => x; public static int Where2(Mine m) => 0; }");

            Assert.Equal(UnreportedGuards.None, counts);
        }

        [Fact]
        public void OtherLinqCallsAndPlainCodeAreNotCounted()
        {
            var counts = Count("int A(IEnumerable<int> xs) => xs.Select(x => x + 1).Count(); int B(int a, int b) => a > b ? a : b; void D(List<int> l) { foreach (var x in l) { if (x < 0) continue; } }");

            Assert.Equal(UnreportedGuards.None, counts);
        }

        [Fact]
        public void OnlyAnalyzedTreesAreCounted()
        {
            var counts = Count("string A(string? s) => s ?? \"a\";", "class Other { string A(string? s) => s ?? \"b\"; int? B(Other? o) => o?.GetHashCode(); }");

            Assert.Equal(1, counts.CoalesceDefaults);
            Assert.Equal(0, counts.ConditionalAccesses);
        }

        [Fact]
        public void CountsAddUp()
        {
            var sum = new UnreportedGuards(1, 2, 3, 4) + new UnreportedGuards(10, 20, 30, 40);

            Assert.Equal(new UnreportedGuards(11, 22, 33, 44), sum);
            Assert.Equal(110, sum.Total);
            Assert.Equal(55, sum.Replaces);
            Assert.Equal(55, sum.Skips);
        }
    }
}
