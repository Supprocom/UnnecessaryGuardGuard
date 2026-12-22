using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Counters of which exactly one grows on every way through a counted loop add up to its trip count, so a guard on one of them
    /// being empty is covered by code below that then gives the guard's value. Each twin breaks the fact by one detail.
    /// </summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class CounterPartitionTests
    {
        private static string Method(string guard, string beforeGrow, string other, string after) =>
            $$"""
            public float M(System.Collections.Generic.IReadOnlyList<float> items)
            {
                if (items.Count == 0) return 0f;
                var zeros = 0;
                var rest = new System.Collections.Generic.List<float>(items.Count);
                for (var i = 0; i < items.Count; i++)
                {
                    {{beforeGrow}}
                    if (items[i] == 0f) { zeros++; {{other}} continue; }
                    rest.Add(items[i]);
                }
                {{after}}
                if ({{guard}}) return 1f;
                var most = 0;
                for (var j = 0; j < rest.Count; j++) most++;
                return (float)(zeros + rest.Count - most) / items.Count;
            }
            private readonly System.Collections.Generic.List<float> _source = new();
            private int Touched { get { _source.Add(0f); return _source.Count; } }
            private static void Grow(System.Collections.Generic.List<float> list) => list.Add(0f);
            """;

        // The early return on an empty list is reported too, as a narrowing of its own; this asks only for the guard below the loop.
        [Fact]
        public async Task AGuardOnTheEmptyPartOfAPartitionIsReportedAsync()
        {
            string source = Wrap(Method("rest.Count == 0", string.Empty, string.Empty, string.Empty));
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => d.Id is "UGG1002");
            var span = found.Location.SourceSpan;
            Assert.Equal("rest.Count == 0", source.Substring(span.Start, span.Length));
        }

        // Without the early return the count can be zero, and 0f / 0 is NaN, not 1.
        [Fact]
        public async Task ACountThatCanBeZeroKeepsTheGuardAsync()
        {
            string method = Method("rest.Count == 0", string.Empty, string.Empty, string.Empty)
                .Replace("if (items.Count == 0) return 0f;", string.Empty, System.StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(method)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }

        [Theory]
        [InlineData("if (items[i] < 0f) continue;", "", "")]
        [InlineData("if (items[i] < 0f) break;", "", "")]
        [InlineData("var touched = Touched;", "", "")]
        [InlineData("", "rest.Add(1f);", "")]
        [InlineData("", "", "rest.Add(1f);")]
        [InlineData("", "", "rest.Clear();")]
        [InlineData("", "", "Grow(rest);")]
        [InlineData("", "", "Grow(_source);")]
        [InlineData("var same = (System.Collections.Generic.List<float>)items; same.Add(1f);", "", "")]
        [InlineData("", "", "var same = (System.Collections.Generic.List<float>)items; same.Add(1f);")]
        [InlineData("", "", "zeros++;")]
        public async Task ABrokenPartitionKeepsTheGuardAsync(string beforeGrow, string other, string after)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method("rest.Count == 0", beforeGrow, other, after))).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }
    }
}
