using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch1Tests
    {
        private const string Source0001 =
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
            namespace CanonicalCase_0001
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
                    public static int Name1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                if (Name1 is < 1 or > 6)   // <- MUST-FIRE here
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        void LocalParams(
            // BEGIN_CITED

            int Name1 = 6,
            // END_CITED
                        int _tail = 0) { }
                        return null;
                    }
                }
            }
            """";

        private const string Source0002 =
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
            namespace CanonicalCase_0002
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
                    public GenItem Name3 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static GenItem Name2;
                    public static int Name3;
                    public static int value1;
                    public static GenItem? value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Math.Min(value2?.Name1 ?? Name2.Name3, 6);   // <- MUST-FIRE here
            if (value1 < 1)
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0003 =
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
            namespace CanonicalCase_0003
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
                    public const int Name1 = 1;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 is < 0 or > Name1 ||
                (value1 != 0 && value2 is < 1 or > 6))   // <- MUST-FIRE here
                throw new ArgumentOutOfRangeException(nameof(value1));
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0004 =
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
            namespace CanonicalCase_0004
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
                public unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                }
                public unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                if (Name1 < 0 || Name2 < Name1 || Name2 > 8)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                public unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public int Name2 { get; init; } = 6;
            // END_CITED
                }
            }
            """";

        private const string Source0005 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0005
            {
                internal static class Name4
                {
            // BEGIN_CITED
            internal const int Name1 = 3;   // <- MUST-FIRE here
            // END_CITED
                }
                internal sealed class V3 { public int Name3; }
                internal static class Holder
                {
                    internal static void M1(
            // BEGIN_CITED

            int Name2 = 3,
            // END_CITED
                        int tail = 0) { }
                    internal static void M2(
            // BEGIN_CITED

                int value1 = 3,
            // END_CITED
                        int tail = 0) { }
                    internal static int M3(V3? value3)
                    {
            // BEGIN_CITED

            var value2 = Math.Min(value3?.Name3 ?? Name4.Name1, 6);   // <- MUST-FIRE here
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0006 =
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
            namespace CanonicalCase_0006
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
                    public double[][] Name1 { get; set; } = Array.Empty<double[]>();
                }
                internal static class ParameterSpace
                {
                    internal static int Total(GenItem entry, int perValue) => entry.Name1.Length * perValue;
                    internal static double[] Pick(GenItem entry, int index) => entry.Name1[index % entry.Name1.Length];
                    internal static void Require(GenItem entry, double[] tuple)
                    {
                        var known = false;
                        foreach (var candidate in entry.Name1)
                            known |= candidate.AsSpan().SequenceEqual(tuple);
                        if (!known)
                            throw new FormatException("…");
                    }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED
            Name1 = [[0.5], [2.0], [10.0]],   // <- MUST-FIRE here
            // END_CITED
                        };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED

            Name1 = [[-1.0], [-2.0]],
            // END_CITED
                        };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED

            Name1 = [[1.0], [-1.0]],
            // END_CITED
                        };
                        return null;
                    }
                }
            }
            """";

        private const string Source0007 =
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
            namespace CanonicalCase_0007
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
                    public double[][] Name1 { get; set; } = Array.Empty<double[]>();
                }
                internal static class ParameterSpace
                {
                    internal static int Total(GenItem entry, int perValue) => entry.Name1.Length * perValue;
                    internal static double[] Pick(GenItem entry, int index) => entry.Name1[index % entry.Name1.Length];
                    internal static void Require(GenItem entry, double[] tuple)
                    {
                        var known = false;
                        foreach (var candidate in entry.Name1)
                            known |= candidate.AsSpan().SequenceEqual(tuple);
                        if (!known)
                            throw new FormatException("…");
                    }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED
            Name1 = [[0.05], [0.2], [0.5]]   // <- MUST-FIRE here
            // END_CITED
                        };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED

            Name1 = [[1.0]]
            // END_CITED
                        };
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED

            Name1 = [[-1.0, 1.0], [-0.5, 0.5]]
            // END_CITED
                        };
                        return null;
                    }
                }
            }
            """";

        private const string Source0008 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0008
            {
                internal static class Holder
                {
                    private static readonly List<object> value1 = new();
                    private static int Name2, Name3, Name4, Name5;
                    private static object Name1(string a, int[] b, string c, double[][] value2, string? value3 = null)
                    {
                        var chosen = new List<double[]>();
                        for (var index = 0; index < value2.Length * b.Length; index++)
                            chosen.Add(value2[index % value2.Length]);
                        return a + chosen.Count;
                    }
                    internal static void Run()
                    {
            // BEGIN_CITED
            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", value2: [[0.25], [0.75]]));   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", value2: [[1.0], [2.0], [3.0]]));
            // END_CITED
            // BEGIN_CITED

            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", value2: [[3.0]], value3: "…"));
            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", value2: [[3.0]], value3: "…"));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0009 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0009
            {
                internal enum Name6 { Name7 }
                internal sealed class Item { public double[][] Name8 { get; set; } = Array.Empty<double[]>(); }
                internal static class Holder
                {
                    private static readonly List<object> value1 = new();
                    private static int Name2, Name3, Name4, Name5;
                    private static object Name1(string a, int[] b, string c, bool d, Name6 e, double[][] f)
                    {
                        var chosen = new List<double[]>();
                        for (var index = 0; index < f.Length * b.Length; index++)
                            chosen.Add(f[index % f.Length]);
                        return a + chosen.Count;
                    }
                    internal static void Run()
                    {
            // BEGIN_CITED
            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", true, Name6.Name7, [[2.0]]));   // <- MUST-FIRE here
            value1.Add(Name1("…", [Name2, Name3, Name4, Name5], "…", true, Name6.Name7, [[2.0]]));
            // END_CITED
                        _ = new Item
                        {
            // BEGIN_CITED

                Name8 = [[2.0], [3.0]]
            // END_CITED
                        };
                        _ = new Item
                        {
            // BEGIN_CITED

                Name8 = [[1.0], [2.0]],
            // END_CITED
                        };
                    }
                }
            }
            """";

        private const string Source0010 =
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
            namespace CanonicalCase_0010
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
                    public static int Name3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static IReadOnlyList<(string Name1, string Name2)> Name3 { get; } =   // <- MUST-NOT-FIRE here
            [
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
                ("…", "…"),
            ];
            // END_CITED
                }
            }
            """";

        private const string Source0011 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0011
            {
                internal static class Ext
                {
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name7<T>(T[] items) => items;
                    }
                }
                internal static class Name2 { public static IEnumerable<int> Name3(int a, int b) => Enumerable.Range(a, b); }
                internal sealed class InObj { public int[]? Name1 { get; set; } public int[]? Name4 { get; set; } public int? Name5 { get; set; } }
                internal sealed class OutObj { public IReadOnlyList<int> Name1 { get; set; } = Array.Empty<int>(); public IReadOnlyList<int> Name4 { get; set; } = Array.Empty<int>(); }
                internal static class Holder
                {
            // BEGIN_CITED

            private static readonly IReadOnlyList<int> Name6 = Array.AsReadOnly(new[] { 0 });
            // END_CITED
                    internal static int Run(InObj value1)
                    {
                        _ = new OutObj
                        {
            // BEGIN_CITED
                    Name1 = (IReadOnlyList<int>?)value1.Name1 ?? Enumerable.Range(0, 13).ToArray(),   // <- MUST-FIRE here
                    Name4 = (IReadOnlyList<int>?)value1.Name4 ?? [3, 5, 8, 13, 21, 34, 55, 89],
            // END_CITED
                        };
            // BEGIN_CITED

                var value2 = value1.Name5 ?? 256;
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0012 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0012
            {
                internal sealed class Opt { public bool? Name3; }
                internal sealed class Item { public string Name5 = ""; }
                internal static class Name7 { public const string Name8 = "…"; }
                internal sealed class Holder
                {
                    public bool Name1;
                    public bool Name2;
                    public string[] Name4 = Array.Empty<string>();
                    public static Holder Build(Opt value1, IEnumerable<Item> value2) => new Holder
                    {
            // BEGIN_CITED
            Name1 = true,   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            Name2 = value1.Name3 != true   // <- MUST-FIRE here
            // END_CITED
                        ,
            // BEGIN_CITED
            Name4 = value2.Select(value3 => value3.Name5).Append(Name7.Name8).Distinct().ToArray(),
            // END_CITED
                    };
                }
            }
            """";

        private const string Source0013 =
            """"
            namespace CanonicalCase_0013
            {
                internal enum Name5 { Name6, Other }
                internal enum Name8 { Name9, Name10, Other }
                internal sealed class Name2 { public int Name3; }
                internal sealed class Row { public Name5 Name4; public Name8 Name7; }
                internal sealed class Cfg { public bool Name11; }
                internal sealed class Holder
                {
                    private readonly Row[] value3 = System.Array.Empty<Row>();
                    private readonly Cfg value4 = new();
            // BEGIN_CITED
            private bool Name1(Name2 value1)
            {
                if (value1.Name3 < 0)
                    return true;
                var value2 = value3[value1.Name3];
                if (value2.Name4 != Name5.Name6)
                    return false;   // <- MUST-FIRE here
                return value2.Name7 switch
                {
                    Name8.Name9 => false,
                    Name8.Name10 => !value4.Name11,   // <- MUST-FIRE here
                    _ => true
                };
            }
            // END_CITED
                }
            }
            """";

        private const string Source0014 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0014
            {
                internal sealed class Opt { public bool? Name3; }
                internal sealed class Holder
                {
                    public bool Name2;
            // BEGIN_CITED
            private static readonly HashSet<string> Name1 = new(StringComparer.Ordinal)   // <- MUST-NOT-FIRE here
            {
                "…",
                "…",
                "…",
                "…",
                "…",
                "…"
            };
            // END_CITED
                    public static Holder Build(Opt value1) => new Holder
                    {
            // BEGIN_CITED
                    Name2 = value1.Name3 != true
            // END_CITED
                    };
                }
            }
            """";

        private const string Source0015 =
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
            namespace CanonicalCase_0015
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
                if (value1 is < 0 or > 4096 || value2 < 0)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name1 = 0;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                return value3;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0016 =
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
            namespace CanonicalCase_0016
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
                    public int? Name1 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static GenItem value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public int Name1 { get; init; } = 512;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = value2.Name1 ?? 256;   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        // Why (owner 18:59Z rule, via Overwatch 20 Dec: no branching paths, no narrowing): line 27 only adds a projection of the element to the returned total, and the branch at line 41 handles the pair itself; neither is a narrowing (not the 14 Dec 22:53:19Z ruling, which was about literal bounds in checks that throw).
        private const string Source0017 =
            """"
            using System.Collections.Generic;
            using System.Numerics;
            namespace CanonicalCase_0017
            {
                internal sealed class Name2 { public string Name3 = ""; }
                internal sealed class Holder
                {
                    private const int Name4 = 1, Name5 = 2, Name6 = 3, Name10 = 8;
                    private readonly Dictionary<int, BigInteger[]> Name9 = new();
            // BEGIN_CITED
            private static int Name1(Name2 value1) => value1.Name3 switch
            {
                "…1" or "…2" => Name4,
                "…3" => Name5,
                "…4" => Name6,
                _ => 0
            };
            // END_CITED
            // BEGIN_CITED
            private BigInteger Name8(int value3, int value4, int value5)
            {
                if (!Name9.TryGetValue(value3, out var value6))
                    return 0;
                BigInteger value7 = 0;
                for (var value8 = 0; value8 < Name10; value8++)
                {
                    if ((value5 & (1 << value8)) != 0)   // <- MUST-NOT-FIRE here
                        value7 = checked(value7 + value6[value8]);
                }
                return value7;
            }
            // END_CITED
            // BEGIN_CITED
            private static BigInteger Name11(BigInteger[] value1, int value2, int value3)
            {
                BigInteger value4 = (BigInteger)value3;
                for (var value5 = 0; value5 < value1.Length; value5++)
                {
                    if (value5 == value2)
                    {
                        value4 = checked(value4 * value1[value5] * (value1[value5] - 1));   // <- MUST-NOT-FIRE here
                        value5++;
                        continue;
                    }
                    value4 = checked(value4 * value1[value5]);
                }
                return value4;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0018 =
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
            namespace CanonicalCase_0018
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
                    public int[]? Name1 { get; set; }
                    public int[]? Name3 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static List<GenItem> Name3;
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            foreach (var value1 in Name3)
            {
                if (value1 < 2)   // <- MUST-FIRE here
                    throw new InvalidDataException("…");
            }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED

                    Name1 = [0],
                    Name3 = [2],
            // END_CITED
                        };
                        return null;
                    }
                }
            }
            """";

        private const string Source0019 =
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
            namespace CanonicalCase_0019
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
            internal const int Name1 = 1024;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const int Name2 = 64;
            // END_CITED
                }
            }
            """";

        private const string Source0020 =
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
            namespace CanonicalCase_0020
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
                    public const int Name2 = 1;
                    public const int Name3 = 1;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 4;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > Name2 ||
                    (value1 != 0 && value2 is < 1 or > Name1))
                {
                    throw new ArgumentOutOfRangeException(nameof(value1));
                }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value3 is < 0 or > Name3 ||
                    (value3 != 0 && value4 is < 1 or > 6))
                    throw new ArgumentOutOfRangeException(nameof(value3));
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0021 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0021
            {
                internal sealed class Cfg
                {
                    public int Name3, Name4, Name6;
                    public List<double> Name7 = new();
                }
                internal sealed class Name6
                {
            // BEGIN_CITED
            public const int Name1 = 65;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            public const int Name5 = 65;
            // END_CITED
                    public static void Check(Cfg Name2, int value1)
                    {
            // BEGIN_CITED
                if (Name2.Name3 is < 0 or > 65 || Name2.Name4 < 0 ||
                    Name2.Name6 is < 1 or > 1_048_576 ||
                    Name2.Name7.Count > 256 ||
                    Name2.Name7.Any(value => !double.IsFinite(value)))
                    throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
            if (value1 is <= 0 or > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new ArgumentOutOfRangeException(nameof(value1));
            // END_CITED
            // BEGIN_CITED
            if (value1 is <= 0 or > Name6.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new ArgumentOutOfRangeException(nameof(value1));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0022 =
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
            namespace CanonicalCase_0022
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
                    public GenItem Name5(params object?[] args) => this;
                    public GenItem Name6 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name3;
                    public static GenItem Name4;
                    public static int Name5;
                    public static int Name6;
                    public static int value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static readonly int[] Name1 = [3, 5, 8, 13, 21, 34, 55, 89];   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        object _sw = swI switch {
            // BEGIN_CITED

            Name2.Name3 => value1 = Name1[(int)(   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            Name4.Name5(value2.Name6, (ulong)value3++) % (ulong)Name1.Length)],   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            // END_CITED
                        _ => 0 };
                        return null;
                    }
                }
            }
            """";

        private const string Source0023 =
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
            namespace CanonicalCase_0023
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
            // BEGIN_CITED
            internal const int Name1 = 8;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = 4;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name3 = 3;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            return value1.Count / 2 <= Name1;   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0024 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0024
            {
                internal enum Name5 { Name6, Other }
                internal enum Name8 { Name9, Other }
                internal enum Name12 { Name13, Other }
                internal enum Name17 { Name9, Name22, Name23, Name24, Name27, Other }
                internal enum Name20 { Name21 }
                internal sealed class Name33 { }
                internal sealed class Name40 : Exception { }
                internal sealed class Name2
                {
                    public Name5 Name4;
                    public Name8 Name7;
                    public List<int> Name14 = new();
                    public int Name30, Name37;
                    public Name8 Name31(int i) => Name8.Name9;
                    public List<Name17> Name34 = new();
                    public double[][] Name26 = Array.Empty<double[]>();
                }
                internal sealed class Name3
                {
                    public bool Name10;
                    public Name12 Name11;
                    public int Name16;
                }
                internal static class Name18
                {
                    public static Name33 Name19(double[] a, Name20 b) => new();
                    public static Name33 Name25(double a) => new();
                }
                internal sealed class Res { public int Name39; }
                internal sealed class Runner { public Res Name38(List<Name33> a) => new(); }
                internal static class Name35 { public static Runner Name36(int a) => new(); }
                internal static class Holder
                {
                    private const int Name15 = 16;
                    private static readonly double[] Name28 = [1.0];
            // BEGIN_CITED
                internal static string? Name1(Name2 value1, Name3 value2)
                {
                    if (value1.Name4 == Name5.Name6)
                        return "…";
                    if (value1.Name7 != Name8.Name9)
                        return "…";
                    if (value2.Name10)
                        return "…";
                    if (value2.Name11 == Name12.Name13)
                        return "…";
                    if (value1.Name14.Count > Name15)
                        return "…";
                    if (value1.Name14.Count != value2.Name16)
                        return "…";
                    for (var value3 = 0; value3 < value1.Name30; value3++)
                    {
                        if (value1.Name31(value3) != Name8.Name9)
                            return "…";
                    }
                    return Name32(value1) ? null : "…";
                }
            // END_CITED
            // BEGIN_CITED
                    private static bool Name32(Name2 value1)
                    {
                        var value5 = new double[Name29];   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                        for (var value7 = 0; value7 < value5.Length; value7++)
                            value5[value7] = 1.0 + ((value7 * 7) % 13) * 0.05;
                        var value4 = new List<Name33>();
                        var value6 = 0;
                        foreach (var value3 in value1.Name34)
                        {
                            switch (value3)
                            {
                                case Name17.Name9:
                                    value4.Add(Name18.Name19(value5, Name20.Name21));
                                    break;
                                case Name17.Name22:
                                    return false;
                                case Name17.Name23 or Name17.Name24:
                                    value4.Add(Name18.Name25(value1.Name26[0][value6++]));
                                    break;
                                case Name17.Name27:
                                    value4.Add(Name18.Name25(Name28[^1]));
                                    break;
                                default:
                                    value4.Add(Name18.Name25(0.0));
                                    break;
                            }
                        }
                        try
                        {
                            return Name35.Name36(value1.Name37).Name38(value4).Name39 == 0;
                        }
                        catch (Name40)
                        {
                            return false;
                        }
                    }
            // END_CITED
            // BEGIN_CITED
            internal const int Name29 = 512;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
            // END_CITED
                }
            }
            """";

        private const string Source0025 =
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
            namespace CanonicalCase_0025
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
                internal static class Name3
                {
                    internal static class Name4 {
                        public const int Name2 = 1;
                    }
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
                    public GenItem Name2 { get; set; } = null!;
                    public GenItem Name4 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name4;
                    public const int Name5 = 1;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 4_096;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name2 = 4_096;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > Name3.Name4.Name2)
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value2 is < 0 or > Name1 ||   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                (value2 != 0 && value3 is < 1 or > Name5))
            {
                throw new ArgumentOutOfRangeException(nameof(value2));
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0026 =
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
            namespace CanonicalCase_0026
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name3;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 64;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > Name1 ||
                    (value1 != 0 &&
                     value2 != Name2.Name3))
                {
                    throw new ArgumentOutOfRangeException(nameof(value1));
                }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe class ExtraPart2 : SharedContext
                {
            // BEGIN_CITED

            public const int Name1 = 64;
            // END_CITED
                }
            }
            """";

        private const string Source0027 =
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
            namespace CanonicalCase_0027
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
                    public GenItem Name10 { get; set; } = null!;
                    public GenItem Name2 { get; set; } = null!;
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
                    protected static GenItem Name12(params object?[] args) => new();
                    protected static GenItem Name13(params object?[] args) => new();
                    public static int Name2;
                    public static int Name3;
                    public static int Name4;
                    public static int Name5;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static int Name9;
                    public static GenItem value;
                    public static int value1;
                    public static int value10;
                    public static int value11;
                    public static int value12;
                    public static int value13;
                    public static int value14;
                    public static int value15;
                    public static int value16;
                    public static int value2;
                    public static GenItem value3;
                    public static GenItem value4;
                    public static int value5;
                    public static int value6;
                    public static int value7;
                    public static int value8;
                    public static int value9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal enum Name1
            {
                Name2 = 0,
                Name3 = 1,   // <- MUST-NOT-FIRE here
                Name4 = 2,
                Name5 = 3,
                Name6 = 4,
                Name7 = 5
            }
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = value3.Name8
                        .Select((value4, value5) => (value4.Name9, Name10: value5))
                        .ToDictionary(value => value.Name9, value => value.Name10, StringComparer.Ordinal);
                    var value6 = Name12("…");
                    var value7 = Name12("…");
                    var value8 = Name12("…");
                    var value9 = Name12("…");
                    var value10 = Name12("…");
                    var value11 = Name12("…");
                    var value12 = Name12("…");
                    var value13 = Name12("…");
                    var value14 = Name12("…");
                    var value15 = Name13(value3, value1);
                    var value16 = new List<int> { (int)Name1.Name2 };
                    if (value14 >= 0)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0028 =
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
            namespace CanonicalCase_0028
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
                    public string Name1 { get; set; } = "";
                    public GenItem Name3 { get; set; } = null!;
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public bool Name8 { get; set; }
                }
                internal class Name10 : GenItem { public Name10(params object?[] args) : base(args) { }  }
                internal class Name11 : GenItem { public Name11(params object?[] args) : base(args) { }  }
                internal class Name2 : GenItem { public Name2(params object?[] args) : base(args) { }  }
                internal class Name3 : GenItem { public Name3(params object?[] args) : base(args) { }  }
                internal class Name9 : GenItem { public Name9(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name0(params object?[] args) => new();
                    public static int[] Name1;
                    public static int Name4;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static GenItem value;
                    public static List<GenItem> value1;
                    public static int value10;
                    public static int value11;
                    public static List<GenItem> value2;
                    public static List<GenItem> value3;
                    public static List<GenItem> value4;
                    public static GenItem value5;
                    public static GenItem value6;
                    public static int value7;
                    public static int value8;
                    public static List<GenItem> value9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                if (value1.Count < 2 || value2.Count == 0)   // <- MUST-FIRE here
                    throw new ArgumentException("…", nameof(value1));
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private static Name2 Name0(IReadOnlyList<Name9> value1, Name10 value5, int[] value6, int[] value7, int[] value8, int[] value3, List<Name11> value9, int[] value10, int[] value4, List<int> value11)
            {
                return new Name2(
                    value1.Count,
                    value6,
                    value7,
                    value8,
                    value3,
                    value9.Select(value => value.Name3).ToArray(),
                    value9.Select(value => value.Name4).ToArray(),
                    value9.Select(value => value.Name5).ToArray(),
                    value10,
                    value4,
                    value11.ToArray(),
                    value1.Count >= 3 &&
                        (value3.Any(value => value > 1) ||
                         value4.Any(value => value > 1) ||
                         value5.Name1.Length > 1)
                        ? 2
                        : 1,
                    value5);
            }
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private static bool Name2(Name3 value6) =>
                value6.Name4 == Name5.Name6 &&
                value6.Name7 == 2 &&
                !value6.Name8;
            // END_CITED
                }
            }
            """";

        private const string Source0029 =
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
            namespace CanonicalCase_0029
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
                    public static int[] Name1;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Math.Min(3, Math.Max(1, Name1[value2] / 2));   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0030 =
            """"
            using System;
            namespace CanonicalCase_0030
            {
                internal static class Holder
                {
                    private static bool IsProduction(int coefficientCount) => coefficientCount != Name1;
                    private sealed class Policy { internal Policy(int coefficientCount) { CoefficientCount = coefficientCount; } internal int CoefficientCount { get; } }
                    internal static object CreateProduction() => new Policy(Name1);
                    private static ulong Name8(int a, int b) => 1UL;
                    private static ulong Name9(ulong a, ulong b) => 1UL;
                    private static ulong Name10(ulong a) => a;
            // BEGIN_CITED
            public const int Name1 = 14;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            internal static (int Name3, int Name4, double Name5, double Name6) Name7(ulong value1, int value2, int value3, int value4, int value5)
            {
                var value6 = checked(value3 * (value3 - 1) / 2);
                var value7 = checked((value4 + value6 - 1) / value6);
                var value8 = Name8(value3, value4);
                var value9 = (ulong)value5 + 3UL;
                if (value9 >= value8)
                    value9 %= value8;
                if (value9 == 0UL)
                    value9 = 1UL;
                while (Name9(value9, value8) != 1UL)
                {
                    value9++;
                    if (value9 >= value8)
                        value9 = 1UL;
                }
                var value10 = (ulong)value4 % value8;
                if (value10 == 0UL)
                    value10 = 1UL;
                while (Name9(value10, value8) != 1UL)
                {
                    value10++;
                    if (value10 >= value8)
                        value10 = 1UL;
                }
                var value11 = value1 % value8;
                var value12 = checked(
                    (value11 * value10) %
                    value8);
                var value13 = checked(
                    (value12 +
                     ((ulong)value2 * value9) % value8) %
                    value8);
                return Name2(value3, value5, value6, value7, value11, value13);
            }
            private static (int Name3, int Name4, double Name5, double Name6) Name2(int value4, int value5, int value6, int value7, ulong value8, ulong value9)
            {
                var value10 = checked((int)(value9 % (ulong)value6));
                var value11 = checked((int)(
                    value9 / (ulong)value6 %
                    checked((ulong)value7 * 2UL)));
                var value12 = value11 / 2;
                var value13 = (value11 & 1) == 0
                    ? 1.0
                    : -1.0;
                var value14 = 0;
                var value15 = value4 - 1;
                while (value10 >= value15)
                {
                    value10 -= value15;
                    value14++;
                    value15--;
                }
                var value16 = checked(value14 + 1 + value10);
                var value17 = Name10(
                    value8 ^
                    checked((ulong)value10 + 1UL) *
                        0xD1B54A32D192ED03UL ^
                    checked((ulong)value5) * 0x94D049BB133111EBUL);
                var value18 = (value17 >> 11) / 9007199254740992.0;
                var value19 = (value12 + value18) / value7;
                var value20 = value19 * 2.0 - 1.0;
                return (
                    value14,
                    value16,
                    value13 * (1.0 - value20 * value20),
                    value13 * 2.0 * value20);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0031 =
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
            namespace CanonicalCase_0031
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
                    public GenItem Name9 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    protected static GenItem Name2(params object?[] args) => new();
                    protected static GenItem Name3(params object?[] args) => new();
                    protected static GenItem Name4(params object?[] args) => new();
                    protected static GenItem Name5(params object?[] args) => new();
                    protected static GenItem Name6(params object?[] args) => new();
                    protected static GenItem Name7(params object?[] args) => new();
                    public static GenItem Name8;
                    public static int Name9;
                    public static int value1;
                    public static int value10;
                    public static int value11;
                    public static int value12;
                    public static ulong value2;
                    public static int value3;
                    public static int value4;
                    public static int value5;
                    public static int value7;
                    public static int value8;
                    public static ulong value9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal static double Name1(
                ulong value1,
                int value2,
                int value3,
                int value4,
                int value5)
            {
                global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value2, 0, nameof(value2));
                global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value5, 2, nameof(value5));   // <- MUST-FIRE here
                var value7 = Name2(
                    value3,
                    value4);
                var value8 = value1 / value7;
                var value9 = checked((ulong)value5);
                var value10 = value9 / 2UL + 1UL;
                while (Name3(value10, value9) != 1UL)
                {
                    value10++;
                    if (value10 >= value9)
                        value10 = 1UL;
                }
                var value11 = checked(
                    (value8 % value9 +
                     (checked((ulong)value2) * value10) % value9) %
                    value9);
                var value12 = Name5(
                    value8 ^
                    checked((ulong)value2 + 1UL) *
                        0xA24BAED4963EE407UL ^
                    checked((ulong)value5) * 0x9FB21C651E98DF25UL);
                return Name6(
                    value12,
                    value11,
                    value9);
            }
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal double Name4(ulong value1)
            {
                var value2 = Name7(value1);
                return 1.0 + (value2 + 1UL) /
                    (double)Name8.Name9;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0032 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0032
            {
                internal sealed class Obj
                {
                    public int Name1;
                    public int[] Name2 = [];
                    public int Name4;
                    public static int Name3 = 0;
                }
                internal static class Name2 { public const int Name3 = 1; }
                internal static class Holder
                {
                    private static void Sink(int a, int b) { }
                    public static void Run(Obj value2, int value4, Dictionary<int, int> value5, object? value6)
                    {
            // BEGIN_CITED
            foreach (var value1 in value2.Name2)
            {
                if (checked(4 * value1 + 7) > value2.Name1 ||   // <- MUST-FIRE here
                    !Enumerable.Range(value4, value1).All(value5.ContainsKey))
                {
                    continue;
                }
            // END_CITED
            // BEGIN_CITED
            }
            // END_CITED
                        Sink(
            // BEGIN_CITED
            value6 is null
                ? value2.Name4
                : Name2.Name3,
            // END_CITED
                            0);
                    }
                }
            }
            """";

        private const string Source0033 =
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
            namespace CanonicalCase_0033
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int Name3;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                if (Name1 == Name2.Name3 ? value1 is < 64 or > 4096 : value1 != 1)   // <- MUST-FIRE here
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value2 < 64 ||
                    !System.Numerics.BitOperations.IsPow2(
                        checked((uint)value2)))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value2));
                }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name4 = 64;
            // END_CITED
                }
            }
            """";

        private const string Source0034 =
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
            namespace CanonicalCase_0034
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static ulong BatchCount(ulong remaining) => global::System.Math.Min(remaining, (ulong)Name4);
                    private static string Describe() => Name4.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
            // BEGIN_CITED
            internal const int Name1 = Name2.Name3;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name4 = 1_024;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name3 = 64;
            internal const int Name5 = 4;
            // END_CITED
                }
            }
            """";

        private const string Source0035 =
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
            namespace CanonicalCase_0035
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
                internal static class Name3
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
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    internal static ulong CurrentWindowBase(ulong cycleCoordinate) { var windowSize = (ulong)Name1; return cycleCoordinate / windowSize * windowSize; }
                    private static string Describe() => Name1.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
            // BEGIN_CITED
            internal const int Name1 = 4_096;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = Name3.Name1;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name4 = 256;
            // END_CITED
                }
            }
            """";

        private const string Source0036 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0036
            {
                internal sealed class Name1 { }
                internal sealed class Row { public string Name5 = ""; }
                internal sealed class Name3 { public List<Row> Name4 = new(); }
                internal sealed class Name6
                {
                    public const int Name7 = 1;
                    public Name6(int x) { }
                }
                internal sealed class Name9
                {
                    public static ulong Name12(ulong a, ulong b) => a + b;
                }
                internal sealed class Holder
                {
                    public static Name1 Name2(Name3 a, Name6 b) => new();
                    private static ulong Name11(ulong a) => a;
                    private static Name9 Name13(ulong a, ulong b, ref int c) => new();
                    private static bool Name14(Name9 a) => false;
            // BEGIN_CITED
            public static Name1 Name2(Name3 value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                if (!value1.Name4.Any(value2 =>
                        value2.Name5.StartsWith("…", StringComparison.Ordinal)))
                {
                    throw new NotSupportedException(
                        "…");
                }
                return Name2(value1, new Name6(Name6.Name7));
            }
            // END_CITED
            // BEGIN_CITED
            private const int Name8 = 64;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            internal Name9 Name10(ulong value4)
            {
                var value5 = Name11(value4);
                for (var value3 = 0; value3 < Name8; value3++)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                {
                    var value6 = 0;
                    var value7 = Name9.Name12(value4, (ulong)value3);
                    var value8 = Name13(value5, value7, ref value6);
                    if (!Name14(value8))
                        return value8;
                }
                throw new InvalidOperationException("…");
            }
            // END_CITED
                }
            }
            """";

        private const string Source0037 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0037
            {
                public enum Name2 { All, Name4 }
                internal sealed class Item { public int Name8; }
                internal static class Holder
                {
                    private static readonly HashSet<string> Name6 = new(StringComparer.Ordinal);
            // BEGIN_CITED
            private static readonly HashSet<string> Name1 = new(StringComparer.Ordinal)
            {
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…"
            };
            // END_CITED
            // BEGIN_CITED
            public static Name2 Name3(bool value1) =>
                value1 ? Name2.All : Name2.Name4;
            public static bool Name5(string value2) =>
                Name6.Contains(value2) && !Name1.Contains(value2);
            public static bool Name7(string value2, Name2 value3) =>
                value3 == Name2.All || Name5(value2);
            // END_CITED
                    public static void Check(List<Item> value4)
                    {
            // BEGIN_CITED
                if (value4.Any(value5 => value5.Name8 is < 1 or > 3))   // <- MUST-FIRE here
                    throw new ArgumentException("…", nameof(value4));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0038 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0038
            {
                internal sealed class Cfg
                {
                    public int Name3, Name4, Name5;
                    public List<double> Name2 = new();
                }
                internal static class Holder
                {
                    public static void Check(List<double>? value1, Cfg Name1)
                    {
            // BEGIN_CITED
            if (value1 is { Count: > 256 } ||   // <- MUST-FIRE here
                value1 is not null &&
                (value1.Any(value => !double.IsFinite(value)) ||
                 value1.Select(BitConverter.DoubleToInt64Bits).Distinct().Count() !=
                     value1.Count))
                throw new ArgumentException("…",
                    nameof(value1));
            // END_CITED
            // BEGIN_CITED
            if (Name1.Name3 is < 0 or > 65 || Name1.Name4 < 0 ||
                Name1.Name5 is < 1 or > 1_048_576 ||
                Name1.Name2.Count > 256 ||
                Name1.Name2.Any(value => !double.IsFinite(value)))
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0039 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0039
            {
                using Name19 = System.StringComparison;
                internal static class Ext
                {
                    extension(string)
                    {
                        public static string Name16(string? a, string? b, StringComparison c) => a ?? "";
                    }
                    extension(Array)
                    {
                        public static IReadOnlyList<T> Name23<T>(T[] items) => items;
                        public static T[] Name29<T>() => Array.Empty<T>();
                    }
                    extension<T>(IEnumerable<T> seq)
                    {
                        public IEnumerable<R> Name25<R>(Func<T, IEnumerable<R>> sel) => seq.SelectMany(sel);
                    }
                }
                internal static class Name17 { public const string Name18 = ""; }
                internal static class Name20 { public static void Name21(int a, int b, int c) { } }
                internal sealed class VIn { public object? Name1; public object? Name2; public object? Name3; public object? Name4; public int? Name5; public int[]? Name7; public int? Name8; public int? Name9; public int Name10; public int Name12; public bool? Name13; }
                internal sealed class V3 { public int Name14; public int? Name5; public int Name15; }
                internal sealed class V5 { public bool Name24; public int[]? Name26; public string Name28 = ""; }
                internal sealed class Name27 { public Name27(string a, string b, int c) { } }
                internal sealed class Name6
                {
                    public Name6(params object?[] a) { }
                    public int[] Name7 = Array.Empty<int>();
                    public int Name8; public int Name9; public int Name10; public bool Name13;
                    public int Name30, Name31, Name32, Name33, Name34, Name35;
                }
                internal sealed class Name22 { public Name22(params object?[] a) { } }
                internal static class Holder
                {
                    private static int Name11(int a, int b) => a;
                    internal static Name22 Run(VIn value, int value2, V3 value3, string? value4, V5[] value5)
                    {
            // BEGIN_CITED
            if (value.Name1 is not null || value.Name2 is not null || value.Name3 is not null ||
                value.Name4 is not null || value.Name5 is not (null or 65))   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED

            var value1 = new Name6(value.Name7 ?? [], value.Name8 ?? -1,
                value.Name9 ?? 0, value.Name10,
                Name11(value.Name12, value2),
                value.Name13 ?? false, value2,
                value3.Name14, value3.Name5, value3.Name15,
                string.Equals(value4, Name17.Name18, StringComparison.Ordinal));
            Name20.Name21(value5.Length, value1.Name8, 0);
            return new Name22(Array.AsReadOnly(value5.Where(value6 => value6.Name24)
                    .SelectMany(value6 => (value6.Name26 ?? value1.Name7).Select(value7 =>
                        new Name27("…", value6.Name28, value7))).ToArray()),
                Array.AsReadOnly(Array.Empty<double>()), value1.Name30, value1.Name7, value1.Name10,
                value1.Name8, 65, null, null, value1.Name9,
                value1.Name13, value1.Name31,
                value1.Name32, value1.Name33, value1.Name34, value1.Name35);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0040 =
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
            namespace CanonicalCase_0040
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
                    public static int Name1;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 > 255)   // <- MUST-FIRE here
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

            if (Name1 + value2 > 255)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0041 =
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
            namespace CanonicalCase_0041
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
                }
                internal class Name4 : GenItem { public Name4(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int value1;
                    public static int value2;
                    public static List<GenItem> value3;
                    public static int value4;
                    public static int value5;
                    public static int value6;
                    public static int value7;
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

                    for (Name2.Name3.Name4 value1 = 0; value1 < value2 && value3.Count - value4 < value5 && value6 < value5 * 256; value1++, value6++)
            // END_CITED
                        { _loopSink.Add(0); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value7 = Math.Max(1, value5 / Name1);   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0042 =
            """"
            using System;
            namespace CanonicalCase_0042
            {
                internal enum Name0 { Name1, Name2, Other }
                internal static class Name3 { public const int Name4 = 2; }
                internal sealed class Inner { public int? Name7; }
                internal sealed class Mid { public Inner Name6 = new(); }
                internal sealed class Outer { public Mid Name5 = new(); }
                internal static class Name2
                {
                    public const int Name4 = 4;
                    public static void Name3(int a, int b, int c) { }
            // BEGIN_CITED
            public const int Name1 = 768;   // <- MUST-FIRE here
            // END_CITED
                }
                internal static class Holder
                {
                    private const int Name1 = Name2.Name1;
                    public static void Run(Name0 value1, int value2, Outer value3, int value5, int value6)
                    {
            // BEGIN_CITED
                if (value1 is Name0.Name1 or Name0.Name2 &&
                    value2 != 1 &&
                    value2 < Name3.Name4)
                    throw new ArgumentOutOfRangeException(nameof(value2));
            // END_CITED
            // BEGIN_CITED
                Name2.Name3(
                    checked(value2 * Name2.Name4),
                    Name2.Name1,
                    value3.Name5.Name6.Name7 ?? 1);
            // END_CITED
            // BEGIN_CITED
            global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value5, Name1, nameof(value5));   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            if (value6 < Name2.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { }
                    }
                }
            }
            """";

        private const string Source0043 =
            """"
            using System;
            namespace CanonicalCase_0043
            {
                internal static class IntOptExt
                {
                    extension(int? x)
                    {
                        public int Name2 => x.GetValueOrDefault();
                    }
                }
                internal sealed class A { public int? Name1; }
                internal sealed class B { public int? Name5, Name3, Name4; }
                internal static class Holder
                {
                    private static void Call(int a, int b, int c) { }
                    public static void Run(A value1, B? value2, int value3)
                    {
            // BEGIN_CITED
            var value4 = value2?.Name5 ??
                (value1.Name1 is > 0
                    ? Math.Min(value1.Name1.Name2, 64) : 64);   // <- MUST-FIRE here
            // END_CITED
                        Call(
            // BEGIN_CITED
            value2?.Name3 ?? Math.Min(32, value3),
            // END_CITED
            // BEGIN_CITED
            value2?.Name4 ?? 8,
            // END_CITED
                            value4);
                    }
                }
            }
            """";

        private const string Source0044 =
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
            namespace CanonicalCase_0044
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
                    public static double value;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (!double.IsFinite(value) || Math.Abs(value) >= 7.9e28)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0045 =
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
            namespace CanonicalCase_0045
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
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private int BatchCapacity { get; set; }
                    private void Lay() { BatchCapacity = Name1; }
                    private static ulong BatchBytes(ulong batchOffset) => checked(batchOffset + (ulong)Name1 * sizeof(int));
            // BEGIN_CITED
            private const int Name1 = 256;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = 4;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 != Name2 * 32)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0046 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0046
            {
                internal enum Name6 { Name7, Other }
                internal sealed class Ctx { public List<string> Name4 = new(); }
                internal static class Name2
                {
                    public static int Name3(int a, List<string> b, IEnumerable<string> c) => 0;
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static readonly IReadOnlyList<string> Name1 =   // <- MUST-NOT-FIRE here
            [
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…",
                "…"
            ];
            // END_CITED
                    public static void Run(int value2, Ctx value3, Name6 value4)
                    {
            // BEGIN_CITED
                var value1 = Name2.Name3(
                    value2, value3.Name4, Name1.Concat(value4 == Name6.Name7
                        ? ["…"] : Array.Empty<string>()).Where(value5 =>
                        !value3.Name4.Contains(value5, StringComparer.Ordinal)));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0047 =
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
            namespace CanonicalCase_0047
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
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static List<GenItem> value4;
                    public static int value5;
                    public static int value6;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            private static int[] Name1(IEnumerable<int> value1, int value2,
                int value3)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value4 = value1.ToArray();
                if (value4.Length == 0 || value4[0] != 0)   // <- MUST-NOT-FIRE here
                    throw new ArgumentException("…", nameof(value1));
                if (value4.Where((value5, value6) =>
                        value5 < 0 || value6 > 0 && value5 <= value4[value6 - 1]).Any())
                {
                    throw new ArgumentException(
                        "…",
                        nameof(value1));
                }
                if (value2 < 0 || value4.Any(value5 => value5 > value2))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value2),
                        "…");
                }
            // END_CITED
            throw new InvalidOperationException();
            }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        { 
            // BEGIN_CITED

                return value4;
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0048 =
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
            namespace CanonicalCase_0048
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
            public const int Name1 = 150_000;   // <- MUST-NOT-FIRE here
            public const int Name2 = 300_000;
            // END_CITED
                }
            }
            """";

        private const string Source0049 =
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
            namespace CanonicalCase_0049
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
                    private static int RequestedEntryCapacity(int? candidateRootCount) => global::System.Math.Max(Name1, candidateRootCount ?? Name1);
            // BEGIN_CITED
            internal const int Name1 = 8_192;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name2 = 65;
            // END_CITED
                }
            }
            """";

        private const string Source0050 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0050
            {
                internal sealed class V2 { public ulong Name4; }
                internal static class Name1
                {
            // BEGIN_CITED

            private const ulong Name5 = 1UL << 52;
            private const ulong Name6 = 4094UL;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
            public const ulong Name2 = Name6 * Name5;
            // END_CITED
                    public static ulong Name3(ulong x) => x;
                }
                internal static class Holder
                {
                    internal static ulong Run(ulong value1, V2 value2, int value3)
                    {
            // BEGIN_CITED
                if (value1 > Name1.Name2)   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED

                    var value = Name1.Name3(value2.Name4 + (ulong)value3);
            // END_CITED
                        return value;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-0001")]
        public Task CC0001Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0001",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0001);

        [Fact(DisplayName = "CC-0002")]
        public Task CC0002Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0002",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0002);

        [Fact(DisplayName = "CC-0003")]
        public Task CC0003Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0003",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0003);

        [Fact(DisplayName = "CC-0004")]
        public Task CC0004Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0004",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0004);

        [Fact(DisplayName = "CC-0005")]
        public Task CC0005Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0005",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0005);

        [Fact(DisplayName = "CC-0006")]
        public Task CC0006Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0006",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0006);

        [Fact(DisplayName = "CC-0007")]
        public Task CC0007Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0007",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0007);

        [Fact(DisplayName = "CC-0008")]
        public Task CC0008Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0008",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0008);

        [Fact(DisplayName = "CC-0009")]
        public Task CC0009Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0009",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0009);

        [Fact(DisplayName = "CC-0010")]
        public Task CC0010Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0010",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0010);

        [Fact(DisplayName = "CC-0011")]
        public Task CC0011Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0011",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0011);

        [Fact(DisplayName = "CC-0012")]
        public Task CC0012Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0012",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0012);

        [Fact(DisplayName = "CC-0013")]
        public Task CC0013Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0013",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source0013);

        [Fact(DisplayName = "CC-0014")]
        public Task CC0014Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0014",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0014);

        [Fact(DisplayName = "CC-0015")]
        public Task CC0015Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0015",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0015);

        [Fact(DisplayName = "CC-0016")]
        public Task CC0016Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0016",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0016);

        [Fact(DisplayName = "CC-0017")]
        public Task CC0017Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0017",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0017);

        [Fact(DisplayName = "CC-0018")]
        public Task CC0018Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0018",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0018);

        // Overwatch ruling (21 Dec, d294f4082): argument to an opaque non-.NET library outside the analysed source is MUST-NOT-FIRE (NoLimit).
        [Fact(DisplayName = "CC-0019")]
        public Task CC0019Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0019",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0019);

        [Fact(DisplayName = "CC-0020")]
        public Task CC0020Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0020",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0020);

        [Fact(DisplayName = "CC-0021")]
        public Task CC0021Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0021",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0021);

        [Fact(DisplayName = "CC-0022")]
        public Task CC0022Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0022",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0022);

        [Fact(DisplayName = "CC-0023")]
        public Task CC0023Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0023",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0023);

        [Fact(DisplayName = "CC-0024")]
        public Task CC0024Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0024",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0024);

        [Fact(DisplayName = "CC-0025")]
        public Task CC0025Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0025",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0025);

        [Fact(DisplayName = "CC-0026")]
        public Task CC0026Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0026",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0026);

        [Fact(DisplayName = "CC-0027")]
        public Task CC0027Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0027",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0027);

        [Fact(DisplayName = "CC-0028")]
        public Task CC0028Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0028",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0028);

        [Fact(DisplayName = "CC-0029")]
        public Task CC0029Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0029",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0029);

        [Fact(DisplayName = "CC-0030")]
        public Task CC0030Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0030",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0030);

        [Fact(DisplayName = "CC-0031")]
        public Task CC0031Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0031",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0031);

        [Fact(DisplayName = "CC-0032")]
        public Task CC0032Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0032",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0032);

        [Fact(DisplayName = "CC-0033")]
        public Task CC0033Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0033",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0033);

        [Fact(DisplayName = "CC-0034")]
        public Task CC0034Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0034",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0034);

        [Fact(DisplayName = "CC-0035")]
        public Task CC0035Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0035",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0035);

        [Fact(DisplayName = "CC-0036")]
        public Task CC0036Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0036",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0036);

        [Fact(DisplayName = "CC-0037")]
        public Task CC0037Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0037",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0037);

        [Fact(DisplayName = "CC-0038")]
        public Task CC0038Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0038",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0038);

        [Fact(DisplayName = "CC-0039")]
        public Task CC0039Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0039",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0039);

        [Fact(DisplayName = "CC-0040")]
        public Task CC0040Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0040",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0040);

        [Fact(DisplayName = "CC-0041")]
        public Task CC0041Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0041",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0041);

        [Fact(DisplayName = "CC-0042")]
        public Task CC0042Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0042",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0042);

        [Fact(DisplayName = "CC-0043")]
        public Task CC0043Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0043",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0043);

        [Fact(DisplayName = "CC-0044")]
        public Task CC0044Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0044",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0044);

        [Fact(DisplayName = "CC-0045")]
        public Task CC0045Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0045",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0045);

        [Fact(DisplayName = "CC-0046")]
        public Task CC0046Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0046",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source0046);

        [Fact(DisplayName = "CC-0047")]
        public Task CC0047Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0047",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0047);

        [Fact(DisplayName = "CC-0048")]
        public Task CC0048Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0048",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0048);

        [Fact(DisplayName = "CC-0049")]
        public Task CC0049Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0049",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0049);

        [Fact(DisplayName = "CC-0050")]
        public Task CC0050Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0050",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0050);
    }
}
