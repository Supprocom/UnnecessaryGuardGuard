using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A fallback passed to a primary constructor that hands it to a base constructor that drops it must still be reported as a silent replacement.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesPrimaryConstructorTests
    {
        private const string Source2306 =
            """
            namespace CanonicalCase_2306
            {
                public class Name1 { protected Name1(decimal value1) { } }

                public sealed class Name2(decimal value1) : Name1(value1) { }

                public static class Name3
                {
            // BEGIN_CITED
                    public static void Name4(decimal? value1) => _ = new Name2(value1 ?? 0m);   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """;

        [Fact(DisplayName = "CC-2306")]
        public Task CC2306Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2306",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source2306);
    }
}
