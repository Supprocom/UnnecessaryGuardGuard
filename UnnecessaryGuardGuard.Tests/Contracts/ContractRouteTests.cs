using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>
    /// A contract is checked against the member a call or a write names. It is a fact behind another member only where that
    /// member asks at least as much.
    /// </summary>
    public sealed class ContractRouteTests
    {
        private const string Taken = "int Take([InRange(0, 10)] int v) { if (v > 10) { throw new ArgumentOutOfRangeException(nameof(v)); } return v; }";

        // Where the other member asks less, a call of it with 99 is checked by nothing but the throw.
        [Theory]
        [InlineData("internal interface I { int Take(int v); }\ninternal class B : I { public " + Taken + " }\npublic int Run(int v) => ((I)new B()).Take(99);", false)]
        [InlineData("internal interface I { int Take([InRange(0, 20)] int v); }\ninternal class B : I { public " + Taken + " }\npublic int Run(int v) => ((I)new B()).Take(19);", false)]
        [InlineData("internal interface I { int Take([InRange(0, 10)] int v); }\ninternal class B : I { public " + Taken + " }\npublic int Run(int v) => ((I)new B()).Take(9);", true)]
        [InlineData("internal interface I { int Take(int v); }\ninternal class B { public " + Taken + " }\ninternal sealed class D : B, I { }\npublic int Run(int v) => ((I)new D()).Take(99);", false)]
        [InlineData("internal class A { public virtual int Take([InRange(0, 20)] int v) => v; }\ninternal class B : A { public override " + Taken + " }\npublic int Run(int v) => ((A)new B()).Take(19);", false)]
        [InlineData("internal class A { public virtual int Take([InRange(0, 10)] int v) => v; }\ninternal class B : A { public override " + Taken + " }\npublic int Run(int v) => ((A)new B()).Take(9);", true)]
        [InlineData("internal class B { public " + Taken + " }\npublic int Run(int v) { Func<int, int> take = new B().Take; return take(99); }", false)]
        public async Task AParametersRangeIsAFactOnlyWhereEveryWayInAsksItAsync(string members, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Wrap(members)).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1001"));
        }

        // The write through the ref local is checked by nothing, and it is what makes the reader's test matter.
        [Fact]
        public async Task AnImplementationThatHandsOutAReferenceGivesReadersNoRangeAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Wrap(
                "internal interface I { [InRange(0, 10)] ref int P { get; } }\n"
                + "internal class B : I { private int _p; public ref int P => ref _p; }\n"
                + "internal void Set(B b) { ref int r = ref b.P; r = 99; }\n"
                + "internal int Run(I i) { if (i.P > 10) { throw new InvalidOperationException(); } return i.P; }")).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001");
        }
    }
}
