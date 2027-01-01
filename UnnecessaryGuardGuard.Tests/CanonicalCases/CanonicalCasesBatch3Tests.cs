using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch3Tests
    {
        private const string Source0101 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0101
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal static class Name2
                {
                    public const int Name1 = 1;
                }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name1 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static void CapValue(ref int v) { if (v > Name1) v = Name1; }
            // BEGIN_CITED
            internal const int Name1 = 65_535;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe class ExtraPart1 : SharedContext
                {
            // BEGIN_CITED

            internal const int Name1 = 65_535;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 > Name2.Name1)
                    value1 = Name2.Name1;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0102 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0102
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static class Math
                    {
                        private const ulong SignMask = 0x8000_0000_0000_0000ul;
                        private const int ExponentShift = 52;
                        private const int Bias = 1023;
                        private const ulong ExponentMask = 0x7ff0_0000_0000_0000ul;
                        private const ulong MantissaMask = 0x000f_ffff_ffff_fffful;
                        private const ulong ImplicitBit = 0x0010_0000_0000_0000ul;
                        private const ulong MagnitudeMask = 0x7fff_ffff_ffff_fffful;
                        private static ulong ToBits(double v) => (ulong)System.BitConverter.DoubleToInt64Bits(v);
                        private static double FromBits(ulong b) => System.BitConverter.Int64BitsToDouble((long)b);
                        public static bool IsNaN(double v) => (ToBits(v) & MagnitudeMask) > ExponentMask;
                        public static double Abs(double v) => FromBits(ToBits(v) & MagnitudeMask);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static double Truncate(double v)
                        {
                            var bits = ToBits(v);
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp < 0) return FromBits(bits & SignMask);
                            if (exp >= 52) return v;
                            var mask = (1ul << (52 - exp)) - 1ul;
                            return FromBits(bits & ~mask);
                        }
                        public static double Floor(double v)
                        {
                            var bits = ToBits(v);
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp >= 52) return v;
                            var neg = (bits & SignMask) != 0ul;
                            if (exp < 0) return (bits & MagnitudeMask) == 0ul ? v : FromBits(neg ? 0xbff0_0000_0000_0000ul : 0ul);
                            var unit = 1ul << (52 - exp);
                            var frac = bits & (unit - 1ul);
                            if (frac == 0ul) return v;
                            var trunc = bits & ~(unit - 1ul);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static double Round(double v)
                        {
                            var bits = ToBits(v);
                            var sign = bits & SignMask;
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp >= 52) return v;
                            if (exp < 0) return FromBits(exp == -1 && (bits & MagnitudeMask) > 0x3fe0_0000_0000_0000ul ? sign | 0x3ff0_0000_0000_0000ul : sign);
                            var unit = 1ul << (52 - exp);
                            var half = unit >> 1;
                            var frac = bits & (unit - 1ul);
                            var trunc = bits & ~(unit - 1ul);
                            var odd = exp == 0 || (trunc & unit) != 0ul;
                            if (frac > half || (frac == half && odd)) trunc += unit;
                            return FromBits(trunc);
                        }
                        private static int LeadingZeros(ulong v)
                        {
                            if (v == 0ul) return 64;
                            var c = 0;
                            if ((v >> 32) == 0ul) { c += 32; v <<= 32; }
                            if ((v >> 48) == 0ul) { c += 16; v <<= 16; }
                            if ((v >> 56) == 0ul) { c += 8; v <<= 8; }
                            if ((v >> 60) == 0ul) { c += 4; v <<= 4; }
                            if ((v >> 62) == 0ul) { c += 2; v <<= 2; }
                            if ((v >> 63) == 0ul) c += 1;
                            return c;
                        }
                        public static double ScaleB(double v, int e)
                        {
                            var bits = ToBits(v);
                            if ((bits & MagnitudeMask) == 0ul || (bits & ExponentMask) == ExponentMask) return v;
                            var sign = bits & SignMask;
                            long biased = (long)((bits >> ExponentShift) & 0x7fful);
                            var sig = bits & MantissaMask;
                            if (biased == 0L) { var sh = LeadingZeros(sig) - 11; sig <<= sh; biased = 1L - sh; }
                            else sig |= ImplicitBit;
                            var target = biased + e;
                            if (target >= 0x7ffL) return FromBits(sign | ExponentMask);
                            if (target >= 1L) return FromBits(sign | ((ulong)target << ExponentShift) | (sig & MantissaMask));
                            var right = 1L - target;
                            if (right >= 54L) return FromBits(sign);
                            var cnt = (int)right;
                            var q = sig >> cnt;
                            var rem = sig & ((1ul << cnt) - 1ul);
                            var half = 1ul << (cnt - 1);
                            if (rem > half || (rem == half && (q & 1ul) != 0ul)) q++;
                            return FromBits(sign | q);
                        }
                    }

            // BEGIN_CITED
            private const int Name1 = 4096;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = (uint)Math.Min(Name1, (value2 + Name2 - 1) / Name2);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const int Name2 = 256;
            // END_CITED
                }
            }
            """";

        private const string Source0103 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0103
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal static class Name2
                {
                    public const int Name10 = 1;
                    public const int Name11 = 2;
                    public const int Name12 = 3;
                    public const int Name13 = 4;
                    public const int Name14 = 5;
                    public const int Name3 = 6;
                    public const int Name4 = 7;
                    public const int Name5 = 8;
                    public const int Name6 = 9;
                    public const int Name7 = 10;
                    public const int Name8 = 11;
                    public const int Name9 = 12;
                }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name1 { get; set; } = null!;
                    public GenItem Name10 { get; set; } = null!;
                    public GenItem Name11 { get; set; } = null!;
                    public GenItem Name12 { get; set; } = null!;
                    public GenItem Name13 { get; set; } = null!;
                    public GenItem Name14 { get; set; } = null!;
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name8 { get; set; } = null!;
                    public GenItem Name9 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name10;
                    public static int Name11;
                    public static int Name12;
                    public static int Name13;
                    public static int Name14;
                    public static GenItem Name16;
                    public static int Name3;
                    public static int Name4;
                    public static int Name5;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static int Name9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static void CheckBlockThreads(int t) { if (t > Name1) throw new InvalidOperationException(); }
            // BEGIN_CITED
            public const int Name1 = 128;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        object _sw = swI switch {
            // BEGIN_CITED

                Name2.Name3 => 128,
                Name2.Name4 => 128,
                Name2.Name5 => 128,
                Name2.Name6 => 128,
                Name2.Name7 => 128,
                Name2.Name8 => 128,
                Name2.Name9 => 128,
                Name2.Name10 => 128,
                Name2.Name11 => 128,
                Name2.Name12 => 128,
                Name2.Name13 => 128,
                Name2.Name14 => 128,
            // END_CITED
                        _ => 0 };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public int Name15 => Name16.Name1;   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            // END_CITED
                }
            }
            """";

        private const string Source0104 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0104
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static long[] value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        object _sw = swI switch {
            // BEGIN_CITED
            53 or 54 => 285,   // <- MUST-FIRE here
            55 or 56 or 57 or 58 => 570,
            // END_CITED
                        _ => 0 };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            value1[282] = 141L;
            value1[283] = -1L;
            value1[284] = 0L;
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1[284] == 134217728L)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0105 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0105
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                    if (value1 < 0 || value1 > 20)   // <- MUST-NOT-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                    if (value2 < 0 || value2 > 20)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value3 < 0 || value3 > 20)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0106 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0106
            {
                internal unsafe struct Node { public int value3; }
                internal unsafe delegate bool CheckFn(int a, int* b);
                internal static unsafe class Holder
                {
                    internal static void Run(CheckFn value1, Node* value2)
                    {
                        int value4 = 0;
            // BEGIN_CITED
            if (!value1(value2->value3, &value4) || value4 > 4096)   // <- MUST-NOT-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0107 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0107
            {
                internal static class Ext
                {
                    extension(Math)
                    {
                        public static double Name2(double x) => Math.Floor(x);
                    }
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        private const ulong SignMask = 0x8000_0000_0000_0000ul;
                        private const int ExponentShift = 52;
                        private const int Bias = 1023;
                        private const ulong ExponentMask = 0x7ff0_0000_0000_0000ul;
                        private const ulong MantissaMask = 0x000f_ffff_ffff_fffful;
                        private const ulong ImplicitBit = 0x0010_0000_0000_0000ul;
                        private const ulong MagnitudeMask = 0x7fff_ffff_ffff_fffful;
                        private static ulong ToBits(double v) => (ulong)System.BitConverter.DoubleToInt64Bits(v);
                        private static double FromBits(ulong b) => System.BitConverter.Int64BitsToDouble((long)b);
                        public static bool IsNaN(double v) => (ToBits(v) & MagnitudeMask) > ExponentMask;
                        public static double Abs(double v) => FromBits(ToBits(v) & MagnitudeMask);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static double Truncate(double v)
                        {
                            var bits = ToBits(v);
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp < 0) return FromBits(bits & SignMask);
                            if (exp >= 52) return v;
                            var mask = (1ul << (52 - exp)) - 1ul;
                            return FromBits(bits & ~mask);
                        }
                        public static double Floor(double v)
                        {
                            var bits = ToBits(v);
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp >= 52) return v;
                            var neg = (bits & SignMask) != 0ul;
                            if (exp < 0) return (bits & MagnitudeMask) == 0ul ? v : FromBits(neg ? 0xbff0_0000_0000_0000ul : 0ul);
                            var unit = 1ul << (52 - exp);
                            var frac = bits & (unit - 1ul);
                            if (frac == 0ul) return v;
                            var trunc = bits & ~(unit - 1ul);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static double Round(double v)
                        {
                            var bits = ToBits(v);
                            var sign = bits & SignMask;
                            var exp = (int)((bits >> ExponentShift) & 0x7fful) - Bias;
                            if (exp >= 52) return v;
                            if (exp < 0) return FromBits(exp == -1 && (bits & MagnitudeMask) > 0x3fe0_0000_0000_0000ul ? sign | 0x3ff0_0000_0000_0000ul : sign);
                            var unit = 1ul << (52 - exp);
                            var half = unit >> 1;
                            var frac = bits & (unit - 1ul);
                            var trunc = bits & ~(unit - 1ul);
                            var odd = exp == 0 || (trunc & unit) != 0ul;
                            if (frac > half || (frac == half && odd)) trunc += unit;
                            return FromBits(trunc);
                        }
                        private static int LeadingZeros(ulong v)
                        {
                            if (v == 0ul) return 64;
                            var c = 0;
                            if ((v >> 32) == 0ul) { c += 32; v <<= 32; }
                            if ((v >> 48) == 0ul) { c += 16; v <<= 16; }
                            if ((v >> 56) == 0ul) { c += 8; v <<= 8; }
                            if ((v >> 60) == 0ul) { c += 4; v <<= 4; }
                            if ((v >> 62) == 0ul) { c += 2; v <<= 2; }
                            if ((v >> 63) == 0ul) c += 1;
                            return c;
                        }
                        public static double ScaleB(double v, int e)
                        {
                            var bits = ToBits(v);
                            if ((bits & MagnitudeMask) == 0ul || (bits & ExponentMask) == ExponentMask) return v;
                            var sign = bits & SignMask;
                            long biased = (long)((bits >> ExponentShift) & 0x7fful);
                            var sig = bits & MantissaMask;
                            if (biased == 0L) { var sh = LeadingZeros(sig) - 11; sig <<= sh; biased = 1L - sh; }
                            else sig |= ImplicitBit;
                            var target = biased + e;
                            if (target >= 0x7ffL) return FromBits(sign | ExponentMask);
                            if (target >= 1L) return FromBits(sign | ((ulong)target << ExponentShift) | (sig & MantissaMask));
                            var right = 1L - target;
                            if (right >= 54L) return FromBits(sign);
                            var cnt = (int)right;
                            var q = sig >> cnt;
                            var rem = sig & ((1ul << cnt) - 1ul);
                            var half = 1ul << (cnt - 1);
                            if (rem > half || (rem == half && (q & 1ul) != 0ul)) q++;
                            return FromBits(sign | q);
                        }
                    }

                    private static void Name1(bool cond, string p, string msg) { }
                    internal static void Run(int value1, int value2, string value3, double value4)
                    {
            // BEGIN_CITED
            Name1(value1 > 0 && value1 < value2, value3, "…");   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            Name1(value4 > 0 && value4 <= value2, value3, "…");
            // END_CITED
            // BEGIN_CITED

            if (value4 > 0d && value4 <= int.MaxValue && value4 == Math.Truncate(value4))
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0108 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0108
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public int Name1 { get; init; } = int.MaxValue;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0109 =
            """"
            using System.Threading.Tasks;
            namespace CanonicalCase_0109
            {
                public sealed class Name2 { }
                internal sealed class Box { public Name2 Name4 = new(); }
                public sealed class Name0
                {
                    private readonly ParallelOptions value2;
                    private static readonly Box value3 = new();
            // BEGIN_CITED
            public Name0(int value1 = -1)
            {
            // END_CITED
            // BEGIN_CITED
                Name1 = value1;
                value2 = new ParallelOptions { MaxDegreeOfParallelism = value1 };   // <- MUST-NOT-FIRE here
            }
            public static Name2 Name3 => value3.Name4;
            public int Name1 { get; }
            // END_CITED
                }
            }
            """";

        private const string Source0110 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0110
            {
                internal static class Name3 { public const int Name1 = 4_096; }
                internal static class Name4 { public const int Name2 = 4_096; }
                internal static class Holder
                {
                    private static void VisitWindow() { for (var i = 0; i < Name1; i++) { } }
            // BEGIN_CITED
            internal const int Name1 = 4_096;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal const int Name2 = Name3.Name1;
            // END_CITED
                    internal static int Run() =>
            // BEGIN_CITED

                    Name4.Name2 *
            // END_CITED
                        1;
                }
            }
            """";

        private const string Source0111 =
            """"
            using System;
            namespace CanonicalCase_0111
            {
                internal sealed class Name10 { public object? Name11; }
                internal static class Name2 { public static int Name3(string a, int b) => b; }
                internal static class Name4 { public const int Name5 = 1; }
                internal static class Holder
                {
                    private const int Name6 = 512;
                    private static int Name0(ulong x) => (int)x;
                    private static ulong Name9(ReadOnlySpan<ulong> a, int b, int c) => 0UL;
            // BEGIN_CITED
            internal const int Name1 = 256;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            internal static int Name0(
                Name10 value5,
                ulong value6)
            {
                ArgumentNullException.ThrowIfNull(value5);
                if (value5.Name11 is null)
                {
                    throw new ArgumentException(
                        "…",
                        nameof(value5));
                }
                return Name0(value6);
            }
            // END_CITED
                    public static void Fill(int[] value2)
                    {
            // BEGIN_CITED
                value2[12] = Name2.Name3("…", Name4.Name5);
            // END_CITED
                    }
            // BEGIN_CITED
            internal static bool Name7(int value3) =>
                value3 >= Name1 && value3 < Name6;
            // END_CITED
            // BEGIN_CITED
            internal static int Name8(ReadOnlySpan<ulong> value1, int value2, out ulong value4)
            {
                for (var value3 = 0; value3 < Name1; value3++)
                {
                    if (Name9(value1, value2, value3) == 0UL)
                    {
                        value4 = 0UL;
                        return value3;
                    }
                }
            // END_CITED
                        value4 = 0UL;
                        return -1;
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0112 =
            """"
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0112
            {
                internal sealed class Sub
                {
                    public int Name8, Name11, Name12, Name14;
                    public List<int> Name15 = new();
                }
                internal sealed class Item
                {
                    public Sub? Name7;
                    public void Validate() { }
                }
                internal sealed class Peer { public int Name11, Name13; }
                internal sealed class Ctx { public int Name9 = 1; public Peer Name10(int i) => new(); }
                internal sealed class Inner7 { public int Name17; }
                internal sealed class Outer7 { public Inner7 Name16 = new(); }
                internal static class Name5
                {
            // BEGIN_CITED
            internal const int Name1 = 64;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED
            internal const int Name2 = 4;
            // END_CITED
            // BEGIN_CITED
            internal const int Name3 = Name1 / Name2;
            // END_CITED
                    public static void Check(List<Item> Name4, List<Item> Name6, int value2, Ctx value4, int value6, Outer7 value7)
                    {
            // BEGIN_CITED
            if (Name4.Count > Name5.Name1 ||
                Name6.Count > Name5.Name1 ||
                Name4.Concat(Name6).Any(value =>
                {
                    value.Validate();
                    var value1 = value.Name7;
                    if (value1 is null)
                        return false;
                    if ((uint)value1.Name8 >= (uint)value2)
                        return true;
                    var value3 = value1.Name8 %
                        value4.Name9;
                    var value5 = value4.Name10(value3);
                    return value1 is not null &&
                        (value1.Name11 != value5.Name11 ||
                         value1.Name12 != value5.Name13 ||
                         value1.Name14 != value6 ||
                         value1.Name15.Count != value7.Name16.Name17);
                }))
            {
                throw new InvalidDataException(
                    "…");
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0113 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0113
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal static class Name10
                {
                    public static GenItem Name11(params object?[] args) => new();
                }
                internal static class Name2
                {
                    public const int Name3 = 1;
                }
                internal static class Name6
                {
                    public const int Name1 = 2;
                }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name1 { get; set; } = null!;
                    public GenItem Name11(params object?[] args) => this;
                    public GenItem Name3 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name11;
                    public const int Name3 = 1;
                    public const int Name8 = 1;
                    public static int[] value1;
                    public static int[] value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = Name2.Name3;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name4 = 2;   // <- MUST-FIRE here
            internal const int Name5 =
                Name6.Name1 * sizeof(int);
            internal const int Name7 =
                ((Name8 + Name5 + sizeof(ulong) - 1) / sizeof(ulong)) * sizeof(ulong);
            internal const int Name9 = Name4 * Name7;
            // END_CITED
                    internal static bool Fits(long used, long budget) => used + Name9 <= budget;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                value1[4] = Name10.Name11("…", value2[0]);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0114 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0114
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                    public static void Set(int first, int second) => (value1, value2) = (first, second);
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 1;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = 1;   // <- MUST-FIRE here
            // END_CITED
                    internal const int QualityGeneCount = Name2;
                    internal static bool OutOfRange(int locus, int perGene) => locus >= QualityGeneCount * perGene;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 < value2 || value2 != 1)   // <- MUST-NOT-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0115 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0115
            {
                internal static class Box { public const int Name1 = 8; }
                internal static class Holder
                {
                    private static List<int> MakeMutationCandidates() => new(Name1);
            // BEGIN_CITED
            internal const int Name1 = 8;   // <- MUST-FIRE here
            // END_CITED
                    private static void Sink(int a, int b) { }
                    internal static int Run(int value2, List<int> value3)
                    {
                        Sink(Box
            // BEGIN_CITED

                                    .Name1,
            // END_CITED
                            0);
            // BEGIN_CITED

                var value1 = Math.Min(value2, value3.Count);
            // END_CITED
                        return value1;
                    }
                }
            }
            """";

        private const string Source0116 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0116
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 8;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = Math.Min(Name1, value2);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        var _q = Enumerable.Empty<GenItem>()
            // BEGIN_CITED

                    .Take(Name1)
            // END_CITED
                        ;
                        return null;
                    }
                }
            }
            """";

        private const string Source0117 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0117
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static string? Name1;
                    public static double Name2;
                    public static double Name3;
                    public static double Name4;
                    public static List<GenItem> Name5;
                    public static int Name6;
                    public static double value;
                    public static double value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED
                Name1 ?? "…",
            // END_CITED
                        0);
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (!double.IsFinite(value1) || value1 <= 0 || value1 > 1 ||
                Name5 is null || Name5.Count == 0 ||
                Name5.Any(value => !double.IsFinite(value) || value <= -1 || value >= 1) ||
                Name5.Zip(Name5.Skip(1), (left, right) => right <= left).Any(value => value) ||
                Name6 < 1 ||
                !double.IsFinite(Name2) || Name2 < 0 || Name2 >= 1 ||   // <- MUST-NOT-FIRE here
                !double.IsFinite(Name3) || Name3 < 0 || Name3 > 1 ||
                !double.IsFinite(Name4) || Name4 < 0 || Name3 + Name4 > 1)
            {
                throw new InvalidDataException(
                    "…" +
                    "…");
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0118 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0118
            {
                internal sealed class Name7
                {
                    public const string Name13 = "…";
                    public double? Name15 { get; set; }
                    public Name7(string a, double b, string c, double[] d, int e, double f, string g, double h, double i) { }
                    public void Name17() { }
                }
                internal sealed class Holder
                {
                    public string? Name12, Name16, Name4;
                    public double? Name14, Name15, Name3, Name5, Name6;
                    public List<double>? Name1;
                    public int? Name2;
            // BEGIN_CITED
            internal Name7 Name8()
            {
            // END_CITED
            // BEGIN_CITED
                var value1 = new Name7(
                    Name12 ?? Name7.Name13,
                    Name14 ?? (Name15 is null ? 0.75 : 0.25),
                    Name16 ?? "…",
                    Name1?.ToArray() ?? [0.02, 0.03, 0.04, 0.05, 0.06, 0.07, 0.08, 0.10],   // <- MUST-FIRE here
                    Name2 ?? 4,
                    Name3 ?? 0.1,
                    Name4 ?? "…",
                    Name5 ?? 0.5,
                    Name6 ?? 0.25)
                {
                    Name15 = Name15
                };
                value1.Name17();
                return value1;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0119 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0119
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 32;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        var _q = Enumerable.Empty<GenItem>()
            // BEGIN_CITED

                        .Take(Name1)
            // END_CITED
                        ;
                        return null;
                    }
                }
            }
            """";

        private const string Source0120 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0120
            {
                internal sealed class Entry { public List<int> Name5 = new(); public string Name6 = ""; }
                internal sealed class Node { public bool Name11; public string Name12 = ""; }
                internal sealed class HolderNode { public Node? Name10; }
                internal sealed class Cand { public string Name17 = ""; }
                internal static class Name13 { public static Cand Name14(Node n) => new(); }
                internal sealed class Src4 { public List<HolderNode> Name9 = new(); }
                internal sealed class Src6 { public List<Cand> Name15 = new(); }
                internal static class Name4
                {
            // BEGIN_CITED
            internal const int Name1 = 5;   // <- MUST-NOT-FIRE here
            internal const int Name2 = 128;
            // END_CITED
                    private static string Name8() => "";
                    private static double Name16(int a, Cand b) => 0.0;
                    public static void Check(List<Entry> Name3, string Name7)
                    {
            // BEGIN_CITED
                if (Name3.Count > Name4.Name2 ||
                    Name3.Select(value => value.Name5.Count).Distinct().Count() > 1 ||
                    Name3.Select(value => value.Name6)
                        .Distinct(StringComparer.Ordinal).Count() != Name3.Count ||
                    !global::System.String.Equals(Name7, Name8(), global::System.StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "…");
                }
            // END_CITED
                    }
                    public static void AddIf(List<int> value1, int value2)
                    {
            // BEGIN_CITED
                if (value1.Count < Name4.Name2)
                {
                    value1.Add(value2);
                    return;
                }
            // END_CITED
                    }
                    public static void Rank(Src4 value4, Node value5, Src6 value6, int value7)
                    {
            // BEGIN_CITED
            var value3 = value4.Name9
                .Select(value => value.Name10)
                .Where(value => value?.Name11 == true &&
                    !global::System.String.Equals(value.Name12, value5.Name12, global::System.StringComparison.Ordinal))
                .Select(value => Name13.Name14(value!))
                .Concat(value6.Name15)
                .Select(value => new
                {
                    Value = value,
                    Distance = Name16(value7, value)
                })
                .OrderBy(value => value.Distance)
                .ThenBy(value => value.Value.Name17, StringComparer.Ordinal)
                .Take(Name4.Name1)
                .ToArray();
            if (value3.Length == 0)
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        // CC-2998: CC-0120 with its ranking handed on: the five nearest stand for all of them, and nothing says so.
        private const string Source2998 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_2998
            {
                internal sealed class Entry { public List<int> Name5 = new(); public string Name6 = ""; }
                internal sealed class Node { public bool Name11; public string Name12 = ""; }
                internal sealed class HolderNode { public Node? Name10; }
                internal sealed class Cand { public string Name17 = ""; }
                internal static class Name13 { public static Cand Name14(Node n) => new(); }
                internal sealed class Src4 { public List<HolderNode> Name9 = new(); }
                internal sealed class Src6 { public List<Cand> Name15 = new(); }
                internal static class Name4
                {
            // BEGIN_CITED
            internal const int Name1 = 5;   // <- MUST-FIRE here
            internal const int Name2 = 128;
            // END_CITED
                    private static string Name8() => "";
                    private static double Name16(int a, Cand b) => 0.0;
                    public static void Check(List<Entry> Name3, string Name7)
                    {
            // BEGIN_CITED
                if (Name3.Count > Name4.Name2 ||
                    Name3.Select(value => value.Name5.Count).Distinct().Count() > 1 ||
                    Name3.Select(value => value.Name6)
                        .Distinct(StringComparer.Ordinal).Count() != Name3.Count ||
                    !global::System.String.Equals(Name7, Name8(), global::System.StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "…");
                }
            // END_CITED
                    }
                    public static void AddIf(List<int> value1, int value2)
                    {
            // BEGIN_CITED
                if (value1.Count < Name4.Name2)
                {
                    value1.Add(value2);
                    return;
                }
            // END_CITED
                    }
                    public static string[] Rank(Src4 value4, Node value5, Src6 value6, int value7)
                    {
            // BEGIN_CITED
            var value3 = value4.Name9
                .Select(value => value.Name10)
                .Where(value => value?.Name11 == true &&
                    !global::System.String.Equals(value.Name12, value5.Name12, global::System.StringComparison.Ordinal))
                .Select(value => Name13.Name14(value!))
                .Concat(value6.Name15)
                .Select(value => new
                {
                    Value = value,
                    Distance = Name16(value7, value)
                })
                .OrderBy(value => value.Distance)
                .ThenBy(value => value.Value.Name17, StringComparer.Ordinal)
                .Take(Name4.Name1)
                .ToArray();
            if (value3.Length == 0)
                throw new InvalidDataException("…");
            return value3.Select(value => value.Value.Name17).ToArray();
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0121 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0121
            {
                internal static class Name2 { public const int Name1 = 4; }
                internal static class Holder
                {
                    private static IEnumerable<int> TakeImmigrants(List<int> p) => p.Take(Name1);
            // BEGIN_CITED
            internal const int Name1 = 4;   // <- MUST-FIRE here
            // END_CITED
                    internal static int Run(bool cond) => cond
            // BEGIN_CITED

                        ? Name2.Name1
            // END_CITED
                        : 0;
                }
            }
            """";

        private const string Source0122 =
            """"
            using System;
            namespace CanonicalCase_0122
            {
                internal static class Name5 { public const int Name6 = 1, Name7 = 2, Name8 = 3; }
                internal static class Name3 { public static string Name4(int a, int b, int c, int d, int e, int f) => ""; }
                internal static class Holder
                {
            // BEGIN_CITED
            internal static int Name0(ulong value1) => value1 switch
            {
                < 4UL => 0,   // <- MUST-FIRE here
                < 16UL => 1,
                < 64UL => 2,
                _ => 3
            };
            // END_CITED
            // BEGIN_CITED
            internal static ulong Name1(int value2) => value2 switch
            {
                0 => 0UL,
                1 => 4UL,
                2 => 16UL,
                3 => 64UL,
                _ => throw new ArgumentOutOfRangeException(nameof(value2))
            };
            // END_CITED
            // BEGIN_CITED
            internal static string Name2 { get; } =
                Name3.Name4(
                    Name5.Name6,
                    Name5.Name7,
                    Name5.Name8,
                    4,
                    16,
                    64);
            // END_CITED
                }
            }
            """";

        private const string Source0123 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0123
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static readonly IReadOnlyList<double> Name1 =
                Array.AsReadOnly(new[] { 0.01, 0.02, 0.03, 0.04, 0.05 });   // <- MUST-FIRE here
            // END_CITED
                    internal static int Models()
                    {
                        var count = 0;
                        foreach (var index in Enumerable.Range(0, Name1.Count))
                            count += index >= 0 ? 1 : 0;
                        return count;
                    }

                    internal static double Threshold(int index)
                    {
                        if ((uint)index >= (uint)Name1.Count)
                            throw new ArgumentOutOfRangeException(nameof(index));
                        return Name1[index];
                    }
                }
            }
            """";

        private const string Source0124 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0124
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name8 { get; set; } = null!;
                    public GenItem Name9 { get; set; } = null!;
                }
                internal class Name11 : GenItem { public Name11(params object?[] args) : base(args) { }  }
                internal class Name4 : GenItem { public Name4(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name10(params object?[] args) => new();
                    protected static GenItem Name3(params object?[] args) => new();
                    public static int Name5;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static int Name9;
                    public static GenItem value1;
                    public static int value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static double[] MakeQualityCases() => new double[Name1];
            // BEGIN_CITED
            internal const int Name1 = 5;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const int Name2 = 4;
            private static double Name3(
                Name4 value1,
                double value2,
                int value3) => value3 switch
                {
                    0 => value1.Name5,
                    1 => value1.Name6,
                    2 => value1.Name7,
                    3 => value1.Name8,
                    4 => value2,
                    _ => throw new ArgumentOutOfRangeException(nameof(value3))
                };
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal static double Name10(
                Name11 value1,
                int value3) => value3 switch
                {
                    0 => value1.Name5,
                    1 => value1.Name6,
                    2 => value1.Name7,
                    3 => value1.Name8,
                    4 => value1.Name9,
                    _ => throw new ArgumentOutOfRangeException(nameof(value3))
                };
            // END_CITED
                }
            }
            """";

        private const string Source0125 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0125
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 5;   // <- MUST-FIRE here
            internal const int Name2 = 4;
            internal const int Name3 = 1;
            internal const int Name4 = 20;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                    throw new InvalidDataException("…");
                var value1 = 1UL;
                while (value1 <= checked((ulong)value2) / Name2)
                    value1 = checked(value1 * Name2);
                var value3 = value1;
                var value4 = 1;
                while (value4 < Name1 &&
                       value3 >= Name2)
                {
                    value3 /= Name2;
                    value4++;
                }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name5 = 4;
            // END_CITED
                }
            }
            """";

        private const string Source0126 =
            """"
            using System;
            using System.Linq;
            namespace CanonicalCase_0126
            {
                internal static class Holder
                {
                    public static void Check(double[]? value1)
                    {
            // BEGIN_CITED
            if (value1 is { Length: > 256 } ||   // <- MUST-NOT-FIRE here
                value1 is not null &&
                (value1.Any(value => !double.IsFinite(value)) ||
                 value1.Select(BitConverter.DoubleToInt64Bits)
                     .Distinct().Count() != value1.Length))
            {
                throw new ArgumentException("…", nameof(value1));
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0127 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0127
            {
                internal sealed class Elem { public int Name1; }
                internal static class Holder
                {
                    internal static void Run(Elem[] value1)
                    {
            // BEGIN_CITED
            if (value1.Length == 0 || value1.Any(value => value.Name1 is < 1 or > 3))   // <- MUST-NOT-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0128 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0128
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    protected static GenItem Name2(params object?[] args) => new();
                    public static long value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static int Name1(int value1)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value1);
                return (int)((int.MaxValue - (value1 - 1L)) / value1);   // <- MUST-NOT-FIRE here
            }
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal static void Name2(int value1, int value2)
            {
                if (value2 < 0 || value2 > Name1(value1))
                    throw new ArgumentOutOfRangeException(nameof(value2));
            }
            // END_CITED
                }
            }
            """";

        private const string Source0129 =
            """"
            using System;
            namespace CanonicalCase_0129
            {
                internal static class Name2
                {
            // BEGIN_CITED
            internal const int Name1 = 1_024;   // <- MUST-FIRE here
            // END_CITED
                    public static ulong Clamp(ulong value2)
                    {
            // BEGIN_CITED
            var value1 = Math.Min(value2, (ulong)Name2.Name1);
            // END_CITED
                        return value1;
                    }
                }
            }
            """";

        private const string Source0130 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0130
            {
                internal static class Name3 { public const int Name4 = 10; }
                internal static class Name6 { public const int Name7 = 20; }
                internal static partial class Part0
                {
            // BEGIN_CITED
            internal const int Name1 = 100;   // <- MUST-FIRE here
            private const int Name2 =
                Name1 +
                2 * Name3.Name4;
            // END_CITED
                }
                internal static class Part1
                {
            // BEGIN_CITED

            internal const int Name1 = 100;
            // END_CITED
            // BEGIN_CITED

            internal const int Name5 =
                Name6.Name7 * 2 +
            // END_CITED
                        1;
                }
                internal static partial class Part0
                {
                    internal static bool Check(int value2, int value3)
                    {
            // BEGIN_CITED
            var value1 = value2 >= Name1;
            // END_CITED
                        if (
            // BEGIN_CITED
            value3 < Name1
            // END_CITED
                            ) { throw new InvalidDataException("…"); }
                        return value1;
                    }
                }
            }
            """";

        private const string Source0131 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0131
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal static class Name2
                {
                    public const int Name3 = 1;
                }
                internal static class Name5
                {
                    public const int Name6 = 2;
                }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name10;
                    public static int Name11;
                    public const int Name6 = 1;
                    public static int Name8;
                    public static int Name9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static void CheckStallAndFirstPop(ulong evals, int limit) { if (evals > Name3 || limit > Name4) throw new InvalidOperationException(); }
            // BEGIN_CITED
            internal const ulong Name1 =
                Name2.Name3;
            internal const int Name4 =
                Name5.Name6 + 1;   // <- MUST-NOT-FIRE here
            internal const int Name7 =
            // END_CITED
            1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const ulong Name3 = 100_000_000UL;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED

                    Name8,
                    Name9,
                    Name10,
                    Name11,
            // END_CITED
                        0);
                        return null;
                    }
                }
            }
            """";

        private const string Source0132 =
            """"
            using System;
            namespace CanonicalCase_0132
            {
                internal sealed class Box { public double Name4; }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const double Name1 = 1e-10;   // <- MUST-FIRE here
            internal const double Name2 = 1e-6;
            internal const double Name3 = 0.95;
            // END_CITED
                    public static bool Check(double value1, Box value2, double value3)
                    {
            // BEGIN_CITED
            if (!double.IsFinite(value1) ||
                value1 is < -1.0 or > 1.0)
                throw new ArgumentOutOfRangeException(nameof(value1));
            // END_CITED
            // BEGIN_CITED
            var value4 = value2.Name4 >= Name1;
            return value3 >= Name1;
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0133 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0133
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal const double Name1 = 0.90;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal const int Name2 = 3;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal const int Name3 = 4;
            // END_CITED
                    internal static Func<int, double> Run(double value2) =>
            // BEGIN_CITED

            value1 => Name1 / value2 +   // <- MUST-NOT-FIRE here
            // END_CITED
                        0.0;
                }
            }
            """";

        private const string Source0134 =
            """"
            using System.Linq;
            namespace CanonicalCase_0134
            {
                internal sealed class Holder
                {
            // BEGIN_CITED
            internal ulong[] Name1 { get; } = new ulong[7];   // <- MUST-FIRE here
            internal double[] Name2 { get; } = new double[4];
            // END_CITED
                    public static double[] Run(double[] value2)
                    {
            // BEGIN_CITED
            var value1 = value2
                    .Take(4)
                    .Concat(Enumerable.Repeat(double.NegativeInfinity, 4))
                    .Take(4);
            // END_CITED
                        return value1.ToArray();
                    }
                }
            }
            """";

        private const string Source0135 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0135
            {
                internal static class Holder
                {
                    public static void Check(int value2, List<int> value3, int[] value4)
                    {
            // BEGIN_CITED
            global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value2, 2, nameof(value2));   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED
            if (value3.Count < 2)   // <- MUST-NOT-FIRE here
                throw new ArgumentException("…");
            // END_CITED
            // BEGIN_CITED
                if (value4.Length < 2)   // <- MUST-NOT-FIRE here
                    throw new ArgumentException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0136 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0136
            {
                internal static class Name3 { public const int Name4 = 1; }
                internal static class Name5 { public const int Name6 = 2; }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 7;   // <- MUST-NOT-FIRE here
            internal const int Name2 = 64;
            // END_CITED
                    private static void Sink(int a, int b, int c) { }
                    internal static void Run()
                    {
                        Sink(
            // BEGIN_CITED

                    Name3.Name4,
                    Name5.Name6,
            // END_CITED
                            0);
                    }
                }
            }
            """";

        private const string Source0137 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0137
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name2 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name3;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static void Set(int value) => value1 = value;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static void LoopCarriedCount() { for (var i = 0; i < Name2; i++) Touch(); }
            // BEGIN_CITED
            private const double Name1 = 1e-15;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = 3;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 <= Name1)
                return Math.Max(value2, 0.0);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            for (var value3 = 0;
                 value3 < Name3.Name2;
                 value3++)
            {
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0138 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0138
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    protected static GenItem Name2(params object?[] args) => new();
                    public static int value;
                    public static List<GenItem> value1;
                    public static int value2;
                    public static int[] value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            private static double Name1(IReadOnlyList<double> value1)   // <- MUST-NOT-FIRE here
            {
                var value2 = Name2(value1);
                return Name2(value1.Select(value => Math.Abs(value - value2)).ToArray());
            }
            private static double Name2(IReadOnlyList<double> value1)
            {
                if (value1.Count == 0)
                    throw new ArgumentException("…", nameof(value1));
                var value3 = value1.Order().ToArray();
                var value4 = value3.Length / 2;
                return (value3.Length & 1) != 0
                    ? value3[value4]
                    : 0.5 * value3[value4 - 1] + 0.5 * value3[value4];
            }
            // END_CITED
                }
            }
            """";

        private const string Source0139 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0139
            {
                internal static class Holder
                {
                    internal static int M0()
                    {
            // BEGIN_CITED
            Span<byte> value1 = stackalloc byte[256];   // <- MUST-FIRE here
            // END_CITED
                        return value1.Length;
                    }
                    internal static int M1()
                    {
            // BEGIN_CITED

                Span<byte> value2 = stackalloc byte[8192];
            // END_CITED
                        return value2.Length;
                    }
                    internal static int M2()
                    {
            // BEGIN_CITED

            Span<byte> value1 = stackalloc byte[256];
            // END_CITED
                        return value1.Length;
                    }
                }
            }
            """";

        private const string Source0140 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0140
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal sealed class Name1
                {
                    private readonly int _minRows;
                    private readonly int _minActive;
                    private readonly int _minInactive;
                    private readonly int _minPeriods;
                    private readonly double _minScore;
                    private readonly double _minBound;
                    internal Name1(string id, int minRows, int minActive, int minInactive, int minPeriods, double minScore, double minBound = 0.0)
                    {
                        _minRows = minRows;
                        _minActive = minActive;
                        _minInactive = minInactive;
                        _minPeriods = minPeriods;
                        _minScore = minScore;
                        _minBound = minBound;
                    }

                    internal bool Passes(int rows, int active, int inactive, int periods, double score, double bound) =>
                        rows >= _minRows && active >= _minActive && inactive >= _minInactive && periods >= _minPeriods && score > _minScore && bound > _minBound;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name2(params object?[] args) => new();
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static Name1 Name2(string value1, double value2) =>
                new(value1, 4_000, 200, 200, 1, value2);   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal static Name1 Name3 { get; } = new(
                "…",
                4_000,
                200,
                200,
                1,
                0.0,
                0.0);
            // END_CITED
                }
            }
            """";

        private const string Source0141 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0141
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal sealed class Gate
                {
                    private readonly int _minRows;
                    private readonly int _minGroups;
                    private readonly int _minPeriods;
                    private readonly double _minScore;
                    private readonly double _minBound;
                    internal Gate(string id, int minRows, int minGroups, int minPeriods, double minScore, double minBound)
                    {
                        _minRows = minRows;
                        _minGroups = minGroups;
                        _minPeriods = minPeriods;
                        _minScore = minScore;
                        _minBound = minBound;
                    }

                    internal bool Passes(int rows, int groups, int periods, double score, double bound) =>
                        rows >= _minRows && groups >= _minGroups && periods >= _minPeriods && score > _minScore && bound > _minBound;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        var gate = new Gate(
            // BEGIN_CITED
            "…",
            2,   // <- MUST-FIRE here
            1,
            1,
            0.0,
            // END_CITED
                        0.0);
                        return null;
                    }
                }
            }
            """";

        private const string Source0142 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0142
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static double value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (!double.IsFinite(value1) || value1 < 0 || value1 > 255 ||   // <- MUST-NOT-FIRE here
                value1 != Math.Truncate(value1))
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0143 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0143
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static List<GenItem> value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1.Count == 128)   // <- MUST-NOT-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0144 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0144
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name1 { get; set; } = null!;
                    public GenItem Name2 { get; set; } = null!;
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name4 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int Name2;
                    public static int Name3;
                    public static int Name4;
                    public static GenItem value1;
                    public static GenItem value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        if (
            // BEGIN_CITED
            value1.Name1 && value1.Name2 >= value2.Name3 && value1.Name4 >= 1 &&   // <- MUST-NOT-FIRE here
            // END_CITED
                        false) { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0145 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0145
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal sealed class Gate
                {
                    private readonly int _minPeriods;
                    private readonly double _minScore;
                    private readonly double _minBound;
                    internal Gate(string id, int minPeriods, double minScore, double minBound)
                    {
                        _minPeriods = minPeriods;
                        _minScore = minScore;
                        _minBound = minBound;
                    }

                    internal bool Passes(int periods, double score, double bound) =>
                        periods >= _minPeriods && score > _minScore && bound > _minBound;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        var gate = new Gate(
                        "…",
            // BEGIN_CITED
            1,   // <- MUST-FIRE here
            0.0,   // <- MUST-FIRE here
            0.0);   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0146 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0146
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name8 { get; set; } = null!;
                }
                internal class Name2 : GenItem { public Name2(params object?[] args) : base(args) { }  }
                internal class Name3 : GenItem { public Name3(params object?[] args) : base(args) { }  }
                internal class Name4 : GenItem { public Name4(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    public static int Name5;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static GenItem value1;
                    public static GenItem value2;
                    public static GenItem value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static bool Name1(Name2 value1, Name3 value2, Name4 value3) =>
                value1.Name5 >= value2.Name6 &&   // <- MUST-NOT-FIRE here
                value3.Name7 >= value2.Name8;
            // END_CITED
                }
            }
            """";

        private const string Source0147 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0147
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal const double Name1 = 32.0;   // <- MUST-NOT-FIRE here
            internal const double Name2 = 1_048_576.0;
            // END_CITED
                    internal static void Run(double value1)
                    {
            // BEGIN_CITED

            if (value1 is >= Name1 and <= Name2)
                throw new InvalidDataException("…");
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0148 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0148
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static int ResolveBootstrapJobs(int? h) => h ?? Name1;
            // BEGIN_CITED
            internal const int Name1 = 4_096;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0149 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0149
            {
                namespace Name4.Name5.Name6.Name7
                {
                    internal enum Name10 { Name11 }
                    internal sealed class Name8Attribute : Attribute { public Name10 Name9 { get; set; } }
                }
                internal static class Name3 { public const long Name1 = 5L << 30; }
                internal sealed class Holder
                {
                    private static void CheckAvailableBytes(long b) { if (b < Name1) throw new InvalidOperationException(); }
            // BEGIN_CITED
            internal const long Name1 = 5L << 30;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal long Name2 { get; init; } = Name3.Name1;
            // END_CITED
            // BEGIN_CITED

            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public int? Name4 { get; init; }
            // END_CITED
                    public int Target { get; set; }
                }
            }
            """";

        private const string Source0150 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0150
            {

                internal static class GenericBclExtensions
                {
                    extension(string)
                    {
                        public static bool Name1(string? s) => string.IsNullOrEmpty(s);
                        public static bool Name2(string? s) => string.IsNullOrEmpty(s);
                        public static string Name4(IFormatProvider? p, string f, params object?[] a) => f;
                        public static string Name4(string f, params object?[] a) => f;
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name7(string sep, IEnumerable<string> values) => string.Join(sep, values);
                        public static string Name7(string sep, params object?[] values) => sep;
                        public static bool Name15(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                        public static string Name16(string sep, IEnumerable<string> values, StringComparison c = StringComparison.Ordinal) => string.Join(sep, values);
                        public static string Name16(string? a, object? b, StringComparison c = StringComparison.Ordinal) => a ?? "";
                    }
                    extension(string s)
                    {
                        public bool Name6(string prefix, StringComparison c) => s.StartsWith(prefix, c);
                        public string[] Name7(char ch) => s.Split(ch);
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name2<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name6<T>(T[] items) => items;
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                        public static T[] Name8<T>() => Array.Empty<T>();
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension(double)
                    {
                        public static double Name6 => double.NaN;
                    }
                    extension(TimeSpan)
                    {
                        public static TimeSpan Name1(double v) => TimeSpan.FromHours(v);
                        public static TimeSpan Name2(double v) => TimeSpan.FromDays(v);
                    }
                    extension(TimeSpan ts)
                    {
                        public double Name12 => ts.TotalSeconds;
                    }
                    extension(CancellationToken)
                    {
                        public static CancellationToken Name3 => CancellationToken.None;
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name1() => seq;
                        public IEnumerable<T> Name1(IEqualityComparer<T> cmp) => seq;
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> key) => seq;
                        public IEnumerable<T> Name3(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name3(object? a = null, object? b = null) => seq;
                        public IEnumerable<T> Name4() => seq;
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name5(IEnumerable<T> other) => seq;
                        public IEnumerable<T> Name6(object? a = null) => seq;
                        public IEnumerable<T> Name7<TKey>(Func<T, TKey> key, IEqualityComparer<TKey>? cmp = null) => seq;
                        public IEnumerable<T> Name8(params object?[] args) => seq;
                        public IEnumerable<T> Name9() => seq;
                        public Dictionary<TKey, TVal> Name11<TKey, TVal>(Func<T, TKey> k, Func<T, TVal> v, IEqualityComparer<TKey>? cmp = null) where TKey : notnull => new();
                        public IEnumerable<TRes> Name25<TRes>(Func<T, IEnumerable<TRes>> sel) => Enumerable.Empty<TRes>();
                    }
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                    extension<TKey, TVal>(Dictionary<TKey, TVal> dict) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => dict[k] = v;
                    }
                }

                internal unsafe struct PtrNode { public ulong Name1; public ulong Name2; public long Name7; public long Name8; public long Name9; public int value3; public int value4; public int value5; public int value7; public int value12; public int value15; public fixed int value8[4]; public fixed int value9[4]; }
                internal class GenItem : IDisposable, IEnumerable<GenItem>
                {
                    public GenItem(params object?[] args) { }
                    public int Count { get; set; }
                    public int Length { get; set; }
                    public GenItem this[int index] { get => this; set { } }
                    public void Dispose() { }
                    public IEnumerator<GenItem> GetEnumerator() => Enumerable.Empty<GenItem>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    public static implicit operator int(GenItem g) => 0;
                    public static implicit operator long(GenItem g) => 0L;
                    public static implicit operator ulong(GenItem g) => 0UL;
                    public static implicit operator double(GenItem g) => 0.0;
                    public static implicit operator string(GenItem g) => "";
                    public static implicit operator bool(GenItem g) => false;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name2;
                    public static void Set(int value) => Name2 = value;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 1_000_000;   // <- MUST-FIRE here
            // END_CITED
                    internal int Window { get; init; } = Name1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (Name2 is <= 0 or > 100_000_000)   // <- MUST-NOT-FIRE here
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-0101")]
        public Task CC0101Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0101",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0101);

        [Fact(DisplayName = "CC-0102")]
        public Task CC0102Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0102",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0102);

        [Fact(DisplayName = "CC-0103")]
        public Task CC0103Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0103",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0103);

        [Fact(DisplayName = "CC-0104")]
        public Task CC0104Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0104",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0104);

        [Fact(DisplayName = "CC-0105")]
        public Task CC0105Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0105",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0105);

        [Fact(DisplayName = "CC-0106")]
        public Task CC0106Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0106",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0106);

        [Fact(DisplayName = "CC-0107")]
        public Task CC0107Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0107",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0107);

        [Fact(DisplayName = "CC-0108")]
        public Task CC0108Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0108",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0108);

        [Fact(DisplayName = "CC-0109")]
        public Task CC0109Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0109",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0109);

        [Fact(DisplayName = "CC-0110")]
        public Task CC0110Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0110",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0110);

        [Fact(DisplayName = "CC-0111")]
        public Task CC0111Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0111",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0111);

        [Fact(DisplayName = "CC-0112")]
        public Task CC0112Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0112",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0112);

        [Fact(DisplayName = "CC-0113")]
        public Task CC0113Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0113",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0113);

        [Fact(DisplayName = "CC-0114")]
        public Task CC0114Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0114",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0114);

        [Fact(DisplayName = "CC-0115")]
        public Task CC0115Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0115",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0115);

        [Fact(DisplayName = "CC-0116")]
        public Task CC0116Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0116",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0116);

        [Fact(DisplayName = "CC-0117")]
        public Task CC0117Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0117",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0117);

        [Fact(DisplayName = "CC-0118")]
        public Task CC0118Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0118",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0118);

        [Fact(DisplayName = "CC-0119")]
        public Task CC0119Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0119",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0119);

        [Fact(DisplayName = "CC-0120")]
        public Task CC0120Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 23 Dec 2026 (TakenCounts, 01864b5; CC-1756, CC-1758..1761, CC-1765): Take(5) loses nothing when only Length == 0 is checked.
                "CC-0120",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source0120);

        [Fact(DisplayName = "CC-2998")]
        public Task CC2998Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2998",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2998);

        [Fact(DisplayName = "CC-0121")]
        public Task CC0121Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0121",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0121);

        [Fact(DisplayName = "CC-0122")]
        public Task CC0122Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0122",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0122);

        [Fact(DisplayName = "CC-0123")]
        public Task CC0123Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0123",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0123);

        [Fact(DisplayName = "CC-0124")]
        public Task CC0124Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0124",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0124);

        [Fact(DisplayName = "CC-0125")]
        public Task CC0125Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0125",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0125);

        [Fact(DisplayName = "CC-0126")]
        public Task CC0126Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0126",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0126);

        [Fact(DisplayName = "CC-0127")]
        public Task CC0127Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0127",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0127);

        [Fact(DisplayName = "CC-0128")]
        public Task CC0128Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0128",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0128);

        [Fact(DisplayName = "CC-0129")]
        public Task CC0129Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0129",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0129);

        [Fact(DisplayName = "CC-0130")]
        public Task CC0130Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0130",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0130);

        [Fact(DisplayName = "CC-0131")]
        public Task CC0131Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0131",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0131);

        [Fact(DisplayName = "CC-0132")]
        public Task CC0132Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0132",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0132);

        // Overwatch ruling (21 Dec, d294f4082): formula coefficient is MUST-NOT-FIRE (NoLimit).
        [Fact(DisplayName = "CC-0133")]
        public Task CC0133Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0133",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0133);

        [Fact(DisplayName = "CC-0134")]
        public Task CC0134Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0134",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0134);

        [Fact(DisplayName = "CC-0135")]
        public Task CC0135Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0135",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0135);

        [Fact(DisplayName = "CC-0136")]
        public Task CC0136Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0136",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0136);

        [Fact(DisplayName = "CC-0137")]
        public Task CC0137Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0137",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrClamp,
                Source0137);

        [Fact(DisplayName = "CC-0138")]
        public Task CC0138Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0138",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0138);

        [Fact(DisplayName = "CC-0139")]
        public Task CC0139Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0139",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0139);

        [Fact(DisplayName = "CC-0140")]
        public Task CC0140Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0140",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0140);

        [Fact(DisplayName = "CC-0141")]
        public Task CC0141Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0141",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0141);

        [Fact(DisplayName = "CC-0142")]
        public Task CC0142Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0142",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0142);

        [Fact(DisplayName = "CC-0143")]
        public Task CC0143Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0143",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0143);

        [Fact(DisplayName = "CC-0144")]
        public Task CC0144Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 23 Dec 2026 (PR-8b, 8f8e62e; CC-2015, CC-2255): a bound inside a condition that throws takes part in a refusal and is not reported.
                "CC-0144",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0144);

        [Fact(DisplayName = "CC-0145")]
        public Task CC0145Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0145",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0145);

        [Fact(DisplayName = "CC-0146")]
        public Task CC0146Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0146",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0146);

        [Fact(DisplayName = "CC-0147")]
        public Task CC0147Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0147",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0147);

        [Fact(DisplayName = "CC-0148")]
        public Task CC0148Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0148",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0148);

        [Fact(DisplayName = "CC-0149")]
        public Task CC0149Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0149",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0149);

        [Fact(DisplayName = "CC-0150")]
        public Task CC0150Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0150",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0150);
    }
}
