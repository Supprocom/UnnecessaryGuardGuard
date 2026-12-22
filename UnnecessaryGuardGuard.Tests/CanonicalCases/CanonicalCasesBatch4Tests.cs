using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch4Tests
    {
        private const string Source0151 =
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
            namespace CanonicalCase_0151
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
            // BEGIN_CITED
            internal const int Name1 = 5;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 >= Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0152 =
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
            namespace CanonicalCase_0152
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
            internal const int Name1 = 1;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            Math.Max(1, value1 - value2 - Name1);   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0153 =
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
            namespace CanonicalCase_0153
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
                    public const int Name12 = 1;
                }
                public unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public double Name1 { get; init; } = 40.0;   // <- MUST-FIRE here
            public double Name2 { get; init; } = 10.0;
            public int Name3 { get; init; } = 300;
            public double Name4 { get; init; } = 1.0;
            public IReadOnlyList<double> Name5 { get; init; } = Array.AsReadOnly<double>([15.0, 20.0]);
            public int Name7 { get; init; } = 24;
            public double Name8 { get; init; } = 1.0 / 256.0;
            public double Name9 { get; init; } = 1.0 / 16384.0;
            public double Name10 { get; init; } = 10.0;
            public double Name11 { get; init; } = 60.0;
            // END_CITED
                }
                public unsafe class ExtraPart1 : SharedContext
                {
            // BEGIN_CITED

            internal const int Name12 = 24;
            internal const double Name8 = 1.0 / 256.0;
            internal const double Name9 = 1.0 / 16384.0;
            internal const double Name10 = 10.0;
            internal const double Name11 = 60.0;
            // END_CITED
                }
                public unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (!double.IsFinite(Name1) || Name1 <= 0 || !double.IsFinite(Name2) || Name2 <= 0 ||
                Name3 < 1 || Name7 < 2)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0154 =
            """"
            using System.IO;
            namespace System.Text.Json.Serialization
            {
                public enum JsonIgnoreCondition { Never, Always, WhenWritingDefault, WhenWritingNull }
                public sealed class JsonIgnoreAttribute : System.Attribute { public JsonIgnoreCondition Condition { get; set; } }
            }
            namespace CanonicalCase_0154
            {
                public sealed class Holder
                {
                    public int Name14;
            // BEGIN_CITED
            public const int Name1 = 4_096;   // <- MUST-FIRE here
            public const int Name2 = 65_536;
            public const int Name3 = 65_536;
            public const int Name4 = 16;
            // END_CITED
            // BEGIN_CITED
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public int? Name5 { get; init; }
            // END_CITED
                    public void Validate()
                    {
            // BEGIN_CITED
            if (Name14 is <= 0 or > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0155 =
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
            namespace CanonicalCase_0155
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
                    private static void Evaluate(long maximumPreparedColumnBytes)
                    {
                        if (maximumPreparedColumnBytes is < 0 or > Name1)
                            throw new ArgumentOutOfRangeException(nameof(maximumPreparedColumnBytes));
                    }
                    private static void EvaluateDefault() => Evaluate(Name1);
            // BEGIN_CITED
            private const long Name1 = 64L * 1024 * 1024;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0156 =
            """"
            namespace CanonicalCase_0156
            {
                internal sealed class Name3 { }
                internal static class Holder
                {
                    private static double For(double threshold = Name1) => threshold;
                    internal static double Production() => For(Name1);
                    private static Name3 Name5(string a, double b) => new();
            // BEGIN_CITED
            internal const double Name1 = 0.05;   // <- MUST-FIRE here
            internal const string Name2 = "…";
            // END_CITED
            // BEGIN_CITED
            internal static Name3 Name4(string value1) =>
                Name5(value1, Name1);
            // END_CITED
                }
            }
            """";

        private const string Source0157 =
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
            namespace CanonicalCase_0157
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
            internal const int Name1 = 120;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const int Name2 = 256;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal TimeSpan Name3 { get; init; } = TimeSpan.FromSeconds(5);
            internal TimeSpan Name4 { get; init; } = TimeSpan.FromSeconds(30);
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            while (value1.Count > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { _loopSink.Add(0); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0158 =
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
            namespace CanonicalCase_0158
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
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 100_000_000;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                value1 = value2 is { } value3 ? Math.Min(value4, value3) : value4;
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (Name2 is <= 0 or > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0159 =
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
            namespace CanonicalCase_0159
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
                    private readonly SortedSet<int> waiting = new();
                    private List<int> TakeFromPool(int count)
                    {
                        var batch = new List<int>(Math.Min(count, waiting.Count));
                        while (batch.Count < count && waiting.Count > 0)
                        {
                            var next = waiting.Min;
                            waiting.Remove(next);
                            batch.Add(next);
                        }
                        return batch;
                    }
                    internal List<int> Rank() => TakeFromPool(Name1);
            // BEGIN_CITED
            internal const int Name1 = 64;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const int Name2 = 256;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                const int value1 = 256;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0160 =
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
            namespace CanonicalCase_0160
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
                    public static int[]? value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const long Name1 = 64L << 20;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 is null || value1.Length >= Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0161 =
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
            namespace CanonicalCase_0161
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
                    public GenItem Name3 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name3;
                    public static int value1;
                    public static GenItem value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static int[] Steps(int count) { var starts = new int[count]; for (var batchStart = 0; batchStart < count; batchStart += Name1) { starts[batchStart] = global::System.Math.Min(count, checked(batchStart + Name1)); } return starts; }
            // BEGIN_CITED
            private const int Name1 = 1_024;   // <- MUST-FIRE here
            private const int Name2 = 128;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = checked(value2.Name3 * 4);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = checked(value2.Name3 * 4);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0162 =
            """"
            namespace CanonicalCase_0162
            {
                internal sealed class Name4
                {
            // BEGIN_CITED
            internal const double Name1 = 40.0;   // <- MUST-FIRE here
            internal const double Name2 = 10.0;   // <- MUST-FIRE here
            internal const double Name3 = 86_400.0;
            // END_CITED
            // BEGIN_CITED
            internal Name4(long[] value1, double value2 = Name1, double value3 = Name2, double? value4 = null)
            // END_CITED
                    { }
                }
            }
            """";

        private const string Source0163 =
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
            namespace CanonicalCase_0163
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
            // BEGIN_CITED
            private const double Name1 = 1.959963984540054;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value1 = Name1 * Name1;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0164 =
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
            namespace CanonicalCase_0164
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
            internal static double[] Name1 { get; } = [0.05, 0.10];   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0165 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0165
            {
                internal sealed class VDouble { public bool Name1; public double Name2; }
                internal sealed class VInt { public bool Name1; public int Name2; }
                internal static class Holder
                {
                    internal static void M0(VDouble value1)
                    {
            // BEGIN_CITED
            if (value1.Name1 && (value1.Name2 < 0.0 || value1.Name2 > 1.0))   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                    }
                    internal static void M1(VInt value1)
                    {
            // BEGIN_CITED

            if (value1.Name1 && (value1.Name2 < 0 || value1.Name2 > 1))   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0166 =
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
            namespace CanonicalCase_0166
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
                    internal const int MaximumWeightHistogramRows = (int)(uint.MaxValue / Name1);
                    private static uint Units(double weight) => checked((uint)global::System.Math.Round(weight * Name1, global::System.MidpointRounding.ToEven));
                    private static double Copied(uint units) => units / (double)Name1;
            // BEGIN_CITED
            internal const uint Name1 = 1U << 8;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0167 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0167
            {
                internal static class Holder
                {
                    private const uint Name2 = 2;
            // BEGIN_CITED
            internal const int Name1 = (int)(uint.MaxValue / Name2);
            // END_CITED
                    internal static void Run(int[] value1)
                    {
            // BEGIN_CITED

                if (value1.Any(value => value > Name1))   // <- MUST-NOT-FIRE here
                    throw new ArgumentException("…", nameof(value1));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0168 =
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
            namespace CanonicalCase_0168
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
                    public const int Name4 = 1;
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
                    public GenItem Name4 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name2;
                    public static int Name4;
                    protected static GenItem Name5(params object?[] args) => new();
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static double Resolve(double discoveryQualificationThreshold = Name1) => discoveryQualificationThreshold;
                    private static double For(int kind, double threshold) => kind + threshold;
                    internal static double Production(int kind) => For(kind, Name1);
            // BEGIN_CITED
            public const double Name1 = 0.05;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED

                    Name2.Name1,
            // END_CITED
                        0);
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        object _sw = swI switch {
            // BEGIN_CITED

            Name3.Name4 => Name5(value1, Name1),   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            // END_CITED
                        _ => 0 };
                        return null;
                    }
                }
            }
            """";

        private const string Source0169 =
            """"
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0169
            {
                internal struct @var
                {
                    public static implicit operator @var(bool b) => default;
                }
                internal sealed class Holder
                {
                    private int Name4;
                    private static int? Name6;
                    private static object? Name7;
            // BEGIN_CITED
            internal const int Name1 = 256;   // <- MUST-FIRE here
            internal const int Name2 = 1024;
            internal const int Name3 = 65536;
            // END_CITED
                    public void Check(List<int> value1, HashSet<int> value2)
                    {
            // BEGIN_CITED
                if (value1.Count > 256)
                    throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
                if (!value2.Add(Name4) || value2.Count > 256)
                    throw new InvalidDataException("…");
            // END_CITED
                    }
            // BEGIN_CITED
            internal int Name5 => Name6 ?? Name1;   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            var value3 = Name6 > Name1 && Name7 is null;   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                }
            }
            """";

        private const string Source0170 =
            """"
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0170
            {
                internal sealed class Name13
                {
            // BEGIN_CITED
            public const int Name1 = 1024;   // <- MUST-FIRE here
            public const int Name2 = 32;
            public const int Name3 = 65536;
            // END_CITED
                    public string Name4 = "", Name5 = "";
                    public object? Name6;
                    public List<int>? Name7, Name8, Name12;
                    public int Name9, Name10, Name11;
                    public void Check()
                    {
            // BEGIN_CITED
            if (Name4.Length > 1024 || Name5.Length > 128 || Name6 is null || Name7 is null || Name8 is null ||
                Name7.Count is < 1 or > Name2 || Name8.Count is < 1 or > 64)
                throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
            if (Name9 is < 2 or > 65536 || Name10 is < 1 or > Name1 || Name11 is < 1 or > 65536)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            if (Name12 is not { Count: >= 1 and <= Name13.Name1 } value1)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0171 =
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
            namespace CanonicalCase_0171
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
                    public const int Name5 = 1;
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
                    public static GenItem? Name10;
                    public static GenItem? Name11;
                    public static GenItem? Name12;
                    public static GenItem Name13;
                    public const int Name5 = 1;
                    public static GenItem? Name6;
                    public static GenItem? Name7;
                    public static GenItem? Name8;
                    public static GenItem? Name9;
                    public static GenItem value1;
                    public static GenItem value2;
                    public static List<GenItem> value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 384;   // <- MUST-FIRE here
            internal const int Name2 = 16384;
            internal const int Name3 = 3 * Name4.Name5;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1.Name6 is { Count: < 1 or > 64 } || value1.Name7?.Name6 is { Count: < 1 or > 64 })
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value2.Name8 is { Count: < 1 or > 64 } || value2.Name9 is { Count: < 1 or > 32 } || value2.Name10?.Name11?.Name12 is { Count: < 1 or > 64 } || value2.Name11?.Name12 is { Count: < 1 or > 64 })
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

            if (value3.Count is < 1 or > Name1)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            if (value3.Count > Name13.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0172 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0172
            {
                internal sealed class Name2 { }
                internal static class Name5 { public const int Name1 = 65536; }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 65536;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal static int Count(Name2 value1, int value2 = 0)
            // END_CITED
                        => 0;
            // BEGIN_CITED

            internal const int Name3 = 64;
            // END_CITED
            // BEGIN_CITED
            private static int Name4(long value3) => value3 is >= 0 and <= Name1 ? (int)value3 :   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        0;
                    private static int Other(long value3)
                    {
            // BEGIN_CITED
            return value3 is >= 0 and <= Name5.Name1 ? (int)value3 :   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                            0;
                    }
                }
            }
            """";

        private const string Source0173 =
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
            namespace CanonicalCase_0173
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
                    public static int Name2;
                    public static string Name3;
                    public static int value1;
                    public static object? value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 4096;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        if (
            // BEGIN_CITED

                    Name2 is < 1 or > 4096 || Name3 is "…" && Name2 < 2 ||
            // END_CITED
                        false) { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name4 = 32;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 is < 1 or > Name1)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            if (value2 is null && value1 is < 0 or > Name5.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0174 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0174
            {
                internal static class Name6
                {
            // BEGIN_CITED
            public const int Name1 = 32;   // <- MUST-FIRE here
            public const int Name2 = 128;
            public const int Name3 = 4096;
            // END_CITED
                }
                internal sealed class Obj { public int Name4, Name5; }
                internal static class Holder
                {
                    private const int Name1 = Name6.Name1;
                    private const int Name3 = Name6.Name3;
            // BEGIN_CITED
            internal const int Name2 = 4096;
            // END_CITED
                    public static void Check(Obj value1, long value2, int value3, int? value4, List<int> value5)
                    {
                        if (
            // BEGIN_CITED
                    value1.Name4 is < 1 or > 1048576 || value1.Name5 is < 1 ||
            // END_CITED
                            false) { }
            // BEGIN_CITED
            if (value2 is < 0 or > 9007199254740992 || value3 is < 1 or > Name1 || (value4 ?? Name2) is < 1 or > Name3 || value5.Count > (value4 ?? Name2))   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            Span<double> value6 = stackalloc double[Name6.Name1];   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        _ = value6.Length;
                    }
                }
            }
            """";

        private const string Source0175 =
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
            namespace CanonicalCase_0175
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
            internal const int Name1 = 32 * 32;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value1 = value2 <= Name1 &&   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        false;
                        return null;
                    }
                }
            }
            """";

        private const string Source0176 =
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
            namespace CanonicalCase_0176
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
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    protected static GenItem Name2(params object?[] args) => new();
                    public static GenItem Name3;
                    public static int Name4;
                    public static int Name5;
                    public static int Name6;
                    public static GenItem value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            Name1 = Name2(value1.Name3.Name4);   // <- MUST-NOT-FIRE here
            Name5 = Name2(
                value1.Name3.Name6);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0177 =
            """"
            using System;
            namespace CanonicalCase_0177
            {
                internal static class IntOptExt
                {
                    extension(int? x)
                    {
                        public int Name2 => x.GetValueOrDefault();
                    }
                }
                internal sealed class A { public int? Name1; }
                internal sealed class B { public int? Name3; }
                internal static class Holder
                {
                    public static int Run(A value1, B? value3)
                    {
            // BEGIN_CITED
            var value2 = value3?.Name3 ??
                (value1.Name1 is > 0
                    ? Math.Min(value1.Name1.Name2, 64) : 64);   // <- MUST-FIRE here
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0178 =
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
            namespace CanonicalCase_0178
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
                    public int? Name2 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int? Name2;
                    public static GenItem? value1;
                    public static int value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value3 = (value1?.Name1 ?? Math.Min(32, value2),   // <- MUST-FIRE here
                          value1?.Name2 ?? 8);
            // END_CITED
                        return null;
                    }

                    // The archive that capacity sizes: a candidate that no kept one dominates is kept while there is room; when the archive is full it replaces the
                    // worst kept one, or is dropped, and nothing records which (the insertion of the real device archive, generically).
                    public int Keep(int[] archive, int[] candidates)
                    {
                        int capacity = value1?.Name1 ?? Math.Min(32, value2);
                        int count = 0;
                        foreach (int candidate in candidates)
                        {
                            if (count < capacity)
                            {
                                archive[count++] = candidate;
                                continue;
                            }

                            int worst = 0;
                            for (int i = 1; i < count; i++)
                            {
                                if (archive[worst] < archive[i])
                                {
                                    worst = i;
                                }
                            }

                            if (candidate < archive[worst])
                            {
                                archive[worst] = candidate;
                            }
                        }

                        return count;
                    }
                }
            }
            """";

        private const string Source0179 =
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
            namespace CanonicalCase_0179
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Math.Min(16, Math.Min(value2.Name1, value3));   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0180 =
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
            namespace CanonicalCase_0180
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
            // BEGIN_CITED
            internal const long Name1 = 1L << 33;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            return checked((int)Math.Clamp(Name1 / Math.Max(1, value1), 1L, int.MaxValue));   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0181 =
            """"
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0181
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 100;   // <- MUST-FIRE here
            // END_CITED
                    public static bool Run(List<int> value1, int[] value3)
                    {
            // BEGIN_CITED
            if (value1.Count > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            var value2 = value3.Length < Name1   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                            ;
                        return value2;
                    }
                }
            }
            """";

        private const string Source0182 =
            """"
            using System.IO;
            namespace CanonicalCase_0182
            {
                internal static class Name4
                {
            // BEGIN_CITED
            internal const int Name1 = 131072;   // <- MUST-FIRE here
            private const int Name2 = 8192;
            // END_CITED
                    public static void Check(int value1, int value2, int value3, int value4, object? Name3)
                    {
            // BEGIN_CITED
                if (value1 > 128 || ++value2 > Name2 ||
            // END_CITED
                            false) { }
            // BEGIN_CITED
                if (value1 > 128 || Name3 is null)
                    throw new InvalidDataException("…");
            // END_CITED
                        if (
            // BEGIN_CITED
            ++value3 > Name1 || Name3 is null)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            if (value1 > 8 || ++value4 > Name4.Name1)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0183 =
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
            namespace CanonicalCase_0183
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
                    public static int Name6;
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const long Name1 = 1L << 30;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const long Name2 = 64L * 1024 * 1024;
            internal const long Name3 = 4L * 1024 * 1024;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const long Name4 = 8L * 1024 * 1024;
            public const int Name5 = 2 * 1024 * 1024;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 < 0 || value1 > Name1 - Name6)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0184 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0184
            {
                internal sealed class Name1
                {
                    public Name1(int value1, double value2, double value3)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value1);
                        if (!double.IsFinite(value2) || value2 <= 0.0 || value2 >= 1.0)
                            throw new ArgumentOutOfRangeException(nameof(value2));
                        if (!double.IsFinite(value3) ||
                            value3 <= 0.0 ||
                            value3 > 0.5)
                        {
                            throw new ArgumentOutOfRangeException(nameof(value3));
                        }

                        Name2 = value1;
                        Name3 = value2;
                        Name4 = value3;
                    }
                    public int Name2 { get; }
                    public double Name3 { get; }
                    public double Name4 { get; }
                }
                internal sealed class Name5
                {
                    public Name1 Name6(
                        string value4,
                        int value5,
                        int value6,
                        double value7,
                        double value8,
                        long value9)
                    {
                        ArgumentException.ThrowIfNullOrWhiteSpace(value4);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value5);
                        ArgumentOutOfRangeException.ThrowIfLessThan(value6, 2);
                        return new Name1(
                            value5,
                            value7,
                            value8);
                    }
                }
                internal sealed record Name7(Name1 Name8);
                internal sealed record Name9(int Name10, double Name11, double Name12, int Name13);
                internal sealed class Name14
                {
                    public Name14(global::System.Collections.Generic.IReadOnlyList<int> value10, int value11, double value12, double value13)
                    {
                        var value14 = Name15(value10, value11, value12, value13);
                        Name16 = value14.Name12;
                        Name17 = value14.Name11;
                        Name18 = value14.Name10;
                    }
                    public double Name16 { get; }
                    public double Name17 { get; }
                    public int Name18 { get; }
                    private static Name9 Name15(global::System.Collections.Generic.IReadOnlyList<int> value15, int value16, double value17, double value18)
                    {
                        ArgumentNullException.ThrowIfNull(value15);
                        var value19 = checked(value15.Max() + 1);
                        return Name19(value16, value19, value17, value18);
                    }
                    private static Name9 Name19(int value1, int value2, double value4, double value3)
                    {
                        // BEGIN_CITED
                        if (value1 <= 0 || value1 > value2)
                            throw new ArgumentOutOfRangeException(nameof(value1));
                        // END_CITED
                        if (!double.IsFinite(value4) || value4 <= 0.0 || value4 >= 1.0)
                            throw new ArgumentOutOfRangeException(nameof(value4));
                        // BEGIN_CITED

                        if (!double.IsFinite(value3) || value3 <= 0.0 || value3 > 0.5)   // <- MUST-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(value3));
                        // END_CITED
                        return new Name9(value1, value4, value3, value2);
                    }
                }
                internal static class Name20
                {
                    internal static Name14 Name21(Name5 value20, global::System.Collections.Generic.IReadOnlyList<int> value21, int value22, int value23, long value24)
                    {
                        var value25 = value20.Name6(
                            "…1",
                            value22,
                            value23,
                            0.95,
                            0.25,
                            unchecked(value24));
                        return Name22(new Name7(value25), value21);
                    }
                    private static Name14 Name22(Name7 value26, global::System.Collections.Generic.IReadOnlyList<int> value27) =>
                        Name23(
                            value27,
                            0,
                            0,
                            0,
                            1,
                            value26.Name8.Name3,
                            value26.Name8.Name4);
                    private static Name14 Name23(
                        global::System.Collections.Generic.IReadOnlyList<int> value28,
                        int value29,
                        int value30,
                        int value31,
                        int value32,
                        double value33,
                        double value34) =>
                        new Name14(
                            value28,
                            value32,
                            value33,
                            value34);
                }
            }
            """";

        private const string Source0185 =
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
            namespace CanonicalCase_0185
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int Name2;
                    public static int Name3;
                    public static GenItem value;
                    public static int value1;
                    public static int[] value2;
                    public static GenItem value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value1);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value2 = value3.Name1
                    .Where(value => value.Name2 == value4)
                    .Select(value => value.Name3)
                    .Distinct()
                    .ToArray();
                if (value1 > value2.Length)   // <- MUST-NOT-FIRE here
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value1),
                        "…");
                }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0186 =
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
            namespace CanonicalCase_0186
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
                    public static int[] value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (Name1(value1.Length, value2) < 2)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0187 =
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
            namespace CanonicalCase_0187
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
            public sealed class Name1   // <- MUST-NOT-FIRE here
            {
                public const string Name2 = "…1";
                public const string Name3 =
                    "…2";
                public const string Name4 =
                    "…3";
            }
            // END_CITED
                }
            }
            """";

        private const string Source0188 =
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
            namespace CanonicalCase_0188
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
                    private static long Admit(long maximumCanonicalBytes = Name1) => maximumCanonicalBytes;
            // BEGIN_CITED
            private const long Name1 = 256L * 1024 * 1024;   // <- MUST-FIRE here
            private const int Name2 = 128;
            // END_CITED
                }
            }
            """";

        private const string Source0189 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0189
            {
                internal sealed class Name5 { }
                internal static class Holder
                {
                    private static int Parallelism() => global::System.Math.Clamp(global::System.Environment.ProcessorCount / 2, 1, Name1);
                    private const int Name6 = 8;
            // BEGIN_CITED
            private const int Name1 = 6;   // <- MUST-FIRE here
            private const long Name2 = 256L * 1024 * 1024;
            // END_CITED
            // BEGIN_CITED
            internal const int Name3 = 2;
            internal const int Name4 = 3;
            // END_CITED
                    public static int Run(int value2)
                    {
            // BEGIN_CITED
            var value1 = new Dictionary<Name5, int>(Math.Min(
                value2 / Name6,
                1_000_000));
            // END_CITED
                        return value1.Count;
                    }
                }
            }
            """";

        private const string Source0190 =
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
            namespace CanonicalCase_0190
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
                    private static ulong ItemMetaOffset(ulong itemResultOffset, ulong items) => checked(itemResultOffset + items * (ulong)Name2);
                    private static string Describe() => Name2.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
            // BEGIN_CITED
            internal const long Name1 = 1_000_000_000L;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name2 = 208;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0191 =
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
            namespace CanonicalCase_0191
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
                    private static int BlockX() => Name1;
            // BEGIN_CITED
            internal const int Name1 = 128;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0192 =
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
            namespace CanonicalCase_0192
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static string? Name1;
                    public static int Name2;
                    public static int value1;
                    public static GenItem value2;
                    public static double value3;
                    public static List<GenItem> value4;
                    public static List<GenItem> value5;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 != 1 || value2.Name1?.Length > 1024 || value2.Name2 is { } value3 && !double.IsFinite(value3))   // <- MUST-FIRE here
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

                if (value4.Count is < 1 or > 32) throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value5.Count is < 1 or > 64) throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0193 =
            """"
            namespace CanonicalCase_0193
            {
                internal static class Name4 { public const int Name5 = 16; }
                internal static class Holder
                {
                    private static bool IntegrityValid(long trainingRows) => trainingRows is < 1 or > Name6;
                    private static bool FitRejected(int sourceCount) => sourceCount is < 1 or > Name6;
            // BEGIN_CITED
            internal const long Name6 = 9007199254740992L;   // <- MUST-FIRE here
            // END_CITED
                    public static bool Check(int Name1, int Name2, int Name3)
                    {
            // BEGIN_CITED
            if (Name1 < 1 || Name2 < 1 || Name3 is < 1 or > Name4.Name5)
                return false;
            // END_CITED
                        return true;
                    }
                }
            }
            """";

        private const string Source0194 =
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
            namespace CanonicalCase_0194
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
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 == 0 || value1 < value2)   // <- MUST-NOT-FIRE here
            {
                throw new InvalidDataException("…");
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0195 =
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
            namespace CanonicalCase_0195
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
                    public List<GenItem> Name2 { get; set; } = new();
                    public GenItem Name3 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static List<GenItem> Name2;
                    public static int Name3;
                    public static GenItem value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public bool RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1.Name1 < value2.Name1)   // <- MUST-NOT-FIRE here
                return false;
            for (var value3 = 0; value3 < value2.Name2.Count; value3++)
            {
                if (value1.Name2[value3].Name3 <
                    value2.Name2[value3].Name3)
                    return false;
            }
            // END_CITED
                        return false;
                    }
                }
            }
            """";

        private const string Source0196 =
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
            namespace CanonicalCase_0196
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
                    public GenItem Name2 { get; set; } = null!;
                    public int Name3 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static List<GenItem> Name2;
                    public static int Name3;
                    public static int value1;
                    public static int value2;
                    public static GenItem value3;
                    public static GenItem value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 1_048_576;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 <= 0 || value2 is < 0 or > Name1 ||   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            value3.Name2.Any(value4 => value4.Name3 is <= 0 or > Name4.Name1))   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0197 =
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
            namespace CanonicalCase_0197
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
            // BEGIN_CITED
            private const long Name1 = 8_388_608;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if ((long)value1 * (value2 + (long)value3 + 1) > Name1)
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0198 =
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
            namespace CanonicalCase_0198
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
                    public List<GenItem> Name2 { get; set; } = new();
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static List<GenItem> Name2;
                    public static GenItem value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static bool HeaderInvalid(int inputCount) => inputCount is < 1 or > Name1;
                    private static void Validate(int inputCount) { if (inputCount is < 1 or > Name1) throw new InvalidDataException("…"); }
                    private static bool SearchInvalid(int inputCount) => inputCount is 0 or > Name1;
            // BEGIN_CITED
            public const int Name1 = 1_024;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        if (
            // BEGIN_CITED

                    value1.Name2.Count is < 1 or > Name3.Name1 ||
            // END_CITED
                        false) { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0199 =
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
            namespace CanonicalCase_0199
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
                    public int Name2 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name2;
                    public static int value1;
                    public static GenItem value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 65_536;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 is < 0 or > Name1 ||   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                value2.Name2 is < 0 or > Name3.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0200 =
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
            namespace CanonicalCase_0200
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
                    public static int Name2;
                    public static int? Name3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (Name1 is < -65536 or > 65536 || Name2 is < -65536 or > 65536 ||   // <- MUST-FIRE here
                (long)Name2 - Name1 + 1 > 65536)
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

            if ((Name3 is null or < -65536 or > 65536))
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-0151")]
        public Task CC0151Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0151",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0151);

        [Fact(DisplayName = "CC-0152")]
        public Task CC0152Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0152",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0152);

        [Fact(DisplayName = "CC-0153")]
        public Task CC0153Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0153",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0153);

        [Fact(DisplayName = "CC-0154")]
        public Task CC0154Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0154",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0154);

        [Fact(DisplayName = "CC-0155")]
        public Task CC0155Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0155",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0155);

        [Fact(DisplayName = "CC-0156")]
        public Task CC0156Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0156",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0156);

        [Fact(DisplayName = "CC-0157")]
        public Task CC0157Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0157",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0157);

        [Fact(DisplayName = "CC-0158")]
        public Task CC0158Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0158",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0158);

        [Fact(DisplayName = "CC-0159")]
        public Task CC0159Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0159",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0159);

        [Fact(DisplayName = "CC-0160")]
        public Task CC0160Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0160",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0160);

        [Fact(DisplayName = "CC-0161")]
        public Task CC0161Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0161",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0161);

        [Fact(DisplayName = "CC-0162")]
        public Task CC0162Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0162",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0162);

        [Fact(DisplayName = "CC-0163")]
        public Task CC0163Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0163",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0163);

        [Fact(DisplayName = "CC-0164")]
        public Task CC0164Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0164",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0164);

        [Fact(DisplayName = "CC-0165")]
        public Task CC0165Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0165",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0165);

        [Fact(DisplayName = "CC-0166")]
        public Task CC0166Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0166",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0166);

        [Fact(DisplayName = "CC-0167")]
        public Task CC0167Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0167",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0167);

        [Fact(DisplayName = "CC-0168")]
        public Task CC0168Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0168",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0168);

        [Fact(DisplayName = "CC-0169")]
        public Task CC0169Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0169",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0169);

        [Fact(DisplayName = "CC-0170")]
        public Task CC0170Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0170",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0170);

        [Fact(DisplayName = "CC-0171")]
        public Task CC0171Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0171",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0171);

        [Fact(DisplayName = "CC-0172")]
        public Task CC0172Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0172",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0172);

        [Fact(DisplayName = "CC-0173")]
        public Task CC0173Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0173",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0173);

        [Fact(DisplayName = "CC-0174")]
        public Task CC0174Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0174",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0174);

        [Fact(DisplayName = "CC-0175")]
        public Task CC0175Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0175",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0175);

        [Fact(DisplayName = "CC-0176")]
        public Task CC0176Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0176",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0176);

        [Fact(DisplayName = "CC-0177")]
        public Task CC0177Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0177",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0177);

        [Fact(DisplayName = "CC-0178")]
        public Task CC0178Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0178",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0178);

        [Fact(DisplayName = "CC-0179")]
        public Task CC0179Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0179",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0179);

        [Fact(DisplayName = "CC-0180")]
        public Task CC0180Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0180",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0180);

        [Fact(DisplayName = "CC-0181")]
        public Task CC0181Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0181",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0181);

        [Fact(DisplayName = "CC-0182")]
        public Task CC0182Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0182",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0182);

        [Fact(DisplayName = "CC-0183")]
        public Task CC0183Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0183",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0183);

        [Fact(DisplayName = "CC-0184")]
        public Task CC0184Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0184",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0184);

        [Fact(DisplayName = "CC-0185")]
        public Task CC0185Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0185",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0185);

        [Fact(DisplayName = "CC-0186")]
        public Task CC0186Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0186",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0186);

        [Fact(DisplayName = "CC-0187")]
        public Task CC0187Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0187",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0187);

        [Fact(DisplayName = "CC-0188")]
        public Task CC0188Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0188",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0188);

        [Fact(DisplayName = "CC-0189")]
        public Task CC0189Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0189",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0189);

        [Fact(DisplayName = "CC-0190")]
        public Task CC0190Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0190",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0190);

        [Fact(DisplayName = "CC-0191")]
        public Task CC0191Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0191",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0191);

        [Fact(DisplayName = "CC-0192")]
        public Task CC0192Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0192",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0192);

        [Fact(DisplayName = "CC-0193")]
        public Task CC0193Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0193",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0193);

        [Fact(DisplayName = "CC-0194")]
        public Task CC0194Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0194",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0194);

        [Fact(DisplayName = "CC-0195")]
        public Task CC0195Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0195",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0195);

        [Fact(DisplayName = "CC-0196")]
        public Task CC0196Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0196",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0196);

        [Fact(DisplayName = "CC-0197")]
        public Task CC0197Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0197",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0197);

        [Fact(DisplayName = "CC-0198")]
        public Task CC0198Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0198",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0198);

        [Fact(DisplayName = "CC-0199")]
        public Task CC0199Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0199",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0199);

        [Fact(DisplayName = "CC-0200")]
        public Task CC0200Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0200",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0200);
    }
}
