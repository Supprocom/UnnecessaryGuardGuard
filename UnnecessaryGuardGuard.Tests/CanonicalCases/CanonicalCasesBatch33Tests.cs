using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch33Tests
    {
        private const string Source1553 =
            """"
            namespace CanonicalCase_1553
            {
                internal static class Shapes
                {
                    // BEGIN_CITED
                    public static int G()
                    {
                        object o = new();
                        if (o == null) return 0;   // <- MUST-FIRE here
                        return 1;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1553")]
        public Task CC1553Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1553",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1553);
    }
}
