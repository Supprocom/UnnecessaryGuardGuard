using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A shortcut to the upper end that the binary search below reaches by itself; each twin fails that by one detail.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class UpperEndSearchTests
    {
        private const string Search = """
            public long M(int kind, long budget)
            {
                if (Cost(kind, int.MaxValue) <= budget) return int.MaxValue;
                long low = 1;
                long high = int.MaxValue;
                while (low < high)
                {
                    var middle = low + ((high - low + 1) / 2);
                    if (Cost(kind, middle) <= budget)
                        low = middle;
                    else
                        high = middle - 1;
                }

                return low;
            }
            private static long Cost(int kind, long size) => kind switch
            {
                > 3 => Cost(kind - 1, size) + (2 * size),
                2 => size * (size - 1),
                _ => 0
            };
            """;

        [Fact]
        public async Task AShortcutTheSearchReachesByItselfIsReportedAsync() => Assert.True(await ReportsAsync(Search).ConfigureAwait(true));

        // One detail each: a cost that falls, one that the argument steers, a recursion that changes it, one that can wrap,
        // a middle that need not move, and a search that starts above another end.
        [Theory]
        [InlineData("2 => size * (size - 1),", "2 => 1000 - size,")]
        [InlineData("2 => size * (size - 1),", "2 => size > 7 ? 1 : size,")]
        [InlineData("Cost(kind - 1, size)", "Cost(kind - 1, size - 1)")]
        [InlineData("2 => size * (size - 1),", "2 => size * size * size,")]
        [InlineData("(high - low + 1) / 2", "(high - low) / 2")]
        [InlineData("long high = int.MaxValue;", "long high = int.MaxValue - 1;")]
        [InlineData("Cost(kind - 1, size) + (2 * size)", "Cost(kind - 1, size) + size * (size - 1)")]
        [InlineData("Cost(kind - 1, size) + (2 * size)", "2 * Cost(kind - 1, size)")]
        [InlineData("Cost(kind - 1, size) + (2 * size)", "Cost(kind - 1, size) + Cost(kind - 2, size)")]
        public async Task AShortcutTheSearchMayNotReachIsKeptAsync(string from, string to)
        {
            var changed = Search.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Search, changed, StringComparer.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        // An int cost whose term for each trip round the cycle is large enough to wrap it within the frames of a stack.
        [Fact]
        public async Task AShortcutAheadOfACostThatCanWrapAnIntIsKeptAsync()
        {
            var changed = Search
                .Replace("private static long Cost(", "private static int Cost(", StringComparison.Ordinal)
                .Replace("Cost(kind - 1, size) + (2 * size)", "Cost(kind - 1, size) + 100", StringComparison.Ordinal)
                .Replace("2 => size * (size - 1),", "2 => 1,", StringComparison.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        private static async Task<bool> ReportsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }
    }
}
