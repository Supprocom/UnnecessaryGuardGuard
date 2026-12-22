using System;
using System.Threading;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A thread may wait for another thread's solve, but never where that would stop both for good.</summary>
    public sealed class TurnsTests
    {
        [Fact]
        public void AWaitForASolveIsGivenUpWhenTheSolvingThreadNeedsWhatTheWaiterIsComputing()
        {
            var solve = new Turn();
            using var solving = new ManualResetEventSlim();
            using var computing = new ManualResetEventSlim();
            var value = new SharedOnce<int>(() =>
            {
                computing.Set();
                solving.Wait(TestContext.Current.CancellationToken);
                Turns.WaitUnlessRing(solve);
                return 1;
            });
            var seen = 0;
            var solver = new Thread(() =>
            {
                Assert.True(Turns.TakeOrWait(solve));
                computing.Wait(TestContext.Current.CancellationToken);
                solving.Set();
                seen = value.Value;
                Turns.Finish(solve);
            });
            var computer = new Thread(() => _ = value.Value);
            computer.Start();
            solver.Start();

            computer.Join();
            solver.Join();

            Assert.Equal(1, seen);
        }

        [Fact]
        public void AWaiterGetsTheValueTheOtherThreadComputed()
        {
            var computed = 0;
            var value = new SharedOnce<int>(() => Interlocked.Increment(ref computed));
            var threads = new Thread[Environment.ProcessorCount];
            for (var i = 0; i < threads.Length; i++)
            {
                threads[i] = new Thread(() => Assert.Equal(1, value.Value));
                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            Assert.Equal(1, computed);
            Assert.True(value.IsValueCreated);
        }

        [Fact]
        public void AValueThatAsksForItselfAndAFailedComputationBothThrow()
        {
            SharedOnce<int>? itself = null;
            itself = new SharedOnce<int>(() => itself!.Value);

            Assert.Throws<InvalidOperationException>(() => itself.Value);
            Assert.Throws<InvalidOperationException>(() => itself.Value);
            Assert.False(itself.IsValueCreated);
        }
    }
}
