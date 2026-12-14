using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch6Tests
    {
        private const string Source0251 =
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
            namespace CanonicalCase_0251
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    public static int Name2;
                    public static int Name3;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                Name1(value1, TimeSpan.FromSeconds(600),   // <- MUST-FIRE here
                    "…", value2);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                Name1(value1, Name2,
            // END_CITED
                        0);
                        return null;
                    }
                }
                internal unsafe class Part2 : SharedContext
                {
            // BEGIN_CITED

            internal static TimeSpan Name3 { get; } = TimeSpan.FromSeconds(120);
            // END_CITED
                }
            }
            """";

        private const string Source0252 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0252
            {
                internal sealed class Holder
                {
                    private int Name1, Name2, Name3, Name4, Name5, Name6;
                    private static void Sink(int a) { }
                    internal void M0(int value1)
                    {
            // BEGIN_CITED
            if (value1 < 4)   // <- MUST-FIRE here
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value1),
                    "…");
            }
            Name1 = value1;
            Name2 = value1 == 4
                ? 1
                : Math.Max(2, value1 / 3);
            Name3 = value1 == 4
                ? 1
                : value1 - Name2;
            Name4 = 1;
            Name5 = 1;
            // END_CITED
                        Sink(
            // BEGIN_CITED

                Math.Max(4, Environment.ProcessorCount));
            // END_CITED
            // BEGIN_CITED

            var value2 = Name6
            // END_CITED
                            ;
                    }
                }
            }
            """";

        private const string Source0253 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0253
            {
                internal enum Name9 { Name10, Name11, Name12 }
                internal sealed class Item1 { public int Name2; }
                internal sealed class V2 { public Item1[] Name1 = Array.Empty<Item1>(); }
                internal sealed class Item3 { public string Name4 = ""; }
                internal sealed class V4 { public List<Item3> Name3 = new(); }
                internal sealed class V7 { public int[] Name5 = Array.Empty<int>(); }
                internal static class Holder
                {
                    private const string value11 = "other";
                    private static string Name6(Item1 a, int b, bool value9, bool value10) => "";
                    private static string Name7(Item1 a, int b) => "";
                    private static string Name8(Item1 a, int b, Name9 c) => "";
                    internal static string M0(V2 value2, int value3, V4 value4, V7 value7)
                    {
            // BEGIN_CITED
            var value1 = value2.Name1[value3];
            if (value1.Name2 < 0 || value1.Name2 >= value4.Name3.Count)
                throw new InvalidDataException("…");
            var value5 = value4.Name3[value1.Name2].Name4;
            var value6 = value7.Name5[value3];
            var value8 = value5 switch
            {
                "…" => Name6(value1, value6, value9: true, value10: false),
                "…" => Name6(value1, value6, value9: false, value10: false),
                "…" => Name6(value1, value6, value9: false, value10: true),
                "…" => Name7(value1, value6),
                "…" => Name8(value1, value6, Name9.Name10),
                "…" => Name8(value1, value6, Name9.Name11),
                "…" => Name8(value1, value6, Name9.Name12),
                value11 => throw new NotSupportedException(
                    "…")
            // END_CITED
                        };
                        return value8;
                    }
                    internal static void M1()
                    {
            // BEGIN_CITED

                throw new NotSupportedException("…");
            // END_CITED
                    }
                    internal static void M2()
                    {
            // BEGIN_CITED

                throw new NotSupportedException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0254 =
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
            namespace CanonicalCase_0254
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public bool RunPart(ulong swU, int swI, string swS)
                    {
                        bool LocalCatch() { try { Touch(); }
            // BEGIN_CITED
            catch (InvalidOperationException)   // <- MUST-FIRE here
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            // END_CITED
                        return false; }
                        return true; }
                        return false;
                    }
                }
                internal unsafe class Part1 : SharedContext
                {
                    public bool RunPart(ulong swU, int swI, string swS)
                    {
                        bool LocalCatch() { try { Touch(); }
            // BEGIN_CITED

            catch (InvalidOperationException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            // END_CITED
                        return false; }
                        return true; }
                        return false;
                    }
                }
            }
            """";

        private const string Source0255 =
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
            namespace CanonicalCase_0255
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
                internal static class Name4
                {
                    public static GenItem Name5(params object?[] args) => new();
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
                    public GenItem Name2 { get; set; } = null!;
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name5(params object?[] args) => this;
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name1;
                    public static int Name2;
                    public static int Name3;
                    public static int Name5;
                    public static GenItem value1;
                    public static int value2;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1.Name1.Name2 &&
                value1.Name1.Name3 != 0)
                throw new NotSupportedException(
                    "…");
            var value2 = Name4.Name5(
            // END_CITED
                        );
                        return null;
                    }
                }
            }
            """";

        private const string Source0256 =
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
            namespace CanonicalCase_0256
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public const int Name1 = 1;
                    public static int value1;
                    public static List<GenItem> value2;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 16;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            for (var value1 = 0; value1 < value2.Count; value1 += Name1) { /* one batch of at most Name1 items */ }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0257 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0257
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private const int Name1 = 256;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            private const int Name2 = 16;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            private const long Name3 = 65536;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0258 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0258
            {
                internal static class Ext
                {
                    extension(string)
                    {
                        public static bool Name4(string? s) => string.IsNullOrEmpty(s);
                    }
                }
                internal sealed class V2 { public object? Name1; public string? Name2; public string? Name3; }
                internal static class Holder
                {
                    internal static void Run(int value1, V2? value2)
                    {
            // BEGIN_CITED
            if (++value1 > 1024 || value2 is null || value2.Name1 is not null || (value2.Name2 is not null ? 1 : 0) +   // <- MUST-FIRE here
            // END_CITED
                            0 > 1) { }
                        if (value2 is not null && (
            // BEGIN_CITED

                value2.Name2?.Length > 1024 || value2.Name3 is not null &&
            // END_CITED
                            true)) { }
                        if (value2?.Name3 is not null &&
            // BEGIN_CITED

                (string.Name4(value2.Name3) || value2.Name3.Length > 128 ||
            // END_CITED
                            false)) { }
                    }
                }
            }
            """";

        private const string Source0259 =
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
            namespace CanonicalCase_0259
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public const int Name1 = 1;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 20;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0260 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0260
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 8;
            internal const int Name2 = 8;
            internal const int Name3 = Name1 + Name2;
            internal const ulong Name4 = (1UL << (64 - Name3)) - 1UL;   // <- MUST-NOT-FIRE here
            // END_CITED
                    internal static ulong Pack(ulong value2, byte value3, byte value4)
                    {
            // BEGIN_CITED

                ulong value1 = (value2 & 0xFFFFFFFFFFFFUL) << 16 |   // <- MUST-FIRE here
                    ((ulong)value3 & 0xFFUL) << 8 |
                    ((ulong)value4 & 0xFFUL);
            // END_CITED
                        return value1;
                    }
                }
            }
            """";

        private const string Source0261 =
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
            namespace CanonicalCase_0261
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public const long Name1 = 1;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part2 : SharedContext
                {
            // BEGIN_CITED

            private const long Name1 = 4L * 1024 * 1024;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0262 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0262
            {
                internal static class Ext
                {
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<T> Name2<TKey>(Func<T, TKey> k) => seq.OrderBy(k);
                        public IEnumerable<T> Name4<TKey>(Func<T, TKey> k, IEqualityComparer<TKey> c) => seq;
                    }
                }
                internal sealed class Item { public int Name3; public string Name5 = ""; }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const double Name1 = 10_000;   // <- MUST-FIRE here
            // END_CITED
                    private static void Accept(IEnumerable<Item> q) { }
                    internal static Item[] Run(List<Item> seq, List<Item> value3)
                    {
                        Accept(seq
            // BEGIN_CITED

                                 .Name2(value1 => value1.Name3).Name4(value1 => value1.Name5, StringComparer.Ordinal).Take(5))   // <- MUST-FIRE here
            // END_CITED
                            ;
            // BEGIN_CITED

                var value2 = value3.Take(25).ToArray();   // <- MUST-FIRE here
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0263 =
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
            namespace CanonicalCase_0263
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
                    public GenItem Name10(params object?[] args) => this;
                    public GenItem Name2(params object?[] args) => this;
                    public GenItem Name4(params object?[] args) => this;
                    public GenItem Name5(params object?[] args) => this;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name8(params object?[] args) => this;
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name1;
                    public static int Name10;
                    protected static GenItem Name11(params object?[] args) => new();
                    public static int Name2;
                    public static GenItem Name3;
                    public static int Name4;
                    public static int Name5;
                    public static GenItem Name6;
                    public static int Name7;
                    public static int Name8;
                    public static GenItem Name9;
                    public static int value1;
                    public static GenItem[] value2;
                    public static int value3;
                    public static int value4;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            return value1 <= 1_000_000 ? Name1.Name2(Name3.Name4(value2[0].Name5(), value1), value2[0].Name6.Name7, true) : Name1.Name8(Name9.Name2(value2[0].Name6.Name7), "…");   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            return value1 <= 1_000_000 ? Name1.Name2(Name3.Name10(value2[0].Name5(), value2[1].Name5(), value1), value2[0].Name6.Name7, true) : Name1.Name8(Name9.Name2(value2[0].Name6.Name7), "…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part2 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                Name11(value1 >= value3 && value1 <= 1_000_000, value4, "…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0264 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0264
            {
                internal static class Ext
                {
                    extension(Math)
                    {
                        public static double Name1(double x) => Math.Abs(x);
                    }
                }
                internal static class Holder
                {
                    internal static double M0(double value7, double value8, double value9, double value10, double value11, double value12, double value13, double value14, double value15)
                    {
            // BEGIN_CITED
            const int value1 = 256;   // <- MUST-FIRE here
            const double value2 = 3e-14;
            const double value3 = 1e-300;
            // END_CITED
            // BEGIN_CITED

            for (var value4 = 1; value4 <= value1; value4++)
            {
                var value5 = 2d * value4;
                var value6 = value4 * (value7 - value4) * value8 /
                                  ((value9 + value5) * (value10 + value5));
                value11 = 1d + value6 * value11;
                if (Math.Name1(value11) < value3)
                    value11 = value3;
                value12 = 1d + value6 / value12;
                if (Math.Name1(value12) < value3)
                    value12 = value3;
                value11 = 1d / value11;
                value13 *= value11 * value12;
                value6 = -(value10 + value4) * (value14 + value4) * value8 /
                              ((value10 + value5) * (value15 + value5));
                value11 = 1d + value6 * value11;
            // END_CITED
                        }
                        return value13 + value2;
                    }
                    internal static double M1()
                    {
            // BEGIN_CITED

            const int value16 = 256;
            const double value2 = 3e-14;
            const double value3 = 1e-300;
            // END_CITED
                        return value16 + value2 + value3;
                    }
                }
            }
            """";

        private const string Source0265 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0265
            {
                internal enum Name2 { Name3 }
                internal sealed class Name1Attribute : Attribute { public Name1Attribute(Name2 a) { } }
                public enum Name5 { Zero = 0, Name10 = 1 }
            // BEGIN_CITED
            [Name1(Name2.Name3)]
            public readonly record struct Name4(
                Name5 Name6,
                Name5 Name7,
                Name5 Name8,
            // END_CITED
                    Name5 NameExtra)
                {
            // BEGIN_CITED

                public static Name4 Name9 => new(Name5.Name10, default, default, default);
                public static Name4 Name11 => new(default, Name5.Name10, default, default);
                public static Name4 Name12 => new(default, default, Name5.Name10, default);
                public static Name4 Name13 => new(default, default, default, Name5.Name10);
            // END_CITED
                    public static void Check(long value1, long value2)
                    {
            // BEGIN_CITED

                    if (value1 is < int.MinValue or > int.MaxValue ||
                        value2 is < 1 or > int.MaxValue)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0266 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0266
            {
                internal enum Name4 { Name5, Name7, Name9, Name10, Name11, Name12, Name13, Name14, Name15, Name16, Name17, Name18 }
                internal static class Name19 { public static class Name20 { public const int Name21 = 1; } }
                internal static class Name24 { public const int Name8 = 2; }
                internal static class Name25 { public const int Name8 = 2; }
                internal sealed class Inner22 { public int Name23; }
                internal sealed class V2 { public Inner22 Name22 = new(); }
                internal sealed class Name1 { public Name1(params object?[] a) { } }
                internal static class Holder
                {
                    private const int Name6 = 0;
                    private const int Name8 = 1;
                    private static Name1[] Name3() => Array.Empty<Name1>();
            // BEGIN_CITED
            private static readonly Name1[] value1 = [.. Name2(), .. Name3()];
            private static Name1[] Name2() =>
            [
                new("…", Name4.Name5, Name6, Name6),
                new("…", Name4.Name7, Name6, Name6, Name8),
                new("…", Name4.Name9, Name6, Name6, Name6),
                new("…", Name4.Name10, Name6, Name6, Name6),
                new("…", Name4.Name11, Name6, Name6, Name6),
                new("…", Name4.Name12, Name6, Name6, Name6),
                new("…", Name4.Name13, Name6, Name6, Name8),
                new("…", Name4.Name14, Name6, Name6),
                new("…", Name4.Name15, Name6, Name6),
                new("…", Name4.Name16, Name6, Name6),
                new("…", Name4.Name17, Name6, Name6),
                new("…", Name4.Name18, Name6, Name6),
            // END_CITED
                    ];
                    internal static void Run(int sw, V2 value2, string value3, int[] value4, int value5, int value6, int value7)
                    {
                        switch (sw)
                        {
                            case 0:
            // BEGIN_CITED

                            break;
                        case Name19.Name20.Name21:
                            if (value2.Name22.Name23 != Name24.Name8)
                                throw new ArgumentException(
                                    "…" +
                                    "…",
                                    nameof(value3));
                            value4[value5] = Name25.Name8;
            // END_CITED
                                break;
                        }
            // BEGIN_CITED

                if (value6 == 0 || value7 > 3)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0267 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0267
            {
                internal unsafe struct Node6 { public int value7; }
                internal sealed class Inner9 { public int Name10; }
                internal sealed class Vec { public int Count; }
                internal sealed class Arg0 { public Vec Name2() => new(); public Inner9 Name9 = new(); }
                internal sealed class Res { }
                internal static class Name5
                {
                    public static readonly int Boolean = 1;
                    public static int Name6(int a) => a;
                }
                internal static class Name7 { public static double[] Name8(Vec v) => Array.Empty<double>(); }
                internal static class Name3
                {
                    public static Res Boolean(bool b) => new();
                    public static Res Name4(int kind, string msg) => new();
                    public static Res Name6(double[] a, int b = 0, bool c = false) => new();
                }
                internal static unsafe class Holder
                {
                    private static bool Name1(int n) => n > 0;
                    private static void Register(Action init, Func<Arg0[], Res> fn, Res[] ins, Res outVal, int value4) { }
                    internal static void Run(Func<Vec, bool> value2, bool value3, Func<int, bool> value5, Node6* value6)
                    {
                        Register(() =>
                        {
            // BEGIN_CITED
            }, value1 => Name1(value1[0].Name2().Count) && value1[0].Name2().Count <= 1 << 12 ? Name3.Boolean(value2(value1[0].Name2())) : Name3.Name4(Name5.Boolean, "…"), [Name3.Name6([0d, 0.4d, 0.6d, 1d])], Name3.Boolean(value3), value4: 2);   // <- MUST-FIRE here
            // END_CITED
                        Register(() =>
                        {
            // BEGIN_CITED

            }, value1 => Name1(value1[0].Name2().Count) && value1[0].Name2().Count <= 1 << 20 ? Name3.Name6(Name7.Name8(value1[0].Name2()), value1[0].Name9.Name10, true) : Name3.Name4(Name5.Name6(value1[0].Name9.Name10), "…"), [Name3.Name6([0d, 1d, 2d, 4d])], Name3.Name6([1.5d, 2.5d]), value4: 4);
            // END_CITED
            // BEGIN_CITED

                        if (!value5(value6->value7) || value6->value7 > (1 << 20))
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0268 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0268
            {
                internal unsafe struct Node3 { public int value4; public int value5; }
                internal sealed class Name1 { }
                internal sealed class Name16 { public Name16(int n) { } }
                internal sealed class Name19 { public Name19(int r, int c, double[] d) { } }
                internal sealed class Shape14 { public int Name15(Name16 x) => 0; }
                internal sealed class Meta13 { public Shape14 Name14 = new(); }
                internal sealed class Mat6 { public int Name7; public int Name8; }
                internal sealed class Arg0 { public Mat6 Name6() => new(); public Meta13 Name13 = new(); }
                internal sealed class Val9 { }
                internal static class Name11 { public static double[] Name12(Mat6 m) => Array.Empty<double>(); }
                internal static class Name20 { public const int Boolean = 1; }
                internal static class Name9
                {
                    public static Val9 Boolean(bool b) => new();
                    public static Val9 Name10(double[] a, int b = 0, bool c = false) => new();
                    public static Val9 Name17(int k, string m) => new();
                    public static Val9 Name18(Name19 m) => new();
                }
                internal static class Name3
                {
                    public static Name1 Name4(string n, int arity, int k, Func<Arg0[], Val9> fn, Val9[] ins, Val9 outV, int value2) => new();
                    public static Val9 Name17(int k, Arg0[] a, string m) => new();
                }
                internal static unsafe class Holder
                {
                    private const int Name5 = 1;
                    private static void Register(Action init, Func<Arg0[], Val9> fn, Val9[] ins, Val9 outV, int value2) { }
            // BEGIN_CITED
            private static Name1 Name2() => Name3.Name4("…", 1, Name5, value1 => value1[0].Name6().Name7 <= value1[0].Name6().Name8 && value1[0].Name6().Name8 <= 20 ? Name9.Name10(Name11.Name12(value1[0].Name6()), value1[0].Name13.Name14.Name15(new Name16(value1[0].Name6().Name7)), true) : Name3.Name17(Name5, value1, "…"), [Name9.Name18(new Name19(2, 3, [1d, 0d, 1d, 0d, 1d, 1d]))], Name9.Name10([1d, 1d, -1d]), value2: 4);   // <- MUST-FIRE here
            // END_CITED
                    internal static void Run(Node3* value3, int* value6, Func<Mat6, bool> value7, Val9 value8, bool value9)
                    {
            // BEGIN_CITED

                if (value3->value4 > value3->value5 || value3->value5 > 20 || value6 == null)
            // END_CITED
                        { }
                        Register(() =>
                        {
            // BEGIN_CITED

            }, value1 => value1[0].Name6().Name7 <= 8 && value1[0].Name6().Name8 <= 8 ? Name9.Boolean(value7(value1[0].Name6())) : Name9.Name17(Name20.Boolean, "…"), [value8], Name9.Boolean(value9), value2: 2);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0269 =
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
            namespace CanonicalCase_0269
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
                    public GenItem Name1(params object?[] args) => this;
                    public GenItem Name3(params object?[] args) => this;
                    public GenItem Name5(params object?[] args) => this;
                    public GenItem Name6(params object?[] args) => this;
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static GenItem Name2;
                    public static int Name3;
                    public static GenItem Name4;
                    public static int Name5;
                    public static int Name6;
                    public static GenItem Name7;
                    protected static GenItem Name8(params object?[] args) => new();
                    public static double value1;
                    public static int value2;
                    public static int value3;
                    public static int value4;
                    public static bool value5;
                    public static PtrNode* value6;
                    public static int value7;
                }
                internal unsafe class Part0 : SharedContext
                {
                    private static class Math
                    {
                        public static double Name1(double x) => System.Math.Abs(x);
                    }
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            return value1 == Math.Name1(value1) && value2 > 0 && value2 <= 4096 ? Name2.Name3(Name4.Name5(value2)) : Name2.Name6(Name7.Name3(), "…");   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            Name8(value3 > 0 && value3 <= 4096, value4, "…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class Part2 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (!value5 || value2 <= 0 || value2 > 4096) value6->value7 = 0;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0270 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0270
            {
                internal unsafe struct Node2 { public int value3; }
                internal unsafe delegate bool ProbeFn(int a, int* b);
                internal static unsafe class Holder
                {
                    internal static void Run(ProbeFn value1, Node2* value2, int* value5)
                    {
                        int value4 = 0;
            // BEGIN_CITED
                if (!value1(value2->value3, &value4) || value4 > 10000)   // <- MUST-FIRE here
            // END_CITED
                        { }
                        if (
            // BEGIN_CITED

                    value4 > 10000)
            // END_CITED
                        { }
                        if (
            // BEGIN_CITED

            value4 <= 0 || value4 > 10000 || value5 == null)
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0271 =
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
            namespace CanonicalCase_0271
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
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public const int Name1 = 1;
                    public const int Name3 = 1;
                    public const int Name4 = 1;
                    public const int Name5 = 1;
                    public static int[] value1;
                    public static int value2;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 =
                Name2.Name1 * 6;   // <- MUST-FIRE here
            public const int Name3 = Name1 * 3 + 3;
            public const int Name4 = 16 * 1024;
            public const int Name5 = 256;
            // END_CITED
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1.Length > Name1)
            // END_CITED
                        { }
                        return null;
                    }
                }
                internal unsafe class Part2 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                            if (value2 > Name4)
            // END_CITED
                        { }
                        return null;
                    }
                }
            }
            """";

        private const string Source0272 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0272
            {
                internal delegate int OutFn(out int o, int a);
                internal static class Holder
                {
                    private static void Name1(int a, string b) { }
                    private static void Sink(string a, int b) { }
                    internal static void M0(OutFn value1)
                    {
            // BEGIN_CITED
                    Name1(value1(out var value2, 0), "…");   // <- MUST-FIRE here
            // END_CITED
                    }
                    internal static void M1(OutFn value1, bool value3)
                    {
            // BEGIN_CITED

            Name1(value1(out var value2, 0), "…");
            // END_CITED
                        Sink(
            // BEGIN_CITED

                    value3 ? "…" : "…",
            // END_CITED
                            0);
                    }
                }
            }
            """";

        private const string Source0273 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0273
            {
                internal static class Holder
                {
                    internal static void M0(int value2)
                    {
            // BEGIN_CITED
            for (var value1 = 0; value1 < 64 * value2 * value2; value1++)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                    internal static void M1(int value2)
                    {
            // BEGIN_CITED

            for (int value1 = 0; value1 < 64 * value2 * value2; value1++)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                    internal static void M2()
                    {
            // BEGIN_CITED

            for (var value3 = 1; value3 <= 48; value3++)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0274 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0274
            {
                internal sealed class Inner { public List<int> Name3 = new(); }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 12;   // <- MUST-NOT-FIRE here
            internal const int Name2 = 0;
            // END_CITED
            // BEGIN_CITED

            internal const int Count = 337;   // <- MUST-NOT-FIRE here
            // END_CITED
                    internal static void Run(Inner value1)
                    {
            // BEGIN_CITED

                if (value1.Name3.Count != 337)   // <- MUST-FIRE here
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0275 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0275
            {
                internal enum Name7 { Name8, Other }
                internal sealed class V5 { public Name7 Name6; public int Name9; }
                internal sealed class V9 { }
                internal sealed class Elem2 { public int Name3; public int Name12; }
                internal sealed class Inner1 { public Elem2[] Name2 = Array.Empty<Elem2>(); }
                internal sealed class V2 { public Inner1 Name1 = new(); }
                internal sealed class Inner10 { public int Name9; }
                internal sealed class V6 { public Inner10 Name10 = new(); }
                internal static class Name4 { public static bool Name5(int a, int b, out V5 o) { o = new(); return true; } }
                internal static class Name11 { public static bool Name5(int a, int b, int c, out V9 o) { o = new(); return true; } }
                internal static class Holder
                {
                    internal static bool Run(bool stop, V2 value2, int value3, int value4, V6 value6, int value7, int value8)
                    {
                        if (stop)
            // BEGIN_CITED
                return false;
            var value1 = value2.Name1.Name2[value3].Name3;
            if (!Name4.Name5(value1, value4, out var value5) ||
                value5.Name6 != Name7.Name8 || value5.Name9 != value6.Name10.Name9 ||
                !Name11.Name5(
                    value2.Name1.Name2[value3].Name12, value7, value8, out var value9))
            {
                return false;   // <- MUST-FIRE here
            // END_CITED
                        }
                        return true;
                    }
                }
            }
            """";

        private const string Source0276 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0276
            {
                internal enum Name2 { Name3, Other }
                internal enum Name9 { Name10, Name14 }
                internal enum Name12 { Name13 }
                internal sealed class Name5 { public Name2 Name1; public List<Name9> Name8 = new(); }
                internal sealed class Name7 { public static Name7 Name11(double[] a, Name12 b) => new(); }
                internal static class Holder
                {
                    private const int Name6 = 16;
                    internal static void M0(Name5 value1)
                    {
            // BEGIN_CITED
                if (value1.Name1 == Name2.Name3 || !Name4(value1) ||   // <- MUST-FIRE here
            // END_CITED
                            false) { }
                    }
            // BEGIN_CITED

            private static bool Name4(Name5 value1)
            {
                var value2 = new double[Name6];
                for (var value3 = 0; value3 < value2.Length; value3++)
                    value2[value3] = 1.0 + ((value3 * 7) % 13) * 0.05;
                var value4 = new List<Name7>();
                var value5 = 0;
                foreach (var value6 in value1.Name8)
                {
                    switch (value6)
                    {
                        case Name9.Name10:
                            value4.Add(Name7.Name11(value2, Name12.Name13));
                            break;
                        case Name9.Name14:
                            return false;
            // END_CITED
                            }
                        }
                        return value5 >= 0;
                    }
                }
            }
            """";

        private const string Source0277 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0277
            {
                internal enum Name4 { Name5, Other }
                internal sealed class Name2 { public Name4 Name3; public int Name6; public bool Name7; public int Name12; }
                internal static class Name8
                {
                    public static class Name9
                    {
                        public static class Name10
                        {
                            public static bool Name11(int a, int b) => false;
                        }
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(Name2 value1) =>
                value1.Name3 == Name4.Name5 &&
                value1.Name6 == 2 &&   // <- MUST-NOT-FIRE here
                !value1.Name7 &&
                !Name8.Name9.Name10.Name11(value1.Name12, 0) &&
                !Name8.Name9.Name10.Name11(value1.Name12, 1);
            // END_CITED
                }
            }
            """";

        private const string Source0278 =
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
            namespace CanonicalCase_0278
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
                    public GenItem Name10(params object?[] args) => this;
                    public GenItem Name11 { get; set; } = null!;
                    public GenItem Name3(params object?[] args) => this;
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name9(params object?[] args) => this;
                }
                internal class Name1 : GenItem { public Name1(params object?[] args) : base(args) { } public static Name1 Name11 { get; } = new(); }
                internal class Name2 : GenItem { public Name2(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name10;
                    public static int Name11;
                    public static int Name3;
                    public static int Name4;
                    public static GenItem Name5;
                    public static int Name6;
                    public static int Name7;
                    public static GenItem Name8;
                    public static int Name9;
                    public static GenItem value1;
                    public static int value10;
                    public static int value2;
                    public static List<object> value3;
                    public static GenItem value4;
                    public static GenItem value5;
                    public static List<GenItem> value6;
                    public static GenItem value7;
                    public static HashSet<string> value8;
                    public static object? value9;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = new Name1(value2);
            var value3 = new List<string>();
            var value4 = new Dictionary<string, Name2>(StringComparer.Ordinal);
            foreach (var value5 in value6)
                value4.Name3(value5.Name4, value5);
            foreach (var value7 in Name5.Name6)
            {
                if (!value8.Contains(value7.Name7))
                    continue;
                var value9 = value4.TryGetValue(value7.Name4, out var value5)
                    ? Name8.Name9(value7, value5, value10)
                    : "…";
                if (value9 is null)
                    continue;
                value1.Name10(Name1.Name11, value7.Name4, value9, value7.Name7);
                value3.Add(value7.Name7);
            // END_CITED
                        }
                        return null;
                    }
                }
            }
            """";

        private const string Source0279 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0279
            {
                internal enum Name3 { Name4, Other }
                internal enum Name7 { Name8, Other }
                internal sealed class V1
                {
                    public bool Name1;
                    public Name3 Name2;
                    public List<int> Name9 = new();
                    public int Name12;
                    public Name3 Name13(int i) => Name3.Name4;
                }
                internal sealed class V2 { public bool Name5; public Name7 Name6; public int Name11; }
                internal sealed class Name15 { }
                internal sealed class Holder
                {
            // BEGIN_CITED
            internal const int Name10 = 3;
            // END_CITED
                    internal static bool M0(V1 value1, V2 value2)
                    {
            // BEGIN_CITED

                if (value1.Name1 || value1.Name2 != Name3.Name4 || value2.Name5 ||
                    value2.Name6 == Name7.Name8 || value1.Name9.Count > Name10 ||   // <- MUST-FIRE here
                    value1.Name9.Count != value2.Name11)
                {
                    return false;
                }
                for (var value3 = 0; value3 < value1.Name12; value3++)
                {
                    if (value1.Name13(value3) != Name3.Name4)
                        return false;
                }
                return true;
            }
            internal void Name14(Name15 value4, List<string> value5, int value6, int value7, ulong value8)
            // END_CITED
                    { }
                }
            }
            """";

        private const string Source0280 =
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
            namespace CanonicalCase_0280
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
                internal static class Name2 { internal static class Name3 { internal struct Name4 { public int V; public static implicit operator int(Name4 x) => x.V; public static implicit operator Name4(int v) => new() { V = v }; public static Name4 operator ++(Name4 x) => new() { V = x.V + 1 }; } } }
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
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name5(params object?[] args) => this;
                }
                internal class Name4 : GenItem { public Name4(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public const int Name1 = 1;
                    public static int Name5;
                    protected static GenItem Name6(params object?[] args) => new();
                    protected static GenItem Name7(params object?[] args) => new();
                    public static int value1;
                    public static GenItem value10;
                    public static int value11;
                    public static int value12;
                    public static int value13;
                    public static int value2;
                    public static int value3;
                    public static int value4;
                    public static int value5;
                    public static List<GenItem> value6;
                    public static int value7;
                    public static int value8;
                    public static int value9;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 8;
            // END_CITED
                }
                internal unsafe class Part1 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value1 = 0;
            var value2 = Math.Max(1, value3 / Name1);   // <- MUST-FIRE here
            for (Name2.Name3.Name4 value4 = 0; value4 < value5 && value6.Count - value7 < value3 && value8 < value3 * 256; value4++, value8++)
            {
                var value9 = value10.Name5(value4, value11);
                var value12 = Name6(value9) < 2;
                if (value12 && value1 >= value2)
                    continue;
                if (Name7(value9, value13) && value12)
            // END_CITED
                        { }
                        }
                        return null;
                    }
                }
            }
            """";

        private const string Source0281 =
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
            namespace CanonicalCase_0281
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
                internal class Name5 : GenItem { public Name5(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name2;
                    public static int Name3;
                    protected static GenItem Name4(params object?[] args) => new();
                    protected static GenItem Name6(params object?[] args) => new();
                    public static int value1;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            internal readonly record struct Name1(string? Name2, string? Name3);
            internal static string? Name4(Name5 value1) => Name6(value1).Name2;
            // END_CITED
                }
            }
            """";

        private const string Source0282 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0282
            {
                namespace Name3.Name4.Name5
                {
                    internal sealed class Name6<TKey, TVal> : Dictionary<TKey, TVal> where TKey : notnull
                    {
                        public Name6(IEqualityComparer<TKey> cmp) : base(cmp) { }
                    }
                }
                internal sealed class Name8 { }
                internal static class Holder
                {
                    internal static string? M0(string? value1, Name8 value2)
                    {
            // BEGIN_CITED
                return value1 ?? Name1(value2);
            }
            private static readonly int[] Name2 = [17, 33];
            private static readonly Name3.Name4.Name5.Name6<string, string?> Name7 = new(StringComparer.Ordinal);
            internal static string? Name1(Name8 value2)
            {
                ArgumentNullException.ThrowIfNull(value2);
            // END_CITED
                        return Name2.Length > 0 && Name7.Count >= 0 ? "" : null;
                    }
                }
            }
            """";

        private const string Source0283 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0283
            {
                internal enum Name6 { Name7, Other }
                internal enum Name9 { Name10, Name11, Name12, Other }
                internal sealed class Name2 { public int Name5; }
                internal sealed class Name13 { }
                internal sealed class Name15 { }
                internal sealed class Inner19 { public int Name20; }
                internal sealed class Elem { public Inner19 Name19 = new(); }
                internal static class Name3 { public static Name6 Name4(int x) => Name6.Name7; }
                internal static class Holder
                {
                    private static readonly int[] Name17 = Array.Empty<int>();
                    private static List<Elem> Name18(Name2 a, int b) => new();
            // BEGIN_CITED
            private static bool Name1(Name2 value1) =>
                Name3.Name4(value1.Name5) == Name6.Name7;
            private static bool Name8(Name9 value2) =>
                value2 is Name9.Name10 or Name9.Name11 or Name9.Name12;
            private static Name13 Name14(Name2 value1)
            {
                var value3 = new List<(int Length, Name15[] Name16)>();
                foreach (var value4 in Name17)
                {
                    var value5 = Name18(value1, value4);
                    var value6 = value5.FirstOrDefault(value => value.Name19.Name20 != 0 &&
            // END_CITED
                            true);
                        }
                        return new Name13();
                    }
                }
            }
            """";

        private const string Source0284 =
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
            namespace CanonicalCase_0284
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
                internal static class Name1
                {
                    public static GenItem Name2(params object?[] args) => new();
                }
                internal static class Name4
                {
                    public static GenItem Name5(params object?[] args) => new();
                }
                internal static class Name9
                {
                    public const int Name10 = 1;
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
                    public GenItem Name10 { get; set; } = null!;
                    public GenItem Name12 { get; set; } = null!;
                    public GenItem Name13 { get; set; } = null!;
                    public GenItem Name14 { get; set; } = null!;
                    public GenItem Name2(params object?[] args) => this;
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name5(params object?[] args) => this;
                    public GenItem Name7(params object?[] args) => this;
                    public int Name8 { get; set; }
                }
                internal class Name11 : GenItem { public Name11(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name10;
                    public static int Name12;
                    public static int Name13;
                    public static int Name14;
                    public static int Name2;
                    public static int Name3;
                    public static int Name5;
                    public static GenItem Name6;
                    public static int Name7;
                    public static int Name8;
                    public static int value1;
                    public static GenItem value2;
                    public static int value3;
                    public static int value4;
                    public static int value5;
                    public static int value6;
                    public static int value7;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Name1.Name2(value2.Name3);
            var value3 = Name4.Name5(value4) &&
                Name6.Name7(value2.Name3, value5) &&
                value2.Name8 is >= 1 and <= 3 &&   // <- MUST-FIRE here
                value1 != Name9.Name10;
            var value6 = new Name11(
                value2.Name12,
                value2.Name3,
                value2.Name8,
                value2.Name13,
                value2.Name14,
                value7,
                value3,
            // END_CITED
                        0);
                        return null;
                    }
                }
            }
            """";

        private const string Source0285 =
            """"
            using System;
            namespace CanonicalCase_0285
            {
                public sealed class Options { public bool Name1 { get; set; } }
                public sealed class Expr { public bool IsIdentityNoOp { get; set; } public Expr? Inner { get; set; } }
                public static class Case0285
                {
                    public static Expr Simplify(Expr value1, Options options, Action<string> trace)
                    {
            // BEGIN_CITED
                        if (options.Name1 && value1.IsIdentityNoOp && value1.Inner is not null)
                        {
                            trace("…");
                            return value1.Inner;
                        }
            // END_CITED
                        return value1;
                    }
                }
            }
            """";

        private const string Source0286 =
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
            namespace CanonicalCase_0286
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
                    public GenItem Name2(params object?[] args) => this;
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int Name2;
                }
                internal unsafe class Part0 : SharedContext
                {
            // BEGIN_CITED
            public static IReadOnlyList<string> Name1 { get; } = Array.Name2(
            // END_CITED
            Array.Empty<string>());
                }
            }
            """";

        private const string Source0287 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0287
            {
                public sealed class Name1 { }
                public sealed class Name3 { }
                public sealed class Holder
                {
                    private static object Name5() => new Name3();
            // BEGIN_CITED
            public IReadOnlyList<Name1> Name2 { get; private set; } = [];
            public Name3 Name4(IReadOnlyList<Name1> value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value2 = (Name3)Name5();
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0288 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0288
            {
                internal sealed class Name2 { }
                internal sealed class Holder
                {
                    internal static object M0(object value1)
                    {
            // BEGIN_CITED
                return value1;
            }
            private sealed record Name1(Name2[] Name3, double[] Name4, double Name5);
            // END_CITED
                }
            }
            """";

        private const string Source0289 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0289
            {
                internal static class Ext
                {
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                }
                internal class Name1 { public string Name5 = ""; public List<double[]> Name6 = new(); }
                internal sealed class V5 { public Dictionary<string, List<double[]>>? Name4; }
                internal static class Holder
                {
                    internal static void Run(bool bad, List<Name1> value3, V5 value5)
                    {
                        if (bad)
                        {
            // BEGIN_CITED
                throw new InvalidDataException("…");
            }
            var value1 = new List<(Name1 Name2, double[] Name3)>();
            foreach (var value2 in value3)
            {
                var value4 = value5.Name4 is not null && value5.Name4.TryGetValue(value2.Name5, out var value6) ? value6 : value2.Name6;
                value1.Name7(value4.Select(value7 => (value2, value7)));
            }
            if (value1.Count == 0)
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0290 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0290
            {
                internal static class Name1
                {
                    public static class Name2
                    {
                        public static class Name3
                        {
                            public static int Name4(int x) => x;
                            public static void Name5(int x) { }
                        }
                    }
                }
                internal static class Holder
                {
                    internal static void Run(int value2)
                    {
            // BEGIN_CITED
            var value1 = Name1.Name2.Name3.Name4(value2);
            Name1.Name2.Name3.Name5(value1);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0291 =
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
            namespace CanonicalCase_0291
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
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static GenItem value1;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED
            Name1 = value1.Name1,
            // END_CITED
                        };
                        return null;
                    }
                }
            }
            """";

        private const string Source0292 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0292
            {
                internal static class Name2
                {
                    public static class Name3
                    {
                        public static class Name4
                        {
                            public static IReadOnlyList<string> Name5(IReadOnlyList<string>? x) => x ?? Array.Empty<string>();
                            public static void Name6(IReadOnlyList<string> x) { }
                        }
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static HashSet<string> Name1(IReadOnlyList<string>? value1, bool value2)
            {
                var value3 = value2
                    ? value1 ?? []
                    : Name2.Name3.Name4.Name5(value1);
                Name2.Name3.Name4.Name6(value3);
            // END_CITED
                        return new HashSet<string>(value3, StringComparer.Ordinal);
                    }
                }
            }
            """";

        private const string Source0293 =
            """"
            using System;
            using System.IO;
            namespace CanonicalCase_0293
            {
                public sealed class LimitBlock
                {
                    public static LimitBlock Default { get; } = new() { MaxSize = 64 };
                    public int MaxSize { get; set; }
                }
                public sealed class StoredItem
                {
                    public LimitBlock? DeclaringBlock { get; set; }
                    public int Size { get; set; }
                }
                public static class Case0293
                {
                    public static void Validate(StoredItem value1)
                    {
            // BEGIN_CITED
                        var active = value1.DeclaringBlock ?? LimitBlock.Default;
                        if (value1.Size > active.MaxSize)
                        {
                            throw new InvalidDataException("…");
                        }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0294 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0294
            {
                internal sealed class InObj { public bool? Name2; }
                internal sealed class OutObj { public bool Name1; }
                internal static class Holder
                {
                    internal static OutObj Run(InObj value1) => new OutObj
                    {
            // BEGIN_CITED
            Name1 = value1.Name2 != true   // <- MUST-NOT-FIRE here
            // END_CITED
                    };
                }
            }
            """";

        private const string Source0295 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0295
            {
                internal static class Ext
                {
                    extension(string)
                    {
                        public static string Name7(string sep, IEnumerable<string> items) => string.Join(sep, items);
                    }
                }
                internal sealed class Helper3
                {
                    public IEnumerable<string> Name8(int a, int b) => Array.Empty<string>();
                    public IEnumerable<string> Name11 => Array.Empty<string>();
                }
                internal static class Name2 { public static readonly Helper3 Name3 = new(); public const string Name6 = ""; }
                internal static class Name4 { public static void Name5(params string[] a) { } }
                internal sealed class V4 { public int Name9, Name10; }
                internal static class Holder
                {
                    private static void Name1(int a, Func<string, string[]> b, int c, Helper3 d) { }
                    internal static void Run(int value1, int value3, V4 value4)
                    {
            // BEGIN_CITED
            Name1(value1, static value2 => [value2], value3, Name2.Name3);
            // END_CITED
            // BEGIN_CITED

            Name4.Name5("…" + Name2.Name6 + "…",
                string.Name7("…", Name2.Name3.Name8(value4.Name9, value4.Name10)),
                string.Name7("…", Name2.Name3.Name11),
            // END_CITED
                            "");
                    }
                }
            }
            """";

        private const string Source0296 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0296
            {
                internal sealed class Row { public bool Qualified; public int Group; public double Score; }
                internal static class Holder
                {
            // BEGIN_CITED
            private static List<int> BestPerGroup(Row[] rows)
            {
                var best = new Dictionary<int, int>();
                for (var index = 0; index < rows.Length; index++)
                {
                    if (!rows[index].Qualified)
                        continue;
                    var group = rows[index].Group;
                    if (!best.TryGetValue(group, out var held) || rows[index].Score > rows[held].Score)
                        best[group] = index;   // <- MUST-FIRE here
                }
                return best.Values.ToList();
            }
            // END_CITED
                }
            }
            """";

        private const string Source0297 =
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
            namespace CanonicalCase_0297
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
                internal static class Name5
                {
                    public const int Name6 = 1;
                    public const int Name7 = 2;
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
                    public bool Name2 { get; set; }
                    public int Name4 { get; set; }
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    public static bool Name2;
                    public static int Name3;
                    public static int Name4;
                    public static int Name6;
                    public static int Name7;
                    public static GenItem value1;
                    public static GenItem value2;
                }
                internal unsafe class Part0 : SharedContext
                {
                    public object? RunPart(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (Name1(value1) && value2.Name2 != true)
                return Name3;
            if (value1.Name4 is not (Name5.Name6 or Name5.Name7))
            // END_CITED
                        { }
                        return null;
                    }
                }
            }
            """";

        private const string Source0298 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0298
            {
                internal sealed class V2 { public List<int> Name1 = new(); }
                internal static class Holder
                {
                    internal static bool Run(bool fast, V2 value2, int value3)
                    {
                        if (fast)
            // BEGIN_CITED
                    return true;
                foreach (var value1 in value2.Name1)
                {
                    if (value1 == value3)
                        return true;
                }
                return false;   // <- MUST-NOT-FIRE here
            }
            // END_CITED
                }
            }
            """";

        private const string Source0299 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0299
            {
                using Name7 = System.StringComparison;
                internal static class Ext
                {
                    extension(string)
                    {
                        public static bool Name5(string? a, string? b, StringComparison c) => string.Equals(a, b, c);
                    }
                }
                internal enum Name9 { Name10, Name11, Other }
                internal sealed class Elem { public string Name6 = ""; public Name9 Name8; }
                internal static class Name3 { public static readonly List<Elem> Name4 = new(); }
                internal static class Holder
                {
                    private const Name9 value4 = Name9.Other;
                    private static readonly HashSet<string> Name2 = new(StringComparer.Ordinal);
            // BEGIN_CITED
            internal static string? Name1(string value1)
            {
                if (Name2.Contains(value1, StringComparer.Ordinal))
                    return null;
                var value2 = Name3.Name4.FirstOrDefault(value3 =>
                    string.Name5(value3.Name6, value1, Name7.Ordinal));
                if (value2 is null)
                    return "…";
                return value2.Name8 switch
                {
                    Name9.Name10 => "…",
                    Name9.Name11 => "…",
                    value4 => "…"
                };
            }
            // END_CITED
                }
            }
            """";

        private const string Source0300 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0300
            {
                internal enum Name1 { Name9, Name12 }
                internal static class Name10 { public static Name1 Name11(string s) => Name1.Name9; }
                internal static class Name3 { public static class Name4 { public static class Name5 { public const int Name6 = 1; } } }
                internal static class Holder
                {
            // BEGIN_CITED
                internal static Name1 Name2(string value1, int value2 = Name3.Name4.Name5.Name6) =>
                    Name7(value1, int.MaxValue, 0, value2) is null
            #if Name8
                    ? Name1.Name9
            #else
                    ? Name10.Name11(value1)
            #value3
                    : Name1.Name12;
                internal static string? Name7(string value1, int value4, int value5, int value2 = Name3.Name4.Name5.Name6)
            // END_CITED
                        => null;
                }
            }
            """";

        [Fact(DisplayName = "CC-0251")]
        public Task CC0251Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0251",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0251);

        [Fact(DisplayName = "CC-0252")]
        public Task CC0252Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0252",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0252);

        [Fact(DisplayName = "CC-0253")]
        public Task CC0253Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0253",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0253);

        [Fact(DisplayName = "CC-0254")]
        public Task CC0254Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0254",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0254);

        [Fact(DisplayName = "CC-0255")]
        public Task CC0255Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0255",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0255);

        [Fact(DisplayName = "CC-0256")]
        public Task CC0256Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0256",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0256);

        [Fact(DisplayName = "CC-0257")]
        public Task CC0257Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0257",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0257);

        [Fact(DisplayName = "CC-0258")]
        public Task CC0258Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0258",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0258);

        [Fact(DisplayName = "CC-0259")]
        public Task CC0259Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0259",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0259);

        [Fact(DisplayName = "CC-0260")]
        public Task CC0260Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0260",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0260);

        [Fact(DisplayName = "CC-0261")]
        public Task CC0261Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0261",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0261);

        [Fact(DisplayName = "CC-0262")]
        public Task CC0262Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0262",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0262);

        [Fact(DisplayName = "CC-0263")]
        public Task CC0263Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0263",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0263);

        [Fact(DisplayName = "CC-0264")]
        public Task CC0264Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0264",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0264);

        [Fact(DisplayName = "CC-0265")]
        public Task CC0265Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0265",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0265);

        [Fact(DisplayName = "CC-0266")]
        public Task CC0266Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0266",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0266);

        [Fact(DisplayName = "CC-0267")]
        public Task CC0267Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0267",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0267);

        [Fact(DisplayName = "CC-0268")]
        public Task CC0268Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0268",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0268);

        [Fact(DisplayName = "CC-0269")]
        public Task CC0269Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0269",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0269);

        [Fact(DisplayName = "CC-0270")]
        public Task CC0270Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0270",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0270);

        [Fact(DisplayName = "CC-0271")]
        public Task CC0271Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0271",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0271);

        [Fact(DisplayName = "CC-0272")]
        public Task CC0272Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0272",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0272);

        [Fact(DisplayName = "CC-0273")]
        public Task CC0273Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0273",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0273);

        [Fact(DisplayName = "CC-0274")]
        public Task CC0274Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0274",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0274);

        [Fact(DisplayName = "CC-0275")]
        public Task CC0275Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0275",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0275);

        [Fact(DisplayName = "CC-0276")]
        public Task CC0276Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0276",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndSkip,
                Source0276);

        [Fact(DisplayName = "CC-0277")]
        public Task CC0277Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0277",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0277);

        [Fact(DisplayName = "CC-0278")]
        public Task CC0278Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0278",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0278);

        [Fact(DisplayName = "CC-0279")]
        public Task CC0279Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0279",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0279);

        [Fact(DisplayName = "CC-0280")]
        public Task CC0280Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0280",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0280);

        [Fact(DisplayName = "CC-0281")]
        public Task CC0281Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0281",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0281);

        [Fact(DisplayName = "CC-0282")]
        public Task CC0282Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0282",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0282);

        [Fact(DisplayName = "CC-0283")]
        public Task CC0283Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0283",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0283);

        [Fact(DisplayName = "CC-0284")]
        public Task CC0284Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0284",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndNoClass12,
                Source0284);

        [Fact(DisplayName = "CC-0285")]
        public Task CC0285Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0285",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0285);

        [Fact(DisplayName = "CC-0286")]
        public Task CC0286Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0286",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0286);

        [Fact(DisplayName = "CC-0287")]
        public Task CC0287Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0287",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0287);

        [Fact(DisplayName = "CC-0288")]
        public Task CC0288Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0288",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0288);

        [Fact(DisplayName = "CC-0289")]
        public Task CC0289Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0289",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0289);

        [Fact(DisplayName = "CC-0290")]
        public Task CC0290Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0290",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0290);

        [Fact(DisplayName = "CC-0291")]
        public Task CC0291Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0291",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0291);

        [Fact(DisplayName = "CC-0292")]
        public Task CC0292Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0292",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0292);

        [Fact(DisplayName = "CC-0293")]
        public Task CC0293Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0293",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0293);

        [Fact(DisplayName = "CC-0294")]
        public Task CC0294Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0294",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0294);

        [Fact(DisplayName = "CC-0295")]
        public Task CC0295Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0295",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0295);

        [Fact(DisplayName = "CC-0296")]
        public Task CC0296Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0296",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source0296);

        [Fact(DisplayName = "CC-0297")]
        public Task CC0297Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0297",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0297);

        [Fact(DisplayName = "CC-0298")]
        public Task CC0298Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0298",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0298);

        [Fact(DisplayName = "CC-0299")]
        public Task CC0299Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0299",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0299);

        [Fact(DisplayName = "CC-0300")]
        public Task CC0300Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0300",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0300);
    }
}
