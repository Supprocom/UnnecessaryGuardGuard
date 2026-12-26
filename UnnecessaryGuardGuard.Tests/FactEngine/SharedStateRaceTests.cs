using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// What kept states hold is read by several threads at once, and reading it can write: the number cached on a key, and the
    /// closing of a constraint store that was left open near the ends of long. A wrong answer there throws nothing; it gives a
    /// finding, or takes one, in one build and not in the next.
    /// </summary>
    [Trait("Lane", "Race")]
    public sealed class SharedStateRaceTests
    {
        private const int Threads = 8;

        private static void TogetherOnThreads(Action<int> work)
        {
            using var start = new Barrier(Threads);
            var threads = Enumerable.Range(0, Threads).Select(index => new Thread(() =>
            {
                start.SignalAndWait();
                work(index);
            })).ToList();
            threads.ForEach(thread => thread.Start());
            threads.ForEach(thread => thread.Join());
        }

        [Fact]
        public void AKeyNumberedByTwoContextsAtOnceNeverGivesOnesNumberToTheOther()
        {
            const int Reads = 2_000_000;
            var probe = FactProbe.Create("static void M(int a) { int b = a; Probe(b); }");
            var local = probe.Root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().First().Local;
            var key = TrackedValue.ForLocal(local);
            object[] domains = { new(), new() };
            var wrong = 0;

            TogetherOnThreads(index =>
            {
                var own = index % 2;
                for (var read = 0; read < Reads && Volatile.Read(ref wrong) == 0; read++)
                {
                    if (key.TryGetCachedSlot(domains[own], out var slot))
                    {
                        if (slot != own + 1)
                        {
                            Interlocked.Increment(ref wrong);
                        }
                    }

                    key.CacheSlot(domains[own], own + 1);
                }
            });

            Assert.Equal(0, wrong);
        }

        [Fact]
        public void AnOpenConstraintStoreClosedByManyThreadsAtOnceGivesEachTheWholeClosure()
        {
            const int Variables = 30;
            const int Rounds = 3000;

            // Each variable at most 1 above the next and some other way round, then one bound too far out to close on the spot.
            static DifferenceConstraints Open()
            {
                var store = new DifferenceConstraints();
                Assert.True(store.Add(Variables, 1, long.MaxValue / 2));
                for (var x = Variables - 1; x > 0; x--)
                {
                    Assert.True(store.Add(x, x + 1, 1));
                    Assert.True(store.Add(x + 1, (x % 7) + 1, x % 5));
                }

                return store;
            }

            static long?[] All(DifferenceConstraints store) =>
                (from x in Enumerable.Range(1, Variables) from y in Enumerable.Range(1, Variables) select store.GetBound(x, y)).ToArray();

            var expected = All(Open());
            var wrong = new ConcurrentQueue<int>();
            for (var round = 0; round < Rounds && wrong.IsEmpty; round++)
            {
                var kept = Open();
                TogetherOnThreads(_ =>
                {
                    if (!All(kept.Clone()).SequenceEqual(expected))
                    {
                        wrong.Enqueue(round);
                    }
                });
            }

            Assert.Empty(wrong);
        }
    }
}
