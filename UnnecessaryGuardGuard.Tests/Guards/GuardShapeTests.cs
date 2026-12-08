using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class GuardShapeTests
    {
        [Fact]
        public Task IfThatThrowsWithoutElseIsAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3101:if (s == null)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task IfWhoseElseExitsFiresOnTheFalseSideAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3101:if (s != null)|}
                {
                    Use();
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task IfWhoseThenExitsAndElseContinuesIsAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3101:if (s == null)|}
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    Use();
                }
            }
            """);

        [Fact]
        public Task IfWhoseBothBranchesExitIsNotAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    throw new ArgumentException("x");
                }
            }
            """);

        [Fact]
        public Task IfWithoutAValidityTestIsNotAGuardAsync() => VerifyAsync("""
            public void M(bool flag)
            {
                if (flag) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ValidityTestInsideAnOrPartMakesAGuardAsync() => VerifyAsync("""
            public void M(string? s, bool flag)
            {
                {|UGG3101:if (s == null || flag)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ValidityTestUnderANegationMakesAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3101:if (!(s != null))|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AssignmentOnlyThenBranchIsAReplaceGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                {|UGG3103:if (i < 0)|} i = 0;
                {|UGG3103:if (i > 9)|} { i += 1; i++; }
            }
            """);

        [Fact]
        public Task RefOrOutCallThenBranchIsAReplaceGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                {|UGG3103:if (i < 0)|} Fill(out i);
            }
            """);

        [Fact]
        public Task ThenBranchWithAnOrdinaryCallIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                if (i < 0) Use();
            }
            """);

        [Fact]
        public Task ThenBranchWithWritesAndAnElseIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                if (i < 0) i = 0; else Use();
            }
            """);

        [Fact]
        public Task CoalesceThrowIsAGuardAsync() => VerifyAsync("""
            public string M(string? s) => s ?? {|UGG3101:throw new ArgumentNullException(nameof(s))|};
            """);

        [Fact]
        public Task CoalesceWithADefaultIsNotAGuardAsync() => VerifyAsync("""
            public string M(string? s) => s ?? "x";
            """);

        [Fact]
        public Task NullConditionalIsNotAGuardAsync() => VerifyAsync("""
            public int? M(string? s) => s?.Length;
            """);

        [Fact]
        public Task ConditionalWithAThrowingArmIsAGuardAsync() => VerifyAsync("""
            public int M(int? n) => n.HasValue ? n.Value : {|UGG3101:throw new InvalidOperationException()|};
            public int M2(int? n) => n == null ? {|UGG3101:throw new InvalidOperationException()|} : n.Value;
            """);

        [Fact]
        public Task ConditionalThrowWithoutAValidityTestIsNotAGuardAsync() => VerifyAsync("""
            public int M(bool flag) => flag ? throw new InvalidOperationException() : 1;
            """);

        [Fact]
        public Task ThrowHelpersAreGuardsAsync() => VerifyAsync("""
            public void M(string? s, bool disposed)
            {
                {|UGG3101:ArgumentNullException.ThrowIfNull(s)|};
                {|UGG3101:ObjectDisposedException.ThrowIf(disposed, this)|};
                {|UGG3101:Require(s != null)|};
            }
            """);

        [Fact]
        public Task DebugAssertIsNotAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                Debug.Assert(s != null);
            }
            """);

        [Fact]
        public Task ThrowIfOnANonExceptionTypeIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                ThrowIfBad(i);
            }
            """);

        [Fact]
        public Task GuardInsideALocalFunctionAndALambdaIsFoundOnceAsync() => VerifyAsync("""
            public void M()
            {
                void Local(string? s)
                {
                    {|UGG3101:if (s == null)|} throw new InvalidOperationException();
                }

                Action<string?> action = s =>
                {
                    {|UGG3101:if (s == null)|} throw new InvalidOperationException();
                };
                Local(null);
                action(null);
            }
            """);

        [Fact]
        public Task ExpressionBodiedPropertyAccessorIsAnalyzedAsync() => VerifyAsync("""
            private string? _name;
            public string Name => _name ?? {|UGG3101:throw new InvalidOperationException()|};
            """);
    }
}
