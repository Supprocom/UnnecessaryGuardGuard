using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public class CanonicalCasesHelperDepthSettingTests
    {
        // CC-1769: each of four helpers adds to the next one's result, so a non-finite p gives a non-finite result.
        private const string Source1769 =
            """"
            #nullable enable
            using System;
            using UnnecessaryGuardGuard;
            namespace CanonicalCase_1769
            {
                // BEGIN_CITED
                public static class U
                {
                    public static float M([PropagatesNonFinite] float p) => H1(p); // <- MUST-NOT-FIRE here
                    private static float H1(float x) => H2(x) + 1f;
                    private static float H2(float x) => H3(x) + 1f;
                    private static float H3(float x) => H4(x) + 1f;
                    private static float H4(float x) => x + 1f;
                }
                // END_CITED
            }
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Parameter)]
                public sealed class PropagatesNonFiniteAttribute : System.Attribute { }
            }
            """";

        [Fact(DisplayName = "CC-1769")]
        public Task CC1769Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1769",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1769);
    }
}
