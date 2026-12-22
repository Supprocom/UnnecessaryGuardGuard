using System.Linq;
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

        // Silent guard kept: a library method takes the delegate as `object`, so it may call it.
        [Fact]
        public async Task ADelegateHandedAsAnObjectKeepsTheGuardAsync() =>
            Assert.DoesNotContain(await IdsAsync("System.GC.KeepAlive(compare);").ConfigureAwait(true), id => id is "UGG1002");

        // Reported: the same call is handed the array, which holds no code to run.
        [Fact]
        public async Task AnArrayHandedAsAnObjectLeavesTheCalleeSilentAsync() =>
            Assert.Contains(await IdsAsync("System.GC.KeepAlive(values);").ConfigureAwait(true), id => id is "UGG1002");

        // Silent guard kept: an object of an own class is handed as `object`, and it holds a delegate the library may call.
        [Fact]
        public async Task AnOwnObjectHoldingADelegateKeepsTheGuardAsync() =>
            Assert.DoesNotContain(
                await IdsAsync("System.GC.KeepAlive(_holder);", " private sealed class Holder { public System.Action? Run; } private readonly Holder _holder = new Holder();").ConfigureAwait(true),
                id => id is "UGG1002");

        private static async Task<string[]> IdsAsync(string extra, string members = "")
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method("items.Count <= 1", extra) + members)).ConfigureAwait(false);
            return diagnostics.Select(d => d.Id).ToArray();
        }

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
