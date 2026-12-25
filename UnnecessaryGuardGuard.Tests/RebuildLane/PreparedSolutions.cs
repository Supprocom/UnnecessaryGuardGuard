using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// The solutions of <see cref="RebuildLaneTests"/>: each shape restored and built once, and every scenario works on a copy of its own, so
    /// that the scenarios run side by side. A copy is at another path, so MSBuild does not take its outputs as up to date: it is built once, without
    /// a restore, before the scenario has it.
    /// </summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class PreparedSolutions : IDisposable
#pragma warning restore CA1515
    {
        private readonly ConcurrentDictionary<(bool WithUgg, string LibExtra), Lazy<Task<RebuildSolution>>> _solutions = new();

        public void Dispose()
        {
            foreach (var prepared in _solutions.Values)
            {
                // Every test has ended, so what was asked for is there, or its failure has been reported.
                if (prepared.Value.IsCompletedSuccessfully)
                {
#pragma warning disable VSTHRD002 // The task has completed.
                    prepared.Value.Result.Dispose();
#pragma warning restore VSTHRD002
                }
            }
        }

        /// <summary>A built solution of the shape that is the caller's alone, to dispose of.</summary>
        internal async Task<RebuildSolution> CopyAsync(bool withUgg, string libExtra = "")
        {
            var cancellation = TestContext.Current.CancellationToken;
            var prepared = _solutions.GetOrAdd(
                (withUgg, libExtra),
                shape => new Lazy<Task<RebuildSolution>>(() => PrepareAsync(shape.WithUgg, shape.LibExtra, cancellation), LazyThreadSafetyMode.ExecutionAndPublication));
            var copy = (await prepared.Value.ConfigureAwait(false)).Copy();
            await copy.BuildAsync(null, cancellation).ConfigureAwait(false);
            return copy;
        }

        private static async Task<RebuildSolution> PrepareAsync(bool withUgg, string libExtra, CancellationToken cancellation)
        {
            var solution = new RebuildSolution(withUgg, libExtra);
            await solution.RestoreAsync(cancellation).ConfigureAwait(false);
            await solution.BuildAsync(null, cancellation).ConfigureAwait(false);
            return solution;
        }
    }
}
