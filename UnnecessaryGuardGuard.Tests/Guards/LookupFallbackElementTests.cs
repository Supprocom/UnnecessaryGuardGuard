using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A missed lookup that takes a stored value in its place is a replace, wherever the value is stored (PR-6, CC-0289).</summary>
    public sealed class LookupFallbackElementTests
    {
        private static async Task<int> ReplaceWarningsAsync(string fallback)
        {
            var source = "using System;\nusing System.Collections.Generic;\n"
                + "public static class C\n{\n    public sealed class Row { public long Count; }\n"
                + "    private static long Compute(int i) => i;\n"
                + "    public static long M(Dictionary<int, long> pending, Dictionary<int, long> memo, long[] array, Row[] rows, IReadOnlyList<long> list, int i) =>\n"
                + "        pending.TryGetValue(i, out var updated) ? updated : " + fallback + ";\n}\n";
            var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return found.Count(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }

        [Theory]
        [InlineData("array[i]")]
        [InlineData("rows[i].Count")]
        [InlineData("list[i]")]
        [InlineData("memo[i]")]
        public async Task AStoredElementTakingTheValuesPlaceIsAWarningAsync(string fallback) =>
            Assert.Equal(1, await ReplaceWarningsAsync(fallback).ConfigureAwait(true));

        [Theory]
        [InlineData("Compute(i)")]
        [InlineData("(memo[i] = Compute(i))")]
        public async Task AValueComputedForTheMissIsNotAsync(string fallback) =>
            Assert.Equal(0, await ReplaceWarningsAsync(fallback).ConfigureAwait(true));
    }
}
