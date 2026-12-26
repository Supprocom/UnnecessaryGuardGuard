using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNullFormsTests
    {
        // CC-1820: The check above returns on null, so `??` never takes its right side.
        private const string Source1820 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1820
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static Order M(Order? order, Order other)
                    {
                        if (order is null) return other;
                        return order ?? other;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1820")]
        public Task CC1820Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1820",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1820);

        // CC-1821: The check above returns on null, so the `?` of `?.` is never used; `order.Size` still converts to int?.
        private const string Source1821 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1821
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int? M(Order? order)
                    {
                        if (order is null) return null;
                        return order?.Size;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1821")]
        public Task CC1821Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1821",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1821);

        // CC-1822: The check above returns on null, so `{ }` always matches.
        private const string Source1822 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1822
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static void M(Order? order)
                    {
                        if (order is null) return;
                        if (order is { }) Send(order);   // <- MUST-FIRE here
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1822")]
        public Task CC1822Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1822",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1822);

        // CC-1823: The check above returns on null, so `??=` never assigns.
        private const string Source1823 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1823
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static Order M(Order? order, Order other)
                    {
                        if (order is null) return other;
                        order ??= other;   // <- MUST-FIRE here
                        return order;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1823")]
        public Task CC1823Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1823",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1823);

        // CC-1824: The check above returns on null, so `not { }` never matches.
        private const string Source1824 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1824
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static bool M(Order? order)
                    {
                        if (order is null) return false;
                        return order is not { };   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1824")]
        public Task CC1824Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1824",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1824);

        // CC-1825: The check above returns on null, so `{ } name` always matches and only renames the value.
        private const string Source1825 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1825
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static void M(Order? order)
                    {
                        if (order is null) return;
                        if (order is { } present) Send(present);   // <- MUST-FIRE here
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1825")]
        public Task CC1825Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1825",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1825);

        // CC-1826: The check above returns on null, so the `{ }` arm is always taken.
        private const string Source1826 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1826
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return 0;
                        return order switch
                        {
                            { } present => present.Size,   // <- MUST-FIRE here
                            _ => 1,
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1826")]
        public Task CC1826Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1826",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1826);

        // CC-1827: Only the first `?.` may go: Customer can still be null after the check of order.
        private const string Source1827 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1827
            {
                // BEGIN_CITED
                public sealed class Customer { public string? Name; }
                public sealed class Order { public Customer? Customer; }
                public static class C
                {
                    public static string? M(Order? order)
                    {
                        if (order is null) return null;
                        return order?.Customer?.Name;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1827")]
        public Task CC1827Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1827",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1827);

        // CC-1828: The twin of CC-1827: the check is of order, and the `?.` reads Customer, which can be null.
        private const string Source1828 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1828
            {
                // BEGIN_CITED
                public sealed class Customer { public string? Name; }
                public sealed class Order { public Customer? Customer; }
                public static class C
                {
                    public static string? M(Order? order)
                    {
                        if (order is null) return null;
                        return order.Customer?.Name;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1828")]
        public Task CC1828Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1828",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1828);

        // CC-1829: A write after the check can make the value null again.
        private const string Source1829 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1829
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static Order M(Order? order, Order? next, Order other)
                    {
                        if (order is null) return other;
                        order = next;
                        return order ?? other;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1829")]
        public Task CC1829Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1829",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1829);

        // CC-1830: The call between can write the field.
        private const string Source1830 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1830
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public sealed class Holder
                {
                    private Order? _current;

                    public void Set(Order? order) => _current = order;

                    public Order M(Order other)
                    {
                        if (_current is null) return other;
                        Reset();
                        return _current ?? other;   // <- MUST-NOT-FIRE here
                    }

                    private void Reset() => _current = null;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1830")]
        public Task CC1830Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1830",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1830);

        // CC-1831: Other code can write the field while the method waits.
        private const string Source1831 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1831
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public sealed class Holder
                {
                    private Order? _current;

                    public void Set(Order? order) => _current = order;

                    public async Task<int?> M(Task wait)
                    {
                        if (_current is null) return null;
                        await wait.ConfigureAwait(false);
                        return _current?.Size;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1831")]
        public Task CC1831Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1831",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1831);

        // CC-1832: The property computes its value, so the second read can give null.
        private const string Source1832 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1832
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public sealed class Queue
                {
                    private int _left = 1;

                    private Order? Next => _left-- > 0 ? new Order() : null;

                    public int? M()
                    {
                        if (Next is null) return null;
                        return Next?.Size;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1832")]
        public Task CC1832Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1832",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1832);

        // CC-1833: `point.X` does not compile: on a nullable struct the `?` cannot just be taken out.
        private const string Source1833 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1833
            {
                // BEGIN_CITED
                public readonly struct Point { public int X => 1; }
                public static class C
                {
                    public static int? M(Point? point)
                    {
                        if (point is null) return null;
                        return point?.X;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1833")]
        public Task CC1833Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1833",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1833);

        // CC-1834: T may be a nullable value type, where the `?` cannot just be taken out.
        private const string Source1834 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1834
            {
                // BEGIN_CITED
                public static class C
                {
                    public static string? M<T>(T value)
                    {
                        if (value is null) return null;
                        return value?.ToString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1834")]
        public Task CC1834Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1834",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1834);

        // CC-1835: The check above returns on null, so `!= null` is always true.
        private const string Source1835 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1835
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order != null) Send(order);   // <- MUST-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1835")]
        public Task CC1835Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1835",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1835);

        // CC-1836: The check above returns on null, so `is not null` is always true.
        private const string Source1836 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1836
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order is not null) Send(order);   // <- MUST-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1836")]
        public Task CC1836Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1836",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1836);

        // CC-1837: The check above returns on null, so `is object` is always true.
        private const string Source1837 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1837
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order is object) Send(order);   // <- MUST-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1837")]
        public Task CC1837Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1837",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1837);

        // CC-1838: The check above returns on null, so a test for the type the value already has is always true.
        private const string Source1838 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1838
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order is Order again) Send(again);   // <- MUST-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1838")]
        public Task CC1838Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1838",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1838);

        // CC-1839: The check above returns on null, so the condition of `?:` is always true.
        private const string Source1839 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1839
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        return order != null ? order.Size : 0;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1839")]
        public Task CC1839Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1839",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1AlwaysTrue,
                Source1839);

        // CC-1840: A write after the check can make the value null again.
        private const string Source1840 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1840
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order, Order? next)
                    {
                        if (order is null) return -1;
                        order = next;
                        if (order != null) Send(order);   // <- MUST-NOT-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1840")]
        public Task CC1840Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1840",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1840);

        // CC-1841: The value is not null, but the type test can still fail.
        private const string Source1841 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1841
            {
                // BEGIN_CITED
                public class Order { public int Size; public static Order Create(bool fast) => fast ? new Rush() : new Order(); }
                public sealed class Rush : Order { }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order is Rush rush) Send(rush);   // <- MUST-NOT-FIRE here
                        return 0;
                    }

                    private static void Send(Order order) => Console.WriteLine(order.Size);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1841")]
        public Task CC1841Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1841",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1841);

        // CC-1842: An assertion states what is true; it is not a check to take out.
        private const string Source1842 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1842
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; public string? Name; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        System.Diagnostics.Debug.Assert(order != null);   // <- MUST-NOT-FIRE here
                        return order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1842")]
        public Task CC1842Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1842",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1842);

        // CC-1843: `is null` in an `if` that does not leave, where the value was tested above.
        private const string Source1843 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1843
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order is null) Console.WriteLine(1);   // <- MUST-FIRE here
                        return order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1843")]
        public Task CC1843Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1843",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1843);

        // CC-1844: `== null` in an `if` that does not leave.
        private const string Source1844 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1844
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        if (order == null) Console.WriteLine(1);   // <- MUST-FIRE here
                        return order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1844")]
        public Task CC1844Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1844",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1844);

        // CC-1845: `is null` as the condition of `?:`.
        private const string Source1845 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1845
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        return order is null ? 0 : order.Size;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1845")]
        public Task CC1845Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1845",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1845);

        // CC-1846: `== null` as the condition of `?:`.
        private const string Source1846 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1846
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        return order == null ? 0 : order.Size;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1846")]
        public Task CC1846Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1846",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1846);

        // CC-1847: `is null` as a value.
        private const string Source1847 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1847
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        var missing = order is null;   // <- MUST-FIRE here
                        return missing ? 0 : order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1847")]
        public Task CC1847Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1847",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1847);

        // CC-1848: `== null` as a value.
        private const string Source1848 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1848
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order is null) return -1;
                        var missing = order == null;   // <- MUST-FIRE here
                        return missing ? 0 : order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1848")]
        public Task CC1848Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1848",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1848);

        // CC-1849: the value can be null, so the test says something.
        private const string Source1849 =
            """"
            using System;
            using System.Threading.Tasks;
            namespace CanonicalCase_1849
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static int M(Order? order)
                    {
                        if (order == null) Console.WriteLine(1);   // <- MUST-NOT-FIRE here
                        return order is null ? 0 : order.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1849")]
        public Task CC1849Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1849",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1849);
    }
}
