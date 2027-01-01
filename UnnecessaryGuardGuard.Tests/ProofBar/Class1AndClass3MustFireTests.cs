using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ProofBar
{
    public sealed class Class1AndClass3MustFireTests
    {
        private const string ValidityMaskSource = """
            using System;

            public static class VectorOps
            {
                public static void Subtract(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Span<double> result, Span<bool> valid)
                {
                    for (int i = 0; i < result.Length; i++)
                    {
                        if (!double.IsFinite(a[i]) || !double.IsFinite(b[i])) { valid[i] = false; continue; }
                        double value = a[i] - b[i];
                        valid[i] = double.IsFinite(value);
                        result[i] = value;
                    }
                }

                public static void Divide(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Span<double> result, Span<bool> valid)
                {
                    for (int i = 0; i < result.Length; i++)
                    {
                        if (!double.IsFinite(a[i]) || !double.IsFinite(b[i])) { valid[i] = false; continue; }
                        double value = a[i] / b[i];
                        valid[i] = double.IsFinite(value);
                        result[i] = value;
                    }
                }

                public static void UnboundedResult(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Span<double> result, Span<bool> valid)
                {
                    for (int i = 0; i < a.Length; i++)
                    {
                        if (!double.IsFinite(a[i]) || !double.IsFinite(b[i])) { valid[i] = false; continue; }
                        double value = a[i] - b[i];
                        valid[i] = double.IsFinite(value);
                        result[i] = value;
                    }
                }
            }
            """;

        private const string Class3MustFireSource = """
            using System;
            using System.Collections.Generic;

            public sealed class JoinSettings
            {
                public int Parts { get; init; }
            }

            public sealed class Row
            {
                public int Group { get; init; }
                public double Score { get; init; }
            }

            public enum NodeKind
            {
                First,
                Second,
            }

            public sealed class Node
            {
                public int Terminal { get; init; }
                public NodeKind Kind { get; init; }
            }

            public static class Narrowings
            {
                public static bool CatchReturnsFalse()
                {
                    try { GC.KeepAlive(typeof(Narrowings)); return true; }
                    catch (InvalidOperationException) { return false; }
                }

                public static void CatchContinues(IEnumerable<int> items)
                {
                    foreach (int item in items)
                    {
                        try { GC.KeepAlive(item); }
                        catch (OverflowException) { continue; }
                    }
                }

                public static int ClampToSetting(int requestedParts, JoinSettings join) =>
                    Math.Min(requestedParts, join.Parts);

                public static int BestPerGroup(Row[] rows)
                {
                    var best = new Dictionary<int, int>();
                    for (int i = 0; i < rows.Length; i++)
                    {
                        int g = rows[i].Group;
                        if (!best.TryGetValue(g, out int held) || rows[i].Score > rows[held].Score)
                        {
                            best[g] = i;
                        }
                    }

                    return best.Count;
                }

                public static int PruneTail(int[] a, int[] b)
                {
                    if (a.Length < 2)
                    {
                        return -1;
                    }

                    int k = a.Length - 2;
                    return a[k] == a[k + 1] && b[k] == b[k + 1] ? k : -1;
                }

                public static bool Admit(Node left, Node right)
                {
                    if (left.Kind != NodeKind.First)
                    {
                        return false;
                    }

                    if (left.Terminal == right.Terminal)
                    {
                        return false;
                    }

                    return left.Terminal > right.Terminal;
                }

                private static int _compared;

                // The twin of Admit: the code a check bypasses also counts, so it is more than the answer.
                public static bool AdmitCounted(Node left, Node right)
                {
                    if (left.Kind != NodeKind.First)
                    {
                        return false;
                    }

                    if (left.Terminal == right.Terminal)
                    {
                        return false;
                    }

                    _compared++;
                    return left.Terminal > right.Terminal;
                }
            }
            """;

        [Fact]
        public async Task SubtractValidityMaskGuardCoveredByResultIsFiniteEmitsUgg1002WhileDivideAndUnboundedDoNotAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, ValidityMaskSource).ConfigureAwait(true);
            var classOneErrors = diagnostics
                .Where(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning)
                .ToList();

            Assert.NotEmpty(classOneErrors);
            Assert.All(classOneErrors, d =>
            {
                Assert.Equal(DiagnosticIds.CoveredByLaterCheck, d.Id);
                Assert.Equal(9, d.Location.GetLineSpan().StartLinePosition.Line + 1);
            });
        }

        [Fact]
        public async Task Class3MustFireShapesEmitExpectedWarningsAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Class3MustFireSource).ConfigureAwait(true);
            var warnings = diagnostics.Where(d => d.Severity >= DiagnosticSeverity.Warning).ToList();

            var infos = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Info).ToList();

            // A catch that only leaves (return false, continue) is a proven silent loss: a Warning (swallow ruling, 21 Dec; CC-0254 and CC-0319, recorded verdict RIGHT).
            Assert.Equal(2, warnings.Count(d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal)));
            Assert.DoesNotContain(infos, d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal));
            // Admit only answers yes or no, so its checks are no narrowing (CC-0324). Its twin counts in the bypassed code: two silent skips.
            Assert.Equal(2, warnings.Count(d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal)));
            Assert.DoesNotContain(infos, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.Single(infos, d => string.Equals(d.Id, "UGG3104", StringComparison.Ordinal));
            Assert.Single(infos, d => string.Equals(d.Id, "UGG3002", StringComparison.Ordinal));
            Assert.Equal(2, infos.Count(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)));
        }
    }
}
