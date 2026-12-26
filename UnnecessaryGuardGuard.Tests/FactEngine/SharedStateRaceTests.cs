using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>The same threads, round after round: each round's state is made once while they wait, then all go at it together.</summary>
    internal static class Together
    {
        /// <summary>
        /// Runs <paramref name="work"/> on <paramref name="threads"/> threads for each round until one says what went wrong. Returns that
        /// with the round it was, or null when every round went right.
        /// </summary>
        public static string? Rounds<TState>(int threads, int rounds, Func<TState> prepare, Func<int, TState, string?> work)
        {
            string? wrong = null;
            var round = 0;
            var over = false;
            TState state = default!;
            using var start = new Barrier(threads, _ =>
            {
                over = wrong is not null || round == rounds;
                if (!over)
                {
                    state = prepare();
                    round++;
                }
            });
            var running = Enumerable.Range(0, threads).Select(index => new Thread(() =>
            {
                while (true)
                {
                    start.SignalAndWait();
                    if (over)
                    {
                        return;
                    }

                    if (work(index, state) is { } what)
                    {
                        _ = Interlocked.CompareExchange(ref wrong, "round " + round.ToString(CultureInfo.InvariantCulture) + ": " + what, null);
                    }
                }
            })).ToList();
            running.ForEach(thread => thread.Start());
            running.ForEach(thread => thread.Join());
            return wrong;
        }
    }

    /// <summary>
    /// What kept states hold is read by several threads at once, and reading it can write: the number cached on a key, and the
    /// closing of a constraint store that was left open near the ends of long. A wrong answer there throws nothing; it gives a
    /// finding, or takes one, in one build and not in the next.
    /// </summary>
    [Trait("Lane", "Race")]
    public sealed class SharedStateRaceTests
    {
        private const int Threads = 8;
        private const int Reads = 2_000_000;
        private const int Variables = 30;
        private const int StoreRounds = 3000;

        [Fact]
        public void AKeyNumberedByTwoContextsAtOnceNeverGivesOnesNumberToTheOther()
        {
            var probe = FactProbe.Create("static void M(int a) { int b = a; Probe(b); }");
            var key = TrackedValue.ForLocal(probe.Root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().First().Local);
            object[] domains = { new(), new() };
            var stop = false;

            var wrong = Together.Rounds(Threads, rounds: 1, () => key, (index, shared) =>
            {
                var own = index % 2;
                for (var read = 0; read < Reads && !Volatile.Read(ref stop); read++)
                {
                    if (shared.TryGetCachedSlot(domains[own], out var slot) && slot != own + 1)
                    {
                        Volatile.Write(ref stop, true);
                        return "read " + read.ToString(CultureInfo.InvariantCulture) + " got " + slot.ToString(CultureInfo.InvariantCulture) + " for " + (own + 1).ToString(CultureInfo.InvariantCulture);
                    }

                    shared.CacheSlot(domains[own], own + 1);
                }

                return null;
            });

            Assert.Null(wrong);
        }

        // Each variable at most 1 above the next and some other way round, after one bound too far out to close on the spot.
        private static DifferenceConstraints Open()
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

        private static List<long?> Bounds(DifferenceConstraints store) =>
            (from x in Enumerable.Range(1, Variables) from y in Enumerable.Range(1, Variables) select store.GetBound(x, y)).ToList();

        [Fact]
        public void AnOpenConstraintStoreClosedByManyThreadsAtOnceGivesEachTheWholeClosure()
        {
            var expected = Bounds(Open());

            var wrong = Together.Rounds(Threads, StoreRounds, Open, (_, kept) =>
            {
                var bounds = Bounds(kept.Clone());
                var differing = Enumerable.Range(0, expected.Count).Count(i => bounds[i] != expected[i]);
                return differing == 0 ? null : differing.ToString(CultureInfo.InvariantCulture) + " bounds differ from the closure one thread gets";
            });

            Assert.Null(wrong);
        }
    }
}
