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
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG2001:if (s == null)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        // Skip site since the bypassed-code rule (12 Dec): the branch exits and passes over `more` and `s` (lines 37-41 of the markup).
        public Task InvariantCheckInProvenNonEmptyForeachWhileAndDoLoopsIsFlaggedAsync() => VerifyAsync("""
            public void A(string? s, [UnnecessaryGuardGuard.NotEmpty] List<int> list)
            {
                foreach (var item in list)
                {
                    if (s == null) throw new InvalidOperationException();
                }
            }

            public void B(string? s, bool more)
            {
                {|UGG3105:if (!more)|} return;
                while (more)
                {
                    {|UGG2001:if (s == null)|} throw new InvalidOperationException();
                    more = false;
                }
                Use();
            }

            public void D(string? s, bool more)
            {
                do
                {
                    {|UGG2001:if (s == null)|} throw new InvalidOperationException();
                    more = false;
                }
                while (more);
            }
            """);

        [Fact]
        public Task DivertingGuardInAZeroTripForWhileOrForeachLoopIsNotFlaggedAsync() => VerifyAsync("""
            public void A(string? s, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    if (s == null) throw new InvalidOperationException();
                }
            }

            public void B(string? s, bool more)
            {
                while (more)
                {
                    if (s == null) throw new InvalidOperationException();
                    more = false;
                }
            }

            public void F(string? s, List<int> list)
            {
                foreach (var item in list)
                {
                    if (s == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task InvariantGuardThatCannotFireWhenLoopSkipsIsFlaggedAsync() => VerifyAsync("""
            public void M(int n, int max)
            {
                {|UGG3105:if (max <= 0)|} return;
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:if (n > max)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ContinueBreakAndBypassedGuardsInALoopAreNotFlaggedAsync() => VerifyAsync("""
            public void A(int x)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG3105:if (x < 0)|} continue;
                }
            }

            public void B(int x)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG3105:if (x < 0)|} break;
                }
            }

            public void G(string? s, [UnnecessaryGuardGuard.NotEmpty] int[] a)
            {
                for (int i = 0; i < a.Length; i++)
                {
                    {|UGG3105:if (a[i] > 0)|} continue;
                    if (s == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task CheckOfTheLoopVariableIsNotInvariantAsync() => VerifyAsync("""
            public void M([UnnecessaryGuardGuard.InRange(1, 100)] int n)
            {
                for (int i = 0; i < n; i++)
                {
                    if (i > {|UGG7006:5|}) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task CheckOfALocalWrittenInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            public void M()
            {
                var k = 0;
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (k < 0) throw new InvalidOperationException();
                    k++;
                }
            }
            """);

        [Fact]
        public Task CheckOfALocalDeclaredInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    var t = s;
                    if (t == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task LocalWrittenThroughAnOutArgumentIsNotInvariantAsync() => VerifyAsync("""
            public void M()
            {
                var k = 0;
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (k < 0) throw new InvalidOperationException();
                    Fill(out k);
                }
            }
            """);

        [Fact]
        public Task LocalWrittenInsideALambdaInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            public void M()
            {
                var k = 0;
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (k < 0) throw new InvalidOperationException();
                    Action bump = () => k++;
                    bump();
                }
            }
            """);

        [Fact]
        public Task FieldCheckWithAMethodCallInTheBodyIsNotInvariantAsync() => VerifyAsync("""
            private string? _f;

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (_f == null) throw new InvalidOperationException();
                    Use();
                }
            }

            public void Set(string? value) { _f = value; }
            """);

        [Fact]
        public Task FieldCheckWithOnlyValidityCallsInTheBodyIsFlaggedAsync() => VerifyAsync("""
            private string? _f;

            public void M(double d)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG2001:if (_f == null)|} throw new InvalidOperationException();
                    var nan = double.IsNaN(d);
                    var abs = Math.Abs(d);
                }
            }

            public void Set(string? value) { _f = value; }
            """);

        [Fact]
        public Task FieldWrittenInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            private int _count;

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (_count > {|UGG7006:5|}) throw new InvalidOperationException();
                    _count++;
                }
            }
            """);

        [Fact]
        public Task VolatileFieldIsNotInvariantAsync() => VerifyAsync("""
            private volatile string? _v;

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (_v == null) throw new InvalidOperationException();
                }
            }

            public void Set(string? value) { _v = value; }
            """);

        [Fact]
        public Task LengthOfAParameterArrayAgainstAConstantIsFlaggedAsync() => VerifyAsync("""
            public void M(int[] a)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG2001:if (a.Length == 0)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ArrayElementWrittenInTheLoopIsNotInvariantAsync() => VerifyAsync("""
            public void M([UnnecessaryGuardGuard.NotEmpty] int[] a)
            {
                for (int i = 0; i < a.Length; i++)
                {
                    if (a[0] < 0) throw new InvalidOperationException();
                    a[i] = 1;
                }
            }
            """);

        [Fact]
        public Task ConditionWithAMethodCallOnANullConditionalPathIsNotInvariantAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (s?.Trim() == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ConditionWithAnOutArgumentIsNotInvariantAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (!int.TryParse(s, out var v)) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task InvariantInTheInnerLoopOnlyIsFlaggedAgainstTheInnerLoopAsync() => VerifyAsync("""
            public void M(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < {|UGG7001:4|}; j++)
                    {
                        {|UGG2001:if (i > {|UGG7006:5|})|} throw new InvalidOperationException();
                    }
                }
            }
            """);

        [Fact]
        public Task WhileConditionVariableThatIsWrittenIsNotInvariantAsync() => VerifyAsync("""
            public void M(int count)
            {
                {|UGG3105:if (count <= 0)|} return;
                while (count > 0)
                {
                    if (count == {|UGG7006:5|}) throw new InvalidOperationException();
                    count--;
                }

                Use();
            }
            """);

        [Fact]
        public Task GuardOnTheForeachVariableIsNotInvariantAsync() => VerifyAsync("""
            public void M([UnnecessaryGuardGuard.NotEmpty] List<string?> list)
            {
                foreach (var item in list)
                {
                    if (item == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task GuardOutsideAnyLoopIsNotReportedAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task GuardInALambdaDefinedInALoopIsNotReportedAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    Action check = () =>
                    {
                        if (s == null) throw new InvalidOperationException();
                    };
                    check();
                }
            }
            """);

        [Fact]
        // Overwatch ruling 20 Dec (UGG2001 soundness): a break before the guard means the guard may never run, so moving it up changes behaviour; seed 2885332523, P58 shape.
        public Task GuardInAProvenNonEmptyForLoopAfterABreakIsNotFlaggedAsync() => VerifyAsync("""
            public string M(float x, int n, int op)
            {
                {|UGG3103:if (n <= 0)|} return "empty";
                for (int j = 0; j < n; j++)
                {
                    {|UGG3105:if ((op & 4) != 0)|} break;
                    {|UGG3103:if (!float.IsFinite(x))|} return "nan";
                    Use();
                }
                return "done";
            }
            """);

        [Fact]
        // Overwatch ruling 20 Dec: seed 2885332523, P483 shape (a do-while whose break comes before the guard).
        public Task GuardInADoWhileAfterABreakIsNotFlaggedAsync() => VerifyAsync("""
            public void M(int n, int op)
            {
                do
                {
                    {|UGG3105:if ((op & 4) != 0)|} break;
                    if (op < 0) throw new InvalidOperationException();
                    Use();
                    n--;
                }
                while (n > 0);
            }
            """);

        [Fact]
        // Overwatch ruling 20 Dec: the code before the guard has an effect (a field write and a call), and moving a throwing guard up skips it.
        public Task GuardInADoWhileAfterAnObservableEffectIsNotFlaggedAsync() => VerifyAsync("""
            private int _count;

            public void M(int n, int op)
            {
                do
                {
                    _count++;
                    Use();
                    if (op < 0) throw new InvalidOperationException();
                    n--;
                }
                while (n > 0);
            }
            """);

        [Fact]
        // Overwatch ruling 20 Dec: continue and return before the guard bypass it as well.
        public Task GuardInADoWhileAfterAContinueOrReturnIsNotFlaggedAsync() => VerifyAsync("""
            public void A(int n, int op)
            {
                do
                {
                    n--;
                    {|UGG3105:if (n == op)|} continue;
                    if (op < 0) throw new InvalidOperationException();
                }
                while (n > 0);
            }

            public void B(int n, int op)
            {
                do
                {
                    {|UGG3105:if (n == op)|} return;
                    if (op < 0) throw new InvalidOperationException();
                    n--;
                }
                while (n > 0);
            }
            """);

        [Fact]
        // Overwatch ruling 21 Dec (zero-trip): the hoisted condition is evaluated where the original never evaluated it, so it must be proven not to throw there; a[0] throws when a is empty, s.Length throws when s is null.
        public Task GuardWhoseConditionCouldThrowOnTheZeroTripPathIsNotFlaggedAsync() => VerifyAsync("""
            public void A(int n, float[] a)
            {
                for (int i = 0; i < n; i++)
                {
                    if (a[0] == 0 && n > 0) throw new InvalidOperationException();
                    Use();
                }
            }

            public void B(int n, string? s)
            {
                for (int i = 0; i < n; i++)
                {
                    if ({|UGG4003:s!|}.Length == 0 && n > 0) throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task ThrowHelperAndClampWithInvariantArgumentsAreFlaggedAsync() => VerifyAsync("""
            internal void M(string? s, int p, [UnnecessaryGuardGuard.InRange(1, 10)] int hi, int n)
            {
                {|UGG3105:if (n <= 0)|} return;
                for (int i = 0; i < n; i++)
                {
                    {|UGG2001:ArgumentNullException.ThrowIfNull(s)|};
                    var y = {|UGG2001:{|UGG3104:Math.Clamp(p, 0, hi)|}|};
                }

                Use();
            }
            """);

        [Fact]
        public Task AnUggTwoThousandOneOverrideCoversItAndTheGuardKeepsItsOwnAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    // UGG override: UGG2001
                    // Why: the check stays next to the use it protects.
                    // Why: the caller may pass null.
                    if (s == null) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task AnOverrideAtATracedGuardIsStaleAndTheLoopFindingStaysAsync() => VerifyAsync("""
            public void M(string? s)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG3004:// UGG override: UGG3101|}
                    // Why: the caller may pass null.
                    {|UGG2001:if (s == null)|} throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task ReadonlyFieldIsInvariantDespiteAnUnknownCallAsync() => VerifyAsync("""
            private readonly string? _r;

            public C(string? r) { _r = r; }

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG2001:if (_r == null)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task GetOnlyAutoPropertyIsInvariantDespiteAnUnknownCallAsync() => VerifyAsync("""
            public string? P { get; }

            public C(string? p) { P = p; }

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    {|UGG2001:if (P == null)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task ComputedGetOnlyPropertyIsNotInvariantWithAnUnknownCallAsync() => VerifyAsync("""
            private string? _backing;
            public string? P => _backing;

            public void M()
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (P == null) throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public Task IndexerWrittenThroughTheInterfaceIsAWriteOfTheListIndexerAsync() => VerifyAsync("""
            public void M(List<int> l, IList<int> il)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (l[0] < 0) throw new InvalidOperationException();
                    il[1] = 2;
                }
            }
            """);

        [Fact]
        public Task PropertyWrittenThroughTheInterfaceIsAWriteOfTheClassPropertyAsync() => VerifyAsync("""
            public interface IHasName { string? Name { get; set; } }

            public sealed class Named : IHasName { public string? Name { get; set; } }

            public void M(Named a, IHasName b)
            {
                for (int i = 0; i < {|UGG7001:4|}; i++)
                {
                    if (a.Name == null) throw new InvalidOperationException();
                    b.Name = "x";
                }
            }
            """);

        [Fact]
        public async Task MessageNamesTheLoopsLineAsync()
        {
            const string Members = """
                public void M(int n)
                {
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < 4; j++)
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
                "'i < 0' gives the same answer on every pass: it reads only i, and the loop never writes it. Move it before the loop at line " + innerLoopLine.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".",
                finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        // G1 (owner 15 Dec) + mutual-guards soundness (21 Dec section 5 row 7): without `Use()` after the loop, `if (n <= 0) return;`
        // gets UGG1002. Because UGG1002 tells the caller to remove `if (n <= 0) return;`, hoisting a throwing refuse (`ThrowIfNull(s)`)
        // before the loop in the same run would change `M(null, 0, 5, 0)` from a normal return into `ArgumentNullException`; the
        // non-throwing `Math.Clamp` still gets UGG2001. When `UGG1002` is overridden (twin below), `n >= 1` stays and `ThrowIfNull(s)` hoists.
        [Fact]
        public Task AReturnBeforeALoopThatRunsZeroTimesIsCoveredByTheCodeBelowAsync() => VerifyAsync("""
            internal void M(string? s, int p, [UnnecessaryGuardGuard.InRange(1, 10)] int hi, int n)
            {
                if ({|UGG1002:n <= 0|}) return;
                for (int i = 0; i < n; i++)
                {
                    ArgumentNullException.ThrowIfNull(s);
                    var y = {|UGG2001:{|UGG3104:Math.Clamp(p, 0, hi)|}|};
                }
            }
            """);

        [Fact]
        public async Task AnOverriddenReturnBeforeALoopKeepsItsZeroTripProofForLoopHoistingAsync()
        {
            const string Members = """
                internal void M(string? s, int n)
                {
                    // UGG override: UGG1002
                    // Why: intentional zero-trip early return.
                    if (n <= 0) return;
                    for (int i = 0; i < n; i++)
                    {
                        ArgumentNullException.ThrowIfNull(s);
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Members)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
            var hoist = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG2001", StringComparison.Ordinal));
            Assert.Contains("ArgumentNullException.ThrowIfNull(s)", hoist.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public Task AReturnBeforeAWhileLoopThatRunsZeroTimesIsCoveredByTheCodeBelowAsync() => VerifyAsync("""
            public void M(int count)
            {
                if ({|UGG1002:count <= 0|}) return;
                while (count > 0)
                {
                    if (count == {|UGG7006:5|}) throw new InvalidOperationException();
                    count--;
                }
            }
            """);
    }
}
