using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    public sealed class ClassOneTests
    {
        private const string OverrideAbove = """
                    // UGG override: UGG1002, UGG3001
                    // Why: this build keeps both checks on purpose.
                    // Guard: refuses a large value.
                    // From: callers outside the library.
                    // Not fixed there: they are not ours.
                    // Proof: Tests.M
            """;

        [Fact]
        public Task SubtractionMakesBothOperandPartsRedundantAndKeepsTheResultPartAsync() => VerifyAsync("""
            public void M(float[] a, float[] b, float[] result, int i, ref int valid)
            {
                float value = a[i] - b[i];
                result[i] = value;
                {|UGG3001:if ({|UGG1002:!float.IsFinite(a[i])|} || {|UGG1002:!float.IsFinite(b[i])|} || !float.IsFinite(value))|} valid = 0;
            }
            """);

        [Fact]
        public Task DivisionKeepsTheDenominatorPartAndFlagsTheNumeratorPartAsync() => VerifyAsync("""
            public void M(float[] a, float[] b, float[] result, int i, ref int valid)
            {
                float value = a[i] / b[i];
                result[i] = value;
                {|UGG3001:if ({|UGG1002:!float.IsFinite(a[i])|} || !float.IsFinite(b[i]) || !float.IsFinite(value))|} valid = 0;
            }
            """);

        [Fact]
        public Task OneLoopForSeveralOperationsGivesPartiallyCoveredPartsAsync() => VerifyAsync("""
            public void M(float[] a, float[] b, float[] result, int opcode, int n, ref int valid)
            {
                for (int i = 0; i < n; i++)
                {
                    float value = opcode switch
                    {
                        2 => a[i] - b[i],
                        26 => a[i] + b[i],
                        47 => a[i] * b[i],
                        9 => a[i] / b[i],
                        {|UGG3001:_ => throw new ArgumentException("opcode")|},
                    };
                    result[i] = value;
                    {|UGG3001:if ({|UGG1002:!float.IsFinite(a[i])|} || {|UGG1003:!float.IsFinite(b[i])|} || !float.IsFinite(value))|} valid = 0;
                }
            }
            """);

        [Fact]
        public async Task PartiallyCoveredMessageNamesBothSetsOfCasesAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public void M(float[] a, float[] b, float[] result, int opcode, int n, ref int valid)
                {
                    for (int i = 0; i < n; i++)
                    {
                        float value = opcode switch
                        {
                            2 => a[i] - b[i],
                            26 => a[i] + b[i],
                            47 => a[i] * b[i],
                            9 => a[i] / b[i],
                            _ => throw new ArgumentException("opcode"),
                        };
                        result[i] = value;
                        if (!float.IsFinite(a[i]) || !float.IsFinite(b[i]) || !float.IsFinite(value)) valid = 0;
                    }
                }
                """)).ConfigureAwait(true);
            string message = diagnostics.Single(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("covered when opcode is 2, 26 or 47", message, StringComparison.Ordinal);
            Assert.Contains("needed when opcode is 9", message, StringComparison.Ordinal);
        }

        [Fact]
        public Task ASecondIdenticalTestIsNeverTrueAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if (x < 0)|} throw new ArgumentException();
                Use();
                {|UGG3001:if ({|UGG1001:x < 0|})|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ANullTestOfAFreshObjectIsNeverTrueAsync() => VerifyAsync("""
            public void M()
            {
                var o = new Row();
                {|UGG3001:if ({|UGG1001:o is null|})|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AnImpliedPartOfTheSameConditionIsCoveredAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if ({|UGG1002:x > 10|} || x > 5)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task AFiniteCheckBeforeRangeComparisonsIsCoveredAsync() => VerifyAsync("""
            public bool M(double ratio)
            {
                {|UGG3001:if (!({|UGG1002:double.IsFinite(ratio)|} && ratio >= 0 && ratio <= 1.10))|} return false;
                return true;
            }
            """);

        [Fact]
        public Task AFalseSideFireConditionIsSplitByDeMorganAsync() => VerifyAsync("""
            public void M(int a)
            {
                {|UGG3001:if (a > 0 && {|UGG1002:a > -5|})|} { } else throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ALaterGuardWithTheSameActionCoversAnEarlierOneAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if ({|UGG1002:x > 100|})|} throw new ArgumentException();
                int doubled = x * 2;
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task TwoIdenticalGuardsGiveOneReportOnTheFirstAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if ({|UGG1002:x > 10|})|} throw new ArgumentException();
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ThreeIdenticalGuardsGiveOneReportOnTheFirstAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if ({|UGG1002:x > 10|})|} throw new ArgumentException();
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ALaterGuardWithAnotherActionDoesNotCoverAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if (x > 100)|} throw new ArgumentException();
                {|UGG3001:if (x > 10)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ACallBetweenTheGuardsEndsTheCoverageAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if (x > 100)|} throw new ArgumentException();
                Use();
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ARiskyOperationBetweenTheGuardsEndsTheCoverageAsync() => VerifyAsync("""
            public void M(int x, int[] data)
            {
                {|UGG3001:if (x > 100)|} throw new ArgumentException();
                int first = data[0];
                {|UGG3001:if (x > 10)|} throw new ArgumentException();
            }
            """);

        [Fact]
        public Task AClampThatNeverClampsIsNeverTrueAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if (x > 5)|} throw new ArgumentException();
                Use();
                int y = {|UGG1001:Math.Min(x, {|UGG7001:10|})|};
            }
            """);

        [Fact]
        public Task ACoalesceThrowOnANonNullParameterIsNeverTrueAsync() => VerifyAsync("""
            public string M(string p)
            {
                return {|UGG1001:p|} ?? {|UGG3001:throw new ArgumentNullException(nameof(p))|};
            }
            """);

        [Fact]
        public Task ACoalesceThrowOnANullableParameterIsNeededAsync() => VerifyAsync("""
            public string M(string? p)
            {
                return p ?? {|UGG3001:throw new ArgumentNullException(nameof(p))|};
            }
            """);

        [Fact]
        public Task AThrowHelperOnANonNullParameterIsNeverTrueAsync() => VerifyAsync("""
            public void M(string s)
            {
                {|UGG3001:{|UGG1001:ArgumentNullException.ThrowIfNull(s)|}|};
            }
            """);

        [Fact]
        public Task AUserThrowHelperCalledAfterTheSameTestIsNeverTrueAsync() => VerifyAsync("""
            private static void Require(bool ok)
            {
                if (!ok) throw new ArgumentException();
            }

            public void M(int x)
            {
                {|UGG3001:if (x < 0)|} throw new ArgumentException();
                Use();
                {|UGG3001:{|UGG1001:Require(x >= 0)|}|};
            }
            """);

        [Fact]
        public Task AUserThrowHelperWithAnUnknownArgumentKeepsItsTestAsync() => VerifyAsync("""
            private static void Require(bool ok)
            {
                if (!ok) throw new ArgumentException();
            }

            public void M(int x)
            {
                {|UGG3001:Require(x >= 0)|};
            }
            """);

        [Fact]
        public Task APowerKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, float b, ref int valid)
            {
                float p = MathF.Pow(a, b);
                {|UGG3001:if (!float.IsFinite(a) || !float.IsFinite(b) || !float.IsFinite(p))|} valid = 0;
            }
            """);

        [Fact]
        public Task AnExponentialKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, ref int valid)
            {
                float e = MathF.Exp(a);
                {|UGG3001:if (!float.IsFinite(a) || !float.IsFinite(e))|} valid = 0;
            }
            """);

        [Fact]
        public Task AMinimumKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, float b, ref int valid)
            {
                float m = MathF.Min(a, b);
                {|UGG3001:if (!float.IsFinite(a) || !float.IsFinite(m))|} valid = 0;
            }
            """);

        [Fact]
        public Task AnInnerLoopGuardOnAnOuterCounterIsNeverTrueAsync() => VerifyAsync("""
            public void M(int n, int m)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        {|UGG2001:{|UGG3001:if ({|UGG1001:i < 0|})|}|} throw new InvalidOperationException();
                    }
                }
            }
            """);

        [Fact]
        public Task ACopyWithNoLaterCheckKeepsItsTestAsync() => VerifyAsync("""
            public void M(float a, ref int valid)
            {
                float copy = a;
                {|UGG3001:if (!float.IsFinite(copy))|} valid = 0;
            }
            """);

        [Fact]
        public Task DoubleCheckedLockingKeepsTheInnerTestAsync() => VerifyAsync("""
            private readonly object _lock = new object();
            private object? _instance;

            public object Get()
            {
                {|UGG3001:if (_instance == null)|}
                {
                    lock (_lock)
                    {
                        {|UGG3001:if (_instance == null)|} _instance = new object();
                    }
                }

                return _instance;
            }
            """);

        [Fact]
        public Task AVolatileFieldIsNotTrackedAsync() => VerifyAsync("""
            private volatile int _state;

            public void M()
            {
                {|UGG3001:if (_state < 0)|} throw new InvalidOperationException();
                {|UGG3001:if (_state < 0)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AGuardAfterAnAwaitKeepsItsFieldTestAsync() => VerifyAsync("""
            private int _f;

            public async System.Threading.Tasks.Task M()
            {
                {|UGG3001:if (_f < 0)|} throw new InvalidOperationException();
                await System.Threading.Tasks.Task.Delay(1);
                {|UGG3001:if (_f < 0)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AFieldRetestedAfterACallKeepsItsTestAsync() => VerifyAsync("""
            private int _f;

            public void M()
            {
                {|UGG3001:if (_f < 0)|} throw new InvalidOperationException();
                Use();
                {|UGG3001:if (_f < 0)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AValueWrittenBetweenKeepsItsTestAsync() => VerifyAsync("""
            public void M(int x)
            {
                {|UGG3001:if (x < 0)|} throw new ArgumentException();
                int y = x;
                y = Compute();
                {|UGG3001:if (y < 0)|} throw new ArgumentException();
            }

            private static int Compute() => Environment.TickCount;
            """);

        [Fact]
        public Task IntegerOverflowIsNotAssumedAwayAsync() => VerifyAsync("""
            public void M(int x)
            {
                int y = x + 1;
                {|UGG3001:if (y < x)|} throw new OverflowException();
            }
            """);

        [Fact]
        public Task NaNKeepsTheNegatedOrderedComparisonAsync() => VerifyAsync("""
            public void M(double x)
            {
                {|UGG3001:if (x < 0)|} throw new ArgumentException();
                Use();
                {|UGG3001:if (!(x >= 0))|} throw new ArgumentException();
            }
            """);

        [Fact]
        public async Task AGuardThatRunsOutOfBudgetGivesNoReportAsync()
        {
            var parameters = string.Join(", ", Enumerable.Range(0, 98).Select(i => "int v" + i)) + ", int x";
            var parts = string.Join(" || ", Enumerable.Range(0, 98).Select(i => "v" + i + " > 0")) + " || x > 10 || x > 5";
            var members = "public void M(" + parameters + ") { if (" + parts + ") throw new ArgumentException(); }";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task TheSameGuardWithFewPartsIsReportedAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("public void M(int v0, int x) { if (v0 > 0 || x > 10 || x > 5) throw new ArgumentException(); }")).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        [Fact]
        public Task AnOverrideCoversTheFindingAsync() => VerifyAsync($$"""
            public void M(int x)
            {
            {{OverrideAbove}}
                if (x > 10 || x > 5) throw new ArgumentException();
            }
            """);

        [Fact]
        public async Task TheMessagesCarryTheirProofAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public void First(int x)
                {
                    if (x < 0) throw new ArgumentException();
                    Use();
                    if (x < 0) throw new ArgumentException();
                }

                public void Second(float[] a, float[] b, int i, ref int valid)
                {
                    float value = a[i] - b[i];
                    if (!float.IsFinite(a[i]) || !float.IsFinite(b[i]) || !float.IsFinite(value)) valid = 0;
                }
                """)).ConfigureAwait(true);
            string never = diagnostics.Single(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("'x < 0' is never true here", never, StringComparison.Ordinal);
            Assert.Contains("x is at least 0", never, StringComparison.Ordinal);
            string covered = diagnostics.First(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("is covered by", covered, StringComparison.Ordinal);
            Assert.Contains("subtraction keeps a non-finite operand non-finite", covered, StringComparison.Ordinal);
        }
    }
}
