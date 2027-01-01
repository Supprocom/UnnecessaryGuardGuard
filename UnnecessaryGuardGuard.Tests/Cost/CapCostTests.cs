using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// A method with many caps is read once for all of them: what is read grows with the number of caps, not with its square.
    /// </summary>
    public sealed class CapCostTests
    {
        private const int FewCaps = 250;
        private const int ManyCaps = 1000;

        // Four times the caps, with room for what doesn't grow with them; the square would be sixteen times.
        private const int MostGrowth = 5;

        [Fact]
        public async Task TheReadsForTheCapsOfAMethodGrowWithTheCapsAsync()
        {
            var few = await ReadsAsync(FewCaps).ConfigureAwait(true);
            var many = await ReadsAsync(ManyCaps).ConfigureAwait(true);

            Assert.True(few > 0 && many <= MostGrowth * few, few + " reads for " + FewCaps + " caps and " + many + " for " + ManyCaps);
        }

        private static async Task<int> ReadsAsync(int caps)
        {
            // Every cap passes the check that throws, so each one asks what changed the list since.
            var body = string.Concat(Enumerable.Repeat("foreach (var o in orders.Take(50)) { } ", caps));
            var source = "using System; using System.Collections.Generic; using System.Linq; "
                + "class C { static void M(List<int> orders) { if (orders.Count > 50) throw new ArgumentException(\"many\"); " + body + "} }";
            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.First();
            var reads = 0;

            // Other tests run beside this one: only what is read in this source counts.
            void Count(IOperation read)
            {
                if (ReferenceEquals(read.Syntax.SyntaxTree, tree))
                {
                    _ = Interlocked.Increment(ref reads);
                }
            }

            Action<IOperation> counter = Count;
            TracedLimits.Reading += counter;
            try
            {
                _ = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            }
            finally
            {
                TracedLimits.Reading -= counter;
            }

            return reads;
        }
    }
}
