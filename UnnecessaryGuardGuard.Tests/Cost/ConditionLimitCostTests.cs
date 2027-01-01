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
    /// A condition with a limit in every part is read once for all of them: what is read grows with the number of parts, not with
    /// its square.
    /// </summary>
    public sealed class ConditionLimitCostTests
    {
        private const int FewParts = 250;
        private const int ManyParts = 1000;

        // Four times the parts, with room for what doesn't grow with them; the square would be sixteen times.
        private const int MostGrowth = 5;

        [Fact]
        public async Task TheReadsOfALongConditionGrowWithItsPartsAsync()
        {
            var few = await ReadsAsync(FewParts).ConfigureAwait(true);
            var many = await ReadsAsync(ManyParts).ConfigureAwait(true);

            Assert.True(few > 0 && many <= MostGrowth * few, few + " reads for " + FewParts + " parts and " + many + " for " + ManyParts);
        }

        private static async Task<int> ReadsAsync(int parts)
        {
            var condition = string.Join(" && ", Enumerable.Range(0, parts).Select(i => "a != " + i));
            var source = "class C { static void M(int a) { if (" + condition + ") return; } }";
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
