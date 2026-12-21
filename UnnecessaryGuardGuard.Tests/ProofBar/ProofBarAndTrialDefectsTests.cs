using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProofBar
{
    public sealed class ProofBarAndTrialDefectsTests
    {
        [Fact]
        public async Task Defect1MutatingBoolTryMethodIsNotHoistedOutOfLoopAsync()
        {
            const string Source = """
                using System;
                using System.Threading;

                public sealed class Lease
                {
                    private int _leases;

                    public bool TryAcquire() => Interlocked.Increment(ref _leases) > 0;
                }

                public static class Worker
                {
                    public static void Run(Lease root)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if (!root.TryAcquire())
                            {
                                throw new InvalidOperationException("expired");
                            }
                        }
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LoopInvariant, StringComparison.Ordinal));
        }

        [Fact]
        public async Task Defect2Option2ANonPackablePublicAndIvtInternalEmitUgg1004InfoWhileClosedInternalEmitsErrorAsync()
        {
            const string Source = """
                using System;
                using System.Runtime.CompilerServices;

                [assembly: InternalsVisibleTo("FriendAssembly")]

                public static class Policy
                {
                    public static bool PublicEntry(int value)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(value);
                        return (value & 1) == 0;
                    }

                    internal static bool FriendEntry(int value)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(value);
                        return (value & 1) == 0;
                    }

                    private static bool PrivateEntry(int value)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(value);
                        return (value & 1) == 0;
                    }

                    internal static bool Callers(int index)
                    {
                        int nonNegative = index & int.MaxValue;
                        return PublicEntry(nonNegative) ^ FriendEntry(nonNegative) ^ PrivateEntry(nonNegative);
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            var ugg1001 = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Error, ugg1001.Severity);

            var ugg1004 = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal)).ToList();
            Assert.Equal(2, ugg1004.Count);
            Assert.All(ugg1004, d =>
            {
                Assert.Equal(DiagnosticSeverity.Info, d.Severity);
                Assert.Contains("consider if", d.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            });
        }

        [Fact]
        public async Task Defect3WholeBranchComparisonDistinguishesDifferentPreReturnWritesAndCatchesIdenticalOnesAsync()
        {
            const string Source = """
                public static class Shifter
                {
                    public static void DifferentOutWrites(ulong hi, ulong lo, int shift, out ulong outHi, out ulong outLo)
                    {
                        if (shift >= 128)
                        {
                            outHi = 0UL;
                            outLo = (hi | lo) != 0UL ? 1UL : 0UL;
                            return;
                        }

                        if (shift >= 64)
                        {
                            int k = shift - 64;
                            outHi = 0UL;
                            outLo = hi >> k;
                            return;
                        }

                        outHi = hi;
                        outLo = lo;
                    }

                    public static void IdenticalOutWrites(int shift, out ulong outHi, out ulong outLo)
                    {
                        if (shift >= 128)
                        {
                            outHi = 0UL;
                            outLo = 1UL;
                            return;
                        }

                        if (shift >= 64)
                        {
                            outHi = 0UL;
                            outLo = 1UL;
                            return;
                        }

                        outHi = 2UL;
                        outLo = 3UL;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            var redundant = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.CoveredByLaterCheck, StringComparison.Ordinal));
            int line = redundant.Location.GetLineSpan().StartLinePosition.Line + 1;
            Assert.True(line > 20, "Expected UGG1002 only on IdenticalOutWrites, not DifferentOutWrites.");
        }

        [Fact]
        public async Task Defect4RefusalComparisonDistinguishesParameterNamesAndMessagesAsync()
        {
            const string Source = """
                using System;

                public static class Planner
                {
                    public static int DifferentParameterNames(int count, int width)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
                        if (width <= 0 || width > count)
                        {
                            throw new ArgumentOutOfRangeException(nameof(width));
                        }

                        return count - width + 1;
                    }

                    public static int SameParameterName(int count)
                    {
                        if (count <= 0)
                        {
                            throw new ArgumentOutOfRangeException(nameof(count));
                        }

                        if (count < 2)
                        {
                            throw new ArgumentOutOfRangeException(nameof(count));
                        }

                        return count;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { IsPackable = true }, null, Source).ConfigureAwait(true);
            var redundant = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.CoveredByLaterCheck, StringComparison.Ordinal));
            int line = redundant.Location.GetLineSpan().StartLinePosition.Line + 1;
            Assert.True(line > 15, "Expected UGG1002 only on SameParameterName, not DifferentParameterNames.");
        }

        [Fact]
        public async Task Defect5UnsignedAndNativeUintAboveLongMaxValueArePossibleWhileSignedLongIsNeverTrueAsync()
        {
            const string Source = """
                using System;

                public static class Bounds
                {
                    public static long FromUInt64(ulong length)
                    {
                        if (length > long.MaxValue)
                        {
                            throw new OverflowException();
                        }

                        return (long)length;
                    }

                    public static long FromNUInt(nuint length)
                    {
                        if (length > long.MaxValue)
                        {
                            throw new OverflowException();
                        }

                        return (long)length;
                    }

                    public static long FromInt64(long length)
                    {
                        if (length > long.MaxValue)
                        {
                            throw new OverflowException();
                        }

                        return length;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { IsPackable = true }, null, Source).ConfigureAwait(true);
            var neverTrue = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
            int line = neverTrue.Location.GetLineSpan().StartLinePosition.Line + 1;
            Assert.True(line > 24, "Expected UGG1001 only on signed long > long.MaxValue.");
        }

        [Fact]
        public async Task DefaultTimeSpanForwardedToTimeoutParameterAndAsyncBoolFalseReturnDoNotFireAsync()
        {
            const string Source = """
                using System;
                using System.Threading.Tasks;

                public sealed class Monitor
                {
                    public bool Check(int id, TimeSpan timeout = default) => IsGone(id, timeout);

                    public bool IsGone(int id, TimeSpan timeout = default) => id < 0 && timeout > TimeSpan.Zero;

                    public async Task<bool> ValidateAsync(int value)
                    {
                        await Task.Yield();
                        if (value < 0)
                        {
                            return false;
                        }

                        return true;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { IsPackable = true }, null, Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralParameterDefaultBound, StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.ReplaceWithoutOverride, StringComparison.Ordinal));
        }

        // Correction (Overwatch ruling 21 Dec (retry, option b), ruling-2026-12-21-retryb.md, and the owner's rule of 20 Dec: "No rulings can ever be based on a name").
        // This test used to expect an Info worded "consider" for Send(500), because the parameter of a method of the analysed code is called timeoutTicks.
        // A name makes nothing a timeout; the literal is only an argument of a method that bounds and decides nothing, so it is no finding, with or without
        // warnings as errors. Old output: UGG7001 Info with "consider". New output: only the UGG0001 summary.
        [Fact]
        public async Task ANameOnlyTimeoutParameterOfAnalysedCodeIsNoFindingEvenWithWarningsAsErrorsAsync()
        {
            const string Source = """
                public static class CustomService
                {
                    public static void Send(int timeoutTicks) { }

                    public static void Run()
                    {
                        Send(500);
                    }
                }
                """;

            var options = HarnessOptions.Default with { TreatWarningsAsErrors = true };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
        }

        private const string SectionEProofBarSource = """
            using System;
            using System.Collections.Generic;

            public enum NodeKind { Input, Constant, Operation }
            public readonly record struct Shape(int Rows, int Cols);

            public static class Algorithms
            {
                public static float Reflect(float x) => x < 0.5f ? 1f - Reflect(1f - x) : x;

                public static int CountComponents(int count)
                {
                    var visited = new bool[count];
                    var components = 0;
                    for (int i = 0; i < count; i++)
                    {
                        if (visited[i]) continue;
                        visited[i] = true;
                        components++;
                    }
                    return components;
                }

                public static Shape ResolveShape(NodeKind kind, int rows, int cols)
                {
                    switch (kind)
                    {
                        case NodeKind.Input: return new Shape(rows == 0 ? 1 : rows, cols);
                        default: return new Shape(rows, cols);
                    }
                }

                public static int ExhaustiveCount(NodeKind kind, int n) => kind switch
                {
                    NodeKind.Input or NodeKind.Constant => 1,
                    NodeKind.Operation => n - 1,
                    _ => 0,
                };

                public static double Expm1Saturation(double x)
                {
                    if (x < -38.816242111356935d) return -1d;
                    return Math.Exp(x) - 1d;
                }

                public static long ReachableTail(int length, int offset) =>
                    length - (offset > 0 ? (long)offset : 0L);

                public static IEnumerable<int> GeneratePairs(int n)
                {
                    int cur = 0;
                    while (true)
                    {
                        yield return cur;
                        cur++;
                        if (cur >= n) yield break;
                    }
                }

                public static float[] Converge(float[] values, out bool converged)
                {
                    var work = (float[])values.Clone();
                    converged = false;
                    for (int step = 0; step < work.Length; step++)
                    {
                        if (work[step] == 0f) { converged = true; break; }
                    }
                    return work;
                }

                public static void TwoPassSort(ReadOnlySpan<float> keys, Span<int> indices, int count, int runWidth)
                {
                    for (int i = 0; i < count; i++) indices[i] = i;
                    if (count <= runWidth) return;
                    indices[0] = keys[0] > 0f ? indices[0] : 0;
                }
            }
            """;

        [Fact]
        public async Task ReflectionRecursionDoesNotRaiseRecursionDepthLimitErrorAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { IsPackable = true }, null, SectionEProofBarSource).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics, d =>
                string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal)
                && d.GetMessage(CultureInfo.InvariantCulture).Contains("0.5f", StringComparison.Ordinal));
            Assert.True(hit.Severity >= DiagnosticSeverity.Warning);
            Assert.DoesNotContain("recursion depth", hit.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task SectionEProofBarUnprovenClass3ShapesDoNotRaiseWarningsWhileExhaustiveEnumDefaultIsInfoAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { IsPackable = true }, null, SectionEProofBarSource).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.DropWithoutOverride, StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.ClampWithoutOverride, StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.SkipWithoutOverride, StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);

            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.ReplaceWithoutOverride, StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning);
            var replaceInfos = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.ReplaceWithoutOverride, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info
                && SectionEProofBarSource.AsSpan(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length).ToString().Contains("_ => 0", StringComparison.Ordinal)).ToList();
            var exhaustiveReplace = Assert.Single(replaceInfos);
            Assert.Contains("_ => 0", SectionEProofBarSource.AsSpan(exhaustiveReplace.Location.SourceSpan.Start, exhaustiveReplace.Location.SourceSpan.Length).ToString(), StringComparison.Ordinal);
        }
    }
}
