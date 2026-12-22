using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>Two threads that each wait for solves of the other's methods finish, and answer as one thread asking in turn does.</summary>
    public sealed class SolvesSharedBetweenThreadsTests
    {
        private const string CallEachOther = """
            class C
            {
                public void M() { A(5); B(7); }
                private static int A(int a) { return a > 0 ? B(a - 1) : a; }
                private static int B(int b) { return b > 0 ? A(b - 1) : b; }
            }
            """;

        private static ValueFact[] Ask(CompilationFacts facts, Compilation compilation, params string[] methods) => methods
            .Select(name => compilation.GetTypeByMetadataName("C")!.GetMembers(name).OfType<IMethodSymbol>().Single())
            .SelectMany(method => new[] { facts.FactOf(method.Parameters[0]), facts.FactOf(method) })
            .ToArray();

        [Fact]
        public void TwoMethodsThatCallEachOtherAskedFromEitherEndAtOnceAnswerAsInTurn()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, CallEachOther);
            var inTurn = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults);
            var expected = Ask(inTurn, compilation, "A", "B");

            for (var round = 0; round < 50; round++)
            {
                var facts = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults);
                using var together = new Barrier(participantCount: 2);
                ValueFact[]? fromA = null;
                ValueFact[]? fromB = null;
                var first = new Thread(() =>
                {
                    together.SignalAndWait();
                    fromA = Ask(facts, compilation, "A", "B");
                });
                var second = new Thread(() =>
                {
                    together.SignalAndWait();
                    fromB = Ask(facts, compilation, "B", "A");
                });
                first.Start();
                second.Start();
                first.Join();
                second.Join();

                for (var i = 0; i < expected.Length; i++)
                {
                    Assert.True(expected[i].SameAs(fromA![i]), "asked from A, answer " + i);
                    Assert.True(expected[(i + 2) % expected.Length].SameAs(fromB![i]), "asked from B, answer " + i);
                }
            }
        }
    }
}
