using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class CatchTests
    {
        [Fact]
        public Task CatchThatCompletesNormallyIsASwallowAsync() => VerifyAsync("""
            public void A()
            {
                try { Use(); } {|UGG3001:catch (InvalidOperationException ex)|} { Use(); }
            }

            public void B()
            {
                try { Use(); } {|UGG3001:catch|} { }
            }
            """);

        [Fact]
        public Task CatchThatReturnsIsAGuardAsync() => VerifyAsync("""
            public bool A()
            {
                try { Use(); return true; } {|UGG3001:catch (InvalidOperationException)|} { return false; }
            }

            public int B()
            {
                try { Use(); return 1; } {|UGG3001:catch|} { return 0; }
            }
            """);

        [Fact]
        public Task CatchThatThrowsOnEveryPathIsNotAGuardAsync() => VerifyAsync("""
            public void A()
            {
                try { Use(); } catch (InvalidOperationException) { throw; }
            }

            public void B()
            {
                try { Use(); } catch (InvalidOperationException ex) { throw new ArgumentException("x", ex); }
            }
            """);

        [Fact]
        public Task CatchWithAFilterIsReportedAtTheDeclarationAsync() => VerifyAsync("""
            public void A(bool flag)
            {
                try { Use(); } {|UGG3001:catch (InvalidOperationException)|} when (flag) { }
            }
            """);

        [Fact]
        public Task CatchThatContinuesIsASkipAsync() => VerifyAsync("""
            public void A(List<int> list)
            {
                foreach (var i in list)
                {
                    try { Use(); } {|UGG3001:catch (InvalidOperationException)|} { continue; }
                }
            }
            """);
    }
}
