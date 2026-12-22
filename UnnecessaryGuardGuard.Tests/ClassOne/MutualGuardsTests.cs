using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Overwatch verdict, section 5 row 7: no finding may rest on a fact from a guard that is itself reported as removable in the same run,
    /// and of two guards that defend the same case at most one is reported (the one whose removal keeps behaviour while the other stays).
    /// </summary>
    public sealed class MutualGuardsTests
    {
        private static readonly string[] RemovableIds = { "UGG1001", "UGG1002", "UGG2001" };

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ACalleeGuardWhoseParameterFactRestsOnARemovedCallerGuardIsNotReportedAsync(bool callerFirst)
        {
            const string caller = """
                public static double Caller(double d)
                {
                    if (double.IsNaN(d)) throw new InvalidOperationException();
                    if (!double.IsFinite(d * 1.0)) throw new InvalidOperationException();
                    return Callee(d);
                }
                """;
            const string callee = """
                private static double Callee(double x)
                {
                    if (double.IsNaN(x)) return 0.0;
                    return x;
                }
                """;
            string members = callerFirst ? caller + "\n" + callee : callee + "\n" + caller;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var classOne = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").ToList();

            Diagnostic only = Assert.Single(classOne);
            Assert.Equal("UGG1002", only.Id);
            Assert.Contains("double.IsNaN(d)", only.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnOverriddenCallerGuardStaysInForceForItsCalleeProofAsync()
        {
            const string members = """
                public static double Caller(double d)
                {
                    // UGG override: UGG1002
                    // Why: kept deliberately at the entry so the twin proves an unremoved guard still feeds its callee.
                    if (double.IsNaN(d)) throw new InvalidOperationException();
                    if (!double.IsFinite(d * 1.0)) throw new InvalidOperationException();
                    return Callee(d);
                }

                private static double Callee(double x)
                {
                    if (double.IsNaN(x)) return 0.0;
                    return x;
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var classOne = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").ToList();

            Diagnostic only = Assert.Single(classOne);
            Assert.Equal("UGG1001", only.Id);
            Assert.Contains("double.IsNaN(x)", only.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task AReaderGuardWhoseFieldFactRestsOnARemovedConstructorGuardIsNotReportedAsync(bool constructorFirst)
        {
            const string ctor = """
                public C(double d)
                {
                    if (double.IsNaN(d)) throw new InvalidOperationException();
                    if (!double.IsFinite(d * 1.0)) throw new InvalidOperationException();
                    _d = d;
                }
                """;
            const string reader = """
                public double Read()
                {
                    if (double.IsNaN(_d)) return 0.0;
                    return _d;
                }
                """;
            string members = "private readonly double _d;\n" + (constructorFirst ? ctor + "\n" + reader : reader + "\n" + ctor);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var classOne = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").ToList();

            Diagnostic only = Assert.Single(classOne);
            Assert.Equal("UGG1002", only.Id);
            Assert.Contains("double.IsNaN(d)", only.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ACallerGuardWhoseReturnFactRestsOnARemovedCalleeGuardIsNotReportedAsync(bool helperFirst)
        {
            const string helper = """
                private double GetChecked()
                {
                    if (double.IsNaN(_d)) throw new InvalidOperationException();
                    if (!double.IsFinite(_d * 1.0)) throw new InvalidOperationException();
                    return _d;
                }
                """;
            const string caller = """
                public double Use()
                {
                    double v = GetChecked();
                    if (double.IsNaN(v)) return 0.0;
                    return v;
                }
                """;
            string members = "private readonly double _d;\npublic C(double d) => _d = d;\n" + (helperFirst ? helper + "\n" + caller : caller + "\n" + helper);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var classOne = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003").ToList();

            Diagnostic only = Assert.Single(classOne);
            Assert.Equal("UGG1002", only.Id);
            Assert.Contains("double.IsNaN(_d)", only.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ALoopHoistWhoseZeroTripProofRestsOnARemovedCallerGuardIsNotReportedAsync(bool callerFirst)
        {
            const string caller = """
                public static double Caller(double d, int trips)
                {
                    if (double.IsNaN(d)) throw new InvalidOperationException();
                    if (!double.IsFinite(d * 1.0)) throw new InvalidOperationException();
                    return Callee(d, trips);
                }
                """;
            const string callee = """
                private static double Callee(double x, int trips)
                {
                    double total = 0.0;
                    for (int i = 0; i < trips; i++)
                    {
                        if (double.IsNaN(x)) throw new InvalidOperationException();
                        total += x;
                    }

                    return total;
                }
                """;
            string members = callerFirst ? caller + "\n" + callee : callee + "\n" + caller;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var relevant = diagnostics.Where(d => RemovableIds.Contains(d.Id, StringComparer.Ordinal)).ToList();

            Diagnostic only = Assert.Single(relevant);
            Assert.Equal("UGG1002", only.Id);
            Assert.Contains("double.IsNaN(d)", only.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task MutuallyCoveringGuardsReportAtMostOneAndRemovingReportedGuardsKeepsRuntimeBehaviourAsync()
        {
            const string source = """
                using System;

                public static class Sample
                {
                    public static float SumFirstTwo(float[] a)
                    {
                        if (a.Length <= 1) return float.NaN;
                        if (a.Length <= 1) return float.NaN;
                        return a[0] + a[1];
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var removable = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002").ToList();
            Diagnostic reported = Assert.Single(removable);

            var tree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken);
            var root = await tree.GetRootAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var node = root.FindNode(reported.Location.SourceSpan).FirstAncestorOrSelf<Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax>();
            Assert.NotNull(node);
            string edited = root.RemoveNode(node!, SyntaxRemoveOptions.KeepNoTrivia)!.ToFullString();

            foreach (float[] input in new[] { Array.Empty<float>(), new[] { 3f }, new[] { 3f, 4f } })
            {
                float before = InvokeSum(source, input);
                float after = InvokeSum(edited, input);
                Assert.Equal(BitConverter.SingleToInt32Bits(before), BitConverter.SingleToInt32Bits(after));
            }
        }

        private static float InvokeSum(string code, float[] input)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, code);
            using var pe = new MemoryStream();
            var emit = compilation.Emit(pe);
            Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
            var assembly = Assembly.Load(pe.ToArray());
            var method = assembly.GetType("Sample")!.GetMethod("SumFirstTwo", BindingFlags.Public | BindingFlags.Static)!;
            return (float)method.Invoke(null, new object[] { input })!;
        }

        private const string MutualAccumulatorBothGuardsSource = """
            namespace Sample
            {
                internal sealed class WindowAccumulator
                {
                    private readonly long[] _scratch = new long[20];
                    private int _lowest = 14;
                    private int _highest = -1;

                    internal void Record(int slot, long delta)
                    {
                        if (slot < 6 || slot > 12)
                        {
                            return;
                        }

                        _scratch[slot] += delta;
                        if (slot < _lowest)
                        {
                            _lowest = slot;
                        }

                        if (slot + 1 > _highest)
                        {
                            _highest = slot + 1;
                        }
                    }

                    internal long ReadQuotientLike(int divisor)
                    {
                        if (_highest < 0)
                        {
                            return 0L;
                        }

                        int top = _highest + 1;
                        int leading = top;
                        while (leading > _lowest && _scratch[leading] == 0L)
                        {
                            leading--;
                        }

                        int start = leading - 4 < _lowest ? leading - 4 : _lowest;
                        if (start < 0)
                        {
                            start = 0;
                        }

                        long acc = 0L;
                        for (int index = top; index >= start; index--)
                        {
                            acc += _scratch[index] / divisor;
                        }

                        return acc;
                    }
                }

                internal static class Driver
                {
                    internal static long Use(int slot, long delta)
                    {
                        var acc = new WindowAccumulator();
                        if (delta != 0L)
                        {
                            acc.Record(slot, delta);
                        }

                        return acc.ReadQuotientLike(2);
                    }
                }
            }
            """;

        private const string OppositeOrderSource = """
            namespace Sample
            {
                internal sealed class ReversedOrderAccumulator
                {
                    private readonly long[] _scratch = new long[16];
                    private int _highest = -1;

                    internal void Record(int slot, long delta)
                    {
                        if (slot < 6 || slot > 10)
                        {
                            return;
                        }

                        _scratch[slot] += delta;
                        if (slot + 1 > _highest)
                        {
                            _highest = slot + 1;
                        }
                    }

                    internal long ReadTwoPasses()
                    {
                        int cursor = 6;
                        long sum = 0L;
                        for (int pass = 0; pass < 2; pass++)
                        {
                            if (cursor < 0)
                            {
                                cursor = 0;
                            }

                            sum += _scratch[cursor];
                            if (_highest < 0)
                            {
                                return 0L;
                            }

                            cursor = _highest;
                        }

                        return sum;
                    }
                }

                internal static class Driver
                {
                    internal static long Use(int slot, long delta)
                    {
                        var acc = new ReversedOrderAccumulator();
                        if (delta != 0L)
                        {
                            acc.Record(slot, delta);
                        }

                        return acc.ReadTwoPasses();
                    }
                }
            }
            """;

        [Fact]
        public async Task BothGuardsPresentReportsOnlyNeverRunningClampAndKeepsRunningEarlyReturnAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, MutualAccumulatorBothGuardsSource).ConfigureAwait(true);
            var classOne = diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005")
                .Select(d => d.Id + ":" + d.GetMessage(CultureInfo.InvariantCulture))
                .ToArray();

            string single = Assert.Single(classOne);
            Assert.StartsWith("UGG1001:'start < 0' is never true here", single, StringComparison.Ordinal);
        }

        [Fact]
        public async Task WithoutClampReportsNothingOnEarlyReturnAndRemovingBothThrowsOnEmptyAsync()
        {
            string withoutClamp = MutualAccumulatorBothGuardsSource.Replace(
                """
                        if (start < 0)
                        {
                            start = 0;
                        }
            """,
                string.Empty,
                StringComparison.Ordinal);
            Assert.False(string.Equals(MutualAccumulatorBothGuardsSource, withoutClamp, StringComparison.Ordinal));

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, withoutClamp).ConfigureAwait(true);
            var classOne = diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005")
                .ToArray();

            Assert.Empty(classOne);
            Assert.Equal(0L, RunEmptyAccumulator(keepEarlyReturn: true));
            Assert.Throws<IndexOutOfRangeException>(() => RunEmptyAccumulator(keepEarlyReturn: false));
        }

        [Fact]
        public async Task WithoutEarlyReturnReportsNothingOnClampAsync()
        {
            string withoutEarlyReturn = MutualAccumulatorBothGuardsSource.Replace(
                """
                        if (_highest < 0)
                        {
                            return 0L;
                        }
            """,
                string.Empty,
                StringComparison.Ordinal);
            Assert.False(string.Equals(MutualAccumulatorBothGuardsSource, withoutEarlyReturn, StringComparison.Ordinal));

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, withoutEarlyReturn).ConfigureAwait(true);
            var classOne = diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005")
                .ToArray();

            Assert.Empty(classOne);
        }

        [Fact]
        public async Task OppositeSourceOrderReportsEarlierNeverRunningClampAndKeepsLaterRunningExitAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, OppositeOrderSource).ConfigureAwait(true);
            var classOne = diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005")
                .Select(d => d.Id + ":" + d.GetMessage(CultureInfo.InvariantCulture))
                .ToArray();

            string single = Assert.Single(classOne);
            Assert.StartsWith("UGG1001:'cursor < 0' is never true here", single, StringComparison.Ordinal);
        }

        [Fact]
        public void PreWindowEarlyExitRemovedThrowsNegativeIndexOnShortSlice()
        {
            float[] values = { 10f };
            int[] flags = { 0 };
            int[] ring = { 777, 0, 0 };
            int[] outWithGuard = { -1 };

            RunPreWindowKernel(values, flags, window: 3, allowedInvalid: 0, start: 0, limit: 1, ring, outWithGuard, keepGuard: true);
            Assert.Equal(0, outWithGuard[0]);
            Assert.Equal(777, ring[0]);

            Assert.Throws<IndexOutOfRangeException>(() =>
            {
                int[] outWithoutGuard = { -1 };
                RunPreWindowKernel(values, flags, window: 3, allowedInvalid: 0, start: 0, limit: 1, ring, outWithoutGuard, keepGuard: false);
            });
        }

        private static long RunEmptyAccumulator(bool keepEarlyReturn)
        {
            long[] scratch = new long[20];
            int lowest = 14;
            int highest = -1;
            if (keepEarlyReturn && highest < 0)
            {
                return 0L;
            }

            int top = highest + 1;
            int leading = top;
            while (leading > lowest && scratch[leading] == 0L)
            {
                leading--;
            }

            int start = leading - 4 < lowest ? leading - 4 : lowest;
            long acc = 0L;
            for (int index = top; index >= start; index--)
            {
                acc += scratch[index] / 2;
            }

            return acc;
        }

        private static void RunPreWindowKernel(
            ReadOnlySpan<float> values,
            ReadOnlySpan<int> flags,
            int window,
            int allowedInvalid,
            int start,
            int limit,
            Span<int> ring,
            Span<int> outMask,
            bool keepGuard)
        {
            int cursor = start;
            while (cursor < limit && cursor < window - 1)
            {
                outMask[cursor] = 0;
                cursor++;
            }

            if (keepGuard && cursor >= limit)
            {
                return;
            }

            int invalid = 0;
            for (int row = cursor - window + 1; row < limit; row++)
            {
                if (flags[row] == 0)
                {
                    invalid++;
                }
                else
                {
                    ring[0] = float.IsFinite(values[row]) ? row : 0;
                }

                if (row >= cursor)
                {
                    outMask[row] = flags[row] != 0 && invalid <= allowedInvalid ? 1 : 0;
                }
            }
        }
    }
}
