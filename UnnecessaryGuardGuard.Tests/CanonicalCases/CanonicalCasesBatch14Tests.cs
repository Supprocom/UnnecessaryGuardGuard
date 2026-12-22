using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch14Tests
    {
        private const string Source0590 =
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
            namespace CanonicalCase_0590
            {
                internal static unsafe partial class Name1
                {
                    public static float Name2 { get; }
                    public static float Name8(float value5, int value6) { return default!; }
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                private static float Name9(float value1)
                {
                    
                    if (value1 > 88.72283905206835f)
                        return Name1.Name2;
                    if (value1 < -103.97208065307015f)   // <- MUST-FIRE here
                        return 0f;

                    var value3 = Name3(value1, out var value2);
                    
                    
                    var value4 = Name4.Name5(value3);
                    if ((uint)((int)((value4 >> Name4.Name6) & 0xffu) + value2 - 1) < 254u)
                        return Name4.Name7(value4 + ((uint)value2 << Name4.Name6));
                    return Name1.Name8(value3, value2);
                }
            // END_CITED
                    private static float Name3(float value7, scoped out int value8) { value8 = default!; return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public const int Name6 = 23;
                    public static uint Name5(float value9) { return default!; }
                    public static float Name7(uint value10) { return default!; }
                }
            }

            """";

        private const string Source0591 =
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
            namespace CanonicalCase_0591
            {
                internal static unsafe partial class Name1
                {
                    public const uint Name5 = 2147483648U;
                    public const int Name3 = 23;
                    public const int Name4 = 127;
                    public const uint Name7 = 8388607U;
                    public const uint Name8 = 8388608U;
                    public const uint Name6 = 2147483647U;
                    public static uint Name2(float value9) => (uint)System.BitConverter.SingleToInt32Bits(value9);
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                
                private static int Name9(float value1)
                {
                    var value2 = Name1.Name2(value1);
                    var value3 = (int)((value2 >> Name1.Name3) & 0xffu) - Name1.Name4;
                    var value4 = (value2 & Name1.Name5) != 0u;
                    if (value3 < 0)
                        return value4 && (value2 & Name1.Name6) != 0u ? -1 : 0;
                    if (value3 >= 23)   // <- MUST-FIRE here
                        return 0;
                    var value5 = (value2 & Name1.Name7) | Name1.Name8;
                    var value6 = 23 - value3;
                    var value7 = (int)(value5 >> value6);
                    var value8 = (value5 & ((1u << value6) - 1u)) != 0u;
                    return value4 ? -value7 - (value8 ? 1 : 0) : value7;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0592 =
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
            namespace CanonicalCase_0592
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static float Name1(float value1, long value2)
                {
                    if (value2 == 0)   // <- MUST-FIRE here
                        return 1f;
                    var value3 = value2 < 0;
                    var value4 = value3 ? unchecked((ulong)(-(value2 + 1)) + 1ul) : (ulong)value2;
                    var value5 = value1;
                    var value6 = 1f;
                    while (value4 != 0ul)
                    {
                        if ((value4 & 1ul) != 0ul)
                            value6 *= value5;
                        value4 >>= 1;
                        if (value4 != 0ul)
                            value5 *= value5;
                    }
                    return value3 ? 1f / value6 : value6;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0593 =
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
            namespace CanonicalCase_0593
            {
                public static unsafe partial class Name13
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name12(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    float value7,
                    Span<float> value8,
                    Span<bool> value9,
                    bool value10)
                {
                    var value11 = value9.Length;
                    if (value11 == 0)
                        return;
                    if (value11 > Name1 || !Name2(value3))
                    {
                        for (var value12 = 0; value12 < value11; value12++)
                        {
                            value9[value12] = Name3(value1, value2, value3, value12, value4, value5, value6, out var value13);
                            if (value10)
                                value8[value12] = value9[value12] ? value13 : value7;
                        }

                        return;
                    }

                    var value14 = ArrayPool<int>.Shared.Rent(value11);
                    try
                    {
                        Name4(value1, value2, value3, value14);
                        var value15 = 0;
                        var value16 = value5 < value11 + 1L ? value5 : value11 + 1;
                        if (Name5.Name6 && value11 >= Name5.Name7)
                        {
                            
                            var value17 = value4 < 0 ? -(long)value4 : 0L;
                            var value18 = value11 - (value4 > 0 ? (long)value4 : 0L) - Name5.Name7;   // <- MUST-FIRE here
                            value15 = (int)Name8.Name9(value17, (long)value11);
                            Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, 0, value15);
                            if (value15 <= value18)
                                value15 = Name11(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value18);
                        }

                        Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value11);
                    }
                    finally
                    {
                        ArrayPool<int>.Shared.Return(value14);
                    }
                }
            // END_CITED
                    internal static bool Name3(global::System.ReadOnlySpan<float> value19, global::System.ReadOnlySpan<bool> value20, global::System.ReadOnlySpan<float> value21, int value22, int value23, int value24, float value25, scoped out float value26) { value26 = default!; return default!; }
                    private const int Name1 = 268435456;
                    private static bool Name2(global::System.ReadOnlySpan<float> value27) { return default!; }
                    private static void Name4(global::System.ReadOnlySpan<float> value28, global::System.ReadOnlySpan<bool> value29, global::System.ReadOnlySpan<float> value30, int[] value31) { }
                    private static void Name10(global::System.ReadOnlySpan<float> value32, int[] value33, int value34, int value35, float value36, float value37, global::System.Span<float> value38, global::System.Span<bool> value39, bool value40, int value41, int value42) { }
                    private static int Name11(global::System.ReadOnlySpan<float> value43, int[] value44, int value45, int value46, float value47, float value48, global::System.Span<float> value49, global::System.Span<bool> value50, bool value51, int value52, long value53) { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    internal const int Name7 = 4;
                    internal static bool Name6 { get; }
                }
                internal static unsafe partial class Name8
                {
                    public static float Name9(float value54, float value55) { return default!; }
                }
            }

            """";

        private const string Source0594 =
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
            namespace CanonicalCase_0594
            {
                internal static unsafe partial class Name4
                {
                    public static float Name5(float value25, float value26) { return default!; }
                    public static float Name6(float value27, float value28) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name7(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = value7.Length;
                    if (Name1(value1))
                    {
                        for (var value10 = 0; value10 < value9; value10++)
                        {
                            value8[value10] = Name2(value1, value2, value3, value10, value4, value5, out var value11);
                            value7[value10] = value8[value10] ? value11 : value6;
                        }

                        return;
                    }

                    Name3(value1, value2, value3, value4, value5, false, value8);
                    var value12 = (long)value5 - value4 + 1;
                    if (value12 > value9)
                    {
                        value7.Fill(value6);
                        return;
                    }

                    var value13 = (int)value12;
                    if (value13 == 1)
                    {
                        
                        var value14 = (int)Name4.Name5(value4 < 0 ? -(long)value4 : 0L, value9);
                        var value15 = (int)Name4.Name6(value14, value9 - (value4 > 0 ? (long)value4 : 0L));   // <- MUST-FIRE here
                        value7[..value14].Fill(value6);
                        for (var value16 = value14; value16 < value15; value16++)
                            value7[value16] = value8[value16] ? value1[value16 + value4] : value6;
                        value7[value15..].Fill(value6);
                        return;
                    }

                    var value17 = ArrayPool<float>.Shared.Rent(value9);
                    var value18 = ArrayPool<float>.Shared.Rent(value9);
                    try
                    {
                        for (var value19 = 0; value19 < value9; value19 += value13)
                        {
                            var value20 = (value19 + value13 < value9 ? value19 + value13 : value9) - 1;
                            value17[value19] = value1[value19];
                            for (var value21 = value19 + 1; value21 <= value20; value21++)
                                value17[value21] = Name4.Name6(value17[value21 - 1], value1[value21]);
                            value18[value20] = value1[value20];
                            for (var value22 = value20 - 1; value22 >= value19; value22--)
                                value18[value22] = Name4.Name6(value18[value22 + 1], value1[value22]);
                        }

                        for (var value23 = 0; value23 < value9; value23++)
                        {
                            if (value8[value23])
                            {
                                var value24 = value23 + value4;
                                value7[value23] = Name4.Name6(value18[value24], value17[value23 + value5]);
                            }
                            else
                            {
                                value7[value23] = value6;
                            }
                        }
                    }
                    finally
                    {
                        ArrayPool<float>.Shared.Return(value17);
                        ArrayPool<float>.Shared.Return(value18);
                    }
                }
            // END_CITED
                    internal static bool Name2(global::System.ReadOnlySpan<float> value29, global::System.ReadOnlySpan<bool> value30, global::System.ReadOnlySpan<float> value31, int value32, int value33, int value34, scoped out float value35) { value35 = default!; return default!; }
                    private static bool Name1(global::System.ReadOnlySpan<float> value36) { return default!; }
                    internal static void Name3(global::System.ReadOnlySpan<float> value37, global::System.ReadOnlySpan<bool> value38, global::System.ReadOnlySpan<float> value39, int value40, int value41, bool value42, global::System.Span<bool> value43) { }
                }
            }

            """";

        private const string Source0595 =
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
            namespace CanonicalCase_0595
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name2 = 4;
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static int Name4(ReadOnlySpan<float> value1, int value2, int value3, float value4, Span<float> value5, Span<bool> value6, int value7)
                {
                    
                    var value8 = value5.Length - (long)Name1.Name2 - (value3 > 0 ? value3 : 0L);   // <- MUST-FIRE here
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

                        Name3(ref value14, ref value13, value7, value16, value10, value11);
                        Name3(ref value14, ref value13, value7 + 4, value17, value10, value11);
                        Name3(ref value14, ref value13, value7 + 8, value18, value10, value11);
                        Name3(ref value14, ref value13, value7 + 12, value19, value10, value11);
                        Name3(ref value14, ref value13, value7 + 16, value20, value10, value11);
                        Name3(ref value14, ref value13, value7 + 20, value21, value10, value11);
                        Name3(ref value14, ref value13, value7 + 24, value22, value10, value11);
                        Name3(ref value14, ref value13, value7 + 28, value23, value10, value11);
                    }

                    for (; value7 <= value8; value7 += Name1.Name2)
                    {
                        var value25 = (nuint)(value7 + (long)value2);
                        var value26 = Vector128<float>.Zero;
                        for (var value27 = 0; value27 < value9; value27++)
                            value26 += Vector128.LoadUnsafe(ref value12, value25 + (nuint)value27);
                        Name3(ref value14, ref value13, value7, value26, value10, value11);
                    }

                    return value7;
                }
            // END_CITED
                    private static void Name3(ref byte value28, ref float value29, int value30, global::System.Runtime.Intrinsics.Vector128<float> value31, global::System.Runtime.Intrinsics.Vector128<float> value32, global::System.Runtime.Intrinsics.Vector128<float> value33) { }
                }
            }

            """";

        private const string Source0596 =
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
            namespace CanonicalCase_0596
            {
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name11(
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
                    var value9 = value6 && !Name1(value1);
                    var value10 = System.Buffers.ArrayPool<int>.Shared.Rent(value8);
                    try
                    {
                        Name2(value2, value10);
                        var value11 = value4 < 0 ? -(long)value4 : 0L;
                        var value12 = value5 > 0 ? (long)value5 : 0L;   // <- MUST-FIRE here
                        var value13 = 0;
                        if (Name3.Name4 && value8 >= Name3.Name5)
                        {
                            
                            var value14 = Name6.Name7(value11, (long)value8);
                            var value15 = value8 - value12 - Name3.Name5;
                            value13 = (int)value14;
                            Name8(value3, value10, value4, value5, 0, value13, value7);
                            if (value13 <= value15)
                                value13 = Name9(value3, value10, value4, value5, value13, value15, value7);
                        }

                        Name8(value3, value10, value4, value5, value13, value8, value7);
                    }
                    finally
                    {
                        System.Buffers.ArrayPool<int>.Shared.Return(value10);
                    }

                    if (value9)
                        Name10(value1, value2, value3, value4, value5, value7);
                }
            // END_CITED
                    private static void Name10(global::System.ReadOnlySpan<float> value16, global::System.ReadOnlySpan<bool> value17, global::System.ReadOnlySpan<float> value18, int value19, int value20, global::System.Span<bool> value21) { }
                    private static bool Name1(global::System.ReadOnlySpan<float> value22) { return default!; }
                    private static void Name2(global::System.ReadOnlySpan<bool> value23, int[] value24) { }
                    private static void Name8(global::System.ReadOnlySpan<float> value25, int[] value26, int value27, int value28, int value29, int value30, global::System.Span<bool> value31) { }
                    private static int Name9(global::System.ReadOnlySpan<float> value32, int[] value33, int value34, int value35, int value36, long value37, global::System.Span<bool> value38) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    internal const int Name5 = 4;
                    internal static bool Name4 { get; }
                }
                internal static unsafe partial class Name6
                {
                    public static float Name7(float value39, float value40) { return default!; }
                }
            }

            """";

        private const string Source0597 =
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
            namespace CanonicalCase_0597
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
                    var value11 = value8 - (long)Name1.Name2 - (value5 > 0 ? value5 : 0L);   // <- MUST-FIRE here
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
                        if (!value6[value16])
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

        private const string Source0598 =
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
            namespace CanonicalCase_0598
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
                    var value10 = value4 > 0 ? (long)value4 : 0L;   // <- MUST-FIRE here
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

        private const string Source0599 =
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
            namespace CanonicalCase_0599
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name2 = 4;
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static int Name3(ReadOnlySpan<float> value1, int[] value2, int value3, int value4, int value5, long value6, Span<bool> value7)
                {
                    var value8 = Vector128.Create(value3 < 0 ? -(float)value3 : 0f);
                    var value9 = value4 > 0 ? value4 : 0;   // <- MUST-FIRE here
                    var value10 = Vector128.Create((float)value9);
                    var value11 = Vector128.Create(0, 1, 2, 3);
                    for (; value5 <= value6; value5 += Name1.Name2)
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

        private const string Source0600 =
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
            namespace CanonicalCase_0600
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static bool Name1(ReadOnlySpan<float> value1, int value2, int value3, int value4)
                {
                    long value5 = value3 < 0 ? -(long)value3 : 0L;
                    long value6 = value4 > 0 ? value4 : 0L;   // <- MUST-FIRE here
                    if (value2 + (long)value3 < 0 || value1[value2] < value5)
                        return false;
                    var value7 = value2 + value6;
                    return value7 < value1.Length && value1[(int)value7] >= value6;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0601 =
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
            namespace CanonicalCase_0601
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                public static int Name2(ulong value1)
                {
                    long value2 = Name1(value1);
                    return value2 > int.MaxValue ? int.MaxValue : (value2 < int.MinValue ? int.MinValue : (int)value2);   // <- MUST-FIRE here
                }
            // END_CITED
                    public static long Name1(ulong value3) { return (long)value3; }
                }
            }

            """";

        private const string Source0602 =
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
            namespace CanonicalCase_0602
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                

                
                public static ulong Name6(ulong value1, int value2)
                {
                    if (Name1(value1)) return Name2;
                    int value3 = (int)((value1 >> 52) & 0x7FFUL);
                    ulong value4 = value1 & 0xFFFFFFFFFFFFFUL;
                    if (value3 == 0x7FF || (value3 == 0 && value4 == 0UL)) return value1;
                    if (value3 == 0) { int value5 = Name3(value4) - 11; value4 <<= value5; value3 = 1 - value5; } else value4 |= 0x10000000000000UL;
                    int value6 = value2 > 4200 ? 4200 : (value2 < -4200 ? -4200 : value2);   // <- MUST-FIRE here
                    return Name4(value1 & Name5, value3 + value6, value4 << 10);
                }
            // END_CITED
                    public const ulong Name2 = 9221120237041090560UL;
                    public const ulong Name5 = 9223372036854775808UL;
                    public static int Name3(ulong value7) { return default!; }
                    public static bool Name1(ulong value8) { return default!; }
                    public static ulong Name4(ulong value9, int value10, ulong value11) { return default!; }
                }
            }

            """";

        private const string Source0603 =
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
            namespace CanonicalCase_0603
            {
                internal unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                private static float Name4(long[] value1, int value2, int value3, bool value4)
                {
                    var value5 = value3;
                    while (value5 >= value2 && value1[value5] == 0L)
                        value5--;
                    if (value5 < value2)
                        return 0f;
                    var value6 = 31;
                    while (((value1[value5] >> value6) & 1L) == 0L)
                        value6--;
                    var value7 = Name1 + 32 * value5 + value6;
                    var value8 = value7 - 23 < -149 ? -149 : value7 - 23;   // <- MUST-FIRE here
                    var value9 = value7 - value8 + 1;
                    var value10 = value9 > 0 ? Name2(value1, value8, value9) : 0L;
                    var value11 = Name2(value1, value8 - 1, 1) != 0L;
                    var value12 = value4 || Name3(value1, value2, value8 - 1);
                    if (value11 && (value12 || (value10 & 1L) != 0L))
                        value10++;
                    if (value10 == 1L << 24)
                    {
                        value10 = 1L << 23;
                        value8++;
                    }
                    if (value10 >= 1L << 23)
                    {
                        var value13 = value8 + 150;
                        if (value13 >= 255)
                            return float.PositiveInfinity;
                        return BitConverter.Int32BitsToSingle((value13 << 23) | (int)(value10 - (1L << 23)));
                    }
                    return BitConverter.Int32BitsToSingle((int)value10);
                }
            // END_CITED
                    internal const int Name1 = -352;
                    private static long Name2(long[] value14, int value15, int value16) { return default!; }
                    private static bool Name3(long[] value17, int value18, int value19) { return default!; }
                }
            }

            """";

        private const string Source0604 =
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
            namespace CanonicalCase_0604
            {
                public unsafe readonly partial struct Name2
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

        private const string Source0605 =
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
            namespace CanonicalCase_0605
            {
                public unsafe readonly partial struct Name1
                {
                    public static Name1 Name6(float value4, Name12 value5 = default) { return default!; }
                    public static Name1 Name2(global::System.Collections.Generic.IEnumerable<float> value6, Name12 value7 = default) { return default!; }
                    public static Name1 Name4(global::System.Collections.Generic.IEnumerable<bool> value8) { return default!; }
                }
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                
                
                private static Name1[] Name10(int value1, bool value2)
                {
                    var value3 = new List<Name1>(7)
                    {
                        Name1.Name2(value1 == Name3 ? [-2f, 2f, 1f, 3f] : [1f, 2f, 3f, 4f]),
                        Name1.Name4([true, false, true, true])
                    };
                    switch (value1)   // <- MUST-NOT-FIRE here
                    {
                        case Name5:
                            value3.Add(Name1.Name6(0.5f));
                            break;
                        case Name7:
                            value3.Add(Name1.Name6(1f));
                            break;
                        case Name8:
                            value3.Add(Name1.Name6(1.5f));
                            value3.Add(Name1.Name6(3.5f));
                            break;
                    }

                    value3.Add(Name1.Name6(2f));
                    value3.Add(Name1.Name6(1f));
                    if (!value2)
                        value3.Add(Name1.Name6(value1 == Name8 ? 0f : Name9));
                    return [.. value3];
                }
            // END_CITED
                    internal const int Name5 = 0;
                    internal const int Name7 = 2;
                    internal const int Name8 = 3;
                    internal const int Name3 = 4;
                    private const float Name9 = -1f;
                }
                public unsafe readonly partial record struct Name12
                {
                }
            }

            """";

        private const string Source0606 =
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
            namespace CanonicalCase_0606
            {
                internal enum Name10
                {
                    Name30 = 0,
                    Name32 = 1,
                    Name33 = 2,
                    Name36 = 3,
                    Name38 = 4,
                    Name40 = 5,
                    Name42 = 6,
                    Name43 = 7,
                    Name45 = 8,
                    Name47 = 9,
                    Name48 = 10,
                    Name50 = 11,
                    Name52 = 12,
                    Name54 = 13,
                    Name60 = 14,
                    Name61 = 15,
                    Name62 = 16,
                    Name11 = 17,
                    Name56 = 18,
                    Name57 = 19,
                    Name58 = 20,
                    Name59 = 21,
                    Name65 = 22,
                    Name25 = 23,
                    Name26 = 24,
                    Name27 = 25,
                    Name66 = 26,
                    Name67 = 27,
                }
                internal static unsafe partial class Name14
                {
                        public static float Name16(Name10 value14, float value15, float value16) => value14 switch
                {
                    
                    Name10.Name30 => Name17.Name31(value15),
                    Name10.Name32 => value15 + value16,
                    Name10.Name33 => Name34.Name35(value15, value16),
                    Name10.Name36 => Name34.Name37(value15, value16),
                    Name10.Name38 => Name34.Name39(value15, value16),
                    Name10.Name40 => Name34.Name41(value15, value16),
                    Name10.Name42 => value15 * value16,
                    Name10.Name43 => Name17.Name44(value15),
                    Name10.Name45 => Name17.Name46(value15, 0f),
                    Name10.Name47 => value15 * value15,
                    Name10.Name48 => Name17.Name49(value15),
                    Name10.Name50 => Name34.Name51(value15),
                    Name10.Name52 => Name34.Name53(value15),
                    Name10.Name54 => Name34.Name55(value15, value16),
                    _ => throw new InvalidOperationException($"…1{value14}…2")
                };
                        public static bool Name21(Name10 value20, float value21, float value22) => value20 switch
                {
                    Name10.Name60 => value21 == value22,
                    Name10.Name61 => value21 < value22,
                    Name10.Name62 => value21 > value22,
                    _ => throw new InvalidOperationException($"…1{value20}…2")
                };
                        public static bool Name20(Name10 value17, bool value18, bool value19) => value17 switch
                {
                    Name10.Name56 => value18 && value19,
                    Name10.Name57 => value18 || value19,
                    Name10.Name58 => value18 ^ value19,
                    Name10.Name59 => !value18,
                    _ => throw new InvalidOperationException($"…1{value17}…2")
                };
                        public static float Name15(Name10 value12, Name2 value13) => value12 switch
                {
                    Name10.Name25 => value13.Name22,
                    Name10.Name26 => value13.Name23,
                    Name10.Name27 => Name28.Name29(value13),
                    _ => throw new InvalidOperationException($"…1{value12}…2")
                };
                }
                internal static unsafe partial class Name17
                {
                    public static float Name31(float value23) { return default!; }
                    public static int Name44(float value24) { return default!; }
                    public static float Name46(float value25, float value26) { return default!; }
                    public static float Name49(float value27) { return default!; }
                    public static bool Name18(float value28) { return default!; }
                }
                public unsafe readonly partial struct Name2 : global::System.IEquatable<Name2>
                {
                    public Name2(float value29, float value30) { }
                    public float Name22 { get; }
                    public float Name23 { get; }
                    public bool Equals(Name2 value31) { return default!; }
                }
                public static unsafe partial class Name28
                {
                    public static float Name29(Name2 value32) { return default!; }
                }
                public static unsafe partial class Name34
                {
                    public static float Name35(float value33, float value34) { return default!; }
                    public static float Name41(float value35, float value36) { return default!; }
                    public static float Name51(float value37) { return default!; }
                    public static float Name39(float value38, float value39) { return default!; }
                    public static float Name53(float value40) { return default!; }
                    public static float Name55(float value41, float value42) { return default!; }
                    public static float Name37(float value43, float value44) { return default!; }
                }
                public unsafe partial class Name63
                {
            // BEGIN_CITED
                
                private static bool Name24(Name1 value1, float[] value2, bool[] value3, Name2[] value4, bool[] value5)
                {
                    var value6 = value1.Name3;
                    var value7 = value1.Name4;
                    var value8 = value1.Name5.Name6;
                    var value9 = true;
                    switch (value1.Name5.Name7)   // <- MUST-FIRE here
                    {
                        case Name8.Name9:
                            if (value8 == Name10.Name11)
                                value2[value7] = value3[value6[0]] ? value2[value6[1]] : value2[value6[2]];
                            else if (value1.Name5.Name12[0] == Name8.Name13)
                                value2[value7] = Name14.Name15(value8, value4[value6[0]]);
                            else
                                value2[value7] = Name14.Name16(
                                    value8,
                                    value2[value6[0]],
                                    value6.Length > 1 ? value2[value6[1]] : 0f);
                            value9 = Name17.Name18(value2[value7]);
                            break;
                        case Name8.Name19:
                            value3[value7] = value1.Name5.Name12[0] == Name8.Name19
                                ? Name14.Name20(
                                    value8,
                                    value3[value6[0]],
                                    value6.Length > 1 && value3[value6[1]])
                                : Name14.Name21(value8, value2[value6[0]], value2[value6[1]]);
                            break;
                        case Name8.Name13:
                            value4[value7] = new Name2(value2[value6[0]], value2[value6[1]]);
                            value9 = Name17.Name18(value4[value7].Name22) && Name17.Name18(value4[value7].Name23);
                            break;
                    }

                    var value10 = true;
                    foreach (var value11 in value6)
                        value10 &= value5[value11];
                    value5[value7] = value10;
                    return value9;
                }
            // END_CITED
                    internal unsafe partial class Name1
                    {
                        public int Name4 { get; }
                        public Name64 Name5 { get; }
                        public int[] Name3 { get; }
                    }
                }
                internal unsafe partial class Name64
                {
                    public Name10 Name6 { get; }
                    public Name8 Name7 { get; }
                    public Name8[] Name12 { get; }
                }
                internal enum Name8
                {
                    Name9 = 0,
                    Name68 = 1,
                    Name19 = 2,
                    Name13 = 3,
                }
            }

            """";

        private const string Source0607 =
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
            namespace CanonicalCase_0607
            {
                public unsafe partial class Name21
                {
            // BEGIN_CITED
                private static string Name20(Name1[] value1, IReadOnlyList<Name2> value2)
                {
                    var value3 = new StringBuilder();
                    value3.Append("…1");
                    for (var value4 = 0; value4 < value1.Length; value4++)
                    {
                        var value5 = value1[value4];
                        value3.Append(value4).Append('|').Append((int)value5.Name3).Append('|');
                        Name4(value3, value5.Name5);
                        switch (value5.Name3)   // <- MUST-FIRE here
                        {
                            case Name6.Name7.Name8:
                                value3.Append('|').Append(value5.Name9);
                                break;
                            case Name6.Name7.Name10:
                                value3.Append('|');
                                Name11(value3, value5.Name12);
                                break;
                            case Name6.Name7.Name13:
                                value3.Append('|').Append(value5.Name14!.Name15).Append('|');
                                foreach (var value6 in value5.Name16)
                                    value3.Append(value6).Append(',');
                                break;
                        }
                        value3.Append('\n');
                    }
                    foreach (var value7 in value2)
                        value3.Append("…2").Append(value7.Name17).Append('|').Append(value7.Name18).Append('\n');
                    var value8 = SHA256.HashData(Encoding.UTF8.GetBytes(value3.ToString()));
                    var value9 = new char[value8.Length * 2];
                    for (var value10 = 0; value10 < value8.Length; value10++)
                    {
                        value9[value10 * 2] = Name19(value8[value10] >> 4);
                        value9[value10 * 2 + 1] = Name19(value8[value10] & 0x0f);
                    }
                    return new string(value9);
                }
            // END_CITED
                    private static void Name4(global::System.Text.StringBuilder value11, Name22 value12) { }
                    private static void Name11(global::System.Text.StringBuilder value13, Name23 value14) { }
                    private static char Name19(int value15) { return default!; }
                    internal unsafe partial class Name1
                    {
                        public Name6.Name7 Name3 { get; }
                        public Name22 Name5 { get; }
                        public string? Name9 { get; }
                        public Name23 Name12 { get; }
                        public Name24? Name14 { get; }
                        public int[] Name16 { get; }
                    }
                    private unsafe partial record Name2
                    {
                        public string Name17 { get; init; }
                        public int Name18 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name22
                {
                }
                public unsafe readonly partial struct Name23
                {
                }
                public unsafe partial class Name24
                {
                    public string Name15 { get; }
                }
                public unsafe partial class Name6
                {
                    internal enum Name7
                    {
                        Name8 = 0,
                        Name10 = 1,
                        Name13 = 2,
                    }
                }
            }

            """";

        private const string Source0608 =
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
            namespace CanonicalCase_0608
            {
                public unsafe readonly partial struct Name1
                {
                    public Name43 Name2 { get; }
                    public float Name7() { return default!; }
                    public bool Name9() { return default!; }
                    public Name44 Name11() { return default!; }
                    public Name45 Name15() { return default!; }
                    public Name46 Name17() { return default!; }
                    public Name47 Name20() { return default!; }
                    public Name55 Name40() { return default!; }
                    public Name48 Name22() { return default!; }
                    public Name49 Name25() { return default!; }
                    public Name51 Name29() { return default!; }
                    public Name53 Name35() { return default!; }
                }
                public enum Name4
                {
                    Name5 = 1,
                    Name8 = 2,
                    Name10 = 3,
                    Name14 = 4,
                    Name16 = 5,
                    Name19 = 6,
                    Name21 = 7,
                    Name24 = 8,
                    Name28 = 9,
                    Name34 = 10,
                    Name39 = 11,
                }
                public unsafe partial class Name42
                {
            // BEGIN_CITED
                private static void Name41(StringBuilder value1, Name1 value2)
                {
                    value1.Append((int)value2.Name2.Name3).Append(':');
                    switch (value2.Name2.Name3)   // <- MUST-FIRE here
                    {
                        case Name4.Name5:
                            Name6(value1, value2.Name7());
                            break;
                        case Name4.Name8:
                            value1.Append(value2.Name9() ? '1' : '0');
                            break;
                        case Name4.Name10:
                            Name6(value1, value2.Name11().Name12);
                            Name6(value1, value2.Name11().Name13);
                            break;
                        case Name4.Name14:
                            foreach (var value3 in value2.Name15())
                                Name6(value1, value3);
                            break;
                        case Name4.Name16:
                            foreach (ref readonly var value4 in value2.Name17().Name18)
                                Name6(value1, value4);
                            break;
                        case Name4.Name19:
                            foreach (var value5 in value2.Name20())
                            {
                                Name6(value1, value5.Name12);
                                Name6(value1, value5.Name13);
                            }
                            break;
                        case Name4.Name21:
                            foreach (ref readonly var value6 in value2.Name22().Name23)
                            {
                                Name6(value1, value6.Name12);
                                Name6(value1, value6.Name13);
                            }
                            break;
                        case Name4.Name24:
                            foreach (var value7 in value2.Name25())
                            {
                                Name6(value1, value7.Name26);
                                Name6(value1, value7.Name27);
                            }
                            break;
                        case Name4.Name28:
                            value1.Append(value2.Name29().Name30).Append(':');
                            foreach (var value8 in value2.Name29())
                            {
                                value1.Append(value8.Name31).Append(',').Append(value8.Name32).Append(',');
                                Name6(value1, value8.Name33);
                            }
                            break;
                        case Name4.Name34:
                            foreach (var value9 in value2.Name35())
                            {
                                value1.Append(value9.Name36).Append(',').Append(value9.Name37).Append(',');
                                Name6(value1, value9.Name38);
                            }
                            break;
                        case Name4.Name39:
                            foreach (var value10 in value2.Name40())
                                value1.Append(value10 ? '1' : '0');
                            break;
                    }
                }
            // END_CITED
                    private static void Name6(global::System.Text.StringBuilder value11, float value12) { }
                }
                public unsafe readonly partial record struct Name43
                {
                    public Name4 Name3 { get; init; }
                }
                public unsafe readonly partial struct Name44 : global::System.IEquatable<Name44>
                {
                    public float Name12 { get; }
                    public float Name13 { get; }
                    public bool Equals(Name44 value13) { return default!; }
                }
                public unsafe partial class Name45 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value14] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name46
                {
                    internal global::System.ReadOnlySpan<float> Name18 { get => default!; }
                }
                public unsafe partial class Name47 : global::System.Collections.Generic.IReadOnlyList<Name44>
                {
                    public int Count { get; }
                    public Name44 this[int value15] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name44> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name48
                {
                    internal global::System.ReadOnlySpan<Name44> Name23 { get => default!; }
                }
                public unsafe partial class Name49 : global::System.Collections.Generic.IReadOnlyList<Name50>
                {
                    public int Count { get; }
                    public Name50 this[int value16] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name50> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name50
                {
                    public float Name26 { get; init; }
                    public float Name27 { get; init; }
                }
                public unsafe partial class Name51 : global::System.Collections.Generic.IReadOnlyList<Name52>
                {
                    public int Name30 { get; }
                    public int Count { get; }
                    public Name52 this[int value17] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name52> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name52
                {
                    public int Name31 { get; init; }
                    public int Name32 { get; init; }
                    public float Name33 { get; init; }
                }
                public unsafe partial class Name53 : global::System.Collections.Generic.IReadOnlyList<Name54>
                {
                    public int Count { get; }
                    public Name54 this[int value18] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name54> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name54
                {
                    public int Name36 { get; init; }
                    public int Name37 { get; init; }
                    public float Name38 { get; init; }
                }
                public unsafe partial class Name55 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value19] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
            }

            """";

        private const string Source0609 =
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
            namespace CanonicalCase_0609
            {
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static Name1 Name9(XmlReader value1, int value2)
                {
                    using var value3 = value1.ReadSubtree();
                    var value4 = new Stack<Name2>();
                    Name1? value5 = null;
                    var value6 = 0;
                    while (value3.Read())
                    {
                        switch (value3.NodeType)   // <- MUST-FIRE here
                        {
                            case XmlNodeType.Element:
                                value6++;
                                if (value6 > value2)
                                    throw new FormatException("…1");
                                var value7 = new Name2(
                                    value3,
                                    value4.Count == 0 ? null : value4.Peek().Name3,
                                    value4.Count == 0 ? null : value4.Peek().Name4);
                                if (value3.IsEmptyElement)
                                {
                                    Name5(value4, ref value5, value7.Name6());
                                }
                                else
                                {
                                    value4.Push(value7);
                                }
                                break;
                            case XmlNodeType.EndElement:
                                if (value4.Count == 0)
                                    throw new FormatException("…2");
                                Name5(value4, ref value5, value4.Pop().Name6());
                                break;
                            case XmlNodeType.Text:
                            case XmlNodeType.CDATA:
                            case XmlNodeType.Whitespace:
                            case XmlNodeType.SignificantWhitespace:
                                if (value4.Count == 0)
                                {
                                    if (!Name7(value3.Value))
                                        throw new FormatException("…3");
                                }
                                else
                                {
                                    value4.Peek().Name8.Append(value3.Value);
                                }
                                break;
                            case XmlNodeType.Comment:
                            case XmlNodeType.ProcessingInstruction:
                            case XmlNodeType.DocumentType:
                            case XmlNodeType.EntityReference:
                                throw new FormatException(
                                    "…4");
                        }
                    }
                    if (value4.Count != 0 || value5 is null)
                        throw new FormatException("…5");
                    return value5;
                }
            // END_CITED
                        private static void Name5(
                    Stack<Name2> value8,
                    ref Name1? value9,
                    Name1 value10)
                {
                    if (value8.Count != 0)
                    {
                        value8.Peek().Name10.Add(value10);
                        return;
                    }
                    if (value9 is not null)
                        throw new FormatException("…1");
                    value9 = value10;
                }
                    private static bool Name7(string value11) { return default!; }
                    private unsafe partial record Name1
                    {
                    }
                    private unsafe partial class Name2
                    {
                        public Name2(global::System.Xml.XmlReader value12, string? value13, string? value14) { }
                        public string? Name3 { get; }
                        public string? Name4 { get; }
                        public global::System.Collections.Generic.List<Name11.Name1> Name10 { get; }
                        public global::System.Text.StringBuilder Name8 { get; }
                        public Name11.Name1 Name6() { return default!; }
                    }
                }
            }

            """";

        private const string Source0610 =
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
            namespace CanonicalCase_0610
            {
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                private static void Name9(
                    XmlWriter value1,
                    Name1 value2,
                    string value3,
                    Name2 value4)
                {
                    Name3(value4);
                    switch (value4)   // <- MUST-NOT-FIRE here
                    {
                        case Name2.Name4:
                            Name5(value1, value2, value3, value2.Name6);
                            break;
                        case Name2.Name7:
                            Name8(value1, value2, value3, value2.Name6);
                            break;
                    }
                }
            // END_CITED
                    private static void Name5(global::System.Xml.XmlWriter value6, Name10.Name1 value7, string value8, Name11 value9) { }
                    private static void Name8(global::System.Xml.XmlWriter value10, Name10.Name1 value11, string value12, Name11 value13) { }
                        private static void Name3(Name2 value5)
                {
                    if (value5 is not Name2.Name4 and
                        not Name2.Name7)
                    {
                        throw new ArgumentOutOfRangeException(nameof(value5));
                    }
                }
                    private unsafe partial record Name1
                    {
                        public Name11 Name6 { get; init; }
                    }
                }
                public unsafe partial class Name11
                {
                }
                public enum Name2
                {
                    Name4 = 1,
                    Name7 = 2,
                }
            }

            """";

        private const string Source0611 =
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
            namespace CanonicalCase_0611
            {
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                private static byte[] Name2(Stream value1)
                {
                    Span<byte> value2 = stackalloc byte[4];
                    var value3 = 0;
                    while (value3 < value2.Length)
                    {
                        var value4 = value1.Read(value2[value3..]);
                        if (value4 == 0)   // <- MUST-NOT-FIRE here
                            break;
                        value3 += value4;
                    }
                    return Name1(value2[..value3]);
                }
            // END_CITED
                    private static global::System.FormatException Name6(string value6) { return default!; }
                        private static byte[] Name1(ReadOnlySpan<byte> value5)
                {
                    if (Name3(value5, 0xEF, 0xBB, 0xBF))
                        return value5[3..].ToArray();
                    if (Name4(value5, 0xFF, 0xFE) ||
                        Name4(value5, 0xFE, 0xFF) ||
                        Name5(value5, 0x00, 0x00, 0xFE, 0xFF) ||
                        Name5(value5, 0xFF, 0xFE, 0x00, 0x00) ||
                        Name5(value5, 0x00, 0x00, 0x00, 0x3C) ||
                        Name5(value5, 0x3C, 0x00, 0x00, 0x00) ||
                        Name5(value5, 0x4C, 0x6F, 0xA7, 0x94) ||
                        Name4(value5, 0x00, 0x3C) ||
                        Name4(value5, 0x3C, 0x00))
                    {
                        throw Name6("…1");
                    }
                    return value5.ToArray();
                }
                    private static bool Name4(global::System.ReadOnlySpan<byte> value7, byte value8, byte value9) { return default!; }
                    private static bool Name3(global::System.ReadOnlySpan<byte> value10, byte value11, byte value12, byte value13) { return default!; }
                    private static bool Name5(global::System.ReadOnlySpan<byte> value14, byte value15, byte value16, byte value17, byte value18) { return default!; }
                }
            }

            """";

        private const string Source0612 =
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
            namespace CanonicalCase_0612
            {
                public static partial class Name7
                {
            // BEGIN_CITED
                private static async Task<byte[]> Name2(
                    Stream value1,
                    CancellationToken value2)
                {
                    var value3 = new byte[4];
                    var value4 = 0;
                    while (value4 < value3.Length)
                    {
                        var value5 = await value1.ReadAsync(value3.AsMemory(value4), value2)
                            .ConfigureAwait(false);
                        if (value5 == 0)   // <- MUST-NOT-FIRE here
                            break;
                        value4 += value5;
                    }
                    return Name1(value3.AsSpan(0, value4));
                }
            // END_CITED
                    private static global::System.FormatException Name6(string value7) { return default!; }
                        private static byte[] Name1(ReadOnlySpan<byte> value6)
                {
                    if (Name3(value6, 0xEF, 0xBB, 0xBF))
                        return value6[3..].ToArray();
                    if (Name4(value6, 0xFF, 0xFE) ||
                        Name4(value6, 0xFE, 0xFF) ||
                        Name5(value6, 0x00, 0x00, 0xFE, 0xFF) ||
                        Name5(value6, 0xFF, 0xFE, 0x00, 0x00) ||
                        Name5(value6, 0x00, 0x00, 0x00, 0x3C) ||
                        Name5(value6, 0x3C, 0x00, 0x00, 0x00) ||
                        Name5(value6, 0x4C, 0x6F, 0xA7, 0x94) ||
                        Name4(value6, 0x00, 0x3C) ||
                        Name4(value6, 0x3C, 0x00))
                    {
                        throw Name6("…1");
                    }
                    return value6.ToArray();
                }
                    private static bool Name4(global::System.ReadOnlySpan<byte> value8, byte value9, byte value10) { return default!; }
                    private static bool Name3(global::System.ReadOnlySpan<byte> value11, byte value12, byte value13, byte value14) { return default!; }
                    private static bool Name5(global::System.ReadOnlySpan<byte> value15, byte value16, byte value17, byte value18, byte value19) { return default!; }
                }
            }

            """";

        private const string Source0613 =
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
            namespace CanonicalCase_0613
            {
                internal static unsafe partial class Name2
                {
                    public static int Name3(int value7, int value8) { return default!; }
                }
                public static partial class Name5
                {
            // BEGIN_CITED
                private static async Task<Name1> Name4(
                    TextReader value1,
                    int value2,
                    CancellationToken value3)
                {
                    var value4 = new char[Name2.Name3(4096, value2)];
                    var value5 = 0;
                    while (value5 < value4.Length)
                    {
                        var value6 = await value1.ReadAsync(value4.AsMemory(value5), value3)
                            .ConfigureAwait(false);
                        if (value6 == 0)   // <- MUST-NOT-FIRE here
                            break;
                        value5 += value6;
                    }
                    return new Name1(value4, value5);
                }
            // END_CITED
                    private unsafe readonly partial record struct Name1
                    {
                        public Name1(char[] value9, int value10) { }
                    }
                }
            }

            """";

        private const string Source0614 =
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
            namespace CanonicalCase_0614
            {
                public static unsafe partial class Name13
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name12(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    float value7,
                    Span<float> value8,
                    Span<bool> value9,
                    bool value10)
                {
                    var value11 = value9.Length;
                    if (value11 == 0)   // <- MUST-FIRE here
                        return;
                    if (value11 > Name1 || !Name2(value3))
                    {
                        for (var value12 = 0; value12 < value11; value12++)
                        {
                            value9[value12] = Name3(value1, value2, value3, value12, value4, value5, value6, out var value13);
                            if (value10)
                                value8[value12] = value9[value12] ? value13 : value7;
                        }

                        return;
                    }

                    var value14 = ArrayPool<int>.Shared.Rent(value11);
                    try
                    {
                        Name4(value1, value2, value3, value14);
                        var value15 = 0;
                        var value16 = value5 < value11 + 1L ? value5 : value11 + 1;
                        if (Name5.Name6 && value11 >= Name5.Name7)
                        {
                            
                            var value17 = value4 < 0 ? -(long)value4 : 0L;
                            var value18 = value11 - (value4 > 0 ? (long)value4 : 0L) - Name5.Name7;
                            value15 = (int)Name8.Name9(value17, (long)value11);
                            Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, 0, value15);
                            if (value15 <= value18)
                                value15 = Name11(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value18);
                        }

                        Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value11);
                    }
                    finally
                    {
                        ArrayPool<int>.Shared.Return(value14);
                    }
                }
            // END_CITED
                    internal static bool Name3(global::System.ReadOnlySpan<float> value19, global::System.ReadOnlySpan<bool> value20, global::System.ReadOnlySpan<float> value21, int value22, int value23, int value24, float value25, scoped out float value26) { value26 = default!; return default!; }
                    private const int Name1 = 268435456;
                    private static bool Name2(global::System.ReadOnlySpan<float> value27) { return default!; }
                    private static void Name4(global::System.ReadOnlySpan<float> value28, global::System.ReadOnlySpan<bool> value29, global::System.ReadOnlySpan<float> value30, int[] value31) { }
                    private static void Name10(global::System.ReadOnlySpan<float> value32, int[] value33, int value34, int value35, float value36, float value37, global::System.Span<float> value38, global::System.Span<bool> value39, bool value40, int value41, int value42) { }
                    private static int Name11(global::System.ReadOnlySpan<float> value43, int[] value44, int value45, int value46, float value47, float value48, global::System.Span<float> value49, global::System.Span<bool> value50, bool value51, int value52, long value53) { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    internal const int Name7 = 4;
                    internal static bool Name6 { get; }
                }
                internal static unsafe partial class Name8
                {
                    public static float Name9(float value54, float value55) { return default!; }
                }
            }

            """";

        private const string Source0615 =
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
            namespace CanonicalCase_0615
            {
                internal static unsafe partial class Name2
                {
                    public static float Name3(float value12, float value13) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    internal static bool Name5 { get; }
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name8(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = value7.Length;
                    if (value9 == 0)   // <- MUST-FIRE here
                        return;
                    Name1(value1, value2, value3, value4, value5, false, value8);
                    
                    var value10 = (int)Name2.Name3(value4 < 0 ? -(long)value4 : 0L, value9);
                    value7[..value10].Fill(value6);
                    if (Name4.Name5)
                        value10 = Name6(value1, value4, value5, value6, value7, value8, value10);
                    for (; value10 < value9; value10++)
                    {
                        if (value8[value10] && Name7(value1, value2, value3, value10, value4, value5, out var value11))
                        {
                            value7[value10] = value11;
                        }
                        else
                        {
                            value8[value10] = false;
                            value7[value10] = value6;
                        }
                    }
                }
            // END_CITED
                    internal static bool Name7(global::System.ReadOnlySpan<float> value14, global::System.ReadOnlySpan<bool> value15, global::System.ReadOnlySpan<float> value16, int value17, int value18, int value19, scoped out float value20) { value20 = default!; return default!; }
                    private static int Name6(global::System.ReadOnlySpan<float> value21, int value22, int value23, float value24, global::System.Span<float> value25, global::System.Span<bool> value26, int value27) { return default!; }
                    internal static void Name1(global::System.ReadOnlySpan<float> value28, global::System.ReadOnlySpan<bool> value29, global::System.ReadOnlySpan<float> value30, int value31, int value32, bool value33, global::System.Span<bool> value34) { }
                }
            }

            """";

        private const string Source0616 =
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
            namespace CanonicalCase_0616
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                
                internal static void Name2(
                    float* value1,
                    int* value2,
                    int value3,
                    int value4,
                    bool value5,
                    bool value6,
                    int value7,
                    int value8,
                    int* value9,
                    float value10,
                    bool value11,
                    float* value12,
                    int* value13)
                {
                    var value14 = value7;
                    while (value14 < value8 && value14 < value3 - 1)
                    {
                        if (value11)
                            value13[value14] = 0;
                        else
                            value12[value14] = value10;
                        value14++;
                    }
                    if (value14 >= value8)   // <- MUST-FIRE here
                        return;

                    var value15 = value14;
                    var value16 = 0;
                    var value17 = 0;
                    var value18 = 0;
                    for (var value19 = value15 - value3 + 1; value19 < value8; value19++)
                    {
                        var value20 = value19 - value3 + 1;
                        
                        if (value19 - value3 >= value15 - value3 + 1 && value2[value19 - value3] == 0)
                            value18--;
                        if (value17 > 0 && value9[value16] < value20)
                        {
                            value16 = value16 + 1 == value3 ? 0 : value16 + 1;
                            value17--;
                        }
                        if (value2[value19] == 0)
                        {
                            value18++;
                        }
                        else
                        {
                            var value21 = value1[value19];
                            while (value17 > 0)
                            {
                                var value22 = value16 + value17 - 1;
                                if (value22 >= value3)
                                    value22 -= value3;
                                var value23 = value1[value9[value22]];
                                bool value24;
                                if (value6)
                                    value24 = value5 ? value23 < value21 : value23 > value21;
                                else
                                    value24 = value5 ? Name1(value23) <= Name1(value21) : Name1(value23) >= Name1(value21);
                                if (!value24)
                                    break;
                                value17--;
                            }
                            var value25 = value16 + value17;
                            if (value25 >= value3)
                                value25 -= value3;
                            value9[value25] = value19;
                            value17++;
                        }
                        if (value19 < value15)
                            continue;
                        var value26 = value2[value19] != 0 && value18 <= value4;
                        if (value11)
                        {
                            value13[value19] = value26 ? 1 : 0;
                        }
                        else if (value26)
                        {
                            var value27 = value9[value16];
                            value12[value19] = value6 ? (float)(value27 - value20) : value1[value27];
                        }
                        else
                        {
                            value12[value19] = value10;
                        }
                    }
                }
            // END_CITED
                    private static int Name1(float value28) { return default!; }
                }
            }

            """";

        private const string Source0617 =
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
            namespace CanonicalCase_0617
            {
                public unsafe partial class Name16
                {
                    public int Name17 { get; }
                    public Name25 Name24 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name27 { get; }
                }
                public unsafe partial class Name2
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name16> Name11 { get; }
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, int> Name15 { get; }
                }
                public enum Name25
                {
                    Name39 = 0,
                    Name40 = 1,
                    Name26 = 2,
                }
                public unsafe readonly partial struct Name3
                {
                }
                public unsafe partial class Name32 : global::System.IDisposable
                {
            // BEGIN_CITED
                
                
                internal static Name1 Name31(
                    Name2 value1,
                    IReadOnlyDictionary<string, Name3>? value2,
                    Name4 value3,
                    Name5 value4,
                    bool value5)
                {
                    Name6(value1);
                    
                    var value6 = value4.Name7;
                    Name8.Name9(value1, value6);
                    if (value2 is not null)
                        Name8.Name10(value2.Values, value6);

                    var value7 = new int[value1.Name11.Count];
                    var value8 = Name12(value1.Name11.Count, -1);
                    var value10 = Name13(value1.Name11, value2, value9: value4);
                    var value11 = value10.Name14;
                    var value12 = Name12(value1.Name11.Count, -1);
                    var value13 = Name12(value1.Name11.Count, -1);
                    var value14 = new int[value1.Name11.Count];

                    var value15 = new bool[value1.Name11.Count];
                    foreach (var value16 in value1.Name15.Values)
                        value15[value16] = true;
                    var value17 = 0;
                    void Name23(Name16 value18)
                    {
                        value7[value18.Name17] = Name18(value17);
                        value17 = checked(value7[value18.Name17] + Name19);
                        var value19 = Name20(
                            value10.Name21[value18.Name17].Name22,
                            value11[value18.Name17],
                            value6);
                        if (value19 == 0)   // <- MUST-NOT-FIRE here
                            return;
                        value8[value18.Name17] = Name18(value17);
                        value17 = checked(value8[value18.Name17] + value19);
                    }

                    foreach (var value20 in value1.Name11)
                        if (!value15[value20.Name17])
                            Name23(value20);
                    foreach (var value21 in value1.Name11)
                    {
                        if (value21.Name24 != Name25.Name26)
                            continue;
                        value12[value21.Name17] = Name18(value17);
                        
                        value17 = checked(value12[value21.Name17] + value21.Name27.Count * sizeof(ulong));
                    }
                    foreach (var value22 in value1.Name11)
                    {
                        if (value22.Name24 != Name25.Name26 || value10.Name28[value22.Name17])
                            continue;
                        var value23 = Name29(
                            value22, value1.Name11, value10, value3, value4, value5);
                        value14[value22.Name17] = value23;
                        if (value23 == 0)
                            continue;
                        value13[value22.Name17] = Name18(value17);
                        value17 = checked(value13[value22.Name17] + value23);
                    }
                    var value24 = Name18(value17);
                    value17 = value24;
                    foreach (var value25 in value1.Name11)
                        if (value15[value25.Name17])
                            Name23(value25);
                    value17 = Name18(value17);
                    var value26 = checked(value17 - value24);
                    var value27 = Name30(value1, value10, value14, value3, value5, value6);
                    return new Name1(
                        value7,
                        value8,
                        value10,
                        value12,
                        value13,
                        value17,
                        value24,
                        value26,
                        value27);
                }
            // END_CITED
                    private static int Name18(int value28) { return default!; }
                    private const int Name19 = 48;
                    public void Dispose() { }
                    private static int[] Name12(int value29, int value30) { return default!; }
                    private static global::System.Collections.Generic.List<Name38> Name30(Name2 value31, Name34 value32, int[] value33, Name4 value34, bool value35, Name33 value36) { return default!; }
                    internal static Name34 Name13(global::System.Collections.Generic.IReadOnlyList<Name16> value37, global::System.Collections.Generic.IReadOnlyDictionary<string, Name3>? value38, global::System.Collections.Generic.IReadOnlyDictionary<string, int>? value39 = default, global::System.Collections.Generic.IReadOnlyDictionary<string, Name35>? value40 = default, global::System.Collections.Generic.IReadOnlyList<bool>? value41 = default, Name5? value9 = default) { return default!; }
                    internal static void Name6(Name2 value42) { }
                    private static int Name20(Name36 value43, int value44, Name33 value45) { return default!; }
                    internal static int Name29(Name16 value46, global::System.Collections.Generic.IReadOnlyList<Name16> value47, Name34 value48, Name4 value49, Name5 value50, bool value51) { return default!; }
                    internal unsafe partial record Name1
                    {
                        public Name1(int[] value52, int[] value53, Name34 value54, int[] value55, int[] value56, int value57, int value58, int value59, global::System.Collections.Generic.IReadOnlyList<Name38> value60) { }
                    }
                }
                public enum Name33
                {
                    Name41 = 0,
                    Name42 = 1,
                }
                internal unsafe readonly partial record struct Name34
                {
                    public int[] Name14 { get; init; }
                    public Name37[] Name21 { get; init; }
                    public bool[] Name28 { get; init; }
                }
                internal unsafe readonly partial record struct Name35
                {
                }
                public enum Name36
                {
                    Name43 = 1,
                    Name44 = 2,
                    Name45 = 3,
                    Name46 = 4,
                    Name47 = 5,
                    Name48 = 6,
                    Name49 = 7,
                    Name50 = 8,
                    Name51 = 9,
                    Name52 = 10,
                    Name53 = 11,
                }
                public unsafe readonly partial record struct Name37
                {
                    public Name36 Name22 { get; init; }
                }
                public unsafe partial record Name38
                {
                }
                public unsafe partial class Name4
                {
                }
                public unsafe partial class Name5
                {
                    public Name33 Name7 { get; init; }
                }
                internal static unsafe partial class Name8
                {
                    internal static void Name9(Name2 value61, Name33 value62) { }
                    internal static void Name10(global::System.Collections.Generic.IEnumerable<Name3> value63, Name33 value64) { }
                }
            }

            """";

        private const string Source0618 =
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
            namespace CanonicalCase_0618
            {
                public unsafe partial class Name16
                {
                    public int Name17 { get; }
                    public Name25 Name24 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name27 { get; }
                }
                public unsafe partial class Name2
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name16> Name11 { get; }
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, int> Name15 { get; }
                }
                public enum Name25
                {
                    Name39 = 0,
                    Name40 = 1,
                    Name26 = 2,
                }
                public unsafe readonly partial struct Name3
                {
                }
                public unsafe partial class Name32 : global::System.IDisposable
                {
            // BEGIN_CITED
                
                
                internal static Name1 Name31(
                    Name2 value1,
                    IReadOnlyDictionary<string, Name3>? value2,
                    Name4 value3,
                    Name5 value4,
                    bool value5)
                {
                    Name6(value1);
                    
                    var value6 = value4.Name7;
                    Name8.Name9(value1, value6);
                    if (value2 is not null)
                        Name8.Name10(value2.Values, value6);

                    var value7 = new int[value1.Name11.Count];
                    var value8 = Name12(value1.Name11.Count, -1);
                    var value10 = Name13(value1.Name11, value2, value9: value4);
                    var value11 = value10.Name14;
                    var value12 = Name12(value1.Name11.Count, -1);
                    var value13 = Name12(value1.Name11.Count, -1);
                    var value14 = new int[value1.Name11.Count];

                    var value15 = new bool[value1.Name11.Count];
                    foreach (var value16 in value1.Name15.Values)
                        value15[value16] = true;
                    var value17 = 0;
                    void Name23(Name16 value18)
                    {
                        value7[value18.Name17] = Name18(value17);
                        value17 = checked(value7[value18.Name17] + Name19);
                        var value19 = Name20(
                            value10.Name21[value18.Name17].Name22,
                            value11[value18.Name17],
                            value6);
                        if (value19 == 0)
                            return;
                        value8[value18.Name17] = Name18(value17);
                        value17 = checked(value8[value18.Name17] + value19);
                    }

                    foreach (var value20 in value1.Name11)
                        if (!value15[value20.Name17])
                            Name23(value20);
                    foreach (var value21 in value1.Name11)
                    {
                        if (value21.Name24 != Name25.Name26)
                            continue;
                        value12[value21.Name17] = Name18(value17);
                        
                        value17 = checked(value12[value21.Name17] + value21.Name27.Count * sizeof(ulong));
                    }
                    foreach (var value22 in value1.Name11)
                    {
                        if (value22.Name24 != Name25.Name26 || value10.Name28[value22.Name17])
                            continue;
                        var value23 = Name29(
                            value22, value1.Name11, value10, value3, value4, value5);
                        value14[value22.Name17] = value23;
                        if (value23 == 0)   // <- MUST-NOT-FIRE here
                            continue;
                        value13[value22.Name17] = Name18(value17);
                        value17 = checked(value13[value22.Name17] + value23);
                    }
                    var value24 = Name18(value17);
                    value17 = value24;
                    foreach (var value25 in value1.Name11)
                        if (value15[value25.Name17])
                            Name23(value25);
                    value17 = Name18(value17);
                    var value26 = checked(value17 - value24);
                    var value27 = Name30(value1, value10, value14, value3, value5, value6);
                    return new Name1(
                        value7,
                        value8,
                        value10,
                        value12,
                        value13,
                        value17,
                        value24,
                        value26,
                        value27);
                }
            // END_CITED
                    private static int Name18(int value28) { return default!; }
                    private const int Name19 = 48;
                    public void Dispose() { }
                    private static int[] Name12(int value29, int value30) { return default!; }
                    private static global::System.Collections.Generic.List<Name38> Name30(Name2 value31, Name34 value32, int[] value33, Name4 value34, bool value35, Name33 value36) { return default!; }
                    internal static Name34 Name13(global::System.Collections.Generic.IReadOnlyList<Name16> value37, global::System.Collections.Generic.IReadOnlyDictionary<string, Name3>? value38, global::System.Collections.Generic.IReadOnlyDictionary<string, int>? value39 = default, global::System.Collections.Generic.IReadOnlyDictionary<string, Name35>? value40 = default, global::System.Collections.Generic.IReadOnlyList<bool>? value41 = default, Name5? value9 = default) { return default!; }
                    internal static void Name6(Name2 value42) { }
                    private static int Name20(Name36 value43, int value44, Name33 value45) { return default!; }
                    internal static int Name29(Name16 value46, global::System.Collections.Generic.IReadOnlyList<Name16> value47, Name34 value48, Name4 value49, Name5 value50, bool value51) { return default!; }
                    internal unsafe partial record Name1
                    {
                        public Name1(int[] value52, int[] value53, Name34 value54, int[] value55, int[] value56, int value57, int value58, int value59, global::System.Collections.Generic.IReadOnlyList<Name38> value60) { }
                    }
                }
                public enum Name33
                {
                    Name41 = 0,
                    Name42 = 1,
                }
                internal unsafe readonly partial record struct Name34
                {
                    public int[] Name14 { get; init; }
                    public Name37[] Name21 { get; init; }
                    public bool[] Name28 { get; init; }
                }
                internal unsafe readonly partial record struct Name35
                {
                }
                public enum Name36
                {
                    Name43 = 1,
                    Name44 = 2,
                    Name45 = 3,
                    Name46 = 4,
                    Name47 = 5,
                    Name48 = 6,
                    Name49 = 7,
                    Name50 = 8,
                    Name51 = 9,
                    Name52 = 10,
                    Name53 = 11,
                }
                public unsafe readonly partial record struct Name37
                {
                    public Name36 Name22 { get; init; }
                }
                public unsafe partial record Name38
                {
                }
                public unsafe partial class Name4
                {
                }
                public unsafe partial class Name5
                {
                    public Name33 Name7 { get; init; }
                }
                internal static unsafe partial class Name8
                {
                    internal static void Name9(Name2 value61, Name33 value62) { }
                    internal static void Name10(global::System.Collections.Generic.IEnumerable<Name3> value63, Name33 value64) { }
                }
            }

            """";

        private const string Source0619 =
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
            namespace CanonicalCase_0619
            {
                internal static unsafe partial class Name1
                {
                    public static float Name2(float value8) => System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(value8) & 0x7fff_ffff);
                }
                internal sealed unsafe partial class Name10
                {
            // BEGIN_CITED
                
                
                internal void Name9(float value1, bool value2)
                {
                    if (value1 == 0f)   // <- MUST-FIRE here
                        return;
                    var value3 = Name1.Name2(value1);
                    var value4 = value1;
                    var value5 = 0;
                    if (value3 < Name3)
                    {
                        value4 = value1 * Name4;
                        value5 = -180;
                    }
                    else if (value3 > Name5)
                    {
                        value4 = value1 * Name6;
                        value5 = 140;
                    }
                    Name7(value4, value4, out var value6, out var value7);
                    Name8(value6, value5, value2);
                    Name8(value7, value5, value2);
                }
            // END_CITED
                    private const int Name20 = 28;
                    private const int Name21 = -352;
                    private const long Name22 = 0xFFFF_FFFFL;
                    private const int Name23 = 1 << 27;
                    private const float Name24 = 4097f;
                    private static readonly float Name4 = Name25(90);
                    private static readonly float Name6 = Name25(-70);
                    private static readonly float Name3 = Name25(-40);
                    private static readonly float Name5 = Name25(40);
                    private readonly long[] Name26 = new long[Name20];
                    private int Name27 = Name20;
                    private int Name28 = -1;
                    private int Name29;
                    private static float Name25(int value20) => System.BitConverter.Int32BitsToSingle((value20 + 127) << 23);
                    private void Name8(float value9, int value10, bool value11)
                    {
                        if (value9 == 0f)
                            return;
                        var value20 = Name30(Name26, value9, value10, value11);
                        if (value20 < Name27)
                            Name27 = value20;
                        if (value20 + 1 > Name28)
                            Name28 = value20 + 1;
                        if (++Name29 == Name23)
                        {
                            Name28 += 1;
                            Name29 = 0;
                        }
                    }
                    private static int Name30(long[] value20, float value21, int value22, bool value23)
                    {
                        var value24 = System.BitConverter.SingleToInt32Bits(value21);
                        var value25 = (value24 < 0) != value23;
                        var value26 = (value24 >> 23) & 0xFF;
                        long value27 = value24 & 0x7F_FFFF;
                        int value28 = value26 == 0 ? -149 : value26 - 150;
                        if (value26 != 0)
                            value27 |= 1L << 23;
                        var value29 = value28 + value22 - Name21;
                        var value30 = value29 >> 5;
                        var value31 = value29 & 31;
                        var value32 = value27 << value31;
                        if (value25)
                        {
                            value20[value30] -= value32 & Name22;
                            value20[value30 + 1] -= value32 >> 32;
                        }
                        else
                        {
                            value20[value30] += value32 & Name22;
                            value20[value30 + 1] += value32 >> 32;
                        }
                        return value30;
                    }
                    private static void Name7(float value12, float value13, scoped out float value14, scoped out float value15)
                    {
                        value14 = value12 * value13;
                        var value20 = Name24 * value12;
                        var value21 = value20 - (value20 - value12);
                        var value22 = value12 - value21;
                        var value23 = Name24 * value13;
                        var value24 = value23 - (value23 - value13);
                        var value25 = value13 - value24;
                        value15 = ((value21 * value24 - value14) + value21 * value25 + value22 * value24) + value22 * value25;
                    }
                }
            }

            """";

        private const string Source0620 =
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
            namespace CanonicalCase_0620
            {
                internal unsafe partial class Name9
                {
            // BEGIN_CITED
                private void Name8(float value1, int value2, bool value3)
                {
                    if (value1 == 0f)   // <- MUST-FIRE here
                        return;
                    var value4 = Name1(Name2, value1, value2, value3);
                    if (value4 < Name3)
                        Name3 = value4;
                    if (value4 + 1 > Name4)
                        Name4 = value4 + 1;
                    if (++Name5 == Name6)
                    {
                        _ = Name7(Name2, Name3, Name4);
                        Name4 += 1;
                        Name5 = 0;
                    }
                }
            // END_CITED
                    private const int Name6 = 134217728;
                    private readonly long[] Name2 = default!;
                    private int Name3;
                    private int Name4;
                    private int Name5;
                    private static int Name1(long[] value5, float value6, int value7, bool value8) { return default!; }
                    private static long Name7(long[] value9, int value10, int value11) { return default!; }
                }
            }

            """";

        private const string Source0621 =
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
            namespace CanonicalCase_0621
            {
                public unsafe readonly partial struct Name1
                {
                    public Name11 Name3 { get; }
                    public Name2 Name8 { get; }
                }
                internal static unsafe partial class Name10
                {
            // BEGIN_CITED
                
                internal static void Name9(Name1 value1, Name2 value2)
                {
                    if (value1.Name3.Name4 is Name5.Name6 or Name5.Name7)   // <- MUST-NOT-FIRE here
                        return;
                    if (value1.Name8 != value2)
                    {
                        throw new ArgumentException(
                            $"…1{value1.Name8}…2{value2}…3");
                    }
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name11
                {
                    public Name5 Name4 { get; init; }
                }
                public enum Name2
                {
                    Name12 = 0,
                    Name13 = 1,
                }
                public enum Name5
                {
                    Name14 = 1,
                    Name6 = 2,
                    Name15 = 3,
                    Name16 = 4,
                    Name17 = 5,
                    Name18 = 6,
                    Name19 = 7,
                    Name20 = 8,
                    Name21 = 9,
                    Name22 = 10,
                    Name7 = 11,
                }
            }

            """";

        private const string Source0622 =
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
            namespace CanonicalCase_0622
            {
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name11(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    bool value6,
                    Span<bool> value7)
                {
                    var value8 = value7.Length;
                    if (value8 == 0)   // <- MUST-FIRE here
                        return;
                    var value9 = value6 && !Name1(value1);
                    var value10 = System.Buffers.ArrayPool<int>.Shared.Rent(value8);
                    try
                    {
                        Name2(value2, value10);
                        var value11 = value4 < 0 ? -(long)value4 : 0L;
                        var value12 = value5 > 0 ? (long)value5 : 0L;
                        var value13 = 0;
                        if (Name3.Name4 && value8 >= Name3.Name5)
                        {
                            
                            var value14 = Name6.Name7(value11, (long)value8);
                            var value15 = value8 - value12 - Name3.Name5;
                            value13 = (int)value14;
                            Name8(value3, value10, value4, value5, 0, value13, value7);
                            if (value13 <= value15)
                                value13 = Name9(value3, value10, value4, value5, value13, value15, value7);
                        }

                        Name8(value3, value10, value4, value5, value13, value8, value7);
                    }
                    finally
                    {
                        System.Buffers.ArrayPool<int>.Shared.Return(value10);
                    }

                    if (value9)
                        Name10(value1, value2, value3, value4, value5, value7);
                }
            // END_CITED
                    private static void Name10(global::System.ReadOnlySpan<float> value16, global::System.ReadOnlySpan<bool> value17, global::System.ReadOnlySpan<float> value18, int value19, int value20, global::System.Span<bool> value21) { }
                    private static bool Name1(global::System.ReadOnlySpan<float> value22) { return default!; }
                    private static void Name2(global::System.ReadOnlySpan<bool> value23, int[] value24) { }
                    private static void Name8(global::System.ReadOnlySpan<float> value25, int[] value26, int value27, int value28, int value29, int value30, global::System.Span<bool> value31) { }
                    private static int Name9(global::System.ReadOnlySpan<float> value32, int[] value33, int value34, int value35, int value36, long value37, global::System.Span<bool> value38) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    internal const int Name5 = 4;
                    internal static bool Name4 { get; }
                }
                internal static unsafe partial class Name6
                {
                    public static float Name7(float value39, float value40) { return default!; }
                }
            }

            """";

        private const string Source0623 =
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
            namespace CanonicalCase_0623
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                private static void Name2(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    Span<bool> value6,
                    ref long value7,
                    ref long value8)
                {
                    var value9 = value6.Length;
                    var value10 = 0;
                    while (value10 < value9)
                    {
                        while (value10 + 8 <= value9 && Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<bool, byte>(ref Unsafe.AsRef(in value6[value10]))) == 0ul)
                            value10 += 8;
                        while (value10 < value9 && !value6[value10])
                            value10++;
                        if (value10 >= value9)   // <- MUST-NOT-FIRE here
                            return;
                        var value11 = value10;
                        while (value10 < value9 && value6[value10])
                            value10++;
                        Name1(value1, value2, value3, value4, value5, value11, value10 - 1, value6, ref value7, ref value8);
                    }
                }
            // END_CITED
                    private static void Name1(global::System.ReadOnlySpan<float> value12, global::System.ReadOnlySpan<bool> value13, global::System.ReadOnlySpan<float> value14, int value15, int value16, int value17, int value18, global::System.Span<bool> value19, ref long value20, ref long value21) { }
                }
            }

            """";

        private const string Source0624 =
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
            namespace CanonicalCase_0624
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static void Name1(float[] value1, int value2, int value3, int value4)
                {
                    if (value3 == value4)   // <- MUST-FIRE here
                        return;
                    for (var value5 = 0; value5 < value2; value5++)
                        (value1[value3 * value2 + value5], value1[value4 * value2 + value5]) =
                            (value1[value4 * value2 + value5], value1[value3 * value2 + value5]);
                }
            // END_CITED
                }
            }

            """";

        private const string Source0625 =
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
            namespace CanonicalCase_0625
            {
                internal static unsafe partial class Name4
                {
            // BEGIN_CITED
                public static void Name2<TParam1>(TParam1[] value1, Comparison<TParam1> value2)
                {
                    if (value1.Length < 2)   // <- MUST-FIRE here
                        return;
                    Name1(value1, new TParam1[value1.Length], value2);
                }
            // END_CITED
                        
                
                internal static void Name1<TParam2>(TParam2[] value3, TParam2[] value4, Comparison<TParam2> value5) =>
                    Name3(value3.AsSpan(), value4.AsSpan(), value5);
                    internal static void Name3<TParam3>(global::System.Span<TParam3> value6, global::System.Span<TParam3> value7, global::System.Comparison<TParam3> value8)
                    {
                        if (value6.Length < 2)
                            return;
                        var value43 = 1;
                        while (true)
                        {
                            var value44 = 0;
                            while (value44 < value6.Length)
                            {
                                var value45 = value6.Length - value44;
                                var value46 = value43 < value45 ? value44 + value43 : value6.Length;
                                var value47 = value43 > int.MaxValue - value43 ? int.MaxValue : value43 + value43;
                                var value48 = value47 < value45 ? value44 + value47 : value6.Length;
                                var value49 = value44;
                                var value50 = value46;
                                var value51 = value44;
                                while (value49 < value46 && value50 < value48)
                                    value7[value51++] = value8(value6[value49], value6[value50]) <= 0
                                        ? value6[value49++]
                                        : value6[value50++];
                                while (value49 < value46)
                                    value7[value51++] = value6[value49++];
                                while (value50 < value48)
                                    value7[value51++] = value6[value50++];
                                for (var value52 = value44; value52 < value48; value52++)
                                    value6[value52] = value7[value52];
                                value44 = value48;
                            }
                            if (value43 >= value6.Length - value43)
                                return;
                            value43 += value43;
                        }
                    }
                    internal static float[] Name5(int value9, global::System.Comparison<float> value10)
                    {
                        var value11 = new float[value9];
                        Name2(value11, value10);
                        return value11;
                    }
                    internal static TParam4[] Name6<TParam4>(global::System.Collections.Generic.IReadOnlyList<TParam4> value12)
                    {
                        var value13 = new TParam4[value12.Count];
                        for (var value14 = 0; value14 < value12.Count; value14++)
                            value13[value14] = value12[value14];
                        return value13;
                    }
                    internal static TParam5[] Name7<TParam5>(global::System.Collections.Generic.IReadOnlyList<TParam5> value15, global::System.Comparison<TParam5> value16)
                    {
                        var value17 = Name6(value15);
                        Name2(value17, value16);
                        return value17;
                    }
                    internal static TParam6[] Name8<TParam6>(global::System.Collections.Generic.IEnumerable<TParam6> value18, global::System.Comparison<TParam6> value19)
                    {
                        var value20 = new global::System.Collections.Generic.List<TParam6>(value18);
                        var value21 = new TParam6[value20.Count];
                        for (var value22 = 0; value22 < value20.Count; value22++)
                            value21[value22] = value20[value22];
                        Name2(value21, value19);
                        return value21;
                    }
                }
            }

            """";

        private const string Source0626 =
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
            namespace CanonicalCase_0626
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                internal static void Name1<TParam1>(Span<TParam1> value1, Span<TParam1> value2, Comparison<TParam1> value3)
                {
                    if (value1.Length < 2)   // <- MUST-FIRE here
                        return;
                    var value4 = 1;
                    while (true)
                    {
                        var value5 = 0;
                        while (value5 < value1.Length)
                        {
                            var value6 = value1.Length - value5;
                            var value7 = value4 < value6 ? value5 + value4 : value1.Length;
                            var value8 = value4 > int.MaxValue - value4 ? int.MaxValue : value4 + value4;
                            var value9 = value8 < value6 ? value5 + value8 : value1.Length;
                            var value10 = value5;
                            var value11 = value7;
                            var value12 = value5;
                            while (value10 < value7 && value11 < value9)
                                value2[value12++] = value3(value1[value10], value1[value11]) <= 0
                                    ? value1[value10++]
                                    : value1[value11++];
                            while (value10 < value7)
                                value2[value12++] = value1[value10++];
                            while (value11 < value9)
                                value2[value12++] = value1[value11++];
                            for (var value13 = value5; value13 < value9; value13++)
                                value1[value13] = value2[value13];
                            value5 = value9;
                        }

                        if (value4 >= value1.Length - value4)
                            return;
                        value4 += value4;
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source0627 =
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
            namespace CanonicalCase_0627
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                internal static void Name1<TParam1>(Span<TParam1> value1, Span<TParam1> value2, Comparison<TParam1> value3)
                {
                    if (value1.Length < 2)
                        return;
                    var value4 = 1;
                    while (true)
                    {
                        var value5 = 0;
                        while (value5 < value1.Length)
                        {
                            var value6 = value1.Length - value5;
                            var value7 = value4 < value6 ? value5 + value4 : value1.Length;
                            var value8 = value4 > int.MaxValue - value4 ? int.MaxValue : value4 + value4;
                            var value9 = value8 < value6 ? value5 + value8 : value1.Length;
                            var value10 = value5;
                            var value11 = value7;
                            var value12 = value5;
                            while (value10 < value7 && value11 < value9)
                                value2[value12++] = value3(value1[value10], value1[value11]) <= 0
                                    ? value1[value10++]
                                    : value1[value11++];
                            while (value10 < value7)
                                value2[value12++] = value1[value10++];
                            while (value11 < value9)
                                value2[value12++] = value1[value11++];
                            for (var value13 = value5; value13 < value9; value13++)
                                value1[value13] = value2[value13];
                            value5 = value9;
                        }

                        if (value4 >= value1.Length - value4)   // <- MUST-NOT-FIRE here
                            return;
                        value4 += value4;
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source0628 =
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
            namespace CanonicalCase_0628
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static void Name1(ReadOnlySpan<float> value1, Span<int> value2, Span<int> value3, bool value4 = false)
                {
                    var value5 = value1.Length;
                    if (value5 == 0)   // <- MUST-FIRE here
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
                                if (!value13)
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

        private const string Source0629 =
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
            namespace CanonicalCase_0629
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
                                if (!value13)
                                    break;
                                value2[value11] = value12;
                                value11--;
                            }

                            value2[value11] = value9;
                        }
                    }

                    if (value5 <= value6)   // <- MUST-FIRE here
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

        private const string Source0630 =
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
            namespace CanonicalCase_0630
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
                                if (!value13)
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
                        if (value15 >= value5 - value15)   // <- MUST-NOT-FIRE here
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

        private const string Source0631 =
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
            namespace CanonicalCase_0631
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
                    if (value5 == 0)   // <- MUST-FIRE here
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
                                if (value10 < value14 || (value10 == value14 && value11 < value2[value13]))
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

        private const string Source0632 =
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
            namespace CanonicalCase_0632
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
                                if (value10 < value14 || (value10 == value14 && value11 < value2[value13]))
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

                    if (value5 <= value6)   // <- MUST-FIRE here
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

        private const string Source0633 =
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
            namespace CanonicalCase_0633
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
                                if (value10 < value14 || (value10 == value14 && value11 < value2[value13]))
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
                        if (value16 >= value5 - value16)   // <- MUST-NOT-FIRE here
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

        private const string Source0634 =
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
            namespace CanonicalCase_0634
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static long Name1(Span<float> value1, Span<float> value2)
                {
                    var value3 = value1.Length;
                    if (value3 < 2)
                        return 0L;

                    long value4 = 0;
                    const int value5 = 8;
                    for (var value6 = 0; value6 < value3; value6 += value5)
                    {
                        var value7 = value3 - value6 < value5 ? value3 : value6 + value5;
                        for (var value8 = value6 + 1; value8 < value7; value8++)
                        {
                            var value9 = value1[value8];
                            var value10 = value8;
                            while (value10 > value6 && value9 < value1[value10 - 1])
                            {
                                value1[value10] = value1[value10 - 1];
                                value10--;
                            }

                            value1[value10] = value9;
                            value4 += value8 - value10;
                        }
                    }

                    if (value3 <= value5)
                        return value4;

                    var value11 = false;
                    var value12 = value5;
                    while (true)
                    {
                        var value13 = value11 ? value2 : value1;
                        var value14 = value11 ? value1 : value2;
                        var value15 = 0;
                        while (value15 < value3)
                        {
                            var value16 = value3 - value15;
                            var value17 = value12 < value16 ? value15 + value12 : value3;
                            var value18 = value12 > int.MaxValue - value12 ? int.MaxValue : value12 + value12;
                            var value19 = value18 < value16 ? value15 + value18 : value3;
                            var value20 = value15;
                            var value21 = value17;
                            var value22 = value15;
                            while (value20 < value17 && value21 < value19)
                            {
                                if (value13[value21] < value13[value20])
                                {
                                    value4 += value17 - value20;
                                    value14[value22++] = value13[value21++];
                                }
                                else
                                {
                                    value14[value22++] = value13[value20++];
                                }
                            }
                            while (value20 < value17)
                                value14[value22++] = value13[value20++];
                            while (value21 < value19)
                                value14[value22++] = value13[value21++];
                            value15 = value19;
                        }

                        value11 = !value11;
                        if (value12 >= value3 - value12)   // <- MUST-NOT-FIRE here
                            break;
                        value12 += value12;
                    }

                    if (value11)
                        value2[..value3].CopyTo(value1);
                    return value4;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0635 =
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
            namespace CanonicalCase_0635
            {
                public static unsafe partial class Name13
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name12(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    float value7,
                    Span<float> value8,
                    Span<bool> value9,
                    bool value10)
                {
                    var value11 = value9.Length;
                    if (value11 == 0)
                        return;
                    if (value11 > Name1 || !Name2(value3))   // <- MUST-NOT-FIRE here
                    {
                        for (var value12 = 0; value12 < value11; value12++)
                        {
                            value9[value12] = Name3(value1, value2, value3, value12, value4, value5, value6, out var value13);
                            if (value10)
                                value8[value12] = value9[value12] ? value13 : value7;
                        }

                        return;
                    }

                    var value14 = ArrayPool<int>.Shared.Rent(value11);
                    try
                    {
                        Name4(value1, value2, value3, value14);
                        var value15 = 0;
                        var value16 = value5 < value11 + 1L ? value5 : value11 + 1;
                        if (Name5.Name6 && value11 >= Name5.Name7)
                        {
                            
                            var value17 = value4 < 0 ? -(long)value4 : 0L;
                            var value18 = value11 - (value4 > 0 ? (long)value4 : 0L) - Name5.Name7;
                            value15 = (int)Name8.Name9(value17, (long)value11);
                            Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, 0, value15);
                            if (value15 <= value18)
                                value15 = Name11(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value18);
                        }

                        Name10(value3, value14, value4, value16, value6, value7, value8, value9, value10, value15, value11);
                    }
                    finally
                    {
                        ArrayPool<int>.Shared.Return(value14);
                    }
                }
            // END_CITED
                    internal static bool Name3(global::System.ReadOnlySpan<float> value19, global::System.ReadOnlySpan<bool> value20, global::System.ReadOnlySpan<float> value21, int value22, int value23, int value24, float value25, scoped out float value26) { value26 = default!; return default!; }
                    private const int Name1 = 268435456;
                    private static bool Name2(global::System.ReadOnlySpan<float> value27) { return default!; }
                    private static void Name4(global::System.ReadOnlySpan<float> value28, global::System.ReadOnlySpan<bool> value29, global::System.ReadOnlySpan<float> value30, int[] value31) { }
                    private static void Name10(global::System.ReadOnlySpan<float> value32, int[] value33, int value34, int value35, float value36, float value37, global::System.Span<float> value38, global::System.Span<bool> value39, bool value40, int value41, int value42) { }
                    private static int Name11(global::System.ReadOnlySpan<float> value43, int[] value44, int value45, int value46, float value47, float value48, global::System.Span<float> value49, global::System.Span<bool> value50, bool value51, int value52, long value53) { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    internal const int Name7 = 4;
                    internal static bool Name6 { get; }
                }
                internal static unsafe partial class Name8
                {
                    public static float Name9(float value54, float value55) { return default!; }
                }
            }

            """";

        private const string Source0636 =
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
            namespace CanonicalCase_0636
            {
                internal static unsafe partial class Name2
                {
                    internal const int Name4 = 4;
                    internal static bool Name3 { get; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static void Name7(ReadOnlySpan<float> value1, ReadOnlySpan<bool> value2, ReadOnlySpan<float> value3, int[] value4)
                {
                    var value5 = value1.Length;
                    var value6 = (value5 << 2) | Name1;
                    var value7 = Name2.Name3 && value5 > Name2.Name4;
                    var value8 = value7 ? value5 - (value5 % Name2.Name4 == 0 ? Name2.Name4 : value5 % Name2.Name4) : 0;
                    for (var value9 = value5 - 1; value9 >= value8; value9--)
                    {
                        if (value9 == value5 - 1 || value3[value9 + 1] == 0f)
                            value6 = ((value9 + 1) << 2) | Name1;
                        var value10 = value2[value9];
                        if (!value10 || value1[value9] != 0f)
                            value6 = (value9 << 2) | (value10 ? Name5 : Name6);
                        value4[value9] = value6;
                    }

                    if (!value7)   // <- MUST-FIRE here
                        return;
                    var value11 = Vector128.Create(0, 1, 2, 3);
                    var value12 = Vector128.Create(1);
                    var value13 = Vector128.Create(Name1);
                    var value14 = Vector128.Create(value6);
                    for (var value15 = value8 - Name2.Name4; value15 >= 0; value15 -= Name2.Name4)
                    {
                        var value16 = ~Vector128.Equals(Vector128.Create<float>(value1[value15..]), Vector128<float>.Zero);
                        var value17 = Vector128.CreateScalar(Unsafe.ReadUnaligned<uint>(ref Unsafe.As<bool, byte>(ref Unsafe.AsRef(in value2[value15])))).AsByte();
                        var value18 = Vector128.WidenLower(Vector128.WidenLower(value17)).AsInt32();
                        var value19 = Vector128.Equals(value18, Vector128<int>.Zero);
                        var value20 = value16.AsInt32() | value19;
                        var value21 = Vector128.Equals(Vector128.Create<float>(value3[(value15 + 1)..]), Vector128<float>.Zero);
                        var value22 = value21.AsInt32();
                        var value23 = Vector128.Create(value15) + value11;
                        var value24 = Vector128.ConditionalSelect(
                            value20,
                            Vector128.ShiftLeft(value23, 2) | value18,
                            Vector128.ConditionalSelect(value22, Vector128.ShiftLeft(value23 + value12, 2) | value13, Vector128.Create(-1)));
                        value24 = Vector128.ConditionalSelect(Vector128.LessThan(value24, Vector128<int>.Zero), Vector128.Shuffle(value24, Vector128.Create(1, 2, 3, 3)), value24);
                        value24 = Vector128.ConditionalSelect(Vector128.LessThan(value24, Vector128<int>.Zero), Vector128.Shuffle(value24, Vector128.Create(2, 3, 3, 3)), value24);
                        value24 = Vector128.ConditionalSelect(Vector128.LessThan(value24, Vector128<int>.Zero), value14, value24);
                        value24.CopyTo(value4.AsSpan(value15));
                        value14 = Vector128.Shuffle(value24, Vector128.Create(0, 0, 0, 0));
                    }
                }
            // END_CITED
                    private const int Name6 = 0;
                    private const int Name5 = 1;
                    private const int Name1 = 2;
                }
            }

            """";

        private const string Source0637 =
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
            namespace CanonicalCase_0637
            {
                internal static unsafe partial class Name4
                {
                    public static float Name5(float value25, float value26) { return default!; }
                    public static float Name6(float value27, float value28) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name7(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = value7.Length;
                    if (Name1(value1))
                    {
                        for (var value10 = 0; value10 < value9; value10++)
                        {
                            value8[value10] = Name2(value1, value2, value3, value10, value4, value5, out var value11);
                            value7[value10] = value8[value10] ? value11 : value6;
                        }

                        return;
                    }

                    Name3(value1, value2, value3, value4, value5, false, value8);
                    var value12 = (long)value5 - value4 + 1;
                    if (value12 > value9)   // <- MUST-NOT-FIRE here
                    {
                        value7.Fill(value6);
                        return;
                    }

                    var value13 = (int)value12;
                    if (value13 == 1)
                    {
                        
                        var value14 = (int)Name4.Name5(value4 < 0 ? -(long)value4 : 0L, value9);
                        var value15 = (int)Name4.Name6(value14, value9 - (value4 > 0 ? (long)value4 : 0L));
                        value7[..value14].Fill(value6);
                        for (var value16 = value14; value16 < value15; value16++)
                            value7[value16] = value8[value16] ? value1[value16 + value4] : value6;
                        value7[value15..].Fill(value6);
                        return;
                    }

                    var value17 = ArrayPool<float>.Shared.Rent(value9);
                    var value18 = ArrayPool<float>.Shared.Rent(value9);
                    try
                    {
                        for (var value19 = 0; value19 < value9; value19 += value13)
                        {
                            var value20 = (value19 + value13 < value9 ? value19 + value13 : value9) - 1;
                            value17[value19] = value1[value19];
                            for (var value21 = value19 + 1; value21 <= value20; value21++)
                                value17[value21] = Name4.Name6(value17[value21 - 1], value1[value21]);
                            value18[value20] = value1[value20];
                            for (var value22 = value20 - 1; value22 >= value19; value22--)
                                value18[value22] = Name4.Name6(value18[value22 + 1], value1[value22]);
                        }

                        for (var value23 = 0; value23 < value9; value23++)
                        {
                            if (value8[value23])
                            {
                                var value24 = value23 + value4;
                                value7[value23] = Name4.Name6(value18[value24], value17[value23 + value5]);
                            }
                            else
                            {
                                value7[value23] = value6;
                            }
                        }
                    }
                    finally
                    {
                        ArrayPool<float>.Shared.Return(value17);
                        ArrayPool<float>.Shared.Return(value18);
                    }
                }
            // END_CITED
                    internal static bool Name2(global::System.ReadOnlySpan<float> value29, global::System.ReadOnlySpan<bool> value30, global::System.ReadOnlySpan<float> value31, int value32, int value33, int value34, scoped out float value35) { value35 = default!; return default!; }
                    private static bool Name1(global::System.ReadOnlySpan<float> value36) { return default!; }
                    internal static void Name3(global::System.ReadOnlySpan<float> value37, global::System.ReadOnlySpan<bool> value38, global::System.ReadOnlySpan<float> value39, int value40, int value41, bool value42, global::System.Span<bool> value43) { }
                }
            }

            """";

        private const string Source0638 =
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
            namespace CanonicalCase_0638
            {
                internal static unsafe partial class Name4
                {
                    public static float Name5(float value25, float value26) { return default!; }
                    public static float Name6(float value27, float value28) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                internal static void Name7(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    float value6,
                    Span<float> value7,
                    Span<bool> value8)
                {
                    var value9 = value7.Length;
                    if (Name1(value1))
                    {
                        for (var value10 = 0; value10 < value9; value10++)
                        {
                            value8[value10] = Name2(value1, value2, value3, value10, value4, value5, out var value11);
                            value7[value10] = value8[value10] ? value11 : value6;
                        }

                        return;
                    }

                    Name3(value1, value2, value3, value4, value5, false, value8);
                    var value12 = (long)value5 - value4 + 1;
                    if (value12 > value9)
                    {
                        value7.Fill(value6);
                        return;
                    }

                    var value13 = (int)value12;
                    if (value13 == 1)   // <- MUST-NOT-FIRE here
                    {
                        
                        var value14 = (int)Name4.Name5(value4 < 0 ? -(long)value4 : 0L, value9);
                        var value15 = (int)Name4.Name6(value14, value9 - (value4 > 0 ? (long)value4 : 0L));
                        value7[..value14].Fill(value6);
                        for (var value16 = value14; value16 < value15; value16++)
                            value7[value16] = value8[value16] ? value1[value16 + value4] : value6;
                        value7[value15..].Fill(value6);
                        return;
                    }

                    var value17 = ArrayPool<float>.Shared.Rent(value9);
                    var value18 = ArrayPool<float>.Shared.Rent(value9);
                    try
                    {
                        for (var value19 = 0; value19 < value9; value19 += value13)
                        {
                            var value20 = (value19 + value13 < value9 ? value19 + value13 : value9) - 1;
                            value17[value19] = value1[value19];
                            for (var value21 = value19 + 1; value21 <= value20; value21++)
                                value17[value21] = Name4.Name6(value17[value21 - 1], value1[value21]);
                            value18[value20] = value1[value20];
                            for (var value22 = value20 - 1; value22 >= value19; value22--)
                                value18[value22] = Name4.Name6(value18[value22 + 1], value1[value22]);
                        }

                        for (var value23 = 0; value23 < value9; value23++)
                        {
                            if (value8[value23])
                            {
                                var value24 = value23 + value4;
                                value7[value23] = Name4.Name6(value18[value24], value17[value23 + value5]);
                            }
                            else
                            {
                                value7[value23] = value6;
                            }
                        }
                    }
                    finally
                    {
                        ArrayPool<float>.Shared.Return(value17);
                        ArrayPool<float>.Shared.Return(value18);
                    }
                }
            // END_CITED
                    internal static bool Name2(global::System.ReadOnlySpan<float> value29, global::System.ReadOnlySpan<bool> value30, global::System.ReadOnlySpan<float> value31, int value32, int value33, int value34, scoped out float value35) { value35 = default!; return default!; }
                    private static bool Name1(global::System.ReadOnlySpan<float> value36) { return default!; }
                    internal static void Name3(global::System.ReadOnlySpan<float> value37, global::System.ReadOnlySpan<bool> value38, global::System.ReadOnlySpan<float> value39, int value40, int value41, bool value42, global::System.Span<bool> value43) { }
                }
            }

            """";

        private const string Source0639 =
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
            namespace CanonicalCase_0639
            {
                public unsafe partial class Name1 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static Name1 Name82(
                    Name2 value1,
                    IReadOnlyDictionary<string, Name3>? value2,
                    Name4 value3,
                    Name5 value4,
                    Name6 value5)
                {
                    var value6 = value3.Name7;
                    var value7 = value3.Name8;
                    var value8 = value3.Name9;
                    var value9 = value8.Name10;
                    var value10 = value3.Name11;
                    var value11 = value3.Name12;
                    var value12 = value3.Name13;
                    var value13 = value3.Name14;
                    var value14 = value3.Name15;
                    var value15 = new IntPtr[value1.Name16.Count];
                    var value16 = new List<Name17>();
                    var value17 = Name18(value1, value8, value4, value5);

                    var value18 = 0ul;
                    var value19 = IntPtr.Zero;
                    var value20 = IntPtr.Zero;
                    var value21 = IntPtr.Zero;
                    var value22 = IntPtr.Zero;
                    var value23 = IntPtr.Zero;
                    try
                    {
                        Name19.Name20(
                            Name19.Name21(out value18, new UIntPtr(checked((uint)value12))),
                            "…1");
                        Name19.Name20(
                            Name19.Name22(out value19, new UIntPtr(checked((uint)value12))),
                            "…2");
                        Name19.Name20(
                            Name19.Name22(
                                out value20,
                                new UIntPtr(checked((uint)value14))),
                            "…3");
                        Name23(value19, value12);
                        Name23(value20, value14);
                        Name19.Name20(
                            Name19.Name24(out value21, 1),
                            "…4");
                        foreach (var value24 in value1.Name16)
                        {
                            var value25 = value7[value24.Name25] < 0
                                ? 0ul
                                : checked(value18 + (ulong)value7[value24.Name25]);
                            var value26 = value11[value24.Name25] < 0
                                ? 0ul
                                : checked(value18 + (ulong)value11[value24.Name25]);
                            Name26.Name27(
                                value19,
                                value6[value24.Name25],
                                value25,
                                value26,
                                value9[value24.Name25],
                                value8.Name28[value24.Name25],
                                value27: false);
                            if (value24.Name29 == Name30.Name31)
                            {
                                Name26.Name32(
                                    value19,
                                    value6[value24.Name25],
                                    value7[value24.Name25],
                                    value25,
                                    value26,
                                    value9[value24.Name25],
                                    value24.Name33);
                            }
                            else if (value24.Name29 == Name30.Name34 &&
                                     value2 is not null &&
                                     value2.TryGetValue(value24.Name35!, out var value28))
                            {
                                Name26.Name32(
                                    value19,
                                    value6[value24.Name25],
                                    value7[value24.Name25],
                                    value25,
                                    value26,
                                    value9[value24.Name25],
                                    value28);
                            }
                        }
                        foreach (var value29 in value1.Name16)
                        {
                            if (value29.Name29 != Name30.Name36)
                                continue;
                            Name37(
                                value19,
                                value10[value29.Name25],
                                value18,
                                value6,
                                value29.Name38);
                        }

                        Name19.Name20(
                            Name19.Name39(out value22, 0),
                            "…5");
                        var value30 = Name19.Name40.Name41(
                            value19,
                            value18,
                            value12);
                        Name19.Name20(
                            Name19.Name42(
                                out var value31,
                                value22,
                                null,
                                UIntPtr.Zero,
                                ref value30,
                                Name19.Name43(value4.Name44)),
                            "…6");
                        foreach (var value32 in value1.Name16)
                        {
                            if (value32.Name29 != Name30.Name36 || value8.Name45[value32.Name25])
                                continue;
                            var value33 = value17[value32.Name25];
                            var value35 = value33.Name46
                                ? Name47(value32, value8, value4, value34: false, value5.Name48).Name49
                                : new Name50(1, 0, 0);
                            var value36 = checked(value18 + (ulong)value10[value32.Name25]);
                            var value37 = checked(value18 + (ulong)value6[value32.Name25]);
                            var value38 = Name51(value32, value33.Name52, value8);
                            var value39 = Name53(value32.Name38, value15, value31);
                            var value40 = Name54(value32, value33, value8, value4);
                            if (value40 > 0)   // <- MUST-NOT-FIRE here
                            {
                                
                                
                                
                                
                                
                                var value41 = Name55(
                                    value22, value33.Name56, 1, value33.Name57, value38, value36, value32.Name38.Count,
                                    value37, Name58.Name59, value39, value16, value32.Name60);
                                value15[value32.Name25] = Name55(
                                    value22, value33.Name56,
                                    (uint)Name58.Name61(value40, value4.Name62, value4.Name63), value33.Name57,
                                    value38, value36, value32.Name38.Count, value37, Name58.Name64,
                                    [value41], value16, value32.Name60);
                                if (Name58.Name65(value33.Name52))
                                    value15[value32.Name25] = Name55(
                                        value22, value33.Name56, 1, value33.Name57, value38, value36,
                                        value32.Name38.Count, value37, Name58.Name66,
                                        [value15[value32.Name25]], value16, value32.Name60);
                                continue;
                            }

                            if (value33.Name67 != IntPtr.Zero)
                            {
                                
                                
                                var value42 = Name55(
                                    value22, value33.Name67, 1, value33.Name57, value38, value36,
                                    value32.Name38.Count, value37, value35.Name68, value39, value16, value32.Name60);
                                value39 = [value42];
                            }

                            value15[value32.Name25] = Name55(
                                value22, value33.Name69, (uint)value35.Name70, value33.Name57, value38, value36,
                                value32.Name38.Count, value37, value33.Name71 ? value35.Name68 : null,
                                value39, value16, value32.Name60);
                        }

                        var value43 = Name72(value15, value31);
                        var value44 = Name19.Name40.Name73(
                            checked(value18 + (ulong)value13),
                            value20,
                            value14);
                        Name19.Name20(
                            Name19.Name42(
                                out _,
                                value22,
                                value43,
                                new UIntPtr((uint)value43.Length),
                                ref value44,
                                Name19.Name43(value4.Name44)),
                            "…7");

                        Name19.Name20(
                            Name19.Name74(out value23, value22, 0),
                            "…8");
                        return new Name1(
                            value1,
                            value4,
                            value5,
                            value3.Name75,
                            value6,
                            value7,
                            value9,
                            value8.Name28,
                            value10,
                            value15,
                            value16,
                            value12,
                            value13,
                            value14,
                            value18,
                            value19,
                            value20,
                            value21,
                            value22,
                            value23,
                            Name76(value1, value2));
                    }
                    catch
                    {
                        if (value23 != IntPtr.Zero)
                            _ = Name19.Name77(value23);
                        if (value22 != IntPtr.Zero)
                            _ = Name19.Name78(value22);
                        if (value21 != IntPtr.Zero)
                            _ = Name19.Name79(value21);
                        foreach (ref readonly var value45 in CollectionsMarshal.AsSpan(value16))
                            value45.Dispose();
                        if (value18 != 0ul)
                            _ = Name19.Name80(value18);
                        if (value19 != IntPtr.Zero)
                            _ = Name19.Name81(value19);
                        if (value20 != IntPtr.Zero)
                            _ = Name19.Name81(value20);
                        throw;
                    }
                }
            // END_CITED
                    private static nint[] Name53(global::System.Collections.Generic.IReadOnlyList<int> value61, nint[] value62, nint value63) { return default!; }
                    private static nint[] Name72(nint[] value64, nint value65) { return default!; }
                    private static bool Name76(Name2 value66, global::System.Collections.Generic.IReadOnlyDictionary<string, Name3>? value67) { return default!; }
                    private static void Name23(nint value68, int value69) { }
                    private static void Name37(nint value70, int value71, ulong value72, int[] value73, global::System.Collections.Generic.IReadOnlyList<int> value74) { }
                    private Name1(Name2 value75, Name5 value76, Name6 value77, global::System.Collections.Generic.IReadOnlyList<Name143> value78, int[] value79, int[] value80, int[] value81, Name142[] value82, int[] value83, nint[] value84, global::System.Collections.Generic.List<Name1.Name17> value85, int value86, int value87, int value88, ulong value89, nint value90, nint value91, nint value92, nint value93, nint value94, bool value95) { }
                    public void Dispose() { }
                    private static Name1.Name158 Name47(Name140 value96, Name139 value97, Name5 value98, bool value34, Name94 value99) { return default!; }
                    private static int Name54(Name140 value100, Name141.Name159 value101, Name139 value102, Name5 value103)
                    {
                        if (value101.Name56 == IntPtr.Zero)
                            return 0;
                        return Name150(value100, value101.Name52, value102, value103.Name62);
                    }

                    private static int Name150(Name140 value126, int value127, Name139 value128, int value129)
                    {
                        var value130 = new int[value126.Name38.Count];
                        for (var value131 = 0; value131 < value130.Length; value131++)
                            value130[value131] = value128.Name10[value126.Name38[value131]];
                        var value132 = Name151(value128.Name10[value126.Name25], value130);
                        return Name152(value127, value132, value129) ? value132 : 0;
                    }

                    private static int Name151(int value133, ReadOnlySpan<int> value134)
                    {
                        var value135 = value133;
                        foreach (ref readonly var value136 in value134)
                            if (value136 > value135)
                                value135 = value136;
                        return value135;
                    }

                    private static bool Name152(int value137, int value138, int value139) => Name153(value137) && value138 > value139;

                    private static bool Name153(int value140) => value140 switch
                    {
                        0 or 1 or 2 or 3 or 6 or 9 or 11 or 12 or 13 or 15 or 20 or 21 or 26 or 27 or 28 or 29 or 31 or 32 or 33 or 36
                            or 37 or 38 or 39 or 40 or 41 or 42 or 44 or 45 or 47 or 50 or 51 or 52 or 53 or 54 or 55 or 57 => true,
                        _ => false
                    };
                    private static nint Name55(nint value104, nint value105, uint value106, uint value107, int value108, ulong value109, int value110, ulong value111, int? value112, nint[] value113, global::System.Collections.Generic.List<Name1.Name17> value114, string? value115) { return default!; }
                    private static int Name51(Name140 value116, int value117, Name139 value118) { return default!; }
                    private static Name141.Name159[] Name18(Name2 value119, Name139 value120, Name5 value121, Name6 value122) { return default!; }
                    internal unsafe readonly partial record struct Name158
                    {
                        public Name1.Name50 Name49 { get; init; }
                    }
                    private unsafe partial class Name17 : global::System.IDisposable
                    {
                        public void Dispose() { }
                    }
                    internal unsafe partial record Name4
                    {
                        public int[] Name7 { get; init; }
                        public int[] Name8 { get; init; }
                        public Name139 Name9 { get; init; }
                        public int[] Name11 { get; init; }
                        public int[] Name12 { get; init; }
                        public int Name13 { get; init; }
                        public int Name14 { get; init; }
                        public int Name15 { get; init; }
                        public global::System.Collections.Generic.IReadOnlyList<Name143> Name75 { get; init; }
                    }
                    internal unsafe readonly partial record struct Name50
                    {
                        public Name50(int value123, int value124, int value125) { }
                        public int Name70 { get; init; }
                        public int Name68 { get; init; }
                    }
                }
                public static unsafe partial class Name111
                {
                    public const int Name112 = 0;
                }
                internal unsafe readonly partial record struct Name139
                {
                    public int[] Name10 { get; init; }
                    public Name142[] Name28 { get; init; }
                    public bool[] Name45 { get; init; }
                }
                public unsafe partial class Name140
                {
                    public int Name25 { get; }
                    public Name30 Name29 { get; }
                    public string? Name35 { get; }
                    public Name3 Name33 { get; }
                    public string? Name60 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name38 { get; }
                }
                internal static unsafe partial class Name141
                {
                    public unsafe readonly partial record struct Name159
                    {
                        public nint Name69 { get; init; }
                        public int Name52 { get; init; }
                        public uint Name57 { get; init; }
                        public bool Name46 { get; init; }
                        public bool Name71 { get; init; }
                        public nint Name56 { get; init; }
                        public nint Name67 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name142
                {
                    public Name91 Name90 { get; init; }
                }
                public unsafe partial record Name143
                {
                }
                public unsafe partial class Name144 : global::System.Collections.Generic.IReadOnlyList<double>
                {
                    public int Count { get; }
                    public double this[int value126] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<double> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name145 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value127] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name146 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value128] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name147
                {
                    public int Name122 { get; }
                    public int Name123 { get; }
                }
                public unsafe partial class Name148
                {
                    public int Name125 { get; }
                    public int Name126 { get; }
                }
                public unsafe partial class Name149 : global::System.Collections.Generic.IReadOnlyList<Name154>
                {
                    public int Count { get; }
                    public Name154 this[int value129] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name154> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name150
                {
                    public int Name131 { get; }
                    public int Name132 { get; }
                }
                public unsafe partial class Name151 : global::System.Collections.Generic.IReadOnlyList<Name155>
                {
                    public int Count { get; }
                    public Name155 this[int value130] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name155> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name152 : global::System.Collections.Generic.IReadOnlyList<Name156>
                {
                    public int Count { get; }
                    public Name156 this[int value131] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name156> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name153 : global::System.Collections.Generic.IReadOnlyList<Name157>
                {
                    public int Count { get; }
                    public Name157 this[int value132] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name157> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial struct Name154 : global::System.IEquatable<Name154>
                {
                    public bool Equals(Name154 value133) { return default!; }
                }
                public unsafe readonly partial record struct Name155
                {
                }
                public unsafe readonly partial record struct Name156
                {
                }
                public unsafe readonly partial record struct Name157
                {
                }
                internal static unsafe partial class Name19
                {
                    public static nint Name43(int value134) { return default!; }
                    public static int Name22(scoped out nint value135, nuint value136) { value135 = default!; return default!; }
                        public static void Name20(int value46, string value47)
                {
                    if (value46 != 0)
                        throw new InvalidOperationException($"{value47}…1{value46}…2");
                }
                    internal static int Name21(scoped out ulong value137, nuint value138) { value137 = default!; return default!; }
                    internal static int Name80(ulong value139) { return default!; }
                    internal static int Name81(nint value140) { return default!; }
                    internal static int Name24(scoped out nint value141, uint value142) { value141 = default!; return default!; }
                    internal static int Name79(nint value143) { return default!; }
                    internal static int Name39(scoped out nint value144, uint value145) { value144 = default!; return default!; }
                    internal static int Name42(scoped out nint value146, nint value147, nint[]? value148, nuint value149, ref Name19.Name40 value150, nint value151) { value146 = default!; return default!; }
                    internal static int Name74(scoped out nint value152, nint value153, ulong value154) { value152 = default!; return default!; }
                    internal static int Name77(nint value155) { return default!; }
                    internal static int Name78(nint value156) { return default!; }
                    internal unsafe partial struct Name40
                    {
                        public static Name19.Name40 Name41(nint value157, ulong value158, int value159) { return default!; }
                        public static Name19.Name40 Name73(ulong value160, nint value161, int value162) { return default!; }
                    }
                }
                public unsafe partial class Name2
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name140> Name16 { get; }
                }
                public static unsafe partial class Name26
                {
                            public static int Name86(Name3 value60) => value60.Name89.Name90 switch
                {
                    Name91.Name92 or Name91.Name100 => 0,
                    Name91.Name114 => 1,
                    Name91.Name115 => value60.Name93 == Name94.Name110 ? value60.Name116().Count : value60.Name117().Count,
                    Name91.Name118 => value60.Name119().Count,
                    Name91.Name120 => value60.Name93 == Name94.Name110
                        ? checked(value60.Name121().Name122 * value60.Name121().Name123)
                        : checked(value60.Name124().Name125 * value60.Name124().Name126),
                    Name91.Name127 => value60.Name128().Count,
                    Name91.Name129 =>
                        checked(value60.Name130().Name131 * value60.Name130().Name132),
                    Name91.Name133 => value60.Name134().Count,
                    Name91.Name135 => value60.Name136().Count,
                    Name91.Name137 => value60.Name138().Count,
                    _ => throw new NotSupportedException(
                        $"…1{value60.Name89.Name90}…2")
                };
                    public static void Name27(nint value163, int value164, ulong value165, ulong value166, int value167, Name142 value168, bool value27) { }
                            public static unsafe void Name32(
                    IntPtr value48,
                    int value49,
                    int value50,
                    ulong value51,
                    ulong value52,
                    int value53,
                    Name3 value54)
                {
                    Name83(value48);
                    Name84(value49, nameof(value49));
                    ArgumentOutOfRangeException.ThrowIfNegative(value53);
                    var value55 = value54.Name85 ? Name86(value54) : 0;
                    if (value55 > value53)
                    {
                        throw new ArgumentException(
                            $"…1{value55}…2{value53}…3",
                            nameof(value54));
                    }

                    var value56 = new Name87
                    {
                        Name88 = value54.Name85 && value54.Name89.Name90 == Name91.Name92 &&
                            value54.Name93 == Name94.Name95
                            ? value54.Name96()
                            : 0f,
                        Name97 = value51,
                        Name98 = value52,
                        Name99 = value54.Name85 &&
                            value54.Name89.Name90 == Name91.Name100 &&
                            value54.Name101()
                                ? 1
                                : 0,
                        Name102 = value54.Name85 ? 1 : 0,
                        Name103 = Name104(value54, value55),
                        Name105 = Name106(value54),
                        Name107 = value55,
                        Name108 = value53
                    };
                    if (value54.Name85 && value55 != 0)
                        Name109(value48, value50, value54, value55);
                    *(Name87*)((byte*)value48 + value49) = value56;
                    
                    if (value54.Name85 && value54.Name89.Name90 == Name91.Name92 && value54.Name93 == Name94.Name110)
                        *(double*)((byte*)value48 + value49 + Name111.Name112) = value54.Name113();
                }
                    private static void Name109(nint value169, int value170, Name3 value171, int value172) { }
                    private static int Name104(Name3 value173, int value174) { return default!; }
                    private static int Name106(Name3 value175) { return default!; }
                        private static void Name83(IntPtr value57)
                {
                    if (value57 == IntPtr.Zero)
                        throw new ArgumentException("…1", nameof(value57));
                }
                        private static void Name84(int value58, string value59)
                {
                    if (value58 < 0)
                        throw new ArgumentOutOfRangeException(value59);
                }
                }
                public unsafe readonly partial struct Name3
                {
                    public Name142 Name89 { get; }
                    public bool Name85 { get; }
                    public Name94 Name93 { get; }
                    public float Name96() { return default!; }
                    public double Name113() { return default!; }
                    public Name144 Name116() { return default!; }
                    public Name147 Name121() { return default!; }
                    public bool Name101() { return default!; }
                    public Name145 Name117() { return default!; }
                    public Name148 Name124() { return default!; }
                    public Name149 Name128() { return default!; }
                    public Name146 Name119() { return default!; }
                    public Name150 Name130() { return default!; }
                    public Name151 Name134() { return default!; }
                    public Name152 Name136() { return default!; }
                    public Name153 Name138() { return default!; }
                }
                public enum Name30
                {
                    Name34 = 0,
                    Name31 = 1,
                    Name36 = 2,
                }
                public unsafe partial class Name5
                {
                    public int Name62 { get; init; }
                    public int Name63 { get; init; }
                    public int Name44 { get; init; }
                }
                internal static unsafe partial class Name58
                {
                    public const int Name59 = 1;
                    public const int Name64 = 2;
                    public const int Name66 = 3;
                    internal static bool Name65(int value176) { return default!; }
                    internal static int Name61(int value177, int value178, int value179) { return default!; }
                }
                public unsafe partial class Name6
                {
                    public Name94 Name48 { get; init; }
                }
                public unsafe partial struct Name87
                {
                    public float Name88;
                    public ulong Name97;
                    public ulong Name98;
                    public int Name99;
                    public int Name102;
                    public int Name103;
                    public int Name105;
                    public int Name107;
                    public int Name108;
                }
                public enum Name91
                {
                    Name92 = 1,
                    Name100 = 2,
                    Name114 = 3,
                    Name115 = 4,
                    Name120 = 5,
                    Name127 = 6,
                    Name129 = 7,
                    Name133 = 8,
                    Name135 = 9,
                    Name137 = 10,
                    Name118 = 11,
                }
                public enum Name94
                {
                    Name95 = 0,
                    Name110 = 1,
                }
            }

            """";

        [Fact(DisplayName = "CC-0590")]
        public Task CC0590Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0590",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0590);

        [Fact(DisplayName = "CC-0591")]
        public Task CC0591Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (b8): the stub `return default!` was a value (0) the code below was judged on, and a right shift by a known count now keeps it, so the case carried

                "CC-0591",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0591);

        [Fact(DisplayName = "CC-0592")]
        public Task CC0592Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0592",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0592);

        [Fact(DisplayName = "CC-0593")]
        public Task CC0593Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0593",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0593);

        [Fact(DisplayName = "CC-0594")]
        public Task CC0594Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0594",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0594);

        [Fact(DisplayName = "CC-0595")]
        public Task CC0595Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0595",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0595);

        [Fact(DisplayName = "CC-0596")]
        public Task CC0596Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0596",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0596);

        [Fact(DisplayName = "CC-0597")]
        public Task CC0597Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0597",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0597);

        [Fact(DisplayName = "CC-0598")]
        public Task CC0598Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0598",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0598);

        [Fact(DisplayName = "CC-0599")]
        public Task CC0599Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0599",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0599);

        [Fact(DisplayName = "CC-0600")]
        public Task CC0600Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0600",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0600);

        [Fact(DisplayName = "CC-0601")]
        public Task CC0601Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0601",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentClamp,
                Source0601);

        [Fact(DisplayName = "CC-0602")]
        public Task CC0602Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0602",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0602);

        [Fact(DisplayName = "CC-0603")]
        public Task CC0603Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0603",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0603);

        [Fact(DisplayName = "CC-0604")]
        public Task CC0604Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0604",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0604);

        [Fact(DisplayName = "CC-0605")]
        public Task CC0605Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0605",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0605);

        [Fact(DisplayName = "CC-0606")]
        public Task CC0606Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0606",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0606);

        [Fact(DisplayName = "CC-0607")]
        public Task CC0607Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0607",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0607);

        [Fact(DisplayName = "CC-0608")]
        public Task CC0608Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0608",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0608);

        [Fact(DisplayName = "CC-0609")]
        public Task CC0609Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0609",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0609);

        [Fact(DisplayName = "CC-0610")]
        public Task CC0610Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0610",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0610);

        [Fact(DisplayName = "CC-0611")]
        public Task CC0611Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0611",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0611);

        [Fact(DisplayName = "CC-0612")]
        public Task CC0612Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0612",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0612);

        [Fact(DisplayName = "CC-0613")]
        public Task CC0613Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0613",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0613);

        [Fact(DisplayName = "CC-0614")]
        public Task CC0614Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0614",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0614);

        [Fact(DisplayName = "CC-0615")]
        public Task CC0615Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0615",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0615);

        [Fact(DisplayName = "CC-0616")]
        public Task CC0616Async() =>
            // 21 Dec 2026 (Overwatch ruling): removing guard reaches negative index on short slice; re-expected InfoOnlyClass3.
            CanonicalCaseHarness.VerifyAsync(
                "CC-0616",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0616);

        [Fact(DisplayName = "CC-0617")]
        public Task CC0617Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0617",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0617);

        [Fact(DisplayName = "CC-0618")]
        public Task CC0618Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0618",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0618);

        [Fact(DisplayName = "CC-0619")]
        public Task CC0619Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0619",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0619);

        [Fact(DisplayName = "CC-0620")]
        public Task CC0620Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0620",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0620);

        [Fact(DisplayName = "CC-0621")]
        public Task CC0621Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0621",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0621);

        [Fact(DisplayName = "CC-0622")]
        public Task CC0622Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0622",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0622);

        [Fact(DisplayName = "CC-0623")]
        public Task CC0623Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0623",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0623);

        [Fact(DisplayName = "CC-0624")]
        public Task CC0624Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0624",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0624);

        [Fact(DisplayName = "CC-0625")]
        public Task CC0625Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0625",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0625);

        [Fact(DisplayName = "CC-0626")]
        public Task CC0626Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0626",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0626);

        [Fact(DisplayName = "CC-0627")]
        public Task CC0627Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0627",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0627);

        [Fact(DisplayName = "CC-0628")]
        public Task CC0628Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0628",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0628);

        [Fact(DisplayName = "CC-0629")]
        public Task CC0629Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0629",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0629);

        [Fact(DisplayName = "CC-0630")]
        public Task CC0630Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0630",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0630);

        [Fact(DisplayName = "CC-0631")]
        public Task CC0631Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0631",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0631);

        [Fact(DisplayName = "CC-0632")]
        public Task CC0632Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0632",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0632);

        [Fact(DisplayName = "CC-0633")]
        public Task CC0633Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0633",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0633);

        [Fact(DisplayName = "CC-0634")]
        public Task CC0634Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0634",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0634);

        [Fact(DisplayName = "CC-0635")]
        public Task CC0635Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0635",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0635);

        [Fact(DisplayName = "CC-0636")]
        public Task CC0636Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0636",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0636);

        [Fact(DisplayName = "CC-0637")]
        public Task CC0637Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0637",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0637);

        [Fact(DisplayName = "CC-0638")]
        public Task CC0638Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0638",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0638);

        [Fact(DisplayName = "CC-0639")]
        public Task CC0639Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0639",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0639);
    }
}
