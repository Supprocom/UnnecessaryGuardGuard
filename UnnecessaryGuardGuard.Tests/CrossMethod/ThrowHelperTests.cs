using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    public sealed class ThrowHelperTests
    {
        [Fact]
        public Task CallOfAThrowHelperIsAGuardAtTheCallAsync() => VerifyAsync(
            """
            static void NotNegative(int x)
            {
                {|UGG3101:if (x < 0)|} throw new ArgumentOutOfRangeException(nameof(x));
            }

            public void M(int v)
            {
                {|UGG3101:NotNegative(v)|};
            }
            """);

        [Fact]
        public Task BooleanHelperIsAGuardAtTheCallAsync() => VerifyAsync(
            """
            static void Check(bool ok)
            {
                if (!ok) throw new InvalidOperationException();
            }

            public void M(int v)
            {
                {|UGG3101:Check(v > 0)|};
            }
            """);

        [Fact]
        public Task HelperWithOtherWorkIsNotAGuardAsync() => VerifyAsync(
            """
            static int _count;

            static void Check(bool ok)
            {
                _count++;
                if (!ok) throw new InvalidOperationException();
            }

            public void M(int v)
            {
                Check(v > 0);
            }
            """);

        [Fact]
        public Task HelperThatDoesNotReadItsParametersIsNotAGuardAsync() => VerifyAsync(
            """
            static bool _closed;

            static void EnsureOpen(int unused)
            {
                if (_closed) throw new InvalidOperationException();
            }

            public void M(int v)
            {
                EnsureOpen(v);
            }
            """);

        [Fact]
        public void SummaryHoldsTheConditionsAndTheExceptionType()
        {
            var probe = CrossProbe.Create("static void NotNegative(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); if (x > 100) throw new ArgumentOutOfRangeException(nameof(x)); }");
            var summary = probe.Facts.ThrowHelperOf(probe.Method("NotNegative"));
            Assert.NotNull(summary);
            Assert.Equal(2, summary.Conditions.Length);
            Assert.Equal("System.ArgumentOutOfRangeException", summary.ExceptionType?.ToDisplayString());
        }

        [Fact]
        public void MethodWithAnElseOrAReturnValueIsNoHelper()
        {
            var probe = CrossProbe.Create("static int A(int x) { if (x < 0) throw new ArgumentException(); return 1; } static void B(int x) { if (x < 0) throw new ArgumentException(); else x++; }");
            Assert.Null(probe.Facts.ThrowHelperOf(probe.Method("A")));
            Assert.Null(probe.Facts.ThrowHelperOf(probe.Method("B")));
        }

        [Fact]
        public void ConditionIsUsedWithTheArgumentsSubstitutedKnownSafeCall()
        {
            var probe = CrossProbe.Create("static void NotNegative(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); } static void M() { int n = 5; NotNegative(n); }");
            var (facts, state, call) = probe.Calls("M", "NotNegative", 0);
            var summary = probe.Facts.ThrowHelperOf(probe.Method("NotNegative"));
            Assert.NotNull(summary);
            Assert.False(summary.CanFire(facts, state, call));
        }

        [Fact]
        public void ConditionIsUsedWithTheArgumentsSubstitutedUnknownCall()
        {
            var probe = CrossProbe.Create("static void NotNegative(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); } static void M(int y) { NotNegative(y); }");
            var (facts, state, call) = probe.Calls("M", "NotNegative", 0);
            var summary = probe.Facts.ThrowHelperOf(probe.Method("NotNegative"));
            Assert.NotNull(summary);
            Assert.True(summary.CanFire(facts, state, call));
        }

        [Fact]
        public void ConditionIsUsedWithADominatingTest()
        {
            var probe = CrossProbe.Create("static void NotNegative(int x) { if (x < 0) throw new ArgumentOutOfRangeException(nameof(x)); } static void M(int y) { if (y < 0) return; NotNegative(y); NotNegative(y - 1); }");
            var summary = probe.Facts.ThrowHelperOf(probe.Method("NotNegative"));
            Assert.NotNull(summary);
            var (facts, state, call) = probe.Calls("M", "NotNegative", 0);
            Assert.False(summary.CanFire(facts, state, call));
            var (facts2, state2, call2) = probe.Calls("M", "NotNegative", 1);
            Assert.True(summary.CanFire(facts2, state2, call2));
        }

        [Fact]
        public void BooleanHelperUsesTheFactOfItsArgumentExpression()
        {
            var probe = CrossProbe.Create("static void Require(bool ok) { if (!ok) throw new InvalidOperationException(); } static void M(int y) { if (y <= 0) return; Require(y > 0); Require(y > 5); }");
            var summary = probe.Facts.ThrowHelperOf(probe.Method("Require"));
            Assert.NotNull(summary);
            var (facts, state, call) = probe.Calls("M", "Require", 0);
            Assert.False(summary.CanFire(facts, state, call));
            var (facts2, state2, call2) = probe.Calls("M", "Require", 1);
            Assert.True(summary.CanFire(facts2, state2, call2));
        }
    }
}
