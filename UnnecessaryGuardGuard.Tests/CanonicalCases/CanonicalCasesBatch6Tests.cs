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
            namespace CanonicalCase_0251
            {
                internal static class Name4
                {
            // BEGIN_CITED
            internal static TimeSpan Name3 { get; } = TimeSpan.FromSeconds(120);
            // END_CITED
                }
                internal static class Holder
                {
                    private static void Name1(int a, TimeSpan b, string c, int d) { }
            // BEGIN_CITED
            internal static TimeSpan Name2 => Name4.Name3;   // <- MUST-FIRE here
            // END_CITED
                    public static void Run(int value1, int value2)
                    {
            // BEGIN_CITED
                Name1(value1, TimeSpan.FromSeconds(600),   // <- MUST-FIRE here
                    "…", value2);
            // END_CITED
            // BEGIN_CITED
                Name1(value1, Name2, "…", value2);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0252 =
            """"
            using System;
            namespace CanonicalCase_0252
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public sealed class Name7
                {
                    public int Name1, Name2, Name3, Name4, Name5, Name6;
                    public static Name7 CreateFromTest() => new Name7(OpaqueStub.Value<int>());
                    public Name7(int value1)
                    {
            // BEGIN_CITED
            if (value1 < 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value1),
                    "…");
            }
            Name1 = value1;
            Name2 = value1 == 4
                ? 1
                : Math.Max(2, value1 / 3);   // <- MUST-FIRE here
            Name3 = value1 == 4
                ? 1
                : value1 - Name2;
            Name4 = 1;
            Name5 = 1;
            // END_CITED
                    }
                    public void Use()
                    {
            // BEGIN_CITED
                var value7 = new Name7(Math.Max(4, Environment.ProcessorCount));
            // END_CITED
            // BEGIN_CITED
            var value2 = Name6;
            // END_CITED
                        _ = value7;
                        _ = value2;
                    }
                }
            }
            """";

        private const string Source0253 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0253
            {
                internal enum Name9 { Name10, Name11, Name12 }
                internal sealed class Slot { public int Name2; }
                internal sealed class Src2 { public List<Slot> Name1 = new(); }
                internal sealed class KindRow { public string Name4 = ""; }
                internal sealed class Src4 { public List<KindRow> Name3 = new(); }
                internal sealed class Src7 { public List<int> Name5 = new(); }
                internal static class Holder
                {
                    private static int Name6(Slot a, int b, bool value9, bool value10) => 0;
                    private static int Name7(Slot a, int b) => 0;
                    private static int Name8(Slot a, int b, Name9 c) => 0;
                    public static int Run(Src2 value2, int value3, Src4 value4, Src7 value7, int mode)
                    {
            // BEGIN_CITED
            var value1 = value2.Name1[value3];
            if (value1.Name2 < 0 || value1.Name2 >= value4.Name3.Count)   // <- MUST-NOT-FIRE here
                throw new InvalidDataException("…1");
            var value5 = value4.Name3[value1.Name2].Name4;
            var value6 = value7.Name5[value3];
            var value8 = value5 switch
            {
                "…2" => Name6(value1, value6, value9: true, value10: false),
                "…3" => Name6(value1, value6, value9: false, value10: false),
                "…4" => Name6(value1, value6, value9: false, value10: true),
                "…5" => Name7(value1, value6),
                "…6" => Name8(value1, value6, Name9.Name10),
                "…7" => Name8(value1, value6, Name9.Name11),
                "…8" => Name8(value1, value6, Name9.Name12),
                _ => throw new NotSupportedException(
                    "…9")
            };
            // END_CITED
                        if (mode == 1)
                        {
            // BEGIN_CITED
                throw new NotSupportedException("…10");
            // END_CITED
                        }
                        if (mode == 2)
                        {
            // BEGIN_CITED
                throw new NotSupportedException("…11");
            // END_CITED
                        }
                        return value8;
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public bool RunPart0(ulong swU, int swI, string swS)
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
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public bool RunPart1(ulong swU, int swI, string swS)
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem Name1;
                    public static int Name2;
                    public static int Name3;
                    public static int Name5;
                    public static GenItem value1;
                    public static int value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1.Name1.Name2 &&   // <- MUST-NOT-FIRE here
                value1.Name1.Name3 != 0)
                throw new NotSupportedException(
                    "…");
            var value2 = Name4.Name5(value3);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0256 =
            """"
            using System;
            namespace CanonicalCase_0256
            {
                internal static class Holder
                {
            // BEGIN_CITED
            public const int Name1 = 16;   // <- MUST-FIRE here
            // END_CITED
                    public static ulong Run(ulong value2, ulong value3)
                    {
            // BEGIN_CITED
            var value1 = Math.Min(value2 + (ulong)Name1, value3);
            // END_CITED
                        return value1;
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
                    private static void CheckCacheLimits(int items, long bytes) { if (items >= Name2 || bytes > Name3) throw new InvalidOperationException(); }
            // BEGIN_CITED
            private const int Name1 = 256;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            private const int Name2 = 16;   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED

            private const long Name3 = 65536;   // <- MUST-NOT-FIRE here
            // END_CITED
                    internal static void Run(object? value1, int value2, int value3, int value4)
                    {
            // BEGIN_CITED
            if (value1 is null || value2 < value3 || value2 - value3 >= Name1)
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED
            if (value4 % Name1 == 0)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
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
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0258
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
                    public string Name3 { get; set; } = "";
                    public GenItem Name4 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static object? Name1;
                    public static string? Name2;
                    public static int[]? Name3;
                    public static object? Name4;
                    public static int value1;
                    public static GenItem? value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (++value1 > 1024 || value2 is null || value2.Name1 is not null || (value2.Name2 is not null ? 1 : 0) +   // <- MUST-NOT-FIRE here
                (value2.Name3 is not null ? 1 : 0) + (value2.Name4 is not null ? 1 : 0) != 1 ||
                value2.Name2?.Length > 1024 || value2.Name3 is not null &&
                (string.IsNullOrWhiteSpace(value2.Name3) || value2.Name3.Length > 128))
                throw new InvalidDataException("…");
            // END_CITED
                        return null;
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
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0259
            {
                internal static class Ext
                {
                    extension(Math)
                    {
                        public static double Name2(double x) => Math.Ceiling(x);
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 20;   // <- MUST-NOT-FIRE here
            // END_CITED
                    internal static void Run(List<int> value2, List<List<int>> value3)
                    {
            // BEGIN_CITED
            var value1 = Math.Max(1, (int)Math.Ceiling(value2.Count / (double)Name1));   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            if (value3.Count == 0 || value3[^1].Count >= value1 && value3.Count < Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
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
                    private static void CheckCycleMask(ulong c) { if (c > Name4) throw new InvalidOperationException(); }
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
                        ulong extra =
            // BEGIN_CITED
            (ulong)(byte)value3 << Name1 |
            // END_CITED
                            0UL;
            // BEGIN_CITED
            var value5 = (int)((value1 >> Name1) & byte.MaxValue);
            // END_CITED
                        return value1 + extra + (ulong)value5;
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static void CheckViewBytes(long written, int len) { if (len > Name1 - written) throw new InvalidDataException(); }
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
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

                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private const long Name1 = 4L * 1024 * 1024;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0262 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0262
            {
                internal sealed class Row { public double Name3; public int Name6; public string Name5 = ""; }
                internal static class LinqExt0262
                {
                    extension(IEnumerable<Row> src)
                    {
                        public IOrderedEnumerable<Row> Name2(Func<Row, double> key) => src.OrderBy(key);
                    }
                    extension(IOrderedEnumerable<Row> src)
                    {
                        public IOrderedEnumerable<Row> Name4(Func<Row, string> key, IComparer<string> cmp) => src.ThenBy(key, cmp);
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const double Name1 = 10_000;   // <- MUST-FIRE here
            // END_CITED
                    public static void Top(List<Row> value5, List<Row> value3)
                    {
            // BEGIN_CITED
            foreach (var value8 in value5.Where(value1 => double.IsFinite(value1.Name3) && value1.Name6 > 0)
                         .Name2(value1 => value1.Name3).Name4(value1 => value1.Name5, StringComparer.Ordinal).Take(5))   // <- MUST-FIRE here
            {
            }
            // END_CITED
            // BEGIN_CITED
                var value2 = value3.Take(25).ToArray();   // <- MUST-FIRE here
            // END_CITED
                    }
                    public static string Format(double value4, int value5)
                    {
            // BEGIN_CITED
            var value9 = value4 <= 0 ? "…" : value5 == 0 && value4 >= Name1 ? "…" : "…";
            // END_CITED
                        return value9;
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
                    protected static readonly List<int> _loopSink = new();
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
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            return value1 <= 1_000_000 ? Name1.Name2(Name3.Name4(value2[0].Name5(), value1), value2[0].Name6.Name7, true) : Name1.Name8(Name9.Name2(value2[0].Name6.Name7), "…");   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            return value1 <= 1_000_000 ? Name1.Name2(Name3.Name10(value2[0].Name5(), value2[1].Name5(), value1), value2[0].Name6.Name7, true) : Name1.Name8(Name9.Name2(value2[0].Name6.Name7), "…");
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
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
            namespace CanonicalCase_0264
            {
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

                    public static double Eval(double value7, double value8, double value9, double value10, double value11, double value12, double value13, double value14, double value15)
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
                if (Math.Abs(value11) < value3)
                    value11 = value3;
                value12 = 1d + value6 / value12;
                if (Math.Abs(value12) < value3)
                    value12 = value3;
                value11 = 1d / value11;
                value13 *= value11 * value12;
                value6 = -(value10 + value4) * (value14 + value4) * value8 /
                              ((value10 + value5) * (value15 + value5));
                value11 = 1d + value6 * value11;
            }
            // END_CITED
            // BEGIN_CITED
            {
                const int value16 = 256;
                const double value17 = 3e-14;
                const double value18 = 1e-300;
            }
            // END_CITED
                        return value13;
                    }
                }
            }
            """";

        private const string Source0265 =
            """"
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_0265
            {
                public enum Name5 { None = 0, Name10 = 1 }
            // BEGIN_CITED
            [StructLayout(LayoutKind.Sequential)]
            public readonly record struct Name4(
                Name5 Name6,
                Name5 Name7,
                Name5 Name8,
                Name5 Name14)
            {
                public static Name4 Name9 => new(Name5.Name10, default, default, default);
                public static Name4 Name11 => new(default, Name5.Name10, default, default);
                public static Name4 Name12 => new(default, default, Name5.Name10, default);
                public static Name4 Name13 => new(default, default, default, Name5.Name10);
            }
            // END_CITED
                internal static class Holder
                {
                    public static void Check(long value1, long value2)
                    {
            // BEGIN_CITED
                    if (value1 is < int.MinValue or > int.MaxValue ||
                        value2 is < 1 or > int.MaxValue)   // <- MUST-NOT-FIRE here
                        throw new OverflowException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0266 =
            """"
            using System;
            namespace CanonicalCase_0266
            {
                internal enum Kind4 { Name5, Name7, Name9, Name10, Name11, Name12, Name13, Name14, Name15, Name16, Name17, Name18 }
                internal static class Name4
                {
                    public const Kind4 Name5 = Kind4.Name5, Name7 = Kind4.Name7, Name9 = Kind4.Name9, Name10 = Kind4.Name10,
                        Name11 = Kind4.Name11, Name12 = Kind4.Name12, Name13 = Kind4.Name13, Name14 = Kind4.Name14,
                        Name15 = Kind4.Name15, Name16 = Kind4.Name16, Name17 = Kind4.Name17, Name18 = Kind4.Name18;
                }
                internal sealed class Name1
                {
                    public Name1(string s, Kind4 k, params int[] rest) { }
                }
                internal static class Name19 { public enum Name20 { Name21, Other } }
                internal static class Name24 { public const int Name8 = 1; }
                internal static class Name25 { public const int Name8 = 1; }
                internal sealed class Sub22 { public int Name23; }
                internal sealed class Obj2 { public Sub22 Name22 = new(); }
                internal static class Holder
                {
                    private const int Name6 = 1, Name8 = 2;
                    private static Name1[] Name3() => [];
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
            ];
            // END_CITED
                    public static void Check(Name19.Name20 value8, Obj2 value2, object value3, int[] value4, int value5, int value6, int value7)
                    {
            // BEGIN_CITED
            switch (value8)
            {
                case Name19.Name20.Name21:
                    if (value2.Name22.Name23 != Name24.Name8)
                        throw new ArgumentException(
                            "…" +
                            "…",
                            nameof(value3));
                    value4[value5] = Name25.Name8;
                    break;
            }
            // END_CITED
            // BEGIN_CITED
            if (value6 == 0 || value7 > 3)   // <- MUST-NOT-FIRE here
                throw new ArgumentException("…", nameof(value3));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0267 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0267
            {
                internal sealed class Arr
                {
                    public int Count;
                }
                internal sealed class Sub9 { public int Name10; }
                internal sealed class Arg0
                {
                    public Arr Name2() => new();
                    public Sub9 Name9 = new();
                }
                internal sealed class Val { }
                internal static class Name5
                {
                    public const int Boolean = 1;
                    public static int Name6(int x) => x;
                }
                internal static class Name7
                {
                    public static double[] Name8(Arr a) => [];
                }
                internal static class Name3
                {
                    public static Val Boolean(bool b) => new();
                    public static Val Name4(int kind, string msg) => new();
                    public static Val Name6(double[] a, int b = 0, bool c = false) => new();
                }
                internal unsafe struct Node { public int value7, value9; }
                internal static unsafe class Holder
                {
                    private static bool Name1(int n) => n > 0;
                    private static void Name20(Func<Arg0[], Val> fn, Val[] ins, Val outV, int value4) { }
                    public static void Register(Func<Arr, bool> value2, bool value3, Func<int, bool> value5, Node* value6, Node* value8)
                    {
            // BEGIN_CITED
            Name20(value1 => Name1(value1[0].Name2().Count) && value1[0].Name2().Count <= 1 << 12 ? Name3.Boolean(value2(value1[0].Name2())) : Name3.Name4(Name5.Boolean, "…"), [Name3.Name6([0d, 0.4d, 0.6d, 1d])], Name3.Boolean(value3), value4: 2);   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            Name20(value1 => Name1(value1[0].Name2().Count) && value1[0].Name2().Count <= 1 << 20 ? Name3.Name6(Name7.Name8(value1[0].Name2()), value1[0].Name9.Name10, true) : Name3.Name4(Name5.Name6(value1[0].Name9.Name10), "…"), [Name3.Name6([0d, 1d, 2d, 4d])], Name3.Name6([1.5d, 2.5d]), value4: 4);
            // END_CITED
            // BEGIN_CITED
            if (!value5(value6->value7) || value6->value7 > (1 << 20))
            {
                value8->value9 = 0;
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0268 =
            """"
            using System;
            namespace CanonicalCase_0268
            {
                internal sealed class Name1 { }
                internal sealed class Name16 { public Name16(int n) { } }
                internal sealed class Name19 { public Name19(int r, int c, double[] d) { } }
                internal sealed class Shape14 { public int Name15(Name16 x) => 0; }
                internal sealed class Mid13 { public Shape14 Name14 = new(); }
                internal sealed class Mat { public int Name7, Name8; }
                internal sealed class Arg0 { public Mat Name6() => new(); public Mid13 Name13 = new(); }
                internal sealed class Val { }
                internal static class Name11 { public static double[] Name12(Mat m) => []; }
                internal static class Name20 { public const int Boolean = 1; }
                internal static class Name9
                {
                    public static Val Name10(double[] a, int b = 0, bool c = false) => new();
                    public static Val Name18(Name19 m) => new();
                    public static Val Boolean(bool b) => new();
                    public static Val Name17(int k, string m) => new();
                }
                internal static class Name3
                {
                    public static Name1 Name4(string n, int a, int k, Func<Arg0[], Val> fn, Val[] ins, Val outV, int value2) => new();
                    public static Val Name17(int k, Arg0[] v, string m) => new();
                }
                internal unsafe struct Node3 { public int value4, value5, value10; }
                internal static unsafe class Holder
                {
                    private const int Name5 = 1;
                    private static void Name21(Func<Arg0[], Val> fn, Val[] ins, Val outV, int value2) { }
            // BEGIN_CITED
            private static Name1 Name2() => Name3.Name4("…", 1, Name5, value1 => value1[0].Name6().Name7 <= value1[0].Name6().Name8 && value1[0].Name6().Name8 <= 20 ? Name9.Name10(Name11.Name12(value1[0].Name6()), value1[0].Name13.Name14.Name15(new Name16(value1[0].Name6().Name7)), true) : Name3.Name17(Name5, value1, "…"), [Name9.Name18(new Name19(2, 3, [1d, 0d, 1d, 0d, 1d, 1d]))], Name9.Name10([1d, 1d, -1d]), value2: 4);   // <- MUST-FIRE here
            // END_CITED
                    public static void Check(Node3* value3, byte* value6, Func<Mat, bool> value7, Val value8, bool value9)
                    {
            // BEGIN_CITED
                if (value3->value4 > value3->value5 || value3->value5 > 20 || value6 == null)
                {
                    value3->value10 = 0;
                }
            // END_CITED
            // BEGIN_CITED
            Name21(value1 => value1[0].Name6().Name7 <= 8 && value1[0].Name6().Name8 <= 8 ? Name9.Boolean(value7(value1[0].Name6())) : Name9.Name17(Name20.Boolean, "…"), [value8], Name9.Boolean(value9), value2: 2);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0269 =
            """"
            using System;
            namespace CanonicalCase_0269
            {
                internal sealed class Val { }
                internal static class Name4 { public static int Name5(int x) => x; }
                internal static class Name7 { public static int Name3() => 0; }
                internal static class Name2
                {
                    public static Val Name3(int x) => new();
                    public static Val Name6(int k, string m) => new();
                }
                internal unsafe struct Node6 { public int value7; }
                internal static unsafe class Holder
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

                    private static void Name8(bool ok, int v, string m) { }
                    public static Val Eval(double value1, int value2)
                    {
            // BEGIN_CITED
            return value1 == Math.Truncate(value1) && value2 > 0 && value2 <= 4096 ? Name2.Name3(Name4.Name5(value2)) : Name2.Name6(Name7.Name3(), "…");   // <- MUST-FIRE here
            // END_CITED
                    }
                    public static void Check(int value3, int value4, bool value5, int value2, Node6* value6)
                    {
            // BEGIN_CITED
            Name8(value3 > 0 && value3 <= 4096, value4, "…");
            // END_CITED
            // BEGIN_CITED
                if (!value5 || value2 <= 0 || value2 > 4096) value6->value7 = 0;
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0270 =
            """"
            namespace CanonicalCase_0270
            {
                internal unsafe delegate bool ParseFn(int a, int* b);
                internal unsafe struct Node2 { public int value3; }
                internal unsafe struct Node6 { public int value7; }
                internal static unsafe class Holder
                {
                    public static void Check(ParseFn value1, Node2* value2, int value4, byte* value5, Node6* value6, int value8, int value9)
                    {
            // BEGIN_CITED
                if (!value1(value2->value3, &value4) || value4 > 10000)   // <- MUST-FIRE here
                {
                    value6->value7 = 0;
                }
            // END_CITED
            // BEGIN_CITED
                if (value8 != value9 ||
                    value4 > 10000)
                {
                    value6->value7 = 0;
                }
            // END_CITED
            // BEGIN_CITED
            if (value4 <= 0 || value4 > 10000 || value5 == null)
            {
                value6->value7 = 0;
            }
            // END_CITED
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int[] value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 =
                Name2.Name1 * 6;   // <- MUST-NOT-FIRE here
            public const int Name3 = Name1 * 3 + 3;
            public const int Name4 = 16 * 1024;
            public const int Name5 = 256;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1.Length > Name1)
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

                            if (value2 > Name4)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1.Length > Name3)   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            if (value1.Length > Name3)   // Overwatch ruling (21 Dec, e83504740): reported at declaration only
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0272 =
            """"
            using System.Runtime.InteropServices;
            namespace CanonicalCase_0272
            {
                internal static class Native
                {
                    [DllImport("native")]
                    internal static extern int GetDevice(out int device, int ordinal);
                    [DllImport("native")]
                    internal static extern int GetAttribute(out int value, int attribute, int device);
                }
                internal static class Holder
                {
                    private static void Name1(int result, string msg) { }
                    public static void RunA()
                    {
            // BEGIN_CITED
                    Name1(Native.GetDevice(out var value2, 0), "…");   // <- MUST-FIRE here
            // END_CITED
                    }
                    public static void RunB(int value3)
                    {
            // BEGIN_CITED
                    Name1(Native.GetAttribute(out var value4, 75, value3), "…");   // <- MUST-FIRE here
            // END_CITED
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
                    private static readonly List<int> _sink = new();
                    internal static void M0(int value2)
                    {
            // BEGIN_CITED
            for (var value1 = 0; value1 < 64 * value2 * value2; value1++)   // <- MUST-FIRE here
            // END_CITED
                        { _sink.Add(value1); }
                    }
                    internal static void M1(int value2)
                    {
            // BEGIN_CITED

            for (int value1 = 0; value1 < 64 * value2 * value2; value1++)   // <- MUST-FIRE here
            // END_CITED
                        { _sink.Add(value1); }
                    }
                    internal static void M2()
                    {
            // BEGIN_CITED

            for (var value3 = 1; value3 <= 48; value3++)   // <- MUST-FIRE here
            // END_CITED
                        { _sink.Add(value3); }
                    }
                }
            }
            """";

        private const string Source0274 =
            """"
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0274
            {
                internal sealed class Obj1 { public List<int> Name3 = new(); }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 12;   // <- MUST-FIRE here
            internal const int Name2 = 0;
            // END_CITED
            // BEGIN_CITED
            internal const int Count = 337;   // <- MUST-NOT-FIRE here
            // END_CITED
                    public static void Check(Obj1 value1, int value2, int value3, List<string> value4, List<int> value6)
                    {
            // BEGIN_CITED
                if (value1.Name3.Count != 337)   // <- MUST-NOT-FIRE here
                    throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
            foreach (var value5 in value6)
            {
                if (value2 < Name1 || (value2 == Name1 && value3 < Name2))
                {
                    value4.Add("…");
                    continue;
                }
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0275 =
            """"
            namespace CanonicalCase_0275
            {
                internal enum Name7 { Name8, Other }
                internal sealed class Found5 { public Name7 Name6; public int Name9; }
                internal sealed class Sub10 { public int Name9; }
                internal sealed class Ctx6 { public Sub10 Name10 = new(); }
                internal sealed class Elem2 { public int Name3, Name12; }
                internal sealed class Mid1 { public Elem2[] Name2 = []; }
                internal sealed class Outer2 { public Mid1 Name1 = new(); }
                internal static class Name4
                {
                    public static bool Name5(int a, int b, out Found5 res) { res = new(); return true; }
                }
                internal static class Name11
                {
                    public static bool Name5(int a, int b, int c, out int res) { res = 0; return true; }
                }
                internal static class Holder
                {
                    public static bool Run(bool stop, Outer2 value2, int value3, int value4, Ctx6 value6, int value7, int value8)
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
                return false;   // <- MUST-NOT-FIRE here
            }
            // END_CITED
                        return true;
                    }
                }
            }
            """";

        private const string Source0276 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0276
            {
                internal enum Name2 { Name3, Other }
                internal enum Name13 { Name14, Other }
                internal enum Name9 { Name10, Name14, Other }
                internal enum Name12 { Name13 }
                internal class Name5 { public List<Name9> Name8 = new(); }
                internal sealed class Name21 : Name5
                {
                    public Name2 Name1;
                    public Name13 Name12;
                    public List<int> Name16 = new();
                }
                internal sealed class Name22 { public bool Name15; public int Name17; }
                internal sealed class Name7
                {
                    public static Name7 Name11(double[] a, Name12 b) => new();
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name6 = 512;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            private static bool Name20(Name21 value1, Name22 value9)
            {
                if (value1.Name1 == Name2.Name3 || !Name4(value1) ||   // <- MUST-NOT-FIRE here
                    value1.Name12 != Name13.Name14 || value9.Name15 ||
                    value1.Name16.Count != value9.Name17)
                {
                    return false;
                }
                return true;
            }
            // END_CITED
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
                    }
                }
                return true;
            }
            // END_CITED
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
                value1.Name6 == 2 &&   // <- MUST-FIRE here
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
            using System.Collections.Generic;
            namespace CanonicalCase_0278
            {
                internal static class DictExt0278
                {
                    extension<TKey, TVal>(Dictionary<TKey, TVal> d) where TKey : notnull
                    {
                        public void Name3(TKey k, TVal v) => d[k] = v;
                    }
                }
                internal sealed class Name2 { public string Name4 = ""; }
                internal sealed class CatalogEntry { public string Name4 = ""; public string Name7 = ""; }
                internal static class Name5 { public static readonly List<CatalogEntry> Name6 = []; }
                internal static class Name8 { public static string? Name9(CatalogEntry a, Name2 b, object c) => "ok"; }
                internal sealed class Name1
                {
                    public const string Name11 = "included";
                    public const string ExcludedKind = "excluded";
                    private readonly List<(string Kind, string Id, string Reason, string Key)> _records;
                    public Name1(List<(string Kind, string Id, string Reason, string Key)> records) => _records = records;
                    public void Name10(string kind, string id, string reason, string key) => _records.Add((kind, id, reason, key));
                }
                internal static class Holder
                {
                    internal static (List<string> Included, List<(string Key, string Reason)> Excluded) Resolve(
                        List<(string Kind, string Id, string Reason, string Key)> value2,
                        IEnumerable<Name2> value6,
                        HashSet<string> value8,
                        object value10)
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
                    continue;   // <- MUST-NOT-FIRE here
                var value9 = value4.TryGetValue(value7.Name4, out var value5)
                    ? Name8.Name9(value7, value5, value10)
                    : "…";
                if (value9 is null)
                    continue;
                value1.Name10(Name1.Name11, value7.Name4, value9, value7.Name7);
                value3.Add(value7.Name7);
            }
            // END_CITED
                        var excluded = RecordExcluded(value8);
                        return (value3, excluded);
                    }

                    private static List<(string Key, string Reason)> RecordExcluded(HashSet<string> value8)
                    {
                        var excluded = new List<(string Key, string Reason)>();
                        foreach (var value7 in Name5.Name6)
                        {
                            if (!value8.Contains(value7.Name7))
                            {
                                excluded.Add((value7.Name7, Name1.ExcludedKind));
                            }
                        }
                        return excluded;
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
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0279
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
                internal static class Name7
                {
                    public const int Name8 = 2;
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
                    public GenItem Name11 { get; set; } = null!;
                    public GenItem Name12 { get; set; } = null!;
                    public GenItem Name13(params object?[] args) => this;
                    public GenItem Name2 { get; set; } = null!;
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name5 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name8 { get; set; } = null!;
                    public List<GenItem> Name9 { get; set; } = new();
                }
                internal class Name15 : GenItem { public Name15(params object?[] args) : base(args) { }  }
                internal class Name23 : GenItem { public Name23(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static int Name11;
                    public static int Name12;
                    public static int Name13;
                    public static int Name2;
                    protected static GenItem Name20(params object?[] args) => new();
                    public static int Name4;
                    public static int Name5;
                    public static int Name6;
                    public static int Name8;
                    public static List<GenItem> Name9;
                    public static GenItem value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name10 = 3;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private static bool Name20(Name15 value1, Name23 value2)
            {
                if (value1.Name1 || value1.Name2 != Name3.Name4 || value2.Name5 ||
                    value2.Name6 == Name7.Name8 || value1.Name9.Count > Name10 ||   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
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
            // END_CITED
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
                    public GenItem Name5(params object?[] args) => this;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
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
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 8;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value1 = 0;
            var value2 = Math.Max(1, value3 / Name1);   // <- MUST-FIRE here
            for (System.Numerics.BigInteger value4 = 0; value4 < value5 && value6.Count - value7 < value3 && value8 < value3 * 256; value4++, value8++)
            {
                var value9 = value10.Name5(value4, value11);
                var value12 = Name6(value9) < 2;
                if (value12 && value1 >= value2)
                    continue;
                if (Name7(value9, value13) && value12)
                    value1++;
            }
            // END_CITED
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name2;
                    public static int Name3;
                    protected static GenItem Name4(params object?[] args) => new();
                    protected static GenItem Name6(params object?[] args) => new();
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal readonly record struct Name1(string? Name2, string? Name3);
            internal static string? Name4(Name5 value1) => Name6(value1).Name2;   // <- MUST-NOT-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0282 =
            """"
            using System;
            namespace CanonicalCase_0282
            {
                internal sealed class Name8 { }
                internal static class Holder
                {
            // BEGIN_CITED
            private static string? Name9(string? value1, Name8 value2)
            {
                return value1 ?? Name1(value2);   // <- MUST-NOT-FIRE here
            }
            private static readonly int[] Name2 = [17, 33];
            private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string?> Name7 = new(StringComparer.Ordinal);
            internal static string? Name1(Name8 value2)
            {
                ArgumentNullException.ThrowIfNull(value2);
                return value2.ToString();
            }
            // END_CITED
                }
            }
            """";

        private const string Source0283 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0283
            {
                internal enum Name6 { Name7, Other }
                internal enum Name9 { Name10, Name11, Name12, Other }
                internal sealed class Name2
                {
                    public int Name5;
                    public static implicit operator Name9(Name2 x) => Name9.Name10;
                }
                internal static class Name3 { public static Name6 Name4(int x) => Name6.Name7; }
                internal class Name13 { }
                internal sealed class Name21 : Name13 { public Name21(string a, object? b) { } }
                internal sealed class Name15 { }
                internal struct Sub19 { public int Name20; }
                internal struct Cand { public Sub19 Name19; }
                internal static class Holder
                {
                    private static readonly int[] Name17 = [1, 2];
                    private static Cand[] Name18(Name2 a, int b) => [];
                    private static Name13 Name22(Name2 a, List<(int Length, Name15[] Name16)> b) => new();
            // BEGIN_CITED
            private static bool Name1(Name2 value1) =>
                Name3.Name4(value1.Name5) == Name6.Name7;   // <- MUST-NOT-FIRE here
            private static bool Name8(Name9 value2) =>
                value2 is Name9.Name10 or Name9.Name11 or Name9.Name12;
            private static Name13 Name14(Name2 value1)
            {
                var value3 = new List<(int Length, Name15[] Name16)>();
                foreach (var value4 in Name17)
                {
                    var value5 = Name18(value1, value4);
                    var value6 = value5.FirstOrDefault(value => value.Name19.Name20 != 0 &&
                        (value.Name19.Name20 > value4 || value.Name19.Name20 < value4 && Name8(value1)));
                    if (value6.Name19.Name20 != 0)
                        return new Name21("…", null);
                }
                return value3.Count == 0 ? default : Name22(value1, value3);
            }
            // END_CITED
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
                    protected static readonly List<int> _loopSink = new();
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
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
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
                value3);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0285 =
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
            namespace CanonicalCase_0285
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
                    protected static GenItem Name1(params object?[] args) => new();
                    public static int Name2;
                    protected static GenItem Name3(params object?[] args) => new();
                    public static int value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Name1(value2.Name2 ? Name3(value3) : 0);   // <- MUST-NOT-FIRE here
            // END_CITED
                        return null;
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
            public static IReadOnlyList<string> Name1 { get; } = Array.AsReadOnly(   // <- MUST-NOT-FIRE here
            [
                "…1",
                "…2",
                "…3",
                "…4",
                "…5",
                "…6"
            ]);
            // END_CITED
                }
            }
            """";

        private const string Source0287 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0287
            {
                public sealed class Name1 { }
                public sealed class Name3
                {
            // BEGIN_CITED
            public IReadOnlyList<Name1> Name2 { get; private set; } = [];
            public Name3 Name4(IReadOnlyList<Name1> value1)
            {
                ArgumentNullException.ThrowIfNull(value1);   // <- MUST-NOT-FIRE here
                var value2 = (Name3)MemberwiseClone();
                value2.Name2 = Array.AsReadOnly(value1.ToArray());
                return value2;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0288 =
            """"
            using System;
            namespace CanonicalCase_0288
            {
                internal readonly record struct ScoreOutcome(float Sum, int NonFiniteCount, bool Refused);
                internal static class Holder
                {
                    internal static ScoreOutcome ScoreRow(ReadOnlySpan<float> value2, ref long refusedProjections)
                    {
                        int value4 = 0;
                        float value5 = 0f;
            // BEGIN_CITED
            for (var value1 = 0; value1 < value2.Length; value1++)
            {
                float value3 = value2[value1];
                if (!float.IsFinite(value3))
                {
                    value4++;   // <- MUST-NOT-FIRE here
                    continue;
                }
                value5 += value3;
            }
            // END_CITED
                        bool refused = value4 > 0;
                        if (refused)
                        {
                            refusedProjections++;
                            ReportProgress(refusedProjections);
                        }
                        return new ScoreOutcome(value5, value4, refused);
                    }

                    private static void ReportProgress(long refusedProjections) =>
                        Console.WriteLine($"progress: refused={refusedProjections}");
                }
            }
            """";

        private const string Source0289 =
            """"
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0289
            {
                internal sealed class Name1
                {
                    public string Name5 = "";
                    public List<double[]> Name6 = new();
                }
                internal sealed class Cfg { public Dictionary<string, List<double[]>>? Name4; }
                internal static class ListExt0289
                {
                    extension<T>(List<T> list)
                    {
                        public void Name7(IEnumerable<T> items) => list.AddRange(items);
                    }
                }
                internal static class Holder
                {
                    public static void Run(Dictionary<string, object?> value8, List<Name1> value3, Cfg value5)
                    {
            // BEGIN_CITED
            if (!value8.TryGetValue("…", out var value9) || value9 is null)
            {
                throw new InvalidDataException("…");
            }
            var value1 = new List<(Name1 Name2, double[] Name3)>();
            foreach (var value2 in value3)
            {
                var value4 = value5.Name4 is not null && value5.Name4.TryGetValue(value2.Name5, out var value6) ? value6 : value2.Name6;   // <- MUST-FIRE here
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
            var value1 = Name1.Name2.Name3.Name4(value2);   // <- MUST-NOT-FIRE here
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
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name1;
                    public static GenItem value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        var _init = new GenItem {
            // BEGIN_CITED
            Name1 = value1.Name1,   // <- MUST-NOT-FIRE here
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
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0292
            {
                internal static class Name2
                {
                    public static class Name3
                    {
                        public static class Name4
                        {
                            public static IReadOnlyList<string> Name5(IReadOnlyList<string>? x) => x ?? [];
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
                    ? value1 ?? []   // <- MUST-FIRE here
                    : Name2.Name3.Name4.Name5(value1);
                Name2.Name3.Name4.Name6(value3);
                return value3.ToHashSet(StringComparer.Ordinal);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0293 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0293
            {
                internal static class Name4 { public const int Name5 = 0; }
                internal sealed class Row { public string Name7 = ""; }
                internal sealed class Obj1 { public int Name1; public object? Name2; public int Name3; }
                internal sealed class Obj2 { public List<Row> Name6 = new(); }
                internal static class Holder
                {
                    public static void Check(Obj1 value1, Obj2? value2)
                    {
            // BEGIN_CITED
            if (value1.Name1 <= 0 || value1.Name2 is not null ||
                value1.Name3 <= Name4.Name5 ||
                value2?.Name6.Any(value3 => value3.Name7.StartsWith("…", StringComparison.Ordinal)) == true)
                return;
            throw new InvalidDataException("…");   // <- MUST-NOT-FIRE here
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
            Name1 = value1.Name2 != true   // <- MUST-FIRE here
            // END_CITED
                    };
                }
            }
            """";

        private const string Source0295 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0295
            {
                internal sealed class Sub3
                {
                    public string[] Name11 = [];
                    public string[] Name8(string? a, string? b) => [];
                }
                internal static class Name2
                {
                    public static readonly Sub3 Name3 = new();
                    public const string Name6 = "x";
                }
                internal static class Name4
                {
                    public static void Name5(string a, string b, string c, string d, bool e) { }
                }
                internal sealed class Opt4 { public string? Name9, Name10; }
                internal static class Holder
                {
                    private static void Name1(int a, Func<int, int[]> b, int c, Sub3 d) { }
                    public static void Run(int value1, int value3, Opt4 value4)
                    {
            // BEGIN_CITED
            Name1(value1, static value2 => [value2], value3, Name2.Name3);   // <- MUST-NOT-FIRE here
            // END_CITED
            // BEGIN_CITED
            Name4.Name5("…" + Name2.Name6 + "…",
                string.Join("…", Name2.Name3.Name8(value4.Name9, value4.Name10)),
                string.Join("…", Name2.Name3.Name11),
                "…",
                value4.Name9 is not null || value4.Name10 is not null);
            // END_CITED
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
                        best[group] = index;   // <- MUST-NOT-FIRE here
                }
                return best.Values.ToList();
            }
            // END_CITED
                }
            }
            """";

        private const string Source0297 =
            """"
            namespace CanonicalCase_0297
            {
                internal enum Name5 { Name6, Name7, Other }
                internal sealed class Item1 { public Name5 Name4; }
                internal sealed class Opt2 { public bool? Name2; }
                internal static class Holder
                {
                    private const int Name3 = 1, Name8 = 2;
                    private static bool Name1(Item1 x) => true;
                    public static int Choose(Item1 value1, Opt2 value2)
                    {
            // BEGIN_CITED
            if (Name1(value1) && value2.Name2 != true)   // <- MUST-NOT-FIRE here
                return Name3;
            if (value1.Name4 is not (Name5.Name6 or Name5.Name7))
                return Name8;
            // END_CITED
                        return 0;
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
            using System.Runtime.InteropServices;
            using System.Text;
            using System.Text.Json;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0298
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
                internal class Name5 : GenItem { public Name5(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static object? Name1;
                    protected static GenItem Name4(params object?[] args) => new();
                    public static int value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            private bool Name4(Name5 value3)
            {
                if (value2.Name1 is null)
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
                    string.Equals(value3.Name6, value1, StringComparison.Ordinal));
                if (value2 is null)   // <- MUST-NOT-FIRE here
                    return "…1";
                return value2.Name8 switch
                {
                    Name9.Name10 => "…2",
                    Name9.Name11 => "…3",
                    _ => "…4"
                };
            }
            // END_CITED
                }
            }
            """";

        private const string Source0300 =
            """"
            namespace CanonicalCase_0300
            {
                internal enum Name1 { Name9, Name12 }
                internal static class Name10 { public static Name1 Name11(string s) => Name1.Name9; }
                internal static class Name3
                {
                    public static class Name4
                    {
                        public static class Name5 { public const int Name6 = 32; }
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
                internal static Name1 Name2(string value1, int value2 = Name3.Name4.Name5.Name6) =>   // <- MUST-FIRE here
                    Name7(value1, int.MaxValue, 0, value2) is null
            #if Name8
                    ? Name1.Name9
            #else
                    ? Name10.Name11(value1)
            #endif
                    : Name1.Name12;
                internal static string? Name7(string value1, int value4, int value5, int value2 = Name3.Name4.Name5.Name6)
                {
                    return null;
                }
            // END_CITED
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
                CanonicalCaseHarness.Expectation.SilentClamp,
                Source0252);

        [Fact(DisplayName = "CC-0253")]
        public Task CC0253Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0253",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0255);

        [Fact(DisplayName = "CC-0256")]
        public Task CC0256Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0256",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0256);

        [Fact(DisplayName = "CC-0257")]
        public Task CC0257Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0257",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0257);

        [Fact(DisplayName = "CC-0258")]
        public Task CC0258Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0258",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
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
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0260",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0260);

        [Fact(DisplayName = "CC-0261")]
        public Task CC0261Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0261",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0261);

        [Fact(DisplayName = "CC-0262")]
        public Task CC0262Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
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
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0265);

        [Fact(DisplayName = "CC-0266")]
        public Task CC0266Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0266",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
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
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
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
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0274",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0274);

        [Fact(DisplayName = "CC-0275")]
        public Task CC0275Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0275",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0275);

        [Fact(DisplayName = "CC-0276")]
        public Task CC0276Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0276",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source0276);

        [Fact(DisplayName = "CC-0277")]
        public Task CC0277Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0277",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0277);

        [Fact(DisplayName = "CC-0278")]
        public Task CC0278Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0278",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0287);

        [Fact(DisplayName = "CC-0288")]
        public Task CC0288Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0288",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0288);

        [Fact(DisplayName = "CC-0289")]
        public Task CC0289Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0289",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrClamp,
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
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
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
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrClamp,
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
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0296);

        [Fact(DisplayName = "CC-0297")]
        public Task CC0297Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0297",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0299);

        [Fact(DisplayName = "CC-0300")]
        public Task CC0300Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0300",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0300);
    }
}
