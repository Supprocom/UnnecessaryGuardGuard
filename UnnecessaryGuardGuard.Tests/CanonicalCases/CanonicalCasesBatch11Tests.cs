using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch11Tests
    {
        private const string Source0440 =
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
            namespace CanonicalCase_0440
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name6>
                {
                    public int Name3 { get; }
                    public int Count { get; }
                    public Name6 this[int value11] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name6> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                    public static int Name4(Name1 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = Name2(value1);
                    var value3 = new bool[value1.Name3];
                    var value4 = 0;
                    var value5 = new int[value1.Name3];
                    for (var value6 = 0; value6 < value1.Name3; value6++)
                    {
                        if (value3[value6])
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
                                if (value3[value10])   // <- MUST-NOT-FIRE here
                                    continue;
                                value3[value10] = true;
                                value5[value8++] = value10;
                            }
                        }
                    }

                    return value4;
                }
            // END_CITED
                    private static global::System.Collections.Generic.List<int>[] Name2(Name1 value12) { return default!; }
                }
                public unsafe readonly partial record struct Name6
                {
                }
            }

            """";

        private const string Source0441 =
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
            namespace CanonicalCase_0441
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                    public static int Name1(IReadOnlyList<float> value1, float value2, bool value3)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    for (var value4 = 0; value4 < value1.Count; value4++)
                        if (value3 ? value1[value4] >= value2 : value1[value4] <= value2)   // <- MUST-NOT-FIRE here
                            return value4;
                    return -1;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0442 =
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
            namespace CanonicalCase_0442
            {
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                
                
                
                internal static bool Name3(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    int value6,
                    out float value7)
                {
                    value7 = 0f;
                    if (!Name1(value3, value4, value5, value6))
                        return false;
                    var value8 = float.NegativeInfinity;
                    for (long value9 = value4 + (long)value5; value9 <= value4 + (long)value6; value9++)
                    {
                        if (!value2[(int)value9])   // <- MUST-NOT-FIRE here
                            return false;
                        value8 = Name2(value8, value1[(int)value9]);
                    }
                    value7 = value8;
                    return true;
                }
            // END_CITED
                    internal static float Name2(float value10, float value11) { return default!; }
                    internal static bool Name1(global::System.ReadOnlySpan<float> value12, int value13, int value14, int value15) { return default!; }
                }
            }

            """";

        private const string Source0443 =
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
            namespace CanonicalCase_0443
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                internal static bool Name2(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    int value6,
                    out float value7)
                {
                    value7 = 0f;
                    if (!Name1(value3, value4, value5, value6))
                        return false;
                    var value8 = 0f;
                    for (long value9 = value4 + (long)value5; value9 <= value4 + (long)value6; value9++)
                    {
                        if (!value2[(int)value9])   // <- MUST-NOT-FIRE here
                            return false;
                        value8 += value1[(int)value9];
                        if (!float.IsFinite(value8))
                            return false;
                    }
                    value7 = value8;
                    return true;
                }
            // END_CITED
                    internal static bool Name1(global::System.ReadOnlySpan<float> value10, int value11, int value12, int value13) { return default!; }
                }
            }

            """";

        private const string Source0444 =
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
            namespace CanonicalCase_0444
            {
                public unsafe partial class Name1
                {
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, Name6> Name3 { get; }
                }
                public unsafe readonly partial struct Name2
                {
                }
                public unsafe partial class Name5 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name4(
                    Name1 value1,
                    IReadOnlyDictionary<string, Name2>? value2)
                {
                    if (value1.Name3.Count == 0)
                        return true;
                    if (value2 is null)
                        return false;
                    foreach (var value3 in value1.Name3.Keys)
                        if (!value2.ContainsKey(value3))   // <- MUST-NOT-FIRE here
                            return false;
                    return true;
                }
            // END_CITED
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name6
                {
                }
            }

            """";

        private const string Source0445 =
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
            namespace CanonicalCase_0445
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name1(IReadOnlyCollection<string> value1, string value2)
                {
                    foreach (var value3 in value1)
                        if (string.Equals(value3, value2, StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            return true;
                    return false;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0446 =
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
            namespace CanonicalCase_0446
            {
                public unsafe readonly partial struct Name1
                {
            // BEGIN_CITED
                private bool Name14(Name1 value1, double value2)
                {
                    switch (Name2.Name3)
                    {
                        case Name4.Name5:
                            return Name6(Name7(), value1.Name7(), value2);
                        case Name4.Name8:
                            var value3 = Name9();
                            var value4 = value1.Name9();
                            if (value3.Count != value4.Count)
                                return false;
                            for (var value5 = 0; value5 < value3.Count; value5++)
                                if (!Name6(value3[value5], value4[value5], value2))   // <- MUST-NOT-FIRE here
                                    return false;
                            return true;
                        case Name4.Name10:
                            var value6 = Name11();
                            var value7 = value1.Name11();
                            if (value6.Name12 != value7.Name12 || value6.Name13 != value7.Name13)
                                return false;
                            for (var value8 = 0; value8 < value6.Name12; value8++)
                                for (var value9 = 0; value9 < value6.Name13; value9++)
                                    if (!Name6(value6[value8, value9], value7[value8, value9], value2))
                                        return false;
                            return true;
                        default:
                            return false;
                    }
                }
            // END_CITED
                    public Name15 Name2 { get; }
                    public double Name7() { return default!; }
                    public Name16 Name9() { return default!; }
                    public Name17 Name11() { return default!; }
                    private static bool Name6(double value10, double value11, double value12) { return default!; }
                }
                public unsafe readonly partial record struct Name15
                {
                    public Name4 Name3 { get; init; }
                }
                public unsafe partial class Name16 : global::System.Collections.Generic.IReadOnlyList<double>
                {
                    private readonly double[] values;
                    public Name16(global::System.Collections.Generic.IEnumerable<double> value150)
                    {
                        ArgumentNullException.ThrowIfNull(value150);
                        values = global::System.Linq.Enumerable.ToArray(value150);
                        for (var value151 = 0; value151 < values.Length; value151++)
                            if (!double.IsFinite(values[value151]))
                                throw new ArgumentException("…150", nameof(value150));
                    }

                    internal Name16(double[] value152, bool value153)
                    {
                        values = value153 ? value152 : (double[])value152.Clone();
                    }

                    public int Count => values.Length;
                    public double this[int value13] => values[value13];
                    public global::System.Collections.Generic.IEnumerator<double> GetEnumerator() => ((global::System.Collections.Generic.IEnumerable<double>)values).GetEnumerator();
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => values.GetEnumerator();
                }
                public unsafe partial class Name17
                {
                    private readonly double[] values;
                    public Name17(int value160, int value161, global::System.Collections.Generic.IEnumerable<double> value162)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value160);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value161);
                        ArgumentNullException.ThrowIfNull(value162);
                        values = global::System.Linq.Enumerable.ToArray(value162);
                        if (value160 > int.MaxValue / value161 || values.Length != value160 * value161)
                            throw new ArgumentException("…151", nameof(value162));
                        for (var value163 = 0; value163 < values.Length; value163++)
                            if (!double.IsFinite(values[value163]))
                                throw new ArgumentException("…152", nameof(value162));
                        Name12 = value160;
                        Name13 = value161;
                    }

                    internal Name17(int value164, int value165, double[] value166, bool value167)
                    {
                        Name12 = value164;
                        Name13 = value165;
                        values = value167 ? value166 : (double[])value166.Clone();
                    }

                    public int Name12 { get; }
                    public int Name13 { get; }
                    public double this[int value14, int value15] => values[Name170(value14, value15)];
                    private int Name170(int value168, int value169)
                    {
                        if ((uint)value168 >= (uint)Name12)
                            throw new ArgumentOutOfRangeException(nameof(value168));
                        if ((uint)value169 >= (uint)Name13)
                            throw new ArgumentOutOfRangeException(nameof(value169));
                        return value168 * Name13 + value169;
                    }
                }
                public enum Name4
                {
                    Name5 = 1,
                    Name18 = 2,
                    Name19 = 3,
                    Name8 = 4,
                    Name10 = 5,
                    Name20 = 6,
                    Name21 = 7,
                    Name22 = 8,
                    Name23 = 9,
                    Name24 = 10,
                    Name25 = 11,
                }
            }

            """";

        private const string Source0447 =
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
            namespace CanonicalCase_0447
            {
                public unsafe readonly partial struct Name1
                {
            // BEGIN_CITED
                private bool Name14(Name1 value1, double value2)
                {
                    switch (Name2.Name3)
                    {
                        case Name4.Name5:
                            return Name6(Name7(), value1.Name7(), value2);
                        case Name4.Name8:
                            var value3 = Name9();
                            var value4 = value1.Name9();
                            if (value3.Count != value4.Count)
                                return false;
                            for (var value5 = 0; value5 < value3.Count; value5++)
                                if (!Name6(value3[value5], value4[value5], value2))
                                    return false;
                            return true;
                        case Name4.Name10:
                            var value6 = Name11();
                            var value7 = value1.Name11();
                            if (value6.Name12 != value7.Name12 || value6.Name13 != value7.Name13)
                                return false;
                            for (var value8 = 0; value8 < value6.Name12; value8++)
                                for (var value9 = 0; value9 < value6.Name13; value9++)
                                    if (!Name6(value6[value8, value9], value7[value8, value9], value2))   // <- MUST-NOT-FIRE here
                                        return false;
                            return true;
                        default:
                            return false;
                    }
                }
            // END_CITED
                    public Name15 Name2 { get; }
                    public double Name7() { return default!; }
                    public Name16 Name9() { return default!; }
                    public Name17 Name11() { return default!; }
                    private static bool Name6(double value10, double value11, double value12) { return default!; }
                }
                public unsafe readonly partial record struct Name15
                {
                    public Name4 Name3 { get; init; }
                }
                public unsafe partial class Name16 : global::System.Collections.Generic.IReadOnlyList<double>
                {
                    public int Count { get; }
                    public double this[int value13] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<double> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name17
                {
                    public int Name12 { get; }
                    public int Name13 { get; }
                    public double this[int value14, int value15] { get => default!; }
                }
                public enum Name4
                {
                    Name5 = 1,
                    Name18 = 2,
                    Name19 = 3,
                    Name8 = 4,
                    Name10 = 5,
                    Name20 = 6,
                    Name21 = 7,
                    Name22 = 8,
                    Name23 = 9,
                    Name24 = 10,
                    Name25 = 11,
                }
            }

            """";

        private const string Source0448 =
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
            namespace CanonicalCase_0448
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    private readonly float[] values;
                    public Name1(global::System.Collections.Generic.IEnumerable<float> value150)
                    {
                        ArgumentNullException.ThrowIfNull(value150);
                        values = global::System.Linq.Enumerable.ToArray(value150);
                        for (var value151 = 0; value151 < values.Length; value151++)
                            if (!float.IsFinite(values[value151]))
                                throw new ArgumentException("…150", nameof(value150));
                    }

                    internal Name1(float[] value152, bool value153)
                    {
                        values = value153 ? value152 : (float[])value152.Clone();
                    }

                    public int Count => values.Length;
                    public float this[int value5] => values[value5];
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() => ((global::System.Collections.Generic.IEnumerable<float>)values).GetEnumerator();
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => values.GetEnumerator();
                }
                public unsafe readonly partial struct Name4
                {
            // BEGIN_CITED
                private static bool Name3(Name1 value1, Name1 value2, float value3)
                {
                    if (value1.Count != value2.Count)
                        return false;
                    for (var value4 = 0; value4 < value1.Count; value4++)
                        if (!Name2(value1[value4], value2[value4], value3))   // <- MUST-NOT-FIRE here
                            return false;
                    return true;
                }
            // END_CITED
                    private static bool Name2(float value6, float value7, float value8) { return default!; }
                }
            }

            """";

        private const string Source0449 =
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
            namespace CanonicalCase_0449
            {
                public unsafe partial class Name1
                {
                    private readonly float[] values;
                    public Name1(int value160, int value161, global::System.Collections.Generic.IEnumerable<float> value162)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value160);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value161);
                        ArgumentNullException.ThrowIfNull(value162);
                        values = global::System.Linq.Enumerable.ToArray(value162);
                        if (value160 > int.MaxValue / value161 || values.Length != value160 * value161)
                            throw new ArgumentException("…151", nameof(value162));
                        for (var value163 = 0; value163 < values.Length; value163++)
                            if (!float.IsFinite(values[value163]))
                                throw new ArgumentException("…152", nameof(value162));
                        Name2 = value160;
                        Name3 = value161;
                    }

                    internal Name1(int value164, int value165, float[] value166, bool value167)
                    {
                        Name2 = value164;
                        Name3 = value165;
                        values = value167 ? value166 : (float[])value166.Clone();
                    }

                    public int Name2 { get; }
                    public int Name3 { get; }
                    public float this[int value6, int value7] => values[Name170(value6, value7)];
                    private int Name170(int value168, int value169)
                    {
                        if ((uint)value168 >= (uint)Name2)
                            throw new ArgumentOutOfRangeException(nameof(value168));
                        if ((uint)value169 >= (uint)Name3)
                            throw new ArgumentOutOfRangeException(nameof(value169));
                        return value168 * Name3 + value169;
                    }
                }
                public unsafe readonly partial struct Name6
                {
            // BEGIN_CITED
                private static bool Name5(Name1 value1, Name1 value2, float value3)
                {
                    if (value1.Name2 != value2.Name2 || value1.Name3 != value2.Name3)
                        return false;
                    for (var value4 = 0; value4 < value1.Name2; value4++)
                        for (var value5 = 0; value5 < value1.Name3; value5++)
                            if (!Name4(value1[value4, value5], value2[value4, value5], value3))   // <- MUST-NOT-FIRE here
                                return false;
                    return true;
                }
            // END_CITED
                    private static bool Name4(float value8, float value9, float value10) { return default!; }
                }
            }

            """";

        private const string Source0450 =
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
            namespace CanonicalCase_0450
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name7>
                {
                    private readonly Name7[] values;
                    public Name1(global::System.Collections.Generic.IEnumerable<Name7> value150)
                    {
                        ArgumentNullException.ThrowIfNull(value150);
                        values = global::System.Linq.Enumerable.ToArray(value150);
                        for (var value151 = 0; value151 < values.Length; value151++)
                            if (!float.IsFinite(values[value151].Name3) && float.IsFinite(values[value151].Name4))
                                throw new ArgumentException("…150", nameof(value150));
                    }

                    internal Name1(Name7[] value152, bool value153)
                    {
                        values = value153 ? value152 : (Name7[])value152.Clone();
                    }

                    public int Count => values.Length;
                    public Name7 this[int value5] => values[value5];
                    public global::System.Collections.Generic.IEnumerator<Name7> GetEnumerator() => ((global::System.Collections.Generic.IEnumerable<Name7>)values).GetEnumerator();
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => values.GetEnumerator();
                }
                public unsafe readonly partial struct Name6
                {
            // BEGIN_CITED
                private static bool Name5(
                    Name1 value1,
                    Name1 value2,
                    float value3)
                {
                    if (value1.Count != value2.Count)
                        return false;
                    for (var value4 = 0; value4 < value1.Count; value4++)
                        if (!Name2(value1[value4].Name3, value2[value4].Name3, value3) ||   // <- MUST-NOT-FIRE here
                            !Name2(value1[value4].Name4, value2[value4].Name4, value3))
                            return false;
                    return true;
                }
            // END_CITED
                    private static bool Name2(float value6, float value7, float value8) { return default!; }
                }
                public unsafe readonly partial struct Name7 : global::System.IEquatable<Name7>
                {
                    public float Name3 { get; }
                    public float Name4 { get; }
                    public bool Equals(Name7 value9) { return default!; }
                }
            }

            """";

        private const string Source0451 =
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
            namespace CanonicalCase_0451
            {
                public unsafe partial class Name1
                {
                    internal unsafe partial class Name2
                    {
                        public Name5.Name6 Name4 { get; }
                        public Name12? Name9 { get; }
                    }
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static int Name10(
                    Name1.Name2[] value1,
                    bool[] value2,
                    Name3 value3)
                {
                    for (var value4 = 0; value4 < value1.Length; value4++)
                    {
                        if (value2[value4] &&   // <- MUST-NOT-FIRE here
                            value1[value4].Name4 == Name5.Name6.Name7 &&
                            !value3.Name8(value1[value4].Name9))
                        {
                            return value4;
                        }
                    }
                    return -1;
                }
            // END_CITED
                }
                public unsafe partial class Name12
                {
                }
                public unsafe partial class Name3
                {
                    public bool Name8(Name12? value5) { return default!; }
                }
                public unsafe partial class Name5
                {
                    internal enum Name6
                    {
                        Name13 = 0,
                        Name14 = 1,
                        Name7 = 2,
                    }
                }
            }

            """";

        private const string Source0452 =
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
            namespace CanonicalCase_0452
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(int value5, int value6) { return default!; }
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                private static long? Name3(ReadOnlySpan<char> value1, ReadOnlySpan<char> value2)
                {
                    var value3 = Name1.Name2(value1.Length, value2.Length);
                    for (var value4 = 0; value4 < value3; value4++)
                        if (value1[value4] != value2[value4])   // <- MUST-NOT-FIRE here
                            return value4;
                    return value1.Length == value2.Length ? null : value3;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0453 =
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
            namespace CanonicalCase_0453
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                public static bool Name1<TParam1>(IReadOnlyList<TParam1> value1, Func<TParam1, bool> value2)
                {
                    for (var value3 = 0; value3 < value1.Count; value3++)
                        if (!value2(value1[value3]))   // <- MUST-NOT-FIRE here
                            return false;
                    return true;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0454 =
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
            namespace CanonicalCase_0454
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                public static bool Name1<TParam1>(IReadOnlyList<TParam1> value1, Func<TParam1, bool> value2)
                {
                    for (var value3 = 0; value3 < value1.Count; value3++)
                        if (value2(value1[value3]))   // <- MUST-NOT-FIRE here
                            return true;
                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0455 =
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
            namespace CanonicalCase_0455
            {
                public unsafe readonly partial struct Name1
                {
                    public bool Name20 { get; }
                    public string? Name23 { get; }
                }
                public enum Name13
                {
                    Name14 = 1,
                    Name15 = 2,
                    Name16 = 3,
                    Name33 = 4,
                    Name34 = 5,
                    Name35 = 6,
                    Name36 = 7,
                    Name37 = 8,
                    Name38 = 9,
                    Name39 = 10,
                    Name40 = 11,
                }
                public unsafe partial class Name2
                {
                    public int Name22 { get; }
                    public Name4 Name3 { get; }
                    public Name31 Name11 { get; }
                    public string? Name9 { get; }
                    public Name1 Name7 { get; }
                    public string? Name18 { get; }
                }
                public unsafe partial class Name25
                {
                    public Name1 Name19(params Name1[] value15) { return default!; }
                }
                public static unsafe partial class Name26
                {
                    public static Name32 Name27 { get; }
                }
                public unsafe partial class Name30 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static Name1? Name24(
                    Name2 value1,
                    IReadOnlyDictionary<string, Name1>? value2,
                    Name1?[] value3)
                {
                    if (value1.Name3 == Name4.Name5)
                        return Name6(value1.Name7) ? value1.Name7 : null;
                    if (value1.Name3 == Name4.Name8 &&
                        value2 is not null &&
                        value2.TryGetValue(value1.Name9!, out var value4))
                    {
                        return Name6(value4) ? value4 : null;
                    }
                    if (value1.Name3 != Name4.Name10 ||
                        value1.Name11.Name12 is not (
                            Name13.Name14 or
                            Name13.Name15 or
                            Name13.Name16))
                    {
                        return null;
                    }
                    var value5 = new Name1[value3.Length];
                    for (var value6 = 0; value6 < value5.Length; value6++)
                    {
                        if (!value3[value6].HasValue)
                            return null;
                        value5[value6] = value3[value6]!.Value;
                        if (!Name6(value5[value6]))   // <- MUST-NOT-FIRE here
                            return null;
                    }
                    var value7 = Name17(value1.Name18!).Name19(value5);
                    if (!value7.Name20)
                    {
                        
                        
                        
                        
                        if (value1.Name11.Name12 == Name13.Name14)
                            throw new Name21($"…1{value1.Name22}…2{value7.Name23}");
                        return null;
                    }
                    return Name6(value7) ? value7 : null;
                }
            // END_CITED
                    public void Dispose() { }
                        private static Name25 Name17(string value8)
                {
                    var value9 = value8.LastIndexOf('@');
                    if (value9 <= 0 || value9 == value8.Length - 1 ||
                        !int.TryParse(
                            value8.AsSpan(value9 + 1),
                            System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out var value10))
                    {
                        throw new InvalidOperationException($"…1{value8}…2");
                    }
                    return Name26.Name27.Name28(value8[..value9], value10);
                }
                    private static bool Name6(Name1 value16) { return default!; }
                    private unsafe partial class Name21 : global::System.InvalidOperationException
                    {
                        public Name21(string value17) { }
                    }
                }
                public unsafe readonly partial record struct Name31
                {
                    public Name13 Name12 { get; init; }
                }
                public unsafe partial class Name32
                {
                    private readonly global::System.Collections.Generic.Dictionary<string, Name25> Name29 = default!;
                            public Name25 Name28(string value11, int value12 = 1)
                {
                    var value13 = $"{value11}…1{value12}";
                    return Name29.TryGetValue(value13, out var value14)
                        ? value14
                        : throw new KeyNotFoundException($"…2{value13}…3");
                }
                }
                public enum Name4
                {
                    Name8 = 0,
                    Name5 = 1,
                    Name10 = 2,
                }
            }

            """";

        private const string Source0456 =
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
            namespace CanonicalCase_0456
            {
                public unsafe readonly partial struct Name1
                {
                    private readonly object? value7;
                    private Name1(Name15 value10, bool value11, string? value12, float value13 = 0f, bool value14 = false, Name22 value15 = default, object? value7 = default) { }
                    public Name15 Name11 { get; }
                            public static Name1 Name8(Name9 value5, Name14 value6 = default)
                {
                    ArgumentNullException.ThrowIfNull(value5);
                    return new Name1(Name15.Name16(value6, value5.Name17), true, null, value7: value5);
                }
                    public Name21 Name10() { return default!; }
                }
                public unsafe readonly partial record struct Name14
                {
                }
                public unsafe readonly partial record struct Name15
                {
                    public Name15(Name18 value16, Name14 value17, int value18 = 0, int value19 = 0) { }
                    public Name14 Name12 { get; init; }
                            public static Name15 Name16(Name14 value8 = default, int value9 = 0) =>
                    new(Name18.Name19, value8, value9);
                }
                public enum Name18
                {
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name27 = 4,
                    Name28 = 5,
                    Name29 = 6,
                    Name30 = 7,
                    Name31 = 8,
                    Name19 = 9,
                    Name32 = 10,
                    Name33 = 11,
                }
                public unsafe readonly partial record struct Name2
                {
                    public float Name6 { get; init; }
                }
                internal static unsafe partial class Name20
                {
            // BEGIN_CITED
                
                
                public static Name1 Name13(
                    IReadOnlyList<Name2> value1,
                    Name3 value2,
                    IReadOnlyList<Name1> value3)
                {
                    for (var value4 = 0; value4 < value1.Count; value4++)
                        if (!Name4.Name5(value1[value4].Name6))   // <- MUST-NOT-FIRE here
                            return Name7(value2, value3, "…1");
                    return Name1.Name8(new Name9(value3[0].Name10().Count, value1), value3[0].Name11.Name12);
                }
            // END_CITED
                    public static Name1 Name7(Name3 value20, global::System.Collections.Generic.IReadOnlyList<Name1> value21, string value22) { return default!; }
                }
                public unsafe partial class Name21 : global::System.Collections.Generic.IReadOnlyList<Name23>
                {
                    public int Count { get; }
                    public Name23 this[int value23] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name23> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial struct Name22 : global::System.IEquatable<Name22>
                {
                    public bool Equals(Name22 value24) { return default!; }
                }
                public unsafe readonly partial record struct Name23
                {
                }
                public unsafe delegate Name15 Name3(global::System.Collections.Generic.IReadOnlyList<Name15> value25);
                internal static unsafe partial class Name4
                {
                    public static bool Name5(float value26) { return default!; }
                }
                public unsafe partial class Name9 : global::System.Collections.Generic.IReadOnlyList<Name2>
                {
                    public Name9(int value27, global::System.Collections.Generic.IEnumerable<Name2> value28) { }
                    public int Name17 { get; }
                    public int Count { get; }
                    public Name2 this[int value29] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name2> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
            }

            """";

        private const string Source0457 =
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
            namespace CanonicalCase_0457
            {
                public unsafe readonly partial struct Name1
                {
                    public Name28 Name6 { get; }
                    public bool Name5 { get; }
                    public Name29 Name14() { return default!; }
                }
                public enum Name11
                {
                    Name12 = 1,
                    Name31 = 2,
                    Name32 = 3,
                    Name13 = 4,
                    Name33 = 5,
                    Name34 = 6,
                    Name35 = 7,
                    Name36 = 8,
                    Name37 = 9,
                    Name38 = 10,
                    Name39 = 11,
                }
                internal static unsafe partial class Name16
                {
                    public static float Name17(float value21) { return default!; }
                }
                internal static unsafe partial class Name18
                {
                        internal static void Name19(Span<float> value19, int value20)
                {
                    if (value19.Length < value20)
                    {
                        throw new ArgumentException(
                            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"…1{value20}…2{value19.Length}…3"),
                            nameof(value19));
                    }
                }
                }
                internal unsafe partial class Name25
                {
            // BEGIN_CITED
                
                
                
                
                
                
                
                
                
                internal bool Name24(
                    ReadOnlySpan<Name1> value1,
                    bool value2,
                    Span<float> value3,
                    out int value4)
                {
                    value4 = 0;
                    var value5 = Name2.Name3;
                    if (value1.Length != (value2 ? value5 + 1 : value5 + 2) || !Name4())
                        return false;
                    var value6 = -1;
                    for (var value7 = 0; value7 < value5; value7++)
                    {
                        var value8 = value1[value7];
                        if (!value8.Name5 || !value8.Name6.Name7.Name8)
                            return false;
                        if (!Name9[value7])   // <- MUST-NOT-FIRE here
                        {
                            if (value8.Name6.Name10 != Name11.Name12)
                                return false;
                            continue;
                        }

                        if (value8.Name6.Name10 != Name11.Name13)
                            return false;
                        var value9 = value8.Name14().Count;
                        if (value6 >= 0 && value6 != value9)
                            return false;
                        value6 = value9;
                    }

                    if (!Name15(value1[value5], out var value10) || value10 < 1f || value10 > int.MaxValue ||
                        value10 != Name16.Name17(value10))
                    {
                        return false;
                    }

                    var value11 = (int)value10;
                    var value12 = 0f;
                    if (!value2 && !Name15(value1[value5 + 1], out value12))
                        return false;
                    if (value6 < value11)
                        return false;

                    Name18.Name19(value3, value6);
                    var value13 = value1.ToArray();
                    
                    
                    var value14 = value2 ? System.Runtime.InteropServices.MemoryMarshal.Cast<float, bool>(value3)[..value6] : default;
                    var value15 = value2 ? default : value3[..value6];
                    var value16 = value14;
                    if (Name20 is not null)
                    {
                        var value17 = Name20.Name21(value13);
                        Name20.Name22(value17, value13, value6, value11, value12, value15, value16);
                    }
                    else if (!Name23(value13, value6, value11, value12, value15, value16))
                    {
                        return false;
                    }

                    if (value2)
                    {
                        for (var value18 = value6 - 1; value18 >= 0; value18--)
                            value3[value18] = value14[value18] ? 1f : 0f;
                    }

                    value4 = value6;
                    return true;
                }
            // END_CITED
                    private readonly Name26 Name2 = default!;
                    private readonly bool[] Name9 = default!;
                    private readonly Name30? Name20 = default!;
                    private bool Name4() { return default!; }
                    private static bool Name15(Name1 value22, scoped out float value23) { value23 = default!; return default!; }
                    private bool Name23(global::System.Collections.Generic.IReadOnlyList<Name1> value24, int value25, int value26, float value27, global::System.Span<float> value28, global::System.Span<bool> value29) { return default!; }
                }
                public unsafe partial class Name26
                {
                    public int Name3 { get; }
                }
                public unsafe readonly partial record struct Name27
                {
                    public bool Name8 { get; }
                }
                public unsafe readonly partial record struct Name28
                {
                    public Name11 Name10 { get; init; }
                    public Name27 Name7 { get; init; }
                }
                public unsafe partial class Name29 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value30] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                internal abstract unsafe partial class Name30
                {
                    internal virtual object? Name21(global::System.Collections.Generic.IReadOnlyList<Name1> value31) { return default!; }
                    internal abstract void Name22(object? value32, global::System.Collections.Generic.IReadOnlyList<Name1> value33, int value34, int value35, float value36, global::System.Span<float> value37, global::System.Span<bool> value38);
                }
            }

            """";

        private const string Source0458 =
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
            namespace CanonicalCase_0458
            {
                internal enum Name1
                {
                    Name4 = 0,
                    Name5 = 1,
                    Name6 = 2,
                    Name7 = 3,
                    Name8 = 4,
                }
                internal static unsafe partial class Name3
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
                        
                        
                        if (Enum.TryParse<Name1>(value5.GetProperty("…8").GetString(), ignoreCase: true, out var value7))
                            value3[value6] = value7;
                    }

                    return value3;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0459 =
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
            namespace CanonicalCase_0459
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
                            if (value29.Name29 != Name30.Name36)   // <- MUST-NOT-FIRE here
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
                            if (value40 > 0)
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
                    private static int Name54(Name140 value100, Name141.Name159 value101, Name139 value102, Name5 value103) { return default!; }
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

        private const string Source0460 =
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
            namespace CanonicalCase_0460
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
                            if (value32.Name29 != Name30.Name36 || value8.Name45[value32.Name25])   // <- MUST-NOT-FIRE here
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
                            if (value40 > 0)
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
                    private static int Name54(Name140 value100, Name141.Name159 value101, Name139 value102, Name5 value103) { return default!; }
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

        private const string Source0461 =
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
            namespace CanonicalCase_0461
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
                        if (value7.Name8 != Name9.Name10 || value2.Name11[value7.Name12])   // <- MUST-NOT-FIRE here
                            continue;
                        var value8 = Name1.Name13(value7.Name14!, value3.Name15, value3.Name16, value4);
                        value5[value7.Name12] = value8;
                        if (value8.Name17 == 1u && value3.Name15 != 1)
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

        private const string Source0462 =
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
            namespace CanonicalCase_0462
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name3 Name2 { get; init; }
                }
                public enum Name3
                {
                    Name8 = 1,
                    Name9 = 2,
                    Name10 = 3,
                    Name4 = 4,
                    Name11 = 5,
                    Name12 = 6,
                    Name13 = 7,
                    Name14 = 8,
                    Name15 = 9,
                    Name16 = 10,
                    Name5 = 11,
                }
                public unsafe partial class Name7 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name6(
                    Name1[] value1,
                    int[] value2)
                {
                    var value3 = -1;
                    for (var value4 = 0; value4 < value1.Length; value4++)
                    {
                        if (value1[value4].Name2 is not (Name3.Name4 or Name3.Name5))   // <- MUST-NOT-FIRE here
                            continue;
                        if (value3 < 0)
                            value3 = value2[value4];
                        else if (value3 != value2[value4])
                            return true;
                    }
                    return false;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0463 =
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
            namespace CanonicalCase_0463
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
                        if (value21.Name24 != Name25.Name26)   // <- MUST-NOT-FIRE here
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

        private const string Source0464 =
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
            namespace CanonicalCase_0464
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
                        if (value22.Name24 != Name25.Name26 || value10.Name28[value22.Name17])   // <- MUST-NOT-FIRE here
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

        private const string Source0465 =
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
            namespace CanonicalCase_0465
            {
                public unsafe partial class Name1
                {
                    public int Name6 { get; }
                    public Name3 Name2 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name5 { get; }
                }
                public enum Name3
                {
                    Name9 = 0,
                    Name10 = 1,
                    Name4 = 2,
                }
                public unsafe partial class Name8 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static int Name7(IReadOnlyList<Name1> value1)
                {
                    var value2 = new int[value1.Count];
                    var value3 = new int[value1.Count + 1];
                    var value4 = 0;
                    foreach (var value5 in value1)
                    {
                        if (value5.Name2 != Name3.Name4)   // <- MUST-NOT-FIRE here
                            continue;
                        var value6 = 1;
                        for (var value7 = 0; value7 < value5.Name5.Count; value7++)
                        {
                            var value8 = value2[value5.Name5[value7]] + 1;
                            if (value8 > value6)
                                value6 = value8;
                        }
                        value2[value5.Name6] = value6;
                        value3[value6]++;
                        if (value3[value6] > value4)
                            value4 = value3[value6];
                    }
                    return value4;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0466 =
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
            namespace CanonicalCase_0466
            {
                public unsafe readonly partial struct Name1
                {
                    public Name2 Name5 { get; }
                    public static Name1 Name10(Name2 value7, string value8) { return default!; }
                    public Name14 Name9() { return default!; }
                }
                internal unsafe partial class Name12
                {
            // BEGIN_CITED
                private bool Name11(
                    IReadOnlyList<Name1> value1,
                    Name2 value2,
                    out int value3,
                    out Name1 value4)
                {
                    value3 = -1;
                    for (var value5 = 0; value5 < Name3.Name4; value5++)
                    {
                        if (value1[value5].Name5.Name6 != Name7.Name8)   // <- MUST-NOT-FIRE here
                            continue;
                        var value6 = value1[value5].Name9().Count;
                        if (value3 < 0)
                        {
                            value3 = value6;
                        }
                        else if (value3 != value6)
                        {
                            value4 = Name1.Name10(value2, "…1");
                            return false;
                        }
                    }
                    value4 = default;
                    return true;
                }
            // END_CITED
                    private readonly Name13 Name3 = default!;
                }
                public unsafe partial class Name13
                {
                    public int Name4 { get; }
                }
                public unsafe partial class Name14 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value9] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name7 Name6 { get; init; }
                }
                public enum Name7
                {
                    Name15 = 1,
                    Name16 = 2,
                    Name17 = 3,
                    Name8 = 4,
                    Name18 = 5,
                    Name19 = 6,
                    Name20 = 7,
                    Name21 = 8,
                    Name22 = 9,
                    Name23 = 10,
                    Name24 = 11,
                }
            }

            """";

        private const string Source0467 =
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
            namespace CanonicalCase_0467
            {
                public unsafe readonly partial struct Name1
                {
                    public Name16 Name7 { get; }
                    public bool Name8 { get; }
                    public string? Name9 { get; }
                    public static Name1 Name10(Name16 value14, string value15) { return default!; }
                }
                public unsafe partial class Name15
                {
            // BEGIN_CITED
                
                
                
                internal Name1 Name13(IReadOnlyList<Name1> value1, Name2 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    Name3(value1.Count);
                    var value4 = Name4(Name5.Name6(value1, value3 => value3.Name7));
                    var value5 = -1;
                    for (var value6 = 0; value6 < value1.Count; value6++)
                    {
                        if (value1[value6].Name8)   // <- MUST-NOT-FIRE here
                            continue;
                        value5 = value6;
                        break;
                    }
                    if (value5 >= 0)
                    {
                        var value7 = value1[value5];
                        var value8 = value7.Name9 ?? "…1";
                        return Name1.Name10(value4, value8);
                    }

                    Name1 value9;
                    try
                    {
                        value9 = value2(value1);
                    }
                    catch (ArithmeticException value10)
                    {
                        return Name1.Name10(value4, value10.Message);
                    }
                    catch (ArgumentOutOfRangeException value11)
                    {
                        return Name1.Name10(value4, value11.Message);
                    }
                    catch (IndexOutOfRangeException value12)
                    {
                        return Name1.Name10(value4, value12.Message);
                    }
                    if (!value4.Name11(value9.Name7))
                    {
                        throw new InvalidOperationException(
                            $"…2{Name12}…3{value9.Name7}…4{value4}…5");
                    }
                    
                    
                    return value9.Name8 || value9.Name7 == value4 ? value9 : Name1.Name10(value4, value9.Name9!);
                }
            // END_CITED
                    private readonly Name17 Name4 = default!;
                    public int Name14 { get; }
                    public string Name12 { get; }
                        private void Name3(int value13)
                {
                    if (value13 != Name14)
                        throw new ArgumentException($"…1{Name12}…2{Name14}…3{value13}…4");
                }
                }
                public unsafe readonly partial record struct Name16
                {
                    public bool Name11(Name16 value16) { return default!; }
                }
                public unsafe delegate Name16 Name17(global::System.Collections.Generic.IReadOnlyList<Name16> value17);
                public unsafe delegate Name1 Name2(global::System.Collections.Generic.IReadOnlyList<Name1> value18);
                internal static unsafe partial class Name5
                {
                    public static TParam1[] Name6<TParam2, TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam2> value19, global::System.Func<TParam2, TParam1> value20) { return default!; }
                }
            }

            """";

        private const string Source0468 =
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
            namespace CanonicalCase_0468
            {
                public unsafe readonly partial struct Name1
                {
                    public Name2 Name6 { get; }
                    public static Name1 Name12(Name2 value11, string value12) { return default!; }
                    public float Name15() { return default!; }
                    public Name22 Name10() { return default!; }
                    public Name23 Name11() { return default!; }
                }
                internal static unsafe partial class Name13
                {
                        internal static int Name14(float value8)
                {
                    var value9 = Name17(value8);
                    return value9 > 0 ? value9 : throw new ArgumentOutOfRangeException(nameof(value8));
                }
                        private static int Name17(float value10)
                {
                    if (value10 < 0f || value10 > int.MaxValue || value10 != Name18.Name19(value10))
                        throw new ArgumentOutOfRangeException(nameof(value10));
                    return (int)value10;
                }
                }
                internal static unsafe partial class Name18
                {
                    public static float Name19(float value13) { return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name8 Name7 { get; init; }
                }
                internal unsafe partial class Name20
                {
            // BEGIN_CITED
                private bool Name16(
                    IReadOnlyList<Name1> value1,
                    Name2 value2,
                    out int value3,
                    out int value4,
                    out Name1 value5)
                {
                    value3 = -1;
                    for (var value6 = 0; value6 < Name3.Name4; value6++)
                    {
                        if (!Name5[value6])   // <- MUST-NOT-FIRE here
                            continue;
                        var value7 = value1[value6].Name6.Name7 == Name8.Name9
                            ? value1[value6].Name10().Count
                            : value1[value6].Name11().Count;
                        if (value3 < 0)
                        {
                            value3 = value7;
                        }
                        else if (value3 != value7)
                        {
                            value4 = 0;
                            value5 = Name1.Name12(value2, "…1");
                            return false;
                        }
                    }
                    value4 = Name13.Name14(value1[Name3.Name4].Name15());
                    if (value4 > value3)
                    {
                        value5 = Name1.Name12(value2, "…2");
                        return false;
                    }
                    value5 = default;
                    return true;
                }
            // END_CITED
                    private readonly Name21 Name3 = default!;
                    private readonly bool[] Name5 = default!;
                }
                public unsafe partial class Name21
                {
                    public int Name4 { get; }
                }
                public unsafe partial class Name22 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value14] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name23 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value15] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public enum Name8
                {
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name9 = 4,
                    Name27 = 5,
                    Name28 = 6,
                    Name29 = 7,
                    Name30 = 8,
                    Name31 = 9,
                    Name32 = 10,
                    Name33 = 11,
                }
            }

            """";

        private const string Source0469 =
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
            namespace CanonicalCase_0469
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
                        if (value7[value9])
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
                        if (!value7[value17])   // <- MUST-NOT-FIRE here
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

        private const string Source0470 =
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
            namespace CanonicalCase_0470
            {
                public unsafe readonly partial record struct Name1
                {
                    public float Name2 { get; init; }
                    public float Name3 { get; init; }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static int Name4(Name1 value1, Name1 value2)
                {
                    if (value1.Name2 < value2.Name2)   // <- MUST-NOT-FIRE here
                        return -1;
                    if (value1.Name2 > value2.Name2)
                        return 1;
                    return value1.Name3 < value2.Name3 ? -1 : value1.Name3 > value2.Name3 ? 1 : 0;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0471 =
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
            namespace CanonicalCase_0471
            {
                public unsafe readonly partial record struct Name1
                {
                    public float Name2 { get; init; }
                    public float Name3 { get; init; }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static int Name4(Name1 value1, Name1 value2)
                {
                    if (value1.Name2 < value2.Name2)
                        return -1;
                    if (value1.Name2 > value2.Name2)   // <- MUST-NOT-FIRE here
                        return 1;
                    return value1.Name3 < value2.Name3 ? -1 : value1.Name3 > value2.Name3 ? 1 : 0;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0472 =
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
            namespace CanonicalCase_0472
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
                            if (value6.Name5 < value7.Name5)   // <- MUST-NOT-FIRE here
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
                        if (value11 == value12)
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

        private const string Source0473 =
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
            namespace CanonicalCase_0473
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
                            if (value6.Name5 > value7.Name5)   // <- MUST-NOT-FIRE here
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
                        if (value11 == value12)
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

        private const string Source0474 =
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
            namespace CanonicalCase_0474
            {
                internal static unsafe partial class Name1
                {
                    public static float Name2(float value3) { return default!; }
                }
                internal static unsafe partial class Name4
                {
            // BEGIN_CITED
                private static bool Name3(float value1, out int value2)
                {
                    if (value1 is >= int.MinValue and <= int.MaxValue && value1 == Name1.Name2(value1))   // <- MUST-NOT-FIRE here
                    {
                        value2 = (int)value1;
                        return true;
                    }
                    value2 = 0;
                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0475 =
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
            namespace CanonicalCase_0475
            {
                public unsafe readonly partial record struct Name1
                {
                    public float Name4 { get; init; }
                    public float Name3 { get; init; }
                }
                internal static unsafe partial class Name5
                {
                    public static bool Name6(float value9) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                    public static bool Name7(IReadOnlyList<Name1> value1, Name1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value3 = false;
                    for (var value4 = 0; value4 < value1.Count; value4++)
                    {
                        var value5 = value4 == 0 ? value1.Count - 1 : value4 - 1;
                        var value6 = value1[value4];
                        var value7 = value1[value5];
                        if (Name2(value2, value6, value7) == 0f)   // <- MUST-NOT-FIRE here
                            return true;
                        if ((value6.Name3 > value2.Name3) != (value7.Name3 > value2.Name3))
                        {
                            
                            var value8 = (value7.Name4 - value6.Name4) * (value2.Name3 - value6.Name3) / (value7.Name3 - value6.Name3) + value6.Name4;
                            if (!Name5.Name6(value8))
                                throw new OverflowException("…1");
                            if (value2.Name4 < value8)
                                value3 = !value3;
                        }
                    }

                    return value3;
                }
            // END_CITED
                    public static float Name2(Name1 value10, Name1 value11, Name1 value12) { return default!; }
                }
            }

            """";

        private const string Source0476 =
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
            namespace CanonicalCase_0476
            {
                public unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name11>
                {
                    private readonly Name11[] value19;
                    public Name1(int value17, global::System.Collections.Generic.IEnumerable<Name11> value18)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(value17);
                        ArgumentNullException.ThrowIfNull(value18);
                        Name2 = value17;
                        value19 = global::System.Linq.Enumerable.ToArray(value18);
                    }
                    public int Name2 { get; }
                    public int Count => value19.Length;
                    public Name11 this[int value9] => value19[value9];
                    public global::System.Collections.Generic.IEnumerator<Name11> GetEnumerator() => ((global::System.Collections.Generic.IEnumerable<Name11>)value19).GetEnumerator();
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => value19.GetEnumerator();
                }
                public static unsafe partial class Name10
                {
            // BEGIN_CITED
                    public static bool Name9(Name1 value1, out float[] value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    value2 = new float[value1.Name2];
                    if (value1.Name2 == 1)   // <- MUST-FIRE here
                        return true;
                    var value3 = value1.Name2 - 1;
                    var value4 = new float[value3 * value3];
                    var value5 = new float[value3];
                    foreach (var value6 in value1)
                    {
                        if (value6.Name3 != 0)
                        {
                            value4[(value6.Name3 - 1) * value3 + value6.Name3 - 1] += 1f;
                            value5[value6.Name3 - 1] -= value6.Name4;
                        }

                        if (value6.Name5 != 0)
                        {
                            value4[(value6.Name5 - 1) * value3 + value6.Name5 - 1] += 1f;
                            value5[value6.Name5 - 1] += value6.Name4;
                        }

                        if (value6.Name3 != 0 && value6.Name5 != 0)
                        {
                            value4[(value6.Name3 - 1) * value3 + value6.Name5 - 1] -= 1f;
                            value4[(value6.Name5 - 1) * value3 + value6.Name3 - 1] -= 1f;
                        }
                    }

                    if (!Name6.Name7(new Name8(value3, value3, value4, true), value5, out var value7))
                        return false;
                    for (var value8 = 0; value8 < value7.Length; value8++)
                        value2[value8 + 1] = value7[value8];
                    return true;
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name11
                {
                    public int Name3 { get; init; }
                    public int Name5 { get; init; }
                    public float Name4 { get; init; }
                }
                public static unsafe partial class Name6
                {
                    public static bool Name7(Name8 value10, global::System.Collections.Generic.IReadOnlyList<float> value11, scoped out float[] value12) { value12 = default!; return default!; }
                }
                public unsafe partial class Name8
                {
                    internal Name8(int value13, int value14, float[] value15, bool value16) { }
                }
            }

            """";

        private const string Source0477 =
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
            namespace CanonicalCase_0477
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                
                internal static bool Name2(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    int value4,
                    int value5,
                    int value6,
                    float value7,
                    out float value8)
                {
                    value8 = 0f;
                    for (long value9 = value5; value9 <= value6; value9++)
                    {
                        if (!Name1(value3, value4, value9))
                            return false;
                        var value10 = (int)(value4 + value9);
                        if (!value2[value10])
                            return false;
                        if (value1[value10] != 0f)   // <- MUST-NOT-FIRE here
                        {
                            value8 = value9;
                            return true;
                        }
                    }
                    value8 = value7;
                    return true;
                }
            // END_CITED
                    internal static bool Name1(global::System.ReadOnlySpan<float> value11, int value12, long value13) { return default!; }
                }
            }

            """";

        private const string Source0478 =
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
            namespace CanonicalCase_0478
            {
                internal static unsafe partial class Name1
                {
                    internal const int Name3 = 4;
                    internal static bool Name2 { get; }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static bool Name4(ReadOnlySpan<float> value1)
                {
                    var value2 = 0;
                    if (Name1.Name2 && value1.Length >= Name1.Name3)
                    {
                        for (; value2 <= value1.Length - Name1.Name3; value2 += Name1.Name3)
                        {
                            var value3 = Vector128.Create<float>(value1[value2..]);
                            if (!Vector128.EqualsAll(value3, value3))
                                return true;
                        }
                    }

                    for (; value2 < value1.Length; value2++)
                    {
                        if (float.IsNaN(value1[value2]))   // <- MUST-NOT-FIRE here
                            return true;
                    }

                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0479 =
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
            namespace CanonicalCase_0479
            {
                internal static unsafe partial class Name4
                {
            // BEGIN_CITED
                public static bool Name3(ulong value1, ulong value2)
                {
                    if (Name1(value1) || Name1(value2)) return false;
                    if (((value1 | value2) & 0x7FFFFFFFFFFFFFFFUL) == 0UL) return true;   // <- MUST-NOT-FIRE here
                    return Name2(value1) <= Name2(value2);
                }
            // END_CITED
                    public static bool Name1(ulong value3) { return default!; }
                    public static long Name2(ulong value4) { return default!; }
                }
            }

            """";

        private const string Source0480 =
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
            namespace CanonicalCase_0480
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
                        if (value1[value4].Name2 != Name3.Name4 || value2[value4] <= 0)
                            continue;
                        if (value3 == 0)
                            value3 = value2[value4];
                        else if (value3 != value2[value4])   // <- MUST-NOT-FIRE here
                            return true;
                    }
                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0481 =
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
            namespace CanonicalCase_0481
            {
                public unsafe partial class Name1
                {
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, Name6> Name3 { get; }
                }
                public unsafe readonly partial struct Name2
                {
                }
                public unsafe partial class Name5 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name4(
                    Name1 value1,
                    IReadOnlyDictionary<string, Name2>? value2)
                {
                    if (value1.Name3.Count == 0)   // <- MUST-NOT-FIRE here
                        return true;
                    if (value2 is null)
                        return false;
                    foreach (var value3 in value1.Name3.Keys)
                        if (!value2.ContainsKey(value3))
                            return false;
                    return true;
                }
            // END_CITED
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name6
                {
                }
            }

            """";

        private const string Source0482 =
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
            namespace CanonicalCase_0482
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name3 Name2 { get; init; }
                }
                public enum Name3
                {
                    Name8 = 1,
                    Name9 = 2,
                    Name10 = 3,
                    Name4 = 4,
                    Name11 = 5,
                    Name12 = 6,
                    Name13 = 7,
                    Name14 = 8,
                    Name15 = 9,
                    Name16 = 10,
                    Name5 = 11,
                }
                public unsafe partial class Name7 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name6(
                    Name1[] value1,
                    int[] value2)
                {
                    var value3 = -1;
                    for (var value4 = 0; value4 < value1.Length; value4++)
                    {
                        if (value1[value4].Name2 is not (Name3.Name4 or Name3.Name5))
                            continue;
                        if (value3 < 0)
                            value3 = value2[value4];
                        else if (value3 != value2[value4])   // <- MUST-NOT-FIRE here
                            return true;
                    }
                    return false;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0483 =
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
            namespace CanonicalCase_0483
            {
                public unsafe readonly partial struct Name1
                {
                    public Name9 Name2 { get; }
                    public float Name6() { return default!; }
                }
                public enum Name4
                {
                    Name5 = 1,
                    Name10 = 2,
                    Name11 = 3,
                    Name12 = 4,
                    Name13 = 5,
                    Name14 = 6,
                    Name15 = 7,
                    Name16 = 8,
                    Name17 = 9,
                    Name18 = 10,
                    Name19 = 11,
                }
                public unsafe partial class Name8 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name7(
                    IReadOnlyList<Name1?> value1,
                    int value2,
                    out float value3)
                {
                    if ((uint)value2 < (uint)value1.Count &&   // <- MUST-NOT-FIRE here
                        value1[value2] is { } value4 &&
                        value4.Name2.Name3 == Name4.Name5)
                    {
                        value3 = value4.Name6();
                        return true;
                    }
                    value3 = 0f;
                    return false;
                }
            // END_CITED
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name9
                {
                    public Name4 Name3 { get; init; }
                }
            }

            """";

        private const string Source0484 =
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
            namespace CanonicalCase_0484
            {
                public unsafe readonly partial struct Name1
                {
                }
                internal static unsafe partial class Name3
                {
                    public static float Name4(float value5) { return default!; }
                }
                public unsafe partial class Name6 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name5(
                    IReadOnlyList<Name1?> value1,
                    int value2,
                    out int value3)
                {
                    if (Name2(value1, value2, out var value4) &&   // <- MUST-NOT-FIRE here
                        value4 >= int.MinValue && value4 <= int.MaxValue &&
                        value4 == Name3.Name4(value4))
                    {
                        value3 = (int)value4;
                        return true;
                    }
                    value3 = 0;
                    return false;
                }
            // END_CITED
                    public void Dispose() { }
                    private static bool Name2(global::System.Collections.Generic.IReadOnlyList<Name1?> value6, int value7, scoped out float value8) { value8 = default!; return default!; }
                }
            }

            """";

        private const string Source0485 =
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
            namespace CanonicalCase_0485
            {
                public unsafe partial class Name1
                {
                    public int Name5 { get; }
                    public string Name4 { get; }
                    public Name13 Name6 { get; }
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                    public static bool Name10(string value1, out string value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    value2 = string.Empty;
                    const string value3 = "…1";
                    if (!value1.StartsWith(value3, StringComparison.Ordinal) || !value1.EndsWith("…2", StringComparison.Ordinal))
                        return false;
                    var value4 = value1[value3.Length..^2];
                    var value5 = "…3" + value4 + "…4";
                    var value6 = "…5" + value4 + "…6";
                    Name1? value7 = null;
                    Name1? value8 = null;
                    var value9 = false;
                    foreach (var value10 in Name2.Name3)
                    {
                        if (string.Equals(value10.Name4, value1, StringComparison.Ordinal))
                            value7 = value10;
                        else if (string.Equals(value10.Name4, value5, StringComparison.Ordinal))
                            value8 = value10;
                        else if (string.Equals(value10.Name4, value6, StringComparison.Ordinal))
                            value9 = true;
                    }

                    if (value7 is null)
                        return false;
                    if (value8 is not null && value8.Name5 == value7.Name5 && value8.Name6.Name7 == Name8.Name9)   // <- MUST-NOT-FIRE here
                    {
                        value2 = value5;
                        return true;
                    }

                    if (!value9)
                        return false;
                    value2 = value6;
                    return true;
                }
            // END_CITED
                    public static Name12 Name2 { get; }
                }
                public unsafe partial class Name12
                {
                    public global::System.Collections.Generic.IReadOnlyList<Name1> Name3 { get; }
                }
                public unsafe partial class Name13
                {
                    public Name8 Name7 { get; }
                }
                public enum Name8
                {
                    Name9 = 0,
                    Name14 = 1,
                    Name15 = 2,
                    Name16 = 3,
                    Name17 = 4,
                    Name18 = 5,
                }
            }

            """";

        private const string Source0486 =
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
            namespace CanonicalCase_0486
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name5 Name4 { get; init; }
                    public Name25 Name9 { get; init; }
                    public int Name7 { get; init; }
                    public static Name1 Name8(Name25 value15 = default) { return default!; }
                }
                internal static unsafe partial class Name11
                {
                        public static void Name12(Name1 value12, Name5 value13)
                {
                    if (value12.Name4 != value13)
                        throw new InvalidOperationException($"…1{value13}…2{value12.Name4}…3");
                }
                }
                public static unsafe partial class Name18
                {
                    internal static Name20 Name19(Name26 value16, global::System.Collections.Generic.IReadOnlyList<Name1> value17, scoped out Name1 value18) { value18 = default!; return default!; }
                }
                internal enum Name20
                {
                    Name21 = 0,
                    Name28 = 1,
                    Name29 = 2,
                    Name30 = 3,
                    Name31 = 4,
                    Name32 = 5,
                    Name33 = 6,
                    Name34 = 7,
                }
                internal unsafe partial class Name23
                {
            // BEGIN_CITED
                
                
                private Name1 Name14(IReadOnlyList<Name1> value1, out int value2)
                {
                    var value3 = new Name1[Name2.Name3];
                    value2 = 0;
                    var value4 = 0;
                    var value5 = true;
                    for (var value6 = 0; value6 < Name2.Name3; value6++)
                    {
                        var value7 = value1[value6];
                        if (value7.Name4 != Name5.Name6)
                        {
                            value3[value6] = value7;
                            continue;
                        }
                        value4++;
                        if (value7.Name7 > 0)
                        {
                            if (value2 == 0)
                                value2 = value7.Name7;
                            else if (value2 != value7.Name7)   // <- MUST-FIRE here
                                value5 = false;
                        }
                        value3[value6] = Name1.Name8(value7.Name9);
                    }
                    if (value4 == 0)
                        throw new InvalidOperationException("…1");
                    if (!value5)
                        value2 = 0;
                    var value8 = Name2.Name10(value3);
                    Name11.Name12(value8, Name5.Name13);
                    return value8;
                }
            // END_CITED
                    // MathBlockElementwiseForm.cs:10-17 at MB 2b123eac: `source` is a readonly field assigned in the constructor from outside the analysed code.
                    private readonly Name24 Name2;
                    internal Name23(Name24 value40) { Name2 = value40; }
                }
                public unsafe partial class Name24
                {
                    private readonly Name27 Name17;
                    public int Name3 { get; }
                    public string Name22 { get; }
                    public Name26? Name16 { get; }
                    internal Name24(int value41, string value42, Name26? value43, Name27 value44) { Name3 = value41; Name22 = value42; Name16 = value43; Name17 = value44; }
                            public Name1 Name10(IReadOnlyList<Name1> value9)
                {
                    ArgumentNullException.ThrowIfNull(value9);
                    Name15(value9.Count);
                    if (Name16 is not { } value10)
                        return Name17(value9);
                    if (Name18.Name19(value10, value9, out var value11) == Name20.Name21)
                        return value11;
                    
                    _ = Name17(value9);
                    throw new InvalidOperationException($"…1{Name22}…2");
                }
                        private void Name15(int value14)
                {
                    if (value14 != Name3)
                        throw new ArgumentException($"…1{Name22}…2{Name3}…3{value14}…4");
                }
                }
                public unsafe readonly partial record struct Name25
                {
                }
                public unsafe partial record Name26
                {
                }
                public unsafe delegate Name1 Name27(global::System.Collections.Generic.IReadOnlyList<Name1> value19);
                public enum Name5
                {
                    Name13 = 1,
                    Name35 = 2,
                    Name36 = 3,
                    Name6 = 4,
                    Name37 = 5,
                    Name38 = 6,
                    Name39 = 7,
                    Name40 = 8,
                    Name41 = 9,
                    Name42 = 10,
                    Name43 = 11,
                }
            }

            """";

        private const string Source0487 =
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
            namespace CanonicalCase_0487
            {
                internal unsafe partial class Name3
                {
            // BEGIN_CITED
                
                private static bool Name2(long[] value1, int value2, int value3)
                {
                    var value4 = value3 - Name1;
                    var value5 = value4 >> 5;
                    var value6 = value4 & 31;
                    if ((value1[value5] & ((1L << value6) - 1L)) != 0L)   // <- MUST-NOT-FIRE here
                        return true;
                    for (var value7 = value2; value7 < value5; value7++)
                        if (value1[value7] != 0L)
                            return true;
                    return false;
                }
            // END_CITED
                    internal const int Name1 = -352;
                }
            }

            """";

        private const string Source0488 =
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
            namespace CanonicalCase_0488
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(Name6 value14, Name29 value15, int value16 = 0, int value17 = 0) { }
                    public Name6 Name5 { get; init; }
                    public Name29 Name10 { get; init; }
                    public int Name9 { get; init; }
                }
                internal static unsafe partial class Name12
                {
                        public static void Name13(Name1 value11, Name6 value12)
                {
                    if (value11.Name5 != value12)
                        throw new InvalidOperationException($"…1{value12}…2{value11.Name5}…3");
                }
                }
                internal enum Name15
                {
                    Name16 = 0,
                    Name32 = 1,
                }
                public static unsafe partial class Name22
                {
                    internal static Name24 Name23(Name30 value18, global::System.Collections.Generic.IReadOnlyList<Name1> value19, scoped out Name1 value20) { value20 = default!; return default!; }
                }
                internal enum Name24
                {
                    Name25 = 0,
                    Name33 = 1,
                    Name34 = 2,
                    Name35 = 3,
                    Name36 = 4,
                    Name37 = 5,
                    Name38 = 6,
                    Name39 = 7,
                }
                internal unsafe partial class Name27
                {
            // BEGIN_CITED
                
                
                private Name1 Name18(IReadOnlyList<Name1> value1, out int value2)
                {
                    var value3 = new Name1[Name2.Name3];
                    value2 = 0;
                    var value4 = true;
                    for (var value5 = 0; value5 < Name2.Name3; value5++)
                    {
                        var value6 = value1[value5];
                        if (!Name4[value5])
                        {
                            value3[value5] = value6;
                            continue;
                        }
                        if (value6.Name5 is not (Name6.Name7 or Name6.Name8))
                            throw new InvalidOperationException($"…1{value6.Name5}…2");
                        if (value6.Name9 > 0)
                        {
                            if (value2 == 0)
                                value2 = value6.Name9;
                            else if (value2 != value6.Name9)   // <- MUST-NOT-FIRE here
                                value4 = false;
                        }
                        value3[value5] = new Name1(value6.Name5, value6.Name10);
                    }
                    if (!value4)
                        value2 = 0;
                    var value7 = Name2.Name11(value3);
                    Name12.Name13(
                        value7,
                        Name14 == Name15.Name16 ? Name6.Name17 : Name6.Name7);
                    return value7;
                }
            // END_CITED
                    private readonly Name28 Name2 = default!;
                    private readonly Name15 Name14;
                    private readonly bool[] Name4 = default!;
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
                public unsafe partial class Name28
                {
                    private readonly Name31 Name21 = default!;
                    public int Name3 { get; }
                    public string Name26 { get; }
                    public Name30? Name20 { get; }
                            public Name1 Name11(IReadOnlyList<Name1> value8)
                {
                    ArgumentNullException.ThrowIfNull(value8);
                    Name19(value8.Count);
                    if (Name20 is not { } value9)
                        return Name21(value8);
                    if (Name22.Name23(value9, value8, out var value10) == Name24.Name25)
                        return value10;
                    
                    _ = Name21(value8);
                    throw new InvalidOperationException($"…1{Name26}…2");
                }
                        private void Name19(int value13)
                {
                    if (value13 != Name3)
                        throw new ArgumentException($"…1{Name26}…2{Name3}…3{value13}…4");
                }
                }
                public unsafe readonly partial record struct Name29
                {
                }
                public unsafe partial record Name30
                {
                }
                public unsafe delegate Name1 Name31(global::System.Collections.Generic.IReadOnlyList<Name1> value21);
                public enum Name6
                {
                    Name17 = 1,
                    Name40 = 2,
                    Name41 = 3,
                    Name7 = 4,
                    Name42 = 5,
                    Name43 = 6,
                    Name44 = 7,
                    Name45 = 8,
                    Name46 = 9,
                    Name47 = 10,
                    Name8 = 11,
                }
            }

            """";

        private const string Source0489 =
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
            namespace CanonicalCase_0489
            {
                public static unsafe partial class Name23
                {
            // BEGIN_CITED
                private static bool Name15(
                    Name1 value1,
                    out bool value2)
                {
                    value2 = false;
                    if (string.Equals(value1.Name2, Name3, StringComparison.Ordinal) &&   // <- MUST-NOT-FIRE here
                        value1.Name4.Length == 0 && Name5(value1.Name6) &&
                        (string.Equals(value1.Name7, "…1", StringComparison.Ordinal) || string.Equals(value1.Name7, "…2", StringComparison.Ordinal)))
                    {
                        value2 = string.Equals(value1.Name7, "…3", StringComparison.Ordinal);
                        return true;
                    }
                    Name8 value3;
                    try
                    {
                        value3 = Name9(value1, 0, false);
                    }
                    catch (FormatException)
                    {
                        return false;
                    }
                    if ((string.Equals(value3.Name10, "…4", StringComparison.Ordinal) &&
            string.Equals(value3.Name11, Name12, StringComparison.Ordinal)) ||
                        Name13(value3))
                    {
                        if (string.Equals(value3.Name14, "…5", StringComparison.Ordinal))
                        {
                            value2 = true;
                            return true;
                        }
                        if (string.Equals(value3.Name14, "…6", StringComparison.Ordinal))
                            return true;
                    }
                    return false;
                }
            // END_CITED
                    private const string Name17 = "…";
                    private const string Name3 = "…";
                        private static Name8 Name9(
                    Name1 value4,
                    int value5,
                    bool value6)
                {
                    if (Name16(value4, "…1", Name17))
                    {
                        Name18(value4);
                        var value7 = Name19(value4, "…2");
                        var value8 = Name19(value4, "…3");
                        return new Name8(
                            Name20(value4, value7),
                            value7,
                            value8);
                    }
                    if (Name16(value4, "…4", Name3))
                    {
                        if (value4.Name4.Length != 0)
                            throw new FormatException("…5");
                        var value9 = Name19(value4, "…6");
                        var value10 = value4.Name6.Trim();
                        if (value10.Length == 0)
                            throw new FormatException("…7");
                        return new Name8(
                            Name20(value4, value9),
                            value9,
                            value10);
                    }
                    if (value6 && string.Equals(value4.Name2, Name3, StringComparison.Ordinal) &&
                        value4.Name4.Length == 0 && Name5(value4.Name6) &&
                        Name21(value4.Name7, value5, out var value11))
                    {
                        return value11;
                    }
                    throw new FormatException("…8");
                }
                    private static string Name20(Name23.Name1 value15, string value16) { return default!; }
                    private static bool Name13(Name8 value17) { return default!; }
                    private static bool Name21(string value18, int value19, scoped out Name8 value20) { value20 = default!; return default!; }
                        private static string Name19(
                    Name1 value13,
                    string value14) =>
                    Name22(value13, value14) ??
                    throw new FormatException($"…1{value14}…2");
                    private static string? Name22(Name23.Name1 value21, string value22) { return default!; }
                        private static void Name18(Name1 value12)
                {
                    if (value12.Name4.Length != 0 || !Name5(value12.Name6))
                        throw new FormatException("…1");
                }
                    private static bool Name5(string value23) { return default!; }
                    private static bool Name16(Name23.Name1 value24, string value25, string value26) { return default!; }
                    public const string Name12 = "…";
                    private unsafe partial record Name1
                    {
                        public string Name7 { get; init; }
                        public string Name2 { get; init; }
                        public Name23.Name1[] Name4 { get; init; }
                        public string Name6 { get; init; }
                    }
                }
                public unsafe readonly partial record struct Name8
                {
                    public Name8(string value27, string value28, string value29) { }
                    public string Name11 { get; init; }
                    public string Name10 { get; init; }
                    public string Name14 { get; init; }
                }
            }

            """";

        [Fact(DisplayName = "CC-0440")]
        public Task CC0440Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0440",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0440);

        [Fact(DisplayName = "CC-0441")]
        public Task CC0441Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0441",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0441);

        [Fact(DisplayName = "CC-0442")]
        public Task CC0442Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0442",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0442);

        [Fact(DisplayName = "CC-0443")]
        public Task CC0443Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0443",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0443);

        [Fact(DisplayName = "CC-0444")]
        public Task CC0444Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0444",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0444);

        [Fact(DisplayName = "CC-0445")]
        public Task CC0445Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0445",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0445);

        [Fact(DisplayName = "CC-0446")]
        public Task CC0446Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0446",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0446);

        [Fact(DisplayName = "CC-0447")]
        public Task CC0447Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0447",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0447);

        [Fact(DisplayName = "CC-0448")]
        public Task CC0448Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0448",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0448);

        [Fact(DisplayName = "CC-0449")]
        public Task CC0449Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0449",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0449);

        [Fact(DisplayName = "CC-0450")]
        public Task CC0450Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0450",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0450);

        [Fact(DisplayName = "CC-0451")]
        public Task CC0451Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0451",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0451);

        [Fact(DisplayName = "CC-0452")]
        public Task CC0452Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0452",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0452);

        [Fact(DisplayName = "CC-0453")]
        public Task CC0453Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0453",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0453);

        [Fact(DisplayName = "CC-0454")]
        public Task CC0454Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0454",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0454);

        [Fact(DisplayName = "CC-0455")]
        public Task CC0455Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0455",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0455);

        [Fact(DisplayName = "CC-0456")]
        public Task CC0456Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0456",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0456);

        [Fact(DisplayName = "CC-0457")]
        public Task CC0457Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0457",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0457);

        [Fact(DisplayName = "CC-0458")]
        public Task CC0458Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0458",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0458);

        [Fact(DisplayName = "CC-0459")]
        public Task CC0459Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0459",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0459);

        [Fact(DisplayName = "CC-0460")]
        public Task CC0460Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0460",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0460);

        [Fact(DisplayName = "CC-0461")]
        public Task CC0461Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0461",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0461);

        [Fact(DisplayName = "CC-0462")]
        public Task CC0462Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0462",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0462);

        [Fact(DisplayName = "CC-0463")]
        public Task CC0463Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0463",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0463);

        [Fact(DisplayName = "CC-0464")]
        public Task CC0464Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0464",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0464);

        [Fact(DisplayName = "CC-0465")]
        public Task CC0465Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0465",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0465);

        [Fact(DisplayName = "CC-0466")]
        public Task CC0466Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0466",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0466);

        [Fact(DisplayName = "CC-0467")]
        public Task CC0467Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0467",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0467);

        [Fact(DisplayName = "CC-0468")]
        public Task CC0468Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0468",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0468);

        [Fact(DisplayName = "CC-0469")]
        public Task CC0469Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0469",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0469);

        [Fact(DisplayName = "CC-0470")]
        public Task CC0470Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0470",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0470);

        [Fact(DisplayName = "CC-0471")]
        public Task CC0471Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0471",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0471);

        [Fact(DisplayName = "CC-0472")]
        public Task CC0472Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0472",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0472);

        [Fact(DisplayName = "CC-0473")]
        public Task CC0473Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0473",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0473);

        [Fact(DisplayName = "CC-0474")]
        public Task CC0474Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0474",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0474);

        [Fact(DisplayName = "CC-0475")]
        public Task CC0475Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0475",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0475);

        [Fact(DisplayName = "CC-0476")]
        public Task CC0476Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0476",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0476);

        [Fact(DisplayName = "CC-0477")]
        public Task CC0477Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0477",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0477);

        [Fact(DisplayName = "CC-0478")]
        public Task CC0478Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0478",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0478);

        [Fact(DisplayName = "CC-0479")]
        public Task CC0479Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0479",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0479);

        [Fact(DisplayName = "CC-0480")]
        public Task CC0480Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0480",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0480);

        [Fact(DisplayName = "CC-0481")]
        public Task CC0481Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0481",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0481);

        [Fact(DisplayName = "CC-0482")]
        public Task CC0482Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0482",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0482);

        [Fact(DisplayName = "CC-0483")]
        public Task CC0483Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0483",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0483);

        [Fact(DisplayName = "CC-0484")]
        public Task CC0484Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0484",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0484);

        [Fact(DisplayName = "CC-0485")]
        public Task CC0485Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0485",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0485);

        [Fact(DisplayName = "CC-0486")]
        public Task CC0486Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0486",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0486);

        [Fact(DisplayName = "CC-0487")]
        public Task CC0487Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0487",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0487);

        [Fact(DisplayName = "CC-0488")]
        public Task CC0488Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0488",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0488);

        [Fact(DisplayName = "CC-0489")]
        public Task CC0489Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0489",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0489);
    }
}
