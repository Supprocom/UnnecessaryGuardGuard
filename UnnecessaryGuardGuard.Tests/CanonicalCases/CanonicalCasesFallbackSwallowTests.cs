using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A catch that replaces the result with a fallback when the doubling overflows, where the operand is a public int parameter: a = int.MaxValue is an
    /// accepted input, the overflow is reachable, and the fallback silently replaces the result (Overwatch swallow ruling, 21 Dec). Recorded miss: UGG says Info today.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesFallbackSwallowTests
    {
        private const string Source1512 =
            """"
            using System;

            namespace CanonicalCase_1512
            {
                public static class Holder
                {
            // BEGIN_CITED
                    public static int Doubled(int a, int b)
                    {
                        int v;
                        try
                        {
                            v = checked(a * 2);
                        }
                        catch (OverflowException)   // <- MUST-FIRE here
                        {
                            v = b;
                        }

                        return v;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1512")]
        public Task CC1512Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1512",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source1512);
    }
}
