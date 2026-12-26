using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Forms that UGG's own overrides named as not read: a forwarder with a second parameter, a.Equals(b), a dictionary's values.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesKnownMissesTests
    {
        // CC-2050: The shortcut for tiny arguments, its high word read by a helper with a second parameter: the code below gives the same.
        private const string Source2050 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2050
            {
                // BEGIN_CITED
                internal static class ArcCosine
                {
                    public static double Acos(double x, double reflected)
                    {
                        var high = HighWord(x, reflected);
                        var magnitude = high & 0x7fffffff;
                        if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d; // <- MUST-FIRE here
                        var r = R(x * x);
                        return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
                    }

                    private static int HighWord(double value, double other) => (int)(BitConverter.DoubleToInt64Bits(value) >> 32);

                    private static double R(double z)
                    {
                        var p = z * (0.16 + z * -0.32);
                        var q = 1.0 + z * -2.4;
                        return p / q;
                    }
                }
                // END_CITED
            }
            """";

        // CC-1973: The helper does something else before it returns the high word of its first argument.
        private const string Source1973 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1973
            {
                // BEGIN_CITED
                internal static class ArcCosine
                {
                    public static double Acos(double x, double reflected)
                    {
                        var high = HighWord(x, reflected);
                        var magnitude = high & 0x7fffffff;
                        if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d; // <- MUST-FIRE here
                        var r = R(x * x);
                        return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
                    }

                    private static int HighWord(double value, double other)
                    {
                        var shift = sizeof(int) * 8;
                        return (int)(BitConverter.DoubleToInt64Bits(value) >> 32);
                    }

                    private static double R(double z)
                    {
                        var p = z * (0.16 + z * -0.32);
                        var q = 1.0 + z * -2.4;
                        return p / q;
                    }
                }
                // END_CITED
            }
            """";

        // CC-1974: The helper writes its parameter first, so the test bounds another double.
        private const string Source1974 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1974
            {
                // BEGIN_CITED
                internal static class ArcCosine
                {
                    public static double Acos(double x, double reflected)
                    {
                        var high = HighWord(x, reflected);
                        var magnitude = high & 0x7fffffff;
                        if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d; // <- MUST-NOT-FIRE here
                        var r = R(x * x);
                        return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
                    }

                    private static int HighWord(double value, double other)
                    {
                        value = other;
                        return (int)(BitConverter.DoubleToInt64Bits(value) >> 32);
                    }

                    private static double R(double z)
                    {
                        var p = z * (0.16 + z * -0.32);
                        var q = 1.0 + z * -2.4;
                        return p / q;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2051: The helper reads its second parameter, so the test bounds the other double and the shortcut decides the result.
        private const string Source2051 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2051
            {
                // BEGIN_CITED
                internal static class ArcCosine
                {
                    public static double Acos(double x, double reflected)
                    {
                        var high = HighWord(x, reflected);
                        var magnitude = high & 0x7fffffff;
                        if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d; // <- MUST-NOT-FIRE here
                        var r = R(x * x);
                        return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
                    }

                    private static int HighWord(double value, double other) => (int)(BitConverter.DoubleToInt64Bits(other) >> 32);

                    private static double R(double z)
                    {
                        var p = z * (0.16 + z * -0.32);
                        var q = 1.0 + z * -2.4;
                        return p / q;
                    }
                }
                // END_CITED
            }
            """";

        // CC-1852: The break asks directory.Equals(root): the loop condition is false after it anyway.
        private const string Source1852 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1852
            {
                // BEGIN_CITED
                internal sealed class Finder
                {
                    private readonly StopAt _stop = new StopAt();

                    public void Walk(string start, string root, bool ignoreCase)
                    {
                        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                        string? directory = start;
                        while (Inside(directory, root, comparison))
                        {
                            Console.WriteLine(directory);
                            if (directory!.Equals(root, comparison)) break; // <- MUST-FIRE here
                            directory = System.IO.Path.GetDirectoryName(directory);
                        }
                    }

                    private static bool Inside(string? path, string root, StringComparison comparison)
                    {
                        if (string.IsNullOrEmpty(path)) return false;
                        if (string.Equals(path, root, comparison)) return true;
                        return path.Length > root.Length && path.StartsWith(root, comparison);
                    }
                }

                internal sealed class StopAt
                {
                    public bool Equals(string path) => path.EndsWith(".git", StringComparison.Ordinal);
                }
                // END_CITED
            }
            """";

        // CC-1853: The loop condition asks path.Equals(root): for a shorter path it is false, so the break before it decides nothing.
        private const string Source1853 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1853
            {
                // BEGIN_CITED
                internal sealed class Finder
                {
                    private readonly StopAt _stop = new StopAt();

                    public void Walk(string start, string root, bool ignoreCase)
                    {
                        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                        string? directory = start;
                        while (Inside(directory, root, comparison))
                        {
                            Console.WriteLine(directory);
                            if (string.Equals(directory, root, comparison)) break; // <- MUST-FIRE here
                            directory = System.IO.Path.GetDirectoryName(directory);
                        }
                    }

                    private static bool Inside(string? path, string root, StringComparison comparison)
                    {
                        if (string.IsNullOrEmpty(path)) return false;
                        if (path.Equals(root, comparison)) return true;
                        return path.Length > root.Length && path.StartsWith(root, comparison);
                    }
                }

                internal sealed class StopAt
                {
                    public bool Equals(string path) => path.EndsWith(".git", StringComparison.Ordinal);
                }
                // END_CITED
            }
            """";

        // CC-1854: The condition calls Equals on a path that may be null and would throw there; the break leaves before that.
        private const string Source1854 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1854
            {
                // BEGIN_CITED
                internal sealed class Finder
                {
                    private readonly StopAt _stop = new StopAt();

                    public void Walk(string start, string root, bool ignoreCase)
                    {
                        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                        string? directory = start;
                        while (Inside(directory, root, comparison))
                        {
                            Console.WriteLine(directory);
                            if (string.Equals(directory, root, comparison)) break; // <- MUST-NOT-FIRE here
                            directory = System.IO.Path.GetDirectoryName(directory);
                        }
                    }

                    private static bool Inside(string? path, string root, StringComparison comparison)
                    {
                        if (root.Length == 0) return false;
                        if (path!.Equals(root, comparison)) return true;
                        return path.Length > root.Length && path.StartsWith(root, comparison);
                    }
                }

                internal sealed class StopAt
                {
                    public bool Equals(string path) => path.EndsWith(".git", StringComparison.Ordinal);
                }
                // END_CITED
            }
            """";

        // CC-1855: A culture equality can hold for strings of different length, so the break decides.
        private const string Source1855 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1855
            {
                // BEGIN_CITED
                internal sealed class Finder
                {
                    private readonly StopAt _stop = new StopAt();

                    public void Walk(string start, string root, bool ignoreCase)
                    {
                        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                        string? directory = start;
                        while (Inside(directory, root, comparison))
                        {
                            Console.WriteLine(directory);
                            if (directory!.Equals(root, StringComparison.CurrentCulture)) break; // <- MUST-NOT-FIRE here
                            directory = System.IO.Path.GetDirectoryName(directory);
                        }
                    }

                    private static bool Inside(string? path, string root, StringComparison comparison)
                    {
                        if (string.IsNullOrEmpty(path)) return false;
                        if (string.Equals(path, root, comparison)) return true;
                        return path.Length > root.Length && path.StartsWith(root, comparison);
                    }
                }

                internal sealed class StopAt
                {
                    public bool Equals(string path) => path.EndsWith(".git", StringComparison.Ordinal);
                }
                // END_CITED
            }
            """";

        // CC-1856: The Equals of another type says nothing about the length of the path, so the break decides.
        private const string Source1856 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1856
            {
                // BEGIN_CITED
                internal sealed class Finder
                {
                    private readonly StopAt _stop = new StopAt();

                    public void Walk(string start, string root, bool ignoreCase)
                    {
                        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                        string? directory = start;
                        while (Inside(directory, root, comparison))
                        {
                            Console.WriteLine(directory);
                            if (_stop.Equals(directory!)) break; // <- MUST-NOT-FIRE here
                            directory = System.IO.Path.GetDirectoryName(directory);
                        }
                    }

                    private static bool Inside(string? path, string root, StringComparison comparison)
                    {
                        if (string.IsNullOrEmpty(path)) return false;
                        if (string.Equals(path, root, comparison)) return true;
                        return path.Length > root.Length && path.StartsWith(root, comparison);
                    }
                }

                internal sealed class StopAt
                {
                    public bool Equals(string path) => path.EndsWith(".git", StringComparison.Ordinal);
                }
                // END_CITED
            }
            """";

        // CC-1857: The values of the dictionary are buffers the program made itself; OfType over them brings in none from outside, so nothing sets _size.
        private const string Source1857 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1857
            {
                // BEGIN_CITED
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size == 0 ? 4 : checked(_size * 2);
                        if (n > 1024) // <- MUST-FIRE here
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    private readonly Dictionary<string, Buffer> _buffers = new Dictionary<string, Buffer> { ["main"] = new Buffer() };

                    public int Total() => _buffers.Values.OfType<Buffer>().Sum(buffer => buffer.Next());
                }
                // END_CITED
            }
            """";

        // CC-1858: The values are objects from whoever calls, taken for buffers: their _size is not known.
        private const string Source1858 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1858
            {
                // BEGIN_CITED
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024) // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    public int Total(Dictionary<string, object> items) => items.Values.OfType<Buffer>().Sum(buffer => buffer.Next());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1973")]
        public Task CC1973Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1973",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source1973);

        [Fact(DisplayName = "CC-1974")]
        public Task CC1974Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1974",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1974);

        [Fact(DisplayName = "CC-2050")]
        public Task CC2050Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2050",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source2050);

        [Fact(DisplayName = "CC-2051")]
        public Task CC2051Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2051",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2051);

        [Fact(DisplayName = "CC-1852")]
        public Task CC1852Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1852",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source1852);

        [Fact(DisplayName = "CC-1853")]
        public Task CC1853Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1853",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source1853);

        [Fact(DisplayName = "CC-1854")]
        public Task CC1854Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1854",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1854);

        [Fact(DisplayName = "CC-1855")]
        public Task CC1855Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1855",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1855);

        [Fact(DisplayName = "CC-1856")]
        public Task CC1856Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1856",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1856);

        [Fact(DisplayName = "CC-1857")]
        public Task CC1857Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1857",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1857);

        [Fact(DisplayName = "CC-1858")]
        public Task CC1858Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1858",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1858);

        // CC-1859: The check above returns on null, so a test that repeats it can't make the value null again.
        private const string Source1859 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1859
            {
                // BEGIN_CITED
                public sealed class Order { public int Size; }
                public static class C
                {
                    public static void And(Order? order, int n)
                    {
                        if (order is null) return;
                        if (order is null && n < 0) return;
                        Console.WriteLine(order.Size);   // <- MUST-NOT-FIRE here
                    }

                    public static void Or(Order? order, int n)
                    {
                        if (order is null) return;
                        var skip = order is null || n < 0;
                        Console.WriteLine(skip ? 0 : order.Size);   // <- MUST-NOT-FIRE here
                    }

                    public static void Chosen(Order? order)
                    {
                        if (order is null) return;
                        var found = order == null ? 0 : 1;
                        Console.WriteLine(order.Size + found);   // <- MUST-NOT-FIRE here
                    }

                    public static void NullFirst(Order? order, int n)
                    {
                        if (order is null) return;
                        if (null == order && n < 0) return;
                        Console.WriteLine(order.Size);   // <- MUST-NOT-FIRE here
                    }

                    public static void Called(Order? order, int n)
                    {
                        if (order is null) return;
                        if (ReferenceEquals(order, null) && n < 0) return;
                        Console.WriteLine(order.Size);   // <- MUST-NOT-FIRE here
                    }

                    public static void Named(string? name, int n)
                    {
                        if (name is null) return;
                        if (string.IsNullOrEmpty(name) && n < 0) return;
                        Console.WriteLine(name.Length);   // <- MUST-NOT-FIRE here
                    }

                    public static void Matched(Order? order, int n)
                    {
                        if (order is null) return;
                        if (order is { Size: > 0 } && n < 0) return;
                        Console.WriteLine(order.Size);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1859")]
        public Task CC1859Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1859",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1859);

        // CC-1970: The counterpart of CC-1858: the program fills the dictionary itself, so _size is 0 in every buffer.
        private const string Source1970 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1970
            {
                // BEGIN_CITED
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024) // <- MUST-FIRE here
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    private readonly Dictionary<string, Buffer> _buffers = new Dictionary<string, Buffer> { ["main"] = new Buffer() };

                    public int Total() => _buffers.Values.OfType<Buffer>().Sum(buffer => buffer.Next());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1970")]
        public Task CC1970Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1970",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1970);
    }
}
