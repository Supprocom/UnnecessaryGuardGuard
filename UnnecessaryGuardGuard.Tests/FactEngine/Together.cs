using System;
using System.Globalization;
using System.Linq;
using System.Threading;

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
}
