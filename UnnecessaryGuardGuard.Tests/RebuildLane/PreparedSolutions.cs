using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// The solutions of <see cref="RebuildLaneTests"/>, one of each shape, restored and built by one <c>dotnet build</c> and shared by the
    /// scenarios. The scenarios take turns on a solution; the solutions among themselves are built side by side. No two edits replace the same text.
    /// </summary>
#pragma warning disable CA1515 // xUnit hands it to a public test class, so it has to be public.
    public sealed class PreparedSolutions : IDisposable
#pragma warning restore CA1515
    {
        private readonly ConcurrentDictionary<(bool WithUgg, string LibExtra), Shape> _shapes = new();

        public void Dispose()
        {
            foreach (var shape in _shapes.Values)
            {
                shape.Dispose();
            }
        }

        /// <summary>The solution of a shape, built, and the caller's alone until the turn is disposed of.</summary>
        internal async Task<Turn> TakeAsync(bool withUgg, string libExtra = "")
        {
            var cancellation = TestContext.Current.CancellationToken;
            var shape = _shapes.GetOrAdd((withUgg, libExtra), static _ => new Shape());
            await shape.Gate.WaitAsync(cancellation).ConfigureAwait(false);
            var turn = new Turn(shape);
            try
            {
                if (shape.Solution is null)
                {
                    shape.Solution = new RebuildSolution(withUgg, libExtra);
                    await shape.Solution.BuildAsync(null, cancellation, restore: true).ConfigureAwait(false);
                }
                else if (!shape.Solution.IsBuilt)
                {
                    throw new InvalidOperationException(
                        "Not run: the shared solution (with UGG: " + withUgg + ") is not in a built state at the start of this scenario. An earlier scenario's "
                        + "first build or edit failed to build; its failure is the one to read.");
                }

                return turn;
            }
            catch
            {
                turn.Dispose();
                throw;
            }
        }

        internal sealed class Shape : IDisposable
        {
            public SemaphoreSlim Gate { get; } = new(1, 1);

            public RebuildSolution? Solution { get; set; }

            public void Dispose()
            {
                Solution?.Dispose();
                Gate.Dispose();
            }
        }

        internal readonly struct Turn : IDisposable
        {
            private readonly Shape _shape;

            public Turn(Shape shape) => _shape = shape;

            public RebuildSolution Solution => _shape.Solution!;

            public void Dispose() => _shape.Gate.Release();
        }
    }
}
