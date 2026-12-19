using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch28Tests
    {
        private const string Source1294 =
            """"
            using System;
            namespace CanonicalCase_1294
            {
                internal static class Tags
                {
                    private const int Missing = 1;
                    private const int Present = 32;

                    internal static int Merge(int left, int right)
                    {
                        // BEGIN_CITED
                        if (left == Missing || right == Missing)   // <- MUST-NOT-FIRE here
                        {
                            return Missing;
                        }
                        // END_CITED

                        return left | right;
                    }
                }
            }
            """";

        private const string Source1295 =
            """"
            using System;
            namespace CanonicalCase_1295
            {
                internal static class Tags
                {
                    private const int Missing = 1;
                    private const int Present = 32;

                    internal static int Choose(int left, int right)
                    {
                        // BEGIN_CITED
                        if (left == Missing || right == Missing)   // <- MUST-NOT-FIRE here
                        {
                            return right == Present ? Missing : Present;
                        }
                        // END_CITED

                        return left | right;
                    }
                }
            }
            """";

        private const string Source1296 =
            """"
            using System;
            namespace CanonicalCase_1296
            {
                internal static class Tags
                {
                    private const int Missing = 1;
                    private const int Present = 32;

                    internal static int Sign(int left, int right)
                    {
                        // BEGIN_CITED
                        if (left == Present || right == Present)   // <- MUST-NOT-FIRE here
                        {
                            return Present;
                        }
                        // END_CITED

                        return (left & Missing) != 0 ? Missing | Present : Present | Missing;
                    }
                }
            }
            """";

        private const string Source1297 =
            """"
            using System;
            namespace CanonicalCase_1297
            {
                internal static class Tags
                {
                    private const int Missing = 1;
                    private const int Present = 32;

                    internal static int Scan()
                    {
                        var total = 0;
                        // BEGIN_CITED
                        for (var bit = 1; bit <= Present; bit <<= 1)   // <- MUST-FIRE here
                        {
                            total |= bit;
                        }
                        // END_CITED

                        return total == Missing ? Missing : total;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1294")]
        public Task CC1294Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1294",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1294);

        [Fact(DisplayName = "CC-1295")]
        public Task CC1295Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1295",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1295);

        [Fact(DisplayName = "CC-1296")]
        public Task CC1296Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1296",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1296);

        [Fact(DisplayName = "CC-1297")]
        public Task CC1297Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1297",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1297);
    }
}
