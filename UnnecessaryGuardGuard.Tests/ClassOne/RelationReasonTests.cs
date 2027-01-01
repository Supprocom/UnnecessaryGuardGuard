using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// P3956, found by ReasonTextProbeTests (seed 20260101) once a finding no longer blocks the later guards (G6): the last part is never true only
    /// because of a relation (c2 is Math.Max(v1, -infinity), so v1 is below 2 after the continue). Its text must not name "v1 is zero or finite
    /// positive", which does not decide it; it is the general text (Overwatch ruling 21 Dec, ruling-2026-12-21-probe-0165.md).
    /// </summary>
    [Trait("Area", "RelationReason")]
    public sealed class RelationReasonTests
    {
        [Fact]
        public async Task ARangeCarriedThroughACopyIsNamedAsTheReasonAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public static string P3956(double[] a, double[] b, int[] k, int op)
                {
                    int valid = 1;
                    double[] result = new double[a.Length];
                    for (int i = 0; i < a.Length; i++)
                    {
                        double v1 = Math.Abs(a[i]);
                        double c2 = Math.Max(v1, double.NegativeInfinity);
                        if (b[i] == (-1d) || double.IsNaN(a[i]) || c2 >= (2d)) continue;
                        if (double.IsNaN(v1) || k[i] <= 1 || c2 >= (100d)) valid = 0;
                        if (v1 >= (100d) || double.IsNaN(a[i]) || double.IsNaN(c2) || k[i] >= 5) valid = 0;
                        result[i] = c2;
                    }

                    return Fmt(result, valid);
                }

                private static string Fmt(double[] result, int valid) => valid.ToString(System.Globalization.CultureInfo.InvariantCulture) + result.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
                """)).ConfigureAwait(true);
            var message = Assert.Single(all, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.GetMessage(CultureInfo.InvariantCulture).Contains("'v1 >= (100d)'", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            // v1 is below 2 after the continue, because c2 is v1: the range is named, and it alone decides the part.
            Assert.Contains("v1 is zero or finite positive, in [0, ", message, StringComparison.Ordinal);
        }

        [Fact]
        public async Task APartOnlyARelationDecidesSaysTheGeneralTextAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public static int Ordered(int x, int y)
                {
                    if (x >= y) { return 0; }
                    if (x > y) { return 1; }
                    return 2;
                }
                """)).ConfigureAwait(true);
            var message = Assert.Single(all, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Contains("the facts at this point leave it no way to be true", message, StringComparison.Ordinal);
        }
    }
}
