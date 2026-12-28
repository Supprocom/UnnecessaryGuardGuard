using System;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// Limits how many memory- and CPU-intensive compilations run concurrently across parallel xUnit tests,
    /// avoiding oversubscription and peak-RSS spikes while keeping lighter tests fully parallel.
    /// </summary>
    internal static class HeavyTestGate
    {
        /// <summary>Maximum number of heavy compilation tests allowed to execute concurrently (1 on hosts with 4 or fewer logical cores, otherwise half the logical cores).</summary>
        public static int MaxConcurrentHeavyTests { get; } = Environment.ProcessorCount <= 4 ? 1 : Environment.ProcessorCount / 2;

        /// <summary>Recommended inner batch parallelism inside a gated heavy test so combined work stays near the logical core count.</summary>
        public static int InnerParallelism { get; } = Math.Max(1, Environment.ProcessorCount / 2);

        private static readonly SemaphoreSlim Gate = new(MaxConcurrentHeavyTests, MaxConcurrentHeavyTests);

        /// <summary>Waits for a heavy-test execution slot and returns a lease that releases it on disposal.</summary>
        public static async Task<Lease> AcquireAsync(CancellationToken cancellationToken)
        {
            await Gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            return new Lease(Gate);
        }

        /// <summary>A single acquired slot on <see cref="HeavyTestGate"/>.</summary>
        internal sealed class Lease : IDisposable
        {
            private SemaphoreSlim? _gate;

            public Lease(SemaphoreSlim gate) => _gate = gate;

            public void Dispose() => Interlocked.Exchange(ref _gate, null)?.Release();
        }
    }
}
