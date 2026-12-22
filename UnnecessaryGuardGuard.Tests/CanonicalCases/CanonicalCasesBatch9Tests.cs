using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch9Tests
    {
        private const string Source0366 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0366
            {
                internal sealed class Name1 { }
                internal sealed class Slot2 { }
                internal sealed class Slot4
                {
                    public IReadOnlyList<float> Name13() => [];
                    public float Name15() => 1f;
                }
                internal static class Name3
                {
                    public static object Name4(float[] a) => a;
                    public static object Name11(float x) => x;
                    public static object Name11(object x) => x;
                    public static object Name17(object a, string b) => a;
                }
                internal static class Name5
                {
                    public static Name1 Name6(string s, int n, Func<Slot2[], object> f1, Func<Slot4[], object> f2, object[] arr, object d, int value9 = 0) => new();
                }
                internal static class Name7
                {
                    public static void Name8(Slot2 s, object k) { }
                    public static void Name10(Slot2 s) { }
                }
                internal static class Name9
                {
                    public static readonly object Name4 = new();
                    public static readonly object Name11 = new();
                }
                internal static class Name12
                {
                    public static object Name11() => new();
                }
                internal static class Name18
                {
                    public static object Name19(IReadOnlyList<float> v, int a, int b, int c) => v;
                }
                internal static class Holder
                {
                    private static bool Name14(float v, out int r) { r = 1; return true; }
                    private static bool Name16(IReadOnlyList<float> v) => true;
            // BEGIN_CITED
            private static Name1 Name2()
            {
                var value1 = Name3.Name4([0.25f, 0.25f, 0.25f, 0.25f]);
                return Name5.Name6("…1", 4, value2 =>
                {
                    Name7.Name8(value2[0], Name9.Name4);
                    Name7.Name10(value2[0]);
                    for (var value3 = 1; value3 < 4; value3++)   // <- MUST-FIRE here
                    {
                        Name7.Name8(value2[value3], Name9.Name11);
                        Name7.Name10(value2[value3]);
                    }
                    return Name12.Name11();
                }, value4 =>
                {
                    var value5 = value4[0].Name13();
                    if (!Name14(value4[1].Name15(), out var value6) || value6 <= 0 || !Name14(value4[2].Name15(), out var value7) || value7 <= 0 || !Name14(value4[3].Name15(), out var value8) || value8 <= 0 || (long)value6 * value7 * value8 != value5.Count || !Name16(value5))
                    {
                        return Name3.Name17(Name12.Name11(), "…2");
                    }
                    return Name3.Name11(Name18.Name19(value5, value6, value7, value8));
                }, [value1, Name3.Name11(2f), Name3.Name11(2f), Name3.Name11(1f)], Name3.Name11(0f), value9: 8);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0367 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0367
            {
                internal static class Holder
                {
            // BEGIN_CITED
            public static float[] Name1(IReadOnlyList<float> value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value2 = new float[value1.Count];
                var value3 = new int[value1.Count];
                var value4 = new int[value1.Count];
                var value5 = 0;
                for (var value6 = 0; value6 < value1.Count; value6++)
                {
                    value2[value5] = value1[value6];
                    value3[value5] = 1;
                    value4[value5] = value6;
                    value5++;
                    while (value5 >= 2 && value2[value5 - 2] > value2[value5 - 1])   // <- MUST-FIRE here
                    {
                        var value7 = value3[value5 - 2] + value3[value5 - 1];
                        value2[value5 - 2] = (value2[value5 - 2] * value3[value5 - 2] + value2[value5 - 1] * value3[value5 - 1]) / value7;
                        value3[value5 - 2] = value7;
                        value5--;
                    }
                }
                var value8 = new float[value1.Count];
                for (var value9 = 0; value9 < value5; value9++)
                {
                    var value10 = value9 + 1 < value5 ? value4[value9 + 1] : value1.Count;
                    for (var value6 = value4[value9]; value6 < value10; value6++)
                        value8[value6] = value2[value9];
                }
                return value8;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0368 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0368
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

            // BEGIN_CITED
            public static float Name1(IReadOnlyList<float> value1, int value2)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value3 = new float[value2 + 1];
                value3[0] = 1f;
                for (var value4 = 0; value4 < value1.Count; value4++)
                    for (var value5 = Math.Min(value2, value4 + 1); value5 >= 1; value5--)   // <- MUST-FIRE here
                        value3[value5] += value1[value4] * value3[value5 - 1];
                return value3[value2];
            }
            // END_CITED
                }
            }
            """";

        private const string Source0369 =
            """"
            using System;
            namespace CanonicalCase_0369
            {
                internal static class Name2
                {
                    public static float Name3(double x) => (float)x;
                    public static float Name3(float x) => x;
                    public static float Name5(double x) => (float)x;
                    public static float Name5(float x) => x;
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

                    private static readonly float[] value3 = [1f];
            // BEGIN_CITED
            public static float Name1(float value)
            {
                if (value <= 0f && value == Math.Floor(value))
                    return Math.NaN;
                if (value < 0.5f)   // <- MUST-FIRE here
                    return Name2.Name3(Math.Name4) - Name2.Name3(Math.Abs(Name2.Name5(Math.Name4 * value))) - Name1(1f - value);
                value -= 1f;
                var value1 = 0.99999999999980993f;
                for (var value2 = 0; value2 < value3.Length; value2++)
                    value1 += value3[value2] / (value + value2 + 1f);
                var value4 = value + value3.Length - 0.5f;
                return 0.5f * Name2.Name3(2f * Math.Name4) + (value + 0.5f) * Name2.Name3(value4) - value4 + Name2.Name3(value1);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0370 =
            """"
            using System;
            using System.Runtime.Intrinsics.X86;
            namespace CanonicalCase_0370
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static string Name1()
            {
                if (!X86Base.IsSupported || X86Base.CpuId(unchecked((int)0x8000_0000u), 0).Eax < unchecked((int)0x8000_0004u))
                    return "…1";
                var value1 = new byte[48];
                for (var value2 = 0; value2 < 3; value2++)
                {
                    var (value3, value4, value5, value6) = X86Base.CpuId(unchecked((int)0x8000_0002u) + value2, 0);
                    BitConverter.TryWriteBytes(value1.AsSpan(value2 * 16, 4), value3);   // <- MUST-FIRE here
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 4, 4), value4);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 8, 4), value5);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 12, 4), value6);
                }
                var value7 = System.Text.Encoding.ASCII.GetString(value1).Replace('\0', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return value7.Length == 0 ? "…1" : string.Join(' ', value7);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0371 =
            """"
            using System;
            using System.Runtime.Intrinsics.X86;
            namespace CanonicalCase_0371
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static string Name1()
            {
                if (!X86Base.IsSupported || X86Base.CpuId(unchecked((int)0x8000_0000u), 0).Eax < unchecked((int)0x8000_0004u))
                    return "…1";
                var value1 = new byte[48];
                for (var value2 = 0; value2 < 3; value2++)
                {
                    var (value3, value4, value5, value6) = X86Base.CpuId(unchecked((int)0x8000_0002u) + value2, 0);
                    BitConverter.TryWriteBytes(value1.AsSpan(value2 * 16, 4), value3);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 4, 4), value4);   // <- MUST-FIRE here
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 8, 4), value5);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 12, 4), value6);
                }
                var value7 = System.Text.Encoding.ASCII.GetString(value1).Replace('\0', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return value7.Length == 0 ? "…1" : string.Join(' ', value7);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0372 =
            """"
            using System;
            using System.Runtime.Intrinsics.X86;
            namespace CanonicalCase_0372
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static string Name1()
            {
                if (!X86Base.IsSupported || X86Base.CpuId(unchecked((int)0x8000_0000u), 0).Eax < unchecked((int)0x8000_0004u))
                    return "…1";
                var value1 = new byte[48];
                for (var value2 = 0; value2 < 3; value2++)
                {
                    var (value3, value4, value5, value6) = X86Base.CpuId(unchecked((int)0x8000_0002u) + value2, 0);
                    BitConverter.TryWriteBytes(value1.AsSpan(value2 * 16, 4), value3);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 4, 4), value4);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 8, 4), value5);   // <- MUST-FIRE here
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 12, 4), value6);
                }
                var value7 = System.Text.Encoding.ASCII.GetString(value1).Replace('\0', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return value7.Length == 0 ? "…1" : string.Join(' ', value7);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0373 =
            """"
            using System;
            using System.Runtime.Intrinsics.X86;
            namespace CanonicalCase_0373
            {
                internal static class Holder
                {
            // BEGIN_CITED
            internal static string Name1()
            {
                if (!X86Base.IsSupported || X86Base.CpuId(unchecked((int)0x8000_0000u), 0).Eax < unchecked((int)0x8000_0004u))
                    return "…1";
                var value1 = new byte[48];
                for (var value2 = 0; value2 < 3; value2++)
                {
                    var (value3, value4, value5, value6) = X86Base.CpuId(unchecked((int)0x8000_0002u) + value2, 0);
                    BitConverter.TryWriteBytes(value1.AsSpan(value2 * 16, 4), value3);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 4, 4), value4);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 8, 4), value5);
                    BitConverter.TryWriteBytes(value1.AsSpan((value2 * 16) + 12, 4), value6);   // <- MUST-FIRE here
                }
                var value7 = System.Text.Encoding.ASCII.GetString(value1).Replace('\0', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return value7.Length == 0 ? "…1" : string.Join(' ', value7);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0374 =
            """"
            using System;
            namespace CanonicalCase_0374
            {
                internal static class Holder
                {
                    private const double Name3 = 1.0;
                    private static double Name2(int x) => x;
            // BEGIN_CITED
            internal static int Name1(double value1, double value2, double value3, int value4, int value5, out double value6, out double value7)
            {
                const int value8 = 4;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
                var value9 = new double[3];
                value9[0] = value1;
                value9[1] = value2;
                value9[2] = value3;
                var value10 = new int[20];
                var value11 = new double[20];
                var value12 = new double[20];
                var value13 = new double[20];
                var value14 = value4 - 1;
                var value15 = (value5 - 3) / 24;
                if (value15 < 0)
                    value15 = 0;
                var value16 = value5 - 24 * (value15 + 1);
                var value17 = value15 - value14;
                var value18 = value14 + value8;
                int value19;
                for (value19 = 0; value19 <= value18; value19++, value17++)
                    value11[value19] = value17 < 0 ? 0.0 : Name2(value17);
                double value20;
                for (value19 = 0; value19 <= value8; value19++)   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                {
                    value20 = 0.0;
                    for (value17 = 0; value17 <= value14; value17++)
                        value20 += value9[value17] * value11[value14 + value19 - value17];
                    value13[value19] = value20;
                }
                var value21 = value8;
                double value22;
                int value23;
                int value24;
                while (true)
                {
                    value22 = value13[value21];
                    for (value19 = 0, value17 = value21; value17 > 0; value19++, value17--)
                    {
                        value20 = (int)(Name3 * value22);
            // END_CITED
                        value23 = (int)value20;
                        value24 = value23;
                        _ = (value10, value12, value16, value24);
                        value6 = value22;
                        value7 = 0.0;
                        return 0;
            // BEGIN_CITED
                    }
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0375 =
            """"
            using System;
            namespace CanonicalCase_0375
            {
                internal static class Name2
                {
                    public static double Name3(double a, int b) => a;
                }
                internal static class Holder
                {
                    private static double Name4(int x) => x;
            // BEGIN_CITED
            internal static int Name1(double value1, double value2, double value3, int value4, int value5, out double value6, out double value7)
            {
                const int value8 = 4;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
                var value9 = new double[3];
                value9[0] = value1;
                value9[1] = value2;
            // END_CITED
                        value9[2] = value3;
                        value6 = 0.0;
                        value7 = 0.0;
                        var value10 = new int[32];
                        int value11 = 8, value12 = 0, value14 = 0, value15 = 0, value16 = 0, value17 = 0, value20 = 2, value21 = 0;
                        double value13 = 0.0, value22 = 0.0;
                        var value19 = new double[32];
                        var value23 = new double[32];
                        if (value4 > 0)
                        {
                            if (value5 > 0)
                            {
            // BEGIN_CITED
                                value10[value11 - 1] &= 0x3fffff;
                        }
                        if (value12 == 2)
                        {
                            value13 = 1.0 - value13;
                            if (value14 != 0)
                                value13 -= Name2.Name3(1.0, value15);
                        }
                    }
                    if (value13 == 0.0)
                    {
                        value16 = 0;
                        for (value17 = value11 - 1; value17 >= value8; value17--)   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                            value16 |= value10[value17];
                        if (value16 == 0)
                        {
                            var value18 = 1;
                            while (value10[value8 - value18] == 0)
                                value18++;
                            for (value17 = value11 + 1; value17 <= value11 + value18; value17++)
                            {
                                value19[value20 + value17] = Name4(value21 + value17);
                                value22 = 0.0;
                                for (value16 = 0; value16 <= value20; value16++)
                                    value22 += value9[value16] * value19[value20 + value17 - value16];
                                value23[value17] = value22;
                            }
            // END_CITED
                            }
                        }
                        return 0;
            // BEGIN_CITED
            }
            // END_CITED
                }
            }
            """";

        private const string Source0376 =
            """"
            using System;
            namespace CanonicalCase_0376
            {
                internal static class Name2
                {
                    public static double Name3(double a, int b) => a;
                }
                internal static class Holder
                {
                    private const double Name4 = 1.0;
                    private static double Name5(int x) => x;
            // BEGIN_CITED
            internal static int Name1(double value1, double value2, double value3, int value4, int value5, out double value6, out double value7)
            {
                const int value8 = 4;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
                var value9 = new double[3];
                value9[0] = value1;
                value9[1] = value2;
            // END_CITED
                        value9[2] = value3;
                        var value10 = new int[32];
                        int value11 = 8, value14 = 0, value15 = 0, value19 = 0, value20 = 0;
                        double value12 = 0.0, value13 = 0.0;
                        var value16 = new double[32];
                        var value18 = new double[32];
                        _ = (value4, value5);
                        if (value4 > 0)
                        {
                            if (value5 > 0)
                            {
            // BEGIN_CITED
                        value10[value11] = (int)value12;
                    }
                }
                value13 = Name2.Name3(1.0, value14);
                for (value15 = value11; value15 >= 0; value15--)
                {
                    value16[value15] = value13 * value10[value15];
                    value13 *= Name4;
                }
                for (value15 = value11; value15 >= 0; value15--)
                {
                    value13 = 0.0;
                    for (var value17 = 0; value17 <= value8 && value17 <= value11 - value15; value17++)   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                        value13 += Name5(value17) * value16[value15 + value17];
                    value18[value11 - value15] = value13;
                }
                value13 = 0.0;
                for (value15 = value11; value15 >= 0; value15--)
                    value13 += value18[value15];
                value6 = value19 == 0 ? value13 : -value13;
                value13 = value18[0] - value13;
                for (value15 = 1; value15 <= value11; value15++)
                    value13 += value18[value15];
                value7 = value19 == 0 ? value13 : -value13;
                return value20 & 7;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0377 =
            """"
            using System;
            namespace CanonicalCase_0377
            {
                internal static class Holder
                {
                    private static long Name2(ulong x) => (long)x;
            // BEGIN_CITED
            public static int Name1(ulong value1)
            {
                long value2 = Name2(value1);
                return value2 > int.MaxValue ? int.MaxValue : (value2 < int.MinValue ? int.MinValue : (int)value2);   // <- MUST-NOT-FIRE here
            }
            // END_CITED
                }
            }
            """";

        private const string Source0378 =
            """"
            using System;
            namespace CanonicalCase_0378
            {
                internal static class Holder
                {
                    private const ulong Name2 = 0UL;
                    private const ulong Name5 = 0x8000000000000000UL;
                    private static bool IsNaN(ulong x) => false;
                    private static int Name3(ulong x) => 12;
                    private static ulong Name4(ulong a, int b, ulong c) => a;
            // BEGIN_CITED
            public static ulong Name1(ulong value1, int value2)
            {
                if (IsNaN(value1)) return Name2;
                int value3 = (int)((value1 >> 52) & 0x7FFUL);
                ulong value4 = value1 & 0xFFFFFFFFFFFFFUL;
                if (value3 == 0x7FF || (value3 == 0 && value4 == 0UL)) return value1;
                if (value3 == 0) { int value5 = Name3(value4) - 11; value4 <<= value5; value3 = 1 - value5; } else value4 |= 0x10000000000000UL;
                int value6 = value2 > 4200 ? 4200 : (value2 < -4200 ? -4200 : value2);   // <- MUST-FIRE here
                return Name4(value1 & Name5, value3 + value6, value4 << 10);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0379 =
            """"
            using System;
            namespace CanonicalCase_0379
            {
                internal enum Name5 { Name6, Name25, Name27 }
                internal sealed record EntryItem(string Label, object Value, int Repeat = 1);
                internal sealed record Name3(int R, int C, float[] Data);
                internal sealed record Name9(float X, float Y);
                internal sealed record Name8(Name9[] Items);
                internal sealed record Name18(int I, int J, float V);
                internal sealed record Name17(int N, Name18[] Items);
                internal sealed record Name21(int R, int C, float V);
                internal sealed record Name20(Name21[] Items);
                internal sealed record Name26(float A, float B);
                internal static class Name23
                {
                    public static readonly object Boolean = new();
                    public static object Name24(int u = 0) => new();
                    public static object Name26(int u = 0) => new();
                    public static object Name28(int u = 0, int n = 0) => new();
                }
                internal static class Name1
                {
                    public static object Name2(Name3 m, Name5 opt = Name5.Name6) => m;
                    public static object Name7(Name8 p, int u = 0) => p;
                    public static object Name16(Name17 v, int u = 0) => v;
                    public static object Name19(Name20 m, int u = 0) => m;
                    public static object Name22(object t, string s) => t;
                    public static object Name24(float v, Name5 opt = Name5.Name6) => v;
                    public static object Name26(Name26 c, Name5 opt = Name5.Name6) => c;
                }
                internal static class Holder
                {
                    private const float Name10 = 1f, Name11 = 2f, Name12 = 3f, Name13 = 4f, Name14 = 5f, Name15 = 6f;
                    private static float[] Name4(int n) => new float[n];
                    internal static EntryItem[] Build(int value1) =>
                    [
            // BEGIN_CITED
            new("…1", Name1.Name2(new Name3(2, 3, Name4(6)))),   // <- MUST-FIRE here
            new("…2", Name1.Name2(new Name3(3, 2, Name4(6)))),
            new("…3", Name1.Name2(new Name3(2, 2, Name4(4)), Name5.Name6)),
            new("…4", Name1.Name2(new Name3(2, 2, Name4(4))), 2),
            new("…5", Name1.Name7(new Name8([]))),
            new("…6", Name1.Name7(new Name8([new Name9(1.5f, -2.5f)]))),
            new("…7", Name1.Name7(new Name8(
                [new Name9(Name10, Name11), new Name9(Name12, Name13), new Name9(Name14, Name15)]))),
            new("…8", Name1.Name7(new Name8([new Name9(1f, 2f)]), value1)),
            new("…9", Name1.Name7(new Name8([new Name9(1f, 2f)])), 3),
            new("…10", Name1.Name16(new Name17(0, []))),
            new("…11", Name1.Name16(new Name17(3, []))),
            new("…12", Name1.Name16(new Name17(2, [new Name18(0, 1, 2.5f)]))),
            new("…13", Name1.Name16(new Name17(
                4, [new Name18(0, 1, 2.5f), new Name18(1, 2, Name10), new Name18(3, 0, Name12)]))),
            new("…14", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)]), value1)),
            new("…15", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)])), 2),
            new("…16", Name1.Name19(new Name20([]))),
            new("…17", Name1.Name19(new Name20([new Name21(0, 1, 1.5f)]))),
            new("…18", Name1.Name19(new Name20(
                [new Name21(0, 2, Name10), new Name21(5, 1, Name11), new Name21(10, 3, Name12)]))),
            new("…19", Name1.Name19(new Name20([new Name21(2, 2, 3f)]), value1)),
            new("…20", Name1.Name19(new Name20([new Name21(2, 2, 3f)])), 2),
            new("…21", Name1.Name22(Name23.Name24(), "…22")),
            new("…23", Name1.Name22(Name23.Name24(value1), "…22")),
            new("…24", Name1.Name24(float.NaN)),
            new("…25", Name1.Name24(float.PositiveInfinity, Name5.Name25)),
            new("…26", Name1.Name24(float.NegativeInfinity)),
            new("…27", Name1.Name22(Name23.Name24(), "…22"), 2),
            new("…28", Name1.Name22(Name23.Boolean, "…29")),
            new("…30", Name1.Name22(Name23.Name26(value1), "…31")),
            new("…32", Name1.Name26(new Name26(float.NaN, 1f))),
            // END_CITED
                    ];
                }
            }
            """";

        private const string Source0380 =
            """"
            using System;
            namespace CanonicalCase_0380
            {
                internal enum Name5 { Name6, Name25, Name27 }
                internal sealed record EntryItem(string Label, object Value, int Repeat = 1);
                internal sealed record Name3(int R, int C, float[] Data);
                internal sealed record Name9(float X, float Y);
                internal sealed record Name8(Name9[] Items);
                internal sealed record Name18(int I, int J, float V);
                internal sealed record Name17(int N, Name18[] Items);
                internal sealed record Name21(int R, int C, float V);
                internal sealed record Name20(Name21[] Items);
                internal sealed record Name26(float A, float B);
                internal static class Name23
                {
                    public static readonly object Boolean = new();
                    public static object Name24(int u = 0) => new();
                    public static object Name26(int u = 0) => new();
                    public static object Name28(int u = 0, int n = 0) => new();
                }
                internal static class Name1
                {
                    public static object Name2(Name3 m, Name5 opt = Name5.Name6) => m;
                    public static object Name7(Name8 p, int u = 0) => p;
                    public static object Name16(Name17 v, int u = 0) => v;
                    public static object Name19(Name20 m, int u = 0) => m;
                    public static object Name22(object t, string s) => t;
                    public static object Name24(float v, Name5 opt = Name5.Name6) => v;
                    public static object Name26(Name26 c, Name5 opt = Name5.Name6) => c;
                }
                internal static class Holder
                {
                    private const float Name10 = 1f, Name11 = 2f, Name12 = 3f, Name13 = 4f, Name14 = 5f, Name15 = 6f;
                    private static float[] Name4(int n) => new float[n];
                    internal static EntryItem[] Build(int value1) =>
                    [
            // BEGIN_CITED
            new("…1", Name1.Name2(new Name3(3, 2, Name4(6)))),   // <- MUST-FIRE here
            new("…2", Name1.Name2(new Name3(2, 2, Name4(4)), Name5.Name6)),
            new("…3", Name1.Name2(new Name3(2, 2, Name4(4))), 2),
            new("…4", Name1.Name7(new Name8([]))),
            new("…5", Name1.Name7(new Name8([new Name9(1.5f, -2.5f)]))),
            new("…6", Name1.Name7(new Name8(
                [new Name9(Name10, Name11), new Name9(Name12, Name13), new Name9(Name14, Name15)]))),
            new("…7", Name1.Name7(new Name8([new Name9(1f, 2f)]), value1)),
            new("…8", Name1.Name7(new Name8([new Name9(1f, 2f)])), 3),
            new("…9", Name1.Name16(new Name17(0, []))),
            new("…10", Name1.Name16(new Name17(3, []))),
            new("…11", Name1.Name16(new Name17(2, [new Name18(0, 1, 2.5f)]))),
            new("…12", Name1.Name16(new Name17(
                4, [new Name18(0, 1, 2.5f), new Name18(1, 2, Name10), new Name18(3, 0, Name12)]))),
            new("…13", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)]), value1)),
            new("…14", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)])), 2),
            new("…15", Name1.Name19(new Name20([]))),
            new("…16", Name1.Name19(new Name20([new Name21(0, 1, 1.5f)]))),
            new("…17", Name1.Name19(new Name20(
                [new Name21(0, 2, Name10), new Name21(5, 1, Name11), new Name21(10, 3, Name12)]))),
            new("…18", Name1.Name19(new Name20([new Name21(2, 2, 3f)]), value1)),
            new("…19", Name1.Name19(new Name20([new Name21(2, 2, 3f)])), 2),
            new("…20", Name1.Name22(Name23.Name24(), "…21")),
            new("…22", Name1.Name22(Name23.Name24(value1), "…21")),
            new("…23", Name1.Name24(float.NaN)),
            new("…24", Name1.Name24(float.PositiveInfinity, Name5.Name25)),
            new("…25", Name1.Name24(float.NegativeInfinity)),
            new("…26", Name1.Name22(Name23.Name24(), "…21"), 2),
            new("…27", Name1.Name22(Name23.Boolean, "…28")),
            new("…29", Name1.Name22(Name23.Name26(value1), "…30")),
            new("…31", Name1.Name26(new Name26(float.NaN, 1f))),
            new("…32", Name1.Name26(new Name26(1f, float.PositiveInfinity), Name5.Name27)),
            // END_CITED
                    ];
                }
            }
            """";

        private const string Source0381 =
            """"
            using System;
            namespace CanonicalCase_0381
            {
                internal enum Name5 { Name6, Name25, Name27 }
                internal sealed record EntryItem(string Label, object Value, int Repeat = 1);
                internal sealed record Name3(int R, int C, float[] Data);
                internal sealed record Name9(float X, float Y);
                internal sealed record Name8(Name9[] Items);
                internal sealed record Name18(int I, int J, float V);
                internal sealed record Name17(int N, Name18[] Items);
                internal sealed record Name21(int R, int C, float V);
                internal sealed record Name20(Name21[] Items);
                internal sealed record Name26(float A, float B);
                internal static class Name23
                {
                    public static readonly object Boolean = new();
                    public static object Name24(int u = 0) => new();
                    public static object Name26(int u = 0) => new();
                    public static object Name28(int u = 0, int n = 0) => new();
                }
                internal static class Name1
                {
                    public static object Name2(Name3 m, Name5 opt = Name5.Name6) => m;
                    public static object Name7(Name8 p, int u = 0) => p;
                    public static object Name16(Name17 v, int u = 0) => v;
                    public static object Name19(Name20 m, int u = 0) => m;
                    public static object Name22(object t, string s) => t;
                    public static object Name24(float v, Name5 opt = Name5.Name6) => v;
                    public static object Name26(Name26 c, Name5 opt = Name5.Name6) => c;
                }
                internal static class Holder
                {
                    private const float Name10 = 1f, Name11 = 2f, Name12 = 3f, Name13 = 4f, Name14 = 5f, Name15 = 6f;
                    private static float[] Name4(int n) => new float[n];
                    internal static EntryItem[] Build(int value1) =>
                    [
            // BEGIN_CITED
            new("…1", Name1.Name2(new Name3(2, 2, Name4(4)), Name5.Name6)),   // <- MUST-FIRE here
            new("…2", Name1.Name2(new Name3(2, 2, Name4(4))), 2),
            new("…3", Name1.Name7(new Name8([]))),
            new("…4", Name1.Name7(new Name8([new Name9(1.5f, -2.5f)]))),
            new("…5", Name1.Name7(new Name8(
                [new Name9(Name10, Name11), new Name9(Name12, Name13), new Name9(Name14, Name15)]))),
            new("…6", Name1.Name7(new Name8([new Name9(1f, 2f)]), value1)),
            new("…7", Name1.Name7(new Name8([new Name9(1f, 2f)])), 3),
            new("…8", Name1.Name16(new Name17(0, []))),
            new("…9", Name1.Name16(new Name17(3, []))),
            new("…10", Name1.Name16(new Name17(2, [new Name18(0, 1, 2.5f)]))),
            new("…11", Name1.Name16(new Name17(
                4, [new Name18(0, 1, 2.5f), new Name18(1, 2, Name10), new Name18(3, 0, Name12)]))),
            new("…12", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)]), value1)),
            new("…13", Name1.Name16(new Name17(2, [new Name18(1, 0, 1f)])), 2),
            new("…14", Name1.Name19(new Name20([]))),
            new("…15", Name1.Name19(new Name20([new Name21(0, 1, 1.5f)]))),
            new("…16", Name1.Name19(new Name20(
                [new Name21(0, 2, Name10), new Name21(5, 1, Name11), new Name21(10, 3, Name12)]))),
            new("…17", Name1.Name19(new Name20([new Name21(2, 2, 3f)]), value1)),
            new("…18", Name1.Name19(new Name20([new Name21(2, 2, 3f)])), 2),
            new("…19", Name1.Name22(Name23.Name24(), "…20")),
            new("…21", Name1.Name22(Name23.Name24(value1), "…20")),
            new("…22", Name1.Name24(float.NaN)),
            new("…23", Name1.Name24(float.PositiveInfinity, Name5.Name25)),
            new("…24", Name1.Name24(float.NegativeInfinity)),
            new("…25", Name1.Name22(Name23.Name24(), "…20"), 2),
            new("…26", Name1.Name22(Name23.Boolean, "…27")),
            new("…28", Name1.Name22(Name23.Name26(value1), "…29")),
            new("…30", Name1.Name26(new Name26(float.NaN, 1f))),
            new("…31", Name1.Name26(new Name26(1f, float.PositiveInfinity), Name5.Name27)),
            new("…32", Name1.Name22(Name23.Name28(value1, 5), "…33")),
            // END_CITED
                    ];
                }
            }
            """";

        private const string Source0382 =
            """"
            using System;
            namespace CanonicalCase_0382
            {
                internal enum Name23 { Name24, Name26 }
                internal sealed record EntryItem(string Label, object Value, int Repeat = 1);
                internal sealed record Name3(int R, int C, float[] Data);
                internal sealed record Name7(float X, float Y);
                internal sealed record Name6(Name7[] Items);
                internal sealed record Name16(int I, int J, float V);
                internal sealed record Name15(int N, Name16[] Items);
                internal sealed record Name19(int R, int C, float V);
                internal sealed record Name18(Name19[] Items);
                internal sealed record Name25(float A, float B);
                internal static class Name21
                {
                    public static readonly object Boolean = new();
                    public static object Name22(int u = 0) => new();
                    public static object Name25(int u = 0) => new();
                    public static object Name27(int u = 0, int n = 0) => new();
                }
                internal static class Name1
                {
                    public static object Name2(Name3 m) => m;
                    public static object Name5(Name6 p, int u = 0) => p;
                    public static object Name14(Name15 v, int u = 0) => v;
                    public static object Name17(Name18 m, int u = 0) => m;
                    public static object Name20(object t, string s) => t;
                    public static object Name22(float v, Name23 opt = Name23.Name24) => v;
                    public static object Name25(Name25 c, Name23 opt = Name23.Name24) => c;
                }
                internal static class Holder
                {
                    private const float Name8 = 1f, Name9 = 2f, Name10 = 3f, Name11 = 4f, Name12 = 5f, Name13 = 6f;
                    private static float[] Name4(int n) => new float[n];
                    internal static EntryItem[] Build(int value1) =>
                    [
            // BEGIN_CITED
            new("…1", Name1.Name2(new Name3(2, 2, Name4(4))), 2),   // <- MUST-FIRE here
            new("…2", Name1.Name5(new Name6([]))),
            new("…3", Name1.Name5(new Name6([new Name7(1.5f, -2.5f)]))),
            new("…4", Name1.Name5(new Name6(
                [new Name7(Name8, Name9), new Name7(Name10, Name11), new Name7(Name12, Name13)]))),
            new("…5", Name1.Name5(new Name6([new Name7(1f, 2f)]), value1)),
            new("…6", Name1.Name5(new Name6([new Name7(1f, 2f)])), 3),
            new("…7", Name1.Name14(new Name15(0, []))),
            new("…8", Name1.Name14(new Name15(3, []))),
            new("…9", Name1.Name14(new Name15(2, [new Name16(0, 1, 2.5f)]))),
            new("…10", Name1.Name14(new Name15(
                4, [new Name16(0, 1, 2.5f), new Name16(1, 2, Name8), new Name16(3, 0, Name10)]))),
            new("…11", Name1.Name14(new Name15(2, [new Name16(1, 0, 1f)]), value1)),
            new("…12", Name1.Name14(new Name15(2, [new Name16(1, 0, 1f)])), 2),
            new("…13", Name1.Name17(new Name18([]))),
            new("…14", Name1.Name17(new Name18([new Name19(0, 1, 1.5f)]))),
            new("…15", Name1.Name17(new Name18(
                [new Name19(0, 2, Name8), new Name19(5, 1, Name9), new Name19(10, 3, Name10)]))),
            new("…16", Name1.Name17(new Name18([new Name19(2, 2, 3f)]), value1)),
            new("…17", Name1.Name17(new Name18([new Name19(2, 2, 3f)])), 2),
            new("…18", Name1.Name20(Name21.Name22(), "…19")),
            new("…20", Name1.Name20(Name21.Name22(value1), "…19")),
            new("…21", Name1.Name22(float.NaN)),
            new("…22", Name1.Name22(float.PositiveInfinity, Name23.Name24)),
            new("…23", Name1.Name22(float.NegativeInfinity)),
            new("…24", Name1.Name20(Name21.Name22(), "…19"), 2),
            new("…25", Name1.Name20(Name21.Boolean, "…26")),
            new("…27", Name1.Name20(Name21.Name25(value1), "…28")),
            new("…29", Name1.Name25(new Name25(float.NaN, 1f))),
            new("…30", Name1.Name25(new Name25(1f, float.PositiveInfinity), Name23.Name26)),
            new("…31", Name1.Name20(Name21.Name27(value1, 5), "…32")),
            new("…33", Name1.Name20(Name21.Name27(), "…32")),
            // END_CITED
                    ];
                }
            }
            """";

        private const string Source0383 =
            """"
            using System;
            using System.Globalization;
            using System.IO;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_0383
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static string Name1(IntPtr value1, string value2)
            {
                if (OperatingSystem.IsWindows() || !NativeLibrary.TryGetExport(value1, "…1", out var value3))
                    return value2;
                try
                {
                    var value4 = unchecked((ulong)value3.ToInt64());
                    foreach (var value5 in File.ReadLines("…2"))
                    {
                        var value6 = value5.Split(' ', 6, StringSplitOptions.RemoveEmptyEntries);
                        if (value6.Length < 6)   // <- MUST-FIRE here
                            continue;
                        var value7 = value6[0].Split('-');
                        if (value7.Length == 2 &&
                            ulong.TryParse(value7[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value8) &&
                            ulong.TryParse(value7[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value9) &&
                            value4 >= value8 && value4 < value9)
                        {
                            return value6[5].Trim();
                        }
                    }
                }
                catch (IOException)
                {
                }
                return value2;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0384 =
            """"
            using System;
            using System.Runtime.Intrinsics;
            namespace CanonicalCase_0384
            {
                internal static partial class Holder
                {
                    internal static partial class Name4
                    {
                        public static bool Name6(Vector128<float> v) => true;
                        public static Vector128<float> Name7(Vector128<float> a, Vector128<float> b) => a + b;
                        public static Vector128<float> Name8(Vector128<float> a, Vector128<float> b) => a - b;
                    }
                    private static void Name10(int a, ReadOnlySpan<float> b, ReadOnlySpan<float> c, bool d, bool e, float[] f, int g, float h, float[]? i, bool[]? j) { }
            // BEGIN_CITED
            internal static partial class Name4
            {
                internal const int Name5 = 4;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            }

            private static void Name1(
                int value1,
                ReadOnlySpan<float> value2,
                ReadOnlySpan<float> value3,
                bool value4,
                bool value5,
                float[] value6,
                int value7,
                float value8,
                float[]? value9,
                bool[]? value10)
            {
                var value11 = Vector128.Create(value6[0]);
                var value12 = Vector128.Create(value6[1]);
                var value13 = 0;
                for (; value13 <= value7 - Name4.Name5; value13 += Name4.Name5)
                {
                    var value14 = value4 ? Vector128.Create<float>(value2[value13..]) : value11;
                    var value15 = value5 ? Vector128.Create<float>(value3[value13..]) : value12;
                    if (Name4.Name6(value14) && Name4.Name6(value15))
                    {
                        var value16 = value1 == 1
                            ? Name4.Name7(value14, value15)
                            : Name4.Name8(value14, value15);
                        if (value9 is not null)
                            value16.CopyTo(value9.AsSpan(value13));
                        if (value10 is not null)
                            value10.AsSpan(value13, Name4.Name5).Fill(true);
                    }
                    else
                    {
                        for (var value17 = 0; value17 < Name4.Name5; value17++)
                            Name10(value1, value2, value3, value4, value5, value6, value13 + value17, value8, value9, value10);
                    }
                }
                for (; value13 < value7; value13++)
                    Name10(value1, value2, value3, value4, value5, value6, value13, value8, value9, value10);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0385 =
            """"
            using System;
            namespace CanonicalCase_0385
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
                var value7 = value6 - 23 < -149 ? -149 : value6 - 23;   // <- MUST-FIRE here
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
                    if (value12 >= 255)
                        return float.PositiveInfinity;
                    return BitConverter.Int32BitsToSingle((value12 << 23) | (int)(value9 - (1L << 23)));
                }
                return BitConverter.Int32BitsToSingle((int)value9);
            }
            // END_CITED
                }
            }
            """";

        private const string Source0386 =
            """"
            namespace CanonicalCase_0386
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static double Name1(double value1, double value2)
            {
                var value3 = value1 < 0d ? -value1 : value1;
                var value4 = value2 < 0d ? -value2 : value2;
                var value5 = value3 > value4 ? value3 : value4;
                return value5 > 1d ? value5 : 1d;   // <- MUST-FIRE here
            }
            // END_CITED
                }
            }
            """";

        private const string Source0387 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_0387
            {
                internal sealed class Name2 { public int Name4; }
                internal static class Holder
                {
                    private static List<int>[] Name3(Name2 g) => [];
            // BEGIN_CITED
            public static int Name1(Name2 value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                var value2 = Name3(value1);
                var value3 = new bool[value1.Name4];
                var value4 = 0;
                var value5 = new int[value1.Name4];
                for (var value6 = 0; value6 < value1.Name4; value6++)
                {
                    if (value3[value6])   // <- MUST-NOT-FIRE here
                        continue;
                    value4++;
                    var value7 = 0;
                    var value8 = 0;
                    value5[value8++] = value6;
                    value3[value6] = true;
                    while (value7 < value8)
                    {
                        var value9 = value5[value7++];
                        foreach (ref readonly var value10 in CollectionsMarshal.AsSpan(value2[value9]))
                        {
                            if (value3[value10])
                                continue;
                            value3[value10] = true;
                            value5[value8++] = value10;
                        }
                    }
                }
                return value4;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0388 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Text.Json;
            namespace CanonicalCase_0388
            {
                internal enum Name1 { Item }
                internal static class Holder
                {
            // BEGIN_CITED
            internal static Dictionary<string, Name1> Name2(string value1, string value2)
            {
                var value3 = new Dictionary<string, Name1>(StringComparer.Ordinal);
                using var value4 = JsonDocument.Parse(value1);
                foreach (var value5 in value4.RootElement.GetProperty("…1").EnumerateArray())
                {
                    if (!string.Equals(value5.GetProperty("…2").GetString(), "…3", StringComparison.Ordinal) ||   // <- MUST-NOT-FIRE here
                        !string.Equals(value5.GetProperty("…4").GetString(), value2, StringComparison.Ordinal))
                    {
                        continue;
                    }
                    var value6 = value5.GetProperty("…5").GetString() + "…6" + value5.GetProperty("…7").GetString();
                    if (Enum.TryParse<Name1>(value5.GetProperty("…8").GetString(), ignoreCase: true, out var value8))
                        value3[value6] = value8;
                }
                return value3;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0389 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0389
            {
                internal static class Holder
                {
            // BEGIN_CITED
            private static int Name1(IReadOnlyList<string> value1, string value2)
            {
                for (var value3 = 0; value3 < value1.Count; value3++)
                {
                    if (string.Equals(value1[value3], value2, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        return value3;
                }
                throw new InvalidOperationException($"…1");
            }
            // END_CITED
                }
            }
            """";

        private const string Source0390 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_0390
            {
                internal enum Name9 { Name10, Constant, Input }
                internal enum Name17 { Name18, Name19, Name27, Other }
                internal sealed record Name1(string A, int B, int C, int D, int E, int F, int G);
                internal sealed class Node0390
                {
                    public Name9 Name8;
                    public int Name12;
                    public string? Name13;
                    public float ConstantValue;
                    public bool StaticDomainInvalid;
                }
                internal sealed class Name3 { public List<Node0390> Name7 = []; }
                internal sealed class Name4 { public bool[] Name11 = []; public float[] Slots = []; }
                internal sealed class Name5 { public int Name23, Name32; }
                internal sealed class Name6 { }
                internal sealed class OpInfo { public Name17 Name16; public int Name29; }
                internal static class Name14 { public static OpInfo Name15(string s) => new(); }
                internal sealed class Sub21 { public int Name22; }
                internal sealed class Built11 { public Sub21 Name21 = new(); public int Name24, Name25, Name26; }
                internal static class Name30 { public static int Name31(int a, int b, int c, out long d) { d = 1L; return a; } }
                internal static class Holder
                {
                    private const string Name33 = "x";
                    private static Built11 Name20(Node0390 a, Name4 b, Name5 c, bool d, Name6 e) => new();
                    private static int Name28(Node0390 a, int b, Name4 c, int d) => 0;

                    internal static List<Name1> BuildAndPlan(Name3 program, Name4 state, int[] scratch, Name5 cfg, bool flag, Name6 ctx)
                    {
                        foreach (var node in program.Name7)
                        {
                            if (node.Name8 is Name9.Constant or Name9.Input)
                                state.Slots[node.Name12] = node.ConstantValue;
                            else if (node.StaticDomainInvalid)
                                state.Name11[node.Name12] = true;
                        }
                        return Name2(program, state, scratch, cfg, flag, ctx);
                    }
            // BEGIN_CITED
            private static List<Name1> Name2(
                Name3 value1,
                Name4 value2,
                int[] value3,
                Name5 value4,
                bool value5,
                Name6 value6)
            {
                var value7 = new List<Name1>();
                foreach (var value8 in value1.Name7)
                {
                    if (value8.Name8 != Name9.Name10 || value2.Name11[value8.Name12])   // <- MUST-NOT-FIRE here
                        continue;
                    var value9 = value8.Name13!;
                    var value10 = Name14.Name15(value9).Name16;
                    if (value10 is Name17.Name18 or Name17.Name19)
                    {
                        var value11 = Name20(value8, value2, value4, value5, value6);
                        value7.Add(new Name1(
                            value9,
                            value8.Name12,
                            value11.Name21.Name22,
                            value4.Name23,
                            value11.Name24,
                            value11.Name25,
                            value11.Name26));
                    }
                    else
                    {
                        var value12 = value10 == Name17.Name27
                            ? Name28(value8, Name14.Name15(value9).Name29, value2, value4.Name23)
                            : 0;
                        var value13 = 1L;
                        var value14 = 1;
                        string? value15 = null;
                        if (value12 > 0)
                        {
                            value14 = Name30.Name31(value12, value4.Name23, value4.Name32, out value13);
                            value15 = value14 < value13 ? Name33 : null;
            // END_CITED
                            _ = value15;
            // BEGIN_CITED
                        }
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

        private const string Source0391 =
            """"
            namespace CanonicalCase_0391_Defs
            {
                internal static class Name4
                {
                    internal static class Name5
                    {
                        internal enum Name6 { A, B }
                    }
                }
            }
            namespace CanonicalCase_0391
            {
                using CanonicalCase_0391_Defs;
                using static CanonicalCase_0391_Defs.Name4.Name5;
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(System.Collections.Generic.List<Name4.Name5.Name6> value1, Name6 value)
            {
                for (var value2 = 0; value2 < value1.Count; value2++)
                    if (value1[value2] == value)   // <- MUST-NOT-FIRE here
                        return true;
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0392 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0392
            {
                internal enum Name6 { Name7, Other }
                internal sealed class Name2 { public Name6 Name5; public string? Name8; }
                internal static class Name3 { public static readonly string[] Name4 = []; }
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(IReadOnlyList<Name2> value1)
            {
                var value2 = new HashSet<string>(Name3.Name4, StringComparer.Ordinal);
                foreach (var value3 in value1)
                {
                    if (value3.Name5 == Name6.Name7 && value2.Contains(value3.Name8!))   // <- MUST-NOT-FIRE here
                        return true;
                }
                return false;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0393 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0393
            {
                internal enum Name10 { Name11, Constant, Operation }
                internal sealed class Shape14 { public bool Name15(Shape14 other) => true; }
                internal sealed class Name2 { public Shape14 Name14 = new(); }
                internal sealed class Node0393
                {
                    public Name10 Name9;
                    public string? Name12;
                    public Shape14 Name14 = new();
                    public int Name16;
                    public Name2? ConstantData;
                }
                internal sealed class Prog0393 { public List<Node0393> Name8 = []; }
                internal static class Name4 { public static void Name5(int a, int b) { } }
                internal static class Name17
                {
                    public static void Name18(object a, long b, long c, ulong d, ulong e, long f, Name2 g) { }
                    public static void LaunchOperation(object a, int slot) { }
                }
                internal static class DictExt0393
                {
                    extension(IReadOnlyDictionary<string, Name2> d)
                    {
                        public int Name6 => d.Count;
                    }
                }
                internal sealed class Holder
                {
                    private readonly object value2 = new();
                    private bool value3;
                    private readonly Prog0393 value5 = new();
                    private readonly long[] value7 = [0L];
                    private ulong value8;
                    private readonly object value9 = new();
                    private readonly long[] value10 = [0L];
                    private readonly long[] value11 = [0L];
                    private bool value12;
                    private int Name7;
                    private int Name19;
                    private void Name3() { }

                    public void WriteConstantsAtBuild()
                    {
                        foreach (var node in value5.Name8)
                        {
                            if (node.Name9 == Name10.Constant && node.ConstantData is not null)
                                Name17.Name18(value9, value10[node.Name16], value7[node.Name16], 0ul, 0ul, value11[node.Name16], node.ConstantData);
                        }
                    }

                    public void LaunchOperations()
                    {
                        foreach (var node in value5.Name8)
                        {
                            if (node.Name9 == Name10.Operation)
                                Name17.LaunchOperation(value9, node.Name16);
                        }
                    }
            // BEGIN_CITED
            public void Name1(IReadOnlyDictionary<string, Name2> value1)
            {
                ArgumentNullException.ThrowIfNull(value1);
                lock (value2)
                {
                    Name3();
                    if (value3)
                        throw new InvalidOperationException("…1");
                    Name4.Name5(value1.Name6, Name7);
                    foreach (var value4 in value5.Name8)
                    {
                        if (value4.Name9 != Name10.Name11)   // <- MUST-NOT-FIRE here
                            continue;
                        if (!value1.TryGetValue(value4.Name12!, out var value))
                            throw new KeyNotFoundException($"…2");
                        if (!value4.Name14.Name15(value.Name14))
                        {
                            throw new InvalidOperationException(
                                $"…3");
                        }
                        var value6 = value7[value4.Name16] < 0
                            ? 0ul
                            : checked(value8 + (ulong)value7[value4.Name16]);
                        Name17.Name18(
                            value9,
                            value10[value4.Name16],
                            value7[value4.Name16],
                            value6,
                            0ul,
                            value11[value4.Name16],
                            value);
                        Name19++;
                    }
                    value12 = true;
                }
            }
            // END_CITED
                }
            }
            """";

        private const string Source0394 =
            """"
            using System;
            namespace CanonicalCase_0394
            {
                internal sealed class OpEntry { public string Name5 = string.Empty; }
                internal sealed class Catalog3 { public OpEntry[] Name4 = []; }
                internal static class Name2 { public static readonly Catalog3 Name3 = new(); }
                internal static class Holder
                {
            // BEGIN_CITED
            private static void Name1(string value1)
            {
                foreach (var value2 in Name2.Name3.Name4)
                {
                    if (string.Equals(value2.Name5, value1, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                        return;
                }
                throw new ArgumentException($"…1", nameof(value1));
            }
            // END_CITED
                }
            }
            """";

        private const string Source0395 =
            """"
            namespace CanonicalCase_0395
            {
                internal readonly struct Cell0395 { public float Name6 => 0f; public float Name7 => 0f; }
                internal sealed class Name2
                {
                    public int Name3;
                    public int Name4;
                    public Cell0395 this[int r, int c] => default;
                }
                internal static class Holder
                {
                    private static bool Name5(float a, float b, float c) => a == b;
            // BEGIN_CITED
            private static bool Name1(
                Name2 value1,
                Name2 value2,
                float value3)
            {
                if (value1.Name3 != value2.Name3 || value1.Name4 != value2.Name4)
                    return false;
                for (var value4 = 0; value4 < value1.Name3; value4++)
                    for (var value5 = 0; value5 < value1.Name4; value5++)
                        if (!Name5(value1[value4, value5].Name6, value2[value4, value5].Name6, value3) ||   // <- MUST-NOT-FIRE here
                            !Name5(value1[value4, value5].Name7, value2[value4, value5].Name7, value3))
                            return false;
                return true;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0396 =
            """"
            namespace CanonicalCase_0396
            {
                internal readonly struct Pt0396 { public float Name4 => 0f; public float Name5 => 0f; }
                internal sealed class Name2
                {
                    public int Count;
                    public Pt0396 this[int i] => default;
                }
                internal static class Holder
                {
                    private static bool Name3(float a, float b, float c) => a == b;
            // BEGIN_CITED
            private static bool Name1(Name2 value1, Name2 value2, float value3)
            {
                if (value1.Count != value2.Count)
                    return false;
                for (var value4 = 0; value4 < value1.Count; value4++)
                    if (!Name3(value1[value4].Name4, value2[value4].Name4, value3) ||   // <- MUST-NOT-FIRE here
                        !Name3(value1[value4].Name5, value2[value4].Name5, value3))
                        return false;
                return true;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0397 =
            """"
            namespace CanonicalCase_0397
            {
                internal static class Name2
                {
                    public static class Name3
                    {
                        public sealed class Name4
                        {
                            public int Count;
                            public int this[int i] => 0;
                        }
                    }
                }
                internal static class Holder
                {
            // BEGIN_CITED
            private static bool Name1(Name2.Name3.Name4 value1, Name2.Name3.Name4 value2)
            {
                if (value1.Count != value2.Count)
                    return false;
                for (var value3 = 0; value3 < value1.Count; value3++)
                    if (value1[value3] != value2[value3])   // <- MUST-NOT-FIRE here
                        return false;
                return true;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0398 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0398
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
                    if (!value8[value6])   // <- MUST-NOT-FIRE here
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
                        else if (value2 != value7.Name8)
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

        private const string Source0399 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0399
            {
                internal sealed class Name2 { public string? Name3; public string? Name5; }
                internal sealed class Entry0399
                {
                    public string Name3 = string.Empty;
                    public string Name5 = string.Empty;
                    public bool Name6(string s) => false;
                }
                internal static class Holder
                {
                    private static readonly List<Entry0399> Name4 = [];
                    private const string Name7 = "default";
            // BEGIN_CITED
            private static string Name1(
                Name2 value1,
                string value2)
            {
                if (value1.Name3 is not null)
                    return value1.Name3;
                var value3 = Name4;
                if (value1.Name5 is not null)
                {
                    for (var value4 = 0; value4 < value3.Count; value4++)
                    {
                        var value5 = value3[value4];
                        if (!string.Equals(value1.Name5, value5.Name5, StringComparison.Ordinal))
                            continue;
                        return value5.Name6(value2)
                            ? value5.Name3
                            : Name7;
                    }
                    return string.Empty;
                }
                for (var value4 = 0; value4 < value3.Count; value4++)
                {
                    if (value3[value4].Name6(value2))   // <- MUST-NOT-FIRE here
                        return string.Empty;
                }
                return Name7;
            }
            // END_CITED
                }
            }
            """";

        private const string Source0400 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_0400
            {
                internal sealed class Name2 { public string Dictionary = string.Empty; public string Name5 = string.Empty; }
                internal sealed class Entry0400 { public string Name4 = string.Empty; public string Name5 = string.Empty; }
                internal static class Holder
                {
                    private static readonly List<Entry0400> Name3 = [];
            // BEGIN_CITED
            private static bool Name1(Name2 value1)
            {
                var value2 = Name3;
                for (var value3 = 0; value3 < value2.Count; value3++)
                {
                    if (string.Equals(value1.Dictionary, value2[value3].Name4, StringComparison.Ordinal) &&   // <- MUST-NOT-FIRE here
                        string.Equals(value1.Name5, value2[value3].Name5, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
                return false;
            }
            // END_CITED
                }
            }
            """";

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

        [Fact(DisplayName = "CC-0366")]
        public Task CC0366Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0366",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0366);

        [Fact(DisplayName = "CC-0367")]
        public Task CC0367Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0367",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0367);

        [Fact(DisplayName = "CC-0368")]
        public Task CC0368Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0368",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0368);

        [Fact(DisplayName = "CC-0369")]
        public Task CC0369Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0369",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0369);

        [Fact(DisplayName = "CC-0370")]
        public Task CC0370Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0370",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0370);

        [Fact(DisplayName = "CC-0371")]
        public Task CC0371Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0371",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0371);

        [Fact(DisplayName = "CC-0372")]
        public Task CC0372Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0372",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0372);

        [Fact(DisplayName = "CC-0373")]
        public Task CC0373Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0373",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0373);

        [Fact(DisplayName = "CC-0374")]
        public Task CC0374Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0374",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0374);

        [Fact(DisplayName = "CC-0375")]
        public Task CC0375Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0375",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0375);

        [Fact(DisplayName = "CC-0376")]
        public Task CC0376Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0376",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0376);

        [Fact(DisplayName = "CC-0377")]
        public Task CC0377Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0377",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source0377);

        [Fact(DisplayName = "CC-0378")]
        public Task CC0378Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0378",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0378);

        [Fact(DisplayName = "CC-0379")]
        public Task CC0379Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0379",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0379);

        [Fact(DisplayName = "CC-0380")]
        public Task CC0380Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0380",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0380);

        [Fact(DisplayName = "CC-0381")]
        public Task CC0381Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0381",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0381);

        [Fact(DisplayName = "CC-0382")]
        public Task CC0382Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0382",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0382);

        [Fact(DisplayName = "CC-0383")]
        public Task CC0383Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0383",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0383);

        [Fact(DisplayName = "CC-0384")]
        public Task CC0384Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (Overwatch Ruling A, e83504740): L1a reports a bounding const once at its declaration; pure const-reference use mark(s) dropped.
                "CC-0384",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0384);

        [Fact(DisplayName = "CC-0385")]
        public Task CC0385Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0385",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0385);

        [Fact(DisplayName = "CC-0386")]
        public Task CC0386Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0386",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source0386);

        [Fact(DisplayName = "CC-0387")]
        public Task CC0387Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0387",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0387);

        [Fact(DisplayName = "CC-0388")]
        public Task CC0388Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0388",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0388);

        [Fact(DisplayName = "CC-0389")]
        public Task CC0389Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0389",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0389);

        [Fact(DisplayName = "CC-0390")]
        public Task CC0390Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0390",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0390);

        [Fact(DisplayName = "CC-0391")]
        public Task CC0391Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0391",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0391);

        [Fact(DisplayName = "CC-0392")]
        public Task CC0392Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0392",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0392);

        [Fact(DisplayName = "CC-0393")]
        public Task CC0393Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0393",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0393);

        [Fact(DisplayName = "CC-0394")]
        public Task CC0394Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0394",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0394);

        [Fact(DisplayName = "CC-0395")]
        public Task CC0395Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0395",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0395);

        [Fact(DisplayName = "CC-0396")]
        public Task CC0396Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0396",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0396);

        [Fact(DisplayName = "CC-0397")]
        public Task CC0397Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0397",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0397);

        [Fact(DisplayName = "CC-0398")]
        public Task CC0398Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0398",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0398);

        [Fact(DisplayName = "CC-0399")]
        public Task CC0399Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0399",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0399);

        [Fact(DisplayName = "CC-0400")]
        public Task CC0400Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0400",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0400);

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
    }
}
