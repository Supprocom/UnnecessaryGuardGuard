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
                CanonicalCaseHarness.Expectation.Class1NeverTrueNoClass1Or2OnSilent,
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
                CanonicalCaseHarness.Expectation.Class1NeverTrueNoClass1Or2OnSilent,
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
                CanonicalCaseHarness.Expectation.Class1NeverTrueNoClass1Or2OnSilent,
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
                CanonicalCaseHarness.Expectation.Class1NeverTrueNoClass1Or2OnSilent,
                Source1914);

        // CC-1915: Nothing writes the local after its constant, so the test of the `if` that stays is always true.
        private const string Source1915 =
            """"
            using System;
            namespace CanonicalCase_1915
            {
                // BEGIN_CITED
                public static class C
                {
                    public static double M(double value)
                    {
                        double z = 0.0;
                        if (z == 0.0) value++;   // <- MUST-FIRE here
                        return value;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1915")]
        public Task CC1915Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1915",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1915);

        // CC-1916: The same in a `?:`: the sign is never turned.
        private const string Source1916 =
            """"
            using System;
            namespace CanonicalCase_1916
            {
                // BEGIN_CITED
                public static class C
                {
                    public static double M(double total)
                    {
                        int reversed = 0;
                        return reversed == 0 ? total : -total;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1916")]
        public Task CC1916Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1916",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1916);

        // CC-1917: A `ref` argument writes the local.
        private const string Source1917 =
            """"
            using System;
            namespace CanonicalCase_1917
            {
                // BEGIN_CITED
                public static class C
                {
                    public static int M(int value)
                    {
                        int kind = 0;
                        Read(ref kind);
                        if (kind == 0) value++;   // <- MUST-NOT-FIRE here
                        return value;
                    }

                    private static void Read(ref int kind) => kind = Environment.ProcessorCount;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1917")]
        public Task CC1917Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1917",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1917);

        // CC-1918: A lambda writes the local.
        private const string Source1918 =
            """"
            using System;
            namespace CanonicalCase_1918
            {
                // BEGIN_CITED
                public static class C
                {
                    public static int M(int value, Action<Action> run)
                    {
                        int kind = 0;
                        run(() => kind = 2);
                        return kind == 2 ? value : -value;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1918")]
        public Task CC1918Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1918",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1918);

        // CC-1919: A loop writes the local.
        private const string Source1919 =
            """"
            using System;
            namespace CanonicalCase_1919
            {
                // BEGIN_CITED
                public static class C
                {
                    public static double M(double[] values)
                    {
                        double total = 0.0;
                        foreach (var one in values) total += one;
                        return total == 0.0 ? 1.0 : total;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1919")]
        public Task CC1919Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1919",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1919);
    }
}
