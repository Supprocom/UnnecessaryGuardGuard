using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The reason a Class 1 message names must be the fact that proves the part. Here the proof of both parts is that the property
    /// <c>c.G</c> is -1 (every constructor leaves -1 in it), not that <c>c</c> is not null.
    /// </summary>
    public sealed class ReasonTextTests
    {
        private const string Source = "using System;\n"
            + "public static class H { public static int Mix(int x) => x < 0 ? 0 : x; }\n"
            + "public sealed class Chain\n{\n    public readonly int F;\n    public int G { get; }\n\n"
            + "    private Chain(int a, int b) { F = H.Mix(a); G = b; }\n\n    public Chain(int a) : this(a, -1) { }\n}\n\n"
            + "public static class Probe\n{\n"
            + "    public static void A(int a)\n    {\n        var c = new Chain(a);\n        if (c.G > 3) throw new InvalidOperationException();\n    }\n\n"
            + "    public static void B(int a)\n    {\n        var c = new Chain(a);\n        if (c.G < -1) throw new InvalidOperationException();\n    }\n}\n";

        [Fact]
        public async Task TheReasonOfAPartThatReadsAPropertyNamesThePropertyAndItsValueAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            List<Diagnostic> reports = diagnostics.Where(d => d.Id is "UGG1001").ToList();

            Assert.Equal(2, reports.Count);
            foreach (Diagnostic report in reports)
            {
                string message = report.GetMessage(CultureInfo.InvariantCulture);
                Assert.Contains("c.G is -1", message, StringComparison.Ordinal);
                Assert.DoesNotContain("c is not null", message, StringComparison.Ordinal);
            }
        }

        // The length of a value is a fact of its own; nullness is named only when the proof needs it.
        [Theory]
        [InlineData("var a = new int[1]; if (a.Length > 3) throw new InvalidOperationException();", "a.Length is 1", "a is not null")]
        [InlineData("var s = \"a\"; if (s != null && s.Length > 2) throw new InvalidOperationException();", "s.Length is 1", "s is not null")]
        [InlineData("string? t = null; if (t != null && t.Length > 2) throw new InvalidOperationException();", "t is null", "t is not null")]
        public async Task TheLengthClauseStaysAndNullnessIsNamedOnlyWhenTheProofNeedsItAsync(string body, string named, string notNamed)
        {
            string source = "using System;\npublic static class Probe\n{\n    public static void A()\n    {\n        " + body + "\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            List<string> messages = diagnostics.Where(d => d.Id is "UGG1001").Select(d => d.GetMessage(CultureInfo.InvariantCulture)).ToList();

            string message = Assert.Single(messages);
            Assert.Contains(named, message, StringComparison.Ordinal);
            Assert.DoesNotContain(notNamed, message, StringComparison.Ordinal);
        }

        // [draft text] A float class is written so that "positive" cannot be read to include +infinity.
        [Theory]
        [InlineData(FloatClass.NaNBit, "is NaN")]
        [InlineData(FloatClass.NegativeInfinityBit, "is -infinity")]
        [InlineData(FloatClass.NegativeBit, "is finite negative")]
        [InlineData(FloatClass.ZeroBit, "is zero")]
        [InlineData(FloatClass.PositiveBit, "is finite positive")]
        [InlineData(FloatClass.PositiveInfinityBit, "is +infinity")]
        [InlineData(FloatClass.NaNBit | FloatClass.PositiveBit | FloatClass.PositiveInfinityBit, "is NaN or finite positive or +infinity, in [0.5, +infinity]")]
        public void AFloatClassIsWrittenWithoutLettingPositiveIncludeInfinity(int bits, string expected)
        {
            FloatInterval range = bits == (FloatClass.NaNBit | FloatClass.PositiveBit | FloatClass.PositiveInfinityBit)
                ? FloatInterval.Range(0.5, double.PositiveInfinity)
                : FloatInterval.Top;

            Assert.Equal(expected, ProofText.DescribeFloat(FloatClass.FromBits(bits), range));
        }

        [Fact]
        public async Task TheReasonOfAnOperandRestrictedThroughADefinitionNamesItsDerivedFloatClassAsync()
        {
            const string source = """
                using System;
                public static class Probe
                {
                    public static void M(double[] a)
                    {
                        double[] result = new double[a.Length];
                        for (int i = 0; i < a.Length; i++)
                        {
                            double v1 = Math.Tanh(a[i]);
                            if (v1 < 10d) continue;
                            if (v1 >= 0d) continue;
                            result[i] = v1;
                            if (a[i] > 100d) continue;
                        }
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            string message = Assert.Single(diagnostics.Where(d => d.Id is "UGG1001")).GetMessage(CultureInfo.InvariantCulture);

            Assert.Contains("a[i] is NaN", message, StringComparison.Ordinal);
            Assert.DoesNotContain("a has length", message, StringComparison.Ordinal);
        }

        // [draft text] A boolean operand fact is written "is true" or "is false", never "is 1" or "is 0".
        [Theory]
        [InlineData("double v3 = 1.5; if (!double.IsFinite(v3)) throw new InvalidOperationException();", "double.IsFinite(v3) is true", "is 1")]
        [InlineData("int? nn = 5; if (!nn.HasValue) throw new InvalidOperationException();", "nn.HasValue is true", "is 1")]
        [InlineData("double v3 = 1.5; if (double.IsInfinity(v3)) throw new InvalidOperationException();", "double.IsInfinity(v3) is false", "is 0")]
        [InlineData("int? nn = null; if (nn.HasValue) throw new InvalidOperationException();", "nn.HasValue is false", "is 0")]
        public async Task ABooleanOperandReasonSaysIsTrueOrIsFalseRatherThanOneOrZeroAsync(string body, string expected, string forbidden)
        {
            string source = "using System;\npublic static class Probe\n{\n    public static void A()\n    {\n        " + body + "\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            string message = Assert.Single(diagnostics.Where(d => d.Id is "UGG1001")).GetMessage(CultureInfo.InvariantCulture);

            Assert.Contains(expected, message, StringComparison.Ordinal);
            Assert.DoesNotContain(forbidden, message, StringComparison.Ordinal);
        }
    }
}
