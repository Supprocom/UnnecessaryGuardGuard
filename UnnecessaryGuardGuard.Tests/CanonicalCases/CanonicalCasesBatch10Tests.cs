using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch10Tests
    {
        private const string Source0401 =
            """"
            namespace CanonicalCase_0401
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(string value)
            {
                for (var value1 = 0; value1 < value.Length; value1++)
                    if (value[value1] is not (' ' or '\t' or '\r' or '\n'))   // <- MUST-NOT-FIRE here
                        return false;
                return true;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0402 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0402
            {
                internal sealed class Name2
                {
                    public bool Name3;
                    public int[] Name4 = [];
                    public string Name6 = string.Empty;
                }
                internal static class Holder
                {
                    private static Exception Name5(string msg) => new InvalidOperationException(msg);
            // BEGIN_CITED
            private static void Name1(
                IReadOnlyList<Name2> value1,
                params string[] value2)
            {
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    var value4 = value1[value3];
                    if (value4.Name3)
                        continue;
                    if (value4.Name4.Length != 0)
                        throw Name5("…1");
                    var value5 = false;
                    for (var value6 = 0; value6 < value2.Length; value6++)
                    {
                        if (!string.Equals(value4.Name6, value2[value6], StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            continue;
                        value5 = true;
                        break;
                    }
                    if (!value5)
                        throw Name5("…2");
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0403 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0403
            {
                internal sealed class Name2 { }
                internal sealed class Name3 { public object? Name5; public object? Name6; }
                internal static class Holder
                {
                    private static readonly List<Name3> Name4 = [];
            // BEGIN_CITED
            internal static bool Name1(Name2 value1, out Name3 value2, out bool value3)
            {
                var value4 = Name4;
                for (var value5 = 0; value5 < value4.Count; value5++)
                {
                    var value6 = ReferenceEquals(value4[value5].Name5, value1);
                    if (!value6 && !ReferenceEquals(value4[value5].Name6, value1))   // <- MUST-NOT-FIRE here
                        continue;
                    value2 = value4[value5];
                    value3 = !value6;
                    return true;
                }
                value2 = null!;
                value3 = false;
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0404 =
            """"
            using System;
            namespace CanonicalCase_0404
            {
                internal static class Name2
                {
                    public static bool IsNaN(double x) => double.IsNaN(x);
                    public static double Abs(double x) => Math.Abs(x);
                    public static double Name8(double x, int n) => Math.ScaleB(x, n);
                }
                internal static class Name3
                {
                    public static double Name4() => double.NaN;
                    public static double PositiveInfinity() => double.PositiveInfinity;
                }
                internal static class Holder
                {
                    private const double Name6 = 0.693147180369123816490d;
                    private const double Name7 = 1.90821492927058770002e-10d;
                    private static double Name5(double x) => Math.Round(x);
            // BEGIN_CITED
            public static double Name1(double value)
            {
                if (Name2.IsNaN(value))
                    return Name3.Name4();
                if (value > 709.782712893383973096d)
                    return Name3.PositiveInfinity();
                if (value < -38.816242111356935d)   // <- MUST-NOT-FIRE here
                    return -1d;
                if (Name2.Abs(value) < 5.5511151231257827e-17d)
                    return value;
                var value1 = Name5(value);
                var value2 = (int)value1;
                var value3 = value;
                var value4 = 0d;
                if (value2 != 0)
                {
                    var value5 = value - value1 * Name6;
                    var value6 = value1 * Name7;
                    value3 = value5 - value6;
                    value4 = (value5 - value3) - value6;
                }
                var value7 = 0.5d * value3;
                var value8 = value3 * value7;
                var value9 = 1d + value8 * (-3.33333333333331316428e-02d + value8 * (1.58730158725481460165e-03d + value8 * (-7.93650757867487942473e-05d
                    + value8 * (4.00821782732936239552e-06d + value8 * -2.01099218183624371326e-07d))));
                var value10 = 3d - value9 * value7;
                var value11 = value8 * ((value9 - value10) / (6d - value3 * value10));
                if (value2 == 0)
                    return value3 - (value3 * value11 - value8);
                value11 = (value3 * (value11 - value4) - value4) - value8;
                if (value2 == -1)
                    return 0.5d * (value3 - value11) - 0.5d;
                if (value2 == 1)
                    return value3 < -0.25d ? -2d * (value11 - (value3 + 0.5d)) : 1d + 2d * (value3 - value11);
                if (value2 <= -2 || value2 > 56)
                    return Name2.Name8(1d - (value11 - value3), value2) - 1d;
                if (value2 < 20)
                {
                    var value12 = 1d - Name2.Name8(1d, -value2);
            // END_CITED
                        return value12;
                    }
                    return value11;
                }
                }
            }
            """";

        private const string Source0405 =
            """"
            using System;
            namespace CanonicalCase_0405
            {
                internal static class Holder
                {
            // BEGIN_CITED
            public static int Name1(ulong value1)
            {
                int value2 = 0;
                if ((value1 >> 32) == 0UL) { value2 += 32; value1 <<= 32; }
                if ((value1 >> 48) == 0UL) { value2 += 16; value1 <<= 16; }
                if ((value1 >> 56) == 0UL) { value2 += 8; value1 <<= 8; }
                if ((value1 >> 60) == 0UL) { value2 += 4; value1 <<= 4; }   // <- MUST-NOT-FIRE here
                if ((value1 >> 62) == 0UL) { value2 += 2; value1 <<= 2; }
                if ((value1 >> 63) == 0UL) { value2 += 1; }
                return value2;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0406 =
            """"
            using System;
            namespace CanonicalCase_0406
            {
                internal static class Holder
                {
            // BEGIN_CITED
            public static int Name1(ulong value1)
            {
                int value2 = 0;
                if ((value1 >> 32) == 0UL) { value2 += 32; value1 <<= 32; }
                if ((value1 >> 48) == 0UL) { value2 += 16; value1 <<= 16; }
                if ((value1 >> 56) == 0UL) { value2 += 8; value1 <<= 8; }
                if ((value1 >> 60) == 0UL) { value2 += 4; value1 <<= 4; }
                if ((value1 >> 62) == 0UL) { value2 += 2; value1 <<= 2; }   // <- MUST-NOT-FIRE here
                if ((value1 >> 63) == 0UL) { value2 += 1; }
                return value2;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0407 =
            """"
            using System;
            namespace CanonicalCase_0407
            {
                internal enum Name6 { Name7, Name8, Name9, Name10, Name11, Name12, Name13, Other }
                internal readonly record struct Name1(int Rows, int Cols);
                internal sealed class Inner4 { public Name6 Name5; }
                internal sealed class Name3 { public Inner4 Name4 = new(); }
                internal static class Holder
                {
                    private static int Name14(int a, int b) => a;
            // BEGIN_CITED
            private static Name1 Name2(
                Name3 value1,
                int value2,
                int value3,
                int value4)
            {
                if (value3 < 0 || value4 < 0)
                    throw new InvalidOperationException($"…1");
                switch (value1.Name4.Name5)
                {
                    case Name6.Name7:
                    case Name6.Name8:
                    case Name6.Name9:
                    case Name6.Name10:
                    case Name6.Name11:
                        return new Name1(value3 == 0 ? value2 : value3, value4);
                    case Name6.Name12:
                    case Name6.Name13:
                        if (value3 == 0 && value4 == 0)
                            return new Name1(value2, value2);
                        if (value3 == 0)
                            value3 = Name14(value2, value4);
                        if (value4 == 0)
                            value4 = Name14(value2, value3);
                        return new Name1(value3, value4);
                    default:   // <- MUST-NOT-FIRE here
                        return new Name1(value3, value4);
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0408 =
            """"
            using System;
            namespace CanonicalCase_0408
            {
                internal static class Holder
                {
                    private const int Name2 = 0;
                    private static long Name3(long[] a, int b, int c) => 0L;
                    private static bool Name4(long[] a, int b, int c) => false;
            // BEGIN_CITED
            private static float Name1(long[] value, int value1, int value2, bool value3)
            {
                var value4 = value2;
                while (value4 >= value1 && value[value4] == 0L)
                    value4--;
                if (value4 < value1)
                    return 0f;
                var value5 = 31;
                while (((value[value4] >> value5) & 1L) == 0L)
                    value5--;
                var value6 = Name2 + 32 * value4 + value5;
                var value7 = value6 - 23 < -149 ? -149 : value6 - 23;
                var value8 = value6 - value7 + 1;
                var value9 = value8 > 0 ? Name3(value, value7, value8) : 0L;
                var value10 = Name3(value, value7 - 1, 1) != 0L;
                var value11 = value3 || Name4(value, value1, value7 - 1);
                if (value10 && (value11 || (value9 & 1L) != 0L))
                    value9++;
                if (value9 == 1L << 24)
                {
                    value9 = 1L << 23;
                    value7++;
                }
                if (value9 >= 1L << 23)
                {
                    var value12 = value7 + 150;
                    if (value12 >= 255)   // <- MUST-NOT-FIRE here
                        return float.PositiveInfinity;
                    return BitConverter.Int32BitsToSingle((value12 << 23) | (int)(value9 - (1L << 23)));
                }
                return BitConverter.Int32BitsToSingle((int)value9);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0409 =
            """"
            namespace CanonicalCase_0409
            {
                internal static class Holder
                {
                    private const int Name2 = 0;
            // BEGIN_CITED
            private static bool Name1(long[] value, int value1, int value2)
            {
                var value3 = value2 - Name2;
                var value4 = value3 >> 5;
                var value5 = value3 & 31;
                if ((value[value4] & ((1L << value5) - 1L)) != 0L)
                    return true;
                for (var value6 = value1; value6 < value4; value6++)
                    if (value[value6] != 0L)   // <- MUST-NOT-FIRE here
                        return true;
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0410 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0410
            {
                internal enum Name5 { Name6, Name7, Name14, Other }
                internal enum Name13 { Name14, Other }
                internal sealed class Name1
                {
                    public Name5 Name4;
                    public int Name8;
                    public int Name9;
                    public Name1(Name5 k, int u) { Name4 = k; Name9 = u; }
                }
                internal sealed class Spec4
                {
                    public int Name3;
                    public Name1 Name10(Name1[] arr) => new(Name5.Name6, 0);
                }
                internal static class Name11
                {
                    public static void Name12(Name1 a, Name5 b) { }
                }
                internal sealed class Holder
                {
                    private readonly Spec4 value4 = new();
                    private readonly bool[] value8 = [];
                    private Name13 value10;
            // BEGIN_CITED
            private Name1 Name2(IReadOnlyList<Name1> value1, out int value2)
            {
                var value3 = new Name1[value4.Name3];
                value2 = 0;
                var value5 = true;
                for (var value6 = 0; value6 < value4.Name3; value6++)
                {
                    var value7 = value1[value6];
                    if (!value8[value6])
                    {
                        value3[value6] = value7;
                        continue;
                    }
                    if (value7.Name4 is not (Name5.Name6 or Name5.Name7))
                        throw new InvalidOperationException($"…1");
                    if (value7.Name8 > 0)
                    {
                        if (value2 == 0)
                            value2 = value7.Name8;
                        else if (value2 != value7.Name8)   // <- MUST-NOT-FIRE here
                            value5 = false;
                    }
                    value3[value6] = new Name1(value7.Name4, value7.Name9);
                }
                if (!value5)
                    value2 = 0;
                var value9 = value4.Name10(value3);
                Name11.Name12(
                    value9,
                    value10 == Name13.Name14 ? Name5.Name14 : Name5.Name6);
                return value9;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0411 =
            """"
            using System;
            namespace CanonicalCase_0411
            {
                internal enum Name3 { Name4, Boolean, Name5, Name6, Name8, Name9, Name10, Name11, Name12, Name13, Name14 }
                internal sealed class Name2 { public int[] Name7 = []; }
                internal static class Holder
                {
            // BEGIN_CITED
            private static int Name1(
                Name2 value1,
                Name3 value2) => value2 switch
                {
                    Name3.Name4 or
                    Name3.Boolean or
                    Name3.Name5 => 1,
                    Name3.Name6 => Math.Max(0, value1.Name7.Length - 2),
                    Name3.Name8 or
                    Name3.Name9 or
                    Name3.Name10 or
                    Name3.Name11 or
                    Name3.Name12 or
                    Name3.Name13 or
                    Name3.Name14 => Math.Max(0, value1.Name7.Length - 1),
                    _ => 0   // <- MUST-FIRE here
                };
            // END_CITED
                }
            }
            """";

        private const string Source0412 =
            """"
            namespace CanonicalCase_0412
            {
                internal sealed class Holder
                {
                    private int value1;
            // BEGIN_CITED
            private bool Name1(char value)
            {
                if (value == '?')
                {
                    value1 = 1;
                    return false;
                }
                if (value == '>' && value1 == 1)   // <- MUST-NOT-FIRE here
                {
                    value1 = 0;
                    return true;
                }
                value1 = 0;
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0413 =
            """"
            using System;
            namespace CanonicalCase_0413
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static float Name1(float value, long value1)
            {
                if (value1 == 0)   // <- MUST-NOT-FIRE here
                    return 1f;
                var value2 = value1 < 0;
                var value3 = value2 ? unchecked((ulong)(-(value1 + 1)) + 1ul) : (ulong)value1;
                var value4 = value;
                var value5 = 1f;
                while (value3 != 0ul)
                {
                    if ((value3 & 1ul) != 0ul)
                        value5 *= value4;
                    value3 >>= 1;
                    if (value3 != 0ul)
                        value4 *= value4;
                }
                return value2 ? 1f / value5 : value5;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0414 =
            """"
            namespace CanonicalCase_0414
            {
                internal struct Name2
                {
                    public int value13;
                    public int value10;
                }
                internal static unsafe class Holder
                {
                    private const int Name3 = -1, Name4 = -2, Name6 = 0;
                    private static void Clear(Name2* p, int v) { }
                    private static int Name5(int* a, int b, Name2* c, int d, Name2* e, int f, int g) => 0;
            // BEGIN_CITED
            private static int Name1(
                int* value1,
                Name2* value2,
                int value3,
                Name2* value4)
            {
                int value5 = value1[2];
                int value6 = value1[3];
                int value7 = value1[4];
                int value8 = 5;
                int value9 = value1[value8 + 2 + value1[value8 + 1]];
                if (value3 != value9 + 2 - value5)
                    return Name3;
                int value10 = 0;
                int value11 = 1;
                for (int value12 = 0; value12 < value9; value12++)
                {
                    if (((value7 >> value12) & 1) == 0)   // <- MUST-NOT-FIRE here
                        continue;
                    int value13 = value2[value12].value13;
                    if (value13 != 4 && value13 != 11)
                        return Name4;
                    int value14 = value2[value12].value10;
                    if (value14 > 0)
                    {
                        if (value10 == 0)
                            value10 = value14;
                        else if (value10 != value14)
                            value11 = 0;
                    }
                }
                if (value11 == 0)
                    value10 = 0;
                Name2 value15;
                Clear(&value15, 0);
                int value16 = Name5(value1, value8, value2, value9, &value15, 2, value7);
                if (value16 != Name6)
                    return value16;
                int value17 = 1;
                if (value6 != 0)
            // END_CITED
                        return value17;
                    return 0;
                }
                }
            }
            """";

        private const string Source0415 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0415
            {
                internal static class ListExt0415
                {
                    extension<T>(List<T> list)
                    {
                        public void Name2(int index) => list.RemoveAt(index);
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static float[] Name1(IReadOnlyList<float> value1, bool value2)
            {
                var value3 = new List<int>();
                for (var value4 = 0; value4 < value1.Count; value4++)
                {
                    value3.Add(value4);
                    while (value3.Count >= 3)
                    {
                        var value5 = value3[^3];
                        var value6 = value3[^2];
                        var value7 = value3[^1];
                        var value8 = (value1[value6] - value1[value5]) / (value6 - value5);
                        var value9 = (value1[value7] - value1[value6]) / (value7 - value6);
                        if (value2 ? value8 >= value9 : value8 <= value9)   // <- MUST-NOT-FIRE here
                            break;
                        value3.Name2(value3.Count - 2);
                    }
                }
                var value10 = new float[value1.Count];
                for (var value11 = 1; value11 < value3.Count; value11++)
                {
                    var value12 = value3[value11 - 1];
                    var value13 = value3[value11];
                    for (var value4 = value12; value4 <= value13; value4++)
                    {
                        var value14 = (float)(value4 - value12) / (value13 - value12);
                        value10[value4] = value1[value12] * (1f - value14) + value1[value13] * value14;
                    }
                }
                return value10;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0416 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0416
            {
                internal static class Name2
                {
                    public static int[] Name3(int n) => new int[n];
                    public static int[] Name4(int[] a) => (int[])a.Clone();
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static IEnumerable<int[]> Name1(int value1, int value2)
            {
                var value3 = Name2.Name3(value2);
                while (true)
                {
                    yield return Name2.Name4(value3);
                    var value4 = value2 - 1;
                    while (value4 >= 0 && value3[value4] == value1 - value2 + value4)
                        value4--;
                    if (value4 < 0)   // <- MUST-NOT-FIRE here
                        yield break;
                    value3[value4]++;
                    for (var value5 = value4 + 1; value5 < value2; value5++)
                        value3[value5] = value3[value5 - 1] + 1;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0417 =
            """"
            using System;
            namespace CanonicalCase_0417
            {
                internal static class Holder
                {
                    private static float Name2(long a, int b) => 0f;
            // BEGIN_CITED
            internal static float Name1(long value1, int value2)
            {
                if (value2 < 0 || value2 > value1)
                    return 0f;
                value2 = (int)Math.Min(value2, value1 - value2);
                if (value2 >= 600)
                    return float.PositiveInfinity;
                var value3 = 1f;
                for (var value4 = 1; value4 <= value2; value4++)
                {
                    value3 = value3 * (float)(value1 - value2 + value4) / value4;
                    if (float.IsInfinity(value3))   // <- MUST-NOT-FIRE here
                        break;
                }
                if (float.IsPositiveInfinity(value3))
                    return Name2(value1, value2);
                return value3;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0418 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0418
            {
                internal readonly struct Name1 { }
                internal readonly struct Name3 { public float Name7 => 0f; public float Name8 => 0f; }
                internal static class Name10
                {
                    public static int[] Name11(IReadOnlyList<Name3> pts, object cmp) => [];
                }
                internal static class Holder
                {
                    private static readonly object Name12 = new();
                    private static bool Name6(Name3 a, Name3 b, Name3 c, out Name3 center, out float r2) { center = default; r2 = 1f; return true; }
                    private static void Name9(List<(int Name4, int Name5)> edges, int a, int b) { }
            // BEGIN_CITED
            internal static Name1[] Name2(IReadOnlyList<Name3> value1)
            {
                var value2 = new List<(int Name4, int Name5)>();
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    for (var value4 = value3 + 1; value4 < value1.Count; value4++)
                    {
                        for (var value5 = value4 + 1; value5 < value1.Count; value5++)
                        {
                            if (!Name6(value1[value3], value1[value4], value1[value5], out var value6, out var value7))
                                continue;
                            var value8 = true;
                            for (var value9 = 0; value9 < value1.Count; value9++)
                            {
                                if (value9 == value3 || value9 == value4 || value9 == value5)
                                    continue;
                                var value10 = value1[value9].Name7 - value6.Name7;
                                var value11 = value1[value9].Name8 - value6.Name8;
                                if (value10 * value10 + value11 * value11 < value7)   // <- MUST-NOT-FIRE here
                                {
                                    value8 = false;
                                    break;
                                }
                            }
                            if (!value8)
                                continue;
                            Name9(value2, value3, value4);
                            Name9(value2, value3, value5);
                            Name9(value2, value4, value5);
                        }
                    }
                }
                if (value2.Count == 0 && value1.Count > 1)
                {
                    var value12 = Name10.Name11(value1, Name12);
                    for (var value9 = 1; value9 < value12.Length; value9++)
                        Name9(value2, value12[value9 - 1], value12[value9]);
                }
            // END_CITED
                    return [];
                }
                }
            }
            """";

        private const string Source0419 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0419
            {
                internal readonly struct Name1 { }
                internal readonly struct Name3 { public float Name7 => 0f; public float Name8 => 0f; }
                internal static class Name10
                {
                    public static int[] Name11(IReadOnlyList<Name3> pts, object cmp) => [];
                }
                internal static class Holder
                {
                    private static readonly object Name12 = new();
                    private static bool Name6(Name3 a, Name3 b, Name3 c, out Name3 center, out float r2) { center = default; r2 = 1f; return true; }
                    private static void Name9(List<(int Name4, int Name5)> edges, int a, int b) { }
            // BEGIN_CITED
            internal static Name1[] Name2(IReadOnlyList<Name3> value1)
            {
                var value2 = new List<(int Name4, int Name5)>();
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    for (var value4 = value3 + 1; value4 < value1.Count; value4++)
                    {
                        for (var value5 = value4 + 1; value5 < value1.Count; value5++)
                        {
                            if (!Name6(value1[value3], value1[value4], value1[value5], out var value6, out var value7))
                                continue;
                            var value8 = true;
                            for (var value9 = 0; value9 < value1.Count; value9++)
                            {
                                if (value9 == value3 || value9 == value4 || value9 == value5)
                                    continue;
                                var value10 = value1[value9].Name7 - value6.Name7;
                                var value11 = value1[value9].Name8 - value6.Name8;
                                if (value10 * value10 + value11 * value11 < value7)
                                {
                                    value8 = false;
                                    break;
                                }
                            }
                            if (!value8)   // <- MUST-NOT-FIRE here
                                continue;
                            Name9(value2, value3, value4);
                            Name9(value2, value3, value5);
                            Name9(value2, value4, value5);
                        }
                    }
                }
                if (value2.Count == 0 && value1.Count > 1)
                {
                    var value12 = Name10.Name11(value1, Name12);
                    for (var value9 = 1; value9 < value12.Length; value9++)
                        Name9(value2, value12[value9 - 1], value12[value9]);
                }
            // END_CITED
                    return [];
                }
                }
            }
            """";

        private const string Source0420 =
            """"
            using System;
            namespace CanonicalCase_0420
            {
                internal sealed class Name2
                {
                    public int Name3;
                    public float this[int r, int c] => 0f;
                }
                internal static class Name4
                {
                    public static float[] Name5(float v, int n) => new float[n];
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        public const float PositiveInfinity = float.PositiveInfinity;
                        public static int Name6(uint v) => 0;
                        public static bool IsFinite(float v) => float.IsFinite(v);
                    }
            // BEGIN_CITED
            public static float[] Name1(Name2 value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value2 = value1.Name3;
                var value3 = 1 << value2;
                var value4 = Name4.Name5(Math.PositiveInfinity, value3);
                var value5 = new int[value3];
                var value6 = new int[value3];
                value4[0] = 0f;
                for (var value7 = 0; value7 < value3; value7++)
                {
                    var value8 = Math.Name6((uint)value7);
                    if (value8 >= value2 || !Math.IsFinite(value4[value7]))
                        continue;
                    for (var value9 = 0; value9 < value2; value9++)
                    {
                        if ((value7 & (1 << value9)) != 0)   // <- MUST-NOT-FIRE here
                            continue;
                        var value10 = value7 | (1 << value9);
                        var value11 = value4[value7] + value1[value8, value9];
                        if (value11 >= value4[value10])
                            continue;
                        value4[value10] = value11;
                        value5[value10] = value7;
                        value6[value10] = value9;
                    }
                }
                var value12 = new float[value2];
                var value13 = value3 - 1;
                for (var value8 = value2 - 1; value8 >= 0; value8--)
                {
                    value12[value8] = value6[value13];
                    value13 = value5[value13];
                }
                return value12;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0421 =
            """"
            using System;
            namespace CanonicalCase_0421
            {
                internal sealed class Name2
                {
                    public int Name3;
                    public float this[int r, int c] => 0f;
                }
                internal static class Name4
                {
                    public static float[] Name5(float v, int n) => new float[n];
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        public const float PositiveInfinity = float.PositiveInfinity;
                        public static int Name6(uint v) => 0;
                        public static bool IsFinite(float v) => float.IsFinite(v);
                    }
            // BEGIN_CITED
            public static float[] Name1(Name2 value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value2 = value1.Name3;
                var value3 = 1 << value2;
                var value4 = Name4.Name5(Math.PositiveInfinity, value3);
                var value5 = new int[value3];
                var value6 = new int[value3];
                value4[0] = 0f;
                for (var value7 = 0; value7 < value3; value7++)
                {
                    var value8 = Math.Name6((uint)value7);
                    if (value8 >= value2 || !Math.IsFinite(value4[value7]))
                        continue;
                    for (var value9 = 0; value9 < value2; value9++)
                    {
                        if ((value7 & (1 << value9)) != 0)
                            continue;
                        var value10 = value7 | (1 << value9);
                        var value11 = value4[value7] + value1[value8, value9];
                        if (value11 >= value4[value10])   // <- MUST-NOT-FIRE here
                            continue;
                        value4[value10] = value11;
                        value5[value10] = value7;
                        value6[value10] = value9;
                    }
                }
                var value12 = new float[value2];
                var value13 = value3 - 1;
                for (var value8 = value2 - 1; value8 >= 0; value8--)
                {
                    value12[value8] = value6[value13];
                    value13 = value5[value13];
                }
                return value12;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0422 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0422
            {
                internal sealed class NotSupportedException : System.NotSupportedException
                {
                    public NotSupportedException(string msg, string code) : base(msg) { _ = code; }
                }
                internal enum Name3 { A }
                internal enum Name10 { Name11, Other }
                internal sealed class Inner0422 { public Name3 Name5; }
                internal sealed class Name2
                {
                    public Inner0422 Name4 = new();
                    public Name10 Name5;
                    public string? Name12;
                }
                internal static class Name8
                {
                    public static T[] Name9<T>(List<T> l) => l.ToArray();
                    public static void Name16<T>(T[] arr, Comparison<T> cmp) => Array.Sort(arr, cmp);
                }
                internal static class Name14
                {
                    public static readonly IReadOnlyList<string> Name15 = [];
                }
                internal static class StrCmpExt0422
                {
                    extension(StringComparer c)
                    {
                        public int Name17(string a, string b) => c.Compare(a, b);
                    }
                }
                internal static class Holder
                {
                    private static bool Name6(Name3 k) => true;
                    private static bool Name7(List<Name3> l, Name3 k) => l.Contains(k);
                    private static bool Name13(IReadOnlyList<string> l, string s) => false;
            // BEGIN_CITED
            internal static void Name1(IReadOnlyList<Name2> value1)
            {
                var value2 = new List<Name3>();
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    var value4 = value1[value3].Name4.Name5;
                    if (!Name6(value4) && !Name7(value2, value4))
                        value2.Add(value4);
                }
                var value5 = Name8.Name9(value2);
                if (value5.Length != 0)
                {
                    throw new NotSupportedException(
                        $"…1", "…2");
                }
                var value6 = new List<string>();
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    var value7 = value1[value3];
                    if (value7.Name5 != Name10.Name11)   // <- MUST-NOT-FIRE here
                        continue;
                    var value8 = value7.Name12!;
                    if (!Name13(Name14.Name15, value8) &&
                        !Name13(value6, value8))
                    {
                        value6.Add(value8);
                    }
                }
                var value9 = Name8.Name9(value6);
                Name8.Name16(
                    value9,
                    (value10, value11) => StringComparer.Ordinal.Name17(value10, value11));
                if (value9.Length != 0)
                    throw new NotSupportedException($"…3", "…4");
            }
            // END_CITED
                }
            }
            """";

        private const string Source0423 =
            """"
            using System;
            namespace CanonicalCase_0423
            {
                internal sealed class Name2
                {
                    public int Name3;
                    public float[] ToArray() => [];
                }
                internal static class Name4
                {
                    public static float Name5(float a, float b) => MathF.Atan2(a, b);
                    public static float Name6(float a) => MathF.Cos(a);
                    public static float Name7(float a) => MathF.Sin(a);
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal static float[] Name1(Name2 value1, int value2, out bool value3)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value4 = value1.Name3;
                var value5 = value1.ToArray();
                var value6 = (long)value2 * value4 * value4;
                value3 = false;
                for (var value7 = 0L; ; value7++)
                {
                    var value8 = 0;
                    var value9 = 0;
                    var value10 = 0f;
                    for (var value11 = 0; value11 < value4; value11++)
                    {
                        for (var value12 = value11 + 1; value12 < value4; value12++)
                        {
                            var value13 = Math.Abs(value5[value11 * value4 + value12]);
                            if (value13 <= value10)
                                continue;
                            value10 = value13;
                            value8 = value11;
                            value9 = value12;
                        }
                    }
                    if (value10 == 0f)   // <- MUST-NOT-FIRE here
                    {
                        value3 = true;
                        break;
                    }
                    if (value7 >= value6)
                        break;
                    var value14 = 0.5f * Name4.Name5(
                        2f * value5[value8 * value4 + value9],
                        value5[value9 * value4 + value9] - value5[value8 * value4 + value8]);
                    var value15 = Name4.Name6(value14);
                    var value16 = Name4.Name7(value14);
                    var value17 = value5[value8 * value4 + value8];
                    var value18 = value5[value9 * value4 + value9];
                    var value19 = value5[value8 * value4 + value9];
                    value5[value8 * value4 + value8] = value15 * value15 * value17 - 2f * value16 * value15 * value19 + value16 * value16 * value18;
            // END_CITED
                    }
                    return value5;
                }
                }
            }
            """";

        private const string Source0424 =
            """"
            using System;
            namespace CanonicalCase_0424
            {
                internal sealed class Name2
                {
                    public int Name3;
                    public float[] ToArray() => [];
                }
                internal static class Name4
                {
                    public static float Name5(float a, float b) => MathF.Atan2(a, b);
                    public static float Name6(float a) => MathF.Cos(a);
                    public static float Name7(float a) => MathF.Sin(a);
                }
                internal static class Name8
                {
                    public static readonly object Name10 = new();
                    public static void Name9(float[] a, object cmp) { }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal static float[] Name1(Name2 value1, int value2, out bool value3)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value4 = value1.Name3;
                var value5 = value1.ToArray();
                var value6 = (long)value2 * value4 * value4;
            // END_CITED
                    value3 = false;
                    for (var iter = 0L; iter < value6; iter++)
                    {
                        int value8 = 0, value9 = 1;
            // BEGIN_CITED
                    var value7 = 0.5f * Name4.Name5(
                        2f * value5[value8 * value4 + value9],
                        value5[value9 * value4 + value9] - value5[value8 * value4 + value8]);
                    var value10 = Name4.Name6(value7);
                    var value11 = Name4.Name7(value7);
                    var value12 = value5[value8 * value4 + value8];
                    var value13 = value5[value9 * value4 + value9];
                    var value14 = value5[value8 * value4 + value9];
                    value5[value8 * value4 + value8] = value10 * value10 * value12 - 2f * value11 * value10 * value14 + value11 * value11 * value13;
                    value5[value9 * value4 + value9] = value11 * value11 * value12 + 2f * value11 * value10 * value14 + value10 * value10 * value13;
                    value5[value8 * value4 + value9] = 0f;
                    value5[value9 * value4 + value8] = 0f;
                    for (var value15 = 0; value15 < value4; value15++)
                    {
                        if (value15 == value8 || value15 == value9)   // <- MUST-NOT-FIRE here
                            continue;
                        var value16 = value5[value15 * value4 + value8];
                        var value17 = value5[value15 * value4 + value9];
                        value5[value15 * value4 + value8] = value5[value8 * value4 + value15] = value10 * value16 - value11 * value17;
                        value5[value15 * value4 + value9] = value5[value9 * value4 + value15] = value11 * value16 + value10 * value17;
                    }
                }
                var value18 = new float[value4];
                for (var value19 = 0; value19 < value4; value19++)
                    value18[value19] = value5[value19 * value4 + value19];
                Name8.Name9(
                    value18,
                    Name8.Name10);
                return value18;
            // END_CITED
                }
                }
            }
            """";

        private const string Source0425 =
            """"
            namespace CanonicalCase_0425
            {
                internal sealed class Holder
                {
                    private const string Name5 = "<!--";
                    private const string Name7 = "<?";
                    private bool value1, value3, value5;
                    private int value2, value4, value6, value7;
                    private static bool Name2(char c, char a, char b, ref int s) => false;
                    private static bool Name3(char c) => false;
                    private static bool Name4(char c, string p, ref int s) => false;
                    private static void Name6() { }
            // BEGIN_CITED
            private void Name1(char value)
            {
                if (value1)
                {
                    if (Name2(value, '-', '>', ref value2))
                        value1 = false;
                    return;
                }
                if (value3)
                {
                    if (Name2(value, ']', '>', ref value4))
                        value3 = false;
                    return;
                }
                if (value5)
                {
                    if (Name3(value))
                        value5 = false;
                    return;
                }
                if (Name4(value, Name5, ref value6))
                {
                    Name6();
                    value1 = true;
                    return;
                }
                if (Name4(   // <- MUST-NOT-FIRE here
                        value,
                        Name7,
                        ref value7))
                {
                    Name6();
                    value5 = true;
                    return;
                }
            // END_CITED
                }
                }
            }
            """";

        private const string Source0426 =
            """"
            using System;
            namespace CanonicalCase_0426
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static void Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<float> value2,
                Span<int> value3,
                Span<int> value4)
            {
            // END_CITED
                    var value8 = value3.Length;
                    var value9 = 16;
                    for (var outer = 0; outer < value8; outer++)
                    {
                        for (var idx = 1; idx < value8; idx++)
                        {
                            var value5 = idx;
                            var value7 = value3[idx];
                            while (value5 > 0)
                            {
                                var value6 = value3[value5 - 1];
                                if (value1[value6] > value2[value7])
            // BEGIN_CITED
                            {
                                value3[value5] = value6;
                                value5--;
                            }
                            else
                            {
                                break;
                            }
                        }
                        value3[value5] = value7;
                    }
                }
                if (value8 <= value9)   // <- MUST-NOT-FIRE here
                    return;
                var value10 = false;
                var value11 = value9;
                while (true)
                {
                    var value12 = value10 ? value4 : value3;
                    var value13 = value10 ? value3 : value4;
                    var value14 = 0;
                    while (value14 < value8)
                    {
                        var value15 = value8 - value14;
                        var value16 = value11 < value15 ? value14 + value11 : value8;
                        var value17 = value11 > int.MaxValue - value11 ? int.MaxValue : value11 + value11;
            // END_CITED
                            _ = (value16, value17, value12.Length, value13.Length);
                            value14 += value11;
                        }
                        break;
                    }
                }
                }
            }
            """";

        private const string Source0427 =
            """"
            using System;
            namespace CanonicalCase_0427
            {
                internal sealed class Pool3<T>
                {
                    public T[] Name4(int n) => new T[n];
                    public void Name11(T[] arr) { }
                }
                internal static class Name2<T>
                {
                    public static readonly Pool3<T> Name3 = new();
                }
                internal static class Name6
                {
                    public static bool Name7 => true;
                    public static int Name8 => 8;
                }
                internal static class Holder
                {
                    private static void Name5(ReadOnlySpan<float> a, ReadOnlySpan<bool> b, ReadOnlySpan<float> c, int[] d) { }
                    private static void Name9(ReadOnlySpan<float> a, int[] b, int c, long d, Span<float> e, Span<bool> f, int g, int h, int i, int j, int k) { }
                    private static int Name10(ReadOnlySpan<float> a, int[] b, int c, long d, Span<float> e, Span<bool> f, int g, int h, int i, int j, long k) => j;
            // BEGIN_CITED
            internal static void Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<bool> value2,
                ReadOnlySpan<float> value3,
                int value4,
                int value5,
            // END_CITED
                    Span<float> value12,
                    Span<bool> value13,
                    int value14,
                    int value15,
                    int value16)
                {
                    var value7 = value1.Length;
                    if (value7 == 0)
                    {
            // BEGIN_CITED
                    return;
                }
                var value6 = Name2<int>.Name3.Name4(value7);
                try
                {
                    Name5(value1, value2, value3, value6);
                    var value8 = 0;
                    var value9 = value5 < value7 + 1L ? value5 : value7 + 1;
                    if (Name6.Name7 && value7 >= Name6.Name8)
                    {
                        var value10 = value4 < 0 ? -(long)value4 : 0L;
                        var value11 = value7 - (value4 > 0 ? (long)value4 : 0L) - Name6.Name8;   // <- MUST-NOT-FIRE here
                        value8 = (int)Math.Min(value10, (long)value7);
                        Name9(value3, value6, value4, value9, value12, value13, value14, value15, value16, 0, value8);
                        if (value8 <= value11)
                            value8 = Name10(value3, value6, value4, value9, value12, value13, value14, value15, value16, value8, value11);
                    }
                    Name9(value3, value6, value4, value9, value12, value13, value14, value15, value16, value8, value7);
                }
                finally
                {
                    Name2<int>.Name3.Name11(value6);
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0428 =
            """"
            using System;
            namespace CanonicalCase_0428
            {
                internal sealed class Pool5<T>
                {
                    public T[] Name6(int n) => new T[n];
                }
                internal static class Name4<T>
                {
                    public static readonly Pool5<T> Name5 = new();
                }
                internal static class SpanExt0428
                {
                    extension<T>(Span<T> s)
                    {
                        public void Name3(T v) => s.Fill(v);
                    }
                }
                internal static class Holder
                {
                    private static void Name2(ReadOnlySpan<float> a, ReadOnlySpan<bool> b, ReadOnlySpan<float> c, int d, int e, bool f, Span<bool> g) { }
            // BEGIN_CITED
            internal static void Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<bool> value2,
                ReadOnlySpan<float> value3,
                int value4,
                int value5,
            // END_CITED
                    Span<bool> value6,
                    Span<float> value9,
                    float value10)
                {
                    var value8 = value1.Length;
            // BEGIN_CITED
                Name2(value1, value2, value3, value4, value5, false, value6);
                var value7 = (long)value5 - value4 + 1;
                if (value7 > value8)
                {
                    value9.Name3(value10);
                    return;
                }
                var value11 = (int)value7;
                if (value11 == 1)
                {
                    var value12 = (int)Math.Min(value4 < 0 ? -(long)value4 : 0L, value8);
                    var value13 = (int)Math.Max(value12, value8 - (value4 > 0 ? (long)value4 : 0L));   // <- MUST-NOT-FIRE here
                    value9[..value12].Name3(value10);
                    for (var value14 = value12; value14 < value13; value14++)
                        value9[value14] = value6[value14] ? value1[value14 + value4] : value10;
                    value9[value13..].Name3(value10);
                    return;
                }
                var value15 = Name4<float>.Name5.Name6(value8);
                var value16 = Name4<float>.Name5.Name6(value8);
                try
                {
                    for (var value17 = 0; value17 < value8; value17 += value11)
                    {
                        var value18 = (value17 + value11 < value8 ? value17 + value11 : value8) - 1;
            // END_CITED
                            _ = (value15, value16, value18);
                        }
                    }
                    finally
                    {
                    }
                }
                }
            }
            """";

        private const string Source0429 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_0429
            {
                internal static class Name2 { public const int Name3 = 4; }
                internal struct Name4<T>
                {
                    public static Name4<T> operator +(Name4<T> a, Name4<T> b) => default;
                }
                internal static class Name4
                {
                    public static Name4<float> Name5(float v) => default;
                    public static Name4<float> Name7(ref float r, nuint off) => default;
                }
                internal static class Holder
                {
                    private static class MemoryMarshal
                    {
                        public static ref T Name6<T>(ReadOnlySpan<T> s) => ref System.Runtime.InteropServices.MemoryMarshal.GetReference(s);
                        public static ref T Name6<T>(Span<T> s) => ref System.Runtime.InteropServices.MemoryMarshal.GetReference(s);
                    }
                    private static void Name8(ref byte v, ref float d, int i, Name4<float> s, Name4<float> mx, Name4<float> th) { }
            // BEGIN_CITED
            private static int Name1(ReadOnlySpan<float> value1, int value2, int value3, float value4, Span<float> value5, Span<bool> value6, int value7)
            {
                var value8 = value5.Length - (long)Name2.Name3 - (value3 > 0 ? value3 : 0L);   // <- MUST-NOT-FIRE here
                if (value7 > value8)
                    return value7;
                var value9 = value3 - value2 + 1;
                var value10 = Name4.Name5(float.MaxValue);
                var value11 = Name4.Name5(value4);
                ref var value12 = ref MemoryMarshal.Name6(value1);
                ref var value13 = ref MemoryMarshal.Name6(value5);
                ref var value14 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.Name6(value6));
                for (; value7 + 28L <= value8; value7 += 32)
                {
                    var value15 = (nuint)(value7 + (long)value2);
                    Name4<float> value16 = default, value17 = default, value18 = default, value19 = default, value20 = default, value21 = default, value22 = default, value23 = default;
                    for (var value24 = 0; value24 < value9; value24++, value15++)
                    {
                        value16 += Name4.Name7(ref value12, value15);
                        value17 += Name4.Name7(ref value12, value15 + 4);
                        value18 += Name4.Name7(ref value12, value15 + 8);
                        value19 += Name4.Name7(ref value12, value15 + 12);
                        value20 += Name4.Name7(ref value12, value15 + 16);
                        value21 += Name4.Name7(ref value12, value15 + 20);
                        value22 += Name4.Name7(ref value12, value15 + 24);
                        value23 += Name4.Name7(ref value12, value15 + 28);
                    }
                    Name8(ref value14, ref value13, value7, value16, value10, value11);
                    Name8(ref value14, ref value13, value7 + 4, value17, value10, value11);
                    Name8(ref value14, ref value13, value7 + 8, value18, value10, value11);
                    Name8(ref value14, ref value13, value7 + 12, value19, value10, value11);
                    Name8(ref value14, ref value13, value7 + 16, value20, value10, value11);
                    Name8(ref value14, ref value13, value7 + 20, value21, value10, value11);
                    Name8(ref value14, ref value13, value7 + 24, value22, value10, value11);
                    Name8(ref value14, ref value13, value7 + 28, value23, value10, value11);
                }
                for (; value7 <= value8; value7 += Name2.Name3)
            // END_CITED
                    {
                    }
                    return value7;
                }
                }
            }
            """";

        private const string Source0430 =
            """"
            using System;
            namespace System.Name3
            {
                internal sealed class Pool0430<T>
                {
                    public T[] Name6(int n) => new T[n];
                    public void Name13(T[] arr) { }
                }
                internal static class Name4<T>
                {
                    public static readonly Pool0430<T> Name5 = new();
                }
            }
            namespace CanonicalCase_0430
            {
                internal static class Name8
                {
                    public static bool Name9 => true;
                    public static int Name10 => 8;
                }
                internal static class Holder
                {
                    private static bool Name2(ReadOnlySpan<float> s) => true;
                    private static void Name7(ReadOnlySpan<bool> a, int[] b) { }
                    private static void Name11(ReadOnlySpan<float> a, int[] b, int c, int d, int e, int f, Span<bool> g) { }
                    private static int Name12(ReadOnlySpan<float> a, int[] b, int c, int d, int e, long f, Span<bool> g) => e;
                    private static void Name14(ReadOnlySpan<float> a, ReadOnlySpan<bool> b, ReadOnlySpan<float> c, int d, int e, Span<bool> f) { }
            // BEGIN_CITED
            internal static void Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<bool> value2,
                ReadOnlySpan<float> value3,
                int value4,
                int value5,
                bool value6,
                Span<bool> value7)
            {
                var value8 = value7.Length;
                if (value8 == 0)
                    return;
                var value9 = value6 && !Name2(value1);
                var value10 = System.Name3.Name4<int>.Name5.Name6(value8);
                try
                {
                    Name7(value2, value10);
                    var value11 = value4 < 0 ? -(long)value4 : 0L;
                    var value12 = value5 > 0 ? (long)value5 : 0L;   // <- MUST-NOT-FIRE here
                    var value13 = 0;
                    if (Name8.Name9 && value8 >= Name8.Name10)
                    {
                        var value14 = Math.Min(value11, (long)value8);
                        var value15 = value8 - value12 - Name8.Name10;
                        value13 = (int)value14;
                        Name11(value3, value10, value4, value5, 0, value13, value7);
                        if (value13 <= value15)
                            value13 = Name12(value3, value10, value4, value5, value13, value15, value7);
                    }
                    Name11(value3, value10, value4, value5, value13, value8, value7);
                }
                finally
                {
                    System.Name3.Name4<int>.Name5.Name13(value10);
                }
                if (value9)
                    Name14(value1, value2, value3, value4, value5, value7);
            // END_CITED
                }
                }
            }
            """";

        private const string Source0431 =
            """"
            using System;
            namespace CanonicalCase_0431
            {
                internal static class Name2 { public const int Name3 = 4; }
                internal struct Name4<T>
                {
                    public static Name4<T> operator +(Name4<T> a, Name4<T> b) => default;
                }
                internal static class Name4
                {
                    public static Name4<float> Name5(float v) => default;
                    public static Name4<float> Name8(ref float r, nuint off) => default;
                }
                internal static class Holder
                {
                    private static class MemoryMarshal
                    {
                        public static ref T Name6<T>(ReadOnlySpan<T> s) => ref System.Runtime.InteropServices.MemoryMarshal.GetReference(s);
                        public static ref T Name6<T>(Span<T> s) => ref System.Runtime.InteropServices.MemoryMarshal.GetReference(s);
                    }
                    private static class Unsafe
                    {
                        public static ref TTo As<TFrom, TTo>(ref TFrom r) => ref System.Runtime.CompilerServices.Unsafe.As<TFrom, TTo>(ref r);
                        public static ref T Add<T>(ref T r, int off) => ref System.Runtime.CompilerServices.Unsafe.Add(ref r, off);
                        public static T Name7<T>(ref byte r) where T : unmanaged => default;
                    }
            // BEGIN_CITED
            private static long Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<bool> value2,
                ReadOnlySpan<float> value3,
                int value4,
                int value5,
                Span<bool> value6,
                ref long value7)
            {
                var value8 = value6.Length;
                var value9 = value5 - value4 + 1;
                var value10 = value4 < 0 ? -(long)value4 : 0L;
                var value11 = value8 - (long)Name2.Name3 - (value5 > 0 ? value5 : 0L);   // <- MUST-NOT-FIRE here
                var value12 = Name4.Name5(float.MaxValue);
                ref var value13 = ref MemoryMarshal.Name6(value1);
                ref var value14 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.Name6(value6));
                uint value15 = 0;
                var value16 = (int)Math.Min(value10, (long)value8);
                for (; value16 + 28L <= value11; value16 += 32)
                {
                    ref var value17 = ref Unsafe.Add(ref value14, value16);
                    if ((Unsafe.Name7<ulong>(ref value17) | Unsafe.Name7<ulong>(ref Unsafe.Add(ref value17, 8))
                        | Unsafe.Name7<ulong>(ref Unsafe.Add(ref value17, 16)) | Unsafe.Name7<ulong>(ref Unsafe.Add(ref value17, 24))) == 0UL)
                    {
                        continue;
                    }
                    var value18 = (nuint)(value16 + (long)value4);
                    Name4<float> value19 = default, value20 = default, value21 = default, value22 = default, value23 = default, value24 = default, value25 = default, value26 = default;
                    for (var value27 = 0; value27 < value9; value27++, value18++)
                    {
                        value19 += Name4.Name8(ref value13, value18);
                        value20 += Name4.Name8(ref value13, value18 + 4);
                        value21 += Name4.Name8(ref value13, value18 + 8);
                        value22 += Name4.Name8(ref value13, value18 + 12);
                        value23 += Name4.Name8(ref value13, value18 + 16);
                        value24 += Name4.Name8(ref value13, value18 + 20);
                        value25 += Name4.Name8(ref value13, value18 + 24);
                        value26 += Name4.Name8(ref value13, value18 + 28);
            // END_CITED
                        }
                        _ = (value12, value15, value19, value20, value21, value22, value23, value24, value25, value26);
                    }
                    return value7;
                }
                }
            }
            """";

        private const string Source0432 =
            """"
            using System;
            namespace CanonicalCase_0432
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static void Name1(
                ReadOnlySpan<float> value1,
                int[] value2,
                int value3,
                int value4,
                int value5,
                int value6,
                Span<bool> value7)
            {
                var value8 = value7.Length;
                var value9 = value3 < 0 ? -(long)value3 : 0L;
                var value10 = value4 > 0 ? (long)value4 : 0L;   // <- MUST-NOT-FIRE here
                for (var value11 = value5; value11 < value6; value11++)
                {
                    var value12 = false;
                    var value13 = value11 + value10;
                    if (value11 + (long)value3 >= 0 && value1[value11] >= value9 && value13 < value8 && value1[(int)value13] >= value10)
                        value12 = value2[(int)(value11 + (long)value4)] < value11 + (long)value3;
                    value7[value11] = value12;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0433 =
            """"
            using System;
            namespace CanonicalCase_0433
            {
                internal readonly struct Vec0433
                {
                    public static Vec0433 operator +(Vec0433 a, Vec0433 b) => default;
                    public static Vec0433 operator &(Vec0433 a, Vec0433 b) => default;
                    public Vec0433 Name8() => default;
                    public uint Name9() => 0u;
                }
                internal static class Name2
                {
                    public static Vec0433 Name3(float v) => default;
                    public static Vec0433 Name3(int a, int b = 0, int c = 0, int d = 0) => default;
                    public static Vec0433 Name3<T>(ReadOnlySpan<T> s) => default;
                    public static Vec0433 Name3<T>(Span<T> s) => default;
                    public static Vec0433 Name6(Vec0433 a, Vec0433 b) => default;
                    public static Vec0433 Name7(Vec0433 a, Vec0433 b) => default;
                }
                internal static class Name4 { public const int Name5 = 4; }
                internal static class Holder
                {
            // BEGIN_CITED
            private static int Name1(ReadOnlySpan<float> value1, int[] value2, int value3, int value4, int value5, long value6, Span<bool> value7)
            {
                var value8 = Name2.Name3(value3 < 0 ? -(float)value3 : 0f);
                var value9 = value4 > 0 ? value4 : 0;   // <- MUST-NOT-FIRE here
                var value10 = Name2.Name3((float)value9);
                var value11 = Name2.Name3(0, 1, 2, 3);
                for (; value5 <= value6; value5 += Name4.Name5)
                {
                    var value12 = Name2.Name6(Name2.Name3<float>(value1[value5..]), value8)
                        & Name2.Name6(Name2.Name3<float>(value1[(value5 + value9)..]), value10);
                    var value13 = Name2.Name3<int>(value2.AsSpan(value5 + value4));
                    var value14 = Name2.Name3(value5 + value3) + value11;
                    var value15 = Name2.Name7(value13, value14);
                    var value16 = value12 & value15.Name8();
                    var value17 = value16.Name9();
                    value7[value5] = (value17 & 1u) != 0u;
                    value7[value5 + 1] = (value17 & 2u) != 0u;
                    value7[value5 + 2] = (value17 & 4u) != 0u;
                    value7[value5 + 3] = (value17 & 8u) != 0u;
                }
                return value5;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0434 =
            """"
            using System;
            namespace CanonicalCase_0434
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static bool Name1(ReadOnlySpan<float> value1, int value2, int value3, int value4)
            {
                long value5 = value3 < 0 ? -(long)value3 : 0L;
                long value6 = value4 > 0 ? value4 : 0L;   // <- MUST-NOT-FIRE here
                if (value2 + (long)value3 < 0 || value1[value2] < value5)
                    return false;
                var value7 = value2 + value6;
                return value7 < value1.Length && value1[(int)value7] >= value6;
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-0401")]
        public Task CC0401Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0401",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0401);

        [Fact(DisplayName = "CC-0402")]
        public Task CC0402Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0402",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0402);

        [Fact(DisplayName = "CC-0403")]
        public Task CC0403Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0403",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0403);

        [Fact(DisplayName = "CC-0404")]
        public Task CC0404Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0404",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0404);

        [Fact(DisplayName = "CC-0405")]
        public Task CC0405Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0405",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0405);

        [Fact(DisplayName = "CC-0406")]
        public Task CC0406Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0406",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0406);

        [Fact(DisplayName = "CC-0407")]
        public Task CC0407Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0407",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0407);

        [Fact(DisplayName = "CC-0408")]
        public Task CC0408Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0408",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0408);

        [Fact(DisplayName = "CC-0409")]
        public Task CC0409Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0409",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0409);

        [Fact(DisplayName = "CC-0410")]
        public Task CC0410Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0410",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0410);

        [Fact(DisplayName = "CC-0411")]
        public Task CC0411Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0411",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0411);

        [Fact(DisplayName = "CC-0412")]
        public Task CC0412Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0412",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0412);

        [Fact(DisplayName = "CC-0413")]
        public Task CC0413Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0413",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0413);

        [Fact(DisplayName = "CC-0414")]
        public Task CC0414Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0414",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0414);

        [Fact(DisplayName = "CC-0415")]
        public Task CC0415Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0415",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0415);

        [Fact(DisplayName = "CC-0416")]
        public Task CC0416Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0416",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0416);

        [Fact(DisplayName = "CC-0417")]
        public Task CC0417Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0417",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0417);

        [Fact(DisplayName = "CC-0418")]
        public Task CC0418Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0418",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0418);

        [Fact(DisplayName = "CC-0419")]
        public Task CC0419Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0419",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0419);

        [Fact(DisplayName = "CC-0420")]
        public Task CC0420Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0420",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0420);

        [Fact(DisplayName = "CC-0421")]
        public Task CC0421Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0421",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0421);

        [Fact(DisplayName = "CC-0422")]
        public Task CC0422Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0422",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0422);

        [Fact(DisplayName = "CC-0423")]
        public Task CC0423Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0423",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0423);

        [Fact(DisplayName = "CC-0424")]
        public Task CC0424Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0424",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0424);

        [Fact(DisplayName = "CC-0425")]
        public Task CC0425Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0425",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0425);

        [Fact(DisplayName = "CC-0426")]
        public Task CC0426Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0426",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0426);

        [Fact(DisplayName = "CC-0427")]
        public Task CC0427Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0427",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0427);

        [Fact(DisplayName = "CC-0428")]
        public Task CC0428Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0428",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0428);

        [Fact(DisplayName = "CC-0429")]
        public Task CC0429Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0429",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0429);

        [Fact(DisplayName = "CC-0430")]
        public Task CC0430Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0430",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0430);

        [Fact(DisplayName = "CC-0431")]
        public Task CC0431Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0431",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0431);

        [Fact(DisplayName = "CC-0432")]
        public Task CC0432Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0432",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0432);

        [Fact(DisplayName = "CC-0433")]
        public Task CC0433Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0433",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0433);

        [Fact(DisplayName = "CC-0434")]
        public Task CC0434Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0434",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0434);
    }
}
