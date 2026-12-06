using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ExemptionTests
    {
        private static readonly HarnessOptions Packable = new() { IsPackable = true };

        [Fact]
        public Task RefuseInsideABoundaryNeedsNoOverrideAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }

            [UnnecessaryGuardGuard.GuardBoundary]
            public string N(string? s) => s ?? throw new InvalidOperationException();
            """);

        [Fact]
        public Task RejectInsideABoundaryNeedsNoOverrideAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public bool M(string? s)
            {
                if (s == null) return false;
                return true;
            }
            """);

        [Fact]
        public Task ReplaceInsideABoundaryStillNeedsAnOverrideAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public int M(int i)
            {
                {|UGG3001:if (i < 0)|} return 0;
                return i;
            }
            """);

        [Fact]
        public Task ClampAndSkipInsideABoundaryStillNeedAnOverrideAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public int M(int i) => {|UGG3001:Math.Clamp(i, 0, 5)|};

            [UnnecessaryGuardGuard.GuardBoundary]
            public void N(List<string?> list)
            {
                foreach (var s in list)
                {
                    {|UGG3001:if (s == null)|} continue;
                }
            }
            """);

        [Fact]
        public Task LambdaInsideABoundaryIsInsideItAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public void M()
            {
                Action<string?> action = s =>
                {
                    if (s == null) throw new InvalidOperationException();
                };
                action(null);
            }
            """);

        [Fact]
        public Task RefuseOutsideABoundaryNeedsAnOverrideAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3001:if (s == null)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ConstructorBoundaryExemptsItsRefusalsAsync() => VerifyAsync("""
            [UnnecessaryGuardGuard.GuardBoundary]
            public C(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task LeadingArgumentRefusalsInAPackableLibraryNeedNoOverrideAsync() => VerifyAsync(
            """
            public void M(string? s, string? t, int i, bool disposed)
            {
                if (s == null) throw new ArgumentNullException(nameof(s));
                ArgumentNullException.ThrowIfNull(t);
                if (i < 0) throw new ArgumentOutOfRangeException(nameof(i));
                ObjectDisposedException.ThrowIf(disposed, this);
                Use();
            }
            """,
            Packable);

        [Fact]
        public Task RefusalAfterAnotherStatementNeedsAnOverrideAsync() => VerifyAsync(
            """
            public void M(string? s)
            {
                Use();
                {|UGG3001:if (s == null)|} throw new ArgumentNullException(nameof(s));
            }
            """,
            Packable);

        [Fact]
        public Task OnlyTheLeadingRefusalsAreExemptAsync() => VerifyAsync(
            """
            public void M(string? s, string? t)
            {
                if (s == null) throw new ArgumentNullException(nameof(s));
                Use();
                {|UGG3001:if (t == null)|} throw new ArgumentNullException(nameof(t));
            }
            """,
            Packable);

        [Fact]
        public Task SameRefusalInANonPackableProjectNeedsAnOverrideAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3001:if (s == null)|} throw new ArgumentNullException(nameof(s));
            }
            """);

        [Fact]
        public Task OtherExceptionTypesInAPackableLibraryNeedAnOverrideAsync() => VerifyAsync(
            """
            public void M(string? s)
            {
                {|UGG3001:if (s == null)|} throw new InvalidOperationException();
            }
            """,
            Packable);

        [Fact]
        public Task PrivateMembersAreNotExemptAsync() => VerifyAsync(
            """
            private void M(string? s)
            {
                {|UGG3001:if (s == null)|} throw new ArgumentNullException(nameof(s));
            }
            """,
            Packable);

        [Fact]
        public Task MembersOfInternalTypesAreNotExemptAsync() => VerifyAsync(
            """
            internal sealed class Inner
            {
                public void M(string? s)
                {
                    {|UGG3001:if (s == null)|} throw new ArgumentNullException(nameof(s));
                }
            }
            """,
            Packable);

        [Fact]
        public Task ProtectedMembersAreExemptAsync() => VerifyAsync(
            """
            protected void M(string? s)
            {
                if (s == null) throw new ArgumentNullException(nameof(s));
            }
            """,
            Packable);

        [Fact]
        public Task CoalesceRefusalInAConstructorIsExemptAsync() => VerifyAsync(
            """
            private readonly string _s;

            public C(string? s)
            {
                _s = s ?? throw new ArgumentNullException(nameof(s));
            }
            """,
            Packable);

        [Fact]
        public Task ExpressionBodiedRefusalIsExemptAsync() => VerifyAsync(
            """
            public string M(string? s) => s ?? throw new ArgumentNullException(nameof(s));
            """,
            Packable);

        [Fact]
        public Task RefusalNestedUnderAnotherConditionIsNotAtTheStartAsync() => VerifyAsync(
            """
            public void M(string? s, bool flag)
            {
                if (flag)
                {
                    {|UGG3001:if (s == null)|} throw new ArgumentNullException(nameof(s));
                }
            }
            """,
            Packable);

        [Fact]
        public Task RejectIsNotExemptInAPackableLibraryAsync() => VerifyAsync(
            """
            public bool M(string? s)
            {
                {|UGG3001:if (s == null)|} return false;
                return true;
            }
            """,
            Packable);
    }
}
