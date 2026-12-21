using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch8Tests
    {
        private const string Source0352 =
            """"
            using System.IO;
            namespace CanonicalCase_0352
            {
                internal struct Name1 { public int Name7; }
                internal struct Name4 { }
                internal struct Name6 { }
                internal struct Name9 { }
                internal struct Name11 { }
                internal sealed class SubA
                {
                    public Name1 Name3() => default;
                    public Name4 Name5() => default;
                    public int Name8(Name6[] arr) => arr.Length;
                }
                internal sealed class SubB
                {
                    public Name11 Name13() => default;
                }
                internal sealed class Obj2
                {
                    public SubA Name2 { get; } = new();
                    public SubB? Name12 { get; }
                }
                internal sealed class Obj7
                {
                    public Name9 Name10() => default;
                }
                internal static class Holder
                {
                    internal static void Run(Obj2? value2, bool value5, Obj7? value7)
                    {
            // BEGIN_CITED
            Name1? value1 = value2?.Name2.Name3();
            Name4? value3 = value2?.Name2.Name5();
            Name6[]? value4 = value5 ? new Name6[value1!.Value.Name7] : null;
            if (value4 is not null && value2!.Name2.Name8(value4) != value4.Length)   // <- MUST-FIRE here
                throw new InvalidDataException("…1");
            Name9? value6 = value7?.Name10();
            Name11? value8 = value2?.Name12?.Name13();
            // END_CITED
                        _ = (value3, value6, value8);
                    }
                }
            }
            """";

        private const string Source0353 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Runtime.CompilerServices;
            using System.Threading.Tasks;
            namespace CanonicalCase_0353
            {
                internal sealed class Name1 { }
                internal readonly struct TaskWrap
                {
                    private readonly Task<int> _t;
                    public TaskWrap(Task<int> t) => _t = t;
                    public ConfiguredTaskAwaitable<int> Name3(bool continueOnCapturedContext) => _t.ConfigureAwait(continueOnCapturedContext);
                }
                internal static class Holder
                {
                    private static TaskWrap Name2(Name1 a, int b, int c) => new(Task.FromResult(b + c));
                    internal static async Task<int> RunAsync(IEnumerable<int> value2, IEnumerable<Name1> value4, int value6)
                    {
                        int value5 = 0;
            // BEGIN_CITED
            foreach (int value1 in value2)
            {
                foreach (Name1 value3 in value4)
                {
                    value5 = await Name2(value3, value1, Math.Min(value6, 200)).Name3(false);   // <- MUST-FIRE here
                }
            }
            // END_CITED
                        return value5;
                    }
                }
            }
            """";

        private const string Source0354 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            using System.Threading.Tasks;
            namespace CanonicalCase_0354
            {
                internal enum Name3 { Name4, Name6, Name7 }
                internal sealed class Name1 { public double Name8 { get; init; } }
                internal readonly struct TaskWrap
                {
                    private readonly Task<Name1> _t;
                    public TaskWrap(Task<Name1> t) => _t = t;
                    public ConfiguredTaskAwaitable<Name1> Name5(bool continueOnCapturedContext) => _t.ConfigureAwait(continueOnCapturedContext);
                }
                internal static class Holder
                {
                    private static TaskWrap Name2(object a, Name3 b, int c, int d, int e, int f, int g) => new(Task.FromResult(new Name1()));
                    internal static async Task<double> RunAsync(int value2, object value8, int value9, int value10, int value11)
                    {
                        Name1 value12 = new();
            // BEGIN_CITED
            int value1 = Math.Max(64, value2 / 4);
            double value3 = 0;
            double value4 = 0;
            for (int value5 = 0; value5 < 8; value5++)
            {
                int value6 = value5 & 3;
                Name1 value7 = await Name2(value8, Name3.Name4, value6, value9, value10, value1, value11).Name5(false);
                value12 = await Name2(value8, Name3.Name6, value6, value9, value10, value1, value11).Name5(false);
                int value13 = value9 >= 65536 ? Math.Min(value1, 64) : value1;   // <- MUST-FIRE here
                value12 = await Name2(value8, Name3.Name7, value6, value9, value10, value13, value11).Name5(false);
                value3 = value4;
                value4 = value7.Name8;
            }
            // END_CITED
                        _ = value12;
                        return value3 + value4;
                    }
                }
            }
            """";

        private const string Source0355 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0355
            {
                internal sealed class Name3 : Exception
                {
                    public Name3(string msg) : base(msg) { }
                }
                internal sealed class Cfg
                {
                    public int Name2 { get; init; } = 20;
                }
                internal static class Holder
                {
                    private static int Name1(object a, int b, IReadOnlyList<int> v5) => Name9(b, v5);
                    internal static int Run(string value1, int[] value2, object value4, IReadOnlyList<int> value5, Cfg value6)
                    {
            // BEGIN_CITED
                    if (string.Equals(value1, "…1", StringComparison.Ordinal))
                        return value2[0];
                    if (string.Equals(value1, "…2", StringComparison.Ordinal))
                    {
                        var value3 = Name1(value4, 0, value5);
                        if (value3 < 0 || value3 > value6.Name2)   // <- MUST-FIRE here
                            throw new Name3("…3");
                        return checked((1 << value3) - 1);
                    }
                    if (string.Equals(value1, "…4", StringComparison.Ordinal))
            // END_CITED
                        {
                            return Name9(0, value5);
                        }
                        return 0;
                    }
            // BEGIN_CITED
            private static int Name9(
                int value7,
                IReadOnlyList<int> value5)
            {
                var value3 = value5[value7];
                if (value3 <= 0)
                {
                    throw new InvalidOperationException(
                        $"…5");
                }
                return value3;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0356 =
            """"
            using System;
            namespace CanonicalCase_0356
            {
                internal sealed class Name1 { }
                internal sealed class Name3 { public int Name8; }
                internal static class Holder
                {
                    private static void Name4(Name1 a) { }
                    private static Exception Name6(string msg) => new InvalidOperationException(msg);
                    private static void Name7(Name1 a, int b, string c) { }
                    private static void Name9(Name1 a, string b) { }
                    private static Name1[] Name10(Name1 a) => [a];
            // BEGIN_CITED
            private static Name1[] Name2(
                Name1 value1,
                string value2,
                Name3 value3)
            {
                Name4(value1);
                var value4 = Name5(value1);
                if (value4.Length == 0)   // <- MUST-FIRE here
                    throw Name6("…1");
                Name7(value4[0], value3.Name8, value2);
                return value4;
            }
            // END_CITED
            // BEGIN_CITED
            private static Name1[] Name5(Name1 value1)
            {
                Name9(value1, "…2");
                var value4 = Name10(value1);
                if (value4.Length == 0)
                    throw Name6("…3");
                return value4;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0357 =
            """"
            using System;
            namespace CanonicalCase_0357
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(string value1) => (string.Equals(value1, "…1", StringComparison.Ordinal) || string.Equals(value1, "…2", StringComparison.Ordinal) || string.Equals(value1, "…3", StringComparison.Ordinal) || string.Equals(value1, "…4", StringComparison.Ordinal) || string.Equals(value1, "…5", StringComparison.Ordinal) || string.Equals(value1, "…6", StringComparison.Ordinal) || string.Equals(value1, "…7", StringComparison.Ordinal) || string.Equals(value1, "…8", StringComparison.Ordinal) || string.Equals(value1, "…9", StringComparison.Ordinal) || string.Equals(value1, "…10", StringComparison.Ordinal) || string.Equals(value1, "…11", StringComparison.Ordinal) || string.Equals(value1, "…12", StringComparison.Ordinal) || string.Equals(value1, "…13", StringComparison.Ordinal) || string.Equals(value1, "…14", StringComparison.Ordinal) || string.Equals(value1, "…15", StringComparison.Ordinal) || string.Equals(value1, "…16", StringComparison.Ordinal) || string.Equals(value1, "…17", StringComparison.Ordinal) || string.Equals(value1, "…18", StringComparison.Ordinal) || string.Equals(value1, "…19", StringComparison.Ordinal));
            private static bool Name2(string value1) => (string.Equals(value1, "…20", StringComparison.Ordinal) || string.Equals(value1, "…8", StringComparison.Ordinal) || string.Equals(value1, "…21", StringComparison.Ordinal) || string.Equals(value1, "…22", StringComparison.Ordinal) || string.Equals(value1, "…23", StringComparison.Ordinal) || string.Equals(value1, "…19", StringComparison.Ordinal));
            private static int Name3(int value2, int value3)
            {
                if (value3 < 0 || value2 < 0 || value3 > value2)   // <- MUST-FIRE here
                    return 0;
                if (value3 > value2 - value3)
                    value3 = value2 - value3;
                var value4 = 1L;
                for (var value5 = 1; value5 <= value3; value5++)
                    value4 = checked(value4 * (value2 - value3 + value5) / value5);
                return (int)value4;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0358 =
            """"
            using System;
            using System.Globalization;
            namespace CanonicalCase_0358
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static float Name1(string value9)
            {
                if (value9.Length != 16 || !string.Equals(value9, value9.ToUpperInvariant(), StringComparison.Ordinal) ||
                    !ulong.TryParse(
                        value9,
                        NumberStyles.AllowHexSpecifier,
                        CultureInfo.InvariantCulture,
                        out var value1))
                {
                    throw new FormatException("…1");
                }
                var value2 = BitConverter.Int64BitsToDouble(unchecked((long)value1));
                var value = (float)value2;
                if (!double.IsFinite(value2) || !float.IsFinite(value))   // <- MUST-FIRE here
                    throw new FormatException("…2");
                return value;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0359 =
            """"
            using System;
            using System.Globalization;
            namespace CanonicalCase_0359
            {
                internal sealed class Name3 { }
                internal static class Holder
                {
                    private static Exception Name1(string msg) => new FormatException(msg);
                    private static string Name4(Name3 x, string k) => k;
            // BEGIN_CITED
            private static float Name2(Name3 value8)
            {
                var value9 = Name4(value8, "…");
                if (value9.Length != 16 || !string.Equals(value9, value9.ToUpperInvariant(), StringComparison.Ordinal) ||
                    !ulong.TryParse(
                        value9,
                        NumberStyles.AllowHexSpecifier,
                        CultureInfo.InvariantCulture,
                        out var value1))
                {
                    throw Name1("…1");
                }
                var value2 = BitConverter.Int64BitsToDouble(unchecked((long)value1));
                var value = (float)value2;
                if (!double.IsFinite(value2) || !float.IsFinite(value))   // <- MUST-FIRE here
                    throw Name1("…2");
                return value;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0360 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0360
            {
                internal enum Name5 { Name6, Other }
                internal sealed class Item1 { public int Name1; public int Name13; }
                internal sealed class Item2 { public int Name2; public int Name3; public int Name4; }
                internal sealed class Info { public int Name10; }
                internal static class Name8 { public static Info Name9(int x) => new(); }
                internal static class Name11 { public static int Name12(int a, int b, int c, out long d) { d = 1L; return a; } }
                internal sealed record Name15(int A, int B, int C, int D, int E);
                internal static class Holder
                {
                    private const string Name14 = "x";
                    private static int Name7(int a, int b, int c, int d) => a + b + c + d;
                    internal static void Run(bool branch, Item1 value1, Item2 value2, Name5 value4, int value5, int value6, int value7, List<Name15> value11)
                    {
                        if (branch)
                        {
                            value11.Add(new Name15(
                                value6,
            // BEGIN_CITED
                    value1.Name1,
                    value2.Name2,
                    value2.Name3,
                    value2.Name4));
            }
            else
            {
                var value3 = value4 == Name5.Name6
                    ? Name7(value5, Name8.Name9(value6).Name10, value7, value1.Name1)
                    : 0;
                var value8 = 1L;
                var value9 = 1;
                string? value10 = null;
                if (value3 > 0)   // <- MUST-FIRE here
                {
                    value9 = Name11.Name12(value3, value1.Name1, value1.Name13, out value8);
                    value10 = value9 < value8 ? Name14 : null;
                }
                value11.Add(new Name15(
                    value6,
            // END_CITED
                                value1.Name1,
                                value2.Name2,
                                value2.Name3,
                                value2.Name4));
                        }
                    }
                }
            }
            """";

        private const string Source0361 =
            """"
            using System;
            namespace CanonicalCase_0361
            {
                internal delegate TResult Name9<in T1, in T2, out TResult>(T1 a, T2 b);
                internal static class Name3 { public static int Name4(int x) => x; }
                internal static class Name6 { public static bool Name7 => true; public static int Name8 => 16; }
                internal static class Name10
                {
                    public static float Name11(float a, float b) => a < b ? a : b;
                    public static float Name12(float a, float b) => a > b ? a : b;
                }
                internal sealed class Res1
                {
                    public int Name5;
                    public bool Name2(int x) => x >= 0;
                }
                internal sealed class Arg2
                {
                    public Res1 Name1(int x) => new();
                }
                internal static class Holder
                {
                    private static void Name13(int k, ReadOnlySpan<float> a, ReadOnlySpan<float> b, bool va, bool vb, Span<float> dst, int n, Span<bool> v, int p, int q) { }
                    internal static bool Run(
                        Arg2 value2,
                        int value3,
                        ReadOnlyMemory<float>?[] value5,
                        int value8,
                        int value12,
                        Delegate? value14,
                        Span<float> value15,
                        Span<bool> value16,
                        int value17,
                        int value18)
                    {
            // BEGIN_CITED
            var value1 = value2.Name1(value3);
            if (!value1.Name2(Name3.Name4(value1.Name5)))
                return false;
            var value4 = value5[0] is { } value6 ? value6.Span : default;
            var value7 = value8 == 2 && value5[1] is { } value9 ? value9.Span : default;
            var value10 = value5[0] is not null;
            var value11 = value8 == 2 && value5[1] is not null;
            if (value8 == 2 && Name6.Name7 && value12 >= Name6.Name8)
            {
                var value13 = value14!.Equals((Name9<float, float, float>)Name10.Name11) ? 1
                    : value14.Equals((Name9<float, float, float>)Name10.Name12) ? 2
                    : 0;
                if (value13 != 0)   // <- MUST-FIRE here
                {
                    Name13(value13, value4, value7, value10, value11, value15, value12, value16, value17, value18);
                    return true;
                }
            }
            // END_CITED
                        return false;
                    }
                }
            }
            """";

        private const string Source0362 =
            """"
            using System;
            namespace CanonicalCase_0362
            {
                internal static class Name1 { public static readonly object Name2 = new(); }
                // MathBlockValue as TryVector / TryScalar read it (MathBlockSpanKernels.cs:77-100 at MB 4eb24e7).
                internal struct InputSlot
                {
                    internal bool Name20;
                    internal int Name21;
                    internal bool Name22;
                    internal float[]? Name23;
                    internal float Name24;
                }
                internal static class Holder
                {
                    // TryArgument, MathBlockSpanKernels.cs:448-454 at MB 4eb24e7.
                    private static bool Name3(in InputSlot slot, out ReadOnlySpan<float> span, out float scalar, out bool isVec)
                    {
                        span = default;
                        scalar = 0f;
                        isVec = Name6(in slot, out span);
                        return isVec || Name7(in slot, out scalar);
                    }
                    private static bool Name6(in InputSlot slot, out ReadOnlySpan<float> span)
                    {
                        if (slot.Name20 && slot.Name21 == 1 && slot.Name22)
                        {
                            span = slot.Name23;
                            return true;
                        }

                        span = default;
                        return false;
                    }
                    private static bool Name7(in InputSlot slot, out float scalar)
                    {
                        if (slot.Name20 && slot.Name21 == 0 && slot.Name22)
                        {
                            scalar = slot.Name24;
                            return true;
                        }

                        scalar = 0f;
                        return false;
                    }
                    private static bool Name4(in InputSlot slot, out float scalar)
                    {
                        return Name7(in slot, out scalar);
                    }
                    private static void Name5(Span<float> dst, int n)
                    {
                        if (dst.Length < n)
                        {
                            throw new ArgumentException("The output span needs " + n + " elements; it has " + dst.Length + ".", nameof(dst));
                        }
                    }
                    internal static bool Run(
                        ReadOnlySpan<InputSlot> value3,
                        int value4,
                        bool value5,
                        object value6,
                        int value13,
                        bool value15,
                        Span<float> value17,
                        out int value1,
                        out bool value2)
                    {
            // BEGIN_CITED
            value1 = 0;
            value2 = false;
            if (value3.Length != value4 || (value5 && !ReferenceEquals(value6, Name1.Name2)))
                return false;
            if (!Name3(in value3[0], out var value7, out var value8, out var value9))
                return false;
            ReadOnlySpan<float> value10 = default;
            var value11 = 0f;
            var value12 = false;
            if (value13 == 2 && !Name3(in value3[1], out value10, out value11, out value12))
                return false;
            var value14 = 0f;
            if (!value15 && !Name4(in value3[value13], out value14))
                return false;
            var value16 = value9 ? value7.Length : value12 ? value10.Length : -1;
            if (value16 <= 0 || (value9 && value12 && value7.Length != value10.Length))   // <- MUST-FIRE here
                return false;
            value1 = value16;
            Name5(value17, value1);
            // END_CITED
                        return true;
                    }
                }
            }
            """";

        private const string Source0363 =
            """"
            using System;
            namespace CanonicalCase_0363
            {
                internal struct Name1 { }
                internal sealed class Name2 { public static readonly Name2 Name3 = new(); }
                internal delegate bool KernelFn(ReadOnlySpan<Name1> a, Span<float> b, Span<bool> c, Name2 d, out int e);
                internal static class Holder
                {
                    private static bool Name4(in Name1 slot, out ReadOnlySpan<float> span, out float scalar, out bool isVec)
                    {
                        span = default;
                        scalar = 0f;
                        isVec = false;
                        return true;
                    }
                    private static bool Name5(in Name1 slot, out float scalar)
                    {
                        scalar = 0f;
                        return true;
                    }
                    private static void Name6(Span<float> dst, int n) { }
                    internal static KernelFn Build(int value6, bool value7)
                    {
            // BEGIN_CITED
            return (ReadOnlySpan<Name1> value1, Span<float> value2, Span<bool> value3, Name2 value4, out int value5) =>
            {
                value5 = 0;
                if (value1.Length != value6 + 1 || (value7 && !ReferenceEquals(value4, Name2.Name3)))
                    return false;
                if (!Name4(in value1[0], out var value8, out var value9, out var value10))
                    return false;
                ReadOnlySpan<float> value11 = default;
                var value12 = 0f;
                var value13 = false;
                if (value6 == 2 && !Name4(in value1[1], out value11, out value12, out value13))
                    return false;
                if (!Name5(in value1[value6], out var value14))
                    return false;
                var value15 = value10 ? value8.Length : value13 ? value11.Length : -1;
                if (value15 <= 0 || (value10 && value13 && value8.Length != value11.Length))   // <- MUST-FIRE here
                    return false;
                value5 = value15;
                Name6(value2, value5);
                if (value3.Length < value5)
                    return false;
                return true;
            };
            // END_CITED
                    }
                }
            }
            """";

        private const string Source0364 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0364
            {
                public sealed class Name2
                {
                    public int Name4, Name5, Name6, Name7, Name8, Name9;
                }
                public sealed class Name25
                {
                    public int Name15;
                    public void Name10() { }
                }
                public sealed class Name26 { }
                public sealed class Name29 { public int Name18; public int Name20; }
                internal static class Name13 { public static int Name14(int x) => x; }
                internal static class Name16
                {
                    public static void Name17(int a, int b) { }
                    public static void Name19(int a, int b) { }
                }
                internal static class Name22
                {
                    public static int Name23(int x) => x;
                    public static Name26 Name24(int x) => new();
                    public static void Name27(int x) { }
                }
                internal static class Name11
                {
                    private static void Name3(int v, string p, string m) { }
                    internal static void Name21(Name2 value1, int info)
                    {
                        ArgumentNullException.ThrowIfNull(value1);
                    }
            // BEGIN_CITED
            internal static void Name1(Name2 value1)
            {
                ArgumentNullException.ThrowIfNull(value1);   // <- MUST-FIRE here
                Name3(value1.Name4, nameof(Name2.Name4), "…1");
                Name3(value1.Name5, nameof(Name2.Name5), "…2");
                Name3(value1.Name6, nameof(Name2.Name6), "…2");
                Name3(value1.Name7, nameof(Name2.Name7), "…1");
                Name3(value1.Name8, nameof(Name2.Name8), "…3");
                if (value1.Name9 < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Name2.Name9));
                }
            }
            // END_CITED
                }
                public static class Callers
                {
                    private static readonly int value12 = 1;
                    private static readonly int value13 = 2;
                    private static int Name26(int a, int b, Name2 c, Name25 d, bool value14) => 0;
                    private static Name26 Name28(int a, int b, int c, Name2 d, Name25 e) => new();
                    public static Name26 PublicEntry(Name2 opts, Name25 dom, string s, IReadOnlyList<Name29> a, IReadOnlyList<Name29> b, IReadOnlyList<Name29> c)
                    {
                        ArgumentNullException.ThrowIfNull(opts);
                        return Name27(opts, dom, s, a, b, c);
                    }
            // BEGIN_CITED
            internal static Name26 Name27(Name2 value1, Name25 value2, string value3, IReadOnlyList<Name29> value4, IReadOnlyList<Name29> value5, IReadOnlyList<Name29> value6)
            {
                ArgumentNullException.ThrowIfNull(value2);
                value2.Name10();
                Name11.Name1(value1);
                ArgumentException.ThrowIfNullOrWhiteSpace(value3);
                ArgumentNullException.ThrowIfNull(value4);
                ArgumentNullException.ThrowIfNull(value5);
                ArgumentNullException.ThrowIfNull(value6);
                if (value5.Count != value4.Count || value6.Count != value4.Count)
                    throw new ArgumentException("…4", nameof(value5));
                var value7 = Name13.Name14(value2.Name15);
                foreach (var value8 in value4)
                    Name16.Name17(value8.Name18, value2.Name15);
                foreach (var value9 in value5)
                    Name16.Name19(value9.Name20, value2.Name15);
                Name11.Name21(value1, Name22.Name23(value1.Name9));
                return Name22.Name24(value7);
            }
            // END_CITED
            // BEGIN_CITED
            internal static Name26 Name31(
                Name2 value1,
                Name25 value2)
            {
                Name11.Name1(value1);
                var value11 = Name26(value12, value13, value1, value2, value14: true);
                Name22.Name27(value1.Name9);
                Name11.Name21(value1, Name22.Name23(value1.Name9));
                return Name28(value12, value13, value11, value1, value2);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0365 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0365
            {
                public sealed class Name2 { public int Name5; public int Name21; }
                public sealed class Name3
                {
                    public int Name6;
                    public int Name13;
                    public void Name7() { }
                }
                public sealed class Name15 { }
                public sealed class Name17 { public int Name16; public int Name18; }
                internal static class Name11 { public static int Name12(int x) => x; }
                internal static class Name14
                {
                    public static void Name15(int a, int b) { }
                    public static void Name17(int a, int b) { }
                }
                internal static class Name19
                {
                    public static Name3 Name20(int x) => new();
                    public static Name15 Name22(int x) => new();
                    public static void Name25(int x) { }
                }
                internal static class Name8
                {
                    private static void Name4(int a, int b, string c, string d) { }
                    internal static void Name9(Name2 value1)
                    {
                        ArgumentNullException.ThrowIfNull(value1);
                    }
            // BEGIN_CITED
            internal static void Name1(Name2 value1, Name3 value2)
            {
                ArgumentNullException.ThrowIfNull(value1);   // <- MUST-FIRE here
                Name4(
                    value1.Name5,
                    value2.Name6,
                    nameof(Name2.Name5),
                    "…");
            }
            // END_CITED
                }
                public static class Callers
                {
                    private static readonly int value13 = 1;
                    private static readonly int value14 = 2;
                    private static int Name24(int a, int b, Name2 c, Name3 d, bool value15) => 0;
                    private static Name15 Name26(int a, int b, int c, Name2 d, Name3 e) => new();
                    public static Name15 PublicEntry(Name2 opts, Name3 dom, string s, IReadOnlyList<Name17> a, IReadOnlyList<Name17> b, IReadOnlyList<Name17> c)
                    {
                        ArgumentNullException.ThrowIfNull(opts);
                        return Name16(opts, dom, s, a, b, c);
                    }
            // BEGIN_CITED
            internal static Name15 Name16(Name2 value1, Name3 value3, string value4, IReadOnlyList<Name17> value5, IReadOnlyList<Name17> value6, IReadOnlyList<Name17> value7)
            {
                ArgumentNullException.ThrowIfNull(value3);
                value3.Name7();
                Name8.Name9(value1);
                ArgumentException.ThrowIfNullOrWhiteSpace(value4);
                ArgumentNullException.ThrowIfNull(value5);
                ArgumentNullException.ThrowIfNull(value6);
                ArgumentNullException.ThrowIfNull(value7);
                if (value6.Count != value5.Count || value7.Count != value5.Count)
                    throw new ArgumentException("…1", nameof(value6));
                var value8 = Name11.Name12(value3.Name13);
                foreach (var value9 in value5)
                    Name14.Name15(value9.Name16, value3.Name13);
                foreach (var value10 in value6)
                    Name14.Name17(value10.Name18, value3.Name13);
                Name8.Name1(value1, Name19.Name20(value1.Name21));
                return Name19.Name22(value8);
            }
            // END_CITED
            // BEGIN_CITED
            internal static Name15 Name23(
                Name2 value1,
                Name3 value3)
            {
                Name8.Name9(value1);
                var value12 = Name24(value13, value14, value1, value3, value15: true);
                Name19.Name25(value1.Name21);
                Name8.Name1(value1, Name19.Name20(value1.Name21));
                return Name26(value13, value14, value12, value1, value3);
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-0352")]
        public Task CC0352Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0352",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0352);

        [Fact(DisplayName = "CC-0353")]
        public Task CC0353Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0353",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2LoopInvariant,
                Source0353);

        [Fact(DisplayName = "CC-0354")]
        public Task CC0354Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0354",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2LoopInvariant,
                Source0354);

        [Fact(DisplayName = "CC-0355")]
        public Task CC0355Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0355",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source0355);

        [Fact(DisplayName = "CC-0356")]
        public Task CC0356Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0356",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source0356);

        [Fact(DisplayName = "CC-0357")]
        public Task CC0357Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0357",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source0357);

        [Fact(DisplayName = "CC-0358")]
        public Task CC0358Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0358",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source0358);

        [Fact(DisplayName = "CC-0359")]
        public Task CC0359Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0359",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1Redundant,
                Source0359);

        [Fact(DisplayName = "CC-0360")]
        public Task CC0360Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0360",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0360);

        [Fact(DisplayName = "CC-0361")]
        public Task CC0361Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0361",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0361);

        [Fact(DisplayName = "CC-0362")]
        public Task CC0362Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0362",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0362);

        [Fact(DisplayName = "CC-0363")]
        public Task CC0363Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0363",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source0363);

        [Fact(DisplayName = "CC-0364")]
        public Task CC0364Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0364",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2Duplicated,
                Source0364,
                isPackable: true);

        [Fact(DisplayName = "CC-0365")]
        public Task CC0365Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0365",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2Duplicated,
                Source0365,
                isPackable: true);
    }
}
