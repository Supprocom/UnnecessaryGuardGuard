using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch10Tests
    {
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
                    public static bool IsNaN(double x) => Holder.MathRefIsNaN(x);
                    public static double Abs(double x) => Holder.MathRefAbs(x);
                    public static double Name8(double x, int n) => Holder.MathRefScaleB(x, n);
                }
                internal static class Name3
                {
                    public static double Name4() => double.NaN;
                    public static double PositiveInfinity() => double.PositiveInfinity;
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

                    internal static bool MathRefIsNaN(double x) => Math.IsNaN(x);
                    internal static double MathRefAbs(double x) => Math.Abs(x);
                    internal static double MathRefScaleB(double x, int n) => Math.ScaleB(x, n);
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
            // BEGIN_CITED
                }
            // END_CITED
                    return value11;
            // BEGIN_CITED
            }
            // END_CITED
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
                    private static int Name90(IReadOnlyList<int[]> value90)
                    {
                        var value91 = -1;
                        for (var value92 = 0; value92 < value90.Count; value92++)
                        {
                            var value93 = value90[value92].Length;
                            if (value91 < 0)
                                value91 = value93;
                            else if (value91 != value93)
                                return -1;
                        }
                        return value91;
                    }
                    public bool Name91(IReadOnlyList<int[]> value94) => Name90(value94) >= 0;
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
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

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
                    public int columns;
                }
                internal static unsafe class Holder
                {
                    private const int Name3 = -1, Name4 = -2, Name6 = 0;
                    private static void Clear(Name2* p, int v) => *p = default;

                    private static Name2 InputOperand(Name2* inputs, int index, int mode, int seriesMask)
                    {
                        Name2 item = inputs[index];
                        if (mode == 2 && ((seriesMask >> index) & 1) != 0)
                        {
                            item.value10 = 0;
                            item.columns = 0;
                        }
                        return item;
                    }

                    private static int Name5(int* row, int operandStart, Name2* inputs, int count, Name2* result, int mode, int seriesMask)
                    {
                        for (int index = 0; index < count; index++)
                        {
                            Name2 input = InputOperand(inputs, index, mode, seriesMask);
                            int kind = input.value13;
                            int mask = row[operandStart + 1 + index * 3];
                            if (kind < 1 || kind > 31 || ((mask >> kind) & 1) == 0)
                                return Name4;
                        }
                        result->value13 = 4;
                        return Name6;
                    }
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
                    return Name6;
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0415 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0415
            {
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
                        value3.RemoveAt(value3.Count - 2);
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
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

                    private static float Name2(long a, int b)
                    {
                        var r = 1f;
                        for (var i = 1; i <= b; i++)
                            r = r * ((float)(a - b + i) / i);
                        return r;
                    }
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
            // BEGIN_CITED
            }
            // END_CITED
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
            // BEGIN_CITED
            }
            // END_CITED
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
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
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
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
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
                    (value10, value11) => StringComparer.Ordinal.Compare(value10, value11));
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
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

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
            // BEGIN_CITED
                }
            // END_CITED
                    return value5;
            // BEGIN_CITED
            }
            // END_CITED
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
                    private static bool Name2(char c, char a, char b, ref int st) => c == b;
                    private static bool Name3(char c) => c == '?';
                    private static bool Name4(char c, string pat, ref int st) => pat.Length > 0 && c == pat[0];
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
            // BEGIN_CITED
            }
            // END_CITED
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
                    for (var outer = 0; outer < value8; outer += value9)
                    {
                        var chunkEnd = value8 - outer < value9 ? value8 : outer + value9;
                        for (var idx = outer + 1; idx < chunkEnd; idx++)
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
            using System.Buffers;
            namespace CanonicalCase_0427
            {
                internal static class Name6
                {
                    public static bool Name7 => true;
                    public static int Name8 => 8;
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

                    private static void Name5(ReadOnlySpan<float> a, ReadOnlySpan<bool> b, ReadOnlySpan<float> c, int[] d) { }
                    private static void Name9(ReadOnlySpan<float> a, int[] b, int c, long d, int e, int f, int g, int h, int i, int j, int k) { }
                    private static int Name10(ReadOnlySpan<float> a, int[] b, int c, long d, int e, int f, int g, int h, int i, int j, long k) => j;
            // BEGIN_CITED
            internal static void Name1(
                ReadOnlySpan<float> value1,
                ReadOnlySpan<bool> value2,
                ReadOnlySpan<float> value3,
                int value4,
                int value5,
            // END_CITED
                    int value7,
                    int value12,
                    int value13,
                    int value14,
                    int value15,
                    int value16)
                {
                    if (value7 == 0)
                    {
            // BEGIN_CITED
                    return;
                }
                var value6 = ArrayPool<int>.Shared.Rent(value7);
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
                    ArrayPool<int>.Shared.Return(value6);
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0428 =
            """"
            using System;
            using System.Buffers;
            namespace CanonicalCase_0428
            {
                internal static class SpanExt0428
                {
                    extension<T>(Span<T> s)
                    {
                        public void Name3(T v) => s.Fill(v);
                    }
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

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
                    value9.Fill(value10);
                    return;
                }
                var value11 = (int)value7;
                if (value11 == 1)
                {
                    var value12 = (int)Math.Min(value4 < 0 ? -(long)value4 : 0L, value8);
                    var value13 = (int)Math.Max(value12, value8 - (value4 > 0 ? (long)value4 : 0L));   // <- MUST-NOT-FIRE here
                    value9[..value12].Fill(value10);
                    for (var value14 = value12; value14 < value13; value14++)
                        value9[value14] = value6[value14] ? value1[value14 + value4] : value10;
                    value9[value13..].Name3(value10);
                    return;
                }
                var value15 = ArrayPool<float>.Shared.Rent(value8);
                var value16 = ArrayPool<float>.Shared.Rent(value8);
                try
                {
                    for (var value17 = 0; value17 < value8; value17 += value11)
                    {
                        var value18 = (value17 + value11 < value8 ? value17 + value11 : value8) - 1;
            // END_CITED
                            _ = value18;
                        }
                    }
                    finally
                    {
                        ArrayPool<float>.Shared.Return(value15);
                        ArrayPool<float>.Shared.Return(value16);
            // BEGIN_CITED
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0429 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            namespace CanonicalCase_0429
            {
                internal static class Name2 { public const int Name3 = 4; }
                internal static class Holder
                {
                    private static void Name8(ref byte v, ref float d, int i, Vector128<float> s, Vector128<float> mx, Vector128<float> th) { }
            // BEGIN_CITED
            private static int Name1(ReadOnlySpan<float> value1, int value2, int value3, float value4, Span<float> value5, Span<bool> value6, int value7)
            {
                var value8 = value5.Length - (long)Name2.Name3 - (value3 > 0 ? value3 : 0L);   // <- MUST-NOT-FIRE here
                if (value7 > value8)
                    return value7;
                var value9 = value3 - value2 + 1;
                var value10 = Vector128.Create(float.MaxValue);
                var value11 = Vector128.Create(value4);
                ref var value12 = ref MemoryMarshal.GetReference(value1);
                ref var value13 = ref MemoryMarshal.GetReference(value5);
                ref var value14 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetReference(value6));
                for (; value7 + 28L <= value8; value7 += 32)
                {
                    var value15 = (nuint)(value7 + (long)value2);
                    Vector128<float> value16 = default, value17 = default, value18 = default, value19 = default, value20 = default, value21 = default, value22 = default, value23 = default;
                    for (var value24 = 0; value24 < value9; value24++, value15++)
                    {
                        value16 += Vector128.LoadUnsafe(ref value12, value15);
                        value17 += Vector128.LoadUnsafe(ref value12, value15 + 4);
                        value18 += Vector128.LoadUnsafe(ref value12, value15 + 8);
                        value19 += Vector128.LoadUnsafe(ref value12, value15 + 12);
                        value20 += Vector128.LoadUnsafe(ref value12, value15 + 16);
                        value21 += Vector128.LoadUnsafe(ref value12, value15 + 20);
                        value22 += Vector128.LoadUnsafe(ref value12, value15 + 24);
                        value23 += Vector128.LoadUnsafe(ref value12, value15 + 28);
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
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0430 =
            """"
            using System;
            namespace CanonicalCase_0430
            {
                internal static class Name8
                {
                    public static bool Name9 => true;
                    public static int Name10 => 8;
                }
                internal static class Holder
                {
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
                    }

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
                var value10 = System.Buffers.ArrayPool<int>.Shared.Rent(value8);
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
                    System.Buffers.ArrayPool<int>.Shared.Return(value10);
                }
                if (value9)
                    Name14(value1, value2, value3, value4, value5, value7);
            // END_CITED
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0431 =
            """"
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            namespace CanonicalCase_0431
            {
                internal static class Name2 { public const int Name3 = 4; }
                internal static class Holder
                {
                    private static class Math
                    {
                        private static class OpaqueChoice { internal static extern T Value<T>(); }
                        private static uint ToBits(float v) => (uint)System.BitConverter.SingleToInt32Bits(v);
                        private static float FromBits(uint b) => System.BitConverter.Int32BitsToSingle((int)b);
                        private static bool BitsIsNaN(float v) => (ToBits(v) & 0x7fff_ffffu) > 0x7f80_0000u;
                        private static int OrderKey(float v) { var b = System.BitConverter.SingleToInt32Bits(v); return b >= 0 ? b : b ^ 0x7fff_ffff; }
                        public static float PositiveInfinity => FromBits(0x7f80_0000u);
                        public static float NaN => FromBits(0x7fc0_0000u);
                        public const float Name4 = 3.14159265f;
                        public static bool IsFinite(float v) => (ToBits(v) & 0x7f80_0000u) != 0x7f80_0000u;
                        public static bool IsNaN(float v) => OpaqueChoice.Value<bool>() ? float.IsNaN(v) : BitsIsNaN(v);
                        public static float Abs(float v) => FromBits(ToBits(v) & 0x7fff_ffffu);
                        public static int Min(int a, int b) => a < b ? a : b;
                        public static int Max(int a, int b) => a > b ? a : b;
                        public static float Min(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Min(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) <= OrderKey(b) ? a : b;
                        }
                        public static float Max(float a, float b)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return IsNaN(a) || IsNaN(b) ? NaN : System.MathF.Max(a, b);
                            if (BitsIsNaN(a) || BitsIsNaN(b))
                                return FromBits(0x7fc0_0000u);
                            return OrderKey(a) >= OrderKey(b) ? a : b;
                        }
                        public static float Floor(float v)
                        {
                            if (OpaqueChoice.Value<bool>())
                                return BitsIsNaN(v) ? v : System.MathF.Floor(v);
                            var bits = ToBits(v);
                            var exp = (int)((bits >> 23) & 0xffu) - 127;
                            if (exp >= 23) return v;
                            var neg = (bits & 0x8000_0000u) != 0u;
                            if (exp < 0) return (bits & 0x7fff_ffffu) == 0u ? v : FromBits(neg ? 0xbf80_0000u : 0u);
                            var unit = 1u << (23 - exp);
                            var frac = bits & (unit - 1u);
                            if (frac == 0u) return v;
                            var trunc = bits & ~(unit - 1u);
                            return FromBits(neg ? trunc + unit : trunc);
                        }
                        public static int Name6(uint v)
                        {
                            var r = 0;
                            while (v != 0u)
                            {
                                v &= v - 1u;
                                r++;
                            }
                            return r;
                        }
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
                var value12 = Vector128.Create(float.MaxValue);
                ref var value13 = ref MemoryMarshal.GetReference(value1);
                ref var value14 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetReference(value6));
                uint value15 = 0;
                var value16 = (int)Math.Min(value10, (long)value8);
                for (; value16 + 28L <= value11; value16 += 32)
                {
                    ref var value17 = ref Unsafe.Add(ref value14, value16);
                    if ((Unsafe.ReadUnaligned<ulong>(ref value17) | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value17, 8))
                        | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value17, 16)) | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value17, 24))) == 0UL)
                    {
                        continue;
                    }
                    var value18 = (nuint)(value16 + (long)value4);
                    Vector128<float> value19 = default, value20 = default, value21 = default, value22 = default, value23 = default, value24 = default, value25 = default, value26 = default;
                    for (var value27 = 0; value27 < value9; value27++, value18++)
                    {
                        value19 += Vector128.LoadUnsafe(ref value13, value18);
                        value20 += Vector128.LoadUnsafe(ref value13, value18 + 4);
                        value21 += Vector128.LoadUnsafe(ref value13, value18 + 8);
                        value22 += Vector128.LoadUnsafe(ref value13, value18 + 12);
                        value23 += Vector128.LoadUnsafe(ref value13, value18 + 16);
                        value24 += Vector128.LoadUnsafe(ref value13, value18 + 20);
                        value25 += Vector128.LoadUnsafe(ref value13, value18 + 24);
                        value26 += Vector128.LoadUnsafe(ref value13, value18 + 28);
            // END_CITED
                        _ = (value12, value15, value19, value20, value21, value22, value23, value24, value25, value26);
            // BEGIN_CITED
                    }
                }
            // END_CITED
                    return value7;
            // BEGIN_CITED
            }
            // END_CITED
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
            using System.Runtime.Intrinsics;
            namespace CanonicalCase_0433
            {
                internal static class Name4 { public const int Name5 = 4; }
                internal static class Holder
                {
            // BEGIN_CITED
            private static int Name1(ReadOnlySpan<float> value1, int[] value2, int value3, int value4, int value5, long value6, Span<bool> value7)
            {
                var value8 = Vector128.Create(value3 < 0 ? -(float)value3 : 0f);
                var value9 = value4 > 0 ? value4 : 0;   // <- MUST-NOT-FIRE here
                var value10 = Vector128.Create((float)value9);
                var value11 = Vector128.Create(0, 1, 2, 3);
                for (; value5 <= value6; value5 += Name4.Name5)
                {
                    var value12 = Vector128.GreaterThanOrEqual(Vector128.Create<float>(value1[value5..]), value8)
                        & Vector128.GreaterThanOrEqual(Vector128.Create<float>(value1[(value5 + value9)..]), value10);
                    var value13 = Vector128.Create<int>(value2.AsSpan(value5 + value4));
                    var value14 = Vector128.Create(value5 + value3) + value11;
                    var value15 = Vector128.LessThan(value13, value14);
                    var value16 = value12 & value15.AsSingle();
                    var value17 = value16.ExtractMostSignificantBits();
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

        private const string Source0435 =
            """"
            using System;
            namespace CanonicalCase_0435
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static double Name1(
                ulong value1,
                ulong value2,
                ulong value3)
            {
                global::System.ArgumentOutOfRangeException.ThrowIfLessThan<ulong>(value3, 2UL, nameof(value3));   // <- MUST-NOT-FIRE here
                global::System.ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<ulong>(value2, value3, nameof(value2));
                return (double)value1 / value3 + value2;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0436 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            namespace CanonicalCase_0436
            {
                internal sealed class Name2
                {
                    public bool Name3;
                    public string Name4 = "";
                    public string Name5 = "";
                    public string DeclaredUri = "";
                }
                internal sealed class ElementNode
                {
                    public string ResolvedNamespace = "";
                    public IReadOnlyList<Name2> Attributes = [];
                }
                internal static class Holder
                {
                    private const string ExpectedNamespace = "urn:schema:v1";

                    internal static void ValidateElement(ElementNode element, params string[] allowedAttributes)
                    {
                        ResolveNamespaces(element);
                        if (!string.Equals(element.ResolvedNamespace, ExpectedNamespace, StringComparison.Ordinal))
                            throw new InvalidDataException("…");
                        Name1(element.Attributes, allowedAttributes);
                    }

                    private static void ResolveNamespaces(ElementNode element)
                    {
                        for (var i = 0; i < element.Attributes.Count; i++)
                        {
                            var attr = element.Attributes[i];
                            if (attr.Name3)
                                element.ResolvedNamespace = attr.DeclaredUri;
                        }
                    }
            // BEGIN_CITED
            private static void Name1(
                IReadOnlyList<Name2> value1,
                params string[] value2)
            {
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    var value4 = value1[value3];
                    if (value4.Name3)
                        continue;   // <- MUST-NOT-FIRE here
                    if (value4.Name4.Length != 0)
                        throw new InvalidDataException("…");
                    var value5 = false;
                    for (var value6 = 0; value6 < value2.Length; value6++)
                    {
                        if (!string.Equals(value4.Name5, value2[value6], StringComparison.Ordinal))
                            continue;
                        value5 = true;
                        break;
                    }
                    if (!value5)
                        throw new InvalidDataException("…");
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0437 =
            """"
            namespace CanonicalCase_0437
            {
                internal sealed class Name2
                {
                    public object? Inputs { get; init; }
                    public object? Operations { get; init; }
                    public bool TotalOnly { get; init; }
                    public bool ExcludeExpensive { get; init; }
                }
                internal sealed class Name1
                {
                    public Name1(Name2 opts) => Name9 = opts;
                    public Name2 Name9 { get; }
                }
                internal sealed class Name10
                {
                    public object? Name3 { get; init; }
                    public bool? Name4 { get; init; }
                }
                internal static class Holder
                {
                    internal static Name1 Build(object value1, Name10 value3)
                    {
            // BEGIN_CITED
            var value2 = new Name1(new Name2
            {
                Inputs = value1,
                Operations = value3.Name3,
                TotalOnly = true,
                ExcludeExpensive = value3.Name4 != true   // <- MUST-FIRE here
            });
            // END_CITED
                        return value2;
                    }
                }
            }
            """";

        private const string Source0438 =
            """"
            using System.Linq;
            namespace CanonicalCase_0438
            {
                internal sealed class Name7
                {
                    public int[] Lags { get; init; } = [];
                    public int[] Windows { get; init; } = [];
                    public bool BothThresholdOrientations { get; init; }
                    public int MinimumOperations { get; init; }
                    public bool TotalOnly { get; init; }
                    public bool PruneNoOps { get; init; }
                }
                internal sealed class SourceA
                {
                    public int[]? Name1 { get; init; }
                    public int[]? Name2 { get; init; }
                    public bool? Name3 { get; init; }
                    public bool? Name5 { get; init; }
                    public bool? Name6 { get; init; }
                }
                internal sealed class SourceB
                {
                    public int? Name4 { get; init; }
                }
                internal static class Holder
                {
                    internal static Name7 Build(SourceA value1, SourceB value2)
                    {
            // BEGIN_CITED
            var value3 = new Name7
            {
                Lags = value1.Name1 ?? Enumerable.Range(0, 13).ToArray(),   // <- MUST-FIRE here
                Windows = value1.Name2 ?? [3, 5, 8, 13, 21, 34, 55, 89],
                BothThresholdOrientations = value1.Name3 ?? true,
                MinimumOperations = value2.Name4 ?? 1,
                TotalOnly = value1.Name5 ?? true,
                PruneNoOps = value1.Name6 ?? true
            };
            // END_CITED
                        return value3;
                    }
                }
            }
            """";

        private const string Source0439 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0439
            {
                public static class Holder
                {
            // BEGIN_CITED
            public static IReadOnlyList<string> Name1 { get; } = Array.AsReadOnly(
            [
                "…",
                "…",
                "…"
            ]);
            // END_CITED
            // BEGIN_CITED
            public static IReadOnlyList<string> Name2(IReadOnlyList<string>? value1) => value1 ?? Name1;   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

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

        [Fact(DisplayName = "CC-0435")]
        public Task CC0435Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0435",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source0435);

        [Fact(DisplayName = "CC-0436")]
        public Task CC0436Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0436",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0436);

        [Fact(DisplayName = "CC-0437")]
        public Task CC0437Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0437",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrClamp,
                Source0437);

        [Fact(DisplayName = "CC-0438")]
        public Task CC0438Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0438",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass7NotClass3,
                Source0438);

        [Fact(DisplayName = "CC-0439")]
        public Task CC0439Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0439",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0439);
    }
}
