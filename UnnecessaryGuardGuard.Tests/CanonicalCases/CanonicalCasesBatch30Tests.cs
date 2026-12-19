using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch30Tests
    {
        private const string Source1350 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1350
            {
                internal static class Shapes
                {
                    internal static int Pairs(int[] items, int n)
                    {
                        var total = 0;
                        // BEGIN_CITED
                        for (var i = 0; i < n - 1; i++)   // <- MUST-FIRE here
                        {
                            total += items[i] * items[i + 1];
                        }
                        // END_CITED

                        return total;
                    }
                }
            }
            """";

        private const string Source1351 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1351
            {
                internal static class Shapes
                {
                    internal static IEnumerable<int> Trim(IEnumerable<int> items, int n)
                    {
                        // BEGIN_CITED
                        return items.Take(n - 5);   // <- MUST-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1400 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1400
            {
                internal static class Shapes
                {
                    internal static int Run(int n, int pages)
                    {
                        var count = 0;
                        // BEGIN_CITED
                        for (int i = 0, k = 0; i < n && k < pages * 256; i++, k++)   // <- MUST-FIRE here
                        // END_CITED
                        {
                            count++;
                        }

                        return count;
                    }
                }
            }
            """";

        private const string Source1401 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1401
            {
                internal static class Shapes
                {
                    // Both constants are findings at their definitions; the use below is written from its sources.
                    private const int VerticesPerFace = 4;
                    private const int VertexBytes = 12;

                    internal static int Run()
                    {
                        // BEGIN_CITED
                        Span<byte> encoded = stackalloc byte[VerticesPerFace * VertexBytes];   // <- MUST-NOT-FIRE here
                        // END_CITED
                        return encoded.Length;
                    }
                }
            }
            """";

        private const string Source1402 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1402
            {
                internal static class Shapes
                {
                    // BEGIN_CITED
                    private const int KindCircle = 3;   // <- MUST-NOT-FIRE here
                    // END_CITED

                    internal static int Run(IEnumerable<int> kinds) => kinds.Count(kind => kind == KindCircle);
                }
            }
            """";

        private const string Source1403 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1403
            {
                internal static class Shapes
                {
                    internal static bool Run(int d)
                    {
                        // BEGIN_CITED
                        return d >= int.MaxValue - 1;   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1350")]
        public Task CC1350Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1350",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1350);

        [Fact(DisplayName = "CC-1351")]
        public Task CC1351Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1351",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1351);

        [Fact(DisplayName = "CC-1400")]
        public Task CC1400Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1400",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1400);

        [Fact(DisplayName = "CC-1401")]
        public Task CC1401Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1401",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1401);

        [Fact(DisplayName = "CC-1402")]
        public Task CC1402Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1402",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1402);

        [Fact(DisplayName = "CC-1403")]
        public Task CC1403Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1403",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1403);
    }
}
