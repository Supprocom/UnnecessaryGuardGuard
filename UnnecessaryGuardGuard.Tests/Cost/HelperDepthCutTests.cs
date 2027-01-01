using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// The walks that follow a callee into its body count against the cross-method depth setting: a chain as long as the setting is followed, one call
    /// more is a depth cut that is listed like every other depth cut, and a call back into a method being followed ends the walk with no number.
    /// </summary>
    public sealed class HelperDepthCutTests
    {
        // M's bypassed code calls Level1(5); every level calls the next with the same argument and the last divides by it: the call is silent only
        // in the state of the caller (the argument is known to be 5), so the whole chain is followed.
        private static string SilentOnlyInStateChain(int levels)
        {
            var text = new StringBuilder();
            text.Append("public void M(int n) { if (n == 0) return; Use(Level1(5)); }\n");
            text.Append("private static void Use(int v) { }\n");
            for (int level = 1; level < levels; level++)
            {
                text.Append(CultureInfo.InvariantCulture, $"private static int Level{level}(int d) {{ return Level{level + 1}(d); }}\n");
            }

            text.Append(CultureInfo.InvariantCulture, $"private static int Level{levels}(int d) {{ return 100 / d; }}\n");
            return text.ToString();
        }

        private static async Task<(bool Reported, string[] DepthRows)> RunAsync(string members, AnalysisLimits limits)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(members));
            var seen = new ConcurrentQueue<NarrowingSite>();
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer(seen.Enqueue, limits)).ConfigureAwait(true);
            var rows = SiteRows.From(compilation, seen, Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src")
                .Where(row => string.Equals(row.Kind, "dial", StringComparison.Ordinal) && row.Format("listed").Contains("cross-method depth", StringComparison.Ordinal))
                .Select(row => row.Format("listed"))
                .ToArray();
            return (diagnostics.Any(d => d.Id is "UGG1002"), rows);
        }

        [Theory]
        [InlineData(3, 3, true)]
        [InlineData(3, 4, false)]
        [InlineData(8, 8, true)]
        [InlineData(8, 9, false)]
        public async Task AChainAsLongAsTheDepthIsFollowedAndOneCallMoreIsCutAndListedAsync(int depth, int levels, bool followed)
        {
            var (reported, rows) = await RunAsync(SilentOnlyInStateChain(levels), AnalysisLimits.Defaults with { CrossMethodDepth = depth }).ConfigureAwait(true);

            Assert.Equal(followed, reported);
            Assert.Equal(!followed, rows.Length > 0);
        }

        [Fact]
        public async Task ACalleeThatCallsItselfEndsTheWalkWithoutADepthCutAsync()
        {
            var members = """
                public void M(int n) { if (n == 0) return; Loop(5); }
                private static void Loop(int d) { if (d > 100) return; Loop(d + 1); }
                """;
            var (reported, rows) = await RunAsync(members, AnalysisLimits.Defaults).ConfigureAwait(true);

            Assert.False(reported);
            Assert.Empty(rows);
        }

        // What the recursion returns for 5 is read call by call, and the setting ends that before the recursion does.
        [Fact]
        public async Task AReturnedValueOfARecursionDeeperThanTheSettingIsListedAsADepthCutAsync()
        {
            var members = """
                public void M(int n) { if (n == 0) return; Use(Loop(5)); }
                private static void Use(int v) { }
                private static int Loop(int d) { return d > 100 ? 0 : Loop(d + 1) + 100 / d; }
                """;
            var (reported, rows) = await RunAsync(members, AnalysisLimits.Defaults).ConfigureAwait(true);

            Assert.False(reported);
            Assert.NotEmpty(rows);
        }
    }
}
