using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>The cross-method facts answer the same whatever the order of the questions and whatever was cached (spec 14).</summary>
    public sealed class DeterminismTests
    {
        // A chain deeper than the depth limit, a cycle, a diamond and a constructor-fed field: every kind of cut-off.
        private const string Members = """
            static int F0() => F1(); static int F1() => F2(); static int F2() => F3(); static int F3() => F4();
            static int F4() => F5(); static int F5() => F6(); static int F6() => F7(); static int F7() => F8();
            static int F8() => F9(); static int F9() => 3;
            static int Ping(int n) => n > 0 ? Pong(n - 1) : 1; static int Pong(int n) => n > 0 ? Ping(n - 1) : 2;
            static int Left() => Base() + 1; static int Right() => Base() + 2; static int Base() => 7;
            readonly int _a; readonly int _b;
            public C() { _a = Base(); _b = Ping(3); }
            static void Take(int x) { }
            static void Callers() { Take(F0()); Take(Left()); Take(Right()); Take(Ping(2)); Take(F9()); Take(Base()); }
            """;

        private static string Describe(CrossProbe probe, ISymbol symbol) => symbol switch
        {
            IMethodSymbol method => "method " + method.Name + "=" + probe.Facts.FactOf(method).Range,
            IParameterSymbol parameter => "parameter " + parameter.Name + "=" + probe.Facts.FactOf(parameter).Range,
            IFieldSymbol field => "field " + field.Name + "=" + probe.Facts.FactOf(field).Range,
            _ => string.Empty,
        };

        private static List<ISymbol> Questions(CrossProbe probe)
        {
            var symbols = new List<ISymbol>();
            foreach (var method in probe.Type.GetMembers().OfType<IMethodSymbol>().Where(m => m.MethodKind == MethodKind.Ordinary))
            {
                symbols.Add(method);
                symbols.AddRange(method.Parameters);
            }

            symbols.AddRange(probe.Type.GetMembers().OfType<IFieldSymbol>().Where(f => f.IsReadOnly));
            return symbols;
        }

        private static Dictionary<string, string> Answers(IEnumerable<int> order)
        {
            var probe = CrossProbe.Create(Members, ownReferences: true);
            var questions = Questions(probe);
            var answers = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (int index in order.Where(i => i < questions.Count))
            {
                var text = Describe(probe, questions[index]);
                answers[questions[index].ToDisplayString()] = text;
            }

            return answers;
        }

        [Fact]
        public void TheAnswerToAQuestionDoesNotDependOnTheOrderOfTheQuestions()
        {
            int count = Questions(CrossProbe.Create(Members, ownReferences: true)).Count;
            var forward = Answers(Enumerable.Range(0, count));
            var backward = Answers(Enumerable.Range(0, count).Reverse());
            var shuffled = Answers(Enumerable.Range(0, count).OrderBy(i => (i * 7919) % 31));

            Assert.True(forward.Count >= 15);
            foreach (var pair in forward)
            {
                Assert.Equal(pair.Value, backward[pair.Key]);
                Assert.Equal(pair.Value, shuffled[pair.Key]);
            }
        }

        [Fact]
        public void AskingAgainGivesTheSameAnswer()
        {
            var probe = CrossProbe.Create(Members, ownReferences: true);
            var first = Questions(probe).Select(q => Describe(probe, q)).ToList();
            var second = Questions(probe).Select(q => Describe(probe, q)).ToList();

            Assert.Equal(first, second);
        }

        [Fact]
        public void ASmallBudgetGivesTheSameAnswersInAnyOrder()
        {
            foreach (int budget in new[] { 1, 3, 8, 25 })
            {
                var probeA = CrossProbe.Create(Members, stepBudget: budget, ownReferences: true);
                var probeB = CrossProbe.Create(Members, stepBudget: budget, ownReferences: true);
                var forward = Questions(probeA).Select(q => q.ToDisplayString() + " " + Describe(probeA, q)).OrderBy(x => x, StringComparer.Ordinal).ToList();
                var backward = Enumerable.Reverse(Questions(probeB)).Select(q => q.ToDisplayString() + " " + Describe(probeB, q)).OrderBy(x => x, StringComparer.Ordinal).ToList();

                Assert.Equal(forward, backward);
            }
        }

        [Fact]
        public void AnExhaustedBudgetIsCounted()
        {
            var probe = CrossProbe.Create(Members, stepBudget: 3, ownReferences: true);
            _ = Describe(probe, probe.Method("F0"));

            Assert.True(probe.Facts.ExhaustedRequests > 0);
            Assert.Equal(0, CrossProbe.Create(Members, ownReferences: true).Facts.ExhaustedRequests);
        }

        [Fact]
        public void QuestionsFromSeveralThreadsGiveTheSerialAnswers()
        {
            var serial = CrossProbe.Create(Members, ownReferences: true);
            var expected = Questions(serial).Select(q => q.ToDisplayString() + " " + Describe(serial, q)).OrderBy(x => x, StringComparer.Ordinal).ToList();

            for (int round = 0; round < 5; round++)
            {
                var probe = CrossProbe.Create(Members, ownReferences: true);
                var questions = Questions(probe);
                var results = new System.Collections.Concurrent.ConcurrentBag<string>();
                System.Threading.Tasks.Parallel.ForEach(
                    questions.Select((q, i) => (q, i)).OrderBy(t => (t.i * 31 + round * 17) % 23),
                    new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 },
                    pair => results.Add(pair.q.ToDisplayString() + " " + Describe(probe, pair.q)));

                Assert.Equal(expected, results.OrderBy(x => x, StringComparer.Ordinal).ToList());
            }
        }
    }
}
