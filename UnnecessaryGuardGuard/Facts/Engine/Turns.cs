using System;
using System.Collections.Generic;
using System.Threading;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Every wait of one thread for work of another goes through here, so a ring of waits is seen when its last wait begins. A wait that may
    /// be given up (the waiter can do the work itself) is given up then; a wait that may not (the value exists once) is never the only kind in a
    /// ring, because a ring of those alone would be a value that needs itself.
    /// </summary>
    internal static class Turns
    {
        private static readonly object Gate = new();
        private static readonly Dictionary<object, Waiter> Waiting = new();

        [ThreadStatic]
        private static object? _me;

        /// <summary>What stands for the calling thread as the owner of a turn.</summary>
        public static object Me => _me ??= new object();

        /// <summary>True when the calling thread now does the work of <paramref name="turn"/>; false when it has been done, after waiting for it.</summary>
        public static bool TakeOrWait(Turn turn)
        {
            object me = Me;
            lock (Gate)
            {
                if (!turn.Done && turn.Owner is null)
                {
                    turn.Owner = me;
                    return true;
                }

                if (!turn.Done && ReferenceEquals(turn.Owner, me))
                {
                    throw new InvalidOperationException("The value being computed was asked for by its own computation.");
                }

                Wait(turn, me, mayGiveUp: false);
                return false;
            }
        }

        /// <summary>
        /// Waits for another thread's <paramref name="turn"/>, unless waiting could keep either thread from ever finishing: then, or when the
        /// calling thread does that work itself further up its stack, it returns at once.
        /// </summary>
        public static void WaitUnlessRing(Turn turn)
        {
            object me = Me;
            lock (Gate)
            {
                if (!ReferenceEquals(turn.Owner, me))
                {
                    Wait(turn, me, mayGiveUp: true);
                }
            }
        }

        /// <summary>Ends the work of <paramref name="turn"/> and wakes whoever waits for it.</summary>
        public static void Finish(Turn turn)
        {
            lock (Gate)
            {
                turn.Done = true;
                turn.Owner = null;
                Monitor.PulseAll(Gate);
            }
        }

        private static void Wait(Turn turn, object me, bool mayGiveUp)
        {
            if (turn.Done)
            {
                return;
            }

            var waiter = new Waiter(turn, mayGiveUp);
            Waiting[me] = waiter;
            try
            {
                BreakRing(me);
                while (!turn.Done && !waiter.GivenUp)
                {
                    _ = Monitor.Wait(Gate);
                }
            }
            finally
            {
                _ = Waiting.Remove(me);
            }
        }

        // Follows who the calling thread waits for. A way that comes back to it is a ring, and one wait on it that may be given up is.
        private static void BreakRing(object me)
        {
            var seen = new HashSet<object>();
            Waiter? giveUp = null;
            object thread = me;
            while (seen.Add(thread)
                && Waiting.TryGetValue(thread, out Waiter? waiter)
                && !waiter.GivenUp
                && !waiter.Turn.Done
                && waiter.Turn.Owner is { } owner)
            {
                if (waiter.MayGiveUp)
                {
                    giveUp = waiter;
                }

                if (ReferenceEquals(owner, me))
                {
                    if (giveUp is not null)
                    {
                        giveUp.GivenUp = true;
                        Monitor.PulseAll(Gate);
                    }

                    return;
                }

                thread = owner;
            }
        }

        private sealed class Waiter
        {
            public Waiter(Turn turn, bool mayGiveUp)
            {
                Turn = turn;
                MayGiveUp = mayGiveUp;
            }

            public Turn Turn { get; }

            public bool MayGiveUp { get; }

            public bool GivenUp { get; set; }
        }
    }
}
