using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// The solutions of <see cref="RebuildLaneTests"/>, each restored and built once. The scenarios of the class run one after another on them:
    /// every scenario ends with a successful build, so the next one starts from a built solution, and no two edits replace the same text.
    /// </summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class PreparedSolutions : IDisposable
#pragma warning restore CA1515
    {
        private readonly Dictionary<(bool WithUgg, string LibExtra), (RebuildSolution Solution, Task Built)> _solutions = new();

        public void Dispose()
        {
            foreach (var (solution, _) in _solutions.Values.ToList())
            {
                solution.Dispose();
            }
        }

        internal async Task<RebuildSolution> GetAsync(bool withUgg, string libExtra = "")
        {
            if (!_solutions.TryGetValue((withUgg, libExtra), out var prepared))
            {
                var solution = new RebuildSolution(withUgg, libExtra);
                prepared = (solution, PrepareAsync(solution));
                _solutions[(withUgg, libExtra)] = prepared;
            }

            await prepared.Built.ConfigureAwait(false);
            return prepared.Solution;
        }

        private static async Task PrepareAsync(RebuildSolution solution)
        {
            var cancellation = TestContext.Current.CancellationToken;
            await solution.RestoreAsync(cancellation).ConfigureAwait(false);
            await solution.BuildAsync(null, cancellation).ConfigureAwait(false);
        }
    }
}
