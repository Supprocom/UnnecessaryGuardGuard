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
                    // UGG override: UGG1002
                    // Why: this build keeps both checks on purpose.
                    // Why: refuses a large value.
            """;

        [Fact]
        public Task SubtractionMakesBothOperandPartsRedundantAndKeepsTheResultPartAsync() => VerifyAsync("""
            public void M(float[] a, float[] b, float[] result, int i, ref int valid)
            {
                float value = a[i] - b[i];
                result[i] = value;
                {|UGG3103:if ({|UGG1002:!float.IsFinite(a[i])|} || {|UGG1002:!float.IsFinite(b[i])|} || !float.IsFinite(value))|} valid = 0;
            }
            """);

        [Fact]
        public Task DivisionKeepsTheDenominatorPartAndFlagsTheNumeratorPartAsync() => VerifyAsync("""
            public void M(float[] a, float[] b, float[] result, int i, ref int valid)
            {
                float value = a[i] / b[i];
                result[i] = value;
                {|UGG3103:if ({|UGG1002:!float.IsFinite(a[i])|} || !float.IsFinite(b[i]) || !float.IsFinite(value))|} valid = 0;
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
                        {|UGG7001:2|} => a[i] - b[i],
                        {|UGG7001:26|} => a[i] + b[i],
                        {|UGG7001:47|} => a[i] * b[i],
                        {|UGG7001:9|} => a[i] / b[i],
                        _ => throw new ArgumentException("opcode"),
                    };
                    result[i] = value;
                    {|UGG3103:if ({|UGG1002:!float.IsFinite(a[i])|} || {|UGG1003:!float.IsFinite(b[i])|} || !float.IsFinite(value))|} valid = 0;
                }
            }
            """);

        [Fact]
        public async Task PartiallyCoveredMessageOfAChainNamesTheValueAndItsCasesAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public void M(object o, bool flag, ref int hits)
                {
                    string? name = o is string text ? text : null;
                    if (flag || name is null) hits++;
                }
                """)).ConfigureAwait(true);
            string message = diagnostics.Single(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(string.Equals("'flag' is covered when name is null, and needed when name is not null.", message, StringComparison.Ordinal), message);
        }

        // Corrected 21 Dec: the second case said "needed when firstIsVector is true", the same false claim as UGG1003 on the carried CC-0362 ("covered when
        // v12 is true" where v9 and v12 both true make the part needed): the arm of firstIsVector is reached only where secondIsVector is false, so the
        // case says both. Overwatch ruling-2026-12-21-0362label.
        [Theory]
        [InlineData("public void M(int family, int n, bool flag, ref int hits) { int rows = family == 1 ? n : 0; if (rows > 0 || flag) hits++; }",
            "'rows > 0' is covered when family is not 1, and needed when family is 1.")]
        [InlineData("public void M(bool firstIsVector, bool secondIsVector, int n, bool flag, ref int hits) { int rows = secondIsVector ? 0 : firstIsVector ? n : throw new ArgumentException(); if (rows > 0 || flag) hits++; }",
            "'rows > 0' is covered when secondIsVector is true, and needed when secondIsVector is false and firstIsVector is true.")]
        public async Task PartiallyCoveredMessageOfAChainSaysEachTestAsACaseAsync(string members, string expected)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var report = diagnostics.Single(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal));
            string message = report.GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(string.Equals(expected, message, StringComparison.Ordinal), message);
            Assert.DoesNotContain("draft", message, StringComparison.Ordinal);
        }

        // The arm of a later test is reached only where the earlier tests failed: its case says so. A case that drops them says "covered
        // when v12 is true" where v9 and v12 both true make the part needed (the carried CC-0362 shape: TryArgument on two vector slots).
        [Theory]
        [InlineData("public void M(bool v9, bool v12, int a, int b, ref int hits) { int len = v9 ? a : v12 ? b : -1; if (len <= 0 || (v9 && v12 && a != b)) hits++; }",
            "'v9 && v12 && a != b' is covered when v9 is false and v12 is true, and needed when v9 is true.")]
        [InlineData("public void M(bool v9, bool v12, int a, bool flag, ref int hits) { int len = v9 ? a : v12 ? 0 : throw new ArgumentException(); if (len > 0 || flag) hits++; }",
            "'len > 0' is covered when v9 is false and v12 is true, and needed when v9 is true.")]
        [InlineData("public void M(bool v9, bool v12, int a, bool flag, ref int hits) { int len = v12 ? 0 : v9 ? a : throw new ArgumentException(); if (len > 0 || flag) hits++; }",
            "'len > 0' is covered when v12 is true, and needed when v12 is false and v9 is true.")]
        // The same for the arms of a switch expression: a later pattern is reached only where the earlier arms did not match (the proof narrows
        // by the same patterns), so "x is > 3" alone would name x = 7, which the first arm takes. Different constants cannot overlap and stay as written.
        [InlineData("public void M(int x, int n, bool flag, ref int hits) { int rows = x switch { > 5 => n, > 3 => 0, _ => throw new ArgumentException() }; if (rows > 0 || flag) hits++; }",
            "'rows > 0' is covered when x is not > 5 and > 3, and needed when x is > 5.")]
        [InlineData("public void M(int x, int n, bool flag, ref int hits) { int rows = x switch { 1 => 0, 2 => n, _ => throw new ArgumentException() }; if (rows > 0 || flag) hits++; }",
            "'rows > 0' is covered when x is 1, and needed when x is 2.")]
        public async Task ThePartiallyCoveredCasesOfALaterArmNameTheEarlierTestsThatFailedAsync(string members, string expected)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var report = diagnostics.Single(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal));
            string message = report.GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(string.Equals(expected, message, StringComparison.Ordinal), message);
        }

        [Theory]
        [InlineData("public void M(int family, int n, bool flag, ref int hits) { int rows = family == 1 ? n : 0; if (rows > 0 || flag) hits++; }", "!((family == 1))", "(family == 1)")]
        [InlineData("public void M(bool firstIsVector, bool secondIsVector, int n, bool flag, ref int hits) { int rows = secondIsVector ? 0 : firstIsVector ? n : throw new ArgumentException(); if (rows > 0 || flag) hits++; }", "(secondIsVector)", "(!(secondIsVector) && (firstIsVector))")]
        [InlineData("public void M(int op, int n, bool flag, ref int hits) { int rows = op switch { 1 => n, 2 => 0, _ => 0 }; if (rows > 0 || flag) hits++; }", "!((op is 1))", "(op is 1)")]
        public async Task PartiallyCoveredReportCarriesTheConditionsOfItsArmsAsync(string members, string covered, string needed)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var report = diagnostics.Single(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal));
            Assert.Equal(covered, report.Properties["UggCoveredWhen"], StringComparer.Ordinal);
            Assert.Equal(needed, report.Properties["UggNeededWhen"], StringComparer.Ordinal);
        }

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
            Assert.Contains(", and needed when opcode is 9", message, StringComparison.Ordinal);
        }

        [Fact]
        public Task ASecondIdenticalTestIsNeverTrueAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x < 0) throw new ArgumentException();
                Use();
                if ({|UGG1001:x < 0|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ANullTestOfAFreshObjectIsNeverTrueAsync() => VerifyAsync("""
            public void M()
            {
                var o = new Row();
                if ({|UGG1001:o is null|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AnImpliedPartOfTheSameConditionIsCoveredAsync() => VerifyAsync("""
            public void M(int x)
            {
                if ({|UGG1002:x > 10|} || x > {|UGG7001:5|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task AFiniteCheckBeforeRangeComparisonsIsCoveredAsync() => VerifyAsync("""
            public bool M(double ratio)
            {
                if (!({|UGG1002:double.IsFinite(ratio)|} && ratio >= 0 && ratio <= {|UGG7001:1.10|})) return false;
                return true;
            }
            """);

        [Fact]
        public Task AFalseSideFireConditionIsSplitByDeMorganAsync() => VerifyAsync("""
            public void M(int a)
            {
                if (a > 0 && {|UGG1002:a > -5|}) { } else throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ALaterGuardWithTheSameActionCoversAnEarlierOneAsync() => VerifyAsync("""
            public void M(int x)
            {
                if ({|UGG1002:x > 100|}) throw new ArgumentException();
                int doubled = x * 2;
                if (x > {|UGG7001:10|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task TwoIdenticalGuardsGiveOneReportOnTheSecondAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x > {|UGG7001:10|}) throw new ArgumentException();
                if ({|UGG1001:x > 10|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ThreeIdenticalGuardsGiveOneReportOnTheSecondAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x > {|UGG7001:10|}) throw new ArgumentException();
                if ({|UGG1001:x > 10|}) throw new ArgumentException();
                if ({|UGG1001:x > 10|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ALaterGuardWithAnotherActionDoesNotCoverAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x > {|UGG7001:100|}) throw new ArgumentException();
                if (x > {|UGG7001:10|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ACallBetweenTheGuardsEndsTheCoverageAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x > {|UGG7001:100|}) throw new ArgumentException();
                Use();
                if (x > {|UGG7001:10|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task ARiskyOperationBetweenTheGuardsEndsTheCoverageAsync() => VerifyAsync("""
            public void M(int x, int[] data)
            {
                if (x > {|UGG7001:100|}) throw new ArgumentException();
                int first = data[0];
                if (x > {|UGG7001:10|}) throw new ArgumentException();
            }
            """);

        [Fact]
        public Task AClampThatNeverClampsIsNeverTrueAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x > {|UGG7001:5|}) throw new ArgumentException();
                Use();
                int y = {|UGG1001:Math.Min(x, 10)|};
            }
            """);

        [Fact]
        public Task ACoalesceThrowOnANonNullParameterIsNeverTrueAsync() => VerifyAsync("""
            public string M(string p)
            {
                return p ?? throw new ArgumentNullException(nameof(p));
            }
            """);

        [Fact]
        public Task ACoalesceThrowOnANullableParameterIsNeededAsync() => VerifyAsync("""
            public string M(string? p)
            {
                return p ?? throw new ArgumentNullException(nameof(p));
            }
            """);

        [Fact]
        public Task AThrowHelperOnANonNullParameterIsNeverTrueAsync() => VerifyAsync("""
            public void M(string s)
            {
                ArgumentNullException.ThrowIfNull(s);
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
                if (x < 0) throw new ArgumentException();
                Use();
                {|UGG1001:Require(x >= 0)|};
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
                Require(x >= 0);
            }
            """);

        [Fact]
        public Task APowerKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, float b, ref int valid)
            {
                float p = MathF.Pow(a, b);
                {|UGG3103:if (!float.IsFinite(a) || !float.IsFinite(b) || !float.IsFinite(p))|} valid = 0;
            }
            """);

        [Fact]
        public Task AnExponentialKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, ref int valid)
            {
                float e = MathF.Exp(a);
                {|UGG3103:if (!float.IsFinite(a) || !float.IsFinite(e))|} valid = 0;
            }
            """);

        [Fact]
        public Task AMinimumKeepsItsChecksAsync() => VerifyAsync("""
            public void M(float a, float b, ref int valid)
            {
                float m = MathF.Min(a, b);
                {|UGG3103:if (!float.IsFinite(a) || !float.IsFinite(m))|} valid = 0;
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
                        {|UGG2001:if ({|UGG1001:i < 0|})|} throw new InvalidOperationException();
                    }
                }
            }
            """);

        [Fact]
        public Task ACopyWithNoLaterCheckKeepsItsTestAsync() => VerifyAsync("""
            public void M(float a, ref int valid)
            {
                float copy = a;
                {|UGG3103:if (!float.IsFinite(copy))|} valid = 0;
            }
            """);

        [Fact]
        public Task DoubleCheckedLockingKeepsTheInnerTestAsync() => VerifyAsync("""
            private readonly object _lock = new object();
            private object? _instance;

            public object Get()
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null) _instance = new object();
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
                if (_state < 0) throw new InvalidOperationException();
                if (_state < 0) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AGuardAfterAnAwaitKeepsItsFieldTestAsync() => VerifyAsync("""
            private int _f;

            public async System.Threading.Tasks.Task M()
            {
                if (_f < 0) throw new InvalidOperationException();
                await System.Threading.Tasks.Task.Delay({|UGG7001:1|});
                if (_f < 0) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AFieldRetestedAfterACallKeepsItsTestAsync() => VerifyAsync("""
            private int _f;

            public void M()
            {
                if (_f < 0) throw new InvalidOperationException();
                Use();
                if (_f < 0) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AValueWrittenBetweenKeepsItsTestAsync() => VerifyAsync("""
            public void M(int x)
            {
                if (x < 0) throw new ArgumentException();
                int y = x;
                y = Compute();
                if (y < 0) throw new ArgumentException();
            }

            private static int Compute() => Environment.TickCount;
            """);

        [Fact]
        public Task IntegerOverflowIsNotAssumedAwayAsync() => VerifyAsync("""
            public void M(int x)
            {
                int y = x + 1;
                if (y < x) throw new OverflowException();
            }
            """);

        [Fact]
        public Task NaNKeepsTheNegatedOrderedComparisonAsync() => VerifyAsync("""
            public void M(double x)
            {
                if (x < 0) throw new ArgumentException();
                Use();
                if (!(x >= 0)) throw new ArgumentException();
            }
            """);

        // The four shapes of short-circuit order: a part is evaluated in an arm only when no earlier part of its chain decides the result there.
        [Theory]
        [InlineData("value3 is null || value2", false)]
        [InlineData("value2 || value3 is null", true)]
        [InlineData("!(value3 is not null && value2)", false)]
        [InlineData("!(value2 && value3 is not null)", true)]
        public async Task APartAfterThePartThatCoversItIsNotReportedAsync(string condition, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(
                "public int M(object value1, bool value2) { string? value3 = value1 is string value4 ? value4 : null; if (" + condition + ") { return 1; } return 0; }")).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => string.Equals(d.Id, "UGG1003", StringComparison.Ordinal)));
        }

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
                if (x > {|UGG7001:10|} || x > {|UGG7001:5|}) throw new ArgumentException();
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

        [Fact]
        public async Task A64BitLengthPropertyCanExceedIntMaxValueAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public byte[] ReadWhole(string path)
                {
                    using var stream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                    if (stream.Length > int.MaxValue)
                        throw new System.IO.InvalidDataException();
                    var bytes = new byte[(int)stream.Length];
                    stream.ReadExactly(bytes);
                    return bytes;
                }
                """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task ALaterCheckedAdditionThatCanOverflowDoesNotCoverAnEarlierBoundAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public int CheckWindow(int items, int limit, int start, int count)
                {
                    if (items <= 0 || limit <= 0 || start < 0 || count <= 0 || checked(start + count) > limit)
                        throw new ArgumentOutOfRangeException(nameof(items));
                    return items;
                }
                """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task ALaterThrowingClauseDoesNotCoverAnEarlierGuardPartAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public bool SafeCheck(int divisor, string? text)
                {
                    if (divisor == 0 || 10 / divisor >= 5)
                        return false;
                    if (text is null || text.Length >= 3)
                        return false;
                    return true;
                }
                """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        // G5 (ruling 68b0e5ef7): a guard after one that always returns is never reached. 10 / divisor is in [-10, 10] for every non-zero int, so
        // the first guard of the original input always returns; with the exit-equivalence proof (G1) its parts are also covered by the code below
        // (the second guard always returns false too), and the second guard is then judged with the first one removed.
        [Fact]
        public async Task AGuardAfterAGuardThatAlwaysReturnsIsNeverReachedAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public int M(int[] items)
                {
                    if (items.Length >= 0) return 1;
                    if (items.Length < 0) return 2;
                    return 3;
                }
                """)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => d.Id is "UGG1001" && d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("never reached", System.StringComparison.Ordinal));
        }

        [Fact]
        public async Task AFirstGuardThatAlwaysReturnsFalseBeforeASecondThatDoesTooIsCoveredByTheCodeBelowAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public bool SafeCheck(int divisor, string? text)
                {
                    if (divisor == 0 || 10 / divisor >= -100)
                        return false;
                    if (text is null || text.Length >= 0)
                        return false;
                    return true;
                }
                """)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => d.Id is "UGG1002");
        }
    }
}
