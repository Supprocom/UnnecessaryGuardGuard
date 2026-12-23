using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // What ?. hands to an extension method is there, and a comparison of values of an enum type is no limit.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesReceiverAndKindTests
    {
        // CC-1767: ?. calls Same only where box is there, so nothing null is passed.
        private const string Source1767 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1767
            {
                // BEGIN_CITED
                public sealed class Box { public Box? Inner => null; }
                public static class Boxes { public static Box Same(this Box box) => box; }
                public static class U
                {
                    public static Box? Run(Box? box) => box?.Same(); // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        // CC-1768: Rank.High names a rank; the order of the numbers behind the names is no limit.
        private const string Source1768 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1768
            {
                // BEGIN_CITED
                public enum Rank { Low, Middle, High }
                public static class U
                {
                    public static bool Below(Rank rank) => rank < Rank.High; // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1767")]
        public Task CC1767Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1767",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1767);

        [Fact(DisplayName = "CC-1768")]
        public Task CC1768Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1768",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source1768);
    }
}
