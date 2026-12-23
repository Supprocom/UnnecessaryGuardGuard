using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class Class7MustFireRulesTests
    {
        private static async Task<Diagnostic[]> LimitFindingsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .ToArray();
        }

        // The owner-approved role word of a loop step (Overwatch 16253d0fe): the declaration of a constant used as a loop step; the rest is the approved text of the other roles.
        private const string StepText = "This loop step is the constant Divisor (4). Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.";

        // Correction (Overwatch ruling-2026-12-21-class7step): the old Assert.Single predates the step rule. The `limit / Divisor` bound has the same constant that
        // `scale *= Divisor` applies to the compared variable, so the bound has no finding of its own and the constant is reported once, at its declaration (line 5):
        // a loop step is a literal limit (owner, 15 Dec 12:02:10Z). Two Warnings: the 4096 and Divisor's declaration.
        [Fact]
        public async Task LoopBoundWithoutIndexingCompositeDivideLoopBoundAndBitWidthReportUgg7001WhileZeroDoesNotAsync()
        {
            const string mustFire = """
                using System;

                public static class RetryRunner
                {
                    private const int Divisor = 4;

                    public static int Spin(Func<int?> probe, ulong limit)
                    {
                        for (var tries = 0; tries < 4096; tries++)
                        {
                            if (probe() is { } hit)
                            {
                                return hit;
                            }
                        }

                        var scale = 1UL;
                        while (scale <= limit / Divisor)
                        {
                            scale *= Divisor;
                        }

                        return (int)scale;
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Equal(2, hits.Length);
            Assert.Contains(hits, h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 5);
            Assert.DoesNotContain(hits, h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 18);
            Assert.Equal(StepText, hits.Single(h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 5).GetMessage(System.Globalization.CultureInfo.InvariantCulture));

            const string zeroAndBitWidth = """
                using System.Collections.Generic;

                public static class BitScan
                {
                    public static int Scan(List<int> items, uint mask)
                    {
                        int total = 0;
                        for (int i = items.Count - 1; i >= 0; i--)
                        {
                            total += items[i];
                        }

                        for (int bit = 0; bit < 32; bit++)
                        {
                            if (((mask >> bit) & 1U) != 0U)
                            {
                                total++;
                            }
                        }

                        return total;
                    }
                }
                """;
            Assert.Single(await LimitFindingsAsync(zeroAndBitWidth).ConfigureAwait(true));
        }

        [Fact]
        public async Task StandaloneTaskDelayThreadSleepAndInlineTimeSpanReportUgg7001WhileZeroAndDotNetInfiniteDoNotAsync()
        {
            const string mustFire = """
                using System;
                using System.Threading;
                using System.Threading.Tasks;

                public static class Pauses
                {
                    private static void Schedule(TimeSpan window) { _ = window; }

                    public static async Task WaitAllAsync()
                    {
                        await Task.Delay(250);
                        Thread.Sleep(50);
                        Schedule(TimeSpan.FromSeconds(600));
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Equal(3, hits.Length);

            const string mustNotFire = """
                using System.Threading;
                using System.Threading.Tasks;

                public static class InfiniteOrZeroPauses
                {
                    public static async Task YieldOrWaitForeverAsync()
                    {
                        Thread.Sleep(0);
                        Thread.Sleep(-1);
                        Thread.Sleep(Timeout.Infinite);
                        await Task.Delay(Timeout.InfiniteTimeSpan);
                    }
                }
                """;
            Assert.Empty(await LimitFindingsAsync(mustNotFire).ConfigureAwait(true));

            // Task.Delay(0): its page has no sentence that gives 0 a meaning (read 19 Dec 2026), so it is a finding like any other undocumented zero timeout.
            Assert.Single(await LimitFindingsAsync("using System.Threading.Tasks;\npublic static class D { public static Task Yield() => Task.Delay(0); }\n").ConfigureAwait(true));
        }

        [Fact]
        public async Task ExplicitArraySizeStackAllocAndBclBufferCapacityReportUgg7001WhileZeroAndStringTablesDoNotAsync()
        {
            const string mustFire = """
                using System;
                using System.IO;
                using System.Text;

                public static class Buffers
                {
                    public static int ReadScratch(Stream stream)
                    {
                        Span<byte> scratch = stackalloc byte[256];
                        var table = new double[512];
                        using var reader = new StreamReader(stream, Encoding.UTF8, true, 64 * 1024);
                        return scratch.Length + table.Length + reader.Peek();
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Equal(3, hits.Length);

            const string mustNotFire = """
                using System;
                using System.Collections.Generic;

                public static class FixedTables
                {
                    public static readonly IReadOnlyList<string> Names = Array.AsReadOnly(new[] { "alpha", "beta", "gamma" });

                    public static byte[] EmptyBytes() => new byte[0];
                }
                """;
            Assert.Empty(await LimitFindingsAsync(mustNotFire).ConfigureAwait(true));
        }

        [Fact]
        public async Task LoadTimeConfigurationRefusalLiteralBoundsReportUgg7001Async()
        {
            const string mustFire = """
                using System;
                using System.IO;
                using System.Text.Json;

                public sealed class SearchConfig
                {
                    public int MinDepth { get; init; }
                    public int MaxDepth { get; init; } = 6;

                    public static SearchConfig? Load(string json) => JsonSerializer.Deserialize<SearchConfig>(json);

                    public bool IsValid()
                    {
                        if (MinDepth < 0 || MaxDepth < MinDepth || MaxDepth > 8)
                        {
                            return false;
                        }

                        return true;
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Single(hits);
        }

        [Fact]
        public async Task ABoundWhoseConstantDiffersFromTheStepKeepsItsOwnWarningAndTheStepConstantIsReportedAtItsDeclarationAsync()
        {
            // Overwatch ruling-2026-12-21-class7step: `scale <= limit / 8` with `scale *= Divisor` (Divisor = 4): the 8 is a real cap, so the bound Warning of 24e8aea stands,
            // and the step constant gets its Warning at the declaration.
            const string twin = """
                public static class Doubling
                {
                    private const int Divisor = 4;

                    public static int Grow(ulong limit)
                    {
                        var scale = 1UL;
                        while (scale <= limit / 8)
                        {
                            scale *= Divisor;
                        }

                        return (int)scale;
                    }
                }
                """;
            var hits = await LimitFindingsAsync(twin).ConfigureAwait(true);
            var lines = hits.Select(h => h.Location.GetLineSpan().StartLinePosition.Line + 1).OrderBy(line => line).ToArray();
            Assert.Equal(2, lines.Length);
            Assert.Equal(3, lines[0]);
            Assert.Equal(8, lines[1]);
            Assert.Equal(StepText, hits.Single(h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 3).GetMessage(System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal(
                "This bound combines the literal 8 with limit; consider writing it from its source, configuration, or an override.",
                hits.Single(h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 8).GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task AConstantUsedOnlyAsALoopStepIsReportedAtItsDeclarationWithTheStepRoleAsync()
        {
            const string stepOnly = """
                public static class Doubling
                {
                    private const int Divisor = 4;

                    public static int Grow(ulong limit, int rounds)
                    {
                        var scale = 1UL;
                        for (var round = 0; round < rounds; round++)
                        {
                            scale *= Divisor;
                        }

                        return (int)scale;
                    }
                }
                """;
            var hits = await LimitFindingsAsync(stepOnly).ConfigureAwait(true);
            Assert.Equal(StepText, hits.Single(h => h.Location.GetLineSpan().StartLinePosition.Line + 1 == 3).GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task OrderingComparisonsInSkipRelationalSwitchLinqWhereAndShiftWidthReportUgg7001Async()
        {
            const string mustFire = """
                using System.Collections.Generic;
                using System.Linq;

                public static class Gates
                {
                    private const int MaxBatch = 256;

                    public static int Bucket(ulong size) => size switch
                    {
                        < 4UL => 0,
                        _ => 1,
                    };

                    public static bool WithinBatch(int count, IEnumerable<string> parts)
                    {
                        if (count > 4096)
                        {
                            return false;
                        }

                        bool small = count <= MaxBatch;
                        return !small || parts.Where(p => p.Length > 1).Any();
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Equal(4, hits.Length);

            const string shiftWidth = """
                public static class WideShift
                {
                    public static void ShiftRightJam128(ulong hi, ulong lo, int d, out ulong rhi, out ulong rlo)
                    {
                        if (d <= 0) { rhi = hi; rlo = lo; return; }
                        if (d >= 128) { rhi = 0UL; rlo = (hi | lo) != 0UL ? 1UL : 0UL; return; }
                        if (d >= 64)
                        {
                            int k = d - 64;
                            ulong lost = lo | (hi & ((1UL << k) - 1UL));
                            rhi = 0UL;
                            rlo = (hi >> k) | (lost != 0UL ? 1UL : 0UL);
                            return;
                        }

                        ulong lost2 = lo & ((1UL << d) - 1UL);
                        rhi = hi >> d;
                        rlo = (lo >> d) | (hi << (64 - d)) | (lost2 != 0UL ? 1UL : 0UL);
                    }
                }
                """;
            Assert.Equal(2, (await LimitFindingsAsync(shiftWidth).ConfigureAwait(true)).Length);
        }

        [Fact]
        public async Task BareIntegerIdentityLiteralsInEqualityAndSwitchReportUgg7001WhileZeroAndDotNetSentinelDoNotAsync()
        {
            const string mustFire = """
                public static class Selectors
                {
                    public static bool IsPair(int arity) => arity == 2;

                    public static long Weight(int opcode, long rows) => opcode switch
                    {
                        44 or 47 => rows,
                        _ => 0,
                    };
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.True(hits.Length >= 2);

            const string mustNotFire = """
                using System.IO;

                public static class CleanChecks
                {
                    public static bool AtEndOrZero(Stream s, int count) => count == 0 || s.ReadByte() == -1;
                }
                """;
            Assert.Empty(await LimitFindingsAsync(mustNotFire).ConfigureAwait(true));
        }

        [Fact]
        public async Task HardcodedCoalesceDefaultsOptionalNumericDefaultsAndNullableBoolFlagDefaultsReportClass7Async()
        {
            const string mustFire = """
                using System;

                public sealed class RawYaml
                {
                    public int? Cap { get; init; }
                    public double[]? Grid { get; init; }
                    public bool? IncludeExpensive { get; init; }
                }

                public static class Resolver
                {
                    public static (int Cap, double[] Grid, bool Exclude) Resolve(RawYaml yaml, int retries = 3)
                    {
                        int cap = yaml.Cap ?? 256;
                        double[] grid = yaml.Grid ?? [0.05, 0.10];
                        bool exclude = yaml.IncludeExpensive != true;
                        return (cap + retries, grid, exclude);
                    }
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Equal(4, hits.Length);

            const string mustNotFire = """
                using System;
                using System.Threading.Tasks;

                public static class CleanDefaults
                {
                    public static ParallelOptions BuildParallel(int degree = -1, int offset = 0, TimeSpan wait = default)
                    {
                        _ = offset;
                        _ = wait;
                        return new ParallelOptions { MaxDegreeOfParallelism = degree };
                    }
                }
                """;
            // `offset = 0` is a chosen default and fires (owner, 15 Dec 12:02:10Z: write the source, make it configurable, or override it); `-1` is .NET's and `= default` names no number.
            Assert.Single(await LimitFindingsAsync(mustNotFire).ConfigureAwait(true));
        }

        [Fact]
        public async Task SteppedClampWindowReportsUgg7001WhilePureArithmeticOperandsDoNotAsync()
        {
            const string mustFire = """
                using System;

                public static class Chunker
                {
                    public const int ChunkSize = 16;

                    public static ulong NextEnd(ulong offset, ulong total) => Math.Min(offset + (ulong)ChunkSize, total);
                }
                """;
            var hits = await LimitFindingsAsync(mustFire).ConfigureAwait(true);
            Assert.Single(hits);

            const string mustNotFire = """
                public static class Operands
                {
                    private const double SecondsPerDay = 86_400.0;

                    public static double ToDays(double seconds) => seconds / SecondsPerDay;

                    public static ulong Mix(ulong value)
                    {
                        ulong h = value + 0x9E3779B97F4A7C15UL;
                        return (h ^ (h >> 30)) * 0xBF58476D1CE4E5B9UL;
                    }
                }
                """;
            Assert.Empty(await LimitFindingsAsync(mustNotFire).ConfigureAwait(true));
        }

        private const string GuardCoveredByTheCodeBelow = """
            using System.Collections.Generic;
            using System.Linq;

            public static class Gates
            {
                private const int MaxBatch = 256;

                public static bool WithinBatch(int count, IEnumerable<string> parts)
                {
                    OVERRIDE
                    if (count > 4096)
                    {
                        return false;
                    }

                    bool small = count <= MaxBatch;
                    return small && parts.Where(p => p.Length > 1).Any();
                }
            }
            """;

        // Overwatch ruling 20 Dec (ruling-2026-12-20-1002vs7001.md): a guard proven unnecessary (UGG1002: for count > 4096 the code below returns false too)
        // gets no separate UGG7001 on its literal; the same literal is a live limit again when that UGG1002 is overridden.
        [Fact]
        public async Task AGuardTheCodeBelowCoversIsUgg1002AndItsLiteralHasNoUgg7001Async()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), GuardCoveredByTheCodeBelow.Replace("OVERRIDE", string.Empty, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Contains(all, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal) && d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("count > 4096", StringComparison.Ordinal));
            Assert.DoesNotContain(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("4096", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AnOverriddenUgg1002LeavesItsLiteralALiveLimitAsync()
        {
            string source = GuardCoveredByTheCodeBelow.Replace("OVERRIDE", "// UGG override: UGG1002\n        // Why: the check stays next to the limit it documents.", StringComparison.Ordinal);
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(all, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
            Assert.Contains(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal) && d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("4096", StringComparison.Ordinal));
        }
    }
}
