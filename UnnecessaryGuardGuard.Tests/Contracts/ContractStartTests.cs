using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>
    /// A contract on a member is a fact for its readers only where every value the member can hold meets it: what a getter
    /// returns, what the member starts with, and what every writer gives it.
    /// </summary>
    public sealed class ContractStartTests
    {
        private static async Task<bool> UnprovenAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Wrap(members)).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id is "UGG6002");
        }

        // P returns what Set put into _p, and Set(99) is the call that makes a reader's test matter: the getter is unproven.
        // Where only the checked setter writes _p, or only constants in the range, it is proven.
        [Theory]
        [InlineData("private int _p; [InRange(0, 10)] internal int P => _p; internal void Set(int v) { _p = v; }", true)]
        [InlineData("private int _p; [InRange(0, 10)] internal int P { get => _p; set => _p = value; } internal void Set() { P = 9; }", false)]
        [InlineData("private int _p; [InRange(0, 10)] internal int P { get => _p; set => _p = value + 90; }", true)]
        [InlineData("private int _p; [InRange(0, 10)] internal int P { get => _p; set => _p = value; } internal void Set(int v) { _p = v; }", true)]
        [InlineData("private int _p; [InRange(1, 10)] internal int P { get => _p; set => _p = value; }", true)]
        [InlineData("private int _p = 1; [InRange(1, 10)] internal int P { get => _p; set => _p = value; }", false)]
        [InlineData("private int _p; [InRange(0, 10)] internal int P { get => _p; set => _p = value; } [return: InRange(0, 10)] internal int Get() => _p;", false)]
        [InlineData("private int _p; internal int P { get => _p; set => _p = value; } [return: InRange(0, 10)] internal int Get() => _p;", true)]
        public async Task AGetterMeetsTheContractOnlyWhereEveryWriteOfItsFieldDoesAsync(string members, bool unproven) =>
            Assert.Equal(unproven, await UnprovenAsync(members).ConfigureAwait(true));

        // A read before any write sees 0, which makes a reader's test for it matter.
        [Theory]
        [InlineData("[InRange(1, 5)] internal int P { get; set; }", true)]
        [InlineData("[InRange(0, 5)] internal int P { get; set; }", false)]
        [InlineData("[InRange(1, 5)] internal int P { get; set; } = 1;", false)]
        [InlineData("[InRange(1, 5)] internal int _p;", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P; internal K() { P = 2; } }", false)]
        [InlineData("internal sealed class K { [NotEmpty] internal int[] Items; internal K(double d) { if (double.IsNaN(d)) { throw new ArgumentException(); } Items = new int[2]; } }", false)]
        [InlineData("internal static void Use(int v) { } internal sealed class K { [InRange(1, 5)] internal int P; internal K() { Use(P); P = 2; } }", true)]
        public async Task TheValueAMemberStartsWithMeetsItsContractAsync(string members, bool unproven) =>
            Assert.Equal(unproven, await UnprovenAsync(members).ConfigureAwait(true));

        // Code outside a library writes P as it likes, so the test of it stays; inside an internal class only checked writes reach it.
        [Theory]
        [InlineData("public", false)]
        [InlineData("internal", true)]
        public async Task APublicMemberOfALibraryGivesNoRangeAsync(string access, bool reported)
        {
            var options = new HarnessOptions { IsPackable = true };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(
                access + " sealed class K { [InRange(0, 10)] public int P { get; set; } }\n"
                + "internal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }")).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1001"));
        }
    }
}
