using System;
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
            return diagnostics.Any(d => string.Equals(d.Id, id, StringComparison.Ordinal));
        }

        // What is written through the reference is checked by nothing, and the reader's test is what stops it.
        [Theory]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }", true)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal void Set(K k) { int.TryParse(\"99\", out k.F); }", false)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal static void Put(ref int v) { v = 99; }\ninternal void Set(K k) { Put(ref k.F); }", false)]
        [InlineData("internal sealed class K { [InRange(0, 10)] internal int F; }\ninternal int Run(K k) { if (k.F > 10) { throw new InvalidOperationException(); } return k.F; }\ninternal void Set(K k) { ref int r = ref k.F; r = 99; }", false)]
        public async Task AFieldThatIsHandedOutByReferenceGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // The write through the interface is checked against what the interface asks.
        [Theory]
        [InlineData("internal interface I { int P { get; set; } }\ninternal sealed class K : I { [InRange(0, 10)] public int P { get; set; } }\ninternal void Set(K k) { ((I)k).P = 99; }\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", false)]
        [InlineData("internal interface I { [InRange(0, 20)] int P { get; set; } }\ninternal sealed class K : I { [InRange(0, 10)] public int P { get; set; } }\ninternal void Set(K k) { ((I)k).P = 19; }\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", false)]
        [InlineData("internal interface I { [InRange(0, 10)] int P { get; set; } }\ninternal sealed class K : I { [InRange(0, 10)] public int P { get; set; } }\ninternal void Set(K k) { ((I)k).P = 9; }\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", true)]
        [InlineData("internal class B { public virtual int P { get; set; } }\ninternal sealed class K : B { [InRange(0, 10)] public override int P { get; set; } }\ninternal void Set(K k) { ((B)k).P = 99; }\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", false)]
        public async Task AWriteThroughASlotThatAsksLessTakesTheRangeAwayAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // Neither write of 99 is checked against anything.
        [Theory]
        [InlineData("internal sealed class K { private int _p; [InRange(0, 10)] internal ref int P => ref _p; }\ninternal void Set(K k) { ref int r = ref k.P; r = 99; }\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", false)]
        [InlineData("internal sealed class K { private int _p; [return: InRange(0, 10)] internal ref int Get() => ref _p; }\ninternal void Set(K k) { k.Get() = 99; }\ninternal int Run(K k) { if (k.Get() > 10) { throw new InvalidOperationException(); } return k.Get(); }", false)]
        [InlineData("internal sealed class K { private int _p; [InRange(0, 10)] internal int this[int i] { get => _p; set => _p = value; } }\ninternal void Set(K k) { k[0] = 99; }\ninternal int Run(K k) { if (k[0] > 10) { throw new InvalidOperationException(); } return k[0]; }", false)]
        public async Task AReferenceOrAnIndexerThatIsWrittenWithoutACheckGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // The call with 99 is checked by nothing but the throw; a method's call is checked.
        [Theory]
        [InlineData("internal sealed class K { internal int Take([InRange(0, 10)] int v) { if (v > 10) { throw new InvalidOperationException(); } return v; } }\ninternal int Run(K k) => k.Take(9);", true)]
        [InlineData("internal sealed class K { internal int this[[InRange(0, 10)] int v] { get { if (v > 10) { throw new InvalidOperationException(); } return v; } } }\ninternal int Run(K k) => k[99];", false)]
        [InlineData("internal sealed class K { public static int operator +(K k, [InRange(0, 10)] int v) { if (v > 10) { throw new InvalidOperationException(); } return v; } }\ninternal int Run(K k) => k + 99;", false)]
        [InlineData("internal sealed class K { public static explicit operator K([InRange(0, 10)] int v) { if (v > 10) { throw new InvalidOperationException(); } return new K(); } }\ninternal K Run() => (K)99;", false)]
        public async Task AParameterWhoseCallIsNotCheckedGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // A contract on the property alone leaves the creation with 99 unchecked.
        [Theory]
        [InlineData("internal sealed record K([property: InRange(0, 10)] int P);\ninternal K Make() => new K(99);\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", false)]
        [InlineData("internal sealed record K([InRange(0, 10)][property: InRange(0, 10)] int P);\ninternal K Make() => new K(9);\ninternal int Run(K k) { if (k.P > 10) { throw new InvalidOperationException(); } return k.P; }", true)]
        public async Task APositionalMemberHoldsWhatItsParameterIsAskedForAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // The earlier initializer reads P while it is still 0.
        [Theory]
        [InlineData("internal static class K { internal static readonly int Early = Peek(); [InRange(1, 5)] internal static int P = 2; private static int Peek() { if (P < 1) { throw new InvalidOperationException(); } return P; } }", false)]
        [InlineData("internal static class K { [InRange(1, 5)] internal static int P = 2; internal static readonly int Late = Peek(); private static int Peek() { if (P < 1) { throw new InvalidOperationException(); } return P; } }", true)]
        public async Task AStaticMemberReadByAnEarlierInitializerGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // D says it has set what it has not, so P is 0 there.
        [Theory]
        [InlineData("internal class K { [InRange(1, 5)] internal required int P { get; set; } }\ninternal static K Make() => new K { P = 2 };\ninternal int Run(K k) { if (k.P < 1) { throw new InvalidOperationException(); } return k.P; }", true)]
        [InlineData("internal class K { [InRange(1, 5)] internal required int P { get; set; } }\ninternal static K Make() => new K { P = 2 };\ninternal sealed class D : K { [System.Diagnostics.CodeAnalysis.SetsRequiredMembers] internal D() { } }\ninternal static K Bare() => new D();\ninternal int Run(K k) { if (k.P < 1) { throw new InvalidOperationException(); } return k.P; }", false)]
        public async Task ARequiredMemberThatADerivedConstructorSkipsGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // Q's setter reads P before the initializer has set it.
        [Theory]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } internal int Q { get => 0; set { if (P < 1) { throw new InvalidOperationException(); } } } }\ninternal static K Make() => new K { P = 2, Q = 1 };\ninternal int Run(K k) { if (k.P < 1) { throw new InvalidOperationException(); } return k.P; }", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } internal int Q { get => 0; set { if (P < 1) { throw new InvalidOperationException(); } } } }\ninternal static K Make() => new K { Q = 1, P = 2 };\ninternal int Run(K k) { if (k.P < 1) { throw new InvalidOperationException(); } return k.P; }", false)]
        public async Task AnInitializerThatRunsASetterAheadOfTheMemberGivesNoRangeAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG1001").ConfigureAwait(true));

        // What arrives in the setter was checked where P was written, until the setter changes it.
        [Theory]
        [InlineData("[InRange(0, 10)] internal int P { get => field; set => field = value; } internal void Set() { P = 9; }", false)]
        [InlineData("[InRange(0, 10)] internal int Q { get; set; } [InRange(0, 10)] internal int P { get => Q; set => Q = value; }", false)]
        [InlineData("[InRange(0, 10)] internal int P { get => field; set { value += 90; field = value; } }", true)]
        [InlineData("private int _p; [InRange(0, 10)] internal int P { get => _p; set { value++; _p = value; } }", true)]
        public async Task ASettersValueIsAsCheckedAsThePropertysWritesAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG6002").ConfigureAwait(true));

        // Each creation is checked against the parameter's contract.
        [Theory]
        [InlineData("internal sealed class K([InRange(0, 10)] int v) { private int _p = v; [InRange(0, 10)] internal int P => _p; }\ninternal K Make() => new K(9);", false)]
        [InlineData("internal sealed class K(int v) { private int _p = v; [InRange(0, 10)] internal int P => _p; }\ninternal K Make() => new K(9);", true)]
        public async Task AFieldStartedFromACheckedParameterKeepsTheContractAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG6002").ConfigureAwait(true));

        // A collection is filled through Add, whose parameter is checked as at any call.
        [Theory]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal L Make() => new L { 99 };", true)]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal L Make() => new L { 9 };", false)]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal L Make() => [99];", true)]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal L Make() => [9];", false)]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal L Make(int[] all) => [.. all];", true)]
        [InlineData("internal sealed class L : System.Collections.IEnumerable { public void Add([InRange(0, 10)] int v) { } public System.Collections.IEnumerator GetEnumerator() => null!; }\ninternal static void Take(params L all) { }\ninternal void Run() => Take(99);", true)]
        public async Task AnElementPutIntoACollectionIsCheckedAgainstAddAsync(string members, bool reported) =>
            Assert.Equal(reported, await FoundAsync(members, "UGG6001").ConfigureAwait(true));
    }
}
