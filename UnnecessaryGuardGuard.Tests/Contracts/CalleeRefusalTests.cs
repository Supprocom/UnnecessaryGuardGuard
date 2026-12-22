using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    /// <summary>
    /// UGG6001 is not reported at a call whose callee still refuses that contract's violation itself. A refusal counts when it is live:
    /// one the contract rules out (<c>v &lt; 0</c> under <c>InRange(0, 10)</c>) is UGG1001 in the callee and defends nothing.
    /// </summary>
    public sealed class CalleeRefusalTests
    {
        [Fact]
        public Task ACalleeThatRefusesEveryViolationWithLiveChecksIsNotReportedAsync() => VerifyAsync("""
            static void FloatRange([InRange(0, 1)] float v) { if (!(v > 0 && v < 1)) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void FloatRangeSeparately([InRange(0, 1)] double v)
            {
                if (!(v > 0)) throw new ArgumentOutOfRangeException(nameof(v));
                if (!(v < 1)) throw new ArgumentOutOfRangeException(nameof(v));
            }
            static void IntRange([InRange(0, 10)] int v) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void IntRangeInclusive([InRange(0, 10)] int v) { if (v <= 0 || v >= 10) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void IntRangeElse([InRange(0, 10)] int v) { if (v >= {|UGG7001:1|} && v <= {|UGG7001:9|}) { Console.WriteLine(v); } else { throw new ArgumentOutOfRangeException(nameof(v)); } }
            static void Helpers([InRange(0, 10)] int v)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(v);
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(v, 10);
            }
            static void Text([NotEmpty] string s) { if (string.IsNullOrWhiteSpace(s)) throw new ArgumentException("s"); }
            static void TextHelper([NotEmpty] string s) { ArgumentException.ThrowIfNullOrWhiteSpace(s); }
            static void Items([NotEmpty] int[] a) { if (a.Length < {|UGG7001:2|}) throw new ArgumentException("a"); }

            public void A(float x, double y, int k, string t, int[] items)
            {
                FloatRange(x);
                FloatRangeSeparately(y);
                IntRange(k);
                IntRangeInclusive(k);
                IntRangeElse(k);
                Helpers(k);
                Text(t);
                TextHelper(t);
                Items(items);
            }
            """);

        // CalleeRefusal. Reported at the call: the deconstruction changes the parameter before the check, so the check refuses another value.
        [Fact]
        public async Task ADeconstructionIntoTheParameterEndsItsRefusalAsync() =>
            Assert.True(await ReportsTheCallAsync("(v, w) = (w, v);").ConfigureAwait(true));

        // Not reported: the same deconstruction writes a local, so the check still refuses what the caller passed.
        [Fact]
        public async Task ADeconstructionIntoALocalKeepsTheRefusalAsync() =>
            Assert.False(await ReportsTheCallAsync("int u; (u, w) = (w, v); Console.WriteLine(u);").ConfigureAwait(true));

        private static async Task<bool> ReportsTheCallAsync(string write)
        {
            var source = Wrap("static void Take([InRange(0, 10)] int v, int w) { " + write
                + " if (v <= 0 || v >= 10) throw new ArgumentOutOfRangeException(nameof(v)); Console.WriteLine(w); }\npublic void A(int k) => Take(k, k);");
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return diagnostics.Any(d => d.Id is "UGG6001");
        }

        [Fact]
        public Task ACheckTheContractRulesOutDoesNotDefendTheCallAsync() => VerifyAsync("""
            static void Exact([InRange(0, 10)] int v) { if ({|UGG1001:v < 0|} || {|UGG1001:v > 10|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void Finite([Finite] float v) { if ({|UGG1001:!float.IsFinite(v)|}) throw new ArgumentException("v"); }
            static void Text([NotEmpty] string s) { if (string.IsNullOrEmpty(s)) throw new ArgumentException("s"); }

            public void A(float x, int k, string t)
            {
                {|UGG1001:Exact({|UGG6001:k|})|};
                {|UGG1001:Finite({|UGG6001:x|})|};
                Text({|UGG6001:t|});
            }
            """);

        [Fact]
        public Task ACalleeThatRefusesOnlyPartOfTheContractIsStillReportedAsync() => VerifyAsync("""
            static void LowerOnly([InRange(0, 10)] int v) { if (v < {|UGG7001:1|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void UpperOnly([InRange(0, 10)] int v) { if (v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void NaNMissed([InRange(0, 10)] float v) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void Narrower([InRange(0, 10)] int v) { if ({|UGG1001:v < -5|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            static void RangeButNotEmpty([InRange(0, 10)] [NotEmpty] int[] a) { if (a.Length < {|UGG7001:2|}) throw new ArgumentException("a"); }

            public void A(float x, int k, int[] items)
            {
                LowerOnly({|UGG6001:k|});
                UpperOnly({|UGG6001:k|});
                NaNMissed({|UGG6001:x|});
                Narrower({|UGG6001:k|});
                RangeButNotEmpty({|UGG6001:items|});
            }
            """);

        [Fact]
        public Task ACheckThatDoesNotThrowOrIsNotAtTheTopOrComesAfterAChangeDoesNotRefuseAsync() => VerifyAsync("""
            static void Returns([InRange(0, 10)] int v) { {|UGG3105:if (v < {|UGG7001:1|} || v > {|UGG7001:9|})|} return; }
            static void Nested([InRange(0, 10)] int v, bool flag) { if (flag) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); } }
            static void Changed([InRange(0, 10)] int v, int w)
            {
                v += w;
                if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v));
            }
            static void OtherParameter([InRange(0, 10)] int v, int w) { if (w < {|UGG7001:1|} || w > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(w)); }
            static void Late([InRange(0, 10)] int v)
            {
                Change(ref v);
                if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v));
            }
            static void Change(ref int value) { }

            public void A(int k, bool flag)
            {
                Returns({|UGG6001:k|});
                Nested({|UGG6001:k|}, flag);
                Changed({|UGG6001:k|}, k);
                OtherParameter({|UGG6001:k|}, k);
                Late({|UGG6001:k|});
            }
            """);

        [Fact]
        public Task ACalleeThatCanBeReplacedDoesNotRefuseAsync() => VerifyAsync("""
            public interface IGate { void Take([InRange(0, 10)] int v); }
            public abstract class Base
            {
                public abstract void Take([InRange(0, 10)] int v);
                public virtual void Open([InRange(0, 10)] int v) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            }
            public sealed class Impl : Base
            {
                public override void Take([InRange(0, 10)] int v) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            }

            public void A(IGate gate, Base b, Impl impl, int k)
            {
                gate.Take({|UGG6001:k|});
                b.Take({|UGG6001:k|});
                b.Open({|UGG6001:k|});
                impl.Take(k);
            }
            """);

        [Fact]
        public Task AConstructorThatRefusesIsNotReportedAsync() => VerifyAsync("""
            sealed class Gate
            {
                public Gate([InRange(0, 10)] int v) { if (v < {|UGG7001:1|} || v > {|UGG7001:9|}) throw new ArgumentOutOfRangeException(nameof(v)); }
            }

            sealed class Open
            {
                public Open([InRange(0, 10)] int v) { }
            }

            public void A(int k)
            {
                var gate = new Gate(k);
                var open = new Open({|UGG6001:k|});
            }
            """);
    }
}
