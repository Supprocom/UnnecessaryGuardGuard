using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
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

        // CC-1777: the field is in range where Get1 is called, and Get1 hands it out through two more methods.
        private const string Source1777 =
            """"
            #nullable enable
            using System;
            using UnnecessaryGuardGuard;
            namespace CanonicalCase_1777
            {
                // BEGIN_CITED
                public sealed class U
                {
                    private float _v;
                    public void Set(float v) { _v = v; }
                    private static void Take([InRange(0, 1)] float v) { }
                    public void Run()
                    {
                        if (_v >= 0f && _v <= 1f)
                            Take(Get1()); // <- MUST-NOT-FIRE here
                    }
                    private float Get1() => Get2();
                    private float Get2() => Get3();
                    private float Get3() => _v;
                }
                // END_CITED
            }
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Parameter)]
                public sealed class InRangeAttribute : System.Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            """";

        // CC-1778: the value in range is written back through three out parameters.
        private const string Source1778 =
            """"
            #nullable enable
            using System;
            using UnnecessaryGuardGuard;
            namespace CanonicalCase_1778
            {
                // BEGIN_CITED
                public sealed class U
                {
                    private static void Take([InRange(0, 1)] float v) { }
                    public static void Run(float q)
                    {
                        Get1(q, out var y);
                        Take(y); // <- MUST-NOT-FIRE here
                    }
                    private static void Get1(float x, out float r) { Get2(x, out r); }
                    private static void Get2(float x, out float r) { Get3(x, out r); }
                    private static void Get3(float x, out float r) { r = 0.5f; }
                }
                // END_CITED
            }
            namespace UnnecessaryGuardGuard
            {
                [System.AttributeUsage(System.AttributeTargets.Parameter)]
                public sealed class InRangeAttribute : System.Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            """";

        [Fact(DisplayName = "CC-1769")]
        public Task CC1769Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1769",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1769);

        [Fact(DisplayName = "CC-1777")]
        public Task CC1777Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1777",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1777);

        [Fact(DisplayName = "CC-1778")]
        public Task CC1778Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1778",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1778);
    }
}
