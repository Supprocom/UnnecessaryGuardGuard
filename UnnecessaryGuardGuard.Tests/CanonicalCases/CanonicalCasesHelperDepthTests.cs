using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A <c>?? "none"</c> fallback passed through a three-deep chain of helpers, none of which throws. The answer is a Warning; at the
    /// default helper-body depth (2) UGG stops reading and gives an Info with a dial hit, so the case is a recorded miss until the
    /// default reaches it. With the limit raised to 4 the Warning is given (Guards/HelperThrowsOnSomePathsTests).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesHelperDepthTests
    {
        private const string Source1330 =
            """"
            using System;

            namespace CanonicalCase_1330
            {
                internal static class Name1
                {
                    private static void Name2(string value1) => _ = value1.Length;

                    private static void Name3(string value1) => Name2(value1);

                    private static void Name4(string value1) => Name3(value1);

            // BEGIN_CITED
                    internal static void Name5(string? value1)
                    {
                        Name4(value1 ?? "none");   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1330")]
        public Task CC1330Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1330",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1330);
    }
}
