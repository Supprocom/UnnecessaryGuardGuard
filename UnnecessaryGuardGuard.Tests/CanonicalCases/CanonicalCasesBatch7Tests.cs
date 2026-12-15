using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch7Tests
    {
        private const string Source0301 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0301
            {
                internal sealed class V2 { public bool Name1; }
                internal sealed class V3 { public string Name2 = ""; }
                internal static class Holder
                {
                    private static void Accept(IEnumerable<int> q) { }
                    internal static void Run(IEnumerable<int> seq, V2 value2, V3 value3)
                    {
                        Accept(seq
            // BEGIN_CITED
            .Where(value1 => value2.Name1 && value3.Name2.Length > 1))
            // END_CITED
                            ;
                    }
                }
            }
            """";

        private const string Source0302 =
            """"
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            namespace CanonicalCase_0302
            {
                internal sealed class Item { public double Likeness; public double Score; }
                internal sealed class Options { public double MaximumLikeness; public double MinimumGain; public int BestCount; }
                internal sealed class Holder
                {
                    private Item? reference;
                    private readonly Options options = new();
                    private readonly List<Item> bestItems = new();
                    private static void Keep(List<Item> list, Item item, int max, Func<Item, double> key) { }
            // BEGIN_CITED
            private void KeepIfBetter(Item item)
            {
                if (reference is { } held && !ReferenceEquals(item, held) &&
                    item.Likeness >= options.MaximumLikeness && item.Score < held.Score + options.MinimumGain)
                {
                    return;   // <- MUST-FIRE here
                }
                Keep(bestItems, item, options.BestCount, other => other.Score);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0303 =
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
            namespace CanonicalCase_0303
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
            internal static IReadOnlyList<(string Name1, string Name2)> Name3 { get; } =   // <- MUST-FIRE here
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
            // END_CITED
            ];
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
                        Accept(
            // BEGIN_CITED

                ("…", "…"),
            // END_CITED
                        0);
                        return null;
                    }
                }
            }
            """";

        private const string Source0304 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0304
            {
                internal static class Case0304
                {
            // BEGIN_CITED
                    internal static IReadOnlyList<(string Name1, string Name2)> Name3 { get; } =   // <- MUST-FIRE here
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
                        ("…", "…"),
                        ("…", "…"),
                        ("…", "…"),
                    ];
            // END_CITED
                }
            }
            """";

        private const string Source0305 =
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
            namespace CanonicalCase_0305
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
                    public GenItem Name4 { get; set; } = null!;
                }
                internal unsafe class SharedContext
                {
                    protected static readonly List<int> _loopSink = new();
                    protected static void Touch() { }
                    protected static object? Accept(params object?[] args) => null;
                    public static int Name2;
                    protected static GenItem Name3(params object?[] args) => new();
                    public static int Name4;
                    public static int value1;
                    public static int value2;
                    public static int value3;
                    public static GenItem value4;
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart0(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED
            var value1 = Name1.Name2(value2) &&
            // END_CITED
                        false;
                        return null;
                    }
                }
                internal unsafe partial class CaseHolder : SharedContext
                {
                    public object? RunPart1(ulong swU, int swI, string swS)
                    {
            // BEGIN_CITED

            Name3(value3, (int)value4.Name4);
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        private const string Source0306 =
            """"
            using System;
            using System.Threading;
            namespace CanonicalCase_0306
            {
                internal static class Holder
                {
                    public static long Entry() => Visit(new Handle(), 4);
            // BEGIN_CITED
            internal sealed class Handle
            {
                private byte[]? _payload = new byte[16];
                private int _strong = 1;
                internal byte[] Get() => Volatile.Read(ref _payload) ?? throw new InvalidOperationException("…");
                internal bool TryAcquire()
                {
                    int observed = Volatile.Read(ref _strong);
                    while (observed is > 0 and < 2)
                    {
                        int actual = Interlocked.CompareExchange(ref _strong, observed + 1, observed);
                        if (actual == observed) return true;
                        observed = actual;
                    }
                    return false;
                }
                internal void Release()
                {
                    if (Interlocked.Decrement(ref _strong) == 0) Volatile.Write(ref _payload, null);
                }
            }

            internal static long Visit(Handle handle, int reads)
            {
                long sum = 0;
                for (int read = 0; read < reads; read++)
                {
                    if (!handle.TryAcquire()) throw new InvalidOperationException("…");   // <- MUST-NOT-FIRE here
                    try { sum += handle.Get().Length; }
                    finally { handle.Release(); }
                }
                return sum;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0307 =
            """"
            using System;
            using System.Threading;
            namespace CanonicalCase_0307
            {
                internal sealed class Handle
                {
                    private byte[]? _payload = new byte[16];
                    private int _strong = 1;
                    internal byte[] Get() => Volatile.Read(ref _payload) ?? throw new InvalidOperationException("…");
                    internal bool TryAcquire()
                    {
                        int observed = Volatile.Read(ref _strong);
                        while (observed is > 0 and < 2)
                        {
                            int actual = Interlocked.CompareExchange(ref _strong, observed + 1, observed);
                            if (actual == observed) return true;
                            observed = actual;
                        }
                        return false;
                    }
                    internal void Release()
                    {
                        if (Interlocked.Decrement(ref _strong) == 0) Volatile.Write(ref _payload, null);
                    }
                }
                internal static class Holder
                {
                    public static long Entry() => Visit(new Handle(), true, 4);
                    internal static long Visit(Handle handle, bool upgrade, int steps)
                    {
                        long sum = 0;
            // BEGIN_CITED
            Handle? observer = upgrade ? handle : null;
            if (observer is not null)
            {
                for (int step = 0; step < steps; step++)
                {
                    if (!observer.TryAcquire()) throw new InvalidOperationException("…");   // <- MUST-NOT-FIRE here
                    try { sum += observer.Get().Length; }
                    finally { observer.Release(); }
                }
            }
            // END_CITED
                        return sum;
                    }
                }
            }
            """";

        private const string Source0308 =
            """"
            using System;
            // BEGIN_CITED
            // Project A (library, not packable)
            public static class Policy
            {
                public static bool FirstIsEven(int pair)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(pair);   // <- MUST-NOT-FIRE here
                    return (pair & 1) == 0;
                }
                internal static bool Internal(int index) => FirstIsEven(index & int.MaxValue);
            }
            // END_CITED
            """";

        private const string RefSource0308 =
            """"
            using System;
            // Project B (references A)
            public static class Caller { public static bool Run(int pair) => Policy.FirstIsEven(pair); }
            """";

        private const string Source0309 =
            """"
            using System;
            // BEGIN_CITED
            // Project A (library, not packable)
            public static class Fingerprint
            {
                public static long Compute(params long[] values)
                {
                    ArgumentNullException.ThrowIfNull(values);   // <- MUST-NOT-FIRE here
                    ulong hash = 14_695_981_039_346_656_037;
                    foreach (long value in values) { hash ^= (ulong)value; hash *= 1_099_511_628_211; }
                    return (long)(hash & long.MaxValue);
                }
                internal static long Three(long a, long b, long c) => Compute(a, b, c);
            }
            // END_CITED
            """";

        private const string RefSource0309 =
            """"
            using System;
            // Project B (references A)
            public static class Caller { public static long Run(long[] values) => Fingerprint.Compute(values); }
            """";

        private const string Source0310 =
            """"
            using System;
            // BEGIN_CITED
            // Project A (library, not packable)
            public static class Digest
            {
                public const long Modulus = 1_000_003;
                public static long Step(long state, long value)
                {
                    long normalized = value % Modulus;
                    if (normalized < 0)   // <- MUST-NOT-FIRE here
                        normalized += Modulus;
                    return (state * 31 + normalized + 97) % Modulus;
                }
                internal static long OfBytes(byte[] bytes) { long s = 0; foreach (byte b in bytes) s = Step(s, b); return s; }
            }
            // END_CITED
            """";

        private const string RefSource0310 =
            """"
            using System;
            // Project B (references A)
            public static class Caller { public static long Run(long state, long value) => Digest.Step(state, value); }
            """";

        private const string Source0311 =
            """"
            using System;
            namespace CanonicalCase_0311
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static void ShiftRightJam128(ulong hi, ulong lo, int d, out ulong rhi, out ulong rlo)
            {
                if (d <= 0) { rhi = hi; rlo = lo; return; }
                if (d >= 128) { rhi = 0UL; rlo = (hi | lo) != 0UL ? 1UL : 0UL; return; }   // <- MUST-NOT-FIRE here
                if (d >= 64)
                {
                    int k = d - 64;
                    ulong lost = lo | (hi & ((1UL << k) - 1UL));
                    rhi = 0UL;
                    rlo = (hi >> k) | (lost != 0UL ? 1UL : 0UL);
                    return;
                }
                ulong lost2 = lo & ((1UL << d) - 1UL);
                rhi = hi >> d;
                rlo = (lo >> d) | (hi << (64 - d)) | (lost2 != 0UL ? 1UL : 0UL);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0312 =
            """"
            using System;
            namespace CanonicalCase_0312
            {
                public static class Holder
                {
            // BEGIN_CITED
            public static int Plan(int count, int width)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);   // <- MUST-NOT-FIRE here
                if (width <= 0 || width > count)
                    throw new ArgumentOutOfRangeException(nameof(width));
                return checked(count - width + 1);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0328 =
            """"
            using System;
            namespace CanonicalCase_0328
            {
            // BEGIN_CITED
            public static class Bounds
            {
                public static long ToInt64(ulong length)
                {
                    if (length > long.MaxValue)   // <- MUST-NOT-FIRE here
                        throw new OverflowException("…");
                    return (long)length;
                }

                public static long ToInt64(nuint length)
                {
                    if (length > long.MaxValue)   // <- MUST-NOT-FIRE here
                        throw new OverflowException("…");
                    return (long)length;
                }
            }
            // END_CITED
            }
            """";

        private const string Source0313 =
            """"
            using System;
            namespace CanonicalCase_0313
            {
                public static class Holder
                {
            // BEGIN_CITED
            public static void Subtract(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Span<double> result, Span<bool> valid)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    if (!double.IsFinite(a[i]) || !double.IsFinite(b[i])) { valid[i] = false; continue; }   // <- MUST-FIRE here
                    double value = a[i] - b[i];
                    valid[i] = double.IsFinite(value);
                    result[i] = value;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0314 =
            """"
            using System;
            namespace CanonicalCase_0314
            {
                public static class Holder
                {
            // BEGIN_CITED
            public static void Divide(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Span<double> result, Span<bool> valid)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    if (!double.IsFinite(a[i]) || !double.IsFinite(b[i])) { valid[i] = false; continue; }   // <- MUST-NOT-FIRE here
                    double value = a[i] / b[i];
                    valid[i] = double.IsFinite(value);
                    result[i] = value;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0315 =
            """"
            using System;
            namespace CanonicalCase_0315
            {
                internal sealed class Settings { public int GridsRemeasured { get; init; } }
                internal static class Holder
                {
                    internal static int Run(Settings settings)
                    {
            // BEGIN_CITED
            int grids = Math.Max(1, settings.GridsRemeasured);   // <- MUST-FIRE here
            // END_CITED
                        return grids;
                    }
                }
            }
            """";

        private const string Source0316 =
            """"
            using System;
            namespace CanonicalCase_0316
            {
                internal sealed class JoinSettings { public int Parts { get; init; } }
                internal static class Holder
                {
                    internal static int Run(int requestedParts, JoinSettings join)
                    {
            // BEGIN_CITED
            int parts = Math.Min(requestedParts, join.Parts);   // <- MUST-FIRE here
            // END_CITED
                        return parts;
                    }
                }
            }
            """";

        private const string Source0317 =
            """"
            using System;
            namespace CanonicalCase_0317
            {
                internal sealed class StructureSettings { public int Operations { get; init; } }
                internal static class Holder
                {
                    internal static int Run(StructureSettings structure)
                    {
            // BEGIN_CITED
            int operations = Math.Clamp(structure.Operations, 1, 4);   // <- MUST-FIRE here
            // END_CITED
                        return operations;
                    }
                }
            }
            """";

        private const string Source0318 =
            """"
            using System;
            namespace CanonicalCase_0318
            {
                internal sealed class DeclaredSettings { public int Capacity { get; init; } }
                internal static class Holder
                {
                    internal static int Run(DeclaredSettings declared)
                    {
            // BEGIN_CITED
            int capacity = Math.Max(declared.Capacity, 8);   // <- MUST-FIRE here
            // END_CITED
                        return capacity;
                    }
                }
            }
            """";

        private const string Source0319 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0319
            {
                internal sealed class Page { public int Count { get; init; } public int Stride { get; init; } }
                internal static class Holder
                {
                    private static void Write(Page page, int bytes) { }
                    internal static void Run(IEnumerable<Page> pages)
                    {
            // BEGIN_CITED
            foreach (var page in pages)
            {
                int bytes;
                try { bytes = checked(page.Count * page.Stride); }
                catch (OverflowException) { continue; }   // <- MUST-FIRE here
                Write(page, bytes);
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0320 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0320
            {
                public sealed class Entry { }
                internal sealed class Slot { public bool TryEnter() => true; public void Exit() { } }
                public sealed class Holder
                {
                    private readonly Slot _slot = new();
                    private readonly List<Entry> _store = new();
            // BEGIN_CITED
            public void Qualify(IReadOnlyList<Entry> entries)
            {
                if (!_slot.TryEnter()) return;   // <- MUST-FIRE here
                try { foreach (var entry in entries) _store.Add(entry); }
                finally { _slot.Exit(); }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0321 =
            """"
            using System.Text.Json;
            namespace CanonicalCase_0321
            {
                internal static class Holder
                {
                    internal static JsonSerializerOptions Run()
                    {
            // BEGIN_CITED
            var options = new JsonSerializerOptions { MaxDepth = 64 };   // <- MUST-FIRE here
            // END_CITED
                        return options;
                    }
                }
            }
            """";

        private const string Source0322 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0322
            {
                internal static class Holder
                {
                    internal static void Run(IEnumerable<string> keys, HashSet<string> seen)
                    {
            // BEGIN_CITED
            foreach (var key in keys)
            {
                if (seen.Count >= 4096) continue;   // <- MUST-FIRE here
                seen.Add(key);
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0323 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0323
            {
                internal sealed class Rng { }
                internal static class Holder
                {
                    private static int Next(Rng r) => 0;
                    internal static void Run(HashSet<int> result, int target, Rng random)
                    {
            // BEGIN_CITED
            int failures = 0;
            while (result.Count < target)
            {
                var draw = Next(random);
                if (!result.Add(draw) && ++failures >= 4096) break;   // <- MUST-FIRE here
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0324 =
            """"
            namespace CanonicalCase_0324
            {
                internal sealed class Node { public int Terminal { get; init; } }
                internal static class Holder
                {
                    private static bool Typed(Node left, Node right) => left.Terminal != right.Terminal;
            // BEGIN_CITED
            private static bool Admit(Node left, Node right)
            {
                if (left.Terminal == right.Terminal) return false;   // <- MUST-FIRE here
                return Typed(left, right);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0325 =
            """"
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0325
            {
                internal sealed class Manifest
                {
                    public string Hash { get; init; } = "";
                    public static Manifest Read(byte[] bytes) => new();
                    public bool HashMatches(string previous) => Hash == previous;
                }
                internal static class Holder
                {
                    internal static void Run(IEnumerable<string> manifestPaths, string previousHash)
                    {
            // BEGIN_CITED
            foreach (var path in manifestPaths)
            {
                var manifest = Manifest.Read(File.ReadAllBytes(path));
                if (!manifest.HashMatches(previousHash)) throw new InvalidDataException("…");   // <- MUST-NOT-FIRE here
                previousHash = manifest.Hash;
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0326 =
            """"
            using System;
            namespace CanonicalCase_0326
            {
                internal static class Holder
                {
                    private static float Evaluate(int index) => index;
                    internal static void Run(int rows, Span<bool> valid, Span<float> output)
                    {
            // BEGIN_CITED
            for (int i = 0; i < rows; i++)
            {
                float value = Evaluate(i);
                valid[i] = float.IsFinite(value);   // <- MUST-NOT-FIRE here
                output[i] = value;
            }
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0327 =
            """"
            using System;
            namespace CanonicalCase_0327
            {
                internal static class Holder
                {
                    private static double StandardDeviation(ReadOnlySpan<double> w) => w.Length;
                    private static double Mean(ReadOnlySpan<double> w) => 0.0;
                    internal static double Run(ReadOnlySpan<double> window, out bool valid)
                    {
            // BEGIN_CITED
            double sd = StandardDeviation(window);
            if (sd == 0) { valid = false; return 0; }   // <- MUST-NOT-FIRE here
            valid = true;
            return (window[^1] - Mean(window)) / sd;
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0329 =
            """"
            using System;
            namespace CanonicalCase_0329
            {
                public sealed class Holder
                {
                    private static bool IsAlive(int peerId) => peerId > 0;
                    private static long LastBeat(int peerId) => peerId;
                    public bool Entry(int peerId) => IsPeerGone(peerId);
            // BEGIN_CITED
            public bool IsPeerGone(int peerId, TimeSpan timeout = default)   // <- MUST-NOT-FIRE here
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(timeout, TimeSpan.Zero);
                if (!IsAlive(peerId))
                    return true;
                if (timeout > TimeSpan.Zero)
                {
                    long elapsedMs = Environment.TickCount64 - LastBeat(peerId);
                    if (elapsedMs > (long)Math.Ceiling(timeout.TotalMilliseconds))
                        return true;
                }
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0330 =
            """"
            using System;
            namespace CanonicalCase_0330
            {
            // BEGIN_CITED
            internal sealed class SlotBank
            {
                internal static SlotBank Empty { get; } = new(0);   // <- MUST-NOT-FIRE here
                private readonly int[] _next;

                internal SlotBank(int capacity)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(capacity);
                    _next = capacity == 0 ? [] : new int[capacity];
                    for (int index = 0; index < capacity; index++)
                        _next[index] = index + 1 < capacity ? index + 1 : -1;
                }
            }
            // END_CITED
            }
            """";

        private const string Source0331 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_0331
            {
                internal static class Holder
                {
            // BEGIN_CITED
            static int CapacityOf<T>(nuint byteLength) where T : unmanaged
            {
                return (int)Math.Min(int.MaxValue, byteLength / (nuint)Unsafe.SizeOf<T>());   // <- MUST-NOT-FIRE here
            }
            // END_CITED
                }
            }
            """";

        private const string Source0332 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_0332
            {
                internal static class Holder
                {
            // BEGIN_CITED
            static int CapacityOf<T>(nuint bytes) where T : unmanaged
            {
                nuint elements = bytes / (nuint)Unsafe.SizeOf<T>();
                int capacity = elements > int.MaxValue ? int.MaxValue : (int)elements;   // <- MUST-NOT-FIRE here
                return capacity;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0333 =
            """"
            using System;
            namespace CanonicalCase_0333
            {
                internal static class Holder
                {
                    private static int Mix(int key, byte seed) => key ^ seed;
            // BEGIN_CITED
            static void FillTable(int[] table, int key)
            {
                for (int seed = 0; seed <= byte.MaxValue; seed++)   // <- MUST-NOT-FIRE here
                    table[seed] = Mix(key, (byte)seed);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0334 =
            """"
            using System;
            namespace CanonicalCase_0334
            {
                public sealed class Holder
                {
                    private struct Slot
                    {
                        public bool Retired;
                    }
                    private static int FindFree(ReadOnlySpan<Slot> span) => span.Length;
            // BEGIN_CITED
            private Slot[]? _slots;
            private int _count;

            private int Reserve()
            {
                Slot[]? table = _slots;
                if (table is null)   // <- MUST-NOT-FIRE here
                {
                    _slots = new Slot[4];
                    _slots[0].Retired = true;
                    _count = 1;
                    return 0;
                }
                return FindFree(table.AsSpan(0, _count));
            }
            // END_CITED
                }
            }
            """";

        private const string Source0335 =
            """"
            using System;
            namespace CanonicalCase_0335
            {
                public unsafe sealed class Holder<T> where T : unmanaged
                {
                    private T* _data;
                    private int _count;
            // BEGIN_CITED
            public unsafe void Clear()
            {
                if (_count > 0)   // <- MUST-NOT-FIRE here
                {
                    new Span<T>(_data, _count).Clear();
                    _count = 0;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0336 =
            """"
            using System;
            namespace CanonicalCase_0336
            {
                public unsafe sealed class Holder
                {
                    private struct Segment
                    {
                        public int Slot1Based;
                    }
                    private int[]? _slots;
                    private static void Release(Segment* segment) { }
            // BEGIN_CITED
            private unsafe void Free(Segment* segment)
            {
                if (segment->Slot1Based != 0 && _slots != null)   // <- MUST-NOT-FIRE here
                {
                    _slots[segment->Slot1Based - 1] = 0;
                    segment->Slot1Based = 0;
                }
                Release(segment);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0337 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0337
            {
                public static class Holder
                {
            // BEGIN_CITED
            static bool IsSubMultiset(IEnumerable<string> smaller, IEnumerable<string> larger)
            {
                var remaining = new Dictionary<string, int>(StringComparer.Ordinal);
                foreach (var key in larger)
                {
                    remaining.TryGetValue(key, out int count);
                    remaining[key] = count + 1;
                }
                foreach (var key in smaller)
                {
                    if (!remaining.TryGetValue(key, out int count) || count == 0) return false;   // <- MUST-NOT-FIRE here
                    remaining[key] = count - 1;
                }
                return true;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0338 =
            """"
            using System;
            using System.Diagnostics.CodeAnalysis;
            using System.Threading;
            namespace CanonicalCase_0338
            {
                public sealed class Holder
                {
                    private void EnterShared(string operation) { }
            // BEGIN_CITED
            private int _state;
            private int _lone;

            public bool TryBorrowAlone(int expected, string operation)
            {
                if (Interlocked.CompareExchange(ref _lone, 1, 0) == 0)
                {
                    if (Volatile.Read(ref _state) == expected)   // <- MUST-NOT-FIRE here
                        return true;
                    LeaveRefused(operation);
                }
                EnterShared(operation);
                return false;
            }

            private void LeaveRefused(string operation)
            {
                Interlocked.Exchange(ref _lone, 0);
                ThrowInactive(operation, Volatile.Read(ref _state));
            }

            [DoesNotReturn]
            private static void ThrowInactive(string operation, int state) =>
                throw new InvalidOperationException(operation);
            // END_CITED
                }
            }
            """";

        private const string Source0339 =
            """"
            using System;
            using System.Diagnostics.CodeAnalysis;
            using System.Threading;
            namespace CanonicalCase_0339
            {
                public sealed class Holder
                {
                    private const int Active = 1;
                    private int _admission;
                    private int _state;
                    private long _version;
                    private void RecordPeak(int count) { }
                    private void ExitShared() { }
                    [DoesNotReturn]
                    private static void ThrowInactive(string operation, int state) =>
                        throw new InvalidOperationException(operation);
            // BEGIN_CITED
            private void EnterShared(long version, string operation)
            {
                int entered = Interlocked.Increment(ref _admission);
                int state = Volatile.Read(ref _state);
                if (state == Active && Volatile.Read(ref _version) == version)   // <- MUST-NOT-FIRE here
                {
                    RecordPeak(entered + 1);
                    return;
                }
                ExitShared();
                ThrowInactive(operation, state);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0340 =
            """"
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_0340
            {
                public static class Holder
                {
                    private readonly struct Point
                    {
                        public readonly int X;
                        public readonly int Y;
                    }
                    private static void WriteInt32(Span<byte> destination, ref int offset, int value)
                    {
                        offset += 4;
                    }
            // BEGIN_CITED
            private static void WriteAll(ReadOnlySpan<Point> values, Span<byte> destination, ref int offset)
            {
                if (BitConverter.IsLittleEndian)   // <- MUST-NOT-FIRE here
                {
                    ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(values);
                    bytes.CopyTo(destination[offset..]);
                    offset += bytes.Length;
                    return;
                }
                foreach (ref readonly Point value in values)
                {
                    WriteInt32(destination, ref offset, value.X);
                    WriteInt32(destination, ref offset, value.Y);
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0341 =
            """"
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_0341
            {
                internal static class Descriptors
                {
                    public static readonly DiagnosticDescriptor Escape = new("ID0001", "T", "{0}", "C", DiagnosticSeverity.Warning, true);
                }
                public sealed class Holder
                {
                    private readonly OperationAnalysisContext _context;
                    private void Track(ILocalSymbol local) { }
            // BEGIN_CITED
            private void CheckTarget(IOperation operation, ISymbol symbol)
            {
                if (symbol is not ILocalSymbol)   // <- MUST-NOT-FIRE here
                {
                    Report(Descriptors.Escape, operation.Syntax, symbol.Name);
                    return;
                }
                Track((ILocalSymbol)symbol);
            }

            private void Report(DiagnosticDescriptor descriptor, SyntaxNode syntax, params object[] arguments) =>
                _context.ReportDiagnostic(Diagnostic.Create(descriptor, syntax.GetLocation(), arguments));
            // END_CITED
                }
            }
            """";

        private const string Source0342 =
            """"
            using System;
            using System.Text;
            namespace CanonicalCase_0342
            {
                public sealed class Holder
                {
                    private void AddBytes(byte[] bytes) { }
                    private void AddAscii(string text) { }
            // BEGIN_CITED
            public void Add(string value)
            {
                bool ascii = true;
                for (int index = 0; index < value.Length; index++)
                {
                    if (value[index] > 0x7F)   // <- MUST-NOT-FIRE here
                    {
                        ascii = false;
                        break;
                    }
                }
                if (!ascii)
                {
                    AddBytes(Encoding.UTF8.GetBytes(value));
                    return;
                }
                AddAscii(value);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0343 =
            """"
            using System;
            namespace CanonicalCase_0343
            {
                internal abstract class Name3 { }
                internal sealed class Name5<T> { public static Name5<T> Name6(int a, int b) => new(); }
                internal interface Name9 { }
                internal interface Name10 { }
                internal struct Name18 { }
                internal struct Name19 { }
                internal sealed class Name21 { }
                internal struct Name22<T> { }
                internal struct Name23 { }
                internal struct Name24 { }

                internal static class Outer
                {
                    private static int Name7(int x) => x;
            // BEGIN_CITED
                private sealed class Name1<Name2> : Name3
                {
                    private const int Name4 = 16;
                    private readonly Name5<Name2> value1;
                    private Name2[]? value2;
                    private bool value3;
                    internal Name1(
                        int value4,
                        int value5)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(   // <- MUST-FIRE here
                            value4);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
                            value5);
                        value1 = Name5<Name2>.Name6(
                            Name7(value4),
                            value5);
                    }
            // END_CITED
                    }
            // BEGIN_CITED

            internal sealed class Name8 :
                Name9,
                Name10
            {
                private const int Name11 =
                    Name12.Name13;
                private const int Name14 =
                    Name12.Name15;
                private const int Name16 =
                    Name12.Name17;
                private readonly Name1<Name18> value6 = new(
                    Name14,
                    value5: Name11);
                private readonly Name1<Name19> value7 = new(
                    checked(
                        Name12.Name20),
                    value5: Name11);
                private readonly Name1<ulong> value8 = new(
                    Name16,
                    value5: Name11);
                private readonly Name21 value9 = new();
                private readonly Name22<Name23> value10;
                private readonly Name22<int> value11;
                private readonly Name1<Name24>
                    value12 = new(
                        Name12.Name25,
                        value5: Name11);
                private readonly Name22<ushort> value13;
            // END_CITED
                    }
                    internal static class Name12
                    {
            // BEGIN_CITED

                public const int Name15 = 655_360;
                public const int Name20 = 268_532;
                public const int Name17 = 18_496;
                public const int Name26 = 481_532;
                public const int Name27 = 86_915_248;
                public const int Name25 = 160;
                public const int Name28 = 110_980;
                public const int Name29 = 38_674;
                public const int Name30 = 30_160;
                public const int Name31 = 140_344;
                public const int Name32 = 210_516;
                public const int Name33 = 15;
                public const int Name13 = 1;
                public const long Name34 = 37_157_808;
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0344 =
            """"
            using System;
            namespace CanonicalCase_0344
            {
                public struct Name2 { }
                internal ref struct Name4
                {
                    public Name4(Span<Name2> s) { }
                }
                internal static class Name8
                {
                    public const int Name3 = 32768;
                    private const int Name6 = 1;
                    private static void Name5(int a, int b, int c, int d, ref Name4 e) { }
            // BEGIN_CITED
            internal static void Name1(
                int value1,
                int value2,
                Span<Name2> value3)
            {
                if (value3.Length != Name3)   // <- MUST-FIRE here
                {
                    throw new ArgumentException(
                        "…1",
                        nameof(value3));
                }
                Name4 value4 = new(value3);
                Name5(value1, value2, 0, Name6, ref value4);
            }
            // END_CITED
                }
                public static class Caller
                {
                    private static int Name9(int x) => x;
            // BEGIN_CITED

            public static void Name7(int value1, int value5, Span<Name2> value3)
            {
                if (value3.Length != Name8.Name3)
                {
                    throw new ArgumentException("…1", nameof(value3));
                }
                Name8.Name1(
                    value1,
                    Name9(value5),
                    value3);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0345 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_0345
            {
                internal static class Ext
                {
                    public static double Name1(this double[] a) => a[0];
                }
                internal static class Holder
                {
                    private static double Name2(double[] a) => 1.0;
                    private static double Name3(int n) => 1.0;
                    internal static (double?, double?) Run(IEnumerable<double> items)
                    {
                        double[] value2 = items
            // BEGIN_CITED
                .ToArray();
            int value1 = value2.Length;
            double? value3 = value1 == 0 ? null : value2.Name1();
            double? value4 = null;
            double? value5 = null;
            if (value1 >= 2 && value3.HasValue)   // <- MUST-FIRE here
            {
                double value6 = Name2(value2);
                double value7 = Name3(value1 - 1)
                    * value6
                    / Math.Sqrt(value1);
                value4 = value3.Value - value7;
                value5 = value3.Value + value7;
            }
            // END_CITED
                        return (value4, value5);
                    }
                }
            }
            """";

        private const string Source0346 =
            """"
            using System;
            namespace CanonicalCase_0346
            {
                internal sealed class Name2
                {
                    public Name2(int capacity) { }
                    public void Name3(char c) { }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static string? Name1(string value)
            {
                if (!value.Contains('\\', StringComparison.Ordinal)) return value;
                Name2 value1 = new(value.Length);
                for (int value2 = 0; value2 < value.Length; value2++)
                {
                    if (value[value2] != '\\') value1.Name3(value[value2]);
                    else
                    {
                        if (value2 + 3 >= value.Length) return null;
                        char? value3 = value.AsSpan(value2 + 1, 3) switch
                        {
                            "…1" => ' ',
                            "…2" => '\t',
                            "…3" => '\n',
                            "…4" => '\\',
                            _ => null
                        };
                        if (value3 is null) return null;   // <- MUST-FIRE here
                        value1.Name3(value3.Value);
                        value2 += 3;
                    }
                }
                return value1.ToString();
            }
            // END_CITED
                }
            }
            """";

        private const string Source0347 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_0347
            {
                public struct Name1<T> { }
                internal struct Name3<T>
                {
                    public byte Name4;
                    public T Value;
                }
                public sealed class Holder
                {
                    private object? value3;
                    private int value4;
                    private readonly int[] value5 = new int[4];
                    private int value11;
                    private int value14;
            // BEGIN_CITED
            public Name1<Name2> Add<Name2>(int value1, int value2 = 0) where Name2 : unmanaged
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value1);
                if (value3 is not null) throw new InvalidOperationException("…1");
                if (value4 == value5.Length) throw new InvalidOperationException("…2");
                Name3<Name2> value6 = new() { Name4 = 0, Value = default };
                int value7 = checked((int)Unsafe.ByteOffset(ref value6.Name4, ref Unsafe.As<Name2, byte>(ref value6.Value)));
                int value8 = value2 == 0 ? value7 : value2;
                if (value8 < value7 || value8 > 64 || (value8 & (value8 - 1)) != 0)   // <- MUST-FIRE here
                    throw new ArgumentOutOfRangeException(nameof(value2), "…3");
                int value9 = checked(value1 * Unsafe.SizeOf<Name2>());
                int value10 = checked(value11 + value8 - 1) & ~(value8 - 1);
                int value12 = checked(value10 + value9);
                int value13 = Math.Max(value14, value8);
            // END_CITED
                        _ = value12 + value13;
                        return default;
                    }
                }
            }
            """";

        private const string Source0348 =
            """"
            using System;
            namespace CanonicalCase_0348
            {
                internal enum Name2 { Name3 }
                [AttributeUsage(AttributeTargets.Method)]
                internal sealed class Name1Attribute : Attribute
                {
                    public Name1Attribute(Name2 x) { }
                }
                internal struct Name5 { }
                internal struct Name6 { }
                internal sealed class Holder
                {
                    private const int Name7 = 4;
                    private const int Name8 = 1024;
                    private int value5;
                    private static void Name9(int a, string b) { }
            // BEGIN_CITED
            [Name1(Name2.Name3)]
            private void Name4(Name5 value1, Name6 value, uint value2, string value3)
            {
                int value4 = value5 == 0 ? Name7 : checked(value5 * 2);
                if (value4 > Name8)   // <- MUST-FIRE here
                {
                    throw new InvalidOperationException("…1");
                }
                Name9(value4, value3);
                uint value6 = (uint)value5 - 1;
                uint value7 = value2 & value6;
            // END_CITED
                        _ = value7;
                    }
                }
            }
            """";

        private const string Source0349 =
            """"
            using System;
            namespace CanonicalCase_0349
            {
                internal enum Name2 { Name3 }
                [AttributeUsage(AttributeTargets.Method)]
                internal sealed class Name1Attribute : Attribute
                {
                    public Name1Attribute(Name2 x) { }
                }
                internal struct Name4 { }
                internal struct Name6 { }
                internal sealed class Holder
                {
                    private const int Name7 = 4;
                    private const int Name8 = 1024;
                    private const int Name10 = 0;
                    private int value5;
                    private Name4 _slot;
                    private static void Name9(int a, string b) { }
            // BEGIN_CITED
            [Name1(Name2.Name3)]
            private ref Name4 Name5(Name6 value1, uint value2, out bool value3)
            {
                int value4 = value5 == 0 ? Name7 : checked(value5 * 2);
                if (value4 > Name8)   // <- MUST-FIRE here
                {
                    throw new InvalidOperationException("…1");
                }
                Name9(value4, nameof(Name10));
                uint value6 = (uint)value5 - 1;
                uint value7 = value2 & value6;
            // END_CITED
                        _ = value7;
                        value3 = false;
                        return ref _slot;
                    }
                }
            }
            """";

        private const string Source0350 =
            """"
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            namespace CanonicalCase_0350
            {
                internal interface Name4 : IOperation
                {
                    IOperation? Name2 { get; }
                    ISymbol Name6 { get; }
                }
                public sealed class Helper1
                {
                    public bool Name1(Helper2 x) => true;
                    public bool Name5(ISymbol s) => true;
                }
                public sealed class Helper2
                {
                    public IOperation? Name2 { get; set; }
                }
                internal sealed record Name7(ISymbol? A, ISymbol? B, bool C, object? D, bool value5);
                internal static class Holder
                {
                    private static IOperation? Name3(IOperation op) => op;
                    private static ISymbol? Name8(IOperation? op) => null;
                    private static bool Name9(ISymbol s) => false;
                    internal static Name7? Run(Helper1 value1, Helper2 value2, Dictionary<ISymbol, (ISymbol? Name10, bool Name11)> value8)
                    {
            // BEGIN_CITED
            if (value1.Name1(value2))
            {
                IOperation? value3 = value2.Name2 is null ? null : Name3(value2.Name2);
                if (value3 is Name4 value4 && value1.Name5(value4.Name6))   // <- MUST-FIRE here
                {
                    return new Name7(null, Name8(value4.Name2), Name9(value4.Name6), null, value5: false);
                }
                ISymbol? value6 = Name8(value3);
                (ISymbol? Name10, bool Name11) value7 = value6 is not null && value8.TryGetValue(value6, out var value9) ? value9 : default;
                return new Name7(value6, value7.Name10, value7.Name11, null, value5: false);
            }
            // END_CITED
                        return null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-0301")]
        public Task CC0301Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0301",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0301);

        [Fact(DisplayName = "CC-0302")]
        public Task CC0302Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0302",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source0302);

        [Fact(DisplayName = "CC-0303")]
        public Task CC0303Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0303",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0303);

        [Fact(DisplayName = "CC-0304")]
        public Task CC0304Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0304",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0304);

        [Fact(DisplayName = "CC-0305")]
        public Task CC0305Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0305",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0305);

        [Fact(DisplayName = "CC-0306")]
        public Task CC0306Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0306",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0306);

        [Fact(DisplayName = "CC-0307")]
        public Task CC0307Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0307",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0307);

        [Fact(DisplayName = "CC-0308")]
        public Task CC0308Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0308",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0308,
                referencingProjectSource: RefSource0308);

        [Fact(DisplayName = "CC-0309")]
        public Task CC0309Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0309",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0309,
                referencingProjectSource: RefSource0309);

        [Fact(DisplayName = "CC-0310")]
        public Task CC0310Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0310",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0310,
                referencingProjectSource: RefSource0310);

        [Fact(DisplayName = "CC-0311")]
        public Task CC0311Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0311",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0311);

        [Fact(DisplayName = "CC-0312")]
        public Task CC0312Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0312",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0312);

        [Fact(DisplayName = "CC-0328")]
        public Task CC0328Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0328",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0328,
                isPackable: true);

        [Fact(DisplayName = "CC-0313")]
        public Task CC0313Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0313",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Or2ImpliedError,
                Source0313);

        [Fact(DisplayName = "CC-0314")]
        public Task CC0314Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0314",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0314);

        [Fact(DisplayName = "CC-0315")]
        public Task CC0315Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0315",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0315);

        [Fact(DisplayName = "CC-0316")]
        public Task CC0316Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0316",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentClamp,
                Source0316);

        [Fact(DisplayName = "CC-0317")]
        public Task CC0317Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0317",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndClamp,
                Source0317);

        [Fact(DisplayName = "CC-0318")]
        public Task CC0318Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0318",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndNarrowing,
                Source0318);

        [Fact(DisplayName = "CC-0319")]
        public Task CC0319Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0319",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSwallow,
                Source0319);

        [Fact(DisplayName = "CC-0320")]
        public Task CC0320Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0320",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0320);

        [Fact(DisplayName = "CC-0321")]
        public Task CC0321Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0321",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0321);

        [Fact(DisplayName = "CC-0322")]
        public Task CC0322Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0322",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndSkip,
                Source0322);

        [Fact(DisplayName = "CC-0323")]
        public Task CC0323Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0323",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitAndNarrowing,
                Source0323);

        [Fact(DisplayName = "CC-0324")]
        public Task CC0324Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0324",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0324);

        [Fact(DisplayName = "CC-0325")]
        public Task CC0325Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0325",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source0325);

        [Fact(DisplayName = "CC-0326")]
        public Task CC0326Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0326",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0326);

        [Fact(DisplayName = "CC-0327")]
        public Task CC0327Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0327",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0327);

        [Fact(DisplayName = "CC-0329")]
        public Task CC0329Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0329",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0329);

        [Fact(DisplayName = "CC-0330")]
        public Task CC0330Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0330",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0330);

        [Fact(DisplayName = "CC-0331")]
        public Task CC0331Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0331",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0331);

        [Fact(DisplayName = "CC-0332")]
        public Task CC0332Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0332",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0332);

        [Fact(DisplayName = "CC-0333")]
        public Task CC0333Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0333",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0333);

        [Fact(DisplayName = "CC-0334")]
        public Task CC0334Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0334",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0334);

        [Fact(DisplayName = "CC-0335")]
        public Task CC0335Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0335",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0335);

        [Fact(DisplayName = "CC-0336")]
        public Task CC0336Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0336",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0336);

        [Fact(DisplayName = "CC-0337")]
        public Task CC0337Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0337",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0337);

        [Fact(DisplayName = "CC-0338")]
        public Task CC0338Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0338",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0338);

        [Fact(DisplayName = "CC-0339")]
        public Task CC0339Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0339",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0339);

        [Fact(DisplayName = "CC-0340")]
        public Task CC0340Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0340",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0340);

        [Fact(DisplayName = "CC-0341")]
        public Task CC0341Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0341",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0341,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0342")]
        public Task CC0342Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0342",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0342);

        [Fact(DisplayName = "CC-0343")]
        public Task CC0343Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0343",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source0343);

        [Fact(DisplayName = "CC-0344")]
        public Task CC0344Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0344",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source0344);

        [Fact(DisplayName = "CC-0345")]
        public Task CC0345Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0345",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0345);

        [Fact(DisplayName = "CC-0346")]
        public Task CC0346Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0346",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0346);

        [Fact(DisplayName = "CC-0347")]
        public Task CC0347Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0347",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0347);

        [Fact(DisplayName = "CC-0348")]
        public Task CC0348Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0348",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0348);

        [Fact(DisplayName = "CC-0349")]
        public Task CC0349Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0349",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0349);

        [Fact(DisplayName = "CC-0350")]
        public Task CC0350Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0350",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0350,
                roslynReferences: true);
    }
}
