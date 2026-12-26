using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>The rounds that join what a class writes into its private field have no count: they end by widening.</summary>
    public sealed class GrowingFieldTests
    {
        // Each write gives more than the field held, in every round: a count, a float and a string's length.
        [Theory]
        [InlineData("int", "0", "_f + 1", "_f < 0")]
        [InlineData("int", "0", "_f - 1", "_f > 0")]
        [InlineData("float", "0f", "_f * 2f + 1f", "_f < 0f")]
        [InlineData("string", "\"\"", "_f + \"a\"", "_f.Length == 100")]
        public async Task TheRoundsEndOnAFieldThatGrowsInEveryOneOfThemAsync(string type, string start, string next, string check)
        {
            var members = $"private {type} _f = {start};\n"
                + $"public void Grow() {{ _f = {next}; }}\n"
                + $"public void Read() {{ Grow(); if ({check}) throw new System.InvalidOperationException(); }}\n";
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(members));

            var found = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);

            Assert.DoesNotContain(found, d => string.Equals(d.Id, "AD0001", System.StringComparison.Ordinal));
        }
    }
}
