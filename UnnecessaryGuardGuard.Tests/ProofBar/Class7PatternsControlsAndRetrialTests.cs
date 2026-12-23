using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProofBar
{
    public sealed class Class7PatternsControlsAndRetrialTests
    {
        private const string MustFireClass7Source = """
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            public sealed class Item
            {
                public int Rank { get; init; }
            }

            public static class Class7Controls
            {
                private const int MaxBatch = 256;
                private const double MinFloor = 1e-15;

                public static void RecursivePattern(IReadOnlyList<Item> items)
                {
                    if (items is { Count: > 256 })
                    {
                        throw new InvalidDataException("too many");
                    }
                }

                public static void LinqQuantifierRefusal(IReadOnlyList<Item> items)
                {
                    if (items.Any(item => item.Rank is < 1 or > 3))
                    {
                        throw new InvalidDataException("bad rank");
                    }
                }

                public static void TernaryRefusal(bool wide, int count)
                {
                    if (wide ? count is < 64 or > 4096 : count != 1)
                    {
                        throw new InvalidDataException("bad count");
                    }
                }

                public static void CompoundForLoop(int n, int pages, List<int> sink)
                {
                    for (int i = 0, k = 0; i < n && k < pages * 256; i++, k++)
                    {
                        sink.Add(i);
                    }
                }

                public static double FloorReplace(double x)
                {
                    if (x <= MinFloor)
                    {
                        return MinFloor;
                    }

                    return x;
                }

                public static bool HalfCountCap(IReadOnlyList<Item> items) =>
                    items.Count / 2 <= MaxBatch;
            }
            """;

        private const string RetrialExemptionsSource = """
            using System;
            using System.IO;
            using System.Runtime.Intrinsics;

            public static class RetrialShapes
            {
                private static int BlockWidth => Vector128<float>.Count;
                private static int MaxStringChars => Array.MaxLength;

                public static void CheckEofAndHardwareLimits(Stream stream, Span<bool> valid, string text)
                {
                    if (stream.ReadByte() != -1 || text.Length > MaxStringChars)
                    {
                        throw new InvalidDataException("unexpected trailing bytes");
                    }

                    valid.Slice(0, BlockWidth).Fill(true);
                }

                public static int ComparePairs(int left, int right)
                {
                    if (left < right)
                    {
                        return -1;
                    }

                    if (left > right)
                    {
                        return 1;
                    }

                    return 0;
                }

                public static int DrainStream(Stream stream, byte[] buffer)
                {
                    int total = 0;
                    while (true)
                    {
                        int read = stream.Read(buffer, 0, buffer.Length);
                        if (read == 0)
                        {
                            break;
                        }

                        total += read;
                    }

                    return total;
                }
            }
            """;

        [Fact]
        public async Task Class7PatternsLinqTernaryCompoundLoopsAndQuantityPredicatesEmitUgg7001Async()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, MustFireClass7Source).ConfigureAwait(true);
            var limitLines = diagnostics
                .Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Location.GetLineSpan().StartLinePosition.Line + 1)
                .ToHashSet();

            // Under Overwatch Ruling A (e83504740), bounding constants MaxBatch (used at line 59) and MinFloor (used at line 50) report once at their declarations (lines 13 and 14).
            Assert.Contains(13, limitLines);
            Assert.Contains(14, limitLines);
            Assert.DoesNotContain(18, limitLines); // the check throws at the bound
            Assert.DoesNotContain(26, limitLines); // the check throws at the bound
            Assert.DoesNotContain(34, limitLines); // the check throws at the bound

            // Line 42, `k < pages * 256`: a literal together with a run-time term in a bound is a Warning (CC-1400, the L2 ruling; the 19 Dec Info was interim until a fact separated the twins; Overwatch ruling-2026-12-21-l42).
            Assert.Contains(42, limitLines);
        }

        [Fact]
        public async Task RetrialOptionsValidatorsSimdWidthsFloatStepsEofSentinelsAndComparatorsDoNotRaiseErrorsOrWarningsAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, RetrialExemptionsSource).ConfigureAwait(true);
            var unexpected = diagnostics
                .Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .ToList();

            Assert.Empty(unexpected);
        }
    }
}
