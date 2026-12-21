using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A catch-all arm over a remainder: the key's sign decides what the arm catches (Overwatch, 20 Dec, CC-0778). CC-1511 is the twin of CC-0778 over an unsigned dividend, where the remainder is 0..5 and the arm catches only 5, the open range above the last listed key.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesDefaultArmTests
    {
        // CC-1511: the same switch as CC-0778 over a uint dividend: the remainder of a uint by 6 is 0..5, so "_" takes only 5, the range tail
        private const string Source1511 =
            """"
            using System;

            namespace CanonicalCase_1511
            {
                public static class Holder
                {
            // BEGIN_CITED
                    public static int IndexValue(int value1, uint value2) =>
                        value1 + ((value2 % IndicesPerFace) switch
                        {
                            0 => 0,
                            1 => 1,
                            2 => 2,
                            3 => 2,
                            4 => 3,
                            _ => 0   // <- MUST-NOT-FIRE here
                        });
            // END_CITED
                    public const uint IndicesPerFace = 6;
                }
            }
            """";

        [Fact(DisplayName = "CC-1511")]
        public Task CC1511Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1511",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1511);
    }
}
