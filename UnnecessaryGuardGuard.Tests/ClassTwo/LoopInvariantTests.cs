using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassTwo
{
    public sealed class LoopInvariantTests
    {
        [Fact]
        public Task InvariantNullCheckOfAParameterInAForLoopIsFlaggedAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:if (s == null)|}|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task InvariantCheckInForeachWhileAndDoLoopsIsFlaggedAsync() => VerifyAsync("""
            public void A(string? s, List<int> list)
            {
                foreach (var item in list)
                {
                    {|UGG2001:{|UGG3001:if (s == null)|}|} throw new InvalidOperationException();
                }
            }

            public void B(string? s, bool more)
            {
                while (more)
                {
                    {|UGG2001:{|UGG3001:if (s == null)|}|} throw new InvalidOperationException();
                    more = false;
                }
            }

            public void D(string? s, bool more)
            {
                do
                {
                    {|UGG2001:{|UGG3001:if (s == null)|}|} throw new InvalidOperationException();
                    more = false;
                }
                while (more);
            }
            """);

        [Fact]
        public Task CheckOfTheLoopVariableIsNotInvariantAsync() => VerifyAsync("""
            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (i > 5)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task CheckOfALocalWrittenInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            public void M(int n)
            {
                var k = 0;
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (k < 0)|} throw new InvalidOperationException();
                    k++;
                }
            }
            """);

        [Fact]
        public Task CheckOfALocalDeclaredInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            public void M(int n, string? s)
            {
                for (int i = 0; i < n; i++)
                {
                    var t = s;
                    {|UGG3001:if (t == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task LocalWrittenThroughAnOutArgumentIsNotInvariantAsync() => VerifyAsync("""
            public void M(int n)
            {
                var k = 0;
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (k < 0)|} throw new InvalidOperationException();
                    Fill(out k);
                }
            }
            """);

        [Fact]
        public Task LocalWrittenInsideALambdaInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            public void M(int n)
            {
                var k = 0;
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (k < 0)|} throw new InvalidOperationException();
                    Action bump = () => k++;
                    bump();
                }
            }
            """);

        [Fact]
        public Task FieldCheckWithAMethodCallInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            private string? _f;

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (_f == null)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task FieldCheckWithOnlyValidityCallsInTheBodyIsFlaggedAsync() => VerifyAsync("""
            private string? _f;

            public void M(int n, double d)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:if (_f == null)|}|} throw new InvalidOperationException();
                    var nan = double.IsNaN(d);
                    var abs = Math.Abs(d);
                }
            }
            """);

        [Fact]
        public Task FieldWrittenInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            private int _count;

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (_count > 5)|} throw new InvalidOperationException();
                    _count++;
                }
            }
            """);

        [Fact]
        public Task VolatileFieldIsNotInvariantAsync() => VerifyAsync("""
            private volatile string? _v;

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (_v == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task LengthOfAParameterArrayAgainstAConstantIsFlaggedAsync() => VerifyAsync("""
            public void M(int[] a, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:if (a.Length == 0)|}|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ArrayElementWrittenInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            public void M(int[] a, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (a[0] < 0)|} throw new InvalidOperationException();
                    a[i] = 1;
                }
            }
            """);

        [Fact]
        public Task ConditionWithAMethodCallOnANullConditionalPathIsNotInvariantAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (s?.Trim() == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ConditionWithAnOutArgumentIsNotInvariantAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (!int.TryParse(s, out var v))|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task InvariantInTheInnerLoopOnlyIsFlaggedAgainstTheInnerLoopAsync() => VerifyAsync("""
            public void M(int n, int m)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        {|UGG2001:{|UGG3001:if (i > 5)|}|} throw new InvalidOperationException();
                    }
                }
            }
            """);

        [Fact]
        public Task WhileConditionVariableThatIsWrittenIsNotInvariantAsync() => VerifyAsync("""
            public void M(int count)
            {
                while (count > 0)
                {
                    {|UGG3001:if (count == 5)|} throw new InvalidOperationException();
                    count--;
                }
            }
            """);

        [Fact]
        public Task GuardOnTheForeachVariableIsNotInvariantAsync() => VerifyAsync("""
            public void M(List<string?> list)
            {
                foreach (var item in list)
                {
                    {|UGG3001:if (item == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task GuardOutsideAnyLoopIsNotReportedAsync() => VerifyAsync("""
            public void M(string? s)
            {
                {|UGG3001:if (s == null)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task GuardInALambdaDefinedInALoopIsNotReportedAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    Action check = () =>
                    {
                        {|UGG3001:if (s == null)|} throw new InvalidOperationException();
                    };
                    check();
                }
            }
            """);

        [Fact]
        public Task ThrowHelperAndClampWithInvariantArgumentsAreFlaggedAsync() => VerifyAsync("""
            private static int Hi = 5;

            public void M(string? s, int p, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:ArgumentNullException.ThrowIfNull(s)|}|};
                    var y = {|UGG2001:{|UGG3001:Math.Clamp(p, 0, Hi)|}|};
                }
            }
            """);

        [Fact]
        public Task AnUggTwoThousandOneOverrideCoversItAndTheGuardKeepsItsOwnAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    // UGG override: UGG2001, UGG3001
                    // Why: the check stays next to the use it protects.
                    // Guard: the caller may pass null.
                    // From: callers outside the library.
                    // Not fixed there: the callers are not ours.
                    // Proof: Tests.M
                    if (s == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task AnOverrideOfOnlyTheGuardLeavesTheLoopFindingAsync() => VerifyAsync("""
            public void M(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    // UGG override: UGG3001
                    // Guard: the caller may pass null.
                    // From: callers outside the library.
                    // Not fixed there: the callers are not ours.
                    // Proof: Tests.M
                    {|UGG2001:if (s == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ReadonlyFieldIsInvariantDespiteAnUnknownCallAsync() => VerifyAsync("""
            private readonly string? _r;

            public C(string? r) { _r = r; }

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:if (_r == null)|}|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task GetOnlyAutoPropertyIsInvariantDespiteAnUnknownCallAsync() => VerifyAsync("""
            public string? P { get; }

            public C(string? p) { P = p; }

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:{|UGG3001:if (P == null)|}|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task ComputedGetOnlyPropertyIsNotInvariantWithAnUnknownCallAsync() => VerifyAsync("""
            private string? _backing;
            public string? P => _backing;

            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (P == null)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task IndexerWrittenThroughTheInterfaceIsAWriteOfTheListIndexerAsync() => VerifyAsync("""
            public void M(List<int> l, IList<int> il, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (l[0] < 0)|} throw new InvalidOperationException();
                    il[1] = 2;
                }
            }
            """);

        [Fact]
        public Task PropertyWrittenThroughTheInterfaceIsAWriteOfTheClassPropertyAsync() => VerifyAsync("""
            public interface IHasName { string? Name { get; set; } }

            public sealed class Named : IHasName { public string? Name { get; set; } }

            public void M(Named a, IHasName b, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    {|UGG3001:if (a.Name == null)|} throw new InvalidOperationException();
                    b.Name = "x";
                }
            }
            """);

        [Fact]
        public async Task MessageNamesTheLoopsLineAsync()
        {
            const string Members = """
                public void M(int n, int m)
                {
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < m; j++)
                        {
                            if (i < 0) throw new InvalidOperationException();
                        }
                    }
                }
                """;
            var source = Wrap(Members);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG2001", StringComparison.Ordinal));
            var innerLoopLine = source.Substring(0, source.IndexOf("for (int j", StringComparison.Ordinal)).Count(c => c == '\n') + 1;
            Assert.Equal(
                "This test doesn't depend on the loop. It belongs before the loop at line " + innerLoopLine.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".",
                finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
