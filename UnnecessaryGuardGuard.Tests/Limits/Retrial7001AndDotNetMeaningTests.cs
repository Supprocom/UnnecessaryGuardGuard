using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// Confirmed RET-MB-7001 verdicts (L1 named-constant wording, L2 load-time options/validator refusal bounds, L3 float recursion
    /// reflection bounds) and the Owner's 15 Dec .NET-defined literal meaning rule.
    /// </summary>
    public sealed class Retrial7001AndDotNetMeaningTests
    {
        [Fact]
        public async Task NamedLocalAndFieldConstantsFormatAsTheConstantNameAndValueAsync()
        {
            var diagnostics = await RunAsync("""
                private const int MaximumItems = 16;

                public double SumPrefix(double[] values)
                {
                    const int stepCount = 4;
                    if (values.Length > MaximumItems)
                    {
                        throw new ArgumentOutOfRangeException(nameof(values));
                    }

                    double total = 0;
                    for (int i = 0; i <= stepCount; i++)
                    {
                        total += values[i];
                    }

                    return total;
                }
                """).ConfigureAwait(true);

            var ugg7001 = diagnostics
                .Where(d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal))
                .Select(d => d.GetMessage(CultureInfo.InvariantCulture))
                .OrderBy(m => m, StringComparer.Ordinal)
                .ToArray();

            Assert.Equal(2, ugg7001.Length);
            Assert.Equal(
                "This loop bound is the constant stepCount (4), and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.",
                ugg7001[0]);
            Assert.Equal(
                "This refusal bound is the constant MaximumItems (16). Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.",
                ugg7001[1]);
        }

        [Fact]
        public async Task UnloadedOptionsAndValidatorRefusalLiteralBoundsAreReportedAsync()
        {
            const string source = """
                using System;

                public sealed class ExecutionOptions
                {
                    public const int MaximumCharacters = 65536;
                    public int ScratchBudgetBytes { get; init; }
                    public float RelativeTolerance { get; init; }
                    public int DocumentCharacters { get; init; }

                    public void Validate()
                    {
                        if (!(RelativeTolerance >= 0f && RelativeTolerance <= 1f))
                        {
                            throw new ArgumentOutOfRangeException(nameof(RelativeTolerance));
                        }
                    }
                }

                public static class ExecutionOptionsValidator
                {
                    public static void ValidateRanges(ExecutionOptions options)
                    {
                        if (options.ScratchBudgetBytes < 1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(options));
                        }

                        if (options.DocumentCharacters > ExecutionOptions.MaximumCharacters)
                        {
                            throw new ArgumentOutOfRangeException(nameof(options));
                        }
                    }

                    public static void AtLeastOne(int value)
                    {
                        if (value < 1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(value));
                        }
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var ugg7001 = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal)).ToArray();

            Assert.Equal(4, ugg7001.Length);
            Assert.Contains(
                ugg7001,
                d => d.GetMessage(CultureInfo.InvariantCulture).Contains("This refusal bound is the constant MaximumCharacters (65536)", StringComparison.Ordinal));
        }

        [Fact]
        public async Task RecursiveFloatSteppedComparisonBoundIsReportedAsync()
        {
            var diagnostics = await RunAsync("""
                public static float EvaluateStepped(float value)
                {
                    if (value < 0.5f)
                    {
                        return EvaluateStepped(value + 1f) - MathF.Log(value);
                    }

                    return value;
                }
                """).ConfigureAwait(true);

            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.Equal(
                "This recursion depth bound is the literal 0.5f, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.",
                finding.GetMessage(CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task ReflectionFormulaComparisonBoundIsReportedAsComparisonNotRecursionDepthAsync()
        {
            var diagnostics = await RunAsync("""
                public static float EvaluateReflection(float value)
                {
                    if (value < 0.5f)
                    {
                        return MathF.Log(MathF.PI) - MathF.Log(MathF.Abs(MathF.Sin(MathF.PI * value))) - EvaluateReflection(1f - value);
                    }

                    value -= 1f;
                    return value + 1f;
                }
                """).ConfigureAwait(true);

            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.Equal(
                "This comparison bound is the literal 0.5f, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.",
                finding.GetMessage(CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task ExhaustiveEnumSwitchStatementWithoutDefaultIsInfoAsync()
        {
            const string source = """
                public enum WorkKind
                {
                    Read = 0,
                    Write = 1,
                }

                public static class WorkDispatcher
                {
                    public static void Apply(WorkKind kind, int[] buffer)
                    {
                        switch (kind)
                        {
                            case WorkKind.Read:
                                buffer[0] = buffer[0];
                                break;
                            case WorkKind.Write:
                                buffer[0] = 0;
                                break;
                        }
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var skipFinding = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.SkipWithoutOverride, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, skipFinding.Severity);
        }

        [Fact]
        public async Task DotNetMeaningShape1DirectComparisonWithDotNetReturnDoesNotFireAsync()
        {
            const string source = """
                using System;
                using System.IO;

                public static class ReaderCheck
                {
                    public static void EnsureAtEnd(Stream stream, string text)
                    {
                        if (stream.ReadByte() != -1)
                        {
                            throw new InvalidDataException("Trailing bytes.");
                        }

                        if (text.IndexOf(':') == -1)
                        {
                            throw new FormatException("Missing separator.");
                        }
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }

        [Fact]
        public async Task DotNetMeaningShape2ComparisonThroughLocalFromDotNetReturnDoesNotFireAsync()
        {
            const string source = """
                using System;
                using System.IO;

                public static class LocalReaderCheck
                {
                    public static int ReadFirstByte(Stream stream)
                    {
                        int b = stream.ReadByte();
                        if (b == -1)
                        {
                            throw new EndOfStreamException();
                        }

                        return b;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }

        [Fact]
        public async Task DotNetMeaningShape3ParameterOfOverrideOfDotNetMemberDoesNotFireAsync()
        {
            const string source = """
                using System;
                using System.Buffers;

                public sealed class CustomPool<T> : MemoryPool<T>
                {
                    private readonly IMemoryOwner<T> _defaultOwner;

                    public CustomPool(IMemoryOwner<T> defaultOwner) => _defaultOwner = defaultOwner;

                    public override int MaxBufferSize => int.MaxValue;

                    public override IMemoryOwner<T> Rent(int minBufferSize = -1)
                    {
                        if (minBufferSize < -1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(minBufferSize));
                        }

                        if (minBufferSize == -1)
                        {
                            return _defaultOwner;
                        }

                        return _defaultOwner;
                    }

                    protected override void Dispose(bool disposing)
                    {
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }

        [Fact]
        public async Task DotNetMeaningShape4ValueFlowingIntoDotNetParameterOrPropertyDoesNotFireAsync()
        {
            const string source = """
                using System;
                using System.Threading;
                using System.Threading.Tasks;

                public sealed class ParallelRunner
                {
                    private readonly ParallelOptions _options;

                    public ParallelRunner(int maxConcurrency = -1)
                        : this(enableChecks: true, maxConcurrency)
                    {
                    }

                    private ParallelRunner(bool enableChecks, int maxConcurrency)
                    {
                        if (enableChecks && (maxConcurrency == 0 || maxConcurrency < -1))
                        {
                            throw new ArgumentOutOfRangeException(nameof(maxConcurrency));
                        }

                        _options = new ParallelOptions { MaxDegreeOfParallelism = maxConcurrency };
                    }

                    public ParallelOptions Options => _options;

                    public static bool WaitSlot(SemaphoreSlim gate, int timeoutMs)
                    {
                        if (timeoutMs < -1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(timeoutMs));
                        }

                        return gate.Wait(timeoutMs);
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }

        [Fact]
        public async Task MinusOneComparedWithAnalyzedCodeOwnSentinelStillFiresUgg7001Async()
        {
            const string source = """
                using System;

                public static class OwnSentinel
                {
                    private static int FindSlot(int[] items, int target)
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (items[i] == target)
                            {
                                return i;
                            }
                        }

                        return -1;
                    }

                    public static int RequireSlot(int[] items, int target)
                    {
                        int slot = FindSlot(items, target);
                        if (slot == -1)
                        {
                            throw new InvalidOperationException("Not found.");
                        }

                        return slot;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
        }

        [Fact]
        public async Task MinusOneComparedWithAReturnThatIsNeverMinusOneIsNeverTrueAsync()
        {
            const string source = """
                using System;

                public static class OwnSentinel
                {
                    private static int FindSlot(int[] items, int target)
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (items[i] == target)
                            {
                                return i;
                            }
                        }

                        return 0;
                    }

                    public static int RequireSlot(int[] items, int target)
                    {
                        int slot = FindSlot(items, target);
                        if (slot == -1)
                        {
                            throw new InvalidOperationException("Not found.");
                        }

                        return slot;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            // The return fact of a method with a parameter (FindSlot returns an index or 0, never -1): the comparison is never true, and no Class 7 report is made on a part Class 1 reports.
            Assert.Contains(diagnostics, d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
        }

        [Fact]
        public async Task MinusOneComparedWithPInvokeNativeReturnValueStillFiresUgg7001Async()
        {
            const string source = """
                using System;
                using System.Runtime.InteropServices;

                public static class NativeWrapper
                {
                    [DllImport("libc", EntryPoint = "close")]
                    private static extern int NativeClose(int descriptor);

                    public static void CloseChecked(int descriptor)
                    {
                        int rc = NativeClose(descriptor);
                        if (rc == -1)
                        {
                            throw new InvalidOperationException("close failed.");
                        }
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
        }

        [Fact]
        public async Task MinusOneOnParameterFlowingOnlyToOpaqueDelegateCannotBeToldAndStillFiresUgg7001Async()
        {
            const string source = """
                using System;

                public static class OpaqueSink
                {
                    public static void Configure(int limit, Action<int> apply)
                    {
                        if (limit < -1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(limit));
                        }

                        apply(limit);
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
        }
    }
}
