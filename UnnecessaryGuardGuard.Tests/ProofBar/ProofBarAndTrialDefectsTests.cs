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

        [Fact]
        public async Task NameOnlyNonBclTimeoutAndDialCutContractsEmitInfoWordedConsiderEvenWithWarningsAsErrorsAsync()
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
            var info = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, info.Severity);
            Assert.Contains("consider", info.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }
    }
}
