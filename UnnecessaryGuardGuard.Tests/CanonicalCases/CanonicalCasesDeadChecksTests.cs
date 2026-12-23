using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesDeadChecksTests
    {
        // CC-1910: The null test of the second condition is dead; the check above stays.
        private const string Source1910 =
            """"
            using System;
            namespace CanonicalCase_1910
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void M(Order? order, int n)
                    {
                        if (order is null) return;   // <- MUST-NOT-FIRE here
                        if (order is null || n < 0) return;   // <- MUST-FIRE here
                        Console.WriteLine(order.Size);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1910")]
        public Task CC1910Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1910",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1910);

        // CC-1911: A use stands between the two checks: the first one is needed, the repeat is still dead.
        private const string Source1911 =
            """"
            using System;
            namespace CanonicalCase_1911
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void M(Order? order, int n)
                    {
                        if (order is null) return;   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order.Size);
                        if (order is null || n < 0) return;   // <- MUST-FIRE here
                        Console.WriteLine(n);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1911")]
        public Task CC1911Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1911",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1911);

        // CC-1912: The value is written between the two checks, so both say something.
        private const string Source1912 =
            """"
            using System;
            namespace CanonicalCase_1912
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void M(Order? order, Order? next, int n)
                    {
                        if (order is null) return;   // <- MUST-NOT-FIRE here
                        order = next;
                        if (order is null || n < 0) return;   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order.Size);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1912")]
        public Task CC1912Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1912",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1912);

        // CC-1913: With `&&` the whole second condition is dead; the check above stays.
        private const string Source1913 =
            """"
            using System;
            namespace CanonicalCase_1913
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void M(Order? order, int n)
                    {
                        if (order is null) return;   // <- MUST-NOT-FIRE here
                        if (order is null && n < 0) return;   // <- MUST-FIRE here
                        Console.WriteLine(order.Size);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1913")]
        public Task CC1913Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1913",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1913);

        // CC-1914: The dead null test stands second in its condition.
        private const string Source1914 =
            """"
            using System;
            namespace CanonicalCase_1914
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void M(Order? order, int n)
                    {
                        if (order is null) return;   // <- MUST-NOT-FIRE here
                        if (n < 0 || order is null) return;   // <- MUST-FIRE here
                        Console.WriteLine(order.Size);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1914")]
        public Task CC1914Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1914",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1914);
    }
}
