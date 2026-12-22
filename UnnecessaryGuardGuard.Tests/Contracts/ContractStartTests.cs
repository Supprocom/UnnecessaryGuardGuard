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
        // Where something can read K.P before it holds a value in the range, the range is no fact: nothing is reported, and the
        // reader's test stays. Beside each row that keeps the fact stands the smallest change that takes it away.
        [Theory]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } = 1; }", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } }", false)]
        [InlineData("internal struct K { [InRange(1, 5)] internal int P; internal K(int unused) { P = 2; } }", false)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } internal K(bool low) { if (low) { P = 1; } else { P = 5; } } }", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } internal K(bool low) { if (low) { P = 1; } } }", false)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P; internal K() : this(2) { } internal K(int v) { switch (v) { case 1: P = 1; break; default: try { P = 2; } finally { } break; } } }", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P; internal K() : this(2) { } internal K(int v) { switch (v) { case 1: P = 1; break; default: break; } } }", false)]
        [InlineData("internal static void Use(int v) { } internal sealed class K { [InRange(1, 5)] internal int P; internal K() { P = 2; Use(P); } }", true)]
        [InlineData("internal static void Use(int v) { } internal sealed class K { [InRange(1, 5)] internal int P; internal K() { Use(P); P = 2; } }", false)]
        [InlineData("internal class B { internal B() { Touch(); } internal virtual void Touch() { } } internal sealed class K : B { [InRange(1, 5)] internal int P; internal K() { P = 2; } internal override void Touch() { } public override string ToString() => \"K\"; }", true)]
        [InlineData("internal class B { internal B() { Touch(); } internal virtual void Touch() { } } internal sealed class K : B { [InRange(1, 5)] internal int P; internal int Seen; internal K() { P = 2; } internal override void Touch() { Seen = P; } }", false)]
        [InlineData("internal class B { internal B() { } } internal sealed class K : B { [InRange(1, 5)] internal int P; internal K() { P = 2; } public override string ToString() => P.ToString(); }", true)]
        [InlineData("internal class B { internal B() { _ = ToString(); } } internal sealed class K : B { [InRange(1, 5)] internal int P; internal K() { P = 2; } public override string ToString() => P.ToString(); }", false)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } } internal static K Make() => new K { P = 2 };", true)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } } internal static K Make() => new K { P = 2 }; internal static K Bare() => new K();", false)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal int P { get; set; } } internal static K Make() => new K { P = 2 }; internal static T Any<T>() where T : new() => new T(); internal static K Bare() => Any<K>();", false)]
        [InlineData("internal sealed class K { [InRange(1, 5)] internal required int P { get; set; } } internal static K Make() => new K { P = 2 };", true)]
        [InlineData("internal sealed class K { private int _p = 2; [InRange(1, 5)] internal int P => _p; internal void Set(int v) { if (v < 1 || v > 5) { throw new ArgumentException(); } _p = v; } }", false)]
        public async Task TheRangeIsAFactOnlyWhereTheValueAMemberStartsWithIsInItAsync(string members, bool trusted)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Wrap(
                members + "\ninternal int Run(K k) { if (k.P < 1) { throw new InvalidOperationException(); } return k.P; }")).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG6002");
            Assert.Equal(trusted, diagnostics.Any(d => d.Id is "UGG1001"));
        }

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
