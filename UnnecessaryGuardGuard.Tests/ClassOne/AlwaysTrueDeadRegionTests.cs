using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// UGG1005 (Overwatch, 22 Dec, answer 5 of the open list): the message text stays as it is; the code that never runs is the
    /// diagnostic's additional locations, one per run of dead statements, each exactly the span from the first dead statement to the last.
    /// Dead code is marked in the member text by @@[ and @@].
    /// </summary>
    [Trait("Area", "AlwaysTrue")]
    public sealed class AlwaysTrueDeadRegionTests
    {
        private static async Task<(IReadOnlyList<(int Start, int End)> Actual, IReadOnlyList<(int Start, int End)> Expected, int Count1005)> RunAsync(string marked)
        {
            var expectedInMembers = new List<(int Start, int End)>();
            var stripped = new System.Text.StringBuilder();
            int open = -1;
            for (int i = 0; i < marked.Length; i++)
            {
                if (string.CompareOrdinal(marked, i, "@@[", 0, 3) == 0)
                {
                    open = stripped.Length;
                    i += 2;
                }
                else if (string.CompareOrdinal(marked, i, "@@]", 0, 3) == 0)
                {
                    expectedInMembers.Add((open, stripped.Length));
                    i += 2;
                }
                else
                {
                    stripped.Append(marked[i]);
                }
            }

            string members = stripped.ToString();
            string source = Wrap(members);
            int offset = source.IndexOf(members, StringComparison.Ordinal);
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var finding = all.Where(d => string.Equals(d.Id, "UGG1005", StringComparison.Ordinal)).ToList();
            Assert.Single(finding);
            Assert.All(finding[0].AdditionalLocations, l => Assert.Same(finding[0].Location.SourceTree, l.SourceTree));
            return (
                finding[0].AdditionalLocations.Select(l => (l.SourceSpan.Start, l.SourceSpan.End)).ToList(),
                expectedInMembers.Select(e => (e.Start + offset, e.End + offset)).ToList(),
                finding.Count);
        }

        [Fact]
        public async Task StatementsAfterAnAlwaysTrueReturnAreItsDeadRegionAsync()
        {
            var (actual, expected, _) = await RunAsync("""
                public int M(int[] items)
                {
                    var n = items.Length & 0;
                    if (n <= 7) return -1;
                    @@[var a = items[0];
                    return a;@@]
                }
                """).ConfigureAwait(true);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task StatementsAfterAnAlwaysTrueContinueInALoopAreItsDeadRegionAsync()
        {
            var (actual, expected, _) = await RunAsync("""
                public int M(int[] items)
                {
                    var n = items.Length & 0;
                    var total = 0;
                    foreach (var x in items)
                    {
                        if (n <= 7) continue;
                        @@[total += x;
                        Use();@@]
                    }
                    return total;
                }
                """).ConfigureAwait(true);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task StatementsAfterAnAlwaysTrueGuardInASwitchArmAreItsDeadRegionAsync()
        {
            var (actual, expected, _) = await RunAsync("""
                public int M(int[] items, int k)
                {
                    var n = items.Length & 0;
                    switch (k)
                    {
                        case 1:
                            if (n <= 7) return -1;
                            @@[Use();
                            return 2;@@]
                        default:
                            return 0;
                    }
                }
                """).ConfigureAwait(true);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task TheElseBranchAndTheStatementsAfterAreTheDeadRegionsOfAnAlwaysTrueIfAsync()
        {
            var (actual, expected, _) = await RunAsync("""
                public int M(int[] items)
                {
                    var n = items.Length & 0;
                    if (n <= 7) { return -1; }
                    else @@[{ Use(); }@@]
                    @@[return items[0];@@]
                }
                """).ConfigureAwait(true);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task AGuardInAnElseBranchHasOnlyTheStatementsAfterItInThatBranchAsync()
        {
            var (actual, expected, _) = await RunAsync("""
                public int M(int[] items, int k)
                {
                    var n = items.Length & 0;
                    if (k > 0) { Use(); }
                    else
                    {
                        if (n <= 7) return -1;
                        @@[Use();
                        return 1;@@]
                    }
                    return 0;
                }
                """).ConfigureAwait(true);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task AnAlwaysTrueGuardWithNothingAfterItHasNoDeadRegionAsync()
        {
            var (actual, expected, count) = await RunAsync("""
                public void M(int[] items)
                {
                    var n = items.Length & 0;
                    if (n <= 7) return;
                }
                """).ConfigureAwait(true);
            Assert.Empty(expected);
            Assert.Empty(actual);
            Assert.Equal(1, count);
        }
    }
}
