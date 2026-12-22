using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch2Tests
    {
        private const string Source0051 =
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
            namespace CanonicalCase_0051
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
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED
            new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) },   // <- MUST-FIRE here
            // END_CITED
                        0);
                        return null;
                    }
                }
            }
            """";

        private const string Source0052 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0052
            {
                internal sealed class Item10 { public string Name11 = ""; public int Name6; public string Name14 = ""; }
                internal sealed class Field13 { public string Name = ""; }
                internal static class Name9 { public static readonly List<Item10> Name10 = []; }
                internal static class Name12 { public static readonly List<Field13> Name13 = []; }
            // BEGIN_CITED
            internal static class Name0
            {
                public const int Name1 = 1_048_576;   // <- MUST-FIRE here
                public const int Name2 = 65_536;
                public const int Name3 = 1_024;
                private const long Name4 = 8_388_608;
            // END_CITED
            // BEGIN_CITED
                public static void Name5(int value1, int value2, int value3)
                {
                    if (value1 <= 0 || value2 is < 0 or > Name1 ||
                        value3 is < 0 or > Name2 ||
                        (long)value1 * (value2 + (long)value3 + 1) > Name4)
                        throw new InvalidDataException("…");
                }
            }
            // END_CITED
                internal static class Caller0052
                {
                    public static void Check()
                    {
                        const int Name3 = Name0.Name3;
            // BEGIN_CITED
            if (Name9.Name10.Count is 0 or > Name3 ||
                Name9.Name10.Select(value => value.Name11)
                    .Distinct(StringComparer.Ordinal).Count() != Name9.Name10.Count ||
                Name9.Name10.Any(value => string.IsNullOrWhiteSpace(value.Name11) ||
                    value.Name6 is < 0 or > Name0.Name1 ||
                    !Name12.Name13.Any(field =>
                        string.Equals(field.Name, value.Name14, StringComparison.Ordinal))))
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0053 =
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
            namespace CanonicalCase_0053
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
                    public int? Name3 { get; set; }
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem? Name1;
                    public static int Name10;
                    public static int? Name2;
                    public static int? Name3;
                    public static int Name4;
                    public static int Name5;
                    public static int Name6;
                    public static int Name7;
                    public static int Name8;
                    public static int Name9;
                    public static GenItem value;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED
                            value.Name1?.Name2 ?? 0,
                            value.Name1?.Name3 ?? 0,
            // END_CITED
                        0);
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        void LocalParams(
            // BEGIN_CITED

            int? Name3,
            int? Name4,
            int? Name5,
            bool Name6 = false,
            int Name7 = 0,
            int Name8 = 0,
            int Name9 = 3,   // <- MUST-FIRE here
            ulong Name10 = 1UL,
            // END_CITED
                        int _tail = 0) { }
                        return null;
                    }
                }
            }
            """";

        private const string Source0054 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0054
            {
                public sealed class Name9 { }
                internal sealed class Cfg
                {
                    public int Name3, Name4, Name2;
                    public List<double> Name5 = new();
                }
                internal static class Name7 { public const long Name8 = 1024L; }
                public sealed class Holder
                {
                    private readonly int Name4 = 10;
                    private readonly List<double> Name5 = new();
                    private readonly List<double> Name6 = new();
                    internal void CheckCfg(Cfg Name1)
                    {
            // BEGIN_CITED
            if (Name1.Name3 is < 0 or > 65 || Name1.Name4 < 0 ||
                Name1.Name2 is < 1 or > 1_048_576 ||   // <- MUST-FIRE here
                Name1.Name5.Count > 256 ||
                Name1.Name5.Any(value => !double.IsFinite(value)))
                throw new InvalidDataException("…");
            // END_CITED
                    }
            // BEGIN_CITED
            public void Name3(int value1)
            {
                if (value1 is < 1 || value1 > Name4)
                    throw new ArgumentOutOfRangeException(nameof(value1));
                if (((long)Name5.Count + Name6.Count) * value1 * sizeof(double) >
                    Name7.Name8)
                    throw new InvalidDataException(
                        "…");
            }
            public IReadOnlyList<Name9> Name10(int value1)
            {
                Name3(value1);
            // END_CITED
                        return Array.Empty<Name9>();
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0055 =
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
            namespace CanonicalCase_0055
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
                    public GenItem Name13 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static object? Name10;
                    public static int Name11;
                    public static int Name12;
                    public static int Name13;
                    public static int Name14;
                    public static int Name15;
                    public static int Name16;
                    public static int Name17;
                    public static int Name18;
                    public static int? Name8;
                    public static bool? Name9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 4_096;   // <- MUST-FIRE here
            public const int Name2 = 65_536;
            public const int Name3 = 65_536;
            public const int Name4 = 16;
            public const int Name5 = 65_536;
            public const int Name6 = 4_096;
            public const int Name7 = 100_000_000;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (Name8 is <= 0 or > Name7 ||
                    (Name8 is not null || Name9 == true) && Name10 is null)
                    throw new InvalidDataException(
                        "…");
                if (Name11 is <= 0 or > Name1 ||
                    Name12 is <= 1 or > Name2 ||
                    Name13 == 0 || Name14 == 0 ||
                    Name15 is <= 0 or > Name3 ||
                    Name16 is < 2 or > Name4 ||
                    Name17 is <= 0 or > Name5 ||
                    Name18 is <= 1 or > Name6)
                    throw new InvalidDataException("…");
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0056 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0056
            {
                internal sealed class Name10
                {
                    public const string Name17 = "…", Name19 = "…";
                    public double? Name2 { get; set; }
                    public Name10(string a, double b, string c, double[] d, int e, double f, string g, double h, double i) { }
                    public static Name10 Name11(double a, int b, double c) => new("", 0, "", [], 0, 0, "", 0, 0);
                    public void Name18() { }
                }
                internal sealed class Holder
                {
                    private const string Name17 = "…";
                    public string? Name16, Name3, Name7;
                    public double? Name1, Name2, Name6, Name8, Name9, Name12, Name14;
                    public int? Name5, Name13;
                    public List<double>? Name4;
            // BEGIN_CITED
            internal Name10 Name20()
            {
                if (string.Equals(Name16, Name10.Name19, StringComparison.Ordinal))
                {
                    if (Name1 is not null || Name3 is not null || Name4 is not null || Name5 is not null ||
                        Name6 is not null || Name7 is not null || Name8 is not null || Name9 is not null || Name2 is not null)
                        throw new InvalidDataException("…");
                    var value5 = Name10.Name11(Name12 ?? 0.02, Name13 ?? 240, Name14 ?? 1.0);
                    value5.Name18();
                    return value5;
                }
                if (Name12 is not null || Name13 is not null || Name14 is not null)
                    throw new InvalidDataException("…");
                var value1 = new Name10(
                    Name16 ?? Name10.Name17,
                    Name1 ?? (Name2 is null ? 0.75 : 0.25),   // <- MUST-FIRE here
                    Name3 ?? "…",
                    Name4?.ToArray() ?? [0.02, 0.03, 0.04, 0.05, 0.06, 0.07, 0.08, 0.10],
                    Name5 ?? 4,
                    Name6 ?? 0.1,
                    Name7 ?? "…",
                    Name8 ?? 0.5,
                    Name9 ?? 0.25)
                {
                    Name2 = Name2
                };
                value1.Name18();
                return value1;
            }
            // END_CITED
            // BEGIN_CITED
            public void Name18()
            {
                if (string.Equals(Name16, Name10.Name19, StringComparison.Ordinal))
                {
                    if (Name12 is not { } value2 || !double.IsFinite(value2) || value2 <= -1 || value2 >= 1 ||
                        Name13 is not { } value3 || value3 < 0 || Name14 is not { } value4 || !double.IsFinite(value4) || value4 <= 0)
                        throw new InvalidDataException(
                            "…");
                    return;
                }
                if (Name12 is not null || Name13 is not null || Name14 is not null)
                    throw new InvalidDataException("…");
                if (Name2 is { } value6 && (!double.IsFinite(value6) || value6 < 0 || value6 > 1))
                    throw new InvalidDataException("…");
                if (!string.Equals(Name16, Name17, StringComparison.Ordinal))
                    throw new InvalidDataException("…");
                if (Name3 is not ("…" or "…" or "…"))
                    throw new InvalidDataException(
                        "…");
                if (Name7 is not ("…" or "…" or "…" or "…"))
                    throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0057 =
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
            namespace CanonicalCase_0057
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
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 > 128)   // <- MUST-FIRE here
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

            if (value1 > 128)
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

            if (value1 > 128)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0058 =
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
            namespace CanonicalCase_0058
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
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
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
            // BEGIN_CITED

            public const int Name2 = 32;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name3 = 384;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1 is < 1 or > Name1)   // <- MUST-FIRE here
            if (value2 is null && value1 is < 0 or > Name4.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0059 =
            """"
            using System.IO;
            namespace CanonicalCase_0059
            {
                internal sealed class A { public int? Name2; }
                internal sealed class B { public int Name4; }
                internal static class Holder
                {
                    public static void Check(A? Name1, B Name3)
                    {
            // BEGIN_CITED
            if ((Name1?.Name2 is not null) != (Name3.Name4 == 0))
                throw new InvalidDataException(
                    "…");
            // END_CITED
            // BEGIN_CITED
            if (Name1?.Name2 is { } value1 &&
                (value1 <= 1 ||   // <- MUST-FIRE here
                 Name3.Name4 > 0 && value1 > Name3.Name4))
                throw new InvalidDataException("…");
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0060 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0060
            {
                internal sealed class Box { public string? Value; }
                internal sealed class Item { public string? Name3; public object? Name4; }
                internal static class Holder
                {
                    public static void Check(List<int> Name1, Item value1, Dictionary<string, Box?>? value2)
                    {
            // BEGIN_CITED
            if (Name1.Count is < 1 or > 128)   // <- MUST-FIRE here
                throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
                if (string.IsNullOrWhiteSpace(value1.Name3) || value1.Name3.Length > 128 ||
                    value1.Name3.Any(value => !char.IsLetterOrDigit(value) &&
                        value is not ('-' or '.' or '_')) || value1.Name4 is null)
                    throw new InvalidDataException("…");
            // END_CITED
            // BEGIN_CITED
            if (value2 is not null &&
                (value2.Count is < 1 or > 128 ||
                 value2.Any(value => string.IsNullOrWhiteSpace(value.Key) ||
                     value.Value is null || value.Value.Value is null)))
                throw new ArgumentException("…",
                    nameof(value2));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0061 =
            """"
            using System;
            using System.IO;
            using System.Linq;
            namespace CanonicalCase_0061
            {
                public sealed class Holder
                {
                    public string Name2 = "", Name3 = "", Name16 = "", Name17 = "";
                    public string? Name11, Name12;
                    public long Name8, Name9;
                    public int Name10, Name20;
            // BEGIN_CITED
            public void Name30()
            {
                if (string.IsNullOrWhiteSpace(Name2) || Name2.Length > 256 ||   // <- MUST-FIRE here
                    string.IsNullOrWhiteSpace(Name3) ||
                    Name3.Length > 4096 ||   // <- MUST-FIRE here
                    Name3.Contains('\\', StringComparison.Ordinal) ||
                    Path.IsPathFullyQualified(Name3) ||
                    Name3.Split('/').Any(value1 => value1 is "…" or "…" or "…") ||
                    Name8 < 0 || Name9 < 0 ||
                    Name10 is < 1 or > 1_048_576 ||   // <- MUST-FIRE here
                    Name9 % Name10 != 0 ||
                    Name8 > long.MaxValue - Name9 ||
                    (Name11 is null) != (Name12 is null))
                    throw new InvalidDataException("…");
                if (Name11 is null)
                    return;
            }
            // END_CITED
            // BEGIN_CITED
            public const int Name13 = 64 * 1024 * 1024;
            public void Name31()
            {
                if (!string.Equals(Name16, "…", StringComparison.Ordinal) ||
                    string.IsNullOrWhiteSpace(Name17) || Name17.Length > 4096 ||
                    Name20 is < 0 or > Name13)
                    throw new InvalidDataException("…");
            }
            // END_CITED
                }
            }
            """";

        private const string Source0062 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0062
            {
                internal sealed class L3 { public int Name5; }
                internal sealed class L2 { public L3 Name4 = new(); }
                internal sealed class L1 { public L2 Name3 = new(); }
                public static class Holder
                {
                    private const int Name2 = 10;
            // BEGIN_CITED
            public const int Name1 = 4;   // <- MUST-FIRE here
            // END_CITED
                    private static void Call(bool value2) { }
                    internal static void Run(int value1, int value2, L1 value3)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > Name2 ||
                    (value1 != 0 && value2 is < 1 or > Name1))
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        Call(
            // BEGIN_CITED

                        value2: value3.Name3.Name4.Name5 == 0
            // END_CITED
                            );
                    }
                }
            }
            """";

        private const string Source0063 =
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
            namespace CanonicalCase_0063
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
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                    return value1.Count / 2 <= Name1;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0064 =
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
            namespace CanonicalCase_0064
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

                            Name2.Name3 => value1 = Name1[(int)(
                                Name4.Name5(value2.Name6, (ulong)value3++) % (ulong)Name1.Length)],
            // END_CITED
                        _ => 0 };
                        return null;
                    }
                }
            }
            """";

        private const string Source0065 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0065
            {
                internal enum Name6 { Name7, Name16, Name17, Name18, Name21, Other }
                internal enum Name9 { Name10 }
                internal sealed class Name2
                {
                    public List<Name6> Name5 = new();
                    public double[][] Name20 = Array.Empty<double[]>();
                    public int Name13;
                }
                internal sealed class Name4
                {
                    public static Name4 Name8(double[] a, Name9 b) => new();
                    public static Name4 Name19(double a) => new();
                }
                internal sealed class Res { public int Name15; }
                internal sealed class Runner { public Res Name14(List<Name4> a) => new(); }
                internal static class Name11 { public static Runner Name12(int a) => new(); }
                internal static class Holder
                {
                    private const int Name3 = 32;
                    private static readonly double[] Name22 = [1.0];
                    public static string? Entry(Name2 value1)
                    {
            // BEGIN_CITED
                return Name1(value1) ? null : "…";
            // END_CITED
                    }
            // BEGIN_CITED
            private static bool Name1(Name2 value1)
            {
                var value2 = new double[Name3];
                for (var value3 = 0; value3 < value2.Length; value3++)
                    value2[value3] = 1.0 + ((value3 * 7) % 13) * 0.05;   // <- MUST-NOT-FIRE here
                var value4 = new List<Name4>();
                var value5 = 0;
                foreach (var value6 in value1.Name5)
                {
                    switch (value6)
                    {
                        case Name6.Name7:
                            value4.Add(Name4.Name8(value2, Name9.Name10));
                            break;
                        case Name6.Name16:
                            return false;
                        case Name6.Name17 or Name6.Name18:
                            value4.Add(Name4.Name19(value1.Name20[0][value5++]));
                            break;
                        case Name6.Name21:
                            value4.Add(Name4.Name19(Name22[^1]));
                            break;
                        default:
                            value4.Add(Name4.Name19(0.0));
                            break;
                    }
                }
                try
                {
                    return Name11.Name12(value1.Name13).Name14(value4).Name15 == 0;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0066 =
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
            namespace CanonicalCase_0066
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
                internal static class Name12
                {
                    public const int Name13 = 1;
                }
                internal static class Name5
                {
                    public const int Name6 = 2;
                }
                internal static class Name8
                {
                    public const int Name9 = 3;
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
                    public GenItem Name11 { get; set; } = null!;
                    public GenItem Name13 { get; set; } = null!;
                    public List<GenItem> Name14 { get; set; } = new();
                    public GenItem Name16 { get; set; } = null!;
                    public GenItem Name17 { get; set; } = null!;
                    public GenItem Name18(params object?[] args) => this;
                    public GenItem Name4 { get; set; } = null!;
                    public GenItem Name6 { get; set; } = null!;
                    public GenItem Name7 { get; set; } = null!;
                    public GenItem Name9 { get; set; } = null!;
                }
                internal class Name2 : GenItem { public Name2(params object?[] args) : base(args) { }  }
                internal class Name3 : GenItem { public Name3(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name1(params object?[] args) => new();
                    public static int Name10;
                    public static int Name11;
                    public static int Name13;
                    public static List<GenItem> Name14;
                    public static int Name16;
                    public static int Name17;
                    public static int Name18;
                    protected static GenItem Name19(params object?[] args) => new();
                    public static int Name4;
                    public static int Name6;
                    public static int Name7;
                    public static int Name9;
                    public static GenItem value1;
                    public static GenItem value2;
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name15 = 3;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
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
                if (value1.Name14.Count > Name15)   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                    return "…";
                if (value1.Name14.Count != value2.Name16)
                    return "…";
                for (var value3 = 0; value3 < value1.Name17; value3++)
                {
                    if (value1.Name18(value3) != Name8.Name9)
                        return "…";
                }
                return Name19(value1) ? null : "…";
            }
            // END_CITED
                }
            }
            """";

        private const string Source0067 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0067
            {
                internal sealed class V1 { public List<int> Name3 = new(); }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name1 = 3;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            internal const int Name2 = 3;
            // END_CITED
                    internal static string M1()
                    {
            // BEGIN_CITED

                        return "…";
            // END_CITED
                    }
                    internal static void M2(V1 value1)
                    {
            // BEGIN_CITED
            if (value1.Name3.Count > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED
            var value2 = new int[Name1];   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0068 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0068
            {
                internal static class Name2 { public const int Name1 = 65; }
                public static unsafe class Holder
                {
            // BEGIN_CITED
            public const int Name1 = 65;   // <- MUST-FIRE here
            // END_CITED
                    internal static void P1(int* value1)
                    {
            // BEGIN_CITED

                    *value1 = 65;
            // END_CITED
                    }
                    internal static void P2(int* value1)
                    {
            // BEGIN_CITED

                    *value1 = 65;
            // END_CITED
                    }
                    internal static void Check(int value1)
                    {
            // BEGIN_CITED
            if (value1 is <= 0 or > Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED
            if (value1 is <= 0 or > Name2.Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0069 =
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
            namespace CanonicalCase_0069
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
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            if (value1 < 2 || value1 > 16)   // <- MUST-FIRE here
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

            int* value2 = stackalloc int[16];
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            int* value3 = stackalloc int[16];
            int* value4 = stackalloc int[16];
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0070 =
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
            namespace CanonicalCase_0070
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

                    var value1 = Math.Max(1, value2 / Name1);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0071 =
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
            namespace CanonicalCase_0071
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
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal const int Name1 = 8;
            // END_CITED
                }
            }
            """";

        private const string Source0072 =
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
            namespace CanonicalCase_0072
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
                    public const int Name3 = 2;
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
                    public static int value3;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static int TemporaryTotal(int workerBlockCapacity) => checked(workerBlockCapacity * Name1);
                    private static int[] NewTemporaries() => new int[Name1];
            // BEGIN_CITED
            internal const int Name1 = 4;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            int* value1 = stackalloc int[4];
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            var value2 = new int[Name2.Name1];   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            if (value3 is >= Name2.Name3 and < Name2.Name3 + Name2.Name1)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0073 =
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
            namespace CanonicalCase_0073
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
                internal static class Name1 { internal static class Name2 { internal struct Name3 { public int V; public static implicit operator int(Name3 x) => x.V; public static implicit operator Name3(int v) => new() { V = v }; public static Name3 operator ++(Name3 x) => new() { V = x.V + 1 }; } } }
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
                    public GenItem Name3 { get; set; } = null!;
                }
                internal class Name3 : GenItem { public Name3(params object?[] args) : base(args) { }  }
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
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            for (Name1.Name2.Name3 value1 = 0; value1 < value2 && value3.Count - value4 < value5 && value6 < value5 * 256; value1++, value6++)   // <- MUST-FIRE here
            // END_CITED
                        { _loopSink.Add(0); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0074 =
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
            namespace CanonicalCase_0074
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
                    public const int Name3 = 1;
                    public static int value1;
                    public static int value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            public const int Name1 = 4_096;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > Name1 ||
                    (value1 != 0 && value2 is < 1 or > Name3))
                {
                    throw new ArgumentOutOfRangeException(nameof(value1));
                }
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name2 = 4_096;
            // END_CITED
                }
            }
            """";

        private const string Source0075 =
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
            namespace CanonicalCase_0075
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

        private const string Source0076 =
            """"
            using System;
            using System.Text;
            namespace CanonicalCase_0076
            {
                internal static class Holder
                {
                    private static string KeyPart() => Name1.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
                    private static global::System.IntPtr[] Link(int optimizationLevel, int maximumRegistersPerThread) => new global::System.IntPtr[] { new global::System.IntPtr(maximumRegistersPerThread), new global::System.IntPtr(optimizationLevel) };
                    private static global::System.IntPtr[] Run(int optimizationLevel) => Link(optimizationLevel, Name1);
            // BEGIN_CITED
            private const int Name1 = 160;   // <- MUST-FIRE here
            // END_CITED
                    private static int Name4(int a, int b, int c) => a + b + c;
                    private static int Name5(Func<int> fn) => fn();
                    public static int Run(int value1, int value2)
                    {
                        _ = new StringBuilder()
            // BEGIN_CITED
                    .Append(Name1.ToString(System.Globalization.CultureInfo.InvariantCulture))
            // END_CITED
                            ;
            // BEGIN_CITED
                return Name5(() => Name4(value1, value2, Name1));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0077 =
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
            namespace CanonicalCase_0077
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
                    private static long SharedMemoryBudget(long maxOptinBytes, long perMultiprocessorBytes) => global::System.Math.Min(maxOptinBytes, perMultiprocessorBytes / Name1);
                    private static int WorkerBlockCount(int multiprocessorCount) => checked(multiprocessorCount * Name1);
            // BEGIN_CITED
            public const int Name1 = 3;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name2 = 768;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name3 = 64;
            // END_CITED
                }
            }
            """";

        private const string Source0078 =
            """"
            using System;
            namespace CanonicalCase_0078
            {
                internal static class Name3
                {
            // BEGIN_CITED
            public const int Name1 = 4;   // <- MUST-FIRE here
            public const int Name2 = 1;
            // END_CITED
                }
                internal static class Holder
                {
                    private static int MinimumBank(int rootCount, long denominator) => checked((int)(((long)rootCount * Name3.Name1 + denominator - 1L) / denominator));
                    private static object[] Fingerprint() => new object[] { Name3.Name1 };
                    private static int Name1(int x) => x;
                    private static int Name4(int x) => x;
            // BEGIN_CITED
            internal static int Name0(int value1, int value3)
            {
                global::System.ArgumentOutOfRangeException.ThrowIfLessThanOrEqual<int>(value1, 0, nameof(value1));
                if (value3 < 0 || (value3 & 1) != 0)
                    throw new ArgumentOutOfRangeException(nameof(value3));
                var value4 = Name1(checked((int)(
                    ((long)value1 * Name3.Name1 +
                        Name3.Name2 - 1L) /
                    Name3.Name2)));
                var value2 = value3 == 0
                    ? 0
                    : Name4(checked((value3 + 1) / 2));
                return checked(2 * Math.Max(value4, value2));
            }
            // END_CITED
                }
            }
            """";

        private const string Source0079 =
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
            namespace CanonicalCase_0079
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
                    public GenItem Name2 { get; set; } = null!;
                    public GenItem Name3 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static GenItem? Name2;
                    public static int Name3;
                    public static int Name4;
                    public static int value1;
                    public static GenItem value2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static bool IsProduction(int unrestrictedFormulaCount) => unrestrictedFormulaCount != Name1;
                    private static bool OrdinalsInvalid(int ordinalsPerCycle) => ordinalsPerCycle <= Name1;
                    private sealed class Policy { internal Policy(int unrestrictedFormulaCount) { UnrestrictedFormulaCount = unrestrictedFormulaCount; } internal int UnrestrictedFormulaCount { get; } }
                    internal static object CreateProduction() => new Policy(Name1);
            // BEGIN_CITED
            public const int Name1 = 1;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = value2.Name2?.Name3 ??
            // END_CITED
                        1;
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
                        if (
            // BEGIN_CITED

            Name4 <= Name5.Name1 ||   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        false) { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0080 =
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
            namespace CanonicalCase_0080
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
                    protected static GenItem Name2(params object?[] args) => new();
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
            // BEGIN_CITED

            internal static int Name2(long value1)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value1);
                return checked((int)Math.Clamp(Name1 / Math.Max(1, value1), 1L, int.MaxValue));
            }
            // END_CITED
                }
            }
            """";

        private const string Source0081 =
            """"
            using System;
            using System.Globalization;
            using System.Linq;
            namespace CanonicalCase_0081
            {
                internal static class Name5Ext
                {
                    extension(Name4.Name5)
                    {
                        public static double Name6(string a, string b) => 0.0;
                    }
                }
                internal static class Name4
                {
            // BEGIN_CITED
            internal const double Name1 = 709.0;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            [Flags]
            internal enum Name5 : uint
            {
            // END_CITED
            // BEGIN_CITED
                Name2 = 1 << 21,
                Name3 = 1 << 22
            }
            // END_CITED
                    public static void Run(double[] value1, double value, ref Name5 value4)
                    {
            // BEGIN_CITED
            value1[72] = Name5.Name6(
                "…", Name4.Name1.ToString("…", CultureInfo.InvariantCulture));
            // END_CITED
            // BEGIN_CITED
            if (value1.All(value => value <= Name1))   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                value4 |= Name5.Name3;
            // END_CITED
            // BEGIN_CITED
            if (value <= Name1)   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
                value4 |= Name5.Name3;
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0082 =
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
            namespace CanonicalCase_0082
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
                    public static GenItem value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const ulong Name1 = 256UL << 20;   // <- MUST-FIRE here
            internal const ulong Name2 = 64UL << 20;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            if (value1.Name3 <= Name1 + Name2)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0083 =
            """"
            using System;
            namespace CanonicalCase_0083
            {
                internal static class Name4
                {
            // BEGIN_CITED
            internal static TimeSpan Name6 { get; } = TimeSpan.FromSeconds(75);
            internal static TimeSpan Name7 { get; } = TimeSpan.FromSeconds(15);
            internal const double Name8 = 2.2;
            internal const double Name9 = 0.5;
            internal static int Name10 { get; } = (int)Math.Floor(
                Name8 * Name6.TotalSeconds * Name9);
            internal static int Name5 { get; } = (Name10 + 1) / 3;
            // END_CITED
                }
                internal static class Holder
                {
                    private const int Name13 = 4, Name14 = 4;
            // BEGIN_CITED
            internal const int Name1 = 128 * 1024 * 1024;   // <- MUST-FIRE here
            internal const int Name2 = 3;
            internal const int Name3 =
                Name1 / (Name13 + Name14);
            // END_CITED
            // BEGIN_CITED
            internal static int Name0(int value2)
            {
                global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value2, Name13 + Name14, nameof(value2));
                var value1 = checked((Name1 + value2 - 1) / value2);
                return Math.Min(
                    Math.Clamp(value1, Name2, Name3),
                    Name4.Name5);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0084 =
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
            namespace CanonicalCase_0084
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
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
                if (value1 <= 0 || value1 > value2.Name1)
                    throw new ArgumentOutOfRangeException(nameof(value1));
                global::System.ArgumentOutOfRangeException.ThrowIfLessThan<int>(value4, 2, nameof(value4));   // <- MUST-FIRE here
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 <= 0 || value1 > value2.Name1)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name3 = 65_536;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
            public const int Name4 = 16;
            public const int Name5 = 65_536;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart3(ulong swU, int swI, string swS)
                    {
                        if (
            // BEGIN_CITED

            Name1 is <= 0 or > Name3 ||   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
            // END_CITED
                        false) { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0085 =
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
            namespace CanonicalCase_0085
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
                    public static int Name2;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            private const int Name1 = 256;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                Name2 = Name1;
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0086 =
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
            namespace CanonicalCase_0086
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
                    protected static GenItem Name2(params object?[] args) => new();
                    public static int value1;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 4;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            private static void Name2(int value1)
            {
                if (value1 != Name1 * 32)   // <- MUST-FIRE here
                    throw new InvalidOperationException("…");
            }
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name3 = 128;
            // END_CITED
                }
            }
            """";

        private const string Source0087 =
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
            namespace CanonicalCase_0087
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
                    private static ulong LoadNumerator(int candidateRootCount, ulong loadDenominator) => checked((ulong)candidateRootCount * Name1 * loadDenominator);
                    private sealed class Policy { internal Policy(int observationCycleCount) { ObservationCycleCount = observationCycleCount; } internal int ObservationCycleCount { get; } }
                    internal static object CreateProduction() => new Policy(Name1);
            // BEGIN_CITED
            public const int Name1 = 64;   // <- MUST-FIRE here
            public const int Name2 = 64;
            public const int Name3 = 1;
            public const int Name4 = 8;
            public const int Name5 = 2;
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value1 is < 0 or > 63 ||
                    (value2 == 0 && value1 != 63))
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0088 =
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
            namespace CanonicalCase_0088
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
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            public const int Name3 = 14;
            // END_CITED
                }
            }
            """";

        private const string Source0089 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0089
            {
                internal sealed class V1 { public int Name2, Name5, Name6; }
                internal static class Holder
                {
                    private static int Name1, Name3;
                    private static int Name4(int x) => x;
                    internal static void Run(int value, V1 value1)
                    {
            // BEGIN_CITED
            if (value <= 0 || value > 1 << 30)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED

            Name1 = checked(160 + value1.Name2 * 136);   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED

            Name3 = Name4(checked(
                2 * (value1.Name5 + value1.Name6)));
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0090 =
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
            namespace CanonicalCase_0090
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
                    public static int Name2;
                    public static int value1;
                    public static GenItem? value2;
                    public static ulong value3;
                    public static int value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED
            internal const int Name1 = 8_192;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                var value1 = Math.Max(
                    Name1,
                    value2?.Name2 ?? Name1);
            // END_CITED
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart2(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

                if (value3 < 16UL || value4 <= 0)
            // END_CITED
                        { throw new InvalidDataException("…"); }
                        return null;
                    }
                }
            }
            """";

        private const string Source0091 =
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
            namespace CanonicalCase_0091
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
                    private static ulong ScratchBytes(ulong requiredBytes) => global::System.Math.Max(requiredBytes, (ulong)Name1);
                    private static long EnumerationScratchBytes(long nodeBytes) => global::System.Math.Max(Name1, nodeBytes);
            // BEGIN_CITED
            internal const int Name1 = 256 * 1024;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0092 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0092
            {
                public class Part0
                {
            // BEGIN_CITED
            public const int Name1 = 65_536;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe class Part1 : Part0
                {
            // BEGIN_CITED

            internal const int Name1 = 65_536;
            // END_CITED
                    internal static void Run(int* value1, int value2)
                    {
                        if (
            // BEGIN_CITED

                    *value1 is < 0 or > 128 ||   // <- MUST-FIRE here
            // END_CITED
                            false) { throw new InvalidDataException("…"); }
            // BEGIN_CITED

            if (value2 is < 1 or > Name1)   // <- MUST-FIRE here
            // END_CITED
                        { throw new InvalidDataException("…"); }
                    }
                }
            }
            """";

        private const string Source0093 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0093
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal const long Name1 = 64L * 1024 * 1024;   // <- MUST-FIRE here
            private const int Name2 = 2 * 1024 * 1024;
            private const int Name3 = 128;
            private const int Name4 = 1024;
            // END_CITED
                    private static bool Name5(long x) => x > 0;
                    internal static void Run(bool pre, long value1, List<int> value2, long value3)
                    {
                        if (pre) { }
            // BEGIN_CITED
            else if (value1 <= Name1 && Name5(value1))   // Corrected 2026-12-21 (Overwatch e83504740): const-only use mark dropped; UGG7001 fires at the declaration.
            // END_CITED
                        { throw new InvalidDataException("…"); }
            // BEGIN_CITED
            while (value2.Count >= Name3 || value3 > Name1 - value1)   // <- MUST-FIRE here
            // END_CITED
                        { break; }
                    }
                }
            }
            """";

        private const string Source0094 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0094
            {
                internal static class Part0
                {
                    private static uint GridX(int rows) => checked((uint)((rows + Name1 - 1) / Name1));
                    private static int BlockX() => Name1;
            // BEGIN_CITED
            private const int Name1 = 256;   // <- MUST-FIRE here
            // END_CITED
                }
                internal static class Part1
                {
                    private static int BlockX() => Name1;
            // BEGIN_CITED

            internal const int Name1 = 128;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        private const string Source0095 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0095
            {
                internal static class Name37 { public const int Name36 = 8; }
                internal static class Part0
                {
            // BEGIN_CITED
            internal const int Name1 = 0;
            internal const int Name2 = 1;
            internal const int Name3 = 2;
            internal const int Name4 = 0;
            internal const int Name5 = 4;
            internal const int Name6 = 0;
            internal const int Name7 = 1;
            internal const int Name8 = sizeof(double);
            internal const int Name9 = sizeof(int);
            internal const int Name10 = 8;
            internal const int Name11 = 16;
            internal const int Name12 = 48;
            internal const int Name13 = 56;
            internal const int Name14 = 64;
            internal const int Name15 = 68;
            internal const int Name16 = 72;
            // END_CITED
                }
                internal static class Part1
                {
            // BEGIN_CITED

            internal const int Name17 = 0;
            internal const int Name18 = 1;
            internal const int Name19 = 2;
            internal const int Name20 = 3;
            internal const int Name21 = 4;
            internal const int Name4 = 0;
            internal const int Name22 = 4;
            internal const int Name23 = 8;
            internal const int Name24 = 16;
            internal const int Name11 = 24;
            internal const int Name25 = 56;
            internal const int Name26 = 64;
            internal const int Name27 = 72;
            internal const int Name28 = 80;
            internal const int Name29 = 88;
            internal const int Name30 = 96;
            // END_CITED
                }
                internal static class Part2
                {
            // BEGIN_CITED

            internal const int Name31 = 2;
            internal const int Name32 = 64;
            internal const int Name33 = Name31 * Name32;
            internal const int Name34 = 192;   // <- MUST-FIRE here
            internal const int Name35 = Name34;
            internal const int Name36 =
                Name35 + Name37.Name36;
            internal const int Name4 = 0;
            internal const int Name38 = 0;
            internal const int Name39 = 1;
            internal const int Name40 = 2;
            internal const int Name41 = 3;
            internal const int Name42 = 4;
            internal const int Name10 = 8;
            internal const int Name43 = 16;
            internal const int Name44 = 48;
            // END_CITED
                    internal static bool Fits(long mappedBytes, long maximumRangeBytes) => mappedBytes < checked(Name34 + maximumRangeBytes);
                    internal static bool ChunkTooLarge(int chunkLength, long mappedBytes) => chunkLength > mappedBytes - Name34;
                }
            }
            """";

        private const string Source0096 =
            """"
            using System;
            namespace CanonicalCase_0096
            {
                [AttributeUsage(AttributeTargets.Method)]
                internal sealed class Name3Attribute : Attribute { public string Name4 { get; set; } = ""; }
                public unsafe struct Name6
                {
                    public long Name7, Name20, Name9;
                    public int Name8;
                    public ulong Name1, Name2;
                }
                internal static unsafe class Name10
                {
                    public static int Name11(Name6* a, int* b, byte* c, double* d, byte* e, double* f, int g, int h, long i, long j, int k) => 0;
                }
                public static unsafe class Holder
                {
            // BEGIN_CITED
            public static int Name0(Name6* value1,
                long value12,
                long value13)
            {
                if (value1 == null || value12 <= 0 || value13 < 0)
                    return -1;
                byte* value14 = (byte*)value1;
                for (int value15 = 0; value15 < 256; value15++)
                    value14[value15] = 0;
                value1->Name7 = value12;
                value1->Name20 = value13;
                value1->Name1 = 0x6A09E667F3BCC909UL;   // <- MUST-NOT-FIRE here
                value1->Name2 = 0xBB67AE8584CAA73BUL;
                return 0;
            }
            [Name3(Name4 = "…")]
            public static int Name5(Name6* value1,
                int* value2, byte* value3, double* value4,
                byte* value5, double* value6, int value7, int value8,
                long value9, long value10, int value11, long value12)
            {
                if (value1 == null || value1->Name7 != value12 || value12 <= 0 ||
                    value1->Name8 != 0 || value1->Name9 == long.MaxValue)
                    return -1;
                int value13 = Name10.Name11(value1, value2, value3,
                    value4, value5, value6, value7, value8, value9, value10, value11);
                if (value13 != 0)
                {
                    value1->Name8 = value13;
                    return value13;
                }
                for (int value14 = 0; value14 < value7; value14++)
                {
                    ulong value15 = Name12(((ulong)(uint)value8 << 32) ^ ((ulong)value9 + (ulong)(uint)value14));
                    double value16 = value2[value14];
                    ulong value17 = value3[value14] == 1 && value2[value14] is 0 or 1
                        ? *(ulong*)&value16 : 0xA54FF53A5F1D36F1UL;
                    value1->Name1 ^= Name12(value15 ^ value17);
                    value1->Name2 ^= Name12(value15 + (value17 << 1));
                }
                value1->Name9 += 1;
                return 0;
            }
            // END_CITED
            // BEGIN_CITED
            [Name3(Name4 = "…")]
            private static ulong Name12(ulong value)
            {
                ulong value16 = value + 0x9E3779B97F4A7C15UL;
                value16 = (value16 ^ (value16 >> 30)) * 0xBF58476D1CE4E5B9UL;
                value16 = (value16 ^ (value16 >> 27)) * 0x94D049BB133111EBUL;
                return value16 ^ (value16 >> 31);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0097 =
            """"
            using System;
            namespace CanonicalCase_0097
            {
                internal static class StrExt0097
                {
                    extension(string)
                    {
                        public static string Create(IFormatProvider? provider, string value) => value;
                    }
                }
                internal static class Holder
                {
                    private const int Name3 = 8;
            // BEGIN_CITED
            internal static long Name1(int value1, long value2) => value1 switch
            {
                44 or 47 or 48 => value2,   // <- MUST-FIRE here
                2 or 3 or 8 or 21 => value2 * 2,
                22 => value2 * (value2 - 1),
                15 => value2 * (value2 + 1),
                53 or 54 => 285,   // <- MUST-FIRE here
                55 or 56 or 57 or 58 => 570,   // <- MUST-FIRE here
                _ => 0
            };
            // END_CITED
            // BEGIN_CITED
            internal static long Name2(int value1)
            {
                if (Name1(value1, 1) == 0)
                    return int.MaxValue;
                long value4 = int.MaxValue / (sizeof(double) * (long)Name3);
                long value5 = 1;
                long value6 = int.MaxValue;
                while (value5 < value6)
                {
                    var value7 = value5 + ((value6 - value5 + 1) / 2);
                    if (Name1(value1, value7) <= value4)
                        value5 = value7;
                    else
                        value6 = value7 - 1;
                }
            // END_CITED
                    if (value5 > 0)
                        return value5;
            // BEGIN_CITED
                    throw new InvalidOperationException(string.Create(
                        System.Globalization.CultureInfo.InvariantCulture,
                        "…"));
                }
            // END_CITED
                }
            }
            """";

        private const string Source0098 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0098
            {
                internal enum Name10Enum { Name10, Other }
                internal static class Name9 { public const Name10Enum Name10 = Name10Enum.Name10; }
                internal static class Name11 { public const int Name10 = 1; }
                internal static class Name4 { public enum Name5 { Name6, Other } }
                internal sealed class Sub { public Name10Enum Name8; }
                internal sealed class Obj { public Sub Name7 = new(); }
                internal static class Holder
                {
                    private static void AddOperation(List<int> operationSteps, int index)
                    {
                        if (operationSteps.Count == Name1)
                            throw new ArgumentException($"…{index}…{Name1}…", nameof(index));
                    }
            // BEGIN_CITED
            public const int Name1 = 64;   // <- MUST-FIRE here
            public const int Name2 = 16;
            public const int Name3 = 4;
            // END_CITED
                    public static void Run(bool cond, List<int> value1, object value2, int[] value3, int value4, Obj value5, int[] value6, List<int> value7, Name4.Name5 sw)
                    {
                        if (cond) { }
            // BEGIN_CITED
            else
            {
                if (value1.Count == Name2)
                    throw new ArgumentException(
                        "…" +
                        "…",
                        nameof(value2));
                value3[value4] = 1 << value1.Count;
                value1.Add(value4);
            }
            // END_CITED
                        switch (sw)
                        {
            // BEGIN_CITED
            case Name4.Name5.Name6:
                if (value5.Name7.Name8 != Name9.Name10)
                    throw new ArgumentException(
                        "…" +
                        "…",
                        nameof(value2));
                value6[value4] = Name11.Name10;
                value7.Add(value4);
                break;
            // END_CITED
                        }
                    }
                }
            }
            """";

        private const string Source0099 =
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
            namespace CanonicalCase_0099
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
                internal class Name3 : GenItem { public Name3(params object?[] args) : base(args) { }  }
                internal class Name5 : GenItem { public Name5(params object?[] args) : base(args) { }  }
                internal class Name6 : GenItem { public Name6(params object?[] args) : base(args) { }  }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    protected static GenItem Name4(params object?[] args) => new();
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static long value4;
                    public static int value5;
                    public static int value6;
                    public static int value7;
                    public static int value8;
                    public static int value9;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    private static long BudgetBlocks(long blockBytes) => Name1 / blockBytes;
            // BEGIN_CITED
            internal const long Name1 = 256L * 1024 * 1024;   // <- MUST-FIRE here
            // END_CITED
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
            // BEGIN_CITED

            internal static Name3 Name4(
                Name5 value8,
                Name6 value9)
            {
                // ...
                var value1 = value2 * sizeof(double) * value3;
                var value4 = Name2.Name1 / value1;
                var value5 = value4 < 1L ? 1L : value4 < value6 ? value4 : value6;
                var value7 = value1 * value5;
                return new Name3((int)value5, (int)value2, (int)value7);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0100 =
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
            namespace CanonicalCase_0100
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
                    private static int Cursor(int slotBaseOffset, int slotCount) => checked(slotBaseOffset + slotCount * Name1);
                    private static int SlotOffset(int slotBaseOffset, int slot) => checked(slotBaseOffset + slot * Name1);
            // BEGIN_CITED
            public const int Name1 = 48;   // <- MUST-FIRE here
            public const int Name2 = 0;
            public const int Name3 = 8;
            public const int Name4 = 16;
            public const int Name5 = 24;
            public const int Name6 = 28;
            public const int Name7 = 32;
            public const int Name8 = 36;
            // END_CITED
                }
                internal unsafe class ExtraPart1 : SharedContext
                {
            // BEGIN_CITED

            public const int Name1 = 16;
            // END_CITED
                }
                internal unsafe class ExtraPart2 : SharedContext
                {
            // BEGIN_CITED

            public const int Name1 = 16;
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-0051")]
        public Task CC0051Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0051",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0051);

        [Fact(DisplayName = "CC-0052")]
        public Task CC0052Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0052",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0052);

        [Fact(DisplayName = "CC-0053")]
        public Task CC0053Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0053",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0053);

        [Fact(DisplayName = "CC-0054")]
        public Task CC0054Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0054",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0054);

        [Fact(DisplayName = "CC-0055")]
        public Task CC0055Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0055",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0055);

        [Fact(DisplayName = "CC-0056")]
        public Task CC0056Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0056",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0056);

        [Fact(DisplayName = "CC-0057")]
        public Task CC0057Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0057",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0057);

        [Fact(DisplayName = "CC-0058")]
        public Task CC0058Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0058",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0058);

        [Fact(DisplayName = "CC-0059")]
        public Task CC0059Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0059",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0059);

        [Fact(DisplayName = "CC-0060")]
        public Task CC0060Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0060",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0060);

        [Fact(DisplayName = "CC-0061")]
        public Task CC0061Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0061",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0061);

        [Fact(DisplayName = "CC-0062")]
        public Task CC0062Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0062",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0062);

        [Fact(DisplayName = "CC-0063")]
        public Task CC0063Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0063",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0063);

        [Fact(DisplayName = "CC-0064")]
        public Task CC0064Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0064",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0064);

        [Fact(DisplayName = "CC-0065")]
        public Task CC0065Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0065",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0065);

        [Fact(DisplayName = "CC-0066")]
        public Task CC0066Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0066",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0066);

        [Fact(DisplayName = "CC-0067")]
        public Task CC0067Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0067",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0067);

        [Fact(DisplayName = "CC-0068")]
        public Task CC0068Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0068",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0068);

        [Fact(DisplayName = "CC-0069")]
        public Task CC0069Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0069",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0069);

        [Fact(DisplayName = "CC-0070")]
        public Task CC0070Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0070",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0070);

        [Fact(DisplayName = "CC-0071")]
        public Task CC0071Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0071",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0071);

        [Fact(DisplayName = "CC-0072")]
        public Task CC0072Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0072",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0072);

        [Fact(DisplayName = "CC-0073")]
        public Task CC0073Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0073",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0073);

        [Fact(DisplayName = "CC-0074")]
        public Task CC0074Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0074",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0074);

        [Fact(DisplayName = "CC-0075")]
        public Task CC0075Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0075",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0075);

        [Fact(DisplayName = "CC-0076")]
        public Task CC0076Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0076",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0076);

        [Fact(DisplayName = "CC-0077")]
        public Task CC0077Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0077",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0077);

        [Fact(DisplayName = "CC-0078")]
        public Task CC0078Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0078",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0078);

        [Fact(DisplayName = "CC-0079")]
        public Task CC0079Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0079",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0079);

        [Fact(DisplayName = "CC-0080")]
        public Task CC0080Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0080",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0080);

        [Fact(DisplayName = "CC-0081")]
        public Task CC0081Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0081",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0081);

        [Fact(DisplayName = "CC-0082")]
        public Task CC0082Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0082",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0082);

        [Fact(DisplayName = "CC-0083")]
        public Task CC0083Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0083",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0083);

        [Fact(DisplayName = "CC-0084")]
        public Task CC0084Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0084",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0084);

        [Fact(DisplayName = "CC-0085")]
        public Task CC0085Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0085",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0085);

        [Fact(DisplayName = "CC-0086")]
        public Task CC0086Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0086",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0086);

        [Fact(DisplayName = "CC-0087")]
        public Task CC0087Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0087",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0087);

        [Fact(DisplayName = "CC-0088")]
        public Task CC0088Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0088",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0088);

        [Fact(DisplayName = "CC-0089")]
        public Task CC0089Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0089",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0089);

        [Fact(DisplayName = "CC-0090")]
        public Task CC0090Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0090",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0090);

        [Fact(DisplayName = "CC-0091")]
        public Task CC0091Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0091",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0091);

        [Fact(DisplayName = "CC-0092")]
        public Task CC0092Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0092",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0092);

        [Fact(DisplayName = "CC-0093")]
        public Task CC0093Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0093",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0093);

        [Fact(DisplayName = "CC-0094")]
        public Task CC0094Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0094",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0094);

        [Fact(DisplayName = "CC-0095")]
        public Task CC0095Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0095",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0095);

        [Fact(DisplayName = "CC-0096")]
        public Task CC0096Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0096",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0096);

        [Fact(DisplayName = "CC-0097")]
        public Task CC0097Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0097",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0097);

        [Fact(DisplayName = "CC-0098")]
        public Task CC0098Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0098",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0098);

        [Fact(DisplayName = "CC-0099")]
        public Task CC0099Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0099",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0099);

        [Fact(DisplayName = "CC-0100")]
        public Task CC0100Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0100",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0100);
    }
}
