using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// A cut belongs to the solve that made it and is kept with that solve's answer: whoever takes the answer counts it, so the number of cuts does
    /// not depend on which thread solved first, or on whether that thread was counting.
    /// </summary>
    public sealed class DialCutsOnKeptAnswersTests
    {
        // Asking what L5's parameter holds walks up four callers: more than the depth of 2 the facts are given.
        private const string Chain = """
            class C
            {
                public void M() { L1(5); }
                private static void L1(int a) { L2(a); }
                private static void L2(int b) { L3(b); }
                private static void L3(int c) { L4(c); }
                private static void L4(int d) { L5(d); }
                private static int L5(int e) { return 100 / e; }
            }
            """;

        private static (CompilationFacts Facts, IParameterSymbol Asked) Fresh()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Chain);
            var facts = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults with { CrossMethodDepth = 2 });
            var asked = compilation.GetTypeByMetadataName("C")!.GetMembers("L5").OfType<IMethodSymbol>().Single().Parameters[0];
            return (facts, asked);
        }

        // One asker with its own counter for the compilation whose hits are counted in "compilationHits".
        private static void Ask(DialHits compilationHits, CompilationFacts facts, IParameterSymbol asked)
        {
            using var dials = new DialHits(compilationHits).Enter();
            _ = facts.FactOf(asked);
        }

        private static int CountOneAfterTheOther()
        {
            var (facts, asked) = Fresh();
            var hits = new DialHits();
            Ask(hits, facts, asked);
            Ask(hits, facts, asked);
            return hits.Sites.Count();
        }

        [Fact]
        public void TwoThreadsAskingAtOnceCountWhatOneAfterTheOtherCounts()
        {
            var (facts, asked) = Fresh();
            var hits = new DialHits();
            using var together = new Barrier(participantCount: 2);
            var threads = Enumerable.Range(0, 2)
                .Select(_ => new Thread(() =>
                {
                    together.SignalAndWait();
                    Ask(hits, facts, asked);
                }))
                .ToArray();
            foreach (var thread in threads)
            {
                thread.Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            var oneAfterTheOther = CountOneAfterTheOther();
            Assert.NotEqual(0, oneAfterTheOther);
            Assert.Equal(oneAfterTheOther, hits.Sites.Count());
        }

        [Fact]
        public void ACutMadeByASolveNobodyCountedIsCountedByWhoeverTakesTheKeptAnswer()
        {
            var (facts, asked) = Fresh();
            _ = facts.FactOf(asked);

            var hits = new DialHits();
            Ask(hits, facts, asked);

            Assert.Equal(CountOneAfterTheOther(), hits.Sites.Count());
        }
    }
}
