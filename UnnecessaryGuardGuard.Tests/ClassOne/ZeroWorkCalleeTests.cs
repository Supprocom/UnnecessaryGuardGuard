using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// A callee that does no work for the arguments passed stays silent when it makes a delegate it never gets to call. Each twin
    /// breaks that by one detail: the delegate is handed to a library method that calls it, or the bound lets the loop run.
    /// </summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class ZeroWorkCalleeTests
    {
        private static string Method(string guard, string extra) =>
            $$"""
            private int _seen;
            public int[] M(System.Collections.Generic.IReadOnlyList<int> items)
            {
                if ({{guard}}) return [];
                var pairs = 0;
                for (var i = 0; i < items.Count; i++)
                    for (var j = i + 1; j < items.Count; j++) pairs++;
                var result = new int[pairs];
                Order(result);
                return result;
            }
            private void Order(int[] values)
            {
                System.Comparison<int> compare = (a, b) => { _seen++; return a - b; };
                {{extra}}
                for (var i = 1; i < values.Length; i++) _seen += compare(values[i - 1], values[i]);
            }
            """;

        [Fact]
        public Task ACalleeThatOnlyMakesADelegateIsSilentAsync() => VerifyAsync(Method("{|UGG1002:items.Count <= 1|}", string.Empty));

        [Theory]
        [InlineData("items.Count <= 1", "System.Array.ForEach(new int[1], x => _seen++);")]
        [InlineData("items.Count <= 1", "_seen += new System.Lazy<int>(() => _seen++).Value;")]
        [InlineData("items.Count <= 2", "")]
        public async Task ACalleeThatDoesWorkKeepsTheGuardAsync(string guard, string extra)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method(guard, extra))).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }
    }
}
