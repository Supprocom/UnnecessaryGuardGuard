using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch16Tests
    {
        private const string Source0690 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0690
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name2 = 4;
                }
                internal static unsafe partial class Name3
                {
                    public static float Name4(float value32, float value33) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static long Name7(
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
                    var value11 = value8 - (long)Name1.Name2 - (value5 > 0 ? value5 : 0L);
                    var value12 = Vector128.Create(float.MaxValue);
                    ref var value13 = ref MemoryMarshal.GetReference(value1);
                    ref var value14 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetReference(value6));
                    uint value15 = 0;
                    var value16 = (int)Name3.Name4(value10, (long)value8);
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
                        }

                        value15 += Name5(ref value14, value16, value19, value12) + Name5(ref value14, value16 + 4, value20, value12) + Name5(ref value14, value16 + 8, value21, value12) + Name5(ref value14, value16 + 12, value22, value12)
                            + Name5(ref value14, value16 + 16, value23, value12) + Name5(ref value14, value16 + 20, value24, value12) + Name5(ref value14, value16 + 24, value25, value12) + Name5(ref value14, value16 + 28, value26, value12);
                    }

                    for (; value16 <= value11; value16 += Name1.Name2)
                    {
                        var value28 = (nuint)(value16 + (long)value4);
                        var value29 = Vector128<float>.Zero;
                        for (var value30 = 0; value30 < value9; value30++)
                            value29 += Vector128.LoadUnsafe(ref value13, value28 + (nuint)value30);
                        value15 += Name5(ref value14, value16, value29, value12);
                    }

                    long value31 = 0;
                    for (; value16 < value8; value16++)
                    {
                        if (!value6[value16])   // <- MUST-NOT-FIRE here
                            continue;
                        value31++;
                        value6[value16] = Name6(value1, value2, value3, value16, value4, value5, out _);
                    }

                    value7 += value31;
                    return value15 + value31;
                }
            // END_CITED
                    internal static bool Name6(global::System.ReadOnlySpan<float> value34, global::System.ReadOnlySpan<bool> value35, global::System.ReadOnlySpan<float> value36, int value37, int value38, int value39, scoped out float value40) { value40 = default!; return default!; }
                    private static uint Name5(ref byte value41, int value42, global::System.Runtime.Intrinsics.Vector128<float> value43, global::System.Runtime.Intrinsics.Vector128<float> value44) { return default!; }
                }
            }

            """";

        private const string Source0691 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0691
            {
                internal static unsafe partial class Name4
                {
                    public static float Name6(float value37) { return value37; }
                    public static float Name5(float value38, float value39) { return value38 + value39; }
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static void Name8(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    int value6,
                    int value7,
                    Span<bool> value8,
                    ref long value9,
                    ref long value10)
                {
                    var value11 = value7 - value6 + 1;
                    value9 += value11;
                    if (value11 <= Name1)
                    {
                        for (var value12 = value6; value12 <= value7; value12++)
                            value8[value12] = Name2(value1, value2, value3, value12, value4, value5, out _);
                        value10 += value11;
                        return;
                    }

                    var value13 = (long)value5 - value4 + 1;
                    var value14 = value6 + (long)value4;
                    var value15 = (int)(value11 - 1L + value13);
                    var value16 = System.Buffers.ArrayPool<float>.Shared.Rent(value15 + 1);
                    var value17 = System.Buffers.ArrayPool<int>.Shared.Rent(value15 + 1);
                    var value18 = System.Buffers.ArrayPool<int>.Shared.Rent(value15 + 1);
                    try
                    {
                        var value19 = 0f;
                        var value20 = 0f;
                        var value21 = 0f;
                        value16[0] = 0f;
                        for (var value22 = 0; value22 < value15; value22++)
                        {
                            var value23 = value1[(int)(value14 + value22)] * Name3;
                            value19 += value23;
                            value16[value22 + 1] = value19;
                            value20 = Name4.Name5(value20, Name4.Name6(value19));
                            value21 = Name4.Name5(value21, Name4.Name6(value23));
                        }

                        
                        const float value24 = 1.1920929e-7f;
                        var value25 = 2f * (value15 + 2f) * value24 * value20
                            + (value13 + 2f) * value24 * value13 * value21
                            + value15 * 1.1754943e-38f
                            + Name7 * 2.4e-7f;
                        var value26 = 0;
                        var value27 = 0;
                        var value28 = 0;
                        var value29 = 0;
                        var value30 = 1;
                        for (var value31 = value6; value31 <= value7; value31++)
                        {
                            var value32 = value31 - value6;
                            var value33 = value32 + (int)value13;
                            for (; value30 <= value33; value30++)
                            {
                                var value34 = value16[value30];
                                while (value27 > value26 && value16[value17[value27 - 1]] <= value34)
                                    value27--;
                                value17[value27++] = value30;
                                while (value29 > value28 && value16[value18[value29 - 1]] >= value34)
                                    value29--;
                                value18[value29++] = value30;
                            }

                            while (value17[value26] <= value32)
                                value26++;
                            while (value18[value28] <= value32)
                                value28++;
                            var value35 = value16[value32];
                            var value36 = Name4.Name5(value16[value17[value26]] - value35, value35 - value16[value18[value28]]);
                            if (value36 + value25 < Name7)   // <- MUST-FIRE here
                                continue;
                            if (value36 - value25 > Name7)
                            {
                                value8[value31] = false;
                                continue;
                            }

                            value10++;
                            value8[value31] = Name2(value1, value2, value3, value31, value4, value5, out _);
                        }
                    }
                    finally
                    {
                        System.Buffers.ArrayPool<float>.Shared.Return(value16);
                        System.Buffers.ArrayPool<int>.Shared.Return(value17);
                        System.Buffers.ArrayPool<int>.Shared.Return(value18);
                    }
                }
            // END_CITED
                    internal static bool Name2(global::System.ReadOnlySpan<float> value40, global::System.ReadOnlySpan<bool> value41, global::System.ReadOnlySpan<float> value42, int value43, int value44, int value45, scoped out float value46) { value46 = value43; return value43 > 0; }
                    private const int Name1 = 8;
                    private const float Name3 = 4.9303807E-32f;
                    private const float Name7 = 16777216f;
                }
            }

            """";

        private const string Source0692 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0692
            {
                internal static unsafe partial class Name4
                {
                    public static float Name6(float value37) { return value37; }
                    public static float Name5(float value38, float value39) { return value38 + value39; }
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static void Name8(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    int value6,
                    int value7,
                    Span<bool> value8,
                    ref long value9,
                    ref long value10)
                {
                    var value11 = value7 - value6 + 1;
                    value9 += value11;
                    if (value11 <= Name1)
                    {
                        for (var value12 = value6; value12 <= value7; value12++)
                            value8[value12] = Name2(value1, value2, value3, value12, value4, value5, out _);
                        value10 += value11;
                        return;
                    }

                    var value13 = (long)value5 - value4 + 1;
                    var value14 = value6 + (long)value4;
                    var value15 = (int)(value11 - 1L + value13);
                    var value16 = System.Buffers.ArrayPool<float>.Shared.Rent(value15 + 1);
                    var value17 = System.Buffers.ArrayPool<int>.Shared.Rent(value15 + 1);
                    var value18 = System.Buffers.ArrayPool<int>.Shared.Rent(value15 + 1);
                    try
                    {
                        var value19 = 0f;
                        var value20 = 0f;
                        var value21 = 0f;
                        value16[0] = 0f;
                        for (var value22 = 0; value22 < value15; value22++)
                        {
                            var value23 = value1[(int)(value14 + value22)] * Name3;
                            value19 += value23;
                            value16[value22 + 1] = value19;
                            value20 = Name4.Name5(value20, Name4.Name6(value19));
                            value21 = Name4.Name5(value21, Name4.Name6(value23));
                        }

                        
                        const float value24 = 1.1920929e-7f;
                        var value25 = 2f * (value15 + 2f) * value24 * value20
                            + (value13 + 2f) * value24 * value13 * value21
                            + value15 * 1.1754943e-38f
                            + Name7 * 2.4e-7f;
                        var value26 = 0;
                        var value27 = 0;
                        var value28 = 0;
                        var value29 = 0;
                        var value30 = 1;
                        for (var value31 = value6; value31 <= value7; value31++)
                        {
                            var value32 = value31 - value6;
                            var value33 = value32 + (int)value13;
                            for (; value30 <= value33; value30++)
                            {
                                var value34 = value16[value30];
                                while (value27 > value26 && value16[value17[value27 - 1]] <= value34)
                                    value27--;
                                value17[value27++] = value30;
                                while (value29 > value28 && value16[value18[value29 - 1]] >= value34)
                                    value29--;
                                value18[value29++] = value30;
                            }

                            while (value17[value26] <= value32)
                                value26++;
                            while (value18[value28] <= value32)
                                value28++;
                            var value35 = value16[value32];
                            var value36 = Name4.Name5(value16[value17[value26]] - value35, value35 - value16[value18[value28]]);
                            if (value36 + value25 < Name7)
                                continue;
                            if (value36 - value25 > Name7)   // <- MUST-FIRE here
                            {
                                value8[value31] = false;
                                continue;
                            }

                            value10++;
                            value8[value31] = Name2(value1, value2, value3, value31, value4, value5, out _);
                        }
                    }
                    finally
                    {
                        System.Buffers.ArrayPool<float>.Shared.Return(value16);
                        System.Buffers.ArrayPool<int>.Shared.Return(value17);
                        System.Buffers.ArrayPool<int>.Shared.Return(value18);
                    }
                }
            // END_CITED
                    internal static bool Name2(global::System.ReadOnlySpan<float> value40, global::System.ReadOnlySpan<bool> value41, global::System.ReadOnlySpan<float> value42, int value43, int value44, int value45, scoped out float value46) { value46 = value43; return value43 > 0; }
                    private const int Name1 = 8;
                    private const float Name3 = 4.9303807E-32f;
                    private const float Name7 = 16777216f;
                }
            }

            """";

        private const string Source0693 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0693
            {
                internal static unsafe partial class Name1
                {
                    public static int Name3(int value48, int value49) { return default!; }
                    public static int Name2(int value50, int value51) { return default!; }
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static void Name10(
                    float[] value1,
                    int[] value2,
                    int[] value3,
                    float[] value4,
                    bool[] value5,
                    int value6,
                    int value7,
                    int value8,
                    float value9,
                    bool value10)
                {
                    var value11 = Name1.Name2(0, -value7);
                    var value12 = Name1.Name3(value6 - 1, value6 - 1 - value8);
                    if (value11 > value12)
                    {
                        value4.AsSpan(0, value6).Fill(value9);
                        value5.AsSpan(0, value6).Clear();
                        return;
                    }

                    value4.AsSpan(0, value11).Fill(value9);
                    value5.AsSpan(0, value11).Clear();
                    value4.AsSpan(value12 + 1, value6 - value12 - 1).Fill(value9);
                    value5.AsSpan(value12 + 1, value6 - value12 - 1).Clear();

                    
                    var value13 = Name1.Name3(value7, 0);
                    var value14 = Name1.Name2(value8, 0);
                    var value15 = value11;
                    if (Name4.Name5 && value12 - value11 + 1 >= Name4.Name6)
                    {
                        ref var value16 = ref MemoryMarshal.GetArrayDataReference(value1);
                        ref var value17 = ref MemoryMarshal.GetArrayDataReference(value2);
                        ref var value18 = ref MemoryMarshal.GetArrayDataReference(value3);
                        ref var value19 = ref MemoryMarshal.GetArrayDataReference(value4);
                        ref var value20 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetArrayDataReference(value5));
                        ref var value21 = ref MemoryMarshal.GetArrayDataReference(Name7);
                        var value22 = Vector128.Create(value9);
                        var value23 = Vector128.Create(0x7f80_0000u);
                        var value24 = Vector128.Create(0, 1, 2, 3);
                        var value25 = value12 - Name4.Name6 + 1;
                        
                        while (true)
                        {
                            var value26 = value15 + value7;
                            var value27 = Vector128.LoadUnsafe(ref value16, (nuint)(value15 + value8 + 1));
                            var value28 = Vector128.LoadUnsafe(ref value16, (nuint)value26);
                            var value29 = Vector128.LoadUnsafe(ref value17, (nuint)value26);
                            var value30 = Vector128.LoadUnsafe(ref value17, (nuint)(value26 + 1));
                            var value31 = Vector128.LoadUnsafe(ref value17, (nuint)(value15 + value13 + 1));
                            var value32 = Vector128.LoadUnsafe(ref value17, (nuint)(value15 + value14 + 1));
                            var value33 = Vector128.LoadUnsafe(ref value18, (nuint)(value15 + value8));

                            var value34 = Vector128.Equals(value31, value32);
                            var value35 = Vector128.LessThan(value33, Vector128.Create(value26) + value24);
                            var value36 = value34 & value35;
                            var value37 = Vector128.Equals(value29, value30);
                            var value38 = (value28.AsInt32() & value37).AsSingle();
                            var value39 = value27 - value38;
                            var value40 = ~Vector128.Equals(value39.AsUInt32() & value23, value23);
                            var value41 = (value36.AsUInt32() & value40).AsSingle();
                            var value42 = value10 ? Name4.Name8(value39) : value39;
                            Vector128.ConditionalSelect(value41, value42, value22).StoreUnsafe(ref value19, (nuint)value15);
                            Unsafe.WriteUnaligned(ref Unsafe.Add(ref value20, value15), Unsafe.Add(ref value21, (int)value41.ExtractMostSignificantBits()));
                            if (value15 == value25)   // <- MUST-NOT-FIRE here
                                break;
                            value15 = Name1.Name3(value15 + Name4.Name6, value25);
                        }

                        return;
                    }

                    for (; value15 <= value12; value15++)
                    {
                        var value43 = value15 + value7;
                        var value44 = value15 + value8;
                        var value45 = value2[value15 + value13 + 1] == value2[value15 + value14 + 1] && value3[value44] < value43;
                        var value46 = value2[value43] == value2[value43 + 1] ? value1[value43] : 0f;
                        var value47 = value1[value44 + 1] - value46;
                        if (value45 && float.IsFinite(value47))
                        {
                            value4[value15] = value10 ? Name4.Name9(value47) : value47;
                            value5[value15] = true;
                        }
                        else
                        {
                            value4[value15] = value9;
                            value5[value15] = false;
                        }
                    }
                }
            // END_CITED
                    private static readonly uint[] Name7 = default!;
                }
                internal static unsafe partial class Name4
                {
                    internal const int Name6 = 4;
                    internal static bool Name5 { get; }
                    internal static float Name9(float value52) { return default!; }
                    internal static global::System.Runtime.Intrinsics.Vector128<float> Name8(global::System.Runtime.Intrinsics.Vector128<float> value53) { return default!; }
                }
            }

            """";

        private const string Source0694 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0694
            {
                internal unsafe partial class Name1
                {
                    internal void Name2(float value11, bool value12) { }
                    internal void Name6(scoped out float value13, scoped out float value14) { value13 = default!; value14 = default!; }
                    internal float Name5(int value15) { return default!; }
                    public Name1() { }
                }
                internal static unsafe partial class Name3
                {
                    internal static void Name4(global::System.Span<float> value16, global::System.Span<bool> value17, int value18, float value19, float value20, bool value21) { }
                }
                internal static unsafe partial class Name8
                {
            // BEGIN_CITED
                internal static void Name7(
                    ReadOnlySpan<float> value1,
                    int value2,
                    int value3,
                    bool value4,
                    float value5,
                    Span<float> value6,
                    Span<bool> value7)
                {
                    var value8 = new Name1();
                    for (var value9 = 0; value9 < value2; value9++)
                    {
                        value8.Name2(value1[value9], false);
                        if (value9 >= value3)
                            value8.Name2(value1[value9 - value3], true);
                        if (value9 < value3 - 1)   // <- MUST-NOT-FIRE here
                        {
                            Name3.Name4(value6, value7, value9, value5, 0f, false);
                            continue;
                        }
                        float value10;
                        if (value4)
                            value10 = value8.Name5(value3);
                        else
                            value8.Name6(out value10, out _);
                        Name3.Name4(value6, value7, value9, value5, value10, float.IsFinite(value10));
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source0695 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0695
            {
                internal unsafe partial class Name1
                {
                    internal void Name2(float value25, bool value26) { }
                    internal void Name3(float value27, bool value28) { }
                    internal void Name6(scoped out float value29, scoped out float value30) { value29 = default!; value30 = default!; }
                    internal void Name7(scoped out float value31, scoped out float value32, scoped out bool value33) { value31 = default!; value32 = default!; value33 = default!; }
                    public Name1() { }
                }
                internal static unsafe partial class Name14
                {
                    public static float Name15(float value34) { return default!; }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                internal static void Name16(
                    ReadOnlySpan<float> value1,
                    int value2,
                    int value3,
                    bool value4,
                    bool value5,
                    float value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = new Name1();
                    var value10 = new Name1();
                    var value11 = value4 ? value3 - 1f : value3;
                    
                    var value12 = 0;
                    for (var value13 = 0; value13 < value2; value13++)
                    {
                        value9.Name2(value1[value13], false);
                        value10.Name3(value1[value13], false);
                        if (value13 > 0 && value1[value13] != value1[value13 - 1])
                            value12++;
                        if (value13 >= value3)
                        {
                            value9.Name2(value1[value13 - value3], true);
                            value10.Name3(value1[value13 - value3], true);
                            if (value13 - value3 + 1 > 0 && value1[value13 - value3 + 1] != value1[value13 - value3])
                                value12--;
                        }
                        if (value13 < value3 - 1)   // <- MUST-NOT-FIRE here
                        {
                            Name4.Name5(value7, value8, value13, value6, 0f, false);
                            continue;
                        }
                        float value14;
                        if (value12 == 0)
                        {
                            value14 = 0f;
                        }
                        else
                        {
                            value9.Name6(out var value15, out var value16);
                            value10.Name7(out var value17, out var value18, out var value19);
                            Name8(value15, value16, out var value20, out var value21);
                            Name9(value20, value21, value3, out var value22, out var value23);
                            value14 = Name10(value17, value18, value22, value23);
                            
                            
                            if (!Name11(value17, float.MaxValue) || !Name11(value20, float.MaxValue) || !Name11(value22, Name12) ||
                                (value17 == 0f && !value19) || (value20 == 0f && value15 != 0f) ||
                                (value14 > 0f && value14 < Name13))
                                value14 = float.NaN;
                            else if (value14 <= 0f)
                                value14 = 0f;
                        }
                        var value24 = value14 / value11;
                        if (value5)
                            value24 = Name14.Name15(value24);
                        Name4.Name5(value7, value8, value13, value6, value24, float.IsFinite(value24));
                    }
                }
            // END_CITED
                    private static readonly float Name13;
                    private static readonly float Name12;
                    private static bool Name11(float value35, float value36) { return default!; }
                    private static void Name8(float value37, float value38, scoped out float value39, scoped out float value40) { value39 = default!; value40 = default!; }
                    private static void Name9(float value41, float value42, int value43, scoped out float value44, scoped out float value45) { value44 = default!; value45 = default!; }
                    private static float Name10(float value46, float value47, float value48, float value49) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    internal static void Name5(global::System.Span<float> value50, global::System.Span<bool> value51, int value52, float value53, float value54, bool value55) { }
                }
            }

            """";

        private const string Source0696 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0696
            {
                internal static unsafe partial class Name2
                {
                    internal static void Name3(global::System.Span<float> value19, global::System.Span<bool> value20, int value21, float value22, float value23, bool value24) { }
                }
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                internal static void Name4(
                    ReadOnlySpan<float> value1,
                    int value2,
                    int value3,
                    float value4,
                    bool value5,
                    bool value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = new int[value3];
                    var value10 = 0;
                    var value11 = 0;
                    for (var value12 = 0; value12 < value2; value12++)
                    {
                        
                        if (value11 > 0 && value9[value10] <= value12 - value3)
                        {
                            value10 = value10 + 1 == value3 ? 0 : value10 + 1;
                            value11--;
                        }
                        var value13 = value1[value12];
                        while (value11 > 0)
                        {
                            var value14 = value10 + value11 - 1;
                            if (value14 >= value3)
                                value14 -= value3;
                            var value15 = value1[value9[value14]];
                            bool value16;
                            if (value6)
                                value16 = value5 ? value15 < value13 : value15 > value13;
                            else
                                value16 = value5
                                    ? Name1(value15) <= Name1(value13)
                                    : Name1(value15) >= Name1(value13);
                            if (!value16)   // <- MUST-NOT-FIRE here
                                break;
                            value11--;
                        }
                        var value17 = value10 + value11;
                        if (value17 >= value3)
                            value17 -= value3;
                        value9[value17] = value12;
                        value11++;
                        if (value12 < value3 - 1)
                        {
                            Name2.Name3(value7, value8, value12, value4, 0f, false);
                            continue;
                        }
                        var value18 = value9[value10];
                        Name2.Name3(value7, value8, value12, value4, value6 ? value18 - (value12 - value3 + 1) : value1[value18], true);
                    }
                }
            // END_CITED
                    internal static long Name1(float value25) { return default!; }
                }
            }

            """";

        private const string Source0697 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0697
            {
                internal static unsafe partial class Name2
                {
                    internal static void Name3(global::System.Span<float> value19, global::System.Span<bool> value20, int value21, float value22, float value23, bool value24) { }
                }
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                internal static void Name4(
                    ReadOnlySpan<float> value1,
                    int value2,
                    int value3,
                    float value4,
                    bool value5,
                    bool value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = new int[value3];
                    var value10 = 0;
                    var value11 = 0;
                    for (var value12 = 0; value12 < value2; value12++)
                    {
                        
                        if (value11 > 0 && value9[value10] <= value12 - value3)
                        {
                            value10 = value10 + 1 == value3 ? 0 : value10 + 1;
                            value11--;
                        }
                        var value13 = value1[value12];
                        while (value11 > 0)
                        {
                            var value14 = value10 + value11 - 1;
                            if (value14 >= value3)
                                value14 -= value3;
                            var value15 = value1[value9[value14]];
                            bool value16;
                            if (value6)
                                value16 = value5 ? value15 < value13 : value15 > value13;
                            else
                                value16 = value5
                                    ? Name1(value15) <= Name1(value13)
                                    : Name1(value15) >= Name1(value13);
                            if (!value16)
                                break;
                            value11--;
                        }
                        var value17 = value10 + value11;
                        if (value17 >= value3)
                            value17 -= value3;
                        value9[value17] = value12;
                        value11++;
                        if (value12 < value3 - 1)   // <- MUST-NOT-FIRE here
                        {
                            Name2.Name3(value7, value8, value12, value4, 0f, false);
                            continue;
                        }
                        var value18 = value9[value10];
                        Name2.Name3(value7, value8, value12, value4, value6 ? value18 - (value12 - value3 + 1) : value1[value18], true);
                    }
                }
            // END_CITED
                    internal static long Name1(float value25) { return default!; }
                }
            }

            """";

        private const string Source0698 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0698
            {
                internal static unsafe partial class Name1
                {
                    internal static void Name2(global::System.Span<float> value21, global::System.Span<bool> value22, int value23, float value24, float value25, bool value26) { }
                }
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                internal static void Name13(
                    ReadOnlySpan<float> value1,
                    int value2,
                    int value3,
                    float value4,
                    float value5,
                    Span<float> value6,
                    Span<bool> value7)
                {
                    if (value4 is not (>= 0f and <= 1f))
                    {
                        for (var value8 = 0; value8 < value2; value8++)
                            Name1.Name2(value6, value7, value8, value5, 0f, false);
                        return;
                    }
                    for (var value9 = 0; value9 < value3 - 1; value9++)
                        Name1.Name2(value6, value7, value9, value5, 0f, false);
                    if (value3 == 1)
                    {
                        for (var value10 = 0; value10 < value2; value10++)
                            Name1.Name2(value6, value7, value10, value5, value1[value10], true);
                        return;
                    }

                    var value11 = value4 * (value3 - 1);
                    var value12 = (int)Name3.Name4(value11);
                    var value13 = (int)Name3.Name5(value11);
                    var value14 = value11 - value12;
                    var value15 = value12 + 1;
                    var value16 = new Name6(value3);
                    for (var value17 = 0; value17 < value2; value17++)
                    {
                        if (value17 >= value3)
                            value16.Name7(value1, value17 - value3);
                        value16.Name8(value1, value17);
                        value16.Name9(value1, Name3.Name10(value15, value17 + 1));
                        if (value17 < value3 - 1)   // <- MUST-NOT-FIRE here
                            continue;
                        var value18 = value1[value16.Name11[0]];
                        var value19 = value12 == value13 ? value18 : value1[value16.Name12[0]];
                        var value20 = value18 * (1f - value14) + value19 * value14;
                        Name1.Name2(value6, value7, value17, value5, value20, float.IsFinite(value20));
                    }
                }
            // END_CITED
                    private unsafe partial class Name6
                    {
                        internal Name6(int value27) { }
                        internal int[] Name11 { get; }
                        internal int[] Name12 { get; }
                        internal void Name8(global::System.ReadOnlySpan<float> value28, int value29) { }
                        internal void Name7(global::System.ReadOnlySpan<float> value30, int value31) { }
                        internal void Name9(global::System.ReadOnlySpan<float> value32, int value33) { }
                    }
                }
                internal static unsafe partial class Name3
                {
                    public static int Name10(int value34, int value35) { return default!; }
                    public static float Name4(float value36) { return default!; }
                    public static float Name5(float value37) { return default!; }
                }
            }

            """";

        private const string Source0699 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0699
            {
                internal static unsafe partial class Name7
                {
                    private unsafe partial class Name8
                    {
            // BEGIN_CITED
                    private void Name6(ReadOnlySpan<float> value1, int[] value2, ref int value3, int value4, bool value5)
                    {
                        var value6 = Name1[value4 % Name2];
                        var value7 = value2[--value3];
                        if (value6 >= value3)   // <- MUST-NOT-FIRE here
                            return;
                        value2[value6] = value7;
                        Name1[value7 % Name2] = value6;
                        if (value6 > 0 && Name3(value1, value2[value6], value2[(value6 - 1) >> 1], value5))
                            Name4(value1, value2, value6, value5);
                        else
                            Name5(value1, value2, value3, value6, value5);
                    }
            // END_CITED
                        private readonly int Name2;
                        private readonly int[] Name1 = default!;
                        private static bool Name3(global::System.ReadOnlySpan<float> value8, int value9, int value10, bool value11) { return default!; }
                        private void Name4(global::System.ReadOnlySpan<float> value12, int[] value13, int value14, bool value15) { }
                        private void Name5(global::System.ReadOnlySpan<float> value16, int[] value17, int value18, int value19, bool value20) { }
                    }
                }
            }

            """";

        private const string Source0700 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0700
            {
                internal static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(ReadOnlySpan<float> value1, int[] value2, int value3, bool value4)
                    {
                        while (value3 > 0)
                        {
                            var value5 = (value3 - 1) >> 1;
                            if (!Name1(value1, value2[value3], value2[value5], value4))   // <- MUST-NOT-FIRE here
                                return;
                            Name2(value2, value3, value5);
                            value3 = value5;
                        }
                    }
            // END_CITED
                        private static bool Name1(global::System.ReadOnlySpan<float> value6, int value7, int value8, bool value9) { return default!; }
                        private void Name2(int[] value10, int value11, int value12) { }
                    }
                }
            }

            """";

        private const string Source0701 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0701
            {
                internal static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(ReadOnlySpan<float> value1, int[] value2, int value3, int value4, bool value5)
                    {
                        while (true)
                        {
                            var value6 = value4 * 2 + 1;
                            if (value6 >= value3)   // <- MUST-NOT-FIRE here
                                return;
                            var value7 = value6 + 1;
                            var value8 = value7 < value3 && Name1(value1, value2[value7], value2[value6], value5) ? value7 : value6;
                            if (!Name1(value1, value2[value8], value2[value4], value5))
                                return;
                            Name2(value2, value4, value8);
                            value4 = value8;
                        }
                    }
            // END_CITED
                        private static bool Name1(global::System.ReadOnlySpan<float> value9, int value10, int value11, bool value12) { return default!; }
                        private void Name2(int[] value13, int value14, int value15) { }
                    }
                }
            }

            """";

        private const string Source0702 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0702
            {
                internal static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(ReadOnlySpan<float> value1, int[] value2, int value3, int value4, bool value5)
                    {
                        while (true)
                        {
                            var value6 = value4 * 2 + 1;
                            if (value6 >= value3)
                                return;
                            var value7 = value6 + 1;
                            var value8 = value7 < value3 && Name1(value1, value2[value7], value2[value6], value5) ? value7 : value6;
                            if (!Name1(value1, value2[value8], value2[value4], value5))   // <- MUST-NOT-FIRE here
                                return;
                            Name2(value2, value4, value8);
                            value4 = value8;
                        }
                    }
            // END_CITED
                        private static bool Name1(global::System.ReadOnlySpan<float> value9, int value10, int value11, bool value12) { return default!; }
                        private void Name2(int[] value13, int value14, int value15) { }
                    }
                }
            }

            """";

        private const string Source0703 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0703
            {
                public unsafe partial class Name1
                {
                    public int Name2 { get; }
                    public float[] Name3() { return default!; }
                }
                internal static unsafe partial class Name10
                {
                    public static int Name12(float value25, float value26) { return default!; }
                    public static void Name11<TParam1>(TParam1[] value27, global::System.Comparison<TParam1> value28) { }
                }
                public static unsafe partial class Name14
                {
            // BEGIN_CITED
                
                
                internal static float[] Name13(Name1 value1, int value2, out bool value3)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value4 = value1.Name2;
                    var value5 = value1.Name3();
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
                                var value13 = Name4.Name5(value5[value11 * value4 + value12]);
                                if (value13 <= value10)   // <- MUST-NOT-FIRE here
                                    continue;
                                value10 = value13;
                                value8 = value11;
                                value9 = value12;
                            }
                        }
                        if (value10 == 0f)
                        {
                            value3 = true;
                            break;
                        }
                        if (value7 >= value6)
                            break;
                        var value14 = 0.5f * Name6.Name7(
                            2f * value5[value8 * value4 + value9],
                            value5[value9 * value4 + value9] - value5[value8 * value4 + value8]);
                        var value15 = Name6.Name8(value14);
                        var value16 = Name6.Name9(value14);
                        var value17 = value5[value8 * value4 + value8];
                        var value18 = value5[value9 * value4 + value9];
                        var value19 = value5[value8 * value4 + value9];
                        value5[value8 * value4 + value8] = value15 * value15 * value17 - 2f * value16 * value15 * value19 + value16 * value16 * value18;
                        value5[value9 * value4 + value9] = value16 * value16 * value17 + 2f * value16 * value15 * value19 + value15 * value15 * value18;
                        value5[value8 * value4 + value9] = 0f;
                        value5[value9 * value4 + value8] = 0f;
                        for (var value20 = 0; value20 < value4; value20++)
                        {
                            if (value20 == value8 || value20 == value9)
                                continue;
                            var value21 = value5[value20 * value4 + value8];
                            var value22 = value5[value20 * value4 + value9];
                            value5[value20 * value4 + value8] = value5[value8 * value4 + value20] = value15 * value21 - value16 * value22;
                            value5[value20 * value4 + value9] = value5[value9 * value4 + value20] = value16 * value21 + value15 * value22;
                        }
                    }
                    var value23 = new float[value4];
                    for (var value24 = 0; value24 < value4; value24++)
                        value23[value24] = value5[value24 * value4 + value24];
                    Name10.Name11(
                        value23,
                        Name10.Name12);
                    return value23;
                }
            // END_CITED
                }
                internal static unsafe partial class Name4
                {
                    public static float Name5(float value29) { return default!; }
                }
                public static unsafe partial class Name6
                {
                    public static float Name7(float value30, float value31) { return default!; }
                    public static float Name8(float value32) { return default!; }
                    public static float Name9(float value33) { return default!; }
                }
            }

            """";

        private const string Source0704 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0704
            {
                public static unsafe partial class Name16
                {
            // BEGIN_CITED
                private static void Name11(
                    Name1 value1,
                    Name2 value2)
                {
                    var value3 = value2 == Name2.Name3
                        ? Name4
                        : Name5;
                    var value4 = new Stack<Name1>();
                    value4.Push(value1);
                    while (value4.Count != 0)
                    {
                        var value5 = value4.Pop();
                        if (!string.Equals(value5.Name6, value3, StringComparison.Ordinal))
                            throw new FormatException("…1");
                        if (value2 == Name2.Name7 &&   // <- MUST-NOT-FIRE here
                            Name8(value5, "…2", Name5))
                        {
                            value4.Push(Name9(value5));
                            continue;
                        }
                        if (value2 == Name2.Name3 &&
                            Name8(value5, "…3", Name4))
                        {
                            if (value5.Name10.Length != 2 ||
                                !Name8(value5.Name10[0], "…4", Name4))
                            {
                                throw new FormatException("…5");
                            }
                            value4.Push(value5.Name10[1]);
                            continue;
                        }
                        for (var value6 = value5.Name10.Length - 1; value6 >= 0; value6--)
                            value4.Push(value5.Name10[value6]);
                    }
                }
            // END_CITED
                    private const string Name4 = "…";
                    private const string Name5 = "…";
                        private static Name1 Name9(Name1 value7)
                {
                    Name12(value7);
                    if (value7.Name10.Length == 0)
                        throw new FormatException("…1");
                    for (var value8 = 1; value8 < value7.Name10.Length; value8++)
                    {
                        var value9 = value7.Name10[value8];
                        if (!string.Equals(value9.Name6, Name5, StringComparison.Ordinal) ||
                            value9.Name13 is not ("…2" or "…3"))
                        {
                            throw new FormatException("…4");
                        }
                    }
                    return value7.Name10[0];
                }
                        private static void Name12(Name1 value10)
                {
                    if (!Name14(value10.Name15))
                        throw new FormatException("…1");
                }
                    private static bool Name14(string value11) { return default!; }
                    private static bool Name8(Name16.Name1 value12, string value13, string value14) { return default!; }
                    private unsafe partial record Name1
                    {
                        public string Name13 { get; init; }
                        public string Name6 { get; init; }
                        public Name16.Name1[] Name10 { get; init; }
                        public string Name15 { get; init; }
                    }
                }
                public enum Name2
                {
                    Name3 = 1,
                    Name7 = 2,
                }
            }

            """";

        private const string Source0705 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0705
            {
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                private static string Name9(
                    Name1 value1,
                    string value2)
                {
                    if (value1.Name2 is not null)
                        return value1.Name2;

                    var value3 = Name3;
                    if (value1.Name4 is not null)
                    {
                        for (var value4 = 0; value4 < value3.Count; value4++)
                        {
                            var value5 = value3[value4];
                            if (!string.Equals(value1.Name4, value5.Name5, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                                continue;
                            return value5.Name6(value2)
                                ? value5.Name7
                                : Name8;
                        }
                        return string.Empty;
                    }

                    for (var value6 = 0; value6 < value3.Count; value6++)
                    {
                        if (value3[value6].Name6(value2))
                            return string.Empty;
                    }
                    return Name8;
                }
            // END_CITED
                    public const string Name8 = "…";
                    public static global::System.Collections.Generic.IReadOnlyList<Name11> Name3 { get; }
                    private unsafe partial record Name1
                    {
                        public string? Name2 { get; init; }
                        public string? Name4 { get; init; }
                    }
                }
                public unsafe partial class Name11
                {
                    public string Name7 { get; }
                    public string Name5 { get; }
                    internal bool Name6(string value7) { return default!; }
                }
            }

            """";

        private const string Source0706 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0706
            {
                public unsafe partial class Name2
                {
                    internal Name2(global::System.Collections.Generic.IReadOnlyList<Name9.Name30> value51, global::System.Collections.Generic.IReadOnlyList<(string Name63, int Name64)> value52) { }
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, int> Name4 { get; }
                    internal Name2.Name35[] Name5 { get; }
                    internal unsafe partial class Name35
                    {
                        public Name9.Name13 Name12 { get; }
                        public Name26 Name17 { get; }
                        public string? Name16 { get; }
                        public Name32 Name20 { get; }
                        public Name45? Name37 { get; }
                        public int[] Name6 { get; }
                    }
                }
                public unsafe readonly partial record struct Name26
                {
                }
                public unsafe partial class Name3
                {
                    public string Name47 { get; }
                    public Name62 Name10 { get; }
                    public bool Name46(Name45? value53, scoped out Name44? value54) { value54 = default!; return default!; }
                }
                public unsafe readonly partial struct Name32
                {
                    public bool Name33 { get; }
                }
                public unsafe partial class Name44
                {
                    public Name45 Name39 { get; }
                }
                public unsafe partial class Name45
                {
                    public string Name40 { get; }
                    public int Name41 { get; }
                    public string Name48 { get; }
                    internal global::System.Func<Name26, global::System.Collections.Generic.IReadOnlyList<Name26>, global::System.Collections.Generic.IReadOnlyList<Name32?>, Name26>? Name56 { get; set; }
                    public Name26 Name55(global::System.Collections.Generic.IReadOnlyList<Name26> value55) { return default!; }
                }
                internal static unsafe partial class Name52
                {
                    public static TParam1[] Name53<TParam2, TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam2> value56, global::System.Func<TParam2, TParam1> value57) { return default!; }
                }
                public static unsafe partial class Name60
                {
            // BEGIN_CITED
                private static Name1 Name25(
                    Name2 value1,
                    string value2,
                    Lazy<Name3>[] value3,
                    Name3? value4)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (string.IsNullOrWhiteSpace(value2) || !string.Equals(value2, value2.Trim(), StringComparison.Ordinal))
                        throw new ArgumentException("…1", nameof(value2));
                    if (!value1.Name4.TryGetValue(value2, out var value5))
                        throw new KeyNotFoundException($"…2{value2}…3");

                    var value6 = value1.Name5;
                    var value7 = new bool[value6.Length];
                    var value8 = new Stack<int>();
                    value8.Push(value5);
                    while (value8.Count != 0)
                    {
                        var value9 = value8.Pop();
                        if ((uint)value9 >= (uint)value6.Length)
                            throw new InvalidOperationException("…4");
                        if (value7[value9])   // <- MUST-NOT-FIRE here
                            continue;
                        value7[value9] = true;
                        var value10 = value6[value9];
                        for (var value11 = 0; value11 < value10.Name6.Length; value11++)
                        {
                            var value12 = value10.Name6[value11];
                            if (value12 < 0 || value12 >= value9)
                            {
                                throw new InvalidOperationException(
                                    "…5");
                            }
                            value8.Push(value12);
                        }
                    }

                    var value13 = value4 is null
                        ? Name7(value6, value7, value3)
                        : Name8(value6, value7, value4);
                    var value14 = new Name9(value13.Name10.Name11);
                    var value15 = new int[value6.Length];
                    for (var value16 = 0; value16 < value15.Length; value16++)
                        value15[value16] = -1;

                    for (var value17 = 0; value17 < value6.Length; value17++)
                    {
                        if (!value7[value17])
                            continue;
                        var value18 = value6[value17];
                        value15[value17] = value18.Name12 switch
                        {
                            Name9.Name13.Name14 =>
                                value14.Name15(value18.Name16!, value18.Name17),
                            Name9.Name13.Name18 =>
                                value14.Name19(value18.Name20),
                            Name9.Name13.Name21 =>
                                Name22(value14, value18, value15, value13),
                            _ => throw new InvalidOperationException(
                                "…6")
                        };
                    }

                    var value19 = value15[value5];
                    if (value19 < 0)
                        throw new InvalidOperationException("…7");
                    return new Name1(
                        value14.Name23(value2, value19).Name24(),
                        value19,
                        value13);
                }
            // END_CITED
                    private static Name3 Name7(Name2.Name35[] value58, bool[] value59, global::System.Lazy<Name3>[] value60) { return default!; }
                    private static Name3 Name8(Name2.Name35[] value61, bool[] value62, Name3 value63) { return default!; }
                        private static int Name22(
                    Name9 value23,
                    Name2.Name35 value24,
                    int[] value25,
                    Name3 value26)
                {
                    var value27 = Name36(value26, value24.Name37, false);
                    var value28 = new int[value24.Name6.Length];
                    for (var value29 = 0; value29 < value28.Length; value29++)
                    {
                        value28[value29] = value25[value24.Name6[value29]];
                        if (value28[value29] < 0)
                            throw new InvalidOperationException("…1");
                    }
                    return value23.Name38(
                        value27.Name39.Name40,
                        value27.Name39.Name41,
                        value28);
                }
                    private const string Name49 = "…";
                        internal static Name44 Name36(
                    Name3 value34,
                    Name45? value35,
                    bool value36)
                {
                    if (value34.Name46(value35, out var value37))
                        return value37!;
                    var value38 = string.Concat(
                        "…1",
                        value34.Name47);
                    var value39 = new InvalidOperationException(value35 is null
                        ? string.Concat("…2", value38, "…3")
                        : string.Concat(
                            "…4",
                            value35.Name48,
                            "…5",
                            value38,
                            value36 ? "…6" : "…7"));
                    value39.Data[Name49] = value34.Name47;
                    throw value39;
                }
                    private unsafe partial record Name1
                    {
                        public Name1(Name2 value64, int value65, Name3 value66) { }
                    }
                }
                public unsafe partial class Name61
                {
                    public Name45 Name51(string value67, int value68 = 1) { return default!; }
                }
                public unsafe partial class Name62
                {
                    internal Name61 Name11 { get; }
                }
                public unsafe partial class Name9
                {
                    private readonly Name61 Name50 = default!;
                    private readonly global::System.Collections.Generic.List<Name9.Name30> Name29 = default!;
                    private readonly global::System.Collections.Generic.List<(string Name63, int Name64)> Name42 = default!;
                    private readonly global::System.Collections.Generic.HashSet<string> Name28 = default!;
                    private readonly global::System.Collections.Generic.HashSet<string> Name43 = default!;
                    public Name9(Name61 value69) { }
                            public int Name15(string value20, Name26 value21)
                {
                    value20 = Name27(value20, nameof(value20));
                    if (!Name28.Add(value20))
                        throw new ArgumentException($"…1{value20}…2", nameof(value20));
                    Name29.Add(Name30.Name31(value20, value21));
                    return Name29.Count - 1;
                }
                            public int Name19(Name32 value22)
                {
                    if (!value22.Name33)
                        throw new ArgumentException("…1", nameof(value22));
                    Name29.Add(Name30.Name34(value22));
                    return Name29.Count - 1;
                }
                            public int Name38(string value40, int value41 = 1, params int[] value42)
                {
                    ArgumentNullException.ThrowIfNull(value42);
                    var value43 = Name50.Name51(value40, value41);
                    for (var value44 = 0; value44 < value42.Length; value44++)
                        if (value42[value44] < 0 || value42[value44] >= Name29.Count)
                            throw new ArgumentOutOfRangeException(nameof(value42), "…1");
                    var value46 = Name52.Name53(value42, value45 => Name29[value45].Name54);
                    var value47 = value43.Name55(value46);
                    if (value43.Name56 is { } value48)
                    {
                        var value50 = Name52.Name53(
                            value42,
                            value49 => Name29[value49].Name57 == Name13.Name18 ? (Name32?)Name29[value49].Name58 : null);
                        value47 = value48(value47, value46, value50);
                    }
                    Name29.Add(Name30.Name59(value43, value42, value47));
                    return Name29.Count - 1;
                }
                            public Name9 Name23(string value30, int value31)
                {
                    value30 = Name27(value30, nameof(value30));
                    if ((uint)value31 >= (uint)Name29.Count)
                        throw new ArgumentOutOfRangeException(nameof(value31));
                    if (!Name43.Add(value30))
                        throw new ArgumentException($"…1{value30}…2", nameof(value30));
                    Name42.Add((value30, value31));
                    return this;
                }
                            public Name2 Name24()
                {
                    if (Name42.Count == 0)
                        throw new InvalidOperationException("…1");
                    return new Name2(Name29, Name42);
                }
                        private static string Name27(string value32, string value33) =>
                    string.IsNullOrWhiteSpace(value32)
                        ? throw new ArgumentException("…1", value33)
                        : value32.Trim();
                    internal enum Name13
                    {
                        Name14 = 0,
                        Name18 = 1,
                        Name21 = 2,
                    }
                    internal unsafe partial class Name30
                    {
                        public Name9.Name13 Name57 { get; }
                        public Name26 Name54 { get; }
                        public Name32 Name58 { get; }
                        public static Name9.Name30 Name31(string value70, Name26 value71) { return default!; }
                        public static Name9.Name30 Name34(Name32 value72) { return default!; }
                        public static Name9.Name30 Name59(Name45 value73, int[] value74, Name26 value75) { return default!; }
                    }
                }
            }

            """";

        private const string Source0707 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0707
            {
                public enum Name1
                {
                    Name5 = 1,
                    Name14 = 2,
                }
                public static unsafe partial class Name13
                {
            // BEGIN_CITED
                private static string Name12(
                    string value1,
                    Name1 value2,
                    Lazy<Name2>[] value3,
                    Name3 value4,
                    out Name2 value5)
                {
                    value5 = value3[0].Value;
                    var value6 = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Prohibit,
                        XmlResolver = null,
                        MaxCharactersInDocument = value4.Name4,
                        IgnoreComments = false,
                        IgnoreProcessingInstructions = false,
                        IgnoreWhitespace = false,
                        CloseInput = true
                    };
                    try
                    {
                        using var value7 = new StringReader(value1);
                        using var value8 = XmlReader.Create(value7, value6);
                        string? value9 = null;
                        var value10 = false;
                        var value11 = false;
                        while (value8.Read())
                        {
                            if (value8.NodeType is XmlNodeType.Comment or
                                XmlNodeType.ProcessingInstruction or
                                XmlNodeType.DocumentType)
                            {
                                throw new FormatException(
                                    "…1");
                            }
                            if (value8.NodeType != XmlNodeType.Element)   // <- MUST-NOT-FIRE here
                                continue;
                            if (!value10)
                            {
                                value10 = true;
                                var value12 = value2 == Name1.Name5
                                    ? "…2"
                                    : "…3";
                                var value13 = value2 == Name1.Name5
                                    ? Name6
                                    : Name7;
                                if (!string.Equals(value8.LocalName, value12, StringComparison.Ordinal) ||
            !string.Equals(value8.NamespaceURI, value13, StringComparison.Ordinal))
                                {
                                    throw new FormatException(
                                        "…4");
                                }
                                value5 = Name8(value8.GetAttribute("…5"), value3);
                            }

                            if (value2 == Name1.Name5)
                            {
                                if (value11 &&
            string.Equals(value8.LocalName, "…6", StringComparison.Ordinal) &&
            string.Equals(value8.NamespaceURI, Name6, StringComparison.Ordinal))
                                {
                                    if (value9 is not null)
                                        throw new FormatException("…7");
                                    value9 = value8.ReadElementContentAsString();
                                    value11 = false;
                                    continue;
                                }
                                value11 =
            string.Equals(value8.LocalName, "…8", StringComparison.Ordinal) &&
            string.Equals(value8.NamespaceURI, Name6, StringComparison.Ordinal) &&
            string.Equals(value8.GetAttribute("…9"), value5.Name9, StringComparison.Ordinal) &&
            string.Equals(value8.GetAttribute("…10"), value5.Name10, StringComparison.Ordinal);
                                continue;
                            }

                            if (string.Equals(value8.LocalName, "…11", StringComparison.Ordinal) &&
            string.Equals(value8.NamespaceURI, Name7, StringComparison.Ordinal) &&
            string.Equals(value8.GetAttribute("…12"), value5.Name11, StringComparison.Ordinal))
                            {
                                if (value9 is not null)
                                    throw new FormatException("…13");
                                value9 = value8.ReadElementContentAsString();
                            }
                        }
                        if (!value10)
                            throw new FormatException("…14");
                        return value9 ?? throw new FormatException(
                            "…15");
                    }
                    catch (XmlException value14)
                    {
                        throw new FormatException("…16", value14);
                    }
                }
            // END_CITED
                    private const string Name6 = "…";
                    private const string Name7 = "…";
                    private static Name2 Name8(string? value15, global::System.Lazy<Name2>[] value16) { return default!; }
                }
                public unsafe partial class Name2
                {
                    public string Name11 { get; }
                    internal string Name9 { get; }
                    internal string Name10 { get; }
                }
                public unsafe partial class Name3
                {
                    public int Name4 { get; init; }
                }
            }

            """";

        private const string Source0708 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0708
            {
                public unsafe partial class Name17
                {
                    public Name17(Name46 value20) { }
                }
                public unsafe partial class Name25
                {
                    public string Name32 { get; }
                    public string Name33 { get; }
                    internal Name46 Name18 { get; }
                }
                public static unsafe partial class Name45
                {
                    public const string Name31 = "…";
                    private const string Name27 = "…";
                    private static global::System.FormatException Name7(string value21) { return default!; }
                    private static void Name28(global::System.Collections.Generic.IReadOnlyList<Name45.Name47> value22, params string[] value23) { }
                    private enum Name11
                    {
                        Name12 = 0,
                        Name36 = 1,
                        Name38 = 2,
                        Name55 = 3,
                        Name40 = 4,
                        Name56 = 5,
                        Name57 = 6,
                    }
                    private unsafe partial class Name20
                    {
                        public Name20(Name45.Name26 value24, Name45.Name11 value25) { }
                        public Name45.Name26 Name22 { get; }
                        public Name45.Name11 Name34 { get; }
                        public Name45.Name11 Name19() { return default!; }
                        public Name45.Name54 Name42() { return default!; }
                    }
                    private unsafe readonly partial record struct Name26
                    {
                        public string Name23 { get; init; }
                        public string Name24 { get; init; }
                        public global::System.Collections.Generic.IReadOnlyList<Name45.Name47> Name29 { get; init; }
                    }
                    private unsafe readonly partial record struct Name47
                    {
                    }
                    private unsafe partial class Name48
                    {
            // BEGIN_CITED
                    public void Name9(XmlReader value1, string? value2 = null)
                    {
                        switch (value1.NodeType)
                        {
                            case XmlNodeType.Element:
                                Name1(value1);
                                return;
                            case XmlNodeType.EndElement:
                                Name2(value1);
                                return;
                            case XmlNodeType.Text:
                            case XmlNodeType.CDATA:
                            case XmlNodeType.Whitespace:
                            case XmlNodeType.SignificantWhitespace:
                                Name3(value2 ?? value1.Value);
                                return;
                            case XmlNodeType.XmlDeclaration:
                                if (Name4.Count != 0 || Name5)
                                    Name6();
                                if (value3 &&
                                    value1.GetAttribute("…1") is { } value4 &&
                                    !string.Equals(value4, "…2", StringComparison.OrdinalIgnoreCase))
                                {
                                    throw Name7(
                                        "…3");
                                }
                                return;
                            case XmlNodeType.None:
                                return;
                            default:   // <- MUST-NOT-FIRE here
                                Name8();
                                return;
                        }
                    }
            // END_CITED
                        private readonly bool value3;
                        private readonly Name45.Name49 value8;
                        private readonly global::System.Collections.Generic.Stack<Name45.Name20> Name4 = default!;
                        private Name25? Name13 = default!;
                        private Name17? Name16 = default!;
                        private bool Name5;
                        private bool Name43;
                                private void Name1(XmlReader value5)
                    {
                        var value6 = Name10(value5);
                        Name11 value7;
                        if (Name4.Count == 0)
                        {
                            if (Name5)
                                throw Name7("…1");
                            Name5 = true;
                            value7 = Name11.Name12;
                            Name13 = Name14(value6, value8.Name15);
                            Name16 = new Name17(Name13.Name18);
                        }
                        else
                        {
                            value7 = Name4.Peek().Name19();
                        }

                        var value9 = new Name20(value6, value7);
                        if (!value5.IsEmptyElement)
                        {
                            Name4.Push(value9);
                            return;
                        }
                        Name21(value9);
                    }
                                private void Name2(XmlReader value10)
                    {
                        if (Name4.Count == 0)
                            throw Name7("…1");
                        var value11 = Name4.Pop();
                        if (!string.Equals(value11.Name22.Name23, value10.LocalName, StringComparison.Ordinal) ||
            !string.Equals(value11.Name22.Name24, value10.NamespaceURI, StringComparison.Ordinal))
                        {
                            throw Name7("…2");
                        }
                        Name21(value11);
                    }
                        private void Name3(string value26) { }
                        private void Name8() { }
                                private static void Name6() =>
                        throw Name7("…1");
                                private void Name21(Name20 value18)
                    {
                        object value19 = value18.Name34 switch
                        {
                            Name11.Name12 => Name35(value18),
                            Name11.Name36 => Name37(value18),
                            Name11.Name38 => Name39(value18),
                            Name11.Name40 => Name41(value18),
                            _ => value18.Name42()
                        };

                        if (value18.Name34 == Name11.Name12)
                        {
                            Name43 = true;
                            return;
                        }
                        if (Name4.Count == 0)
                            throw Name7("…1");
                        Name44(Name4.Peek(), value19);
                    }
                        private Name45.Name50 Name35(Name45.Name20 value27) { return default!; }
                        private Name45.Name51 Name37(Name45.Name20 value28) { return default!; }
                        private Name45.Name52 Name39(Name45.Name20 value29) { return default!; }
                        private Name45.Name53 Name41(Name45.Name20 value30) { return default!; }
                        private void Name44(Name45.Name20 value31, object value32) { }
                                
                    
                    
                    private static Name25 Name14(
                        Name26 value12,
                        Lazy<Name25>[] value13)
                    {
                        if (!string.Equals(value12.Name23, "…1", StringComparison.Ordinal) || !string.Equals(value12.Name24, Name27, StringComparison.Ordinal))
                            throw Name7("…2");
                        Name28(value12.Name29, "…3", "…4", "…5");
                        if (!string.Equals(Name30(value12, "…6"), Name31, StringComparison.Ordinal))
                            throw Name7("…7");
                        var value14 = Name30(value12, "…8");
                        Name25? value15 = null;
                        for (var value16 = 0; value16 < value13.Length && value15 is null; value16++)
                        {
                            var value17 = value13[value16].Value;
                            if (string.Equals(value14, value17.Name32, StringComparison.Ordinal))
                                value15 = value17;
                        }
                        if (value15 is null)
                            throw Name7("…9");
                        if (!string.Equals(Name30(value12, "…10"), value15.Name33, StringComparison.Ordinal))
                            throw Name7("…11");
                        return value15;
                    }
                        private static string Name30(Name45.Name26 value33, string value34) { return default!; }
                        private static Name45.Name26 Name10(global::System.Xml.XmlReader value35) { return default!; }
                    }
                    private unsafe readonly partial record struct Name49
                    {
                        public global::System.Lazy<Name25>[] Name15 { get; init; }
                    }
                    private unsafe partial record Name50
                    {
                    }
                    private unsafe partial record Name51
                    {
                    }
                    private unsafe partial record Name52
                    {
                    }
                    private unsafe partial record Name53
                    {
                    }
                    private unsafe partial record Name54
                    {
                    }
                }
                public unsafe partial class Name46
                {
                }
            }

            """";

        private const string Source0709 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0709
            {
                public static unsafe partial class Name18
                {
                    private static global::System.FormatException Name15(string value7) { return default!; }
                    private static global::System.FormatException Name33(string value8, global::System.Exception value9) { return default!; }
                    private unsafe partial class Name1
                    {
                        public Name18.Name3 Name2 { get; }
                        public global::System.Collections.Generic.List<object> Name22 { get; }
                        public int Name21 { get; }
                        public bool Name35 { get; set; }
                        public Name18.Name47 Name12() { return default!; }
                    }
                    private unsafe partial record Name19
                    {
                        public static Name18.Name19 Name34 { get; }
                    }
                    private unsafe partial record Name23
                    {
                        public global::System.FormatException? Name24 { get; init; }
                    }
                    private enum Name3
                    {
                        Name4 = 0,
                        Name6 = 1,
                        Name8 = 2,
                        Name48 = 3,
                        Name10 = 4,
                        Name49 = 5,
                        Name50 = 6,
                    }
                    private unsafe partial class Name44
                    {
            // BEGIN_CITED
                    private void Name17(Name1 value1)
                    {
                        object value2 = value1.Name2 switch
                        {
                            Name3.Name4 => Name5(value1),
                            Name3.Name6 => Name7(value1),
                            Name3.Name8 => Name9(value1),
                            Name3.Name10 => Name11(value1),
                            _ => value1.Name12()
                        };

                        if (value1.Name2 == Name3.Name4)   // <- MUST-NOT-FIRE here
                        {
                            Name13 = true;
                            return;
                        }
                        if (Name14.Count == 0)
                            throw Name15("…1");
                        Name16(Name14.Peek(), value2);
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.Stack<Name18.Name1> Name14 = default!;
                        private readonly global::System.Collections.Generic.List<Name40> Name30 = default!;
                        private readonly global::System.Collections.Generic.List<Name41> Name31 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<string, Name42>? Name32 = default!;
                        private Name39? Name29 = default!;
                        private Name43? Name27 = default!;
                        private bool Name13;
                        private Name26? Name25 = default!;
                                private Name18.Name19 Name5(Name1 value3)
                    {
                        Name20(value3);
                        if (value3.Name21 != 1)
                            throw Name15("…1");
                        if (value3.Name22[0] is not Name23 value4)
                            throw Name15("…2");
                        if (value4.Name24 is not null)
                            throw value4.Name24;

                        try
                        {
                            Name25 = new Name26(
                                Name27!.Name28(),
                                Name29!,
                                Name30,
                                Name31,
                                Name32);
                        }
                        catch (InvalidOperationException value5)
                        {
                            throw Name33("…3", value5);
                        }
                        return Name19.Name34;
                    }
                        private Name18.Name23 Name7(Name18.Name1 value10) { return default!; }
                        private Name18.Name45 Name9(Name18.Name1 value11) { return default!; }
                        private Name18.Name46 Name11(Name18.Name1 value12) { return default!; }
                        private void Name16(Name18.Name1 value13, object value14) { }
                                private static void Name20(Name1 value6)
                    {
                        if (value6.Name35)
                            throw Name15("…1");
                    }
                    }
                    private unsafe partial record Name45
                    {
                    }
                    private unsafe partial record Name46
                    {
                    }
                    private unsafe partial record Name47
                    {
                    }
                }
                public unsafe partial class Name26
                {
                    internal Name26(Name36 value15, Name39 value16, global::System.Collections.Generic.IReadOnlyList<Name40> value17, global::System.Collections.Generic.IReadOnlyList<Name41> value18, global::System.Collections.Generic.IReadOnlyDictionary<string, Name42>? value19) { }
                }
                public unsafe partial class Name36
                {
                    internal Name36(global::System.Collections.Generic.IReadOnlyList<Name43.Name51> value20, global::System.Collections.Generic.IReadOnlyList<(string Name52, int Name53)> value21) { }
                }
                public unsafe partial class Name39
                {
                }
                public unsafe partial class Name40
                {
                }
                public unsafe partial class Name41
                {
                }
                public unsafe partial class Name42
                {
                }
                public unsafe partial class Name43
                {
                    private readonly global::System.Collections.Generic.List<Name43.Name51> Name38 = default!;
                    private readonly global::System.Collections.Generic.List<(string Name52, int Name53)> Name37 = default!;
                            public Name36 Name28()
                {
                    if (Name37.Count == 0)
                        throw new InvalidOperationException("…1");
                    return new Name36(Name38, Name37);
                }
                    internal unsafe partial class Name51
                    {
                    }
                }
            }

            """";

        private const string Source0710 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0710
            {
                public static unsafe partial class Name20
                {
                    private const string Name9 = "…";
                    private const string Name14 = "…";
                    private const string Name12 = "…";
                    private const string Name16 = "…";
                    private static global::System.FormatException Name18(global::System.Xml.XmlException? value2 = default) { return default!; }
                    private unsafe partial class Name21 : global::System.IO.TextReader
                    {
            // BEGIN_CITED
                    private void Name19(char value1)
                    {
                        if (Name1)
                        {
                            if (Name2(value1, '-', '>', ref Name3))
                                Name1 = false;
                            return;
                        }

                        if (Name4)
                        {
                            if (Name2(value1, ']', '>', ref Name5))
                                Name4 = false;
                            return;
                        }

                        if (Name6)
                        {
                            if (Name7(value1))
                                Name6 = false;
                            return;
                        }

                        if (Name8(value1, Name9, ref Name10))   // <- MUST-NOT-FIRE here
                        {
                            Name11();
                            Name1 = true;
                            return;
                        }

                        if (Name8(
                                value1,
                                Name12,
                                ref Name13))
                        {
                            Name11();
                            Name6 = true;
                            return;
                        }

                        if (Name8(value1, Name14, ref Name15))
                        {
                            Name11();
                            Name4 = true;
                            return;
                        }

                        if (Name8(value1, Name16, ref Name17))
                            throw Name18();
                    }
            // END_CITED
                        private int Name10;
                        private int Name3;
                        private int Name15;
                        private int Name5;
                        private int Name13;
                        private int Name17;
                        private bool Name1;
                        private bool Name4;
                        private bool Name6;
                        private static bool Name8(char value3, string value4, ref int value5) { return default!; }
                        private static bool Name2(char value6, char value7, char value8, ref int value9) { return default!; }
                        private bool Name7(char value10) { return default!; }
                        private void Name11() { }
                    }
                }
            }

            """";

        private const string Source0711 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0711
            {
                public static unsafe partial class Name20
                {
                    private const string Name9 = "…";
                    private const string Name14 = "…";
                    private const string Name12 = "…";
                    private const string Name16 = "…";
                    private static global::System.FormatException Name18(global::System.Xml.XmlException? value2 = default) { return default!; }
                    private unsafe partial class Name21 : global::System.IO.TextReader
                    {
            // BEGIN_CITED
                    private void Name19(char value1)
                    {
                        if (Name1)
                        {
                            if (Name2(value1, '-', '>', ref Name3))
                                Name1 = false;
                            return;
                        }

                        if (Name4)
                        {
                            if (Name2(value1, ']', '>', ref Name5))
                                Name4 = false;
                            return;
                        }

                        if (Name6)
                        {
                            if (Name7(value1))
                                Name6 = false;
                            return;
                        }

                        if (Name8(value1, Name9, ref Name10))
                        {
                            Name11();
                            Name1 = true;
                            return;
                        }

                        if (Name8(
                                value1,
                                Name12,
                                ref Name13))
                        {
                            Name11();
                            Name6 = true;
                            return;
                        }

                        if (Name8(value1, Name14, ref Name15))   // <- MUST-NOT-FIRE here
                        {
                            Name11();
                            Name4 = true;
                            return;
                        }

                        if (Name8(value1, Name16, ref Name17))
                            throw Name18();
                    }
            // END_CITED
                        private int Name10;
                        private int Name3;
                        private int Name15;
                        private int Name5;
                        private int Name13;
                        private int Name17;
                        private bool Name1;
                        private bool Name4;
                        private bool Name6;
                        private static bool Name8(char value3, string value4, ref int value5) { return default!; }
                        private static bool Name2(char value6, char value7, char value8, ref int value9) { return default!; }
                        private bool Name7(char value10) { return default!; }
                        private void Name11() { }
                    }
                }
            }

            """";

        private const string Source0712 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0712
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static void Name1(ReadOnlySpan<float> value1, Span<int> value2, Span<int> value3, bool value4 = false)
                {
                    var value5 = value1.Length;
                    if (value5 == 0)
                        return;
                    const int value6 = 8;
                    for (var value7 = 0; value7 < value5; value7 += value6)
                    {
                        var value8 = value5 - value7 < value6 ? value5 : value7 + value6;
                        value2[value7] = value7;
                        for (var value9 = value7 + 1; value9 < value8; value9++)
                        {
                            var value10 = value1[value9];
                            var value11 = value9;
                            while (value11 > value7)
                            {
                                var value12 = value2[value11 - 1];
                                var value13 = value4 ? value10 > value1[value12] : value10 < value1[value12];
                                if (!value13)   // <- MUST-NOT-FIRE here
                                    break;
                                value2[value11] = value12;
                                value11--;
                            }

                            value2[value11] = value9;
                        }
                    }

                    if (value5 <= value6)
                        return;

                    var value14 = false;
                    var value15 = value6;
                    while (true)
                    {
                        var value16 = value14 ? value3 : value2;
                        var value17 = value14 ? value2 : value3;
                        var value18 = 0;
                        while (value18 < value5)
                        {
                            var value19 = value5 - value18;
                            var value20 = value15 < value19 ? value18 + value15 : value5;
                            var value21 = value15 > int.MaxValue - value15 ? int.MaxValue : value15 + value15;
                            var value22 = value21 < value19 ? value18 + value21 : value5;
                            var value23 = value18;
                            var value24 = value20;
                            var value25 = value18;
                            while (value23 < value20 && value24 < value22)
                            {
                                var value26 = value16[value23];
                                var value27 = value16[value24];
                                var value28 = value4
                                    ? value1[value27] > value1[value26]
                                    : value1[value27] < value1[value26];
                                value17[value25++] = value28 ? value16[value24++] : value16[value23++];
                            }
                            while (value23 < value20)
                                value17[value25++] = value16[value23++];
                            while (value24 < value22)
                                value17[value25++] = value16[value24++];
                            value18 = value22;
                        }

                        value14 = !value14;
                        if (value15 >= value5 - value15)
                            break;
                        value15 += value15;
                    }

                    if (value14)
                        value3[..value5].CopyTo(value2);
                }
            // END_CITED
                }
            }

            """";

        private const string Source0713 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0713
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static void Name1(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<float> value2,
                    Span<int> value3,
                    Span<int> value4)
                {
                    var value5 = value1.Length;
                    if (value5 == 0)
                        return;
                    const int value6 = 8;
                    for (var value7 = 0; value7 < value5; value7 += value6)
                    {
                        var value8 = value5 - value7 < value6 ? value5 : value7 + value6;
                        value3[value7] = value7;
                        for (var value9 = value7 + 1; value9 < value8; value9++)
                        {
                            var value10 = value1[value9];
                            var value11 = value2[value9];
                            var value12 = value9;
                            while (value12 > value7)
                            {
                                var value13 = value3[value12 - 1];
                                var value14 = value1[value13];
                                if (value10 < value14 || (value10 == value14 && value11 < value2[value13]))   // <- MUST-NOT-FIRE here
                                {
                                    value3[value12] = value13;
                                    value12--;
                                }
                                else
                                {
                                    break;
                                }
                            }

                            value3[value12] = value9;
                        }
                    }

                    if (value5 <= value6)
                        return;

                    var value15 = false;
                    var value16 = value6;
                    while (true)
                    {
                        var value17 = value15 ? value4 : value3;
                        var value18 = value15 ? value3 : value4;
                        var value19 = 0;
                        while (value19 < value5)
                        {
                            var value20 = value5 - value19;
                            var value21 = value16 < value20 ? value19 + value16 : value5;
                            var value22 = value16 > int.MaxValue - value16 ? int.MaxValue : value16 + value16;
                            var value23 = value22 < value20 ? value19 + value22 : value5;
                            var value24 = value19;
                            var value25 = value21;
                            var value26 = value19;
                            while (value24 < value21 && value25 < value23)
                            {
                                var value27 = value17[value24];
                                var value28 = value17[value25];
                                var value29 = value1[value27];
                                var value30 = value1[value28];
                                var value31 = value30 < value29 || (value30 == value29 && value2[value28] < value2[value27]);
                                value18[value26++] = value31 ? value17[value25++] : value17[value24++];
                            }
                            while (value24 < value21)
                                value18[value26++] = value17[value24++];
                            while (value25 < value23)
                                value18[value26++] = value17[value25++];
                            value19 = value23;
                        }

                        value15 = !value15;
                        if (value16 >= value5 - value16)
                            break;
                        value16 += value16;
                    }

                    if (value15)
                        value4[..value5].CopyTo(value3);
                }
            // END_CITED
                }
            }

            """";

        private const string Source0714 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0714
            {
                internal static unsafe partial class Name1
                {
                    public static float Name2(float value18) { return default!; }
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                
                
                private static float Name3(
                    float value1,
                    float value2,
                    float value3,
                    int value4,
                    float value5,
                    out bool value6)
                {
                    const float value7 = 1e-30f;
                    value6 = false;
                    var value8 = value2 + value3;
                    var value9 = value2 + 1f;
                    var value10 = value2 - 1f;
                    var value11 = 1f;
                    var value12 = 1f - value8 * value1 / value9;
                    if (Name1.Name2(value12) < value7)
                        value12 = value7;
                    value12 = 1f / value12;
                    var value13 = value12;
                    for (var value14 = 1; value14 <= value4; value14++)
                    {
                        var value15 = 2f * value14;
                        var value16 = value14 * (value3 - value14) * value1 /
                                          ((value10 + value15) * (value2 + value15));
                        value12 = 1f + value16 * value12;
                        if (Name1.Name2(value12) < value7)
                            value12 = value7;
                        value11 = 1f + value16 / value11;
                        if (Name1.Name2(value11) < value7)
                            value11 = value7;
                        value12 = 1f / value12;
                        value13 *= value12 * value11;
                        value16 = -(value2 + value14) * (value8 + value14) * value1 /
                                      ((value2 + value15) * (value9 + value15));
                        value12 = 1f + value16 * value12;
                        if (Name1.Name2(value12) < value7)
                            value12 = value7;
                        value11 = 1f + value16 / value11;
                        if (Name1.Name2(value11) < value7)
                            value11 = value7;
                        value12 = 1f / value12;
                        var value17 = value12 * value11;
                        value13 *= value17;
                        if (Name1.Name2(value17 - 1f) <= value5)   // <- MUST-NOT-FIRE here
                        {
                            value6 = true;
                            break;
                        }
                    }
                    return value13;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0715 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0715
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value17, int value18, string value19, Name4 value20, global::System.DateTime value21, double value22, double? value23, Name11 value24, int? value25, string value26, string value27, string value28) { }
                }
                public enum Name11
                {
                    Name19 = 0,
                    Name12 = 1,
                    Name18 = 2,
                    Name14 = 3,
                }
                internal static partial class Name22
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private static async Task<Name1> Name21(
                    Name2 value1,
                    int value2,
                    int value3,
                    string value4,
                    string value5)
                {
                    DateTime value6 = DateTime.UtcNow;
                    string[] value7 =
                    [
                        "…4",
                        value5,
                        "…5",
                        "…6",
                        "…7",
                        "…8",
                        "…9",
                        "…10",
                        "…11",
                        "…12",
                        "…13",
                        "…14",
                        "…15",
                        "…16",
                        "…17",
                        "…18",
                        "…19",
                        "…20" + Path.Combine(
                            value1.Name3,
                            "…21",
                            "…22",
                            value4)
                    ];
                    Name4 value8 =
                        Name5.Name6;
                    string value9 = Name7("…23", value7);
                    Stopwatch value10 = Stopwatch.StartNew();
                    Name8 value11;
                    try
                    {
                        value11 = await Name9(
                            "…24",
                            value7,
                            value1.Name10,
                            value8).ConfigureAwait(false);
                    }
                    catch (TimeoutException value12)   // <- MUST-FIRE here
                    {
                        value10.Stop();
                        return new Name1(
                            value2,
                            value3,
                            value4,
                            value8,
                            value6,
                            value10.Elapsed.TotalMilliseconds,
                            null,
                            Name11.Name12,
                            null,
                            value9,
                            string.Empty,
                            Name13(value12.Message));
                    }
                    catch (Exception value13)
                    {
                        value10.Stop();
                        return new Name1(
                            value2,
                            value3,
                            value4,
                            value8,
                            value6,
                            value10.Elapsed.TotalMilliseconds,
                            null,
                            Name11.Name14,
                            null,
                            value9,
                            string.Empty,
                            Name13(value13.ToString()));
                    }

                    value10.Stop();
                    Match value14 = Name15.Match(value11.Name16);
                    double? value15 = value14.Success
                        ? double.Parse(
                            value14.Groups["…25"].Value,
                            CultureInfo.InvariantCulture)
                        : null;
                    Name11 value16 = value11.Name17 != 0
                        ? Name11.Name18
                        : value15.HasValue
                            ? Name11.Name19
                            : Name11.Name14;
                    return new Name1(
                        value2,
                        value3,
                        value4,
                        value8,
                        value6,
                        value10.Elapsed.TotalMilliseconds,
                        value15,
                        value16,
                        value11.Name17,
                        value9,
                        Name13(value11.Name16),
                        Name13(value11.Name20));
                }
            // END_CITED
                    private static readonly global::System.Text.RegularExpressions.Regex Name15 = default!;
                    private static global::System.Threading.Tasks.Task<Name22.Name8> Name9(string value29, global::System.Collections.Generic.IReadOnlyList<string> value30, global::System.TimeSpan value31, Name4? value32 = default) { return default!; }
                    private static string Name7(string value33, global::System.Collections.Generic.IEnumerable<string> value34) { return default!; }
                    private static string Name13(string value35) { return default!; }
                    private unsafe partial record Name2
                    {
                        public string Name3 { get; init; }
                        public global::System.TimeSpan Name10 { get; init; }
                    }
                    private unsafe readonly partial record struct Name8
                    {
                        public int Name17 { get; init; }
                        public string Name16 { get; init; }
                        public string Name20 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name4
                {
                }
                public static unsafe partial class Name5
                {
                    public static Name4 Name6 { get; }
                }
            }

            """";

        private const string Source0716 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0716
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value17, int value18, string value19, Name4 value20, global::System.DateTime value21, double value22, double? value23, Name11 value24, int? value25, string value26, string value27, string value28) { }
                }
                public enum Name11
                {
                    Name19 = 0,
                    Name12 = 1,
                    Name18 = 2,
                    Name14 = 3,
                }
                internal static partial class Name22
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                private static async Task<Name1> Name21(
                    Name2 value1,
                    int value2,
                    int value3,
                    string value4,
                    string value5)
                {
                    DateTime value6 = DateTime.UtcNow;
                    string[] value7 =
                    [
                        "…4",
                        value5,
                        "…5",
                        "…6",
                        "…7",
                        "…8",
                        "…9",
                        "…10",
                        "…11",
                        "…12",
                        "…13",
                        "…14",
                        "…15",
                        "…16",
                        "…17",
                        "…18",
                        "…19",
                        "…20" + Path.Combine(
                            value1.Name3,
                            "…21",
                            "…22",
                            value4)
                    ];
                    Name4 value8 =
                        Name5.Name6;
                    string value9 = Name7("…23", value7);
                    Stopwatch value10 = Stopwatch.StartNew();
                    Name8 value11;
                    try
                    {
                        value11 = await Name9(
                            "…24",
                            value7,
                            value1.Name10,
                            value8).ConfigureAwait(false);
                    }
                    catch (TimeoutException value12)
                    {
                        value10.Stop();
                        return new Name1(
                            value2,
                            value3,
                            value4,
                            value8,
                            value6,
                            value10.Elapsed.TotalMilliseconds,
                            null,
                            Name11.Name12,
                            null,
                            value9,
                            string.Empty,
                            Name13(value12.Message));
                    }
                    catch (Exception value13)   // <- MUST-FIRE here
                    {
                        value10.Stop();
                        return new Name1(
                            value2,
                            value3,
                            value4,
                            value8,
                            value6,
                            value10.Elapsed.TotalMilliseconds,
                            null,
                            Name11.Name14,
                            null,
                            value9,
                            string.Empty,
                            Name13(value13.ToString()));
                    }

                    value10.Stop();
                    Match value14 = Name15.Match(value11.Name16);
                    double? value15 = value14.Success
                        ? double.Parse(
                            value14.Groups["…25"].Value,
                            CultureInfo.InvariantCulture)
                        : null;
                    Name11 value16 = value11.Name17 != 0
                        ? Name11.Name18
                        : value15.HasValue
                            ? Name11.Name19
                            : Name11.Name14;
                    return new Name1(
                        value2,
                        value3,
                        value4,
                        value8,
                        value6,
                        value10.Elapsed.TotalMilliseconds,
                        value15,
                        value16,
                        value11.Name17,
                        value9,
                        Name13(value11.Name16),
                        Name13(value11.Name20));
                }
            // END_CITED
                    private static readonly global::System.Text.RegularExpressions.Regex Name15 = default!;
                    private static global::System.Threading.Tasks.Task<Name22.Name8> Name9(string value29, global::System.Collections.Generic.IReadOnlyList<string> value30, global::System.TimeSpan value31, Name4? value32 = default) { return default!; }
                    private static string Name7(string value33, global::System.Collections.Generic.IEnumerable<string> value34) { return default!; }
                    private static string Name13(string value35) { return default!; }
                    private unsafe partial record Name2
                    {
                        public string Name3 { get; init; }
                        public global::System.TimeSpan Name10 { get; init; }
                    }
                    private unsafe readonly partial record struct Name8
                    {
                        public int Name17 { get; init; }
                        public string Name16 { get; init; }
                        public string Name20 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name4
                {
                }
                public static unsafe partial class Name5
                {
                    public static Name4 Name6 { get; }
                }
            }

            """";

        private const string Source0717 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0717
            {
                public static unsafe partial class Name3
                {
                    public const int Name4 = 1;
                    public const int Name5 = 6;
                    public static bool Name6(int value15) { return default!; }
                }
                internal static unsafe partial class Name8
                {
                    private unsafe partial record Name1
                    {
            // BEGIN_CITED
                    internal static Name1 Name7(string[] value1)
                    {
                        Dictionary<string, string> value2 = new(StringComparer.Ordinal);
                        for (int value3 = 0; value3 < value1.Length; value3++)
                        {
                            if (string.Equals(value1[value3], "…1", StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            if (!value1[value3].StartsWith("…2", StringComparison.Ordinal)
                                || value3 + 1 >= value1.Length)
                            {
                                throw new ArgumentException(
                                    $"…3{value1[value3]}…4",
                                    nameof(value1));
                            }

                            value2[value1[value3]] = value1[++value3];
                        }

                        string value4 = Name2(value2, "…5");
                        string value5 = Name2(value2, "…6");
                        int value7 = value2.TryGetValue("…7", out string? value6)
                            ? int.Parse(value6, CultureInfo.InvariantCulture)
                            : Name3.Name4;
                        int value9 = value2.TryGetValue("…8", out string? value8)
                            ? int.Parse(value8, CultureInfo.InvariantCulture)
                            : Name3.Name5;
                        int value11 = value2.TryGetValue(
                            "…9",
                            out string? value10)
                            ? int.Parse(value10, CultureInfo.InvariantCulture)
                            : 30_000;
                        if (value7
                                != Name3.Name4
                            || !Name3.Name6(value9)
                            || value11 <= 0)
                        {
                            throw new ArgumentOutOfRangeException(
                                nameof(value1),
                                "…10");
                        }

                        return new Name1(
                            Path.GetFullPath(value4),
                            Path.GetFullPath(value5),
                            value7,
                            value9,
                            TimeSpan.FromMilliseconds(value11));
                    }
            // END_CITED
                        public Name1(string value16, string value17, int value18, int value19, global::System.TimeSpan value20) { }
                                private static string Name2(
                        Dictionary<string, string> value12,
                        string value13)
                    {
                        return value12.TryGetValue(value13, out string? value14)
                            && !string.IsNullOrWhiteSpace(value14)
                            ? value14
                            : throw new ArgumentException(
                                $"…1{value13}…2",
                                nameof(value12));
                    }
                    }
                }
            }

            """";

        private const string Source0718 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0718
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(global::System.Collections.Generic.IReadOnlyList<Name4> value6, bool value7, string value8) { }
                }
                internal static partial class Name13
                {
            // BEGIN_CITED
                private static async Task<Name1>
                    Name12(
                        Name2 value1,
                        double value2,
                        Name3 value3)
                {
                    List<Name4> value4 = [];
                    using CancellationTokenSource value5 = new(
                        TimeSpan.FromSeconds(
                            value3.Name5));
                    try
                    {
                        while (true)
                        {
                            value4.Add(
                                await value1.Name6(
                                    value5.Token).ConfigureAwait(false));
                            if (Name7.Name8(
                                    value4,
                                    value2,
                                    value3.Name9,
                                    value3.Name10,
                                    value3.Name11))
                            {
                                return new Name1(
                                    value4,
                                    true,
                                    string.Empty);
                            }
                        }
                    }
                    catch (OperationCanceledException)   // <- MUST-FIRE here
                        when (value5.IsCancellationRequested)
                    {
                        return new Name1(
                            value4,
                            false,
                            "…1");
                    }
                }
            // END_CITED
                }
                internal unsafe partial class Name2 : global::System.IDisposable
                {
                    internal global::System.Threading.Tasks.Task<Name4> Name6(global::System.Threading.CancellationToken value9 = default) { return default!; }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name3
                {
                    public int Name5 { get; init; }
                    public double Name9 { get; init; }
                    public double Name10 { get; init; }
                    public double Name11 { get; init; }
                }
                public unsafe readonly partial record struct Name4
                {
                }
                public static unsafe partial class Name7
                {
                    public static bool Name8(global::System.Collections.Generic.IReadOnlyList<Name4> value10, double value11, double value12, double value13, double value14) { return default!; }
                }
            }

            """";

        private const string Source0719 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0719
            {
                public unsafe readonly partial record struct Name1
                {
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                public static bool Name4(
                    IReadOnlyList<Name1> value1,
                    double value2,
                    double value3,
                    double value4,
                    double value5)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (value1.Count < Name2)
                    {
                        return false;
                    }

                    int value6 = value1.Count - Name2;
                    for (int value7 = value6; value7 < value1.Count; value7++)
                    {
                        if (!Name3(   // <- MUST-NOT-FIRE here
                                value1[value7],
                                value2,
                                value3,
                                value4,
                                value5))
                        {
                            return false;
                        }
                    }

                    return true;
                }
            // END_CITED
                    public const int Name2 = 3;
                    public static bool Name3(Name1 value8, double value9, double value10, double value11, double value12) { return default!; }
                }
            }

            """";

        private const string Source0720 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0720
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name9 { get; init; }
                    public int Name8 { get; init; }
                    public int Name7 { get; init; }
                    public int Name11 { get; init; }
                    public int Name10 { get; init; }
                }
                public static unsafe partial class Name2
                {
                    public const int Name3 = 16;
                    public const int Name18 = 64;
                    public const int Name13 = 0;
                    public static readonly Name4[] Name5 = default!;
                }
                public static unsafe partial class Name20
                {
            // BEGIN_CITED
                
                
                
                
                private static void Name19(
                    ReadOnlySpan<ushort> value1,
                    Name1 value2,
                    int value3,
                    Span<ulong> value4,
                    Span<ulong> value5,
                    ReadOnlySpan<int> value6)
                {
                    const int value7 =
                        Name2.Name3 * Name2.Name3 / 64;
                    const int value8 = 0;
                    const int value9 = 1;
                    const int value10 = 2;
                    ReadOnlySpan<Name4> value11 = Name2.Name5;
                    ReadOnlySpan<bool> value12 = Name6;
                    bool value13 = !value6.IsEmpty;
                    Span<ulong> value14 = stackalloc ulong[3 * value7];
                    Span<ulong> value15 = stackalloc ulong[value11.Length * value7];
                    Span<int> value16 =
                    [
                        value2.Name7 - value3,
                        value2.Name8 - value3,
                        value2.Name9 - value3
                    ];
                    int value17 = value2.Name10 - value3;
                    int value18 = value2.Name11 - value3;
                    for (int value19 = 0; value19 < Name2.Name3; value19++)
                    {
                        value14.Clear();
                        ulong value20 = 0;
                        for (int value21 = 0; value21 < Name2.Name3; value21++)
                        {
                            ReadOnlySpan<ushort> value22 = value1.Slice(
                                (value19 * Name2.Name3 + value21) * Name2.Name3,
                                Name2.Name3);
                            Vector128<ushort> value23 = Vector128.Create<ushort>(value22);
                            Vector128<ushort> value24 = Vector128.Create<ushort>(value22[Vector128<ushort>.Count..]);
                            uint value25 = Name12(value23, value24, Name2.Name13);
                            uint value26 = 0;
                            for (int value27 = 1; value27 < value11.Length; value27++)
                            {
                                if (!value12[value27])   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                uint value28 = Name12(value23, value24, value11[value27].Name14);
                                if (value28 == 0)
                                {
                                    continue;
                                }

                                value26 |= value28;
                                if (value13)
                                {
                                    ulong value29 = 1UL << value27;
                                    if ((value20 & value29) == 0)
                                    {
                                        value20 |= value29;
                                        value15.Slice(value27 * value7, value7).Clear();
                                    }

                                    Name15(
                                        value15.Slice(value27 * value7, value7),
                                        value28,
                                        value21);
                                }
                            }

                            uint value30 = ~(value25 | value26) & 0xFFFF;
                            Name16(value16[value8], value25, value31: true);
                            Name16(value16[value9], value26, value31: true);
                            Name16(value16[value10], value30, value31: true);
                            Name15(value14.Slice(value8 * value7, value7), value25, value21);
                            Name15(value14.Slice(value9 * value7, value7), value26, value21);
                            Name15(value14.Slice(value10 * value7, value7), value30, value21);
                            Name16(value17, value26, value31: false);
                            Name16(value18, value30, value31: false);
                            Name17(value4, value17, value26, value21, value19);
                            Name17(value4, value18, value30, value21, value19);
                        }

                        int value32 = value19 * value7;
                        for (int value33 = 0; value33 < value16.Length; value33++)
                        {
                            ReadOnlySpan<ulong> value34 = value14.Slice(value33 * value7, value7);
                            if ((value34[0] | value34[1] | value34[2] | value34[3]) == 0)
                            {
                                continue;
                            }

                            Span<ulong> value35 = value4.Slice(value16[value33] + value32, value7);
                            for (int value36 = 0; value36 < value7; value36++)
                            {
                                value35[value36] |= value34[value36];
                            }
                        }

                        while (value20 != 0)
                        {
                            int value37 = BitOperations.TrailingZeroCount(value20);
                            value20 &= value20 - 1;
                            int value38 =
                                value6[value37] * Name2.Name18
                                + value32;
                            for (int value39 = 0; value39 < value7; value39++)
                            {
                                value5[value38 + value39] |=
                                    value15[value37 * value7 + value39];
                            }
                        }
                    }
                }
            // END_CITED
                    private static readonly bool[] Name6 = default!;
                    private static uint Name12(global::System.Runtime.Intrinsics.Vector128<ushort> value42, global::System.Runtime.Intrinsics.Vector128<ushort> value43, int value44) { return default!; }
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static void Name16(int value40, uint value41, bool value31)
                {
                    if (value41 != 0 && value40 < 0)
                    {
                        throw new InvalidDataException(
                            value31
                                ? "…1"
                                : "…2");
                    }
                }
                    private static void Name17(global::System.Span<ulong> value45, int value46, uint value47, int value48, int value49) { }
                    private static void Name15(global::System.Span<ulong> value50, uint value51, int value52) { }
                }
                public unsafe readonly partial record struct Name4
                {
                    public int Name14 { get; init; }
                }
            }

            """";

        private const string Source0721 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0721
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name11(
                        IMethodSymbol? value1)
                    {
                        if (value1 is null || value1.IsStatic)
                        {
                            return;
                        }

                        foreach (IFieldSymbol value2 in value1.ContainingType
                            .GetMembers()
                            .OfType<IFieldSymbol>()
                            .Where(Name1))
                        {
                            if (Name2.ContainsKey(value2))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            SyntaxNode value3 = value2.DeclaringSyntaxReferences[0]
                                .GetSyntax(Name3.Name4);
                            Name2.Add(
                                value2,
                                Name5.Name6(
                                    value2,
                                    value3,
                                    Name7.Name8,
                                    value4: false,
                                    value5: false,
                                    Name9.Name10));
                        }
                    }
            // END_CITED
                        private readonly Name12.Name14 Name3 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name12.Name13.Name5> Name2 = default!;
                        private bool Name1(global::Microsoft.CodeAnalysis.IFieldSymbol value7) { return default!; }
                        private unsafe partial class Name5
                        {
                            internal static Name12.Name13.Name5 Name6(global::Microsoft.CodeAnalysis.ISymbol value8, global::Microsoft.CodeAnalysis.SyntaxNode value9, Name12.Name13.Name7 value10, bool value4, bool value5, Name12.Name13.Name9 value11 = (Name12.Name13.Name9)0) { return default!; }
                        }
                        private enum Name7
                        {
                            Name15 = 0,
                            Name8 = 1,
                            Name16 = 2,
                            Name17 = 3,
                            Name18 = 4,
                        }
                        private enum Name9
                        {
                            Name19 = 0,
                            Name10 = 1,
                            Name20 = 2,
                        }
                    }
                    private unsafe partial interface Name14
                    {
                        global::System.Threading.CancellationToken Name4 { get; }
                    }
                }
            }

            """";

        private const string Source0722 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0722
            {
                public unsafe partial class Name24 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value22) { }
                    private unsafe partial class Name25 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name23(ControlFlowGraph value1)
                    {
                        Name1.Name2.ThrowIfCancellationRequested();
                        Name3.Clear();
                        Name4.Clear();
                        Name5(value1);
                        Name6(value1);
                        BasicBlock value2 = value1.Blocks[0];
                        Name7 value3 = Name8();
                        Dictionary<BasicBlock, Name7> value4 = new();
                        Dictionary<BasicBlock, Name7> value5 = new();
                        Queue<BasicBlock> value6 = new([value2]);

                        Name9 = true;
                        Name10 = true;
                        while (value6.Count != 0)
                        {
                            Name1.Name2.ThrowIfCancellationRequested();
                            BasicBlock value7 = value6.Dequeue();
                            Name7 value8;
                            if (value7 == value2)
                            {
                                value8 = Name11(value3);
                            }
                            else
                            {
                                Name7[] value12 = Name12(value1, value7)
                                    .Where(value9 => value9.Source is not null
                                        && !Name13(value1, value9.Source)
                                        && value5.ContainsKey(value9.Source))
                                    .Select(value10 => Name14(
                                        value1,
                                        value10,
                                        value5[value10.Source!],
                                        value11: false))
                                    .ToArray();
                                if (value12.Length == 0)
                                {
                                    continue;
                                }

                                value8 = Name15(value12);
                            }

                            if (value4.TryGetValue(value7, out Name7? value13)
                                && Name16(value13, value8))
                            {
                                continue;
                            }

                            value4[value7] = value8;
                            Name7 value14;
                            if (Name17.Contains(value7.Ordinal))
                            {
                                Name18(value8);
                                Name19(value7);
                                value14 = Name8();
                            }
                            else
                            {
                                value14 = value8;
                            }
                            bool value16 = !value5.TryGetValue(value7, out Name7? value15)
                                || !Name16(value15, value14);
                            value5[value7] = value14;
                            if (value16)
                            {
                                foreach (BasicBlock value17 in Name20(value1, value7))
                                {
                                    value6.Enqueue(value17);
                                }
                            }
                        }

                        Name10 = false;
                        Name21(value1, value5);
                        Name22.AddRange(value5
                            .Where(value18 => value18.Key.Kind == BasicBlockKind.Exit)
                            .Select(value19 => value19.Value));

                        foreach (BasicBlock value20 in value1.Blocks)
                        {
                            Name1.Name2.ThrowIfCancellationRequested();
                            if (!value4.TryGetValue(value20, out Name7? value21))
                            {
                                continue;
                            }

                            if (!Name17.Contains(value20.Ordinal))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            Name18(value21);
                            Name19(value20);
                        }

                        Name9 = false;
                    }
            // END_CITED
                        private readonly Name24.Name26 Name1 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name4 = default!;
                        private readonly global::System.Collections.Generic.List<Name24.Name25.Name7> Name22 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name24.Name25.Name27>> Name3 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name17 = default!;
                        private bool Name9;
                        private bool Name10;
                        private void Name6(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value23) { }
                        private void Name21(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value24, global::System.Collections.Generic.IReadOnlyDictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock, Name24.Name25.Name7> value25) { }
                        private void Name19(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value26) { }
                        private void Name5(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value27) { }
                        private Name24.Name25.Name7 Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value28, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value29, Name24.Name25.Name7 value30, bool value11) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[] Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value31, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value32) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value33, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value34, bool value35 = false) { return default!; }
                        private static bool Name13(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value37) { return default!; }
                        private Name24.Name25.Name7 Name8() { return default!; }
                        private void Name18(Name24.Name25.Name7 value38) { }
                        private static Name24.Name25.Name7 Name15(global::System.Collections.Generic.IReadOnlyList<Name24.Name25.Name7> value39) { return default!; }
                        private static Name24.Name25.Name7 Name11(Name24.Name25.Name7 value40) { return default!; }
                        private static bool Name16(Name24.Name25.Name7 value41, Name24.Name25.Name7 value42) { return default!; }
                        private unsafe partial class Name27
                        {
                        }
                        private unsafe partial class Name7
                        {
                        }
                    }
                    private unsafe partial interface Name26
                    {
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                }
            }

            """";

        private const string Source0723 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0723
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name7(ControlFlowGraph value1)
                    {
                        Name1.Clear();
                        foreach (ControlFlowRegion value2 in Name2(value1.Root))
                        {
                            if (value2.Kind != ControlFlowRegionKind.LocalLifetime)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            foreach (ILocalSymbol value3 in value2.Locals)
                            {
                                if (Name3(value3.Type)
                                    || Name4(value3.Type)
                                    || Name5(value3.Type)
                                    || Name6(value3.Type))
                                {
                                    Name1[value3] = value2;
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name1 = new(SymbolEqualityComparer.Default);
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value5) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value6) { return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value7) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value8) { return default!; }
                        private bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value9) { return default!; }
                    }
                }
            }

            """";

        private const string Source0724 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0724
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name5(
                        ControlFlowGraph value1,
                        IReadOnlyDictionary<BasicBlock, Name1> value2)
                    {
                        foreach (KeyValuePair<BasicBlock, Name1> value3 in value2)
                        {
                            if (Name2(value1, value3.Key))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            foreach (ControlFlowBranch value4 in Name3(value1, value3.Key))
                            {
                                _ = Name4(value1, value4, value3.Value, value5: true);
                            }
                        }
                    }
            // END_CITED
                        private Name6.Name7.Name1 Name4(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value7, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value8, Name6.Name7.Name1 value9, bool value5) => OpaqueStub.Value<Name6.Name7.Name1>();
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value10, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value11) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[]>();
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value12, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value13) => OpaqueStub.Value<bool>();
                        internal void AnalyzeFinallyBlocks(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph g, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock b) { if (Name2(g, b)) { _ = Name3(g, b); } }
                        private unsafe partial class Name1
                        {
                        }
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source0725 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0725
            {
                public unsafe partial class Name32 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value11) { }
                    private unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name31(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)
                            || value3 is not IInvocationOperation value5
                            || !Name3(value5) && !Name4(value5))
                        {
                            return;
                        }
                        foreach (IArgumentOperation value6 in value5.Arguments)
                        {
                            if (value6.Parameter?.RefKind == RefKind.Out && Name5(value6.Parameter.Type))   // <- MUST-NOT-FIRE here
                            {
                                ISymbol? value7 = Name6(value6.Value);
                                if (value7 is not null && value2.Name7.TryGetValue(value7, out Name8? value8)
                                    && value8.Name9.SyntaxTree == value5.Syntax.SyntaxTree && value8.Name9.Span == value5.Syntax.Span)
                                {
                                    value8.Name10 = value4 ? Name11.Name12 : Name11.Name13;
                                    value8.Name14 = value4;
                                    value8.Name15 = false;
                                    value8.Name16 = value4 && value7 is ILocalSymbol;
                                }
                                continue;
                            }
                            if (value6.Parameter?.RefKind != RefKind.Out || !Name17(value6.Parameter.Type))
                            {
                                continue;
                            }
                            ISymbol? value9 = Name6(value6.Value);
                            if (value9 is not null && value2.Name18.TryGetValue(value9, out Name19? value10)
                                && value10.Name20.SyntaxTree == value5.Syntax.SyntaxTree
                                && value10.Name20.Span == value5.Syntax.Span)
                            {
                                value10.Name21 = !value4;
                                value10.Name22 = false;
                                value10.Name23 = false;
                                value10.Name24 = Name25.Name26;
                                if (!value4 && value10.Name27)
                                {
                                    value10.Name28.Name29 = value10.Name30;
                                }
                            }
                        }
                    }
            // END_CITED
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value12, scoped out global::Microsoft.CodeAnalysis.IOperation? value13, scoped out bool value14) { value13 = default!; value14 = default!; return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value15) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value17) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name19> Name18 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name8> Name7 { get; }
                        }
                        private enum Name11
                        {
                            Name13 = 0,
                            Name12 = 1,
                            Name35 = 2,
                            Name36 = 3,
                            Name37 = 4,
                        }
                        private unsafe partial class Name19
                        {
                            internal Name32.Name33.Name34 Name28 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name21 { get; set; }
                            internal bool Name23 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name30 { get; set; }
                            internal Name32.Name33.Name25 Name24 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name20 { get; }
                        }
                        private enum Name25
                        {
                            Name26 = 0,
                            Name38 = 1,
                            Name39 = 2,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name29 { get; set; }
                        }
                        private unsafe partial class Name8
                        {
                            internal Name32.Name33.Name11 Name10 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name16 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0726 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0726
            {
                public unsafe partial class Name32 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value11) { }
                    private unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name31(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)
                            || value3 is not IInvocationOperation value5
                            || !Name3(value5) && !Name4(value5))
                        {
                            return;
                        }
                        foreach (IArgumentOperation value6 in value5.Arguments)
                        {
                            if (value6.Parameter?.RefKind == RefKind.Out && Name5(value6.Parameter.Type))
                            {
                                ISymbol? value7 = Name6(value6.Value);
                                if (value7 is not null && value2.Name7.TryGetValue(value7, out Name8? value8)
                                    && value8.Name9.SyntaxTree == value5.Syntax.SyntaxTree && value8.Name9.Span == value5.Syntax.Span)
                                {
                                    value8.Name10 = value4 ? Name11.Name12 : Name11.Name13;
                                    value8.Name14 = value4;
                                    value8.Name15 = false;
                                    value8.Name16 = value4 && value7 is ILocalSymbol;
                                }
                                continue;
                            }
                            if (value6.Parameter?.RefKind != RefKind.Out || !Name17(value6.Parameter.Type))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }
                            ISymbol? value9 = Name6(value6.Value);
                            if (value9 is not null && value2.Name18.TryGetValue(value9, out Name19? value10)
                                && value10.Name20.SyntaxTree == value5.Syntax.SyntaxTree
                                && value10.Name20.Span == value5.Syntax.Span)
                            {
                                value10.Name21 = !value4;
                                value10.Name22 = false;
                                value10.Name23 = false;
                                value10.Name24 = Name25.Name26;
                                if (!value4 && value10.Name27)
                                {
                                    value10.Name28.Name29 = value10.Name30;
                                }
                            }
                        }
                    }
            // END_CITED
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value12, scoped out global::Microsoft.CodeAnalysis.IOperation? value13, scoped out bool value14) { value13 = default!; value14 = default!; return default!; }
                        private bool Name4(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value15) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value17) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name19> Name18 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name8> Name7 { get; }
                        }
                        private enum Name11
                        {
                            Name13 = 0,
                            Name12 = 1,
                            Name35 = 2,
                            Name36 = 3,
                            Name37 = 4,
                        }
                        private unsafe partial class Name19
                        {
                            internal Name32.Name33.Name34 Name28 { get; set; }
                            internal bool Name27 { get; set; }
                            internal bool Name21 { get; set; }
                            internal bool Name23 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name30 { get; set; }
                            internal Name32.Name33.Name25 Name24 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name20 { get; }
                        }
                        private enum Name25
                        {
                            Name26 = 0,
                            Name38 = 1,
                            Name39 = 2,
                        }
                        private unsafe partial class Name34
                        {
                            internal bool Name29 { get; set; }
                        }
                        private unsafe partial class Name8
                        {
                            internal Name32.Name33.Name11 Name10 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name16 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0727 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0727
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name5(IEnumerable<Name1> value1)
                    {
                        Name1 value2 = Name1.Name2;
                        foreach (Name1 value3 in value1)
                        {
                            if (value3 == Name1.Name3)   // <- MUST-NOT-FIRE here
                            {
                                return Name1.Name3;
                            }

                            if (value3 == Name1.Name4)
                            {
                                value2 = Name1.Name4;
                            }
                        }

                        return value2;
                    }
            // END_CITED
                        private enum Name1
                        {
                            Name2 = 0,
                            Name4 = 1,
                            Name3 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source0728 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0728
            {
                public unsafe partial class Name47 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value19) { }
                    internal unsafe partial class Name1
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name4 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value20, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value21) { return default!; }
                    }
                    private unsafe partial class Name48 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    public override void VisitInvocation(IInvocationOperation value1)
                    {
                        if (value1.TargetMethod.IsStatic
                            && ((value1.TargetMethod.Name is "…1" or "…2"
                                    && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name4))
                                || (value1.TargetMethod.Name is "…3" or "…4"
                                    && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name5))))
                        {
                            
                            Name6(value1);
                            base.VisitInvocation(value1);
                            return;
                        }

                        if (value1.IsImplicit && Name7(value1) && Name8(value1.Type))
                        {
                            base.VisitInvocation(value1);
                            return;
                        }
                        bool value2 = Name9.Remove(value1);
                        if (Name10(value1))
                        {
                            Name11(value1);
                        }
                        else if (!value2 && Name12(value1))
                        {
                            Name13(value1);
                            if (string.Equals(value1.TargetMethod.Name, "…5", StringComparison.Ordinal) && Name1.Name2(value1.TargetMethod.ContainingType, Name3.Name14))
                                Name15(value1);
                        }
                        else if (!value2
                            && Name8(value1.TargetMethod.ContainingType))
                        {
                            Name16(value1);
                        }

                        if (Name17(
                            value1.TargetMethod.ContainingType))
                        {
                            Name18(value1);
                        }

                        if (value1.IsImplicit)
                        {
                            
                            if (Name19(value1.Instance) is IFlowCaptureReferenceOperation { } value3
                                && Name20.ContainsKey(value3.Id)
                                && Name21(value3) is Name22 value4)
                            {
                                value4.Name23 = true;
                            }

                            base.VisitInvocation(value1);
                            return;
                        }

                        IOperation? value5 = Name19(value1.Instance);
                        Name22? value6 = Name21(value5);
                        Name24? value7 = Name25(value5);
                        Name24? value8 = null;

                        if (value6 is not null)
                        {
                            if (!Name26(value6, value1.Syntax, value1.TargetMethod.Name))
                            {
                                base.VisitInvocation(value1);
                                return;
                            }

                            if (string.Equals(value1.TargetMethod.Name, "…6", StringComparison.Ordinal))
                            {
                                value6.Name23 = true;
                            }

                            if (value1.TargetMethod.Name is "…7" or "…8" or "…9")
                            {
                                value8 = value6.Name27;
                            }
                        }

                        if (value7 is not null)
                        {
                            Name28(value7, value1.TargetMethod.Name, value1.Syntax);
                            if (Name29(value1))
                            {
                                value8 = value7;
                            }
                        }

                        foreach (IArgumentOperation value9 in value1.Arguments)
                        {
                            IOperation? value10 = Name19(value9.Value);
                            if (value10 is null
                                || !Name30(value10.Type)
                                || Name25(value10) is not Name24 value11)
                            {
                                continue;
                            }

                            if (Name31(value1.TargetMethod, value9.Parameter) is string value12)
                            {
                                Name28(value11, value12, value1.Syntax);
                            }
                        }

                        if (Name32(value1))
                        {
                            Name33(value1);
                        }
                        else if (Name34(value1))
                        {
                            Name35(value1);
                        }
                        else if (Name36(value1))
                        {
                            Name37(value1);
                        }
                        else if (Name38(value1))
                        {
                            Name39(value1);
                        }

                        bool value13 = false;
                        if (value8 is not null)
                        {
                            value13 = Name40.Add(value8);
                            Name41.Add((value8.Name42, value6?.Name43 ?? value8.Name44));
                            Name45(value1, value8);
                        }

                        int value14 = Name41.Count;
                        HashSet<Name24>? value15 = null;
                        if (Name46(value1))
                        {
                            value15 = [];
                            foreach (IArgumentOperation value16 in value1.Arguments)
                            {
                                if (value16.Parameter?.RefKind == RefKind.Out)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }
                                Name22? value17 = Name21(Name19(value16.Value));
                                if (value17 is not null)
                                {
                                    Name26(value17, value16.Syntax, value1.TargetMethod.Name);
                                    Name41.Add((value17.Name27.Name42, value17.Name43));
                                    if (Name40.Add(value17.Name27))
                                    {
                                        value15.Add(value17.Name27);
                                    }
                                    Name45(value1, value17.Name27);
                                }
                            }
                        }

                        try
                        {
                            base.VisitInvocation(value1);
                        }
                        finally
                        {
                            if (value15 is not null)
                            {
                                Name41.RemoveRange(value14, Name41.Count - value14);
                                foreach (Name24 value18 in value15)
                                {
                                    Name40.Remove(value18);
                                }
                            }
                            if (value8 is not null)
                            {
                                Name41.RemoveAt(Name41.Count - 1);
                                if (value13)
                                {
                                    Name40.Remove(value8);
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name47.Name1 Name3 = default!;
                        private global::System.Collections.Generic.HashSet<Name47.Name48.Name24> Name40 = default!;
                        private readonly global::System.Collections.Generic.List<(global::Microsoft.CodeAnalysis.ISymbol? Name49, string Name50)> Name41 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name20 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.Operations.IInvocationOperation> Name9 = default!;
                        private void Name16(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value22) { }
                        private void Name11(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value23) { }
                        private void Name18(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) { }
                        private void Name13(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value25) { }
                        private bool Name12(global::Microsoft.CodeAnalysis.IOperation value26) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value27) { return default!; }
                        private void Name15(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value28) { }
                        private void Name6(global::Microsoft.CodeAnalysis.IOperation value29) { }
                        private bool Name32(global::Microsoft.CodeAnalysis.IOperation value30) { return default!; }
                        private void Name33(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value31) { }
                        private void Name35(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value32) { }
                        private void Name37(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value33) { }
                        private bool Name38(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value34) { return default!; }
                        private void Name39(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value35) { }
                        private void Name28(Name47.Name48.Name24 value36, string value37, global::Microsoft.CodeAnalysis.SyntaxNode value38) { }
                        private void Name45(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value39, Name47.Name48.Name24 value40) { }
                        private bool Name26(Name47.Name48.Name22 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42, string value43) { return default!; }
                        private Name47.Name48.Name24? Name25(global::Microsoft.CodeAnalysis.IOperation? value44) { return default!; }
                        private Name47.Name48.Name22? Name21(global::Microsoft.CodeAnalysis.IOperation? value45) { return default!; }
                        private string? Name31(global::Microsoft.CodeAnalysis.IMethodSymbol value46, global::Microsoft.CodeAnalysis.IParameterSymbol? value47) { return default!; }
                        private bool Name29(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value48) { return default!; }
                        private bool Name34(global::Microsoft.CodeAnalysis.IOperation value49) { return default!; }
                        private bool Name46(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value50) { return default!; }
                        private bool Name36(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value51) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name19(global::Microsoft.CodeAnalysis.IOperation? value52) { return default!; }
                        private static bool Name7(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) { return default!; }
                        private bool Name30(global::Microsoft.CodeAnalysis.ITypeSymbol? value54) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value55) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ITypeSymbol? value56) { return default!; }
                        private unsafe partial class Name22
                        {
                            internal Name47.Name48.Name24 Name27 { get; set; }
                            internal bool Name23 { get; set; }
                            internal string Name43 { get; }
                        }
                        private unsafe partial class Name24
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name42 { get; }
                            internal string Name44 { get; }
                        }
                    }
                }
            }

            """";

        private const string Source0729 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0729
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value21) { }
                    private unsafe partial class Name19 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name11(IInvocationOperation value1)
                    {
                        foreach (IArgumentOperation value2 in value1.Arguments)
                        {
                            if (value2.Parameter?.RefKind != RefKind.Out || !Name1(value2.Parameter.Type)) continue;   // <- MUST-NOT-FIRE here
                            ISymbol? value3 = Name2(value2.Value);
                            if (Name3(value1) && value3 is not ILocalSymbol)
                            {
                                Name4(Name5.Name6,
                                    value2.Syntax, value1.TargetMethod.Name);
                                continue;
                            }
                            if (value3 is null) continue;
                            Name7 value4 = new(value3, value2.Syntax);
                            Name8(value4, value1.Syntax, value5: value3 is ILocalSymbol, value6: false);
                            Name9[value3].Name10 = true;
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 Name16 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name18.Name19.Name21> Name9 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name15 = default!;
                        private bool Name14;
                        private void Name8(Name18.Name19.Name7 value22, global::Microsoft.CodeAnalysis.SyntaxNode value23, bool value5, bool value6) { }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation value25) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value26) { return default!; }
                                private void Name4(DiagnosticDescriptor value7, SyntaxNode value8, params object[] value9) =>
                        Name12(value7, value8, value10: null, value9);
                                private void Name12(
                        DiagnosticDescriptor value11,
                        SyntaxNode value12,
                        string? value10,
                        params object[] value13)
                    {
                        if (Name14)
                        {
                            return;
                        }

                        string value14 = value11.Id + "…1" + value12.SpanStart + "…2" + string.Join("…3", value13);
                        if (!Name15.Add(value14))
                        {
                            return;
                        }

                        FileLinePositionSpan value15 = value12.GetLocation().GetLineSpan();
                        string value17 = value10
                            ?? string.Join("…4", value13.Select(value16 => value16?.ToString() ?? string.Empty));
                        string value19 = string.IsNullOrEmpty(value15.Path)
                            ? value12.SyntaxTree.FilePath is { Length: > 0 } value18 ? value18 : "…5"
                            : value15.Path;
                        ImmutableDictionary<string, string?> value20 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value11.Id)
                            .Add("…7", value17)
                            .Add("…8", value17)
                            .Add("…9", $"{value19}…10{value15.StartLinePosition.Line + 1}…11{value15.StartLinePosition.Character + 1}")
                            .Add("…12", value19)
                            .Add("…13", (value15.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value15.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value11.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value11.Id);
                        Name16.Name17(Diagnostic.Create(
                            value11,
                            value12.GetLocation(),
                            properties: value20,
                            messageArgs: value13));
                    }
                        private unsafe partial class Name21
                        {
                            internal bool Name10 { get; set; }
                        }
                        private unsafe readonly partial struct Name7
                        {
                            internal Name7(global::Microsoft.CodeAnalysis.ISymbol? value27, global::Microsoft.CodeAnalysis.SyntaxNode value28) { }
                        }
                    }
                    private unsafe partial interface Name20
                    {
                        void Name17(global::Microsoft.CodeAnalysis.Diagnostic value29);
                    }
                }
                internal static unsafe partial class Name5
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = Name13(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name13(string value30, string value31, string value32, global::Microsoft.CodeAnalysis.DiagnosticSeverity value33 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value34 = default) { return default!; }
                }
            }

            """";

        private const string Source0730 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0730
            {
                internal static unsafe partial class Name11
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name22(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name22(string value27, string value28, string value29, global::Microsoft.CodeAnalysis.DiagnosticSeverity value30 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value31 = default) { return default!; }
                }
                public unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value32) { }
                    private unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name20(
                        IInvocationOperation value1)
                    {
                        IArgumentOperation? value3 = value1.Arguments
                            .FirstOrDefault(value2 => string.Equals(value2.Parameter?.Name, "…1", StringComparison.Ordinal));
                        Name1? value4 = Name2(
                            Name3(value3?.Value));
                        if (value4 is null
                            || !Name4(
                                value4,
                                value1.Syntax,
                                value1.TargetMethod.Name))
                        {
                            return;
                        }

                        IArgumentOperation? value6 = value1.Arguments
                            .FirstOrDefault(value5 => string.Equals(value5.Parameter?.Name, "…2", StringComparison.Ordinal));
                        Name5? value7 = Name6(
                            Name3(value6?.Value));
                        if (value7 is not null)
                        {
                            Name7(
                                value7,
                                value6!.Syntax,
                                value1.TargetMethod.Name);
                        }

                        foreach (IArgumentOperation value8 in value1.Arguments)
                        {
                            if (value8.Parameter?.RefKind != RefKind.Out   // <- MUST-NOT-FIRE here
                                || !Name8(value8.Value.Type))
                            {
                                continue;
                            }

                            IOperation? value9 = Name3(value8.Value);
                            ISymbol? value10 = value9 is null
                                ? null
                                : Name9(value9);
                            if (value10 is not ILocalSymbol)
                            {
                                Name10(
                                    Name11
                                        .Name12,
                                    value8.Syntax,
                                    value1.TargetMethod.Name);
                                continue;
                            }

                            Name5 value12 = new(
                                value10,
                                value4,
                                value4.Name13,
                                value11: false,
                                value8.Syntax)
                            {
                                Name14 =
                                    value4.Name15,
                                Name16 = true
                            };
                            Name17[value10] = value12;
                            value4.Name18 = false;
                            value4.Name19 = true;
                        }
                    }
            // END_CITED
                        private readonly Name27.Name29 Name25 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name27.Name28.Name5> Name17 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name9(global::Microsoft.CodeAnalysis.IOperation value33) { return default!; }
                        private bool Name4(Name27.Name28.Name1 value34, global::Microsoft.CodeAnalysis.SyntaxNode value35, string value36) { return default!; }
                        private bool Name7(Name27.Name28.Name5 value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, string value39) { return default!; }
                        private Name27.Name28.Name1? Name2(global::Microsoft.CodeAnalysis.IOperation? value40) { return default!; }
                        private Name27.Name28.Name5? Name6(global::Microsoft.CodeAnalysis.IOperation? value41) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name3(global::Microsoft.CodeAnalysis.IOperation? value42) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value43) { return default!; }
                                private void Name10(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name21(value13, value14, value16: null, value15);
                                private void Name21(
                        DiagnosticDescriptor value17,
                        SyntaxNode value18,
                        string? value16,
                        params object[] value19)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value20 = value17.Id + "…1" + value18.SpanStart + "…2" + string.Join("…3", value19);
                        if (!Name24.Add(value20))
                        {
                            return;
                        }

                        FileLinePositionSpan value21 = value18.GetLocation().GetLineSpan();
                        string value23 = value16
                            ?? string.Join("…4", value19.Select(value22 => value22?.ToString() ?? string.Empty));
                        string value25 = string.IsNullOrEmpty(value21.Path)
                            ? value18.SyntaxTree.FilePath is { Length: > 0 } value24 ? value24 : "…5"
                            : value21.Path;
                        ImmutableDictionary<string, string?> value26 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value17.Id)
                            .Add("…7", value23)
                            .Add("…8", value23)
                            .Add("…9", $"{value25}…10{value21.StartLinePosition.Line + 1}…11{value21.StartLinePosition.Character + 1}")
                            .Add("…12", value25)
                            .Add("…13", (value21.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value21.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value17.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value17.Id);
                        Name25.Name26(Diagnostic.Create(
                            value17,
                            value18.GetLocation(),
                            properties: value26,
                            messageArgs: value19));
                    }
                        private unsafe partial class Name1
                        {
                            internal bool Name19 { get; set; }
                            internal bool Name18 { get; set; }
                            internal int Name13 { get; set; }
                            internal Name27.Name28.Name30 Name15 { get; set; }
                        }
                        private enum Name30
                        {
                            Name31 = 0,
                            Name32 = 1,
                            Name33 = 2,
                        }
                        private unsafe partial class Name5
                        {
                            private readonly bool value11;
                            internal Name5(global::Microsoft.CodeAnalysis.ISymbol? value44, Name27.Name28.Name1 value45, int value46, bool value11, global::Microsoft.CodeAnalysis.SyntaxNode value47) { }
                            internal bool Name16 { get; set; }
                            internal Name27.Name28.Name30 Name14 { get; set; }
                        }
                    }
                    private unsafe partial interface Name29
                    {
                        void Name26(global::Microsoft.CodeAnalysis.Diagnostic value48);
                    }
                }
            }

            """";

        private const string Source0731 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0731
            {
                public unsafe partial class Name32 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value23) { }
                    private unsafe partial class Name33 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name25(IInvocationOperation value1)
                    {
                        bool value2 = Name1(value1);
                        Name2? value4 = Name3(Name4(value2
                            ? value1.Arguments.First(value3 => value3.Parameter?.Ordinal == 1).Value : value1.Instance));
                        if (value4 is null || !Name5(value4, value1.Syntax, value1.TargetMethod.Name))
                        {
                            return;
                        }
                        bool value5 = value2 || string.Equals(value1.TargetMethod.Name, "…1", StringComparison.Ordinal);
                        if (value5 && !value4.Name6)
                        {
                            Name7(Name8.Name9, value1.Syntax,
                                value1.TargetMethod.Name + "…2");
                        }
                        foreach (IArgumentOperation value6 in value1.Arguments)
                        {
                            if (value6.Parameter?.RefKind != RefKind.Out || !Name10(value6.Parameter.Type))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }
                            ISymbol? value7 = Name11(value6.Value);
                            if (value7 is not ILocalSymbol)
                            {
                                Name7(Name8.Name12, value1.Syntax,
                                    "…3", Name13(value7));
                                continue;
                            }
                            Name14(value7, value1.Syntax);
                            Name15[value7] = new Name16(value7, value4, value4.Name17,
                                value8: false, value1.Syntax)
                            {
                                Name18 = value4.Name19,
                                Name20 = true,
                                Name21 = value4.Name22,
                                Name23 = value5 && value4.Name6
                            };
                        }
                        if (value5 && value4.Name6)
                        {
                            
                            
                            value4.Name24 |= !value4.Name22;
                            value4.Name22 = true;
                        }
                    }
            // END_CITED
                        private readonly Name32.Name34 Name30 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name32.Name33.Name16> Name15 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name29 = default!;
                        private bool Name28;
                        private bool Name1(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value24) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name11(global::Microsoft.CodeAnalysis.IOperation value25) { return default!; }
                        private void Name14(global::Microsoft.CodeAnalysis.ISymbol value26, global::Microsoft.CodeAnalysis.SyntaxNode value27) { }
                        private bool Name5(Name32.Name33.Name2 value28, global::Microsoft.CodeAnalysis.SyntaxNode value29, string value30) { return default!; }
                        private static string Name13(global::Microsoft.CodeAnalysis.ISymbol? value31) { return default!; }
                        private Name32.Name33.Name2? Name3(global::Microsoft.CodeAnalysis.IOperation? value32) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.IOperation? value33) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                                private void Name7(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name26(value9, value10, value12: null, value11);
                                private void Name26(
                        DiagnosticDescriptor value13,
                        SyntaxNode value14,
                        string? value12,
                        params object[] value15)
                    {
                        if (Name28)
                        {
                            return;
                        }

                        string value16 = value13.Id + "…1" + value14.SpanStart + "…2" + string.Join("…3", value15);
                        if (!Name29.Add(value16))
                        {
                            return;
                        }

                        FileLinePositionSpan value17 = value14.GetLocation().GetLineSpan();
                        string value19 = value12
                            ?? string.Join("…4", value15.Select(value18 => value18?.ToString() ?? string.Empty));
                        string value21 = string.IsNullOrEmpty(value17.Path)
                            ? value14.SyntaxTree.FilePath is { Length: > 0 } value20 ? value20 : "…5"
                            : value17.Path;
                        ImmutableDictionary<string, string?> value22 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value13.Id)
                            .Add("…7", value19)
                            .Add("…8", value19)
                            .Add("…9", $"{value21}…10{value17.StartLinePosition.Line + 1}…11{value17.StartLinePosition.Character + 1}")
                            .Add("…12", value21)
                            .Add("…13", (value17.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value17.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value13.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value13.Id);
                        Name30.Name31(Diagnostic.Create(
                            value13,
                            value14.GetLocation(),
                            properties: value22,
                            messageArgs: value15));
                    }
                        private unsafe partial class Name16
                        {
                            private readonly bool value8;
                            internal Name16(global::Microsoft.CodeAnalysis.ISymbol? value35, Name32.Name33.Name2 value36, int value37, bool value8, global::Microsoft.CodeAnalysis.SyntaxNode value38) { }
                            internal bool Name23 { get; set; }
                            internal bool Name20 { get; set; }
                            internal bool Name21 { get; set; }
                            internal Name32.Name33.Name35 Name18 { get; set; }
                        }
                        private unsafe partial class Name2
                        {
                            internal bool Name6 { get; set; }
                            internal bool Name22 { get; set; }
                            internal bool Name24 { get; set; }
                            internal int Name17 { get; set; }
                            internal Name32.Name33.Name35 Name19 { get; set; }
                        }
                        private enum Name35
                        {
                            Name36 = 0,
                            Name37 = 1,
                            Name38 = 2,
                        }
                    }
                    private unsafe partial interface Name34
                    {
                        void Name31(global::Microsoft.CodeAnalysis.Diagnostic value39);
                    }
                }
                internal static unsafe partial class Name8
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name27(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name9 = Name27(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name27(string value40, string value41, string value42, global::Microsoft.CodeAnalysis.DiagnosticSeverity value43 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value44 = default) { return default!; }
                }
            }

            """";

        private const string Source0732 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0732
            {
                public unsafe partial class Name26 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value28) { }
                    private unsafe partial class Name27 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name15(IInvocationOperation value1, Name1 value2)
                    {
                        SemanticModel value3 = Name2.Name3.GetSemanticModel(value1.Syntax.SyntaxTree);
                        foreach (IArgumentOperation value4 in value1.Arguments)
                        {
                            if (!value4.Value.Syntax.DescendantNodesAndSelf().OfType<AnonymousFunctionExpressionSyntax>().Any())   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            foreach (InvocationExpressionSyntax value5 in value4.Value.Syntax
                                .DescendantNodesAndSelf()
                                .OfType<InvocationExpressionSyntax>())
                            {
                                if (value5.Expression is not MemberAccessExpressionSyntax value6)
                                {
                                    continue;
                                }

                                string value7 = value6.Name.Identifier.ValueText;
                                if (value7 is not ("…1"
                                    or "…2" or "…3" or "…4" or "…5"))
                                {
                                    continue;
                                }

                                ISymbol? value8 = value3.GetSymbolInfo(value6.Expression, Name2.Name4).Symbol;
                                if (!SymbolEqualityComparer.Default.Equals(value8, value2.Name5))
                                {
                                    continue;
                                }

                                if (string.Equals(value7, "…6", StringComparison.Ordinal))
                                {
                                    Name6(Name7.Name8, value5, value2.Name9, value7);
                                }
                                else if (value2.Name10 && !value2.Name11 && value7 is not ("…7" or "…8"))
                                {
                                    Name6(
                                        Name7.Name12,
                                        value5,
                                        value2.Name9,
                                        value7);
                                }
                                else
                                {
                                    Name13(
                                        value2,
                                        value7,
                                        value5,
                                        Name14(value2));
                                }
                            }
                        }
                    }
            // END_CITED
                        private readonly Name26.Name28 Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name24 = default!;
                        private bool Name23;
                        private Name26.Name27.Name18[] Name14(Name26.Name27.Name1 value29, global::Microsoft.CodeAnalysis.SyntaxNode? value30 = default) { return default!; }
                                private void Name13(
                        Name1 value13,
                        string value14,
                        SyntaxNode value15,
                        IEnumerable<Name18> value16)
                    {
                        foreach (Name18 value17 in value16)
                        {
                            Name16(
                                Name7.Name19,
                                value15,
                                value13.Name9 + "…1" + value17.Name20,
                                value13.Name9,
                                value14,
                                value17.Name20,
                                Name21(value17.Name22, value14));
                        }
                    }
                        private static string Name21(Name26.Name27.Name29 value31, string value32) { return default!; }
                                private void Name6(DiagnosticDescriptor value9, SyntaxNode value10, params object[] value11) =>
                        Name16(value9, value10, value12: null, value11);
                                private void Name16(
                        DiagnosticDescriptor value18,
                        SyntaxNode value19,
                        string? value12,
                        params object[] value20)
                    {
                        if (Name23)
                        {
                            return;
                        }

                        string value21 = value18.Id + "…1" + value19.SpanStart + "…2" + string.Join("…3", value20);
                        if (!Name24.Add(value21))
                        {
                            return;
                        }

                        FileLinePositionSpan value22 = value19.GetLocation().GetLineSpan();
                        string value24 = value12
                            ?? string.Join("…4", value20.Select(value23 => value23?.ToString() ?? string.Empty));
                        string value26 = string.IsNullOrEmpty(value22.Path)
                            ? value19.SyntaxTree.FilePath is { Length: > 0 } value25 ? value25 : "…5"
                            : value22.Path;
                        ImmutableDictionary<string, string?> value27 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value18.Id)
                            .Add("…7", value24)
                            .Add("…8", value24)
                            .Add("…9", $"{value26}…10{value22.StartLinePosition.Line + 1}…11{value22.StartLinePosition.Character + 1}")
                            .Add("…12", value26)
                            .Add("…13", (value22.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value22.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value18.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value18.Id);
                        Name2.Name25(Diagnostic.Create(
                            value18,
                            value19.GetLocation(),
                            properties: value27,
                            messageArgs: value20));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                            internal bool Name11 { get; }
                            internal bool Name10 { get; }
                            internal string Name9 { get; }
                        }
                        private unsafe readonly partial struct Name18
                        {
                            internal Name26.Name27.Name29 Name22 { get; }
                            internal string Name20 { get; }
                        }
                        private enum Name29
                        {
                            Name30 = 0,
                            Name31 = 1,
                            Name32 = 2,
                            Name33 = 3,
                        }
                    }
                    private unsafe partial interface Name28
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                        void Name25(global::Microsoft.CodeAnalysis.Diagnostic value33);
                    }
                }
                internal static unsafe partial class Name7
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name12 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name19 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name8 = Name17(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value34, string value35, string value36, global::Microsoft.CodeAnalysis.DiagnosticSeverity value37 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value38 = default) { return default!; }
                }
            }

            """";

        private const string Source0733 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0733
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private unsafe partial class Name1
                        {
            // BEGIN_CITED
                        internal static Name1 Name4(IEnumerable<Name1> value1)
                        {
                            Name1[] value2 = value1.ToArray();
                            Name1 value3 = new();
                            foreach (Name1 value4 in value2)
                            {
                                if (value4.Name2)   // <- MUST-NOT-FIRE here
                                {
                                    value3.Name2 = true;
                                    continue;
                                }

                                if (value3.Name3 is null)
                                {
                                    value3.Name3 = value4.Name3;
                                }
                                else if (value4.Name3 is null || !string.Equals(value4.Name3, value3.Name3, StringComparison.Ordinal))
                                {
                                    value3.Name2 = true;
                                }
                            }

                            if (value2.Any(static value5 => value5.Name3 is null)
                                && value2.Any(static value6 => value6.Name3 is not null))
                            {
                                value3.Name2 = true;
                            }

                            return value3;
                        }
            // END_CITED
                            internal string? Name3 { get; set; }
                            internal bool Name2 { get; set; }
                            public Name1() { }
                        }
                    }
                }
            }

            """";

        private const string Source0734 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0734
            {
                internal static unsafe partial class Name15
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16 = Name18(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18(string value23, string value24, string value25, global::Microsoft.CodeAnalysis.DiagnosticSeverity value26 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value27 = default) { return default!; }
                }
                internal unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name12(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    Name2(
                        value1,
                        value2,
                        value3);
                    if (Name3(value2.TargetMethod))
                    {
                        return;
                    }

                    ImmutableArray<IMethodSymbol> value4 = Name4(
                        value2,
                        value1.CancellationToken);
                    bool value5 = false;
                    bool value6 = false;
                    HashSet<Name5> value7 = [];
                    foreach (IMethodSymbol value8 in value4)
                    {
                        if (!Name6(value8))   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        if (value8.IsAsync && !value5)
                        {
                            value5 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…1",
                                value3,
                                value2.Syntax);
                        }

                        if (Name8(value8, value1.CancellationToken) && !value6)
                        {
                            value6 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…2",
                                value3,
                                value2.Syntax);
                        }

                        ImmutableArray<Name5> value9 = Name9(
                            value8,
                            value1.CancellationToken);
                        foreach (Name5 value10 in value9)
                        {
                            if (!value7.Add(value10))
                            {
                                continue;
                            }

                            Name7(
                                value1,
                                value2.Syntax,
                                value10.Name10 + "…3" + value8.Name + "…4",
                                value3,
                                value10.Name11);
                        }
                    }
                }
            // END_CITED
                    private void Name2(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value28, global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value29, Name19.Name1 value30) { }
                    private bool Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value31) { return default!; }
                    private bool Name3(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value33, global::System.Threading.CancellationToken value34, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value35 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<Name19.Name5> Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value36, global::System.Threading.CancellationToken value37) { return default!; }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value38, global::System.Threading.CancellationToken value39) { return default!; }
                    private static string Name14(global::Microsoft.CodeAnalysis.SyntaxNode value40, scoped out global::Microsoft.CodeAnalysis.Location value41, scoped out string value42, scoped out string value43, scoped out string value44) { value41 = default!; value42 = default!; value43 = default!; value44 = default!; return default!; }
                        private static void Name7(
                    OperationAnalysisContext value11,
                    SyntaxNode value12,
                    string value13,
                    Name1 value14,
                    SyntaxNode value15)
                {
                    if (Name13(value12)
                        || Name13(value15))
                    {
                        return;
                    }

                    string value20 = Name14(
                        value12,
                        out Location value16,
                        out string value17,
                        out string value18,
                        out string value19);
                    string value21 = Name14(
                        value15,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value22 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name15.Name16.Id)
                            .Add("…2", value13)
                            .Add("…3", value21)
                            .Add("…4", value20)
                            .Add("…5", value17)
                            .Add("…6", value18)
                            .Add("…7", value19)
                            .Add(
                                "…8",
                                Name15.Name16.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name15.Name16.Id)
                            .Add("…10", value21);
                    value11.ReportDiagnostic(Diagnostic.Create(
                        Name15.Name16,
                        value16,
                        value22,
                        value13,
                        value20,
                        value14.Name17.Name,
                        value21));
                }
                    private static bool Name13(global::Microsoft.CodeAnalysis.SyntaxNode value45) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name17 { get; }
                    }
                    private unsafe readonly partial struct Name5 : global::System.IEquatable<Name19.Name5>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name11 { get; }
                        public bool Equals(Name19.Name5 value46) { return default!; }
                    }
                }
            }

            """";

        private const string Source0735 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0735
            {
                internal static unsafe partial class Name15
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16 = Name18(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18(string value23, string value24, string value25, global::Microsoft.CodeAnalysis.DiagnosticSeverity value26 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value27 = default) { return default!; }
                }
                internal unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name12(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    Name2(
                        value1,
                        value2,
                        value3);
                    if (Name3(value2.TargetMethod))
                    {
                        return;
                    }

                    ImmutableArray<IMethodSymbol> value4 = Name4(
                        value2,
                        value1.CancellationToken);
                    bool value5 = false;
                    bool value6 = false;
                    HashSet<Name5> value7 = [];
                    foreach (IMethodSymbol value8 in value4)
                    {
                        if (!Name6(value8))
                        {
                            continue;
                        }

                        if (value8.IsAsync && !value5)
                        {
                            value5 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…1",
                                value3,
                                value2.Syntax);
                        }

                        if (Name8(value8, value1.CancellationToken) && !value6)
                        {
                            value6 = true;
                            Name7(
                                value1,
                                value2.Syntax,
                                "…2",
                                value3,
                                value2.Syntax);
                        }

                        ImmutableArray<Name5> value9 = Name9(
                            value8,
                            value1.CancellationToken);
                        foreach (Name5 value10 in value9)
                        {
                            if (!value7.Add(value10))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            Name7(
                                value1,
                                value2.Syntax,
                                value10.Name10 + "…3" + value8.Name + "…4",
                                value3,
                                value10.Name11);
                        }
                    }
                }
            // END_CITED
                    private void Name2(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value28, global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value29, Name19.Name1 value30) { }
                    private bool Name6(global::Microsoft.CodeAnalysis.IMethodSymbol value31) { return default!; }
                    private bool Name3(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value33, global::System.Threading.CancellationToken value34, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value35 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<Name19.Name5> Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value36, global::System.Threading.CancellationToken value37) { return default!; }
                    private static bool Name8(global::Microsoft.CodeAnalysis.IMethodSymbol value38, global::System.Threading.CancellationToken value39) { return default!; }
                    private static string Name14(global::Microsoft.CodeAnalysis.SyntaxNode value40, scoped out global::Microsoft.CodeAnalysis.Location value41, scoped out string value42, scoped out string value43, scoped out string value44) { value41 = default!; value42 = default!; value43 = default!; value44 = default!; return default!; }
                        private static void Name7(
                    OperationAnalysisContext value11,
                    SyntaxNode value12,
                    string value13,
                    Name1 value14,
                    SyntaxNode value15)
                {
                    if (Name13(value12)
                        || Name13(value15))
                    {
                        return;
                    }

                    string value20 = Name14(
                        value12,
                        out Location value16,
                        out string value17,
                        out string value18,
                        out string value19);
                    string value21 = Name14(
                        value15,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value22 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name15.Name16.Id)
                            .Add("…2", value13)
                            .Add("…3", value21)
                            .Add("…4", value20)
                            .Add("…5", value17)
                            .Add("…6", value18)
                            .Add("…7", value19)
                            .Add(
                                "…8",
                                Name15.Name16.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name15.Name16.Id)
                            .Add("…10", value21);
                    value11.ReportDiagnostic(Diagnostic.Create(
                        Name15.Name16,
                        value16,
                        value22,
                        value13,
                        value20,
                        value14.Name17.Name,
                        value21));
                }
                    private static bool Name13(global::Microsoft.CodeAnalysis.SyntaxNode value45) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name17 { get; }
                    }
                    private unsafe readonly partial struct Name5 : global::System.IEquatable<Name19.Name5>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name11 { get; }
                        public bool Equals(Name19.Name5 value46) { return default!; }
                    }
                }
            }

            """";

        private const string Source0736 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0736
            {
                internal static unsafe partial class Name14
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name15 = Name17(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value21, string value22, string value23, global::Microsoft.CodeAnalysis.DiagnosticSeverity value24 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value25 = default) { return default!; }
                }
                internal unsafe partial class Name18
                {
            // BEGIN_CITED
                private void Name11(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    if (!SymbolEqualityComparer.Default.Equals(
                            value2.TargetMethod.ContainingAssembly,
                            Name2))
                    {
                        return;
                    }

                    foreach (IArgumentOperation value4 in value2.Arguments)
                    {
                        if (!Name3(value4.Parameter?.Type))   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        ImmutableArray<IMethodSymbol> value5 = Name4(
                            value4.Value,
                            value1.CancellationToken);
                        foreach (IMethodSymbol value6 in value5)
                        {
                            if (!Name5(value6))
                            {
                                continue;
                            }

                            ImmutableArray<Name6> value7 = Name7(
                                value6,
                                value1.CancellationToken);
                            foreach (Name6 value8 in value7)
                            {
                                Name8(
                                    value1,
                                    value8.Name9,
                                    value8.Name10 + "…1",
                                    value3,
                                    value8.Name9);
                            }
                        }
                    }
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.IAssemblySymbol? Name2 = default!;
                    internal void Name90(global::Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext ctx) { ctx.RegisterOperationAction(Name91, global::Microsoft.CodeAnalysis.OperationKind.ObjectCreation, global::Microsoft.CodeAnalysis.OperationKind.Invocation); }
                    private void Name91(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext ctx) { if (ctx.Operation is global::Microsoft.CodeAnalysis.Operations.IInvocationOperation inv) Name11(ctx, inv, default!); }
                    private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value26) { return default!; }
                    private bool Name5(global::Microsoft.CodeAnalysis.IMethodSymbol value27) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.IOperation? value28, global::System.Threading.CancellationToken value29, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value30 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<Name18.Name6> Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value31, global::System.Threading.CancellationToken value32) { return default!; }
                    private static string Name13(global::Microsoft.CodeAnalysis.SyntaxNode value33, scoped out global::Microsoft.CodeAnalysis.Location value34, scoped out string value35, scoped out string value36, scoped out string value37) { value34 = default!; value35 = default!; value36 = default!; value37 = default!; return default!; }
                        private static void Name8(
                    OperationAnalysisContext value9,
                    SyntaxNode value10,
                    string value11,
                    Name1 value12,
                    SyntaxNode value13)
                {
                    if (Name12(value10)
                        || Name12(value13))
                    {
                        return;
                    }

                    string value18 = Name13(
                        value10,
                        out Location value14,
                        out string value15,
                        out string value16,
                        out string value17);
                    string value19 = Name13(
                        value13,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value20 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name14.Name15.Id)
                            .Add("…2", value11)
                            .Add("…3", value19)
                            .Add("…4", value18)
                            .Add("…5", value15)
                            .Add("…6", value16)
                            .Add("…7", value17)
                            .Add(
                                "…8",
                                Name14.Name15.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name14.Name15.Id)
                            .Add("…10", value19);
                    value9.ReportDiagnostic(Diagnostic.Create(
                        Name14.Name15,
                        value14,
                        value20,
                        value11,
                        value18,
                        value12.Name16.Name,
                        value19));
                }
                    private static bool Name12(global::Microsoft.CodeAnalysis.SyntaxNode value38) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name16 { get; }
                    }
                    private unsafe readonly partial struct Name6 : global::System.IEquatable<Name18.Name6>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; }
                        public bool Equals(Name18.Name6 value39) { return default!; }
                    }
                }
            }

            """";

        private const string Source0737 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0737
            {
                internal static unsafe partial class Name14
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name15 = Name17(
                    "…1",
                    "…2",
                    "…3",
                    DiagnosticSeverity.Warning);
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name17(string value21, string value22, string value23, global::Microsoft.CodeAnalysis.DiagnosticSeverity value24 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value25 = default) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.DiagnosticDescriptor>();
                }
                internal unsafe partial class Name18
                {
            // BEGIN_CITED
                private void Name11(
                    OperationAnalysisContext value1,
                    IInvocationOperation value2,
                    Name1 value3)
                {
                    if (!SymbolEqualityComparer.Default.Equals(
                            value2.TargetMethod.ContainingAssembly,
                            Name2))
                    {
                        return;
                    }

                    foreach (IArgumentOperation value4 in value2.Arguments)
                    {
                        if (!Name3(value4.Parameter?.Type))
                        {
                            continue;
                        }

                        ImmutableArray<IMethodSymbol> value5 = Name4(
                            value4.Value,
                            value1.CancellationToken);
                        foreach (IMethodSymbol value6 in value5)
                        {
                            if (!Name5(value6))   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            ImmutableArray<Name6> value7 = Name7(
                                value6,
                                value1.CancellationToken);
                            foreach (Name6 value8 in value7)
                            {
                                Name8(
                                    value1,
                                    value8.Name9,
                                    value8.Name10 + "…1",
                                    value3,
                                    value8.Name9);
                            }
                        }
                    }
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.IAssemblySymbol? Name2 = default!;
                    private bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value26) => OpaqueStub.Value<bool>();
                    private bool Name5(global::Microsoft.CodeAnalysis.IMethodSymbol value27) => OpaqueStub.Value<bool>();
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name4(global::Microsoft.CodeAnalysis.IOperation? value28, global::System.Threading.CancellationToken value29, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value30 = default) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol>>();
                    private global::System.Collections.Immutable.ImmutableArray<Name18.Name6> Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value31, global::System.Threading.CancellationToken value32) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<Name18.Name6>>();
                    private static string Name13(global::Microsoft.CodeAnalysis.SyntaxNode value33, scoped out global::Microsoft.CodeAnalysis.Location value34, scoped out string value35, scoped out string value36, scoped out string value37) { value34 = default!; value35 = default!; value36 = default!; value37 = default!; return default!; }
                        private static void Name8(
                    OperationAnalysisContext value9,
                    SyntaxNode value10,
                    string value11,
                    Name1 value12,
                    SyntaxNode value13)
                {
                    if (Name12(value10)
                        || Name12(value13))
                    {
                        return;
                    }

                    string value18 = Name13(
                        value10,
                        out Location value14,
                        out string value15,
                        out string value16,
                        out string value17);
                    string value19 = Name13(
                        value13,
                        out _,
                        out _,
                        out _,
                        out _);
                    ImmutableDictionary<string, string?> value20 =
                        ImmutableDictionary<string, string?>.Empty
                            .Add("…1", Name14.Name15.Id)
                            .Add("…2", value11)
                            .Add("…3", value19)
                            .Add("…4", value18)
                            .Add("…5", value15)
                            .Add("…6", value16)
                            .Add("…7", value17)
                            .Add(
                                "…8",
                                Name14.Name15.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…9", Name14.Name15.Id)
                            .Add("…10", value19);
                    value9.ReportDiagnostic(Diagnostic.Create(
                        Name14.Name15,
                        value14,
                        value20,
                        value11,
                        value18,
                        value12.Name16.Name,
                        value19));
                }
                    private static bool Name12(global::Microsoft.CodeAnalysis.SyntaxNode value38) => OpaqueStub.Value<bool>();
                    private unsafe readonly partial struct Name1
                    {
                        internal global::Microsoft.CodeAnalysis.ILocalSymbol Name16 { get; }
                    }
                    private unsafe readonly partial struct Name6 : global::System.IEquatable<Name18.Name6>
                    {
                        internal string Name10 { get; }
                        internal global::Microsoft.CodeAnalysis.SyntaxNode Name9 { get; }
                        public bool Equals(Name18.Name6 value39) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source0738 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0738
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    internal unsafe partial class Name4
                    {
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value7, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value8) { return default!; }
                    }
                }
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                /// <summary>Returns the methods found behind the arguments of the given call.</summary>
                private ImmutableArray<IMethodSymbol> Name8(IInvocationOperation value1, HashSet<ISymbol> value2, CancellationToken value3)
                {
                    if (!Name1(value1.TargetMethod))
                    {
                        return Name2(
                            value1,
                            value3,
                            value2);
                    }

                    ImmutableArray<IMethodSymbol>.Builder value4 =
                        ImmutableArray.CreateBuilder<IMethodSymbol>();
                    foreach (IArgumentOperation value5 in value1.Arguments)
                    {
                        if (!Name3.Name4.Name5(   // <- MUST-NOT-FIRE here
                                value5.Parameter?.Type,
                                Name6))
                        {
                            continue;
                        }

                        value4.AddRange(Name7(
                            value5.Value,
                            value3,
                            value2));
                    }

                    return value4
                        .Distinct<IMethodSymbol>(SymbolEqualityComparer.Default)
                        .ToImmutableArray();
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name6 = default!;
                    private bool Name1(global::Microsoft.CodeAnalysis.IMethodSymbol value9) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10, global::System.Threading.CancellationToken value11, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value12 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name7(global::Microsoft.CodeAnalysis.IOperation? value13, global::System.Threading.CancellationToken value14, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value15 = default)
                    {
                        if (value13 is global::Microsoft.CodeAnalysis.Operations.IDelegateCreationOperation { Target: global::Microsoft.CodeAnalysis.Operations.IMethodReferenceOperation value16 })
                        {
                            return [value16.Method];
                        }

                        if (value13 is global::Microsoft.CodeAnalysis.Operations.ILocalReferenceOperation value17)
                        {
                            value15 ??= new global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>(global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default);
                            if (!value15.Add(value17.Local))
                            {
                                return [];
                            }

                            try
                            {
                                return Name20(value17.Local, value15, value14);
                            }
                            finally
                            {
                                value15.Remove(value17.Local);
                            }
                        }

                        return [];
                    }
                    private static global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name20(global::Microsoft.CodeAnalysis.ILocalSymbol value18, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value19, global::System.Threading.CancellationToken value20) => [];
                }
            }

            """";

        private const string Source0739 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_0739
            {
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                private ImmutableArray<Name1> Name8(
                    IMethodSymbol value1,
                    CancellationToken value2) =>
                    Name2.GetOrAdd(
                        value1,
                        value3 =>
                        {
                            ImmutableArray<Name1>.Builder value4 =
                                ImmutableArray.CreateBuilder<Name1>();
                            foreach (SyntaxReference value5 in value3.DeclaringSyntaxReferences)
                            {
                                value2.ThrowIfCancellationRequested();
                                SyntaxNode value6 = value5.GetSyntax(value2);
                                SemanticModel value7 = Name3.GetSemanticModel(value6.SyntaxTree);
                                IOperation? value8 = Name4(
                                    value7,
                                    value6,
                                    value2);
                                if (value8 is null)
                                {
                                    continue;
                                }

                                foreach (IOperation value9 in value8.DescendantsAndSelf())
                                {
                                    if (!Name5(value9)   // <- MUST-FIRE here
                                        || Name6(value9.Syntax, value6))
                                    {
                                        continue;
                                    }

                                    value4.AddRange(Name7(
                                        value9,
                                        value2));
                                }
                            }

                            return value4.Distinct().ToImmutableArray();
                        });
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.Compilation Name3 = OpaqueStub.Value<global::Microsoft.CodeAnalysis.Compilation>();
                    private readonly global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.ISymbol, global::System.Collections.Immutable.ImmutableArray<Name9.Name1>> Name2 = OpaqueStub.Value<global::System.Collections.Concurrent.ConcurrentDictionary<global::Microsoft.CodeAnalysis.ISymbol, global::System.Collections.Immutable.ImmutableArray<Name9.Name1>>>();
                    private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.SemanticModel value10, global::Microsoft.CodeAnalysis.SyntaxNode value11, global::System.Threading.CancellationToken value12) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation?>();
                    private static bool Name5(global::Microsoft.CodeAnalysis.IOperation value13) => OpaqueStub.Value<bool>();
                    private global::System.Collections.Immutable.ImmutableArray<Name9.Name1> Name7(global::Microsoft.CodeAnalysis.IOperation value14, global::System.Threading.CancellationToken value15) => OpaqueStub.Value<global::System.Collections.Immutable.ImmutableArray<Name9.Name1>>();
                    private static bool Name6(global::Microsoft.CodeAnalysis.SyntaxNode value16, global::Microsoft.CodeAnalysis.SyntaxNode? value17) => OpaqueStub.Value<bool>();
                    private unsafe readonly partial struct Name1 : global::System.IEquatable<Name9.Name1>
                    {
                        public bool Equals(Name9.Name1 value18) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        // Why (Overwatch ruling for 0.1.3): CC-0738 without the summary; a filter in an undocumented method keeps its Warning.
        private const string Source1580 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.CSharp;
            using Microsoft.CodeAnalysis.CSharp.Syntax;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.FlowAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            using Microsoft.CodeAnalysis.Text;
            namespace CanonicalCase_1580
            {
                public unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    internal unsafe partial class Name4
                    {
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value7, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value8) { return default!; }
                    }
                }
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                private ImmutableArray<IMethodSymbol> Name8(IInvocationOperation value1, HashSet<ISymbol> value2, CancellationToken value3)
                {
                    if (!Name1(value1.TargetMethod))
                    {
                        return Name2(
                            value1,
                            value3,
                            value2);
                    }

                    ImmutableArray<IMethodSymbol>.Builder value4 =
                        ImmutableArray.CreateBuilder<IMethodSymbol>();
                    foreach (IArgumentOperation value5 in value1.Arguments)
                    {
                        if (!Name3.Name4.Name5(   // <- MUST-FIRE here
                                value5.Parameter?.Type,
                                Name6))
                        {
                            continue;
                        }

                        value4.AddRange(Name7(
                            value5.Value,
                            value3,
                            value2));
                    }

                    return value4
                        .Distinct<IMethodSymbol>(SymbolEqualityComparer.Default)
                        .ToImmutableArray();
                }
            // END_CITED
                    private readonly global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name6 = default!;
                    private bool Name1(global::Microsoft.CodeAnalysis.IMethodSymbol value9) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name2(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value10, global::System.Threading.CancellationToken value11, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value12 = default) { return default!; }
                    private global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name7(global::Microsoft.CodeAnalysis.IOperation? value13, global::System.Threading.CancellationToken value14, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>? value15 = default)
                    {
                        if (value13 is global::Microsoft.CodeAnalysis.Operations.IDelegateCreationOperation { Target: global::Microsoft.CodeAnalysis.Operations.IMethodReferenceOperation value16 })
                        {
                            return [value16.Method];
                        }

                        if (value13 is global::Microsoft.CodeAnalysis.Operations.ILocalReferenceOperation value17)
                        {
                            value15 ??= new global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol>(global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default);
                            if (!value15.Add(value17.Local))
                            {
                                return [];
                            }

                            try
                            {
                                return Name20(value17.Local, value15, value14);
                            }
                            finally
                            {
                                value15.Remove(value17.Local);
                            }
                        }

                        return [];
                    }
                    private static global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.IMethodSymbol> Name20(global::Microsoft.CodeAnalysis.ILocalSymbol value18, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value19, global::System.Threading.CancellationToken value20) => [];
                }
            }

            """";

        [Fact(DisplayName = "CC-0690")]
        public Task CC0690Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0690",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0690);

        [Fact(DisplayName = "CC-0691")]
        public Task CC0691Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0691",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0691);

        [Fact(DisplayName = "CC-0692")]
        public Task CC0692Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0692",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0692);

        [Fact(DisplayName = "CC-0693")]
        public Task CC0693Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0693",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0693);

        [Fact(DisplayName = "CC-0694")]
        public Task CC0694Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0694",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0694);

        [Fact(DisplayName = "CC-0695")]
        public Task CC0695Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0695",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0695);

        [Fact(DisplayName = "CC-0696")]
        public Task CC0696Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0696",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0696);

        [Fact(DisplayName = "CC-0697")]
        public Task CC0697Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0697",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0697);

        [Fact(DisplayName = "CC-0698")]
        public Task CC0698Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0698",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0698);

        [Fact(DisplayName = "CC-0699")]
        public Task CC0699Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0699",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0699);

        [Fact(DisplayName = "CC-0700")]
        public Task CC0700Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0700",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0700);

        [Fact(DisplayName = "CC-0701")]
        public Task CC0701Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0701",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0701);

        [Fact(DisplayName = "CC-0702")]
        public Task CC0702Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0702",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0702);

        [Fact(DisplayName = "CC-0703")]
        public Task CC0703Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0703",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0703);

        [Fact(DisplayName = "CC-0704")]
        public Task CC0704Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0704",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0704);

        [Fact(DisplayName = "CC-0705")]
        public Task CC0705Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0705",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0705);

        [Fact(DisplayName = "CC-0706")]
        public Task CC0706Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0706",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0706);

        [Fact(DisplayName = "CC-0707")]
        public Task CC0707Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0707",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0707);

        [Fact(DisplayName = "CC-0708")]
        public Task CC0708Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0708",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0708);

        [Fact(DisplayName = "CC-0709")]
        public Task CC0709Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0709",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0709);

        [Fact(DisplayName = "CC-0710")]
        public Task CC0710Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0710",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0710);

        [Fact(DisplayName = "CC-0711")]
        public Task CC0711Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0711",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0711);

        [Fact(DisplayName = "CC-0712")]
        public Task CC0712Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0712",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0712);

        [Fact(DisplayName = "CC-0713")]
        public Task CC0713Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0713",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0713);

        [Fact(DisplayName = "CC-0714")]
        public Task CC0714Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0714",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0714);

        [Fact(DisplayName = "CC-0715")]
        public Task CC0715Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0715",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0715);

        [Fact(DisplayName = "CC-0716")]
        public Task CC0716Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0716",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0716);

        [Fact(DisplayName = "CC-0717")]
        public Task CC0717Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0717",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0717);

        [Fact(DisplayName = "CC-0718")]
        public Task CC0718Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0718",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0718);

        [Fact(DisplayName = "CC-0719")]
        public Task CC0719Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0719",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0719);

        [Fact(DisplayName = "CC-0720")]
        public Task CC0720Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0720",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0720);

        [Fact(DisplayName = "CC-0721")]
        public Task CC0721Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0721",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0721,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0722")]
        public Task CC0722Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0722",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0722,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0723")]
        public Task CC0723Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0723",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0723,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0724")]
        public Task CC0724Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0724",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0724,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0725")]
        public Task CC0725Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0725",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0725,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0726")]
        public Task CC0726Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0726",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0726,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0727")]
        public Task CC0727Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0727",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0727,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0728")]
        public Task CC0728Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0728",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0728,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0729")]
        public Task CC0729Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0729",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0729,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0730")]
        public Task CC0730Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0730",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0730,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0731")]
        public Task CC0731Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0731",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0731,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0732")]
        public Task CC0732Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0732",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0732,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0733")]
        public Task CC0733Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0733",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0733,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0734")]
        public Task CC0734Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0734",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0734,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0735")]
        public Task CC0735Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0735",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0735,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0736")]
        public Task CC0736Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0736",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0736,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0737")]
        public Task CC0737Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0737",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0737,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0738")]
        public Task CC0738Async() =>
            // 22 Dec 2026 (Overwatch ruling): (1) Class 1: whether an external assembly's method has another delegate parameter is outside the analysed source (14 Dec 21:52:51Z); (2) Class 3: the bypassed AddRange(Name7(...)) only projects the element into the returned builder (20 Dec 18:57Z-18:59Z), and Name7 restores its recursion-guard set in finally. Flipped to MustNotFire / NoClass3.
            CanonicalCaseHarness.VerifyAsync(
                "CC-0738",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0738,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0739")]
        public Task CC0739Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0739",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightDropWarning,
                Source0739,
                roslynReferences: true);

        // Why (0.1.3 undocumented output-only filter rule): undocumented output-only continue filters emit UGG3105 Warning (matching OutputOnlySkipTests and CC-1578..1579).
        [Fact(DisplayName = "CC-1580")]
        public Task CC1580Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1580",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1580,
                roslynReferences: true);
    }
}
