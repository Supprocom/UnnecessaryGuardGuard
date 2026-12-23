using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>R3 (Overwatch ruling 18:33Z, 20 Dec): a condition decided in every reachable state is UGG1005; a loop guard true only on the first pass is not.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesAlwaysTrueTests
    {
        private const string Source1480 =
            """"
            using System;
            namespace CanonicalCase_1480
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    public static int Name1(int value1)
                    {
                        var value2 = value1 & 0;
                        if (value2 <= value1 * 0 + 5)   // <- MUST-FIRE here
                            return 1;
                        return value1;
                    }
            // END_CITED
                }
            }

            """";

        private const string Source1481 =
            """"
            using System;
            namespace CanonicalCase_1481
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    public static int Name1(int[] value1)
                    {
                        var value2 = 0;
                        var value3 = 0;
                        for (var value4 = 0; value4 < value1.Length; value4++)
                        {
                            if (value2 == 0)   // <- MUST-NOT-FIRE here
                                value3 += value1[value4];
                            value2 = 1;
                        }

                        return value3;
                    }
            // END_CITED
                }
            }

            """";

        [Fact(DisplayName = "CC-1480")]
        public Task CC1480Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1480",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1480);

        [Fact(DisplayName = "CC-1481")]
        public Task CC1481Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1481",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1481);
    }
}
