using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>
    /// A range is a fact only where nothing can put a value outside it, and a contract that is provably kept is not reported.
    /// </summary>
    public sealed class ContractBypassTests
    {
        private static async Task<bool> FoundAsync(string members, string id)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Wrap(members)).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id == id);
        }

        // What is written through the reference is checked by nothing, and the reader's test is what stops it.
        [Theory]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }", true)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal void Set(K k) { int.TryParse(\"99\", out k.F); }", false)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal static void Put(ref int v) { v = 99; }\ninternal void Set(K k) { Put(ref k.F); }", false)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal void Set(K k) { ref int r = ref k.F; r = 99; }", false)]
        public async Task AFieldThatIsHandedOutByReferenceGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));
    }
}
