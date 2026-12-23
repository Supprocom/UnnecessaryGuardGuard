using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch15Tests
    {
        private const string Source0640 =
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
            namespace CanonicalCase_0640
            {
                public unsafe partial class Name1
                {
                    internal Name1(global::System.Collections.Generic.IReadOnlyDictionary<string, Name3> value17, global::System.Collections.Generic.IReadOnlyDictionary<string, long> value18, Name32 value19, Name35? value20) { }
                }
                public unsafe partial class Name2
                {
                    private readonly Name2.Name37[] Name19 = default!;
                    internal Name2.Name37[] Name10 { get; }
                    internal global::System.Collections.Generic.IReadOnlyList<int[]> Name11 { get; }
                        internal Name3[] Name9(IReadOnlyDictionary<string, Name3> value12)
                {
                    ArgumentNullException.ThrowIfNull(value12);
                    var value13 = new Name3[Name19.Length];
                    for (var value14 = 0; value14 < Name19.Length; value14++)
                    {
                        var value15 = Name19[value14];
                        switch (value15.Name20)
                        {
                            case Name21.Name22.Name23:
                                if (!value12.TryGetValue(value15.Name24!, out var value16))
                                    throw new KeyNotFoundException($"…1{value15.Name24}…2");
                                if (!value15.Name25.Name26(value16.Name27))
                                    throw new InvalidOperationException(
                                        $"…3{value15.Name24}…4{value15.Name25}…5{value16.Name27}…6");
                                value13[value14] = value16;
                                break;
                            case Name21.Name22.Name28:
                                value13[value14] = value15.Name29;
                                break;
                            case Name21.Name22.Name30:
                                break;
                            default:
                                throw new InvalidOperationException("…7");
                        }
                    }
                    return value13;
                }
                    internal global::System.Collections.Generic.Dictionary<string, Name3> Name17(Name3[] value21) { return default!; }
                    internal unsafe partial class Name37
                    {
                        public Name21.Name22 Name20 { get; }
                        public Name36 Name25 { get; }
                        public string? Name24 { get; }
                        public Name3 Name29 { get; }
                        public Name34? Name15 { get; }
                    }
                }
                public unsafe partial class Name21
                {
                    internal enum Name22
                    {
                        Name23 = 0,
                        Name28 = 1,
                        Name30 = 2,
                    }
                }
                public unsafe readonly partial struct Name3
                {
                    public Name36 Name27 { get; }
                }
                public unsafe partial class Name31
                {
            // BEGIN_CITED
                    public Name1 Name18(
                    Name2 value1,
                    IReadOnlyDictionary<string, Name3> value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    ArgumentNullException.ThrowIfNull(value2);

                    
                    Name4.Name5(value1, Name6.Name7);
                    Name4.Name8(value2.Values, Name6.Name7);
                    var value3 = value1.Name9(value2);
                    var value4 = new long[value1.Name10.Length];
                    foreach (var value5 in value1.Name11)
                    {
                        if (value5.Length == 1 || Name12 == 1)   // <- MUST-NOT-FIRE here
                        {
                            foreach (var value6 in value5)
                                Name13(value1.Name10[value6], value3, value6, value4);
                            continue;
                        }

                        Parallel.For(
                            0,
                            value5.Length,
                            Name14,
                            value7 =>
                            {
                                var value8 = value5[value7];
                                Name13(value1.Name10[value8], value3, value8, value4);
                            });
                    }

                    var value9 = new Dictionary<string, long>(StringComparer.Ordinal);
                    for (var value10 = 0; value10 < value4.Length; value10++)
                    {
                        if (value4[value10] != 0)
                        {
                            var value11 = value1.Name10[value10].Name15!.Name16;
                            value9[value11] = value9.GetValueOrDefault(value11) + value4[value10];
                        }
                    }

                    return new Name1(value1.Name17(value3), value9, Name6.Name7, null);
                }
            // END_CITED
                    private readonly global::System.Threading.Tasks.ParallelOptions Name14;
                    private readonly Name33 Name6 = default!;
                    public Name31(int value141 = -1)
                    {
                        if (value141 == 0 || value141 < -1)
                            throw new ArgumentOutOfRangeException(nameof(value141));

                        Name12 = value141;
                        Name14 = new global::System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = value141 };
                    }

                    public int Name12 { get; }
                    private void Name13(Name2.Name37 value22, Name3[] value23, int value24, long[] value25) { }
                }
                public enum Name32
                {
                    Name38 = 0,
                    Name39 = 1,
                }
                public unsafe partial class Name33
                {
                    public Name32 Name7 { get; init; }
                }
                public unsafe partial class Name34
                {
                    public string Name16 { get; }
                }
                public enum Name35
                {
                    Name40 = 0,
                    Name41 = 1,
                }
                public unsafe readonly partial record struct Name36
                {
                    public bool Name26(Name36 value26) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    internal static void Name5(Name2 value27, Name32 value28) { }
                    internal static void Name8(global::System.Collections.Generic.IEnumerable<Name3> value29, Name32 value30) { }
                }
            }

            """";

        private const string Source0641 =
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
            namespace CanonicalCase_0641
            {
                public unsafe readonly partial struct Name1
                {
                    public Name24 Name12 { get; }
                    public static Name1 Name18(float value16, Name11 value17 = default) { return default!; }
                    public Name10 Name16() { return default!; }
                }
                public unsafe partial class Name10 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value18] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name11
                {
                }
                public enum Name14
                {
                    Name25 = 1,
                    Name26 = 2,
                    Name27 = 3,
                    Name15 = 4,
                    Name28 = 5,
                    Name29 = 6,
                    Name30 = 7,
                    Name31 = 8,
                    Name32 = 9,
                    Name33 = 10,
                    Name34 = 11,
                }
                internal unsafe partial class Name2
                {
                    internal Name6 Name5 { get; }
                }
                internal unsafe partial class Name21
                {
            // BEGIN_CITED
                
                
                
                private void Name20(
                    IReadOnlyList<Name1> value1,
                    int value2,
                    float value3,
                    float[]? value4,
                    bool[]? value5,
                    Name2 value6)
                {
                    
                    if (value2 > 0 && (Name3.Name4 is null || ReferenceEquals(value6.Name5, Name6.Name7)) && Name8(value1, value2, value3, value4, value5))   // <- MUST-NOT-FIRE here
                        return;

                    var value7 = new Name1[Name3.Name9];
                    var value8 = new Name10?[Name3.Name9];
                    var value9 = new Name11[Name3.Name9];
                    for (var value10 = 0; value10 < Name3.Name9; value10++)
                    {
                        if (value1[value10].Name12.Name13 == Name14.Name15)
                        {
                            value8[value10] = value1[value10].Name16();
                            value9[value10] = value1[value10].Name12.Name17;
                        }
                        else
                        {
                            value7[value10] = value1[value10];
                        }
                    }

                    for (var value11 = 0; value11 < value2; value11++)
                    {
                        for (var value12 = 0; value12 < value8.Length; value12++)
                        {
                            if (value8[value12] is { } value13)
                                value7[value12] = Name1.Name18(value13[value11], value9[value12]);
                        }
                        var value15 = Name19(value7, out var value14, value6);
                        if (value5 is not null)
                            value5[value11] = value15;
                        if (value4 is not null)
                            value4[value11] = value15 ? value14 : value3;
                    }
                }
            // END_CITED
                    private readonly Name22 Name3 = default!;
                    private bool Name8(global::System.Collections.Generic.IReadOnlyList<Name1> value19, int value20, float value21, float[]? value22, bool[]? value23) { return default!; }
                    internal bool Name19(Name1[] value24, scoped out float value25, Name2 value26) { value25 = default!; return default!; }
                }
                public unsafe partial class Name22
                {
                    internal Name23? Name4 { get; set; }
                    public int Name9 { get; }
                }
                internal unsafe delegate Name1 Name23(global::System.Collections.Generic.IReadOnlyList<Name1> value27, Name2 value28);
                public unsafe readonly partial record struct Name24
                {
                    public Name14 Name13 { get; init; }
                    public Name11 Name17 { get; init; }
                }
                public unsafe partial class Name6
                {
                    public static Name6 Name7 { get; }
                }
            }

            """";

        private const string Source0642 =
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
            namespace CanonicalCase_0642
            {
                internal static unsafe partial class Name4
                {
                    public static float Name6(float value37) { return default!; }
                    public static float Name5(float value38, float value39) { return default!; }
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
                    if (value11 <= Name1)   // <- MUST-NOT-FIRE here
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
                    internal static bool Name2(global::System.ReadOnlySpan<float> value40, global::System.ReadOnlySpan<bool> value41, global::System.ReadOnlySpan<float> value42, int value43, int value44, int value45, scoped out float value46) { value46 = default!; return default!; }
                    private const int Name1 = 8;
                    private const float Name3 = 4.9303807E-32f;
                    private const float Name7 = 16777216f;
                }
            }

            """";

        private const string Source0643 =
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
            namespace CanonicalCase_0643
            {
                internal static unsafe partial class Name1
                {
                    public static int Name3(int value48, int value49) => Math.Min(value48, value49);
                    public static int Name2(int value50, int value51) => Math.Max(value50, value51);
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
                    if (value11 > value12)   // <- MUST-NOT-FIRE here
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
                            if (value15 == value25)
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

        private const string Source0644 =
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
            namespace CanonicalCase_0644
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
                    if (Name4.Name5 && value12 - value11 + 1 >= Name4.Name6)   // <- MUST-NOT-FIRE here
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
                            if (value15 == value25)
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

        private const string Source0645 =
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
            namespace CanonicalCase_0645
            {
                public unsafe readonly partial struct Name1
                {
                    public Name35 Name14 { get; }
                    public bool Name26 { get; }
                    internal static Name1 Name19(float[] value24, Name36 value25, bool value26) { return default!; }
                    internal static Name1 Name22(bool[] value27, bool value28) { return default!; }
                    public float Name30() { return default!; }
                    public Name11 Name18() { return default!; }
                    public Name12 Name21() { return default!; }
                }
                public unsafe partial class Name11 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value29] { get => default!; }
                    internal global::System.ReadOnlySpan<float> Name23 { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name12 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value30] { get => default!; }
                    internal global::System.ReadOnlySpan<bool> Name24 { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public enum Name16
                {
                    Name37 = 1,
                    Name38 = 2,
                    Name39 = 3,
                    Name17 = 4,
                    Name40 = 5,
                    Name41 = 6,
                    Name42 = 7,
                    Name43 = 8,
                    Name44 = 9,
                    Name45 = 10,
                    Name46 = 11,
                }
                internal unsafe partial class Name2
                {
                    internal object? Name5(Name33 value31, global::System.Collections.Generic.IReadOnlyList<Name1> value32) { return default!; }
                }
                internal enum Name28
                {
                    Name29 = 0,
                    Name47 = 1,
                }
                internal unsafe partial class Name32
                {
            // BEGIN_CITED
                
                
                
                private void Name31(
                    IReadOnlyList<Name1> value1,
                    int value2,
                    int value3,
                    float value4,
                    float[]? value5,
                    bool[]? value6,
                    Name2? value7)
                {
                    if (Name3 is not null)
                    {
                        var value8 = value7 is null ? Name3.Name4(value1) : value7.Name5(Name3, value1);
                        Name3.Name6(value8, value1, value2, value3, value4, value5, value6);
                        return;
                    }

                    if (Name7 && Name8(value1, value2, value3, value4, value5, value6))   // <- MUST-NOT-FIRE here
                        return;

                    var value9 = new Name1[Name9.Name10];
                    var value10 = new Name11?[Name9.Name10];
                    var value11 = new Name12?[Name9.Name10];
                    var value12 = new float[]?[Name9.Name10];
                    var value13 = new bool[]?[Name9.Name10];
                    for (var value14 = 0; value14 < Name9.Name10; value14++)
                    {
                        if (!Name13[value14])
                        {
                            value9[value14] = value1[value14];
                        }
                        else if (value1[value14].Name14.Name15 == Name16.Name17)
                        {
                            value10[value14] = value1[value14].Name18();
                            var value15 = new float[value3];
                            value12[value14] = value15;
                            value9[value14] = Name1.Name19(value15, value1[value14].Name14.Name20, true);
                        }
                        else
                        {
                            value11[value14] = value1[value14].Name21();
                            var value16 = new bool[value3];
                            value13[value14] = value16;
                            value9[value14] = Name1.Name22(value16, true);
                        }
                    }

                    if (value5 is not null)
                        for (var value17 = 0; value17 < value3 - 1; value17++)
                            value5[value17] = value4;
                    for (var value18 = value3 - 1; value18 < value2; value18++)
                    {
                        var value19 = value18 - value3 + 1;
                        for (var value20 = 0; value20 < Name9.Name10; value20++)
                        {
                            if (value10[value20] is { } value21)
                                value21.Name23.Slice(value19, value3).CopyTo(value12[value20]);
                            else if (value11[value20] is { } value22)
                                value22.Name24.Slice(value19, value3).CopyTo(value13[value20]);
                        }
                        var value23 = Name9.Name25(value9);
                        if (value6 is not null)
                            value6[value18] = value23.Name26;
                        if (value5 is not null)
                        {
                            value5[value18] = !value23.Name26
                                ? value4
                                : Name27 == Name28.Name29
                                    ? value23.Name30()
                                    : value23.Name18()[value3 - 1];
                        }
                    }
                }
            // END_CITED
                    private readonly Name34 Name9 = default!;
                    private readonly Name28 Name27;
                    private readonly bool[] Name13 = default!;
                    private readonly Name33? Name3 = default!;
                    private readonly bool Name7;
                    private bool Name8(global::System.Collections.Generic.IReadOnlyList<Name1> value33, int value34, int value35, float value36, global::System.Span<float> value37, global::System.Span<bool> value38) { return default!; }
                }
                internal abstract unsafe partial class Name33
                {
                    internal virtual object? Name4(global::System.Collections.Generic.IReadOnlyList<Name1> value39) { return default!; }
                    internal abstract void Name6(object? value40, global::System.Collections.Generic.IReadOnlyList<Name1> value41, int value42, int value43, float value44, global::System.Span<float> value45, global::System.Span<bool> value46);
                }
                public unsafe partial class Name34
                {
                    public int Name10 { get; }
                    public Name1 Name25(params Name1[] value47) { return default!; }
                }
                public unsafe readonly partial record struct Name35
                {
                    public Name16 Name15 { get; init; }
                    public Name36 Name20 { get; init; }
                }
                public unsafe readonly partial record struct Name36
                {
                }
            }

            """";

        private const string Source0646 =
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
            namespace CanonicalCase_0646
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
                    if (value3 == 1)   // <- MUST-FIRE here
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
                        if (value17 < value3 - 1)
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

        private const string Source0647 =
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
            namespace CanonicalCase_0647
            {
                internal static unsafe partial class Name1
                {

                    public static float Name2(float value9, float value10)
                    {
                        if (OpaqueStub.Value<bool>())
                            return Name23(value9) || Name23(value10) ? Name24(0x7fc0_0000u) : MathF.Min(value9, value10);
                        return Name22(value9, value10);
                    }
                    

                    public static bool Name23(float value) => OpaqueStub.Value<bool>() ? float.IsNaN(value) : Name25(value);
                    

                    public static float Name22(float value9, float value10)
                    {
                        if (Name25(value9) || Name25(value10))
                            return Name24(0x7fc0_0000u);
                        return Name26(value9) <= Name26(value10) ? value9 : value10;
                    }
                    

                    public static bool Name25(float value) => ((uint)System.BitConverter.SingleToInt32Bits(value) & 0x7fff_ffffu) > 0x7f80_0000u;
                    public static float Name24(uint bits) => System.BitConverter.Int32BitsToSingle((int)bits);
                    public static int Name26(float value)
                    {
                        var bits = System.BitConverter.SingleToInt32Bits(value);
                        return bits >= 0 ? bits : bits ^ 0x7fff_ffff;
                    }
                    
                    internal static class OpaqueStub { internal static extern T Value<T>(); }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                internal static float Name4(long value1, int value2)
                {
                    if (value2 < 0 || value2 > value1)
                        return 0f;
                    value2 = (int)Name1.Name2(value2, value1 - value2);
                    if (value2 >= 600)
                        return float.PositiveInfinity;
                    var value3 = 1f;
                    for (var value4 = 1; value4 <= value2; value4++)
                    {
                        value3 = value3 * (float)(value1 - value2 + value4) / value4;
                        
                        if (float.IsInfinity(value3))   // <- MUST-FIRE here
                            break;
                    }

                    if (float.IsPositiveInfinity(value3))
                        return Name3(value1, value2);
                    return value3;
                }
            // END_CITED
                            internal static float Name3(long value5, int value6)
                {
                    var value7 = 1f;
                    for (var value8 = 1; value8 <= value6; value8++)
                        value7 = value7 * ((float)(value5 - value6 + value8) / value8);
                    return value7;
                }
                }
            }

            """";

        private const string Source0648 =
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
            namespace CanonicalCase_0648
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(uint value9) { return default!; }
                    public static int Name5(uint value10) { return default!; }
                }
                public static unsafe partial class Name3
                {
                    public static float Name4(int value11) { return default!; }
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                    public static float[] Name6(IReadOnlyList<float> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = Name1.Name2((uint)value1.Count);
                    var value3 = new float[value2];
                    var value4 = Name3.Name4(value2);
                    for (var value5 = 0; value5 < value2; value5++)
                    {
                        for (var value6 = 0; value6 < value1.Count; value6++)
                        {
                            if ((value6 & (1 << value5)) != 0)   // <- MUST-NOT-FIRE here
                                continue;
                            var value7 = Name1.Name5((uint)value6);
                            var value8 = Name3.Name4(value7) * Name3.Name4(value2 - value7 - 1) / value4;
                            value3[value5] += value8 * (value1[value6 | (1 << value5)] - value1[value6]);
                        }
                    }

                    return value3;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0649 =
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
            namespace CanonicalCase_0649
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value20, int value21, float value22) { }
                }
                public static unsafe partial class Name15
                {
            // BEGIN_CITED
                
                internal static Name1[] Name14(IReadOnlyList<Name2> value1)
                {
                    var value2 = new List<(int Name3, int Name4)>();
                    for (var value3 = 0; value3 < value1.Count; value3++)
                    {
                        for (var value4 = value3 + 1; value4 < value1.Count; value4++)
                        {
                            for (var value5 = value4 + 1; value5 < value1.Count; value5++)
                            {
                                if (!Name5(value1[value3], value1[value4], value1[value5], out var value6, out var value7))   // <- MUST-NOT-FIRE here
                                    continue;
                                var value8 = true;
                                for (var value9 = 0; value9 < value1.Count; value9++)
                                {
                                    if (value9 == value3 || value9 == value4 || value9 == value5)
                                        continue;
                                    var value10 = value1[value9].Name6 - value6.Name6;
                                    var value11 = value1[value9].Name7 - value6.Name7;
                                    if (value10 * value10 + value11 * value11 < value7)
                                    {
                                        value8 = false;
                                        break;
                                    }
                                }

                                if (!value8)
                                    continue;
                                Name8(value2, value3, value4);
                                Name8(value2, value3, value5);
                                Name8(value2, value4, value5);
                            }
                        }
                    }

                    if (value2.Count == 0 && value1.Count > 1)
                    {
                        var value12 = Name9.Name10(value1, Name11);
                        for (var value13 = 1; value13 < value12.Length; value13++)
                            Name8(value2, value12[value13 - 1], value12[value13]);
                    }

                    var value16 = Name9.Name12(
                        value2,
                        (value14, value15) => value14.Name3 != value15.Name3
                            ? value14.Name3.CompareTo(value15.Name3)
                            : value14.Name4.CompareTo(value15.Name4));
                    var value17 = new Name1[value16.Length];
                    for (var value18 = 0; value18 < value17.Length; value18++)
                    {
                        var value19 = value16[value18];
                        value17[value18] = new Name1(
                            value19.Name3,
                            value19.Name4,
                            Name13(value1[value19.Name3], value1[value19.Name4]));
                    }
                    return value17;
                }
            // END_CITED
                    private static int Name11(Name2 value23, Name2 value24) { return default!; }
                    private static void Name8(global::System.Collections.Generic.List<(int Name3, int Name4)> value25, int value26, int value27) { }
                    public static float Name13(Name2 value28, Name2 value29) { return default!; }
                    private static bool Name5(Name2 value30, Name2 value31, Name2 value32, scoped out Name2 value33, scoped out float value34) { value33 = default!; value34 = default!; return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public float Name6 { get; init; }
                    public float Name7 { get; init; }
                }
                internal static unsafe partial class Name9
                {
                    public static TParam1[] Name12<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value35, global::System.Comparison<TParam1> value36) { return default!; }
                    public static int[] Name10<TParam2>(global::System.Collections.Generic.IReadOnlyList<TParam2> value37, global::System.Comparison<TParam2> value38) { return default!; }
                }
            }

            """";

        private const string Source0650 =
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
            namespace CanonicalCase_0650
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(int value20, int value21, float value22) { }
                }
                public static unsafe partial class Name15
                {
            // BEGIN_CITED
                
                internal static Name1[] Name14(IReadOnlyList<Name2> value1)
                {
                    var value2 = new List<(int Name3, int Name4)>();
                    for (var value3 = 0; value3 < value1.Count; value3++)
                    {
                        for (var value4 = value3 + 1; value4 < value1.Count; value4++)
                        {
                            for (var value5 = value4 + 1; value5 < value1.Count; value5++)
                            {
                                if (!Name5(value1[value3], value1[value4], value1[value5], out var value6, out var value7))
                                    continue;
                                var value8 = true;
                                for (var value9 = 0; value9 < value1.Count; value9++)
                                {
                                    if (value9 == value3 || value9 == value4 || value9 == value5)   // <- MUST-NOT-FIRE here
                                        continue;
                                    var value10 = value1[value9].Name6 - value6.Name6;
                                    var value11 = value1[value9].Name7 - value6.Name7;
                                    if (value10 * value10 + value11 * value11 < value7)
                                    {
                                        value8 = false;
                                        break;
                                    }
                                }

                                if (!value8)
                                    continue;
                                Name8(value2, value3, value4);
                                Name8(value2, value3, value5);
                                Name8(value2, value4, value5);
                            }
                        }
                    }

                    if (value2.Count == 0 && value1.Count > 1)
                    {
                        var value12 = Name9.Name10(value1, Name11);
                        for (var value13 = 1; value13 < value12.Length; value13++)
                            Name8(value2, value12[value13 - 1], value12[value13]);
                    }

                    var value16 = Name9.Name12(
                        value2,
                        (value14, value15) => value14.Name3 != value15.Name3
                            ? value14.Name3.CompareTo(value15.Name3)
                            : value14.Name4.CompareTo(value15.Name4));
                    var value17 = new Name1[value16.Length];
                    for (var value18 = 0; value18 < value17.Length; value18++)
                    {
                        var value19 = value16[value18];
                        value17[value18] = new Name1(
                            value19.Name3,
                            value19.Name4,
                            Name13(value1[value19.Name3], value1[value19.Name4]));
                    }
                    return value17;
                }
            // END_CITED
                    private static int Name11(Name2 value23, Name2 value24) { return default!; }
                    private static void Name8(global::System.Collections.Generic.List<(int Name3, int Name4)> value25, int value26, int value27) { }
                    public static float Name13(Name2 value28, Name2 value29) { return default!; }
                    private static bool Name5(Name2 value30, Name2 value31, Name2 value32, scoped out Name2 value33, scoped out float value34) { value33 = default!; value34 = default!; return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public float Name6 { get; init; }
                    public float Name7 { get; init; }
                }
                internal static unsafe partial class Name9
                {
                    public static TParam1[] Name12<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value35, global::System.Comparison<TParam1> value36) { return default!; }
                    public static int[] Name10<TParam2>(global::System.Collections.Generic.IReadOnlyList<TParam2> value37, global::System.Comparison<TParam2> value38) { return default!; }
                }
            }

            """";

        private const string Source0651 =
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
            namespace CanonicalCase_0651
            {
                internal static unsafe partial class Name3
                {
                    public static int Name4(int value7, int value8) { return default!; }
                    public static int Name5(int value9, int value10) { return default!; }
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                private static void Name6(List<(int Name1, int Name2)> value1, int value2, int value3)
                {
                    var value4 = Name3.Name4(value2, value3);
                    var value5 = Name3.Name5(value2, value3);
                    for (var value6 = 0; value6 < value1.Count; value6++)
                        if (value1[value6].Name1 == value4 && value1[value6].Name2 == value5)   // <- MUST-NOT-FIRE here
                            return;
                    value1.Add((value4, value5));
                }
            // END_CITED
                }
            }

            """";

        private const string Source0652 =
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
            namespace CanonicalCase_0652
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(float value14, float value15) { }
                    public float Name4 { get; init; }
                    public float Name5 { get; init; }
                }
                internal static unsafe partial class Name2
                {
                    public static float Name3 { get; }
                    public static int Name7(int value16, int value17) { return default!; }
                    public static bool Name6(float value18) { return default!; }
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                    public static float Name8(IReadOnlyList<Name1> value1, Name1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (value1.Count == 0)
                        return Name2.Name3;
                    var value3 = 0;
                    var value4 = new List<Name1>(value1.Count);
                    for (var value5 = 0; value5 < value1.Count; value5++)
                    {
                        var value6 = value1[value5].Name4 - value2.Name4;
                        var value7 = value1[value5].Name5 - value2.Name5;
                        if (value6 == 0f && value7 == 0f)   // <- MUST-NOT-FIRE here
                        {
                            value3++;
                            continue;
                        }

                        value4.Add(new Name1(value6, value7));
                    }

                    if (value4.Count == 0)
                        return 1f;
                    var value8 = 0;
                    for (var value9 = 0; value9 < value4.Count; value9++)
                    {
                        var value10 = 0;
                        for (var value11 = 0; value11 < value4.Count; value11++)
                        {
                            var value12 = value4[value9].Name4 * value4[value11].Name5 - value4[value9].Name5 * value4[value11].Name4;
                            var value13 = value4[value9].Name4 * value4[value11].Name4 + value4[value9].Name5 * value4[value11].Name5;
                            
                            if (Name2.Name6(value12) || Name2.Name6(value13))
                                return Name2.Name3;
                            if (value12 > 0f || value12 == 0f && value13 > 0f)
                                value10++;
                        }

                        value8 = Name2.Name7(value8, value10);
                    }

                    return (float)(value3 + value4.Count - value8) / value1.Count;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0653 =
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
            namespace CanonicalCase_0653
            {
                public unsafe readonly partial record struct Name1
                {
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                    public static float Name10(IReadOnlyList<Name1> value1, Name1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value3 = 0;
                    var value4 = 0;
                    for (var value5 = 0; value5 < value1.Count; value5++)
                    {
                        for (var value6 = value5 + 1; value6 < value1.Count; value6++)
                        {
                            for (var value7 = value6 + 1; value7 < value1.Count; value7++)
                            {
                                value4++;
                                
                                
                                if (Name2.Name3(value1[value5], value1[value6], value1[value7]) == 0f)   // <- MUST-NOT-FIRE here
                                    continue;
                                var value8 = Name2.Name4(value2, value1[value5], value1[value6], value1[value7]);
                                if (!Name5.Name6(value8, Name7.Name8))
                                    return Name7.Name9;
                                if (Name5.Name6(value8, value9 => value9 >= 0f && value9 <= 1f))
                                    value3++;
                            }
                        }
                    }

                    return (float)value3 / value4;
                }
            // END_CITED
                }
                public static unsafe partial class Name2
                {
                    public static float[] Name4(Name1 value10, Name1 value11, Name1 value12, Name1 value13) { return default!; }
                    internal static float Name3(Name1 value14, Name1 value15, Name1 value16) { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    public static bool Name6<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value17, global::System.Func<TParam1, bool> value18) { return default!; }
                }
                internal static unsafe partial class Name7
                {
                    public static float Name9 { get; }
                    public static bool Name8(float value19) { return default!; }
                }
            }

            """";

        private const string Source0654 =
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
            namespace CanonicalCase_0654
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name6 { get; init; }
                    public int Name7 { get; init; }
                    public float Name5 { get; init; }
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                
                
                internal static List<Name1> Name9(int value1, IReadOnlyList<Name1> value2)
                {
                    var value3 = Name2.Name3(value1);
                    var value4 = new byte[value1];
                    var value5 = new List<Name1>();
                    var value8 = Name2.Name4(
                        value2,
                        (value6, value7) =>
                        {
                            if (value6.Name5 < value7.Name5)
                                return -1;
                            if (value6.Name5 > value7.Name5)
                                return 1;
                            if (value6.Name6 != value7.Name6)
                                return value6.Name6.CompareTo(value7.Name6);
                            return value6.Name7.CompareTo(value7.Name7);
                        });
                    for (var value9 = 0; value9 < value8.Length; value9++)
                    {
                        var value10 = value8[value9];
                        var value11 = Name8(value3, value10.Name6);
                        var value12 = Name8(value3, value10.Name7);
                        if (value11 == value12)   // <- MUST-NOT-FIRE here
                            continue;
                        if (value4[value11] < value4[value12])
                            value3[value11] = value12;
                        else if (value4[value11] > value4[value12])
                            value3[value12] = value11;
                        else
                        {
                            value3[value12] = value11;
                            value4[value11]++;
                        }

                        value5.Add(value10);
                    }

                    return value5;
                }
            // END_CITED
                    private static int Name8(int[] value13, int value14) { return default!; }
                }
                internal static unsafe partial class Name2
                {
                    public static int[] Name3(int value15) { return default!; }
                    public static TParam1[] Name4<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value16, global::System.Comparison<TParam1> value17) { return default!; }
                }
            }

            """";

        private const string Source0655 =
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
            namespace CanonicalCase_0655
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name13>
                {
                    public int Name6 { get; }
                    public int Count { get; }
                    public Name13 this[int value11] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name13> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                    public static float[] Name11(Name1 value1, int value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value3 = Name2.Name3(Name4.Name5, value1.Name6);
                    var value4 = new bool[value1.Name6];
                    value3[value2] = 0f;
                    for (var value5 = 0; value5 < value1.Name6; value5++)
                    {
                        var value6 = -1;
                        var value7 = Name4.Name5;
                        for (var value8 = 0; value8 < value1.Name6; value8++)
                        {
                            if (!value4[value8] && value3[value8] < value7)
                            {
                                value7 = value3[value8];
                                value6 = value8;
                            }
                        }

                        if (value6 < 0)   // <- MUST-NOT-FIRE here
                            break;
                        value4[value6] = true;
                        foreach (var value9 in value1)
                        {
                            var value10 = value9.Name7 == value6 ? value9.Name8 : value9.Name8 == value6 ? value9.Name7 : -1;
                            if (value10 < 0)
                                continue;
                            value3[value10] = Name4.Name9(value3[value10], value3[value6] + value9.Name10);
                        }
                    }

                    return value3;
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name13
                {
                    public int Name7 { get; init; }
                    public int Name8 { get; init; }
                    public float Name10 { get; init; }
                }
                internal static unsafe partial class Name2
                {
                    public static TParam1[] Name3<TParam1>(TParam1 value12, int value13) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static float Name5 { get; }
                    public static float Name9(float value14, float value15) { return default!; }
                }
            }

            """";

        private const string Source0656 =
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
            namespace CanonicalCase_0656
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name13>
                {
                    public int Name6 { get; }
                    public int Count { get; }
                    public Name13 this[int value11] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name13> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                    public static float[] Name11(Name1 value1, int value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value3 = Name2.Name3(Name4.Name5, value1.Name6);
                    var value4 = new bool[value1.Name6];
                    value3[value2] = 0f;
                    for (var value5 = 0; value5 < value1.Name6; value5++)
                    {
                        var value6 = -1;
                        var value7 = Name4.Name5;
                        for (var value8 = 0; value8 < value1.Name6; value8++)
                        {
                            if (!value4[value8] && value3[value8] < value7)
                            {
                                value7 = value3[value8];
                                value6 = value8;
                            }
                        }

                        if (value6 < 0)
                            break;
                        value4[value6] = true;
                        foreach (var value9 in value1)
                        {
                            var value10 = value9.Name7 == value6 ? value9.Name8 : value9.Name8 == value6 ? value9.Name7 : -1;
                            if (value10 < 0)   // <- MUST-NOT-FIRE here
                                continue;
                            value3[value10] = Name4.Name9(value3[value10], value3[value6] + value9.Name10);
                        }
                    }

                    return value3;
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name13
                {
                    public int Name7 { get; init; }
                    public int Name8 { get; init; }
                    public float Name10 { get; init; }
                }
                internal static unsafe partial class Name2
                {
                    public static TParam1[] Name3<TParam1>(TParam1 value12, int value13) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static float Name5 { get; }
                    public static float Name9(float value14, float value15) { return default!; }
                }
            }

            """";

        private const string Source0657 =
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
            namespace CanonicalCase_0657
            {
                public unsafe partial class Name1
                {
                    public int Name3 { get; }
                    public int Name4 { get; }
                    public float[] Name2() { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    public static float Name6(float value11) { return default!; }
                }
                public static unsafe partial class Name9
                {
            // BEGIN_CITED
                    public static int Name8(Name1 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = value1.Name2();
                    var value3 = 0;
                    var value4 = 0;
                    while (value3 < value1.Name3 && value4 < value1.Name4)
                    {
                        var value5 = value3;
                        for (var value6 = value3 + 1; value6 < value1.Name3; value6++)
                            if (Name5.Name6(value2[value6 * value1.Name4 + value4]) > Name5.Name6(value2[value5 * value1.Name4 + value4]))
                                value5 = value6;
                        if (value2[value5 * value1.Name4 + value4] == 0f)   // <- MUST-NOT-FIRE here
                        {
                            value4++;
                            continue;
                        }

                        Name7(value2, value1.Name4, value3, value5);
                        var value7 = value2[value3 * value1.Name4 + value4];
                        for (var value8 = value3 + 1; value8 < value1.Name3; value8++)
                        {
                            var value9 = value2[value8 * value1.Name4 + value4] / value7;
                            for (var value10 = value4; value10 < value1.Name4; value10++)
                                value2[value8 * value1.Name4 + value10] -= value9 * value2[value3 * value1.Name4 + value10];
                        }

                        value3++;
                        value4++;
                    }

                    return value3;
                }
            // END_CITED
                    private static void Name7(float[] value12, int value13, int value14, int value15) { }
                }
            }

            """";

        private const string Source0658 =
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
            namespace CanonicalCase_0658
            {
                public unsafe partial class Name1
                {
                    public int Name2 { get; }
                    public float this[int value17, int value18] { get => default!; }
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                    public static bool Name9(Name1 value1, IReadOnlyList<float> value2, out float[] value3)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    ArgumentNullException.ThrowIfNull(value2);
                    var value4 = value1.Name2;
                    var value5 = new float[value4 * (value4 + 1)];
                    for (var value6 = 0; value6 < value4; value6++)
                    {
                        for (var value7 = 0; value7 < value4; value7++)
                            value5[value6 * (value4 + 1) + value7] = value1[value6, value7];
                        value5[value6 * (value4 + 1) + value4] = value2[value6];
                    }

                    for (var value8 = 0; value8 < value4; value8++)
                    {
                        var value9 = value8;
                        for (var value10 = value8 + 1; value10 < value4; value10++)
                            if (Name3.Name4(value5[value10 * (value4 + 1) + value8]) > Name3.Name4(value5[value9 * (value4 + 1) + value8]))
                                value9 = value10;
                        if (value5[value9 * (value4 + 1) + value8] == 0f)
                        {
                            value3 = [];
                            return false;
                        }

                        if (value9 != value8)
                            Name5(value5, value4 + 1, value8, value9);
                        var value11 = value5[value8 * (value4 + 1) + value8];
                        for (var value12 = value8; value12 <= value4; value12++)
                            value5[value8 * (value4 + 1) + value12] /= value11;
                        for (var value13 = 0; value13 < value4; value13++)
                        {
                            if (value13 == value8)   // <- MUST-NOT-FIRE here
                                continue;
                            var value14 = value5[value13 * (value4 + 1) + value8];
                            for (var value15 = value8; value15 <= value4; value15++)
                                value5[value13 * (value4 + 1) + value15] -= value14 * value5[value8 * (value4 + 1) + value15];
                        }
                    }

                    value3 = new float[value4];
                    for (var value16 = 0; value16 < value4; value16++)
                        value3[value16] = value5[value16 * (value4 + 1) + value4];
                    return Name6.Name7(value3, Name3.Name8);
                }
            // END_CITED
                    private static void Name5(float[] value19, int value20, int value21, int value22) { }
                }
                internal static unsafe partial class Name3
                {
                    public static float Name4(float value23) { return default!; }
                    public static bool Name8(float value24) { return default!; }
                }
                internal static unsafe partial class Name6
                {
                    public static bool Name7<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value25, global::System.Func<TParam1, bool> value26) { return default!; }
                }
            }

            """";

        private const string Source0659 =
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
            namespace CanonicalCase_0659
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name2>
                {
                    public Name1(global::System.Collections.Generic.IEnumerable<Name2> value5) { }
                    public int Count { get; }
                    public Name2 this[int value6] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name2> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name2(int value7, int value8, float value9) { }
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                    public static Name1 Name3(IReadOnlyList<float> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = new List<Name2>();
                    if (value1.Count == 0)
                        return new Name1(value2);
                    var value3 = 0;
                    for (var value4 = 1; value4 <= value1.Count; value4++)
                    {
                        if (value4 < value1.Count && value1[value4] == value1[value3])   // <- MUST-NOT-FIRE here
                            continue;
                        value2.Add(new Name2(value3, value4 - value3, value1[value3]));
                        value3 = value4;
                    }

                    return new Name1(value2);
                }
            // END_CITED
                }
            }

            """";

        private const string Source0660 =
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
            namespace CanonicalCase_0660
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name2(global::System.Collections.Generic.IReadOnlyList<float> value7, scoped out global::System.ReadOnlySpan<float> value8) { value8 = default!; return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static int Name5(float value9) { return default!; }
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                    public static int Name6(IReadOnlyList<float> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (Name1.Name2(value1, out var value2))
                        return Name3(value2);

                    var value3 = 0;
                    var value4 = 0;
                    for (var value5 = 1; value5 < value1.Count; value5++)
                    {
                        var value6 = Name4.Name5(value1[value5] - value1[value5 - 1]);
                        if (value6 == 0)   // <- MUST-NOT-FIRE here
                            continue;
                        if (value4 != 0 && value6 != value4)
                            value3++;
                        value4 = value6;
                    }

                    return value3;
                }
            // END_CITED
                    internal static int Name3(global::System.ReadOnlySpan<float> value10) { return default!; }
                }
            }

            """";

        private const string Source0661 =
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
            namespace CanonicalCase_0661
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(float value6) { return default!; }
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                
                internal static int Name3(ReadOnlySpan<float> value1)
                {
                    var value2 = 0;
                    var value3 = 0;
                    for (var value4 = 1; value4 < value1.Length; value4++)
                    {
                        var value5 = Name1.Name2(value1[value4] - value1[value4 - 1]);
                        if (value5 == 0)   // <- MUST-NOT-FIRE here
                            continue;
                        if (value3 != 0 && value5 != value3)
                            value2++;
                        value3 = value5;
                    }

                    return value2;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0662 =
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
            namespace CanonicalCase_0662
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name2(global::System.Collections.Generic.IReadOnlyList<float> value19, scoped out global::System.ReadOnlySpan<float> value20) { value20 = default!; return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static int Name5(float value21) { return default!; }
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                    public static int Name6(IReadOnlyList<float> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (Name1.Name2(value1, out var value2))
                        return Name3(value2);

                    var value3 = 0;
                    var value4 = 0;
                    for (var value5 = 0; value5 < value1.Count; value5++)
                    {
                        var value6 = Name4.Name5(value1[value5]);
                        if (value6 == 0)   // <- MUST-NOT-FIRE here
                            continue;
                        if (value4 != 0 && value6 != value4)
                            value3++;
                        value4 = value6;
                    }

                    return value3;
                }
            // END_CITED
                        
                
                
                
                
                
                internal static int Name3(ReadOnlySpan<float> value7)
                {
                    const int value8 = 0x7FFFFFFF;
                    const int value9 = 0x7F800000;
                    var value10 = 0;
                    var value11 = 0;
                    var value12 = 0;
                    for (var value13 = 0; value13 < value7.Length; value13++)
                    {
                        var value14 = BitConverter.SingleToInt32Bits(value7[value13]);
                        var value15 = value14 & value8;
                        value12 |= value9 - value15;
                        var value16 = (int)((uint)-value15 >> 31);
                        var value17 = ((value14 >> 31) | 1) & -value16;
                        value10 += (int)((uint)(value17 * value11) >> 31);
                        var value18 = value16 - 1;
                        value11 = (value17 & ~value18) | (value11 & value18);
                    }

                    if (value12 < 0)
                        throw new ArithmeticException();
                    return value10;
                }
                }
            }

            """";

        private const string Source0663 =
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
            namespace CanonicalCase_0663
            {
                public static unsafe partial class Name1
                {
                    public static float Name6(float value13) { return default!; }
                    public static float Name2(float value14) { return default!; }
                }
                public static unsafe partial class Name3
                {
                    public static float Name4(float value15) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                    public static float Name7(float value1, int value2)
                {
                    
                    
                    
                    if (value1 == 0f)
                        return 1f;
                    var value3 = Name1.Name2(value1);
                    float Name5(int value4) => -value1 + value4 * value3 - Name3.Name4(value4 + 1f);
                    var value5 = value1 < value2 ? (int)value1 : value2;
                    if (Name5(value5) < -104f)
                        return 0f;
                    var value6 = 0;
                    var value7 = value5;
                    while (value6 < value7)
                    {
                        var value8 = value6 + (value7 - value6) / 2;
                        if (Name5(value8) >= -104f)
                            value7 = value8;
                        else
                            value6 = value8 + 1;
                    }

                    var value9 = 0f;
                    for (var value10 = value6; value10 <= value2; value10++)
                    {
                        var value11 = Name5(value10);
                        if (value10 > value1 && value11 < -104f)   // <- MUST-FIRE here
                            break;
                        
                        var value12 = value9 + Name1.Name6(value11);
                        if (value10 > value1 && value12 == value9)
                            break;
                        value9 = value12;
                    }

                    return value9;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0664 =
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
            namespace CanonicalCase_0664
            {
                public static unsafe partial class Name1
                {
                    public static float Name6(float value13) { return default!; }
                    public static float Name2(float value14) { return default!; }
                }
                public static unsafe partial class Name3
                {
                    public static float Name4(float value15) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                    public static float Name7(float value1, int value2)
                {
                    
                    
                    
                    if (value1 == 0f)
                        return 1f;
                    var value3 = Name1.Name2(value1);
                    float Name5(int value4) => -value1 + value4 * value3 - Name3.Name4(value4 + 1f);
                    var value5 = value1 < value2 ? (int)value1 : value2;
                    if (Name5(value5) < -104f)
                        return 0f;
                    var value6 = 0;
                    var value7 = value5;
                    while (value6 < value7)
                    {
                        var value8 = value6 + (value7 - value6) / 2;
                        if (Name5(value8) >= -104f)
                            value7 = value8;
                        else
                            value6 = value8 + 1;
                    }

                    var value9 = 0f;
                    for (var value10 = value6; value10 <= value2; value10++)
                    {
                        var value11 = Name5(value10);
                        if (value10 > value1 && value11 < -104f)
                            break;
                        
                        var value12 = value9 + Name1.Name6(value11);
                        if (value10 > value1 && value12 == value9)   // <- MUST-FIRE here
                            break;
                        value9 = value12;
                    }

                    return value9;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0665 =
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
            namespace CanonicalCase_0665
            {
                public static unsafe partial class Name7
                {
                    private unsafe partial class Name8
                    {
            // BEGIN_CITED
                    private void Name6(int[] value1, ref int value2, int value3, bool value4)
                    {
                        var value5 = Name1[value3];
                        var value6 = value1[--value2];
                        Name1[value3] = -1;
                        Name2[value3] = -1;
                        if (value5 >= value2)   // <- MUST-NOT-FIRE here
                            return;
                        value1[value5] = value6;
                        Name1[value6] = value5;
                        if (value5 > 0 && Name3(value1[value5], value1[(value5 - 1) >> 1], value4))
                            Name4(value1, value5, value4);
                        else
                            Name5(value1, value2, value5, value4);
                    }
            // END_CITED
                        private readonly int[] Name1 = default!;
                        private readonly sbyte[] Name2 = default!;
                        private void Name4(int[] value7, int value8, bool value9) { }
                        private void Name5(int[] value10, int value11, int value12, bool value13) { }
                        private bool Name3(int value14, int value15, bool value16) { return default!; }
                    }
                }
            }

            """";

        private const string Source0666 =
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
            namespace CanonicalCase_0666
            {
                public static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(int[] value1, int value2, bool value3)
                    {
                        while (value2 > 0)
                        {
                            var value4 = (value2 - 1) >> 1;
                            if (!Name1(value1[value2], value1[value4], value3))   // <- MUST-NOT-FIRE here
                                return;
                            Name2(value1, value2, value4);
                            value2 = value4;
                        }
                    }
            // END_CITED
                        private bool Name1(int value5, int value6, bool value7) { return default!; }
                        private void Name2(int[] value8, int value9, int value10) { }
                    }
                }
            }

            """";

        private const string Source0667 =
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
            namespace CanonicalCase_0667
            {
                public static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(int[] value1, int value2, int value3, bool value4)
                    {
                        while (true)
                        {
                            var value5 = value3 * 2 + 1;
                            if (value5 >= value2)   // <- MUST-NOT-FIRE here
                                return;
                            var value6 = value5 + 1;
                            var value7 = value6 < value2 && Name1(value1[value6], value1[value5], value4)
                                ? value6
                                : value5;
                            if (!Name1(value1[value7], value1[value3], value4))
                                return;
                            Name2(value1, value3, value7);
                            value3 = value7;
                        }
                    }
            // END_CITED
                        private bool Name1(int value8, int value9, bool value10) { return default!; }
                        private void Name2(int[] value11, int value12, int value13) { }
                    }
                }
            }

            """";

        private const string Source0668 =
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
            namespace CanonicalCase_0668
            {
                public static unsafe partial class Name4
                {
                    private unsafe partial class Name5
                    {
            // BEGIN_CITED
                    private void Name3(int[] value1, int value2, int value3, bool value4)
                    {
                        while (true)
                        {
                            var value5 = value3 * 2 + 1;
                            if (value5 >= value2)
                                return;
                            var value6 = value5 + 1;
                            var value7 = value6 < value2 && Name1(value1[value6], value1[value5], value4)
                                ? value6
                                : value5;
                            if (!Name1(value1[value7], value1[value3], value4))   // <- MUST-NOT-FIRE here
                                return;
                            Name2(value1, value3, value7);
                            value3 = value7;
                        }
                    }
            // END_CITED
                        private bool Name1(int value8, int value9, bool value10) { return default!; }
                        private void Name2(int[] value11, int value12, int value13) { }
                    }
                }
            }

            """";

        private const string Source0669 =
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
            namespace CanonicalCase_0669
            {
                public unsafe partial class Name1
                {
                    public int Name2 { get; }
                    public float this[int value15, int value16] { get => default!; }
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                    public static float[] Name9(Name1 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = value1.Name2;
                    var value3 = 1 << value2;
                    var value4 = Name3.Name4(Name5.Name6, value3);
                    var value5 = new int[value3];
                    var value6 = new int[value3];
                    value4[0] = 0f;
                    for (var value7 = 0; value7 < value3; value7++)
                    {
                        var value8 = Name5.Name7((uint)value7);
                        if (value8 >= value2 || !Name5.Name8(value4[value7]))   // <- MUST-FIRE here
                            continue;
                        for (var value9 = 0; value9 < value2; value9++)
                        {
                            if ((value7 & (1 << value9)) != 0)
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
                    for (var value14 = value2 - 1; value14 >= 0; value14--)
                    {
                        value12[value14] = value6[value13];
                        value13 = value5[value13];
                    }

                    return value12;
                }
            // END_CITED
                }
                internal static unsafe partial class Name3
                {
                    public static TParam1[] Name4<TParam1>(TParam1 value17, int value18) { return default!; }
                }
                internal static unsafe partial class Name5
                {
                    public static float Name6 { get; }
                    public static bool Name8(float value19) { return default!; }
                    public static int Name7(uint value20) { return default!; }
                }
            }

            """";

        private const string Source0670 =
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
            namespace CanonicalCase_0670
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                    public static float[] Name1(IReadOnlyList<float> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = new float[value1.Count];
                    var value3 = 0;
                    for (var value4 = 0; value4 < value1.Count; value4++)
                    {
                        var value5 = false;
                        for (var value6 = 0; value6 < value3; value6++)
                        {
                            if (value2[value6] != value1[value4])   // <- MUST-NOT-FIRE here
                                continue;
                            value5 = true;
                            break;
                        }
                        if (!value5)
                            value2[value3++] = value1[value4];
                    }
                    var value7 = new float[value3];
                    for (var value8 = 0; value8 < value3; value8++)
                        value7[value8] = value2[value8];
                    return value7;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0671 =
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
            namespace CanonicalCase_0671
            {
                internal static unsafe partial class Name4
                {
                    public static double Name6(double value28) { return default!; }
                    public static double Name5(double value29, int value30) { return default!; }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                    internal static int Name8(double value1, double value2, double value3, int value4, int value5, out double value6, out double value7)
                {
                    const int value8 = 4;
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
                        value11[value19] = value17 < 0 ? 0.0 : Name1(value17);
                    double value20;
                    for (value19 = 0; value19 <= value8; value19++)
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
                            value20 = (int)(Name2 * value22);
                            value10[value19] = (int)(value22 - Name3 * value20);
                            value22 = value13[value17 - 1] + value20;
                        }

                        value22 = Name4.Name5(value22, value16);
                        value22 -= 8.0 * Name4.Name6(value22 * 0.125);
                        value23 = (int)value22;
                        value22 -= value23;
                        value24 = 0;
                        if (value16 > 0)
                        {
                            value19 = value10[value21 - 1] >> (24 - value16);
                            value23 += value19;
                            value10[value21 - 1] -= value19 << (24 - value16);
                            value24 = value10[value21 - 1] >> (23 - value16);
                        }
                        else if (value16 == 0)
                        {
                            value24 = value10[value21 - 1] >> 23;
                        }
                        else if (value22 >= 0.5)
                        {
                            value24 = 2;
                        }

                        if (value24 > 0)
                        {
                            value23 += 1;
                            var value25 = 0;
                            for (value19 = 0; value19 < value21; value19++)
                            {
                                value17 = value10[value19];
                                if (value25 == 0)
                                {
                                    if (value17 != 0)
                                    {
                                        value25 = 1;
                                        value10[value19] = 0x1000000 - value17;
                                    }
                                }
                                else
                                {
                                    value10[value19] = 0xffffff - value17;
                                }
                            }

                            if (value16 > 0)
                            {
                                if (value16 == 1)
                                    value10[value21 - 1] &= 0x7fffff;
                                else if (value16 == 2)
                                    value10[value21 - 1] &= 0x3fffff;
                            }

                            if (value24 == 2)
                            {
                                value22 = 1.0 - value22;
                                if (value25 != 0)
                                    value22 -= Name4.Name5(1.0, value16);
                            }
                        }

                        if (value22 == 0.0)
                        {
                            value17 = 0;
                            for (value19 = value21 - 1; value19 >= value8; value19--)
                                value17 |= value10[value19];
                            if (value17 == 0)   // <- MUST-NOT-FIRE here
                            {
                                var value26 = 1;
                                while (value10[value8 - value26] == 0)
                                    value26++;
                                for (value19 = value21 + 1; value19 <= value21 + value26; value19++)
                                {
                                    value11[value14 + value19] = Name1(value15 + value19);
                                    value20 = 0.0;
                                    for (value17 = 0; value17 <= value14; value17++)
                                        value20 += value9[value17] * value11[value14 + value19 - value17];
                                    value13[value19] = value20;
                                }

                                value21 += value26;
                                continue;
                            }
                        }

                        break;
                    }

                    if (value22 == 0.0)
                    {
                        value21 -= 1;
                        value16 -= 24;
                        while (value10[value21] == 0)
                        {
                            value21--;
                            value16 -= 24;
                        }
                    }
                    else
                    {
                        value22 = Name4.Name5(value22, -value16);
                        if (value22 >= Name3)
                        {
                            value20 = (int)(Name2 * value22);
                            value10[value21] = (int)(value22 - Name3 * value20);
                            value21 += 1;
                            value16 += 24;
                            value10[value21] = (int)value20;
                        }
                        else
                        {
                            value10[value21] = (int)value22;
                        }
                    }

                    value20 = Name4.Name5(1.0, value16);
                    for (value19 = value21; value19 >= 0; value19--)
                    {
                        value13[value19] = value20 * value10[value19];
                        value20 *= Name2;
                    }

                    for (value19 = value21; value19 >= 0; value19--)
                    {
                        value20 = 0.0;
                        for (var value27 = 0; value27 <= value8 && value27 <= value21 - value19; value27++)
                            value20 += Name7(value27) * value13[value19 + value27];
                        value12[value21 - value19] = value20;
                    }

                    value20 = 0.0;
                    for (value19 = value21; value19 >= 0; value19--)
                        value20 += value12[value19];
                    value6 = value24 == 0 ? value20 : -value20;
                    value20 = value12[0] - value20;
                    for (value19 = 1; value19 <= value21; value19++)
                        value20 += value12[value19];
                    value7 = value24 == 0 ? value20 : -value20;
                    return value23 & 7;
                }
            // END_CITED
                    private const double Name3 = 16777216d;
                    private const double Name2 = 5.960464477539063E-08d;
                    private static int Name1(int value31) { return default!; }
                    private static double Name7(int value32) { return default!; }
                }
            }

            """";

        private const string Source0672 =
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
            namespace CanonicalCase_0672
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
                    if (value14 >= value8)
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
                                if (!value24)   // <- MUST-NOT-FIRE here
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

        private const string Source0673 =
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
            namespace CanonicalCase_0673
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
                    if (value14 >= value8)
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
                        if (value19 < value15)   // <- MUST-NOT-FIRE here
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

        private const string Source0674 =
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
            namespace CanonicalCase_0674
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name3 Name2 { get; init; }
                }
                public enum Name3
                {
                    Name7 = 1,
                    Name8 = 2,
                    Name9 = 3,
                    Name4 = 4,
                    Name10 = 5,
                    Name11 = 6,
                    Name12 = 7,
                    Name13 = 8,
                    Name14 = 9,
                    Name15 = 10,
                    Name16 = 11,
                }
                internal static unsafe partial class Name6
                {
            // BEGIN_CITED
                
                
                internal static bool Name5(Name1[] value1, int[] value2)
                {
                    var value3 = 0;
                    for (var value4 = 0; value4 < value1.Length; value4++)
                    {
                        if (value1[value4].Name2 != Name3.Name4 || value2[value4] <= 0)   // <- MUST-NOT-FIRE here
                            continue;
                        if (value3 == 0)
                            value3 = value2[value4];
                        else if (value3 != value2[value4])
                            return true;
                    }
                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0675 =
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
            namespace CanonicalCase_0675
            {
                public unsafe partial class Name1
                {
                    internal int Name6(int value7) { return default!; }
                    internal unsafe partial class Name2
                    {
                        public int Name4 { get; }
                        public int[] Name5 { get; }
                    }
                }
                internal static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                private static void Name7(
                    StringBuilder value1,
                    Name1 value2,
                    Name1.Name2 value3,
                    string? value4)
                {
                    value1.Append("…1").Append(Name3(value3.Name4)).Append("…2");
                    var value5 = true;
                    foreach (var value6 in value3.Name5)
                    {
                        if (value2.Name6(value6) == 0)   // <- MUST-NOT-FIRE here
                            continue;
                        if (!value5)
                            value1.Append("…3");
                        value1.Append('r').Append(Name3(value6));
                        value5 = false;
                    }
                    if (value4 is not null)
                        value1.Append(value5 ? "…4" : "…5").Append(value4);
                    value1.Append("…6");
                }
            // END_CITED
                    private static string Name3(int value8) { return default!; }
                }
            }

            """";

        private const string Source0676 =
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
            namespace CanonicalCase_0676
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static void Name1(IntPtr[] value1, ref int value2, IntPtr value3)
                {
                    if (value3 == IntPtr.Zero)
                        return;
                    for (var value4 = 0; value4 < value2; value4++)
                        if (value1[value4] == value3)   // <- MUST-NOT-FIRE here
                            return;
                    value1[value2++] = value3;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0677 =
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
            namespace CanonicalCase_0677
            {
                internal static unsafe partial class Name1
                {
                    public static Name1.Name67 Name29(int value27, Name6 value28) { return default!; }
                        
                public static Name2 Name13(string value11, int value12, int value13, Name6 value14)
                {
                    var value15 = Name29(value13, value14);
                    var value16 = (uint)value12;
                    var value17 = Name25.Name26(value11);
                    return value17.Name27 switch
                    {
                        Name30.Name31 => new Name2(value15.Name32, value17.Name33, 1),
                        Name30.Name34 => new Name2(
                            value15.Name35, value17.Name33, value16,
                            value18: Name36.Name37(value17.Name33) ? value15.Name38 : IntPtr.Zero),
                        Name30.Name39 => new Name2(
                            value15.Name40, value17.Name33, value16),
                        Name30.Name41 => new Name2(
                            value15.Name42, value17.Name33, value16),
                        Name30.Name43 => new Name2(
                            value15.Name44, value17.Name33, value16),
                        Name30.Name45 => new Name2(
                            value15.Name46, value17.Name33, value16),
                        Name30.Name47 => new Name2(
                            value15.Name48, value17.Name33, value16),
                        Name30.Name49 => new Name2(
                            value15.Name50, value17.Name33, value16),
                        Name30.Name51 => new Name2(
                            value15.Name52, value17.Name33, value16),
                        Name30.Name53 => new Name2(
                            value15.Name54, value17.Name33, value16),
                        Name30.Name55 => new Name2(
                            value15.Name56, value17.Name33, value16),
                        Name30.Name57 => new Name2(
                            value15.Name58, value17.Name33, value16, value19: true,
                            value20: true, value21: value15.Name59),
                        Name30.Name60 => new Name2(
                            value15.Name61, value17.Name33, value16, value19: true),
                        _ => throw new InvalidOperationException($"…1{value17.Name27}…2")
                    };
                }
                    public unsafe readonly partial record struct Name2
                    {
                        private readonly nint value18;
                        private readonly bool value19;
                        private readonly bool value20;
                        private readonly nint value21;
                        public Name2(nint value29, int value30, uint value31, bool value19 = false, bool value20 = false, nint value18 = 0, nint value21 = 0) { }
                        public nint Name19 { get; init; }
                        public uint Name17 { get; init; }
                        public nint Name18 { get; init; }
                        public nint Name20 { get; init; }
                    }
                    internal unsafe partial record Name67
                    {
                        public nint Name32 { get; init; }
                        public nint Name35 { get; init; }
                        public nint Name38 { get; init; }
                        public nint Name40 { get; init; }
                        public nint Name42 { get; init; }
                        public nint Name44 { get; init; }
                        public nint Name46 { get; init; }
                        public nint Name48 { get; init; }
                        public nint Name50 { get; init; }
                        public nint Name52 { get; init; }
                        public nint Name54 { get; init; }
                        public nint Name56 { get; init; }
                        public nint Name58 { get; init; }
                        public nint Name59 { get; init; }
                        public nint Name61 { get; init; }
                    }
                }
                internal static unsafe partial class Name21
                {
                    public static int Name22(nint value32) { return default!; }
                }
                internal static unsafe partial class Name23
                {
                        
                internal static void Name24(int value22, int value23, string value24, string value25, string value26)
                {
                    if (value22 <= value23)
                        return;
                    throw Name62(
                        value24,
                        value22,
                        $"…1{value24}…2{Name63(value22)}…3{value25}…4{value26}…5{Name63(value23)}…6" +
                        "…7");
                }
                    private static global::System.ArgumentOutOfRangeException Name62(string value33, long value34, string value35) { return default!; }
                    private static string Name63(long value36) { return default!; }
                }
                internal static unsafe partial class Name25
                {
                    internal static Name66 Name26(string value37) { return default!; }
                }
                public unsafe partial class Name3
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name65> Name7 { get; }
                }
                internal enum Name30
                {
                    Name53 = 0,
                    Name39 = 1,
                    Name49 = 2,
                    Name51 = 3,
                    Name41 = 4,
                    Name43 = 5,
                    Name31 = 6,
                    Name45 = 7,
                    Name47 = 8,
                    Name55 = 9,
                    Name34 = 10,
                    Name57 = 11,
                    Name60 = 12,
                }
                internal static unsafe partial class Name36
                {
                    internal static bool Name37(int value38) { return default!; }
                }
                internal unsafe readonly partial record struct Name4
                {
                    public bool[] Name11 { get; init; }
                }
                public unsafe partial class Name5
                {
                    public int Name15 { get; init; }
                    public int Name16 { get; init; }
                }
                public unsafe partial class Name6
                {
                }
                public unsafe partial class Name64 : global::System.IDisposable
                {
            // BEGIN_CITED
                
                private static Name1.Name2[] Name28(
                    Name3 value1,
                    Name4 value2,
                    Name5 value3,
                    Name6 value4)
                {
                    var value5 = new Name1.Name2[value1.Name7.Count];
                    var value6 = new Dictionary<IntPtr, int>();
                    foreach (var value7 in value1.Name7)
                    {
                        if (value7.Name8 != Name9.Name10 || value2.Name11[value7.Name12])
                            continue;
                        var value8 = Name1.Name13(value7.Name14!, value3.Name15, value3.Name16, value4);
                        value5[value7.Name12] = value8;
                        if (value8.Name17 == 1u && value3.Name15 != 1)   // <- MUST-NOT-FIRE here
                            continue;
                        foreach (var value9 in value8.Name18 != IntPtr.Zero
                            ? new[] { value8.Name19, value8.Name18 }
                            : value8.Name20 != IntPtr.Zero
                                ? new[] { value8.Name19, value8.Name20 }
                                : new[] { value8.Name19 })
                        {
                            if (!value6.TryGetValue(value9, out var value10))
                            {
                                value10 = Name21.Name22(value9);
                                value6.Add(value9, value10);
                            }
                            Name23.Name24(
                                value3.Name15,
                                value10,
                                nameof(Name5.Name15),
                                Name25.Name26(value7.Name14!).Name27.ToString(),
                                value7.Name14!);
                        }
                    }
                    return value5;
                }
            // END_CITED
                    public void Dispose() { }
                }
                public unsafe partial class Name65
                {
                    public int Name12 { get; }
                    public Name9 Name8 { get; }
                    public string? Name14 { get; }
                }
                internal unsafe readonly partial record struct Name66
                {
                    public Name30 Name27 { get; init; }
                    public int Name33 { get; init; }
                }
                public enum Name9
                {
                    Name68 = 0,
                    Name69 = 1,
                    Name10 = 2,
                }
            }

            """";

        private const string Source0678 =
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
            namespace CanonicalCase_0678
            {
                internal unsafe readonly partial record struct Name1
                {
                    public Name1(int[] value47, int[] value48, int[] value49, Name3?[] value50, Name7[] value51, bool[] value52) { }
                }
                public enum Name12
                {
                    Name50 = 0,
                    Name47 = 1,
                    Name13 = 2,
                }
                public unsafe partial class Name2
                {
                    public int Name8 { get; }
                    public Name12 Name11 { get; }
                    public Name7 Name9 { get; }
                    public string? Name51 { get; }
                    public Name3 Name49 { get; }
                    public string? Name16 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name10 { get; }
                }
                internal static unsafe partial class Name22
                {
                    internal static bool Name23(string? value53) { return default!; }
                }
                internal static unsafe partial class Name25
                {
                    internal static bool Name26(string? value54) { return default!; }
                    internal static bool Name27(Name7[] value55, int[] value56) { return default!; }
                }
                public unsafe readonly partial struct Name3
                {
                    public bool Name57 { get; }
                    public string? Name58 { get; }
                }
                public unsafe partial class Name35
                {
                    private readonly Name65 Name41 = default!;
                    public int Name60 { get; }
                    public string Name46 { get; }
                    public Name64? Name40 { get; }
                            public Name7 Name17(IReadOnlyList<Name7> value32)
                {
                    ArgumentNullException.ThrowIfNull(value32);
                    Name39(value32.Count);
                    if (Name40 is not { } value33)
                        return Name41(value32);
                    if (Name42.Name43(value33, value32, out var value34) == Name44.Name45)
                        return value34;
                    
                    _ = Name41(value32);
                    throw new InvalidOperationException($"…1{Name46}…2");
                }
                    public Name3 Name56(params Name3[] value57) { return default!; }
                        private void Name39(int value46)
                {
                    if (value46 != Name60)
                        throw new ArgumentException($"…1{Name46}…2{Name60}…3{value46}…4");
                }
                }
                public static unsafe partial class Name36
                {
                    public static Name63 Name37 { get; }
                }
                internal unsafe readonly partial record struct Name4
                {
                    public int Name30 { get; init; }
                    public int Name31 { get; init; }
                }
                public static unsafe partial class Name42
                {
                    internal static Name44 Name43(Name64 value58, global::System.Collections.Generic.IReadOnlyList<Name7> value59, scoped out Name7 value60) { value60 = default!; return default!; }
                }
                internal enum Name44
                {
                    Name45 = 0,
                    Name66 = 1,
                    Name67 = 2,
                    Name68 = 3,
                    Name69 = 4,
                    Name70 = 5,
                    Name71 = 6,
                    Name72 = 7,
                }
                public unsafe partial class Name5
                {
                    public static Name5 Name6 { get; }
                }
                public enum Name52
                {
                    Name53 = 1,
                    Name54 = 2,
                    Name55 = 3,
                    Name73 = 4,
                    Name74 = 5,
                    Name75 = 6,
                    Name76 = 7,
                    Name77 = 8,
                    Name78 = 9,
                    Name79 = 10,
                    Name80 = 11,
                }
                public unsafe partial class Name61 : global::System.IDisposable
                {
            // BEGIN_CITED
                
                internal static Name1 Name34(
                    IReadOnlyList<Name2> value1,
                    IReadOnlyDictionary<string, Name3>? value2,
                    IReadOnlyDictionary<string, int>? value3 = null,
                    IReadOnlyDictionary<string, Name4>? value4 = null,
                    IReadOnlyList<bool>? value5 = null,
                    Name5? value6 = null)
                {
                    value6 ??= Name5.Name6;
                    var value7 = new int[value1.Count];
                    var value8 = new int[value1.Count];
                    var value9 = new int[value1.Count];
                    var value10 = new Name3?[value1.Count];
                    var value11 = new Name7[value1.Count];
                    var value12 = new bool[value1.Count];
                    var value13 = new bool[value1.Count];
                    if (value5 is not null && value5.Count != value1.Count)
                        throw new ArgumentException("…1", nameof(value5));
                    foreach (var value14 in value1)
                    {
                        if ((uint)value14.Name8 >= (uint)value1.Count || value13[value14.Name8])
                            throw new InvalidOperationException($"…2{value14.Name8}…3");

                        if (value5 is not null && !value5[value14.Name8])   // <- MUST-FIRE here
                        {
                            value11[value14.Name8] = value14.Name9;
                            value13[value14.Name8] = true;
                            continue;
                        }

                        var value15 = new int[value14.Name10.Count];
                        var value16 = new int[value14.Name10.Count];
                        var value17 = new int[value14.Name10.Count];
                        var value18 = new Name3?[value14.Name10.Count];
                        var value19 = new Name7[value14.Name10.Count];
                        for (var value20 = 0; value20 < value14.Name10.Count; value20++)
                        {
                            var value21 = value14.Name10[value20];
                            if ((uint)value21 >= (uint)value1.Count || !value13[value21])
                            {
                                throw new InvalidOperationException(
                                    $"…4{value21}…5{value14.Name8}…6");
                            }
                            value15[value20] = value7[value21];
                            value16[value20] = value8[value21];
                            value17[value20] = value9[value21];
                            value18[value20] = value10[value21];
                            value19[value20] = value11[value21];
                        }

                        Name7 value22;
                        int value23;
                        Name4 value24;
                        Name3? value25;
                        try
                        {
                            if (value14.Name11 == Name12.Name13)
                            {
                                
                                for (var value26 = 0; value26 < value14.Name10.Count; value26++)
                                    if (value12[value14.Name10[value26]])
                                        throw new Name14($"…7{value14.Name8}…8");
                                var value27 = Name15(value14.Name16!);
                                value22 = value27.Name17(value19);
                                Name18(
                                    value14,
                                    value15,
                                    value16,
                                    value18,
                                    value6);
                            }
                            else
                            {
                                value22 = value14.Name9;
                            }

                            value23 = Name19(
                                value14,
                                value1,
                                value15,
                                value16,
                                value17,
                                value2,
                                value3,
                                value18,
                                value6);
                            if (value23 < 0)
                                throw new InvalidOperationException($"…9{value14.Name8}…10");
                            value24 = Name20(
                                value14,
                                value23,
                                value15,
                                value16,
                                value17,
                                value2,
                                value4,
                                value18);
                            value25 = Name21(value14, value2, value18);
                        }
                        catch (Name14) when (value14.Name11 == Name12.Name13)
                        {
                            
                            
                            value12[value14.Name8] = true;
                            value11[value14.Name8] = value14.Name9;
                            value13[value14.Name8] = true;
                            continue;
                        }
                        if (value14.Name11 == Name12.Name13 &&
                            ((Name22.Name23(value14.Name16) &&
                                Name24(value19, value16)) ||
                             (Name25.Name26(value14.Name16) &&
                                Name25.Name27(value19, value16))))
                        {
                            value24 = default;
                        }
                        value22 = new Name7(
                            value22.Name28,
                            value22.Name29,
                            value24.Name30,
                            value24.Name31);
                        if (!value14.Name9.Name32(value22) &&
                            !(Name33(value14.Name16) &&
                                value14.Name9.Name28 == value22.Name28 &&
                                value14.Name9.Name29 == value22.Name29))
                        {
                            throw new InvalidOperationException(
                                $"…11{value14.Name8}…12");
                        }
                        value7[value14.Name8] = value23;
                        value8[value14.Name8] = value24.Name30;
                        value9[value14.Name8] = value24.Name31;
                        value11[value14.Name8] = value22;
                        value10[value14.Name8] = value25;
                        value13[value14.Name8] = true;
                    }

                    for (var value28 = 0; value28 < value13.Length; value28++)
                        if (!value13[value28])
                            throw new InvalidOperationException($"…13{value28}…14");
                    return new Name1(
                        value7,
                        value8,
                        value9,
                        value10,
                        value11,
                        value12);
                }
            // END_CITED
                    public void Dispose() { }
                    private static bool Name24(Name7[] value61, int[] value62) { return default!; }
                        private static Name35 Name15(string value29)
                {
                    var value30 = value29.LastIndexOf('@');
                    if (value30 <= 0 || value30 == value29.Length - 1 ||
                        !int.TryParse(
                            value29.AsSpan(value30 + 1),
                            System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out var value31))
                    {
                        throw new InvalidOperationException($"…1{value29}…2");
                    }
                    return Name36.Name37.Name38(value29[..value30], value31);
                }
                    private static void Name18(Name2 value63, int[] value64, global::System.Collections.Generic.IReadOnlyList<int> value65, global::System.Collections.Generic.IReadOnlyList<Name3?> value66, Name5 value67) { }
                        private static Name3? Name21(
                    Name2 value35,
                    IReadOnlyDictionary<string, Name3>? value36,
                    Name3?[] value37)
                {
                    if (value35.Name11 == Name12.Name47)
                        return Name48(value35.Name49) ? value35.Name49 : null;
                    if (value35.Name11 == Name12.Name50 &&
                        value36 is not null &&
                        value36.TryGetValue(value35.Name51!, out var value38))
                    {
                        return Name48(value38) ? value38 : null;
                    }
                    if (value35.Name11 != Name12.Name13 ||
                        value35.Name9.Name28 is not (
                            Name52.Name53 or
                            Name52.Name54 or
                            Name52.Name55))
                    {
                        return null;
                    }
                    var value39 = new Name3[value37.Length];
                    for (var value40 = 0; value40 < value39.Length; value40++)
                    {
                        if (!value37[value40].HasValue)
                            return null;
                        value39[value40] = value37[value40]!.Value;
                        if (!Name48(value39[value40]))
                            return null;
                    }
                    var value41 = Name15(value35.Name16!).Name56(value39);
                    if (!value41.Name57)
                    {
                        
                        
                        
                        
                        if (value35.Name9.Name28 == Name52.Name53)
                            throw new Name14($"…1{value35.Name8}…2{value41.Name58}");
                        return null;
                    }
                    return Name48(value41) ? value41 : null;
                }
                    private static bool Name48(Name3 value68) { return default!; }
                    private static bool Name33(string? value69) { return default!; }
                    private static int Name19(Name2 value70, global::System.Collections.Generic.IReadOnlyList<Name2> value71, int[] value72, global::System.Collections.Generic.IReadOnlyList<int> value73, global::System.Collections.Generic.IReadOnlyList<int> value74, global::System.Collections.Generic.IReadOnlyDictionary<string, Name3>? value75, global::System.Collections.Generic.IReadOnlyDictionary<string, int>? value76, global::System.Collections.Generic.IReadOnlyList<Name3?> value77, Name5 value78) { return default!; }
                    private static Name4 Name20(Name2 value79, int value80, global::System.Collections.Generic.IReadOnlyList<int> value81, global::System.Collections.Generic.IReadOnlyList<int> value82, global::System.Collections.Generic.IReadOnlyList<int> value83, global::System.Collections.Generic.IReadOnlyDictionary<string, Name3>? value84, global::System.Collections.Generic.IReadOnlyDictionary<string, Name4>? value85, global::System.Collections.Generic.IReadOnlyList<Name3?> value86) { return default!; }
                    private unsafe partial class Name14 : global::System.InvalidOperationException
                    {
                        public Name14(string value87) { }
                    }
                }
                public unsafe readonly partial record struct Name62
                {
                }
                public unsafe partial class Name63
                {
                    private readonly global::System.Collections.Generic.Dictionary<string, Name35> Name59 = default!;
                            public Name35 Name38(string value42, int value43 = 1)
                {
                    var value44 = $"{value42}…1{value43}";
                    return Name59.TryGetValue(value44, out var value45)
                        ? value45
                        : throw new KeyNotFoundException($"…2{value44}…3");
                }
                }
                public unsafe partial record Name64
                {
                }
                public unsafe delegate Name7 Name65(global::System.Collections.Generic.IReadOnlyList<Name7> value88);
                public unsafe readonly partial record struct Name7
                {
                    public Name7(Name52 value89, Name62 value90, int value91 = 0, int value92 = 0) { }
                    public Name52 Name28 { get; init; }
                    public Name62 Name29 { get; init; }
                    public bool Name32(Name7 value93) { return default!; }
                }
            }

            """";

        private const string Source0679 =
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
            namespace CanonicalCase_0679
            {
                internal unsafe partial class Name10
                {
            // BEGIN_CITED
                
                internal void Name9(out float value1, out float value2, out bool value3)
                {
                    value3 = true;
                    if (Name1 < 0)   // <- MUST-FIRE here
                    {
                        value1 = 0f;
                        value2 = 0f;
                        return;
                    }
                    var value5 = Name2(out var value4);
                    for (var value6 = Name3; value6 <= value5; value6++)
                        value3 &= Name4[value6] == 0L;
                    value1 = Name5(Name4, Name3, value5, false);
                    value2 = 0f;
                    if (!float.IsFinite(value1))
                    {
                        value1 = value4 ? -value1 : value1;
                        return;
                    }
                    _ = Name6(Name4, value1, 0, true);
                    var value7 = Name7(Name4, Name3, value5) < 0L;
                    if (value7)
                    {
                        Name8(Name4, Name3, value5 + 1);
                        _ = Name7(Name4, Name3, value5 + 1);
                    }
                    value2 = Name5(Name4, Name3, value5 + 1, false);
                    if (value7)
                        value2 = -value2;
                    if (value4)
                    {
                        value1 = -value1;
                        value2 = -value2;
                    }
                }
            // END_CITED
                    private readonly long[] Name4 = default!;
                    private int Name3;
                    private int Name1;
                    internal void Set(int value) => Name1 = value;
                    private static int Name6(long[] value8, float value9, int value10, bool value11) { return default!; }
                    private int Name2(scoped out bool value12) { value12 = default!; return default!; }
                    private static long Name7(long[] value13, int value14, int value15) { return default!; }
                    private static void Name8(long[] value16, int value17, int value18) { }
                    private static float Name5(long[] value19, int value20, int value21, bool value22) { return default!; }
                }
            }

            """";

        private const string Source0680 =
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
            namespace CanonicalCase_0680
            {
                public unsafe partial class Name1
                {
                    internal Name1(global::System.Collections.Generic.IReadOnlyDictionary<string, Name2> value27, global::System.Collections.Generic.IReadOnlyDictionary<string, Name2> value28, ulong value29) { }
                }
                internal enum Name17
                {
                    Name18 = 0,
                    Name49 = 1,
                    Name21 = 2,
                    Name25 = 3,
                }
                public unsafe readonly partial struct Name2
                {
                    public Name5 Name10 { get; }
                    public bool Name11 { get; }
                    public string? Name12 { get; }
                    public static Name2 Name28(Name5 value30, string value31) { return default!; }
                    internal static Name2 Name29(float[] value32, Name46 value33, bool value34) { return default!; }
                    internal static Name2 Name30(bool[] value35, bool value36) { return default!; }
                }
                public static unsafe partial class Name37
                {
                    internal static Name39 Name38(Name47 value37, global::System.Collections.Generic.IReadOnlyList<Name5> value38, scoped out Name5 value39) { value39 = default!; return default!; }
                }
                internal enum Name39
                {
                    Name40 = 0,
                    Name50 = 1,
                    Name51 = 2,
                    Name52 = 3,
                    Name53 = 4,
                    Name54 = 5,
                    Name55 = 6,
                    Name56 = 7,
                }
                public unsafe partial class Name43
                {
            // BEGIN_CITED
                
                
                private Name1 Name33(
                    Name2[] value1,
                    Name2?[] value2,
                    int value3,
                    Array[] value4,
                    bool[][] value5,
                    ulong value6)
                {
                    var value7 = Name3.Name4;
                    var value8 = new Name5[value7.Length];
                    var value9 = new string?[value7.Length];
                    var value10 = new bool[value7.Length];
                    for (var value11 = 0; value11 < value7.Length; value11++)
                    {
                        var value12 = value7[value11];
                        if (value12.Name6 != Name7.Name8.Name9)
                        {
                            value8[value11] = value1[value11].Name10;
                            value10[value11] = value1[value11].Name11;
                            value9[value11] = value1[value11].Name12;
                            continue;
                        }

                        var value13 = new Name5[value12.Name13.Length];
                        var value14 = -1;
                        for (var value15 = 0; value15 < value12.Name13.Length; value15++)
                        {
                            value13[value15] = value8[value12.Name13[value15]];
                            if (value14 < 0 && !value10[value12.Name13[value15]])
                                value14 = value12.Name13[value15];
                        }
                        var value16 = value12.Name14!.Name15(value13);
                        if (value14 >= 0)   // <- MUST-NOT-FIRE here
                        {
                            value8[value11] = value16;
                            value9[value11] = value9[value14] ?? "…1";
                            continue;
                        }
                        value8[value11] = Name16[value11] switch
                        {
                            Name17.Name18 => Name5.Name19(value16.Name20, value3),
                            Name17.Name21 => Name5.Name22(value3),
                            _ => Name5.Name23(value16.Name20, value3)
                        };
                        if ((value6 & (1ul << Name24[value11])) != 0)
                        {
                            value9[value11] = Name16[value11] == Name17.Name25
                                ? "…2"
                                : "…3";
                            continue;
                        }
                        value10[value11] = true;
                    }

                    var value17 = new Dictionary<string, Name2>(Name26.Length, StringComparer.Ordinal);
                    var value18 = new Dictionary<string, Name2>(Name26.Length, StringComparer.Ordinal);
                    for (var value19 = 0; value19 < Name26.Length; value19++)
                    {
                        var value20 = Name26[value19];
                        Name2 value21;
                        if (value7[value20].Name6 != Name7.Name8.Name9)
                            value21 = value1[value20];
                        else if (!value10[value20])
                            value21 = Name3.Name27(value20, Name2.Name28(value8[value20], value9[value20]!));
                        else if (value4[value19] is float[] value22)
                            value21 = Name2.Name29(value22, value8[value20].Name20, true);
                        else
                            value21 = Name2.Name30((bool[])value4[value19], true);
                        value17.Add(Name31[value19], value21);
                        value18.Add(Name31[value19], Name32(value20, value2, value3, value5[value19]));
                    }
                    return new Name1(value17, value18, value6);
                }
            // END_CITED
                    private readonly Name44 Name3 = default!;
                    private readonly int[] Name26 = default!;
                    private readonly int[] Name24 = default!;
                    private readonly Name17[] Name16 = default!;
                    public global::System.Collections.Generic.IReadOnlyList<string> Name31 { get; }
                    private Name2 Name32(int value40, Name2?[] value41, int value42, bool[] value43) { return default!; }
                }
                public unsafe partial class Name44
                {
                    internal Name44.Name57[] Name4 { get; }
                    internal Name2 Name27(int value44, Name2 value45) { return default!; }
                    internal unsafe partial class Name57
                    {
                        public Name7.Name8 Name6 { get; }
                        public Name45? Name14 { get; }
                        public int[] Name13 { get; }
                    }
                }
                public unsafe partial class Name45
                {
                    private readonly Name48 Name36 = default!;
                    public int Name42 { get; }
                    public string Name41 { get; }
                    public Name47? Name35 { get; }
                            public Name5 Name15(IReadOnlyList<Name5> value23)
                {
                    ArgumentNullException.ThrowIfNull(value23);
                    Name34(value23.Count);
                    if (Name35 is not { } value24)
                        return Name36(value23);
                    if (Name37.Name38(value24, value23, out var value25) == Name39.Name40)
                        return value25;
                    
                    _ = Name36(value23);
                    throw new InvalidOperationException($"…1{Name41}…2");
                }
                        private void Name34(int value26)
                {
                    if (value26 != Name42)
                        throw new ArgumentException($"…1{Name41}…2{Name42}…3{value26}…4");
                }
                }
                public unsafe readonly partial record struct Name46
                {
                }
                public unsafe partial record Name47
                {
                }
                public unsafe delegate Name5 Name48(global::System.Collections.Generic.IReadOnlyList<Name5> value46);
                public unsafe readonly partial record struct Name5
                {
                    public Name46 Name20 { get; init; }
                    public static Name5 Name19(Name46 value47 = default, int value48 = 0) { return default!; }
                    public static Name5 Name23(Name46 value49 = default, int value50 = 0) { return default!; }
                    public static Name5 Name22(int value51 = 0) { return default!; }
                }
                public unsafe partial class Name7
                {
                    internal enum Name8
                    {
                        Name58 = 0,
                        Name59 = 1,
                        Name9 = 2,
                    }
                }
            }

            """";

        private const string Source0681 =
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
            namespace CanonicalCase_0681
            {
                public unsafe partial class Name1
                {
                    internal Name1(global::System.Collections.Generic.IReadOnlyDictionary<string, Name2> value27, global::System.Collections.Generic.IReadOnlyDictionary<string, Name2> value28, ulong value29) { }
                }
                internal enum Name17
                {
                    Name18 = 0,
                    Name49 = 1,
                    Name21 = 2,
                    Name25 = 3,
                }
                public unsafe readonly partial struct Name2
                {
                    public Name5 Name10 { get; }
                    public bool Name11 { get; }
                    public string? Name12 { get; }
                    public static Name2 Name28(Name5 value30, string value31) { return default!; }
                    internal static Name2 Name29(float[] value32, Name46 value33, bool value34) { return default!; }
                    internal static Name2 Name30(bool[] value35, bool value36) { return default!; }
                }
                public static unsafe partial class Name37
                {
                    internal static Name39 Name38(Name47 value37, global::System.Collections.Generic.IReadOnlyList<Name5> value38, scoped out Name5 value39) { value39 = default!; return default!; }
                }
                internal enum Name39
                {
                    Name40 = 0,
                    Name50 = 1,
                    Name51 = 2,
                    Name52 = 3,
                    Name53 = 4,
                    Name54 = 5,
                    Name55 = 6,
                    Name56 = 7,
                }
                public unsafe partial class Name43
                {
            // BEGIN_CITED
                
                
                private Name1 Name33(
                    Name2[] value1,
                    Name2?[] value2,
                    int value3,
                    Array[] value4,
                    bool[][] value5,
                    ulong value6)
                {
                    var value7 = Name3.Name4;
                    var value8 = new Name5[value7.Length];
                    var value9 = new string?[value7.Length];
                    var value10 = new bool[value7.Length];
                    for (var value11 = 0; value11 < value7.Length; value11++)
                    {
                        var value12 = value7[value11];
                        if (value12.Name6 != Name7.Name8.Name9)
                        {
                            value8[value11] = value1[value11].Name10;
                            value10[value11] = value1[value11].Name11;
                            value9[value11] = value1[value11].Name12;
                            continue;
                        }

                        var value13 = new Name5[value12.Name13.Length];
                        var value14 = -1;
                        for (var value15 = 0; value15 < value12.Name13.Length; value15++)
                        {
                            value13[value15] = value8[value12.Name13[value15]];
                            if (value14 < 0 && !value10[value12.Name13[value15]])
                                value14 = value12.Name13[value15];
                        }
                        var value16 = value12.Name14!.Name15(value13);
                        if (value14 >= 0)
                        {
                            value8[value11] = value16;
                            value9[value11] = value9[value14] ?? "…1";
                            continue;
                        }
                        value8[value11] = Name16[value11] switch
                        {
                            Name17.Name18 => Name5.Name19(value16.Name20, value3),
                            Name17.Name21 => Name5.Name22(value3),
                            _ => Name5.Name23(value16.Name20, value3)
                        };
                        if ((value6 & (1ul << Name24[value11])) != 0)   // <- MUST-NOT-FIRE here
                        {
                            value9[value11] = Name16[value11] == Name17.Name25
                                ? "…2"
                                : "…3";
                            continue;
                        }
                        value10[value11] = true;
                    }

                    var value17 = new Dictionary<string, Name2>(Name26.Length, StringComparer.Ordinal);
                    var value18 = new Dictionary<string, Name2>(Name26.Length, StringComparer.Ordinal);
                    for (var value19 = 0; value19 < Name26.Length; value19++)
                    {
                        var value20 = Name26[value19];
                        Name2 value21;
                        if (value7[value20].Name6 != Name7.Name8.Name9)
                            value21 = value1[value20];
                        else if (!value10[value20])
                            value21 = Name3.Name27(value20, Name2.Name28(value8[value20], value9[value20]!));
                        else if (value4[value19] is float[] value22)
                            value21 = Name2.Name29(value22, value8[value20].Name20, true);
                        else
                            value21 = Name2.Name30((bool[])value4[value19], true);
                        value17.Add(Name31[value19], value21);
                        value18.Add(Name31[value19], Name32(value20, value2, value3, value5[value19]));
                    }
                    return new Name1(value17, value18, value6);
                }
            // END_CITED
                    private readonly Name44 Name3 = default!;
                    private readonly int[] Name26 = default!;
                    private readonly int[] Name24 = default!;
                    private readonly Name17[] Name16 = default!;
                    public global::System.Collections.Generic.IReadOnlyList<string> Name31 { get; }
                    private Name2 Name32(int value40, Name2?[] value41, int value42, bool[] value43) { return default!; }
                }
                public unsafe partial class Name44
                {
                    internal Name44.Name57[] Name4 { get; }
                    internal Name2 Name27(int value44, Name2 value45) { return default!; }
                    internal unsafe partial class Name57
                    {
                        public Name7.Name8 Name6 { get; }
                        public Name45? Name14 { get; }
                        public int[] Name13 { get; }
                    }
                }
                public unsafe partial class Name45
                {
                    private readonly Name48 Name36 = default!;
                    public int Name42 { get; }
                    public string Name41 { get; }
                    public Name47? Name35 { get; }
                            public Name5 Name15(IReadOnlyList<Name5> value23)
                {
                    ArgumentNullException.ThrowIfNull(value23);
                    Name34(value23.Count);
                    if (Name35 is not { } value24)
                        return Name36(value23);
                    if (Name37.Name38(value24, value23, out var value25) == Name39.Name40)
                        return value25;
                    
                    _ = Name36(value23);
                    throw new InvalidOperationException($"…1{Name41}…2");
                }
                        private void Name34(int value26)
                {
                    if (value26 != Name42)
                        throw new ArgumentException($"…1{Name41}…2{Name42}…3{value26}…4");
                }
                }
                public unsafe readonly partial record struct Name46
                {
                }
                public unsafe partial record Name47
                {
                }
                public unsafe delegate Name5 Name48(global::System.Collections.Generic.IReadOnlyList<Name5> value46);
                public unsafe readonly partial record struct Name5
                {
                    public Name46 Name20 { get; init; }
                    public static Name5 Name19(Name46 value47 = default, int value48 = 0) { return default!; }
                    public static Name5 Name23(Name46 value49 = default, int value50 = 0) { return default!; }
                    public static Name5 Name22(int value51 = 0) { return default!; }
                }
                public unsafe partial class Name7
                {
                    internal enum Name8
                    {
                        Name58 = 0,
                        Name59 = 1,
                        Name9 = 2,
                    }
                }
            }

            """";

        private const string Source0682 =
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
            namespace CanonicalCase_0682
            {
                public unsafe partial record Name1
                {
                    public Name1(string value6, string? value7, Name9 value8, Name11 value9, long? value10, long? value11, long? value12, string value13, string? value14, global::System.Collections.Generic.IReadOnlyList<string> value15, string value16) { }
                }
                public enum Name11
                {
                    Name18 = 0,
                    Name19 = 1,
                    Name12 = 2,
                }
                internal static unsafe partial class Name16
                {
            // BEGIN_CITED
                
                
                private static void Name15(List<Name1> value1, Name2 value2)
                {
                    foreach (var value3 in Name3.Name4)
                    {
                        var value4 = value3.Name5 / 2;
                        var value5 = Name6(value4, value2.Name7);
                        if (value5 == int.MaxValue)   // <- MUST-NOT-FIRE here
                        {
                            value1.Add(new Name1(
                                "…1", value3.Name8, Name9.Name10, Name11.Name12,
                                1, int.MaxValue, int.MaxValue, "…2", null, Name13,
                                "…3"));
                            continue;
                        }

                        value1.Add(new Name1(
                            "…4", value3.Name8, Name9.Name14, Name11.Name12,
                            1, value5, value5, "…5", null, ["…6"],
                            "…7"));
                    }
                }
            // END_CITED
                    private static readonly string[] Name13 = default!;
                    private const int Name23 = 59;
                    private static int[] Name25 = default!;
                    internal static void Name30(int[] value34) { Name25 = value34; }
                    internal static long Name6(int value17, int value18) => Name27(value17, value18, sizeof(float));
                    internal static long Name27(int value19, int value20, int value21)
                    {
                        long value22 = int.MaxValue / (value21 * (long)value20);
                        if (Name24(value19, int.MaxValue) <= value22)
                            return int.MaxValue;
                        long value23 = 1;
                        long value24 = int.MaxValue;
                        while (value23 < value24)
                        {
                            var value25 = value23 + ((value24 - value23 + 1) / 2);
                            if (Name24(value19, value25) <= value22)
                                value23 = value25;
                            else
                                value24 = value25 - 1;
                        }

                        return value23;
                    }

                    internal static long Name24(int value26, long value27) => value26 switch
                    {
                        >= Name23 => Name28(value26 - Name23, value27),
                        44 or 47 or 48 => value27,
                        2 or 3 or 4 or 8 or 21 => value27 * 2,
                        22 => value27 * (value27 - 1),
                        15 => value27 * (value27 + 1),
                        53 or 54 => 118,
                        55 or 56 or 57 or 58 => 236,
                        _ => 0
                    };

                    internal static int Name29(int value28) => value28 is 2 or 4 or 5 or 6 or 7 or 9 or 10 or 18 or 21 or 22 or 23 or 24 ? 2 : 1;

                    internal static long Name28(int value29, long value30)
                    {
                        var value31 = Name25[value29];
                        var value32 = value31 == 25 ? 0 : Name29(value31);
                        var value33 = value31 == 25 ? 2 : 1;
                        return Name24(value31, value30) + ((value32 + value33) * value30);
                    }
                }
                internal unsafe readonly partial record struct Name17
                {
                    public string Name8 { get; init; }
                    public int Name5 { get; init; }
                }
                public unsafe partial class Name2
                {
                    public int Name7 { get; init; }
                }
                internal static unsafe partial class Name3
                {
                    internal static readonly Name17[] Name4 = default!;
                }
                public enum Name9
                {
                    Name20 = 0,
                    Name21 = 1,
                    Name14 = 2,
                    Name10 = 3,
                    Name22 = 4,
                }
            }

            """";

        private const string Source0683 =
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
            namespace CanonicalCase_0683
            {
                public unsafe partial record Name1
                {
                    public Name1(string value4, string? value5, Name8 value6, Name10 value7, long? value8, long? value9, long? value10, string value11, string? value12, global::System.Collections.Generic.IReadOnlyList<string> value13, string value14) { }
                }
                public enum Name10
                {
                    Name11 = 0,
                    Name19 = 1,
                    Name20 = 2,
                }
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                private static void Name13(List<Name1> value1)
                {
                    foreach (var value2 in Name2.Name3.Name4)
                    {
                        if (value2.Name5 is null)   // <- MUST-NOT-FIRE here
                            continue;
                        var value3 = string.Equals(value2.Name6, "…1", StringComparison.Ordinal);
                        value1.Add(new Name1(
                            value3 ? "…2" : "…3", value2.Name7, Name8.Name9, Name10.Name11,
                            1, null, null, "…4", null, Name12,
                            value3
                                ? "…5"
                                : "…6"));
                    }
                }
            // END_CITED
                    private static readonly string[] Name12 = default!;
                }
                public unsafe partial class Name15
                {
                    public string Name6 { get; }
                    public string Name7 { get; }
                    internal global::System.Func<Name17, global::System.Collections.Generic.IReadOnlyList<Name17>, global::System.Collections.Generic.IReadOnlyList<Name18?>, Name17>? Name5 { get; set; }
                }
                public unsafe partial class Name16
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name15> Name4 { get; }
                }
                public unsafe readonly partial record struct Name17
                {
                }
                public unsafe readonly partial struct Name18
                {
                }
                public static unsafe partial class Name2
                {
                    public static Name16 Name3 { get; }
                }
                public enum Name8
                {
                    Name21 = 0,
                    Name22 = 1,
                    Name23 = 2,
                    Name24 = 3,
                    Name9 = 4,
                }
            }

            """";

        private const string Source0684 =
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
            namespace CanonicalCase_0684
            {
                public unsafe readonly partial struct Name1
                {
                    public Name33 Name6 { get; }
                    public bool Name22 { get; }
                    internal static Name1 Name16(float[] value31, Name36 value32, bool value33) { return default!; }
                    internal static Name1 Name19(bool[] value34, bool value35) { return default!; }
                    public float Name28() { return default!; }
                    public Name34 Name10() { return default!; }
                    public Name35 Name13() { return default!; }
                }
                internal enum Name24
                {
                    Name25 = 0,
                    Name37 = 1,
                }
                internal unsafe partial class Name30
                {
            // BEGIN_CITED
                private void Name29(
                    IReadOnlyList<Name1> value1,
                    int[] value2,
                    int value3,
                    int value4,
                    int value5,
                    float value6,
                    float[]? value7,
                    bool[]? value8)
                {
                    var value9 = Name2.Name3;
                    var value10 = new int[value4];
                    var value11 = new float[]?[Name4];
                    var value12 = new int[]?[Name4];
                    var value13 = new int[Name4][];
                    
                    var value14 = new float[Name4][][];
                    var value15 = new bool[Name4][][];
                    var value16 = new Name1[Name4][];
                    var value17 = new Name1[value9.Name5];
                    for (var value18 = 0; value18 < value9.Name5; value18++)
                    {
                        if (value18 >= Name4)   // <- MUST-NOT-FIRE here
                        {
                            value17[value18] = value1[value18 + 1];
                            continue;
                        }
                        value16[value18] = new Name1[value4 + 1];
                        if (value1[value18].Name6.Name7 == Name8.Name9)
                        {
                            value11[value18] = value1[value18].Name10().Name11();
                            value14[value18] = new float[value4 + 1][];
                        }
                        else
                        {
                            value12[value18] = Name12(value1[value18].Name13().Name14());
                            value13[value18] = new int[value4];
                            value15[value18] = new bool[value4 + 1][];
                        }
                    }

                    if (value7 is not null)
                        for (var value19 = 0; value19 < value4 - 1; value19++)
                            value7[value19] = value6;
                    for (var value20 = value4 - 1; value20 < value3; value20++)
                    {
                        var value21 = value20 - value4 + 1;
                        var value22 = false;
                        var value23 = value6;
                        var value24 = Name15(value2, value20, value4, value5, value10);
                        if (value24 >= 0)
                        {
                            for (var value25 = 0; value25 < Name4; value25++)
                            {
                                if (value11[value25] is { } value26)
                                {
                                    var value27 = value14[value25][value24];
                                    if (value27 is null)
                                    {
                                        value27 = new float[value24];
                                        value14[value25][value24] = value27;
                                        value16[value25][value24] = Name1.Name16(value27, value1[value25].Name6.Name17, true);
                                    }
                                    Name18(value26, value21, value10, value24, value27);
                                }
                                else
                                {
                                    var value28 = value15[value25][value24];
                                    if (value28 is null)
                                    {
                                        value28 = new bool[value24];
                                        value15[value25][value24] = value28;
                                        value16[value25][value24] = Name1.Name19(value28, true);
                                    }
                                    Name20(value12[value25]!, value21, value10, value24, value13[value25]);
                                    for (var value29 = 0; value29 < value24; value29++)
                                        value28[value29] = value13[value25][value29] != 0;
                                }
                                value17[value25] = value16[value25][value24];
                            }
                            var value30 = value9.Name21(value17);
                            if (value30.Name22)
                            {
                                if (Name2.Name23 == Name24.Name25)
                                {
                                    value23 = Name26(Name27 ? 1 : 0, value30.Name28(), value10, value24);
                                }
                                else
                                {
                                    value23 = value30.Name10()[value24 - 1];
                                }
                                value22 = true;
                            }
                        }
                        if (value8 is not null)
                            value8[value20] = value22;
                        if (value7 is not null)
                            value7[value20] = value22 ? value23 : value6;
                    }
                }
            // END_CITED
                    private readonly Name32 Name2 = default!;
                    private readonly int Name4;
                    private readonly bool Name27;
                    private static int[] Name12(global::System.ReadOnlySpan<bool> value36) { return default!; }
                    private static int Name15(int[] value37, int value38, int value39, int value40, int[] value41) { return default!; }
                    private static void Name18(float[] value42, int value43, int[] value44, int value45, float[] value46) { }
                    private static void Name20(int[] value47, int value48, int[] value49, int value50, int[] value51) { }
                    private static float Name26(int value52, float value53, int[] value54, int value55) { return default!; }
                }
                public unsafe partial class Name31
                {
                    public int Name5 { get; }
                    public Name1 Name21(params Name1[] value56) { return default!; }
                }
                internal unsafe partial class Name32
                {
                    internal Name31 Name3 { get; }
                    internal Name24 Name23 { get; }
                }
                public unsafe readonly partial record struct Name33
                {
                    public Name8 Name7 { get; init; }
                    public Name36 Name17 { get; init; }
                }
                public unsafe partial class Name34 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value57] { get => default!; }
                    public float[] Name11() { return default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name35 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value58] { get => default!; }
                    public bool[] Name14() { return default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name36
                {
                }
                public enum Name8
                {
                    Name38 = 1,
                    Name39 = 2,
                    Name40 = 3,
                    Name9 = 4,
                    Name41 = 5,
                    Name42 = 6,
                    Name43 = 7,
                    Name44 = 8,
                    Name45 = 9,
                    Name46 = 10,
                    Name47 = 11,
                }
            }

            """";

        private const string Source0685 =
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
            namespace CanonicalCase_0685
            {
                public enum Name1
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 2,
                    Name14 = 3,
                    Name15 = 4,
                    Name2 = 5,
                }
                public unsafe partial class Name10
                {
                    public Name1 Name6 { get; }
                }
                public unsafe partial class Name8
                {
            // BEGIN_CITED
                    public Name1 Name7
                {
                    get
                    {
                        var value1 = Name1.Name2;
                        for (var value2 = 0; value2 < Name3.Length; value2++)
                        {
                            var value3 = Name3[value2].Name4;
                            if (value3 is null)   // <- MUST-NOT-FIRE here
                                continue;
                            var value4 = value3.Name5.Name6;
                            if (value4 == Name1.Name2)
                                continue;
                            if (value1 == Name1.Name2 || value4 > value1)
                                value1 = value4;
                        }
                        return value1;
                    }
                }
            // END_CITED
                    private readonly Name8.Name16[] Name3 = default!;
                    internal unsafe partial class Name16
                    {
                        public Name9? Name4 { get; }
                    }
                }
                public unsafe partial class Name9
                {
                    public Name10 Name5 { get; }
                }
            }

            """";

        private const string Source0686 =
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
            namespace CanonicalCase_0686
            {
                public enum Name1
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 2,
                    Name14 = 3,
                    Name15 = 4,
                    Name2 = 5,
                }
                public unsafe partial class Name10
                {
                    public Name1 Name6 { get; }
                }
                public unsafe partial class Name8
                {
            // BEGIN_CITED
                    public Name1 Name7
                {
                    get
                    {
                        var value1 = Name1.Name2;
                        for (var value2 = 0; value2 < Name3.Length; value2++)
                        {
                            var value3 = Name3[value2].Name4;
                            if (value3 is null)
                                continue;
                            var value4 = value3.Name5.Name6;
                            if (value4 == Name1.Name2)   // <- MUST-NOT-FIRE here
                                continue;
                            if (value1 == Name1.Name2 || value4 > value1)
                                value1 = value4;
                        }
                        return value1;
                    }
                }
            // END_CITED
                    private readonly Name8.Name16[] Name3 = default!;
                    internal unsafe partial class Name16
                    {
                        public Name9? Name4 { get; }
                    }
                }
                public unsafe partial class Name9
                {
                    public Name10 Name5 { get; }
                }
            }

            """";

        private const string Source0687 =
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
            namespace CanonicalCase_0687
            {
                public unsafe partial class Name12
                {
            // BEGIN_CITED
                private static int[][] Name11(Name1[] value1)
                {
                    var value2 = new int[value1.Length];
                    var value3 = new List<int>?[value1.Length + 1];
                    var value4 = 0;
                    for (var value5 = 0; value5 < value1.Length; value5++)
                    {
                        var value6 = value1[value5];
                        if (value6.Name2 != Name3.Name4.Name5)   // <- MUST-NOT-FIRE here
                            continue;
                        var value7 = 1;
                        for (var value8 = 0; value8 < value6.Name6.Length; value8++)
                        {
                            var value9 = value2[value6.Name6[value8]] + 1;
                            if (value9 > value7)
                                value7 = value9;
                        }
                        value2[value5] = value7;
                        value4 = Name7.Name8(value4, value7);
                        var value10 = value3[value7] ??= [];
                        value10.Add(value5);
                    }

                    var value11 = new int[value4][];
                    for (var value12 = 1; value12 <= value4; value12++)
                        value11[value12 - 1] = value3[value12] is { } value13
                            ? Name9.Name10(value13)
                            : [];
                    return value11;
                }
            // END_CITED
                    internal unsafe partial class Name1
                    {
                        public Name3.Name4 Name2 { get; }
                        public int[] Name6 { get; }
                    }
                }
                public unsafe partial class Name3
                {
                    internal enum Name4
                    {
                        Name13 = 0,
                        Name14 = 1,
                        Name5 = 2,
                    }
                }
                internal static unsafe partial class Name7
                {
                    public static int Name8(int value14, int value15) { return default!; }
                }
                internal static unsafe partial class Name9
                {
                    public static TParam1[] Name10<TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam1> value16) { return default!; }
                }
            }

            """";

        private const string Source0688 =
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
            namespace CanonicalCase_0688
            {
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static Name1 Name10()
                {
                    var value1 = Name2.Name3.Name4;
                    var value2 = new int[value1.Count];
                    var value3 = new List<int>();
                    var value4 = new List<Name5>();
                    var value5 = new Dictionary<string, Name5>(StringComparer.Ordinal);
                    var value6 = new Dictionary<string, int>(value1.Count, StringComparer.Ordinal);
                    for (var value7 = 0; value7 < value1.Count; value7++)
                    {
                        var value8 = value1[value7];
                        value6.Add(value8.Name6, value7);
                        var value9 = value8.Name7;
                        if (value9 is null)   // <- MUST-NOT-FIRE here
                        {
                            value2[value7] = -1;
                            continue;
                        }
                        value2[value7] = value3.Count;
                        value3.AddRange(value9.Name8());
                        value4.Add(value9);
                        value5.Add(value8.Name6, value9);
                    }
                    var value10 = value3.ToArray();
                    return new Name1(
                        value2,
                        value10,
                        Array.AsReadOnly(value4.ToArray()),
                        value5,
                        value6,
                        Name9(value2, value10));
                }
            // END_CITED
                    private static string Name9(int[] value11, int[] value12) { return default!; }
                    private unsafe partial record Name1
                    {
                        public Name1(int[] value13, int[] value14, global::System.Collections.Generic.IReadOnlyList<Name5> value15, global::System.Collections.Generic.Dictionary<string, Name5> value16, global::System.Collections.Generic.Dictionary<string, int> value17, string value18) { }
                    }
                }
                public unsafe partial class Name12
                {
                    public string Name6 { get; }
                    public Name5? Name7 { get; }
                }
                public unsafe partial class Name13
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name12> Name4 { get; }
                }
                public static unsafe partial class Name2
                {
                    public static Name13 Name3 { get; }
                }
                public unsafe partial record Name5
                {
                    public global::System.Collections.Generic.IReadOnlyList<int> Name8() { return default!; }
                }
            }

            """";

        private const string Source0689 =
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
            namespace CanonicalCase_0689
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name2 = 4;
                }
                internal static unsafe partial class Name3
                {
                    public static float Name4(float value32, float value33) => value32 <= value33 ? value32 : value33;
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
                        if ((Unsafe.ReadUnaligned<ulong>(ref value17) | Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value17, 8))   // <- MUST-NOT-FIRE here: with an empty value1 the skip decides between 0 and a NullReferenceException (ruling of 2026-12-22)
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
                    private static uint Name5(ref byte value41, int value42, global::System.Runtime.Intrinsics.Vector128<float> value43, global::System.Runtime.Intrinsics.Vector128<float> value44)
                    {
                        var value45 = Vector128.LessThanOrEqual(Vector128.Abs(value43), value44).ExtractMostSignificantBits();
                        ref var value46 = ref Unsafe.Add(ref value41, value42);
                        var value47 = Unsafe.ReadUnaligned<uint>(ref value46);
                        Unsafe.WriteUnaligned(ref value46, value47 & ((value45 * 0x00204081u) & 0x01010101u));
                        return (value47 * 0x01010101u) >> 24;
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-0640")]
        public Task CC0640Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0640",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0640);

        [Fact(DisplayName = "CC-0641")]
        public Task CC0641Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0641",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0641);

        [Fact(DisplayName = "CC-0642")]
        public Task CC0642Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0642",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0642);

        [Fact(DisplayName = "CC-0643")]
        public Task CC0643Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0643",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0643);

        [Fact(DisplayName = "CC-0644")]
        public Task CC0644Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0644",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0644);

        [Fact(DisplayName = "CC-0645")]
        public Task CC0645Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0645",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0645);

        [Fact(DisplayName = "CC-0646")]
        public Task CC0646Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0646",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0646);

        [Fact(DisplayName = "CC-0647")]
        public Task CC0647Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0647",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0647);

        [Fact(DisplayName = "CC-0648")]
        public Task CC0648Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0648",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0648);

        [Fact(DisplayName = "CC-0649")]
        public Task CC0649Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0649",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0649);

        [Fact(DisplayName = "CC-0650")]
        public Task CC0650Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0650",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0650);

        [Fact(DisplayName = "CC-0651")]
        public Task CC0651Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0651",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0651);

        [Fact(DisplayName = "CC-0652")]
        public Task CC0652Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0652",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0652);

        [Fact(DisplayName = "CC-0653")]
        public Task CC0653Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0653",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0653);

        [Fact(DisplayName = "CC-0654")]
        public Task CC0654Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0654",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0654);

        [Fact(DisplayName = "CC-0655")]
        public Task CC0655Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0655",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0655);

        [Fact(DisplayName = "CC-0656")]
        public Task CC0656Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0656",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0656);

        [Fact(DisplayName = "CC-0657")]
        public Task CC0657Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0657",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0657);

        [Fact(DisplayName = "CC-0658")]
        public Task CC0658Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0658",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0658);

        [Fact(DisplayName = "CC-0659")]
        public Task CC0659Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0659",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0659);

        [Fact(DisplayName = "CC-0660")]
        public Task CC0660Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0660",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0660);

        [Fact(DisplayName = "CC-0661")]
        public Task CC0661Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0661",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0661);

        [Fact(DisplayName = "CC-0662")]
        public Task CC0662Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0662",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0662);

        [Fact(DisplayName = "CC-0663")]
        public Task CC0663Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0663",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0663);

        [Fact(DisplayName = "CC-0664")]
        public Task CC0664Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0664",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0664);

        [Fact(DisplayName = "CC-0665")]
        public Task CC0665Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0665",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0665);

        [Fact(DisplayName = "CC-0666")]
        public Task CC0666Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0666",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0666);

        [Fact(DisplayName = "CC-0667")]
        public Task CC0667Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0667",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0667);

        [Fact(DisplayName = "CC-0668")]
        public Task CC0668Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0668",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0668);

        [Fact(DisplayName = "CC-0669")]
        public Task CC0669Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0669",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0669);

        [Fact(DisplayName = "CC-0670")]
        public Task CC0670Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0670",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0670);

        [Fact(DisplayName = "CC-0671")]
        public Task CC0671Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0671",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0671);

        [Fact(DisplayName = "CC-0672")]
        public Task CC0672Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0672",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0672);

        [Fact(DisplayName = "CC-0673")]
        public Task CC0673Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0673",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0673);

        [Fact(DisplayName = "CC-0674")]
        public Task CC0674Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0674",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0674);

        [Fact(DisplayName = "CC-0675")]
        public Task CC0675Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0675",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0675);

        [Fact(DisplayName = "CC-0676")]
        public Task CC0676Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0676",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0676);

        [Fact(DisplayName = "CC-0677")]
        public Task CC0677Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0677",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0677);

        [Fact(DisplayName = "CC-0678")]
        public Task CC0678Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0678",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0678);

        [Fact(DisplayName = "CC-0679")]
        public Task CC0679Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0679",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0679);

        [Fact(DisplayName = "CC-0680")]
        public Task CC0680Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0680",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0680);

        [Fact(DisplayName = "CC-0681")]
        public Task CC0681Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0681",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0681);

        [Fact(DisplayName = "CC-0682")]
        public Task CC0682Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0682",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0682);

        [Fact(DisplayName = "CC-0683")]
        public Task CC0683Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0683",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0683);

        [Fact(DisplayName = "CC-0684")]
        public Task CC0684Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0684",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0684);

        [Fact(DisplayName = "CC-0685")]
        public Task CC0685Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0685",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0685);

        [Fact(DisplayName = "CC-0686")]
        public Task CC0686Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0686",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0686);

        [Fact(DisplayName = "CC-0687")]
        public Task CC0687Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0687",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0687);

        [Fact(DisplayName = "CC-0688")]
        public Task CC0688Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0688",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0688);

        [Fact(DisplayName = "CC-0689")]
        public Task CC0689Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0689",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass123,
                Source0689);
    }
}
