using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    public sealed class SpanIeeeAndLookupFallbackTests
    {
        private const string SpanIeeeSource = """
            using System;
            using System.Threading;

            public static class VectorOps
            {
                public static void Subtract(ReadOnlySpan<float> left, ReadOnlySpan<float> right, Span<float> dest, ref int ok)
                {
                    for (int i = 0; i < dest.Length; i++)
                    {
                        float diff = left[i] - right[i];
                        dest[i] = diff;
                        if (!float.IsFinite(left[i]) || !float.IsFinite(right[i]) || !float.IsFinite(diff))
                        {
                            Interlocked.Exchange(ref ok, 0);
                        }
                    }
                }

                public static void Multiply(ReadOnlySpan<double> left, ReadOnlySpan<double> right, Span<double> dest, ref int ok)
                {
                    for (int i = 0; i < dest.Length; i++)
                    {
                        double prod = left[i] * right[i];
                        dest[i] = prod;
                        if (!double.IsFinite(left[i]) || !double.IsFinite(right[i]) || !double.IsFinite(prod))
                        {
                            Interlocked.Exchange(ref ok, 0);
                        }
                    }
                }

                public static void Divide(ReadOnlySpan<float> left, ReadOnlySpan<float> right, Span<float> dest, ref int ok)
                {
                    for (int i = 0; i < dest.Length; i++)
                    {
                        float quot = left[i] / right[i];
                        dest[i] = quot;
                        if (!float.IsFinite(left[i]) || !float.IsFinite(right[i]) || !float.IsFinite(quot))
                        {
                            Interlocked.Exchange(ref ok, 0);
                        }
                    }
                }
            }
            """;

        private const string UnboundedOverflowClampSource = """
            using System;
            using System.IO;

            public sealed class StepOptions
            {
                public int RequestedSteps { get; init; }

                public void Validate()
                {
                    if (RequestedSteps is < 1 or > 4)
                    {
                        throw new InvalidDataException("Invalid steps.");
                    }
                }
            }

            public sealed class UnboundedPlan
            {
                public UnboundedPlan(int limit, int lanes)
                {
                    if (lanes > 2 && limit < (2 * lanes) - 1)
                    {
                        throw new InvalidDataException("Limit too small.");
                    }

                    EffectiveLimit = Math.Max(limit, 1);
                    Lanes = lanes;
                }

                public int EffectiveLimit { get; }

                public int Lanes { get; }
            }

            public static class Runner
            {
                public static int Pick(StepOptions options, UnboundedPlan plan)
                {
                    options.Validate();
                    if (plan.Lanes <= 2)
                    {
                        throw new InvalidOperationException("Lanes must exceed two.");
                    }

                    return Math.Min(options.RequestedSteps, plan.EffectiveLimit);
                }
            }
            """;

        private const string TryGetValueTernarySource = """
            using System.Collections.Generic;

            public sealed class ItemConfig
            {
                public Dictionary<string, double[]>? Overrides { get; init; }
            }

            public sealed class ItemSpec
            {
                public string Key { get; init; } = "";

                public double[] FallbackWeights { get; init; } = [];
            }

            public static class LookupUser
            {
                public static double[] ResolveWithFallback(ItemConfig config, ItemSpec spec) =>
                    config.Overrides is not null && config.Overrides.TryGetValue(spec.Key, out var weights) ? weights : spec.FallbackWeights;

                public static double[]? ResolveOrNull(Dictionary<string, double[]> map, string key) =>
                    map.TryGetValue(key, out var weights) ? weights : null;

                public static (string? Name, bool Found) ResolveOrDefaultTuple(Dictionary<string, (string? Name, bool Found)> map, string key) =>
                    map.TryGetValue(key, out var entry) ? entry : default;

                public static double[] Memoized(System.Collections.Concurrent.ConcurrentDictionary<string, double[]> cache, string key) =>
                    cache.TryGetValue(key, out var weights) ? weights : cache.GetOrAdd(key, _ => new double[1]);

                public static double[] CallerDefault(Dictionary<string, double[]> map, string key, double[] defaultValue) =>
                    map.TryGetValue(key, out var weights) ? weights : defaultValue;

                public static int[] NoEntries(Dictionary<string, int[]> map, string key) =>
                    map.TryGetValue(key, out var items) ? items : [];

                public static System.IntPtr Handle(Dictionary<string, System.IntPtr> map, string key) =>
                    map.TryGetValue(key, out var handle) ? handle : System.IntPtr.Zero;

                public static int IndexOf(Dictionary<string, int> map, string key) =>
                    map.TryGetValue(key, out var index) ? index : -1;

                public static double[] Computed(Dictionary<string, double[]> map, string key) =>
                    map.TryGetValue(key, out var weights) ? weights : System.Array.Empty<double>();

                public static long MemberOfComputed(Dictionary<string, long> map, string key) =>
                    map.TryGetValue(key, out var limit) ? limit : System.GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
            }
            """;

        [Fact]
        public async Task SpanAddSubtractAndMultiplyReportUgg1002AfterSpanWriteWhileSpanDivideDoesNotAsync()
        {
            var diagnostics = await RunAsync(SpanIeeeSource);
            var class1 = diagnostics
                .Where(d => string.Equals(d.Id, DiagnosticIds.CoveredByLaterCheck, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning)
                .ToArray();
            Assert.Equal(4, class1.Length);
            Assert.All(class1, d => Assert.True(d.Location.GetLineSpan().StartLinePosition.Line + 1 < 35));
            Assert.DoesNotContain(
                diagnostics,
                d => (d.Id.StartsWith("UGG1", StringComparison.Ordinal) || d.Id.StartsWith("UGG2", StringComparison.Ordinal))
                    && d.Location.GetLineSpan().StartLinePosition.Line + 1 >= 35);
        }

        [Fact]
        public async Task UncheckedOverflowingConstructorConditionDoesNotFalselyReportUgg1001Async()
        {
            var diagnostics = await RunAsync(UnboundedOverflowClampSource);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.NeverFires, StringComparison.Ordinal));
        }

        [Fact]
        public async Task TryGetValueTernaryWithNonDefaultFallbackReportsUgg3103WhileNullOrDefaultDoesNotAsync()
        {
            var diagnostics = await RunAsync(TryGetValueTernarySource);
            // CC-0289: non-zero/non-default lookup fallback (spec.FallbackWeights) is a proven Warning replace, while null/default/0 fallbacks are not Warnings.
            var replaces = diagnostics
                .Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning)
                .ToArray();
            Assert.True(replaces.Length == 1, string.Join("\n", diagnostics.Select(d => d.Id + " " + d.Severity + " line " + (d.Location.GetLineSpan().StartLinePosition.Line + 1) + " " + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))));
            int line = replaces[0].Location.GetLineSpan().StartLinePosition.Line + 1;
            Assert.Equal(18, line);
        }

        private static async Task<Diagnostic[]> RunAsync(string source)
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var all = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(false);
            return all.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).ToArray();
        }
    }
}
