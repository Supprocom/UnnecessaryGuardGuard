using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>The contested findings ruled real that had no case of their own.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesContestedTests
    {
        private const string Source1770 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1770
            {
                // Contested entry MB-1: constants and steps of a ported algorithm.
                internal static class Kernels
                {
                    // BEGIN_CITED
                    internal static double Kernel(double mantissa, int quadrant)
                    {
                        if (mantissa < 0.70710678118654752440d) mantissa *= 2.0;   // <- MUST-FIRE here
                        for (int i = 0; i < 3; i++) mantissa = 0.5 * (mantissa + 2.0 / mantissa);   // <- MUST-FIRE here
                        switch (quadrant & 3)
                        {
                            case 2: return -mantissa;   // <- MUST-FIRE here
                            default: return mantissa;
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1770")]
        public Task CC1770Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1770",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1770);

        private const string Source1771 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1771
            {
                // Contested entry MB-2: the smallest sample a formula needs, and the empty case.
                internal static class Samples
                {
                    // BEGIN_CITED
                    internal static double SampleVariance(double[] values)
                    {
                        if (values.Length < 2) return double.NaN;   // <- MUST-FIRE here
                        var mean = values.Average();
                        return values.Sum(x => (x - mean) * (x - mean)) / (values.Length - 1);
                    }

                    internal static double[] LeadLag(IReadOnlyList<double> values)
                    {
                        if (values.Count == 1)   // <- MUST-FIRE here
                            return new[] { values[0], values[0] };
                        return values.ToArray();
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1771")]
        public Task CC1771Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1771",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1771);

        private const string Source1772 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1772
            {
                // Contested entry MB-3: a test against zero of a value that is not proven to be a count or a kind.
                internal static class Signs
                {
                    // BEGIN_CITED
                    internal static long Normalize(long right)
                    {
                        return right == 0   // <- MUST-FIRE here
                            ? 1
                            : right;
                    }

                    internal static double Magnitude(int ih, double fw)
                    {
                        return ih == 0   // <- MUST-FIRE here
                            ? fw
                            : -fw;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1772")]
        public Task CC1772Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1772",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source1772);

        private const string Source1773 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1773
            {
                // Contested entry MB-4: a named constant ordered against.
                internal static class Bits
                {
                    // BEGIN_CITED
                    private const ulong ExponentMask = 0x7ff0000000000000ul;   // <- MUST-FIRE here
                    private const int FirstMaskedSource = 59;   // <- MUST-FIRE here

                    internal static bool IsNaN(ulong bits) => (bits & 0x7ffffffffffffffful) > ExponentMask;   // <- MUST-NOT-FIRE here

                    internal static int Masked(int source)
                    {
                        if (source >= FirstMaskedSource)
                            return 0;
                        return source;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1773")]
        public Task CC1773Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1773",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1773);

        private const string Source1774 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1774
            {
                // Contested entry PR-4: a table of operand counts, and a flag only ever set where the object is made.
                public sealed record Selection
                {
                    public bool Whole { get; init; }

                    // BEGIN_CITED
                    public static readonly Dictionary<string, int> ArityByOp = new(StringComparer.Ordinal) { ["neg"] = 1, ["add"] = 2 };   // <- MUST-FIRE here

                    public static Selection Full() => new() { Whole = true };   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1774")]
        public Task CC1774Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1774",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1774);

        private const string Source1775 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1775
            {
                // Contested entry PR-5: a documented default of a configuration type, taken where nothing is declared.
                public sealed record WeightResolutionSettings(int? WeightResolution)
                {
                    // BEGIN_CITED
                    public const int Default = 256;   // <- MUST-FIRE here

                    public int Resolve() => WeightResolution ?? Default;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1775")]
        public Task CC1775Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1775",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1775);
    }
}
