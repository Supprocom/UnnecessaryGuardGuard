using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A throw of UnreachableException or SwitchExpressionException asserts that the branch can't run: it is no guard (spec 2.1, 2.2).</summary>
    public sealed class AssertionTests
    {
        [Fact]
        public Task AnIfThatThrowsUnreachableIsNoGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null) throw new System.Diagnostics.UnreachableException();
                Use();
            }
            """);

        [Fact]
        public Task AnIfThatThrowsSwitchExpressionExceptionIsNoGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null) throw new System.Runtime.CompilerServices.SwitchExpressionException(s);
                Use();
            }
            """);

        [Fact]
        public Task AnElseThatThrowsUnreachableIsNoGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s != null)
                {
                    Use();
                }
                else
                {
                    throw new System.Diagnostics.UnreachableException();
                }
            }
            """);

        [Fact]
        public Task ACoalesceThatThrowsUnreachableIsNoGuardAsync() => VerifyAsync("""
            public string M(string? s) => s ?? throw new System.Diagnostics.UnreachableException();
            """);

        [Fact]
        public Task AConditionalThatThrowsUnreachableIsNoGuardAsync() => VerifyAsync("""
            public string M(string? s) => s == null ? throw new System.Diagnostics.UnreachableException() : s;
            """);

        [Fact]
        public Task ClassOneDoesNotReportAnUnreachableIfOnANonNullValueAsync() => VerifyAsync("""
            public void M()
            {
                var o = new Row();
                if (o is null) throw new System.Diagnostics.UnreachableException();
            }
            """);

        [Fact]
        public Task ClassOneDoesNotReportAnUnreachableCoalesceOnANonNullParameterAsync() => VerifyAsync("""
            public string M(string p)
            {
                return p ?? throw new System.Diagnostics.UnreachableException();
            }
            """);

        [Fact]
        public Task AnotherExceptionIsStillAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3101:if (s == null)|} throw new InvalidOperationException();
                Use();
            }
            """);

        [Fact]
        public Task ClassOneReadsTheFireConditionOfAGuardOnTheStatementAfterTheIfAsync() => VerifyAsync("""
            public string? M(string p)
            {
                {|UGG3102:if ({|UGG1001:p is not null|})|} return p;
                return null;
            }
            """);

        [Fact]
        public Task AGuardOnTheStatementAfterTheIfOfAMaybeNullValueIsNotReportedByClassOneAsync() => VerifyAsync("""
            public string? M(string? p)
            {
                {|UGG3102:if (p is not null)|} return p;
                return null;
            }
            """);
    }
}
