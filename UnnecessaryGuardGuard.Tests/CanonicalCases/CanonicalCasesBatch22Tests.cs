using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch22Tests
    {
        private const string Source0990 =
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
            namespace CanonicalCase_0990
            {
                public unsafe readonly partial record struct Name1
                {
                    public long Name5 { get; init; }
                    public bool Name4 { get; init; }
                }
                public unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name18(
                    Name1 value1,
                    Name2[] value2)
                {
                    if (Name3 != 0)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    if (!value1.Name4)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    long value3 = Math.Max(
                        16L * 1024 * 1024,
                        value1.Name5 / 8);
                    long value4 = checked(
                        value1.Name5 - value3);
                    if (value4 <= 0)
                    {
                        
                        throw new OutOfMemoryException(
                            "…2");
                    }

                    int value5 = Math.Min(
                        Name6.Length,
                        value2.Length);
                    for (int value6 = value5;
                        value6 >= 1;
                        value6--)
                    {
                        Name7[] value7 = Name8(
                            value2,
                            value6);
                        Name9[] value8 =
                            new Name9[value6];
                        long value9 = 0;
                        bool value10 = true;
                        for (int value11 = 0; value11 < value6; value11++)
                        {
                            Name1 value12 =
                                 Name10(
                                     value1,
                                     value7[value11],
                                     value6,
                                     value4,
                                     value11);
                            try
                            {
                                value8[value11] =
                                    Name6[value11].Name11(
                                        value12);
                                Name9 value13 =
                                    value8[value11];
                                if (value13.Name12 <= 0
                                    || value13.Name13 < 0
                                    || value13.Name14
                                        < value13.Name12)
                                {
                                    throw new InvalidOperationException(
                                        "…3");
                                }

                                value9 = checked(
                                    value9
                                    + value13.Name12
                                    + value13.Name13);
                                if (value9 > value4)
                                {
                                    value10 = false;
                                    break;
                                }
                            }
                            catch (OutOfMemoryException)
                            {
                                value10 = false;
                                break;
                            }
                        }

                        if (!value10)
                        {
                            continue;
                        }

                        Name3 = value6;
                        Name15 = value8;
                        Name16 = Name17(
                            value8,
                            value4,
                            value9);
                        return;
                    }

                    
                    throw new OutOfMemoryException(
                        "…4");
                }
            // END_CITED
                    private readonly Name19.Name20[] Name6 = default!;
                    private long[] Name16 = default!;
                    private Name9[] Name15 = default!;
                    private int Name3;
                    private static long[] Name17(Name9[] value14, long value15, long value16) { return default!; }
                    private static Name1 Name10(Name1 value17, Name19.Name7 value18, int value19, long value20, int value21) { return default!; }
                    private static Name19.Name7[] Name8(Name2[] value22, int value23) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name20 : global::System.IDisposable
                    {
                        internal Name9 Name11(Name1 value24) { return default!; }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name7
                    {
                    }
                }
                public unsafe readonly partial record struct Name2
                {
                }
                public unsafe readonly partial record struct Name9
                {
                    public long Name12 { get; init; }
                    public long Name13 { get; init; }
                    public long Name14 { get; init; }
                }
            }

            """";

        private const string Source0991 =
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
            namespace CanonicalCase_0991
            {
                public unsafe readonly partial record struct Name1
                {
                    public long Name5 { get; init; }
                    public bool Name4 { get; init; }
                }
                public unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name18(
                    Name1 value1,
                    Name2[] value2)
                {
                    if (Name3 != 0)
                    {
                        return;
                    }

                    if (!value1.Name4)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    long value3 = Math.Max(
                        16L * 1024 * 1024,
                        value1.Name5 / 8);
                    long value4 = checked(
                        value1.Name5 - value3);
                    if (value4 <= 0)
                    {
                        
                        throw new OutOfMemoryException(
                            "…2");
                    }

                    int value5 = Math.Min(
                        Name6.Length,
                        value2.Length);
                    for (int value6 = value5;
                        value6 >= 1;
                        value6--)
                    {
                        Name7[] value7 = Name8(
                            value2,
                            value6);
                        Name9[] value8 =
                            new Name9[value6];
                        long value9 = 0;
                        bool value10 = true;
                        for (int value11 = 0; value11 < value6; value11++)
                        {
                            Name1 value12 =
                                 Name10(
                                     value1,
                                     value7[value11],
                                     value6,
                                     value4,
                                     value11);
                            try
                            {
                                value8[value11] =
                                    Name6[value11].Name11(
                                        value12);
                                Name9 value13 =
                                    value8[value11];
                                if (value13.Name12 <= 0
                                    || value13.Name13 < 0
                                    || value13.Name14
                                        < value13.Name12)
                                {
                                    throw new InvalidOperationException(
                                        "…3");
                                }

                                value9 = checked(
                                    value9
                                    + value13.Name12
                                    + value13.Name13);
                                if (value9 > value4)
                                {
                                    value10 = false;
                                    break;
                                }
                            }
                            catch (OutOfMemoryException)   // <- MUST-NOT-FIRE here
                            {
                                value10 = false;
                                break;
                            }
                        }

                        if (!value10)
                        {
                            continue;
                        }

                        Name3 = value6;
                        Name15 = value8;
                        Name16 = Name17(
                            value8,
                            value4,
                            value9);
                        return;
                    }

                    
                    throw new OutOfMemoryException(
                        "…4");
                }
            // END_CITED
                    private readonly Name19.Name20[] Name6 = default!;
                    private long[] Name16 = default!;
                    private Name9[] Name15 = default!;
                    private int Name3;
                    private static long[] Name17(Name9[] value14, long value15, long value16) { return default!; }
                    private static Name1 Name10(Name1 value17, Name19.Name7 value18, int value19, long value20, int value21) { return default!; }
                    private static Name19.Name7[] Name8(Name2[] value22, int value23) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name20 : global::System.IDisposable
                    {
                        internal Name9 Name11(Name1 value24) { return default!; }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name7
                    {
                    }
                }
                public unsafe readonly partial record struct Name2
                {
                }
                public unsafe readonly partial record struct Name9
                {
                    public long Name12 { get; init; }
                    public long Name13 { get; init; }
                    public long Name14 { get; init; }
                }
            }

            """";

        private const string Source0992 =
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
            namespace CanonicalCase_0992
            {
                public unsafe readonly partial record struct Name1
                {
                    public long Name5 { get; init; }
                    public bool Name4 { get; init; }
                }
                public unsafe partial class Name19
                {
            // BEGIN_CITED
                private void Name18(
                    Name1 value1,
                    Name2[] value2)
                {
                    if (Name3 != 0)
                    {
                        return;
                    }

                    if (!value1.Name4)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    long value3 = Math.Max(
                        16L * 1024 * 1024,
                        value1.Name5 / 8);
                    long value4 = checked(
                        value1.Name5 - value3);
                    if (value4 <= 0)
                    {
                        
                        throw new OutOfMemoryException(
                            "…2");
                    }

                    int value5 = Math.Min(
                        Name6.Length,
                        value2.Length);
                    for (int value6 = value5;
                        value6 >= 1;
                        value6--)
                    {
                        Name7[] value7 = Name8(
                            value2,
                            value6);
                        Name9[] value8 =
                            new Name9[value6];
                        long value9 = 0;
                        bool value10 = true;
                        for (int value11 = 0; value11 < value6; value11++)
                        {
                            Name1 value12 =
                                 Name10(
                                     value1,
                                     value7[value11],
                                     value6,
                                     value4,
                                     value11);
                            try
                            {
                                value8[value11] =
                                    Name6[value11].Name11(
                                        value12);
                                Name9 value13 =
                                    value8[value11];
                                if (value13.Name12 <= 0
                                    || value13.Name13 < 0
                                    || value13.Name14
                                        < value13.Name12)
                                {
                                    throw new InvalidOperationException(
                                        "…3");
                                }

                                value9 = checked(
                                    value9
                                    + value13.Name12
                                    + value13.Name13);
                                if (value9 > value4)
                                {
                                    value10 = false;
                                    break;
                                }
                            }
                            catch (OutOfMemoryException)
                            {
                                value10 = false;
                                break;
                            }
                        }

                        if (!value10)   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        Name3 = value6;
                        Name15 = value8;
                        Name16 = Name17(
                            value8,
                            value4,
                            value9);
                        return;
                    }

                    
                    throw new OutOfMemoryException(
                        "…4");
                }
            // END_CITED
                    private readonly Name19.Name20[] Name6 = default!;
                    private long[] Name16 = default!;
                    private Name9[] Name15 = default!;
                    private int Name3;
                    private static long[] Name17(Name9[] value14, long value15, long value16) { return default!; }
                    private static Name1 Name10(Name1 value17, Name19.Name7 value18, int value19, long value20, int value21) { return default!; }
                    private static Name19.Name7[] Name8(Name2[] value22, int value23) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name20 : global::System.IDisposable
                    {
                        internal Name9 Name11(Name1 value24) { return default!; }
                        public void Dispose() { }
                    }
                    private unsafe partial class Name7
                    {
                    }
                }
                public unsafe readonly partial record struct Name2
                {
                }
                public unsafe readonly partial record struct Name9
                {
                    public long Name12 { get; init; }
                    public long Name13 { get; init; }
                    public long Name14 { get; init; }
                }
            }

            """";

        private const string Source0993 =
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
            namespace CanonicalCase_0993
            {
                public unsafe readonly partial record struct Name1
                {
                    public long Name2 { get; init; }
                    public long Name3 { get; init; }
                }
                public unsafe partial class Name5
                {
            // BEGIN_CITED
                private static long[] Name4(
                    Name1[] value1,
                    long value2,
                    long value3)
                {
                    long[] value5 = value1
                        .Select(
                            static value4 =>
                                value4.Name2)
                        .ToArray();
                    long value6 = checked(
                        value2 - value3);
                    long value8 = value1.Sum(
                        static value7 =>
                            value7.Name3
                            - value7.Name2);
                    if (value6 == 0
                        || value8 == 0)
                    {
                        return value5;
                    }

                    long value9 = 0;
                    for (int value10 = 0; value10 < value5.Length; value10++)
                    {
                        long value11 = value1[value10]
                            .Name3
                            - value1[value10]
                                .Name2;
                        long value12 = checked(
                            value6 * value11
                            / value8);
                        value5[value10] = checked(
                            value5[value10] + value12);
                        value9 = checked(
                            value9 + value12);
                    }

                    long value13 = value6 - value9;
                    for (int value14 = 0;
                        value13 != 0 && value14 < value5.Length;
                        value14++)
                    {
                        long value15 = value1[value14]
                            .Name3
                            - value5[value14];
                        if (value15 <= 0)   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }

                        long value16 = Math.Min(value15, value13);
                        value5[value14] = checked(
                            value5[value14] + value16);
                        value13 -= value16;
                    }

                    return value5;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0994 =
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
            namespace CanonicalCase_0994
            {
                public unsafe readonly partial record struct Name1
                {
                    private readonly int value50;
                    private readonly global::System.Collections.Generic.IReadOnlyList<long>? value51;
                    private readonly global::System.Collections.Generic.IReadOnlyList<Name66>? value52;
                    private readonly Name32? value53;
                    private readonly Name34? value54;
                    public Name1(string value55, Name9 value56, int value57, Name65 value58, long value59, long value60, long value61, long value62, double value63, int value64, long value65, long value66, long value67, double value68, int value69, int value70, long value71, int value72, Name28 value73, int value74, bool value75, string value76, global::System.Collections.Generic.IReadOnlyList<Name13> value77, Name5 value78, Name5 value79, long value80, int value81, int value82, int value83, double value84, long value85, long value86, long value87, long value88, long value89, long value90, global::System.Collections.Generic.IReadOnlyList<Name25>? value91, string? value92 = default, string? value93 = default, int value50 = 1, global::System.Collections.Generic.IReadOnlyList<long>? value51 = default, global::System.Collections.Generic.IReadOnlyList<Name66>? value52 = default, Name32? value53 = default, Name34? value54 = default) { }
                    public Name9 Name8 { get; init; }
                    public long Name18 { get; init; }
                    public int Name17 { get; init; }
                    public long Name41 { get; init; }
                    public long Name42 { get; init; }
                    public long Name19 { get; init; }
                    public int Name44 { get; init; }
                    public long Name45 { get; init; }
                    public int Name46 { get; init; }
                    public Name28 Name30 { get; init; }
                    public int Name27 { get; init; }
                    public bool Name21 { get; init; }
                    public global::System.Collections.Generic.IReadOnlyList<Name13> Name14 { get; init; }
                    public long Name54 { get; init; }
                    public long Name55 { get; init; }
                    public long Name56 { get; init; }
                    public long Name57 { get; init; }
                    public long Name58 { get; init; }
                    public long Name59 { get; init; }
                    public global::System.Collections.Generic.IReadOnlyList<Name25>? Name26 { get; init; }
                    public string? Name23 { get; init; }
                    public string? Name24 { get; init; }
                }
                public unsafe readonly partial record struct Name13
                {
                    public int Name15 { get; init; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public int Name37 { get; init; }
                    public long Name39 { get; init; }
                    public long Name22 { get; init; }
                    public double Name40 { get; init; }
                    public int Name43 { get; init; }
                    public Name65 Name38 { get; init; }
                    public bool Name12 { get; }
                }
                public unsafe readonly partial record struct Name25
                {
                }
                public enum Name28
                {
                    Name31 = 0,
                    Name67 = 1,
                    Name68 = 2,
                    Name69 = 3,
                    Name70 = 4,
                    Name71 = 5,
                    Name29 = 6,
                }
                public unsafe readonly partial record struct Name3
                {
                    public int Name16 { get; init; }
                }
                public unsafe readonly partial record struct Name32
                {
                }
                public unsafe readonly partial record struct Name34
                {
                }
                public static unsafe partial class Name47
                {
                    public static string Name48(global::System.Collections.Generic.IReadOnlyList<Name13> value94) { return default!; }
                }
                public unsafe readonly partial record struct Name5
                {
                    public long Name49 { get; init; }
                    public int Name50 { get; init; }
                    public int Name51 { get; init; }
                    public int Name52 { get; init; }
                    public double Name53 { get; init; }
                }
                public unsafe partial class Name64
                {
            // BEGIN_CITED
                private Name1 Name63(
                    Name2 value1,
                    Name3[] value2,
                    IReadOnlyList<Name4> value3,
                    Name5 value4,
                    Name5 value5)
                {
                    Name4? value7 =
                        value3.FirstOrDefault(
                            static value6 =>
                                value6.Name6 is not null);
                    Name1[] value10 = value3
                        .Where(
                            static value8 =>
                                value8.Name7 is not null)
                        .Select(
                            static value9 =>
                                value9.Name7!.Value)
                        .ToArray();
                    Name1? value11 = null;
                    foreach (Name1 value12 in value10)
                    {
                        if (value12.Name8
                            != Name9.Name10)
                        {
                            value11 = value12;
                            break;
                        }
                    }

                    Name9 value13 =
                        value7?.Name6 is not null
                            ? Name11(value7.Name6)
                            : value11?.Name8
                                ?? Name9.Name10;
                    bool value14 = value1.Name12;
                    Name13[] value17 = value14
                        ? value10
                            .SelectMany(
                                static value15 =>
                                    value15.Name14)
                            .OrderBy(
                                static value16 =>
                                    value16.Name15)
                            .ToArray()
                        : [];
                    bool value18 = !value14
                        || value17.Length == value2.Length;
                    if (value14 && value18)
                    {
                        for (int value19 = 0;
                            value19 < value17.Length;
                            value19++)
                        {
                            if (value17[value19].Name15   // <- MUST-NOT-FIRE here
                                != value2[value19].Name16)
                            {
                                value18 = false;
                                break;
                            }
                        }
                    }

                    int value21 = value10.Sum(
                        static value20 =>
                            value20.Name17);
                    long value23 = value10.Sum(
                        static value22 =>
                            value22.Name18);
                    long value25 = value10.Sum(
                        static value24 =>
                            value24.Name19);
                    bool value27 = value13
                            == Name9.Name10
                        && value18
                        && value10.Length == value3.Count
                        && value3.All(Name20)
                        && value10.All(
                            static value26 =>
                                value26.Name21)
                        && value21 == value2.Length
                        && value23
                            >= value1.Name22;
                    Exception? value28 = value7?.Name6;
                    string? value29 =
                        value28?.GetType().FullName
                        ?? value11?.Name23;
                    string? value30 =
                        value28?.Message
                        ?? value11?.Name24;
                    IReadOnlyList<Name25>? value33 = value10.Any(
                        static value31 =>
                            value31.Name26 is not null)
                        ? value10.SelectMany(
                                static value32 =>
                                    value32.Name26
                                    ?? [])
                            .ToArray()
                        : null;
                    int value35 =
                        value13 == Name9.Name10
                            ? value2[^1].Name16
                            : value10
                                .Select(
                                    static value34 =>
                                        value34.Name27)
                                .DefaultIfEmpty(-1)
                                .Max();
                    Name28 value36 =
                        value13 == Name9.Name10
                            ? Name28.Name29
                            : value11?.Name30
                                ?? Name28.Name31;
                    Name32 value37 =
                        Name33(
                            value1,
                            value10,
                            value5);
                    Name34? value38 =
                        Name35(
                            value1,
                            value3);
                    return new Name1(
                        Name36,
                        value13,
                        value1.Name37,
                        value1.Name38,
                        value1.Name39,
                        value1.Name22,
                        value23,
                        Math.Max(
                            0,
                            value23
                                - value1.Name22),
                        value1.Name40,
                        value21,
                        value10.Sum(
                            static value39 =>
                                value39.Name41),
                        value10.Sum(
                            static value40 =>
                                value40.Name42),
                        value25,
                        value25 == 0
                            ? 0
                            : value23
                                / (double)value25,
                        value1.Name43,
                        value10.Sum(
                            static value41 =>
                                value41.Name44),
                        value10.Sum(
                            static value42 =>
                                value42.Name45),
                        value10.Sum(
                            static value43 =>
                                value43.Name46),
                        value36,
                        value35,
                        value27,
                        value14
                            ? Name47.Name48(
                                value17)
                            : string.Empty,
                        value17,
                        value4,
                        value5,
                        Math.Max(
                            0,
                            value5.Name49
                                - value4.Name49),
                        Math.Max(
                            0,
                            value5.Name50
                                - value4.Name50),
                        Math.Max(
                            0,
                            value5.Name51
                                - value4.Name51),
                        Math.Max(
                            0,
                            value5.Name52
                                - value4.Name52),
                        Math.Max(
                            0,
                            value5.Name53
                                - value4.Name53),
                        value10.Sum(
                            static value44 =>
                                value44.Name54),
                        value10.Sum(
                            static value45 =>
                                value45.Name55),
                        value10.Sum(
                            static value46 =>
                                value46.Name56),
                        value10.Sum(
                            static value47 =>
                                value47.Name57),
                        value10.Sum(
                            static value48 =>
                                value48.Name58),
                        value10.Sum(
                            static value49 =>
                                value49.Name59),
                        value33,
                        value29,
                        value30,
                        value50: Name60,
                        value51: Name61,
                        value52: Name62,
                        value53: value37,
                        value54: value38);
                }
            // END_CITED
                    private long[] Name61 = default!;
                    private Name66[] Name62 = default!;
                    private int Name60;
                    public string Name36 { get; }
                    private static Name34? Name35(Name2 value95, global::System.Collections.Generic.IReadOnlyList<Name64.Name4> value96) { return default!; }
                    private Name32 Name33(Name2 value97, global::System.Collections.Generic.IReadOnlyList<Name1> value98, Name5 value99) { return default!; }
                    private static bool Name20(Name64.Name4 value100) { return default!; }
                    private static Name9 Name11(global::System.Exception value101) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name4 : global::System.IDisposable
                    {
                        internal Name1? Name7 { get; set; }
                        internal global::System.Exception? Name6 { get; set; }
                        public void Dispose() { }
                    }
                }
                public enum Name65
                {
                    Name72 = 0,
                    Name73 = 1,
                }
                public unsafe readonly partial record struct Name66
                {
                }
                public enum Name9
                {
                    Name10 = 0,
                    Name74 = 1,
                    Name75 = 2,
                    Name76 = 3,
                    Name77 = 4,
                    Name78 = 5,
                }
            }

            """";

        private const string Source0995 =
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
            namespace CanonicalCase_0995
            {
                public unsafe partial interface Name1 : global::System.IDisposable
                {
                }
                public unsafe readonly partial record struct Name10
                {
                }
                public unsafe partial interface Name3 : Name1
                {
                }
                public unsafe partial class Name7 : Name1
                {
                    public string Name11 { get; }
                    public Name8 Name12(Name9 value4, global::System.Action<Name10> value5) { return default!; }
                    public void Dispose() { }
                    private unsafe partial class Name6 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    internal Name6(
                        Name1 value1,
                        string value2,
                        int value3)
                    {
                        Name2 = value1;
                        if (value1 is Name3)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }

                        Name4 = new Thread(Name5)
                        {
                            IsBackground = true,
                            Name = $"{value2}…1{value3}"
                        };
                        Name4.Start();
                    }
            // END_CITED
                        private readonly Name1 Name2 = default!;
                        private readonly global::System.Threading.Thread? Name4 = default!;
                        private void Name5() { }
                        internal void Name13()
                        {
                            if (Name2 is Name3 queued)
                            {
                                queued.Dispose();
                                return;
                            }
                        
                            Name4!.Start();
                        }
                        public void Dispose() { }
                    }
                }
                public unsafe readonly partial record struct Name8
                {
                }
                public unsafe readonly partial record struct Name9
                {
                }
            }

            """";

        private const string Source0996 =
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
            namespace CanonicalCase_0996
            {
                public unsafe readonly partial record struct Name1
                {
                    internal nuint Name22 { get; }
                    public nuint Name23 { get; }
                }
                internal unsafe partial class Name10
                {
                    internal static Name10 Current { get; }
                }
                internal unsafe partial struct Name12
                {
                    internal Name12(Name10 value34) { }
                }
                public enum Name14
                {
                    Name15 = 0,
                    Name85 = 1,
                    Name86 = 2,
                    Name87 = 3,
                    Name88 = 4,
                    Name89 = 5,
                    Name90 = 6,
                }
                internal unsafe partial class Name18
                {
                    internal static Name18 Name19(Name10 value35, Name83 value36) { return default!; }
                }
                public unsafe partial class Name2
                {
                    private readonly global::System.Threading.Lock Name67 = default!;
                    private readonly Name79[] Name74 = default!;
                    private int Name78;
                    private int Name82;
                    private long Name75;
                    private bool Name76;
                    private long Name68;
                    private long Name80;
                    private long Name71;
                    private long Name69;
                    public long Name63 { get; }
                    public long Name64 { get; }
                        internal void Name29(nuint value21, long value22 = 0)
                {
                    if (!Name61(value21, out long value23, value22))
                    {
                        throw new Name62(
                            Name63, Name64, value21, value23);
                    }
                }
                    internal bool Name61(nuint value37, scoped out long value38, long value39 = 0L) { value38 = default!; return default!; }
                    internal void Name40(nuint value40, long value41 = 0L, Name65 value42 = (Name65)1, long value16 = 0L) { }
                    internal void Name58(nuint value43, long value44 = 0L) { }
                        internal void Name57(nuint value24, long value25 = 0,
                    Name65 value26 = Name65.Name66, long value20 = 0)
                {
                    if (value24 == 0)
                    {
                        return;
                    }

                    long value27 = checked((long)value24);
                    lock (Name67)
                    {
                        if (value27 > Name68 || Name69 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name68 -= value27;
                        Name69--;
                        Name70(ref Name71);
                        Name72(value26, value25, value24, value28: value20);
                    }

                    Name73();
                }
                    private void Name73() { }
                    internal void Name25(nuint value45, long value46) { }
                        private void Name72(Name65 value29, long value30, nuint value31,
                    nuint value32 = 0, long value28 = 0, long? value33 = null)
                {
                    if (Name74.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name75 == long.MaxValue)
                    {
                        Name76 = true;
                        Name77();
                        return;
                    }
                    Name75++;
                    Name74[Name78] = new Name79(
                        Name75, System.Diagnostics.Stopwatch.GetTimestamp(), Name63,
                        value30 == 0 ? null : value30, value29, value31, value32,
                        Name68, Name80, value28)
                    { Name81 = value33 };
                    Name78++;
                    if (Name78 == Name74.Length)
                    {
                        Name78 = 0;
                    }
                    if (Name82 == Name74.Length)
                    {
                        Name77();
                    }
                    else
                    {
                        Name82++;
                    }
                }
                    private void Name77() { }
                    private void Name70(ref long value47) { }
                }
                internal static unsafe partial class Name26
                {
                    internal static nuint Name27(nuint value48) { return default!; }
                }
                internal unsafe partial class Name30
                {
                    internal nint Name52 { get; }
                    internal static Name30 Name31(global::System.Runtime.InteropServices.SafeBuffer value49, nuint value50, nuint value51, long value52 = 0L) { return default!; }
                    internal void Name59() { }
                }
                internal static unsafe partial class Name32
                {
                    internal static bool Name33() { return default!; }
                }
                public unsafe partial class Name34 : Name84
                {
                    internal Name34(nuint value53, string value54, long value55, string value56, Name14 value57, global::System.Exception? value58 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal static unsafe partial class Name38
                {
                    internal static long Name39(nuint value59, bool value15) { return default!; }
                    internal static void Name56(nuint value60, bool value19, long value61) { }
                }
                internal static unsafe partial class Name4
                {
                    internal static long Name5() { return default!; }
                }
                internal unsafe partial class Name60 : Name83
                {
            // BEGIN_CITED
                    internal Name60(SafeBuffer value1, nuint value2,
                    Name1 value3, Name2 value4)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    ArgumentNullException.ThrowIfNull(value4);
                    Name3 = Name4.Name5();
                    Name6 = Name7.Name8;
                    Name9 = value4;
                    Name10 value5 = Name10.Current;
                    Name11 = new Name12(value5);
                    Name13 = Name14.Name15;
                    Name16();
                    Name17 = Name18.Name19(value5, this);
                    Name20 = true;
                    Name21 = value3;
                    nuint value6 = checked(value3.Name22 + value3.Name23);
                    _ = checked((long)value6);
                    if (value3.Name23 != 0 && value3.Name22 % Name24 != 0)
                    {
                        throw new ArgumentException("…1", nameof(value3));
                    }
                    if (value6 == 0)   // <- MUST-FIRE here
                    {
                        value4.Name25(0, Name3);
                        return;
                    }

                    int value7 = (value3.Name22 != 0 ? 1 : 0)
                        + (value3.Name23 != 0 ? 1 : 0);
                    nuint value8 = Name26.Name27(checked(Name28 * (nuint)value7));
                    value4.Name29(value8, Name3);
                    bool value9 = false;
                    bool value10 = false;
                    long value11 = 0;
                    Name30? value12 = null;
                    void* value13 = null;
                    try
                    {
                        long value14 = checked((long)value8);
                        value12 = Name30.Name31(value1, value2, value6);
                        if (Name32.Name33())
                        {
                            throw new Name34(value8, Name35,
                                Name36, "…2", Name13);
                        }
                        value13 = NativeMemory.AlignedAlloc(value8, Name24);
                        if (value13 == null)
                        {
                            throw new Name34(value8, Name35,
                                Name36, "…3", Name13);
                        }
                        Name37 = Math.Max(Name37, value14);
                        NativeMemory.Clear(value13, value8);
                        value11 = Name38.Name39(value8, value15: false);
                        value10 = true;
                        value4.Name40(value8, Name3, value16: 1);
                        value9 = true;
                        Name41 = value12;
                        Name42 = (IntPtr)value13;
                        Name43 = value8;
                        Name44 = value7;
                        Name45 = checked((long)value6);
                        Name46 = Name45;
                        Name47 = value14;
                        Name48 = value7;
                        Name49 = 1;
                        Name50 = 1;
                        Name51* value17 = (Name51*)value13;
                        byte* value18 = (byte*)value12.Name52;
                        if (value3.Name22 != 0)
                        {
                            Name53(ref Name54, value17, value18,
                                value3.Name22, value11);
                            Name16();
                            value17 = (Name51*)((byte*)value17 + Name28);
                        }
                        if (value3.Name23 != 0)
                        {
                            Name53(ref Name55, value17,
                                value18 + value3.Name22, value3.Name23, value11);
                        }
                        value4.Name25(value8, Name3);
                    }
                    catch
                    {
                        
                        Name54 = default;
                        Name55 = default;
                        Name41 = null;
                        Name42 = IntPtr.Zero;
                        Name44 = 0;
                        Name45 = 0;
                        Name46 = 0;
                        Name47 = 0;
                        Name48 = 0;
                        if (value13 != null)
                        {
                            NativeMemory.AlignedFree(value13);
                            if (value10)
                            {
                                Name38.Name56(value8, value19: false, value11);
                            }
                        }
                        if (value9)
                        {
                            value4.Name57(value8, Name3, value20: 1);
                        }
                        else
                        {
                            value4.Name58(value8, Name3);
                        }
                        value12?.Name59();
                        throw;
                    }
                }
            // END_CITED
                    private const nuint Name24 = 64U;
                    private const string Name35 = "…";
                    private static readonly nuint Name28;
                    private readonly Name7 Name6;
                    private Name2? Name9 = default!;
                    private Name12 Name11;
                    private Name60.Name91 Name54;
                    private Name60.Name91 Name55;
                    private Name14 Name13;
                    private long Name47;
                    private long Name37;
                    private long Name49;
                    private long Name50;
                    private int Name48;
                    internal long Name3 { get; set; }
                    private long Name36 { get; }
                    private Name18? Name17 = default!;
                    void Name83.Name92() { }
                    internal void Name16() { }
                    private Name30? Name41 = default!;
                    private nint Name42;
                    private nuint Name43;
                    private long Name45;
                    private long Name46;
                    private int Name44;
                    private static void Name53(ref Name60.Name91 value62, Name60.Name51* value63, byte* value64, nuint value65, long value66) { }
                    private readonly bool Name20;
                    private readonly Name1 Name21;
                    private unsafe partial struct Name51
                    {
                    }
                    private unsafe partial struct Name91
                    {
                    }
                }
                public unsafe partial class Name62 : global::System.InvalidOperationException
                {
                    internal Name62(long value67, long value68, nuint value69, long value70) { }
                }
                public enum Name65
                {
                    Name93 = 0,
                    Name94 = 1,
                    Name95 = 2,
                    Name66 = 3,
                    Name96 = 4,
                    Name97 = 5,
                    Name98 = 6,
                    Name99 = 7,
                    Name100 = 8,
                    Name101 = 9,
                    Name102 = 10,
                    Name103 = 11,
                    Name104 = 12,
                    Name105 = 13,
                    Name106 = 14,
                    Name107 = 15,
                    Name108 = 16,
                    Name109 = 17,
                    Name110 = 18,
                    Name111 = 19,
                    Name112 = 20,
                    Name113 = 21,
                    Name114 = 22,
                    Name115 = 23,
                    Name116 = 24,
                    Name117 = 25,
                    Name118 = 26,
                    Name119 = 27,
                    Name120 = 28,
                    Name121 = 29,
                    Name122 = 30,
                    Name123 = 31,
                    Name124 = 32,
                    Name125 = 33,
                    Name126 = 34,
                    Name127 = 35,
                    Name128 = 36,
                }
                public enum Name7
                {
                    Name129 = 0,
                    Name8 = 1,
                    Name130 = 0,
                    Name131 = 1,
                }
                public unsafe readonly partial record struct Name79
                {
                    internal Name79(long value71, long value72, long value73, long? value74, Name65 value75, nuint value76, nuint value77, long value78, long value79, long value80 = 0L) { }
                    public long? Name81 { get; init; }
                }
                internal unsafe partial interface Name83
                {
                    void Name92();
                }
                public unsafe partial class Name84 : global::System.InvalidOperationException
                {
                    internal Name84(string value81, string value82, long value83, long value84, string value85, int value86, long value87, Name14 value88, global::System.Exception? value89 = default, int value90 = 0, int value91 = 0) { }
                }
            }

            """";

        private const string Source0997 =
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
            namespace CanonicalCase_0997
            {
                internal static unsafe partial class Name13
                {
                    internal static void Name14(nuint value17, bool value5, long value18) { }
                }
                internal unsafe partial class Name16
                {
                    internal void Name19() { }
                }
                public enum Name2
                {
                    Name41 = 0,
                    Name42 = 1,
                    Name43 = 2,
                    Name21 = 3,
                    Name44 = 4,
                    Name45 = 5,
                    Name46 = 6,
                    Name47 = 7,
                    Name48 = 8,
                    Name49 = 9,
                    Name50 = 10,
                    Name51 = 11,
                    Name52 = 12,
                    Name53 = 13,
                    Name54 = 14,
                    Name55 = 15,
                    Name56 = 16,
                    Name57 = 17,
                    Name58 = 18,
                    Name59 = 19,
                    Name60 = 20,
                    Name61 = 21,
                    Name62 = 22,
                    Name63 = 23,
                    Name64 = 24,
                    Name65 = 25,
                    Name66 = 26,
                    Name67 = 27,
                    Name68 = 28,
                    Name69 = 29,
                    Name70 = 30,
                    Name71 = 31,
                    Name72 = 32,
                    Name73 = 33,
                    Name74 = 34,
                    Name75 = 35,
                    Name76 = 36,
                }
                public unsafe readonly partial record struct Name34
                {
                    internal Name34(long value19, long value20, long value21, long? value22, Name2 value23, nuint value24, nuint value25, long value26, long value27, long value28 = 0L) { }
                    public long? Name37 { get; init; }
                }
                internal unsafe partial class Name39
                {
            // BEGIN_CITED
                private void Name20(Name1* value1, Name2 value2)
                {
                    Name3 -= checked((long)value1->Name4);
                    Name5--;
                    Name6--;
                    if (Name6 != 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }
                    long value3 = value1->Name7;
                    NativeMemory.AlignedFree((void*)Name8);
                    Name8 = IntPtr.Zero;
                    Name9?.Name10(Name11, Name12, value2, value4: 1);
                    Name13.Name14(Name11, value5: false, value3);
                    Name15 -= checked((long)Name11);
                    Name11 = 0;
                    Name16? value6 = Name17;
                    Name17 = null;
                    Name18 = 0;
                    value6?.Name19();
                }
            // END_CITED
                    private Name40? Name9 = default!;
                    private long Name15;
                    private int Name5;
                    internal long Name12 { get; set; }
                    private Name16? Name17 = default!;
                    private nint Name8;
                    private nuint Name11;
                    private long Name3;
                    private long Name18;
                    private int Name6;
                    private unsafe partial struct Name1
                    {
                        internal nuint Name4;
                        internal long Name7;
                    }
                }
                public unsafe partial class Name40
                {
                    private readonly global::System.Threading.Lock Name22 = default!;
                    private readonly Name34[] Name29 = default!;
                    private int Name33;
                    private int Name38;
                    private long Name30;
                    private bool Name31;
                    private long Name23;
                    private long Name36;
                    private long Name26;
                    private long Name24;
                    public long Name35 { get; }
                        internal void Name10(nuint value7, long value8 = 0,
                    Name2 value9 = Name2.Name21, long value4 = 0)
                {
                    if (value7 == 0)
                    {
                        return;
                    }

                    long value10 = checked((long)value7);
                    lock (Name22)
                    {
                        if (value10 > Name23 || Name24 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name23 -= value10;
                        Name24--;
                        Name25(ref Name26);
                        Name27(value9, value8, value7, value11: value4);
                    }

                    Name28();
                }
                    private void Name28() { }
                        private void Name27(Name2 value12, long value13, nuint value14,
                    nuint value15 = 0, long value11 = 0, long? value16 = null)
                {
                    if (Name29.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name30 == long.MaxValue)
                    {
                        Name31 = true;
                        Name32();
                        return;
                    }
                    Name30++;
                    Name29[Name33] = new Name34(
                        Name30, System.Diagnostics.Stopwatch.GetTimestamp(), Name35,
                        value13 == 0 ? null : value13, value12, value14, value15,
                        Name23, Name36, value11)
                    { Name37 = value16 };
                    Name33++;
                    if (Name33 == Name29.Length)
                    {
                        Name33 = 0;
                    }
                    if (Name38 == Name29.Length)
                    {
                        Name32();
                    }
                    else
                    {
                        Name38++;
                    }
                }
                    private void Name32() { }
                    private void Name25(ref long value29) { }
                }
            }

            """";

        private const string Source0998 =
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
            namespace CanonicalCase_0998
            {
                public enum Name14
                {
                    Name20 = 0,
                    Name21 = 1,
                    Name22 = 2,
                    Name23 = 3,
                    Name24 = 4,
                    Name25 = 5,
                    Name26 = 6,
                    Name27 = 7,
                    Name15 = 8,
                    Name28 = 9,
                    Name29 = 10,
                    Name30 = 11,
                    Name31 = 12,
                    Name32 = 13,
                    Name33 = 14,
                    Name34 = 15,
                    Name35 = 16,
                    Name36 = 17,
                    Name37 = 18,
                    Name38 = 19,
                    Name39 = 20,
                    Name40 = 21,
                    Name41 = 22,
                    Name42 = 23,
                    Name43 = 24,
                    Name44 = 25,
                    Name45 = 26,
                    Name46 = 27,
                    Name47 = 28,
                    Name48 = 29,
                    Name49 = 30,
                    Name50 = 31,
                    Name51 = 32,
                    Name52 = 33,
                    Name53 = 34,
                    Name54 = 35,
                    Name55 = 36,
                }
                internal unsafe partial class Name18
                {
            // BEGIN_CITED
                private void Name17(ref Name1 value1, bool value2, ref long value3, ref long value4)
                {
                    Name2* value5 = Name3(value1);
                    if (value5 == null)   // <- MUST-FIRE here
                    {
                        return;
                    }
                    Name2* value6 = null;
                    for (Name2* value7 = value1.Name4; value7 != value5; value7 = value7->Name5)
                    {
                        value6 = value7;
                    }
                    bool value8 = false;
                    for (Name2* value9 = value5; value9 != null;)
                    {
                        Name2* value10 = value9->Name5;
                        bool value11 = value9->Name6 > Name7.Name8;
                        long value12 = checked((long)value9->Name9);
                        
                        bool value13 = value9->Name10 == 0 && (value2 ? value11 : value12 > value4);
                        if (value13)
                        {
                            if (value6 == null) value1.Name4 = value10;
                            else value6->Name5 = value10;
                            if (value1.Name11 == value9) value1.Name11 = value6;
                            value8 |= value1.Name12 == value9;
                            value3 -= checked((long)value9->Name9);
                            Name13(value9, Name14.Name15);
                        }
                        else
                        {
                            if (!value2 && value9->Name10 == 0)
                            {
                                value4 -= value12;
                            }
                            value6 = value9;
                        }
                        value9 = value10;
                    }
                    if (value8)
                    {
                        
                        Name16(ref value1);
                    }
                }
            // END_CITED
                    private static void Name16(ref Name18.Name1 value14) { }
                    private void Name13(Name18.Name2* value15, Name14 value16 = (Name14)3) { }
                    private readonly Name19 Name7;
                    private static Name18.Name2* Name3(Name18.Name1 value17) { return value17.Name12; }
                    private unsafe partial struct Name1
                    {
                        internal Name18.Name2* Name4;
                        internal Name18.Name2* Name11;
                        internal Name18.Name2* Name12;
                    }
                    private unsafe partial struct Name2
                    {
                        internal Name18.Name2* Name5;
                        internal nuint Name6;
                        internal nuint Name9;
                        internal int Name10;
                    }
                }
                public unsafe readonly partial record struct Name19
                {
                    internal nuint Name8 { get; }
                }
            }

            """";

        private const string Source0999 =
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
            namespace CanonicalCase_0999
            {
                internal static unsafe partial class Name13
                {
                    internal static void Name14(nuint value5, bool value4, long value6) { }
                }
                internal unsafe partial class Name18
                {
            // BEGIN_CITED
                
                private void Name17(Name1* value1)
                {
                    nuint value2 = value1->Name2;
                    long value3 = value1->Name3;
                    if (Name4 is not null)
                    {
                        
                        if (value1->Name5 != 0   // <- MUST-NOT-FIRE here
                            || !Name6.Name7(value1, value2, value3, Name4, Name8, value1->Name9))
                        {
                            Name10(value1);
                            return;
                        }

                        Name11(value1);
                    }
                    else if (!Name6.Name12(value1, value2, value3))
                    {
                        NativeMemory.AlignedFree(value1);
                        Name13.Name14(value2, value4: false, value3);
                    }

                    Name15 -= checked((long)value2);
                    Name16--;
                }
            // END_CITED
                    private Name19? Name4 = default!;
                    private long Name15;
                    private int Name16;
                    internal long Name8 { get; set; }
                    private void Name10(Name18.Name1* value7, Name20 value8 = (Name20)3) { }
                    private void Name11(Name18.Name1* value9) { }
                    private unsafe partial struct Name1
                    {
                        internal nuint Name2;
                        internal long Name3;
                        internal long Name9;
                        internal int Name5;
                    }
                }
                public unsafe partial class Name19
                {
                }
                public enum Name20
                {
                    Name21 = 0,
                    Name22 = 1,
                    Name23 = 2,
                    Name24 = 3,
                    Name25 = 4,
                    Name26 = 5,
                    Name27 = 6,
                    Name28 = 7,
                    Name29 = 8,
                    Name30 = 9,
                    Name31 = 10,
                    Name32 = 11,
                    Name33 = 12,
                    Name34 = 13,
                    Name35 = 14,
                    Name36 = 15,
                    Name37 = 16,
                    Name38 = 17,
                    Name39 = 18,
                    Name40 = 19,
                    Name41 = 20,
                    Name42 = 21,
                    Name43 = 22,
                    Name44 = 23,
                    Name45 = 24,
                    Name46 = 25,
                    Name47 = 26,
                    Name48 = 27,
                    Name49 = 28,
                    Name50 = 29,
                    Name51 = 30,
                    Name52 = 31,
                    Name53 = 32,
                    Name54 = 33,
                    Name55 = 34,
                    Name56 = 35,
                    Name57 = 36,
                }
                internal static unsafe partial class Name6
                {
                    internal static bool Name12(void* value10, nuint value11, long value12) { return default!; }
                    internal static bool Name7(void* value13, nuint value14, long value15, Name19? value16, long value17, long value18) { return default!; }
                }
            }

            """";

        private const string Source1000 =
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
            namespace CanonicalCase_1000
            {
                internal unsafe partial class Name17
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name16(Name1 value1)
                {
                    ref Name2 value2 = ref (
                        value1.Name3 ? ref Name4 : ref Name5);
                    value2.Name6 = value1.Name7;
                    if (value1.Name8 == null)   // <- MUST-NOT-FIRE here
                    {
                        Name9(ref value2);
                        return;
                    }

                    value2.Name10 = value1.Name8;
                    value2.Name11 = value1.Name12;
                    value2.Name13 = Name14(value2.Name10)
                        + value2.Name10->Name15;
                }
            // END_CITED
                    private Name17.Name2 Name5;
                    private Name17.Name2 Name4;
                    private static void Name9(ref Name17.Name2 value3) { }
                    private static byte* Name14(Name17.Name18* value4) { return default!; }
                    private unsafe readonly partial struct Name1
                    {
                        internal bool Name3 { get; }
                        internal Name17.Name18* Name8 { get; }
                        internal byte* Name12 { get; }
                        internal nuint Name7 { get; }
                    }
                    private unsafe partial struct Name18
                    {
                        internal nuint Name15;
                    }
                    private unsafe partial struct Name2
                    {
                        internal Name17.Name18* Name10;
                        internal byte* Name11;
                        internal byte* Name13;
                        internal nuint Name6;
                    }
                }
            }

            """";

        private const string Source1001 =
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
            namespace CanonicalCase_1001
            {
                internal static unsafe partial class Name15
                {
                    internal static void Name16(nuint value18, bool value6, long value19) { }
                }
                public enum Name2
                {
                    Name39 = 0,
                    Name40 = 1,
                    Name41 = 2,
                    Name3 = 3,
                    Name42 = 4,
                    Name43 = 5,
                    Name44 = 6,
                    Name45 = 7,
                    Name46 = 8,
                    Name47 = 9,
                    Name48 = 10,
                    Name49 = 11,
                    Name50 = 12,
                    Name51 = 13,
                    Name52 = 14,
                    Name53 = 15,
                    Name54 = 16,
                    Name55 = 17,
                    Name56 = 18,
                    Name57 = 19,
                    Name58 = 20,
                    Name59 = 21,
                    Name60 = 22,
                    Name61 = 23,
                    Name62 = 24,
                    Name63 = 25,
                    Name64 = 26,
                    Name65 = 27,
                    Name66 = 28,
                    Name67 = 29,
                    Name68 = 30,
                    Name69 = 31,
                    Name70 = 32,
                    Name71 = 33,
                    Name72 = 34,
                    Name73 = 35,
                    Name74 = 36,
                }
                public unsafe readonly partial record struct Name32
                {
                    internal Name32(long value20, long value21, long value22, long? value23, Name2 value24, nuint value25, nuint value26, long value27, long value28, long value29 = 0L) { }
                    public long? Name35 { get; init; }
                }
                internal unsafe partial class Name37
                {
            // BEGIN_CITED
                private void Name19(Name1* value1, Name2 value2 = Name2.Name3)
                {
                    if (value1->Name4 != 0 && Name5 != null)
                    {
                        Name5[value1->Name4 - 1] = 0;
                        value1->Name4 = 0;
                    }
                    if (value1->Name6 != 0)   // <- MUST-NOT-FIRE here
                    {
                        Name7(value1, value2);
                        return;
                    }
                    nuint value3 = value1->Name8;
                    long value4 = value1->Name9;
                    long value5 = value1->Name10;
                    Name11(value1);
                    NativeMemory.AlignedFree(value1);
                    Name12?.Name13(value3, Name14, value2, value5);
                    Name15.Name16(
                        value3,
                        value6: false,
                        value4);
                    Name17 -= checked((long)value3);
                    Name18--;
                }
            // END_CITED
                    private Name38? Name12 = default!;
                    private long Name17;
                    private int Name18;
                    private nint* Name5;
                    internal long Name14 { get; set; }
                    private void Name7(Name37.Name1* value30, Name2 value31) { }
                    private void Name11(Name37.Name1* value32) { }
                    private unsafe partial struct Name1
                    {
                        internal nuint Name8;
                        internal long Name9;
                        internal long Name10;
                        internal int Name6;
                        internal uint Name4;
                    }
                }
                public unsafe partial class Name38
                {
                    private readonly global::System.Threading.Lock Name20 = default!;
                    private readonly Name32[] Name27 = default!;
                    private int Name31;
                    private int Name36;
                    private long Name28;
                    private bool Name29;
                    private long Name21;
                    private long Name34;
                    private long Name24;
                    private long Name22;
                    public long Name33 { get; }
                        internal void Name13(nuint value7, long value8 = 0,
                    Name2 value9 = Name2.Name3, long value10 = 0)
                {
                    if (value7 == 0)
                    {
                        return;
                    }

                    long value11 = checked((long)value7);
                    lock (Name20)
                    {
                        if (value11 > Name21 || Name22 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name21 -= value11;
                        Name22--;
                        Name23(ref Name24);
                        Name25(value9, value8, value7, value12: value10);
                    }

                    Name26();
                }
                    private void Name26() { }
                        private void Name25(Name2 value13, long value14, nuint value15,
                    nuint value16 = 0, long value12 = 0, long? value17 = null)
                {
                    if (Name27.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name28 == long.MaxValue)
                    {
                        Name29 = true;
                        Name30();
                        return;
                    }
                    Name28++;
                    Name27[Name31] = new Name32(
                        Name28, System.Diagnostics.Stopwatch.GetTimestamp(), Name33,
                        value14 == 0 ? null : value14, value13, value15, value16,
                        Name21, Name34, value12)
                    { Name35 = value17 };
                    Name31++;
                    if (Name31 == Name27.Length)
                    {
                        Name31 = 0;
                    }
                    if (Name36 == Name27.Length)
                    {
                        Name30();
                    }
                    else
                    {
                        Name36++;
                    }
                }
                    private void Name30() { }
                    private void Name23(ref long value33) { }
                }
            }

            """";

        private const string Source1002 =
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
            namespace CanonicalCase_1002
            {
                internal unsafe partial class Name4
                {
            // BEGIN_CITED
                private void Name3(int value1)
                {
                    if (value1 <= Name1)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    int value2 = Name1 == 0 ? 8 : Name1 * 2;
                    while (value2 < value1)
                    {
                        value2 *= 2;
                    }

                    Name2 = (nint*)NativeMemory.Realloc(Name2, (nuint)value2 * (nuint)sizeof(nint));
                    Name1 = value2;
                }
            // END_CITED
                    private nint* Name2;
                    private int Name1;
                }
            }

            """";

        private const string Source1003 =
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
            namespace CanonicalCase_1003
            {
                internal unsafe readonly partial record struct Name1
                {
                    public nint Name2 { get; init; }
                    public long Name9 { get; init; }
                    public Name40? Name3 { get; init; }
                    public long Name6 { get; init; }
                    internal readonly nuint Name5;
                }
                public enum Name11
                {
                    Name41 = 0,
                    Name42 = 1,
                    Name43 = 2,
                    Name12 = 3,
                    Name44 = 4,
                    Name45 = 5,
                    Name46 = 6,
                    Name47 = 7,
                    Name48 = 8,
                    Name49 = 9,
                    Name50 = 10,
                    Name51 = 11,
                    Name52 = 12,
                    Name53 = 13,
                    Name54 = 14,
                    Name55 = 15,
                    Name56 = 16,
                    Name57 = 17,
                    Name58 = 18,
                    Name59 = 19,
                    Name60 = 20,
                    Name61 = 21,
                    Name62 = 22,
                    Name63 = 23,
                    Name64 = 24,
                    Name65 = 25,
                    Name66 = 26,
                    Name67 = 27,
                    Name68 = 28,
                    Name69 = 29,
                    Name70 = 30,
                    Name71 = 31,
                    Name72 = 32,
                    Name73 = 33,
                    Name74 = 34,
                    Name75 = 35,
                    Name76 = 36,
                }
                internal unsafe partial class Name21
                {
                    internal static Name21 Current { get; }
                }
                public unsafe readonly partial record struct Name27
                {
                    internal Name27(long value21, long value22, long value23, long? value24, Name11 value25, nuint value26, nuint value27, long value28, long value29, long value30 = 0L) { }
                    public long? Name30 { get; init; }
                }
                internal static unsafe partial class Name39
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                internal static void Name10(Name1 value1)
                {
                    if (value1.Name2 == IntPtr.Zero)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    NativeMemory.AlignedFree((void*)value1.Name2);
                    value1.Name3?.Name4(value1.Name5, value1.Name6, value2: 1);
                    try
                    {
                        Name7.Name8(
                            value1.Name5,
                            value3: false,
                            value1.Name9);
                    }
                    catch
                    {
                        
                    }
                }
            // END_CITED
                }
                public unsafe partial class Name40
                {
                    private readonly global::System.Threading.Lock Name13 = default!;
                    private readonly Name27[] Name22 = default!;
                    private int Name26;
                    private int Name31;
                    private long Name23;
                    private bool Name24;
                    private long Name14;
                    private long Name29;
                    private long Name17;
                    private long Name15;
                    public long Name28 { get; }
                        internal void Name4(nuint value4, long value5 = 0,
                    Name11 value6 = Name11.Name12, long value2 = 0)
                {
                    if (value4 == 0)
                    {
                        return;
                    }

                    long value7 = checked((long)value4);
                    lock (Name13)
                    {
                        if (value7 > Name14 || Name15 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name14 -= value7;
                        Name15--;
                        Name16(ref Name17);
                        Name18(value6, value5, value4, value8: value2);
                    }

                    Name19();
                }
                    private void Name19() { }
                        private void Name18(Name11 value11, long value12, nuint value13,
                    nuint value14 = 0, long value8 = 0, long? value15 = null)
                {
                    if (Name22.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name23 == long.MaxValue)
                    {
                        Name24 = true;
                        Name25();
                        return;
                    }
                    Name23++;
                    Name22[Name26] = new Name27(
                        Name23, System.Diagnostics.Stopwatch.GetTimestamp(), Name28,
                        value12 == 0 ? null : value12, value11, value13, value14,
                        Name14, Name29, value8)
                    { Name30 = value15 };
                    Name26++;
                    if (Name26 == Name22.Length)
                    {
                        Name26 = 0;
                    }
                    if (Name31 == Name22.Length)
                    {
                        Name25();
                    }
                    else
                    {
                        Name31++;
                    }
                }
                    private void Name25() { }
                    private void Name16(ref long value31) { }
                }
                internal static unsafe partial class Name7
                {
                    internal static bool Name33 { get; }
                    private static bool Name36;
                    private static long Name35;
                    private static long Name38;
                    internal static long Name32 { get; }
                    private static void Name37(Name21 value32, long value33, long value34) { }
                    private static void Name34(ref long value35, long value36, ref bool value37) { }
                        internal static void Name8(nuint value9, bool value3, long value10) =>
                    Name20(Name21.Current, value9, value3, value10);
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static void Name20(Name21 value16, nuint value17, bool value18, long value19)
                {
                    if (value19 != Name32)
                    {
                        return;
                    }

                    if (Name33)
                    {
                        Name34(ref Name35, 1, ref Name36);
                    }

                    long value20 = checked((long)value17);
                    Name37(value16, -value20, value19);
                    if (value18)
                    {
                        Interlocked.Add(ref Name38, -value20);
                    }
                }
                }
            }

            """";

        private const string Source1004 =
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
            namespace CanonicalCase_1004
            {
                internal unsafe readonly partial struct Name1
                {
                    internal readonly nint Name5;
                    internal readonly uint Name10;
                    internal readonly int Name2;
                }
                internal unsafe partial struct Name18
                {
                    internal uint Name20;
                    internal int Name23;
                }
                internal unsafe partial class Name27
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name16(in Name1 value1)
                {
                    int value2 = value1.Name2;
                    if ((uint)(value2 - 1) >= Name3)   // <- MUST-NOT-FIRE here
                    {
                        Name4(value1);
                        return;
                    }

                    nint value3 = value1.Name5;
                    Name6* value4 = (Name6*)(value3 & ~(nint)Name7);
                    uint* value5 = (uint*)(value4 + 1) + ((nuint)(value3 - (nint)value4 - value4->Name8) >> value4->Name9);
                    uint value6 = *value5;
                    
                    if (((value6 ^ value1.Name10) != 0) | (value6 >= Name11 - 1))
                    {
                        Name12(value1, value4, value5);
                        return;
                    }

                    *value5 = value6 + 1;
                    value4->Name13--;
                    ref nint value7 = ref Name14(Name15(value2));
                    *(nint*)value3 = value7;
                    value7 = value3;
                }
            // END_CITED
                    internal const nuint Name7 = 65535U;
                    internal const int Name3 = 16384;
                    internal const uint Name11 = 4294967294U;
                    private const int Name19 = 64;
                    private int Name21;
                    internal static int Name15(int value18) { return default!; }
                    private ref nint Name14(int value19) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                        private void Name12(in Name1 value13, Name6* value14, uint* value15)
                {
                    uint value16 = *value15;
                    if (value16 != value13.Name10)
                    {
                        Name17();
                    }

                    *value15 = value16 + 1;
                    value14->Name13--;
                    if (value16 >= Name11 - 1)
                    {
                        Name21++;
                        if (++value14->Name24 == value14->Name25)
                        {
                            Name26(value14);
                        }

                        return;
                    }

                    ref nint value17 = ref Name14(Name15(value13.Name2));
                    *(nint*)value13.Name5 = value17;
                    value17 = value13.Name5;
                }
                        private void Name4(in Name1 value8)
                {
                    int value9 = value8.Name2;
                    if (value9 == 0)
                    {
                        return;
                    }

                    if (value9 < 0)
                    {
                        Name17();
                    }

                    Name18* value10 = (Name18*)(value8.Name5 - Name19);
                    uint value11 = value10->Name20;
                    if (value11 != value8.Name10)
                    {
                        Name17();
                    }

                    value10->Name20 = value11 + 1;
                    if (value11 >= Name11 - 1)
                    {
                        Name21++;
                        Name22(value10);
                        return;
                    }

                    ref nint value12 = ref Name14(value10->Name23);
                    *(nint*)value8.Name5 = value12;
                    value12 = value8.Name5;
                }
                    private void Name26(Name6* value20) { }
                    private void Name22(Name18* value21) { }
                        private static void Name17() =>
                    throw new InvalidOperationException("…1");
                }
                internal unsafe partial struct Name6
                {
                    internal int Name9;
                    internal int Name8;
                    internal int Name13;
                    internal int Name25;
                    internal int Name24;
                }
            }

            """";

        private const string Source1005 =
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
            namespace CanonicalCase_1005
            {
                internal unsafe readonly partial struct Name1
                {
                    internal readonly nint Name5;
                    internal readonly uint Name10;
                    internal readonly int Name2;
                }
                internal unsafe partial struct Name18
                {
                    internal uint Name20;
                    internal int Name23;
                }
                internal unsafe partial class Name27
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name16(in Name1 value1)
                {
                    int value2 = value1.Name2;
                    if ((uint)(value2 - 1) >= Name3)
                    {
                        Name4(value1);
                        return;
                    }

                    nint value3 = value1.Name5;
                    Name6* value4 = (Name6*)(value3 & ~(nint)Name7);
                    uint* value5 = (uint*)(value4 + 1) + ((nuint)(value3 - (nint)value4 - value4->Name8) >> value4->Name9);
                    uint value6 = *value5;
                    
                    if (((value6 ^ value1.Name10) != 0) | (value6 >= Name11 - 1))   // <- MUST-NOT-FIRE here
                    {
                        Name12(value1, value4, value5);
                        return;
                    }

                    *value5 = value6 + 1;
                    value4->Name13--;
                    ref nint value7 = ref Name14(Name15(value2));
                    *(nint*)value3 = value7;
                    value7 = value3;
                }
            // END_CITED
                    internal const nuint Name7 = 65535U;
                    internal const int Name3 = 16384;
                    internal const uint Name11 = 4294967294U;
                    private const int Name19 = 64;
                    private int Name21;
                    internal static int Name15(int value18) { return default!; }
                    private ref nint Name14(int value19) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                        private void Name12(in Name1 value13, Name6* value14, uint* value15)
                {
                    uint value16 = *value15;
                    if (value16 != value13.Name10)
                    {
                        Name17();
                    }

                    *value15 = value16 + 1;
                    value14->Name13--;
                    if (value16 >= Name11 - 1)
                    {
                        Name21++;
                        if (++value14->Name24 == value14->Name25)
                        {
                            Name26(value14);
                        }

                        return;
                    }

                    ref nint value17 = ref Name14(Name15(value13.Name2));
                    *(nint*)value13.Name5 = value17;
                    value17 = value13.Name5;
                }
                        private void Name4(in Name1 value8)
                {
                    int value9 = value8.Name2;
                    if (value9 == 0)
                    {
                        return;
                    }

                    if (value9 < 0)
                    {
                        Name17();
                    }

                    Name18* value10 = (Name18*)(value8.Name5 - Name19);
                    uint value11 = value10->Name20;
                    if (value11 != value8.Name10)
                    {
                        Name17();
                    }

                    value10->Name20 = value11 + 1;
                    if (value11 >= Name11 - 1)
                    {
                        Name21++;
                        Name22(value10);
                        return;
                    }

                    ref nint value12 = ref Name14(value10->Name23);
                    *(nint*)value8.Name5 = value12;
                    value12 = value8.Name5;
                }
                    private void Name26(Name6* value20) { }
                    private void Name22(Name18* value21) { }
                        private static void Name17() =>
                    throw new InvalidOperationException("…1");
                }
                internal unsafe partial struct Name6
                {
                    internal int Name9;
                    internal int Name8;
                    internal int Name13;
                    internal int Name25;
                    internal int Name24;
                }
            }

            """";

        private const string Source1006 =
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
            namespace CanonicalCase_1006
            {
                internal unsafe readonly partial struct Name1
                {
                    internal readonly nint Name5;
                    internal readonly uint Name8;
                    internal readonly int Name2;
                }
                internal unsafe partial class Name15
                {
            // BEGIN_CITED
                private void Name14(in Name1 value1)
                {
                    int value2 = value1.Name2;
                    if (value2 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    if (value2 < 0)
                    {
                        Name3();
                    }

                    Name4* value3 = (Name4*)(value1.Name5 - Name6);
                    uint value4 = value3->Name7;
                    if (value4 != value1.Name8)
                    {
                        Name3();
                    }

                    value3->Name7 = value4 + 1;
                    if (value4 >= Name9 - 1)
                    {
                        Name10++;
                        Name11(value3);
                        return;
                    }

                    ref nint value5 = ref Name12(value3->Name13);
                    *(nint*)value1.Name5 = value5;
                    value5 = value1.Name5;
                }
            // END_CITED
                    internal const uint Name9 = 4294967294U;
                    private const int Name6 = 64;
                    private int Name10;
                    private ref nint Name12(int value6) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                    private void Name11(Name4* value7) { }
                        private static void Name3() =>
                    throw new InvalidOperationException("…1");
                }
                internal unsafe partial struct Name4
                {
                    internal uint Name7;
                    internal int Name13;
                }
            }

            """";

        private const string Source1007 =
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
            namespace CanonicalCase_1007
            {
                internal unsafe readonly partial struct Name1
                {
                }
                internal unsafe partial struct Name28
                {
                    internal nint Name39;
                    internal uint Name37;
                    internal uint Name32;
                }
                internal unsafe partial class Name40
                {
            // BEGIN_CITED
                private Name1 Name27(int value1)
                {
                    int value2 = Name2(value1);
                    int value3 = 1 << value2;
                    int value4 = (Name3 - Name4) / value3;
                    int value5;
                    while (true)
                    {
                        value5 = Name4 + ((value4 * 4 + 63) & ~63);
                        if (value5 + value4 * value3 <= Name3)   // <- MUST-NOT-FIRE here
                        {
                            break;
                        }

                        value4--;
                    }

                    void* value6 = NativeMemory.AlignedAlloc(Name3, Name3);
                    if (value6 == null)
                    {
                        throw Name5();
                    }

                    uint value7;
                    uint value8;
                    try
                    {
                        value8 = Name6((nint)value6, out value7);
                    }
                    catch
                    {
                        NativeMemory.AlignedFree(value6);
                        throw;
                    }

                    long value10 = Name7.Name8(Name3, value9: false);
                    Name9* value11 = (Name9*)value6;
                    value11->Name10 = value8;
                    value11->Name11 = value7;
                    value11->Name12 = value2;
                    value11->Name13 = value2;
                    value11->Name14 = value5;
                    value11->Name15 = 0;
                    value11->Name16 = value4;
                    value11->Name17 = 0;
                    value11->Name18 = 0;
                    value11->Name19 = Name20;
                    if (Name20 != 0)
                    {
                        ((Name9*)Name20)->Name18 = (nint)value11;
                    }

                    value11->Name21 = value10;
                    NativeMemory.Clear(value11 + 1, (nuint)(value5 - Name4));
                    if (Name22 != 0)
                    {
                        new Span<uint>(value11 + 1, value4).Fill(Name22);
                    }

                    Name20 = (nint)value11;
                    Name23++;
                    Name24 += Name3;

                    byte* value12 = (byte*)value6 + value5;
                    for (int value13 = 1; value13 < value4 - 1; value13++)
                    {
                        *(nint*)(value12 + value13 * value3) = (nint)(value12 + (value13 + 1) * value3);
                    }

                    *(nint*)(value12 + (value4 - 1) * value3) = Name25(value2);
                    Name25(value2) = (nint)(value12 + value3);
                    return Name26((nint)value12, value1);
                }
            // END_CITED
                    internal const int Name3 = 65536;
                    private const int Name4 = 64;
                    private nint Name20;
                    private int Name23;
                    private long Name24;
                    internal uint Name22;
                    private const int Name35 = 8;
                    private const int Name34 = 1024;
                    private const uint Name30 = 4294967295U;
                    private nint* Name36;
                    private uint Name33;
                    private uint Name29;
                    private uint Name38;
                    internal static int Name2(int value19) { return default!; }
                    private ref nint Name25(int value20) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                    private static Name1 Name26(nint value21, int value22) { return default!; }
                    private Name28* Name31(uint value23) { return default!; }
                        private uint Name6(nint value14, out uint value15)
                {
                    uint value16;
                    Name28* value17;
                    if (Name29 != Name30)
                    {
                        value16 = Name29;
                        value17 = Name31(value16);
                        Name29 = value17->Name32;
                    }
                    else
                    {
                        value16 = Name33;
                        if (value16 >= (uint)Name34 << Name35)
                        {
                            throw Name5();
                        }

                        if (Name36 == null)
                        {
                            Name36 = (nint*)NativeMemory.AllocZeroed(Name34, (nuint)sizeof(nint));
                        }

                        if (Name36[value16 >> Name35] == 0)
                        {
                            void* value18 = NativeMemory.AlignedAlloc((nuint)(sizeof(Name28) << Name35), 64);
                            if (value18 == null)
                            {
                                throw Name5();
                            }

                            NativeMemory.Clear(value18, (nuint)(sizeof(Name28) << Name35));
                            Name36[value16 >> Name35] = (nint)value18;
                        }

                        value17 = Name31(value16);
                        value17->Name37 = Name38;
                        Name33 = value16 + 1;
                    }

                    value17->Name39 = value14;
                    value17->Name37++;
                    value15 = value17->Name37;
                    return value16;
                }
                    private static Name41 Name5() { return default!; }
                }
                public unsafe partial class Name41 : Name42
                {
                    internal Name41(nuint value24, string value25, long value26, string value27, Name43 value28, global::System.Exception? value29 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name42 : global::System.InvalidOperationException
                {
                    internal Name42(string value30, string value31, long value32, long value33, string value34, int value35, long value36, Name43 value37, global::System.Exception? value38 = default, int value39 = 0, int value40 = 0) { }
                }
                public enum Name43
                {
                    Name44 = 0,
                    Name45 = 1,
                    Name46 = 2,
                    Name47 = 3,
                    Name48 = 4,
                    Name49 = 5,
                    Name50 = 6,
                }
                internal static unsafe partial class Name7
                {
                    internal static long Name8(nuint value41, bool value9) { return default!; }
                }
                internal unsafe partial struct Name9
                {
                    internal int Name12;
                    internal int Name13;
                    internal int Name14;
                    internal int Name15;
                    internal int Name16;
                    internal int Name17;
                    internal nint Name19;
                    internal nint Name18;
                    internal long Name21;
                    internal uint Name10;
                    internal uint Name11;
                }
            }

            """";

        private const string Source1008 =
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
            namespace CanonicalCase_1008
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name20 { get; set; }
                    internal static void Name27(bool value8) { Name20 = value8; }
                    private static readonly Name21 Name22 = new Name21();
                    private static void Name23(Name21 value5, ref long value6, long value7) { value6 += value7; }
                    internal static void Name2(nuint value3, nuint value2)
                    {
                        if (!Name20)
                        {
                            return;
                        }

                        Name23(Name22, ref Name22.Name24, 1);
                        Name23(Name22, ref Name22.Name25, checked((long)value3));
                        Name23(Name22, ref Name22.Name26, checked((long)value2));
                    }
                    private sealed class Name21
                    {
                        internal long Name24;
                        internal long Name25;
                        internal long Name26;
                    }
                }
                internal unsafe partial class Name4 : Name5<byte>
                {
            // BEGIN_CITED
                private static void Name3(scoped Span<byte> value1)
                {
                    if (value1.IsEmpty) return;   // <- MUST-FIRE here
                    value1.Clear();
                    Name1.Name2((nuint)value1.Length, value2: 0);
                }
            // END_CITED
                    internal Name4(Name6 value4, long value5, Name7 value6) : base(default!, default!, default!) { }
                }
                internal unsafe partial class Name5<TParam1> where TParam1 : unmanaged
                {
                    internal Name5(Name6 value7, long value8, int value9) { }
                }
                public unsafe partial class Name6
                {
                }
                public unsafe partial class Name7
                {
                }
            }

            """";

        private const string Source1009 =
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
            namespace CanonicalCase_1009
            {
                public unsafe partial class Name1<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    public void Dispose() { }
                    internal byte* Name7(int value12, scoped out ulong value13, scoped out ulong value14) { value13 = default!; value14 = default!; return default!; }
                    internal byte* Name8(ulong value15, ulong value16, int value17, string value18) { return default!; }
                    internal void Name11(ulong value19, ulong value20, int value21, string value22) { }
                }
                public unsafe readonly partial struct Name12<TParam1> : global::System.IEquatable<Name12<TParam1>> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                    public void Name4(Name1<byte> value1, TParam1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    Name2* value3 = Name3(value1, nameof(Name4));
                    int value4 = value3->Name5;
                    if (value4 == value3->Name6)   // <- MUST-NOT-FIRE here
                    {
                        int value5 = value3->Name6 == 0 ? 4 : checked(value3->Name6 * 2);
                        int value6 = checked(value5 * sizeof(TParam1));
                        byte* value9 = value1.Name7(value6, out ulong value7, out ulong value8);
                        if (value4 > 0)
                        {
                            byte* value10 = value1.Name8(value3->Name9, value3->Name10, value3->Name6 * sizeof(TParam1), nameof(Name4));
                            new ReadOnlySpan<TParam1>(value10, value4).CopyTo(new Span<TParam1>(value9, value5));
                        }

                        if (value3->Name6 > 0)
                        {
                            value1.Name11(value3->Name9, value3->Name10, value3->Name6 * sizeof(TParam1), nameof(Name4));
                        }

                        value3->Name9 = value7;
                        value3->Name10 = value8;
                        value3->Name6 = value5;
                        ((TParam1*)value9)[value4] = value2;
                        value3->Name5 = value4 + 1;
                        return;
                    }

                    byte* value11 = value1.Name8(value3->Name9, value3->Name10, value3->Name6 * sizeof(TParam1), nameof(Name4));
                    ((TParam1*)value11)[value4] = value2;
                    value3->Name5 = value4 + 1;
                }
            // END_CITED
                    private Name12<TParam1>.Name2* Name3(Name1<byte> value23, string value24) { return default!; }
                    public bool Equals(Name12<TParam1> value25) { return default!; }
                    private unsafe partial struct Name2
                    {
                        internal int Name5;
                        internal int Name6;
                        internal ulong Name9;
                        internal ulong Name10;
                    }
                }
            }

            """";

        private const string Source1010 =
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
            namespace CanonicalCase_1010
            {
                public unsafe partial class Name1 : global::System.IDisposable
                {
                    internal Name2 Name3(string value38) { return default!; }
                    public void Dispose() { }
                }
                public unsafe partial class Name15<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    public void Dispose() { }
                    internal byte* Name17(int value39, scoped out ulong value40, scoped out ulong value41) { value40 = default!; value41 = default!; return default!; }
                    internal byte* Name18(ulong value42, ulong value43, int value44, string value45) { return default!; }
                    internal void Name19(ulong value46, ulong value47, int value48, string value49) { }
                }
                internal unsafe partial class Name2
                {
                    private const string Name51 = "…";
                    private Name2.Name57 Name29;
                    private Name55 Name53;
                    private ulong Name23;
                    private int Name21;
                    private byte* Name41;
                    private nuint Name43;
                    private ulong Name24;
                    internal long Name49 { get; set; }
                    private long Name52 { get; }
                    private Name2.Name26 Name37(ref Name2.Name57 value50, nuint value51, nuint value52, bool value31) { return default!; }
                    private void Name20(string value53) { }
                        [DoesNotReturn]
                private static void Name22() =>
                    throw new InvalidOperationException(
                        "…1");
                        [DoesNotReturn]
                private void Name25(string value35) =>
                    throw new Name50(
                        "…1",
                        Name51,
                        Name52,
                        Name52,
                        value35,
                        value36: 0,
                        value37: 0,
                        Name53);
                        internal byte* Name9(nuint value24, nuint value25, out ulong value26, out ulong value27)
                {
                    Name20("…1");
                    if (Name21 != 0)
                    {
                        Name22();
                    }

                    ulong value28 = Name23 - Name24;
                    if (value28 > uint.MaxValue)
                    {
                        Name25("…2");
                    }

                    Name26 value29;
                    if (Name27)
                    {
                        if (!Name28(ref Name29, value24, value25, value30: false, out value29))
                        {
                            Name30(ref Name31);
                            throw new InvalidOperationException("…3");
                        }

                        if (Name32.Name33)
                        {
                            Name34 = Math.Max(Name34, checked((long)Name29.Name35));
                        }

                        Name30(ref Name36);
                    }
                    else
                    {
                        value29 = Name37(ref Name29, value24, value25, value31: false);
                    }

                    Name38* value32 = Name29.Name39;
                    uint value33 = Name40(value32);
                    if (value33 == 0 && value32 != null)
                    {
                        Name41 = value32->Name42;
                        Name43 = (nuint)(Name29.Name44 - value32->Name42);
                    }

                    nuint value34 = value32 == null ? 0 : (nuint)((byte*)value29.Name45 - value32->Name42);
                    (value26, value27) = Name46.Name47(Name46.Name48, Name49, (uint)value28, value33, value34);
                    return (byte*)value29.Name45;
                }
                    internal byte* Name11(ulong value54, ulong value55, nuint value56, string value57) { return default!; }
                    private uint Name40(Name2.Name38* value58) { return default!; }
                    private readonly bool Name27;
                    private long Name36;
                    private long Name31;
                    private long Name34;
                    private static bool Name28(ref Name2.Name57 value59, nuint value60, nuint value61, bool value30, scoped out Name2.Name26 value62) { value62 = default!; return default!; }
                    private void Name30(ref long value63) { }
                    private unsafe readonly partial struct Name26
                    {
                        internal nint Name45 { get; }
                    }
                    private unsafe partial struct Name38
                    {
                        internal byte* Name42;
                    }
                    private unsafe partial struct Name57
                    {
                        internal Name2.Name38* Name39;
                        internal byte* Name44;
                        internal nuint Name35;
                    }
                }
                internal static unsafe partial class Name32
                {
                    internal static bool Name33 { get; }
                }
                internal static unsafe partial class Name46
                {
                    internal const ulong Name48 = 4611686018427387904UL;
                    internal static (ulong Name58, ulong Name59) Name47(ulong value64, long value65, uint value66, uint value67, nuint value68) { return default!; }
                }
                public unsafe partial class Name50 : Name56
                {
                    private readonly int value36;
                    private readonly long value37;
                    internal Name50(string value69, string value70, long value71, long value72, string value73, int value36, long value37, Name55 value74) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe readonly partial struct Name54<TParam1> : global::System.IEquatable<Name54<TParam1>> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                    public void Name14(Name1 value1, TParam1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    Name2 value3 = value1.Name3(nameof(Name4));
                    Name5* value4 = Name6(value3, nameof(Name4));
                    int value5 = value4->Name7;
                    if (value5 == value4->Name8)   // <- MUST-NOT-FIRE here
                    {
                        int value6 = value4->Name8 == 0 ? 4 : checked(value4->Name8 * 2);
                        nuint value7 = checked((nuint)value6 * (nuint)sizeof(TParam1));
                        byte* value10 = value3.Name9(value7, Name10(), out ulong value8, out ulong value9);
                        
                        if (value5 > 0)
                        {
                            byte* value11 = value3.Name11(value4->Name12, value4->Name13, (nuint)value4->Name8 * (nuint)sizeof(TParam1), nameof(Name4));
                            new ReadOnlySpan<TParam1>(value11, value5).CopyTo(new Span<TParam1>(value10, value6));
                        }

                        value4->Name12 = value8;
                        value4->Name13 = value9;
                        value4->Name8 = value6;
                        ((TParam1*)value10)[value5] = value2;
                        value4->Name7 = value5 + 1;
                        return;
                    }

                    byte* value12 = value3.Name11(value4->Name12, value4->Name13, (nuint)value4->Name8 * (nuint)sizeof(TParam1), nameof(Name4));
                    ((TParam1*)value12)[value5] = value2;
                    value4->Name7 = value5 + 1;
                }
            // END_CITED
                            public void Name4(Name15<byte> value13, TParam1 value14)
                {
                    ArgumentNullException.ThrowIfNull(value13);
                    Name5* value15 = Name16(value13, nameof(Name4));
                    int value16 = value15->Name7;
                    if (value16 == value15->Name8)
                    {
                        int value17 = value15->Name8 == 0 ? 4 : checked(value15->Name8 * 2);
                        int value18 = checked(value17 * sizeof(TParam1));
                        byte* value21 = value13.Name17(value18, out ulong value19, out ulong value20);
                        if (value16 > 0)
                        {
                            byte* value22 = value13.Name18(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                            new ReadOnlySpan<TParam1>(value22, value16).CopyTo(new Span<TParam1>(value21, value17));
                        }

                        if (value15->Name8 > 0)
                        {
                            value13.Name19(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                        }

                        value15->Name12 = value19;
                        value15->Name13 = value20;
                        value15->Name8 = value17;
                        ((TParam1*)value21)[value16] = value14;
                        value15->Name7 = value16 + 1;
                        return;
                    }

                    byte* value23 = value13.Name18(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                    ((TParam1*)value23)[value16] = value14;
                    value15->Name7 = value16 + 1;
                }
                    private Name54<TParam1>.Name5* Name16(Name15<byte> value75, string value76) { return default!; }
                    private Name54<TParam1>.Name5* Name6(Name2 value77, string value78) { return default!; }
                    private static nuint Name10() { return default!; }
                    public bool Equals(Name54<TParam1> value79) { return default!; }
                    private unsafe partial struct Name5
                    {
                        internal int Name7;
                        internal int Name8;
                        internal ulong Name12;
                        internal ulong Name13;
                    }
                }
                public enum Name55
                {
                    Name60 = 0,
                    Name61 = 1,
                    Name62 = 2,
                    Name63 = 3,
                    Name64 = 4,
                    Name65 = 5,
                    Name66 = 6,
                }
                public unsafe partial class Name56 : global::System.InvalidOperationException
                {
                    internal Name56(string value80, string value81, long value82, long value83, string value84, int value85, long value86, Name55 value87, global::System.Exception? value88 = default, int value89 = 0, int value90 = 0) { }
                }
            }

            """";

        private const string Source1011 =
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
            namespace CanonicalCase_1011
            {
                public unsafe readonly ref partial struct Name1
                {
                    internal Name2 Name3(string value35) { return default!; }
                    public void Dispose() { }
                }
                public unsafe partial class Name15<TParam2> : global::System.IDisposable where TParam2 : unmanaged
                {
                    public void Dispose() { }
                    internal byte* Name17(int value36, scoped out ulong value37, scoped out ulong value38) { value37 = default!; value38 = default!; return default!; }
                    internal byte* Name18(ulong value39, ulong value40, int value41, string value42) { return default!; }
                    internal void Name19(ulong value43, ulong value44, int value45, string value46) { }
                }
                internal unsafe partial class Name2
                {
                    private static readonly nuint Name33;
                    internal long Name26 { get; set; }
                    private Name44 Name37;
                    private Name2.Name31* Name34;
                    private byte* Name35;
                    private int Name29;
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name20(string value34)
                {
                    if (Name37.Name38 != Name39.Name40)
                    {
                        throw Name30(value34);
                    }
                }
                    private Name42 Name27(string value47, string value48) { return default!; }
                    private Name43 Name30(string value49) { return default!; }
                    internal byte* Name9(nuint value50, nuint value51, scoped out ulong value52, scoped out ulong value53) { value52 = default!; value53 = default!; return default!; }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal byte* Name11(ulong value24, ulong value25, nuint value26, string value27)
                {
                    Name20(value27);
                    if (Name21.Name22(value24) != Name21.Name23
                        || Name21.Name24(value24) != Name21.Name25(Name26))
                    {
                        throw Name27(value27, $"…1{value27}…2");
                    }

                    Name21.Name28(value24, value25, out uint value28, out uint value29, out nuint value30);
                    if (value28 != (uint)Name29)
                    {
                        throw Name30(value27);
                    }

                    Name31* value31 = Name32(value29);
                    if (value31 == null)
                    {
                        throw Name30(value27);
                    }

                    byte* value32 = (byte*)value31 + Name33;
                    nuint value33 = value31 == Name34
                        ? (nuint)(Name35 - value32)
                        : value31->Name36;
                    if (value30 > value33 || value26 > value33 - value30)
                    {
                        throw Name30(value27);
                    }

                    return value32 + value30;
                }
                    private Name2.Name31* Name32(uint value54) { return default!; }
                    private unsafe partial struct Name31
                    {
                        internal nuint Name36;
                    }
                }
                internal static unsafe partial class Name21
                {
                    internal const ulong Name23 = 9223372036854775808UL;
                    internal static uint Name25(long value55) { return default!; }
                    internal static ulong Name22(ulong value56) { return default!; }
                    internal static uint Name24(ulong value57) { return default!; }
                    internal static void Name28(ulong value58, ulong value59, scoped out uint value60, scoped out uint value61, scoped out nuint value62) { value60 = default!; value61 = default!; value62 = default!; }
                }
                public enum Name39
                {
                    Name40 = 0,
                    Name46 = 1,
                    Name47 = 2,
                    Name48 = 3,
                    Name49 = 4,
                    Name50 = 5,
                    Name51 = 6,
                }
                public unsafe readonly partial struct Name41<TParam1> : global::System.IEquatable<Name41<TParam1>> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                    public void Name14(scoped in Name1 value1, TParam1 value2)
                {
                    Name2 value3 = value1.Name3(nameof(Name4));
                    Name5* value4 = Name6(value3, nameof(Name4));
                    int value5 = value4->Name7;
                    if (value5 == value4->Name8)   // <- MUST-NOT-FIRE here
                    {
                        int value6 = value4->Name8 == 0 ? 4 : checked(value4->Name8 * 2);
                        nuint value7 = checked((nuint)value6 * (nuint)sizeof(TParam1));
                        byte* value10 = value3.Name9(value7, Name10(), out ulong value8, out ulong value9);
                        if (value5 > 0)
                        {
                            byte* value11 = value3.Name11(value4->Name12, value4->Name13, (nuint)value4->Name8 * (nuint)sizeof(TParam1), nameof(Name4));
                            new ReadOnlySpan<TParam1>(value11, value5).CopyTo(new Span<TParam1>(value10, value6));
                        }

                        value4->Name12 = value8;
                        value4->Name13 = value9;
                        value4->Name8 = value6;
                        ((TParam1*)value10)[value5] = value2;
                        value4->Name7 = value5 + 1;
                        return;
                    }

                    byte* value12 = value3.Name11(value4->Name12, value4->Name13, (nuint)value4->Name8 * (nuint)sizeof(TParam1), nameof(Name4));
                    ((TParam1*)value12)[value5] = value2;
                    value4->Name7 = value5 + 1;
                }
            // END_CITED
                            public void Name4(Name15<byte> value13, TParam1 value14)
                {
                    ArgumentNullException.ThrowIfNull(value13);
                    Name5* value15 = Name16(value13, nameof(Name4));
                    int value16 = value15->Name7;
                    if (value16 == value15->Name8)
                    {
                        int value17 = value15->Name8 == 0 ? 4 : checked(value15->Name8 * 2);
                        int value18 = checked(value17 * sizeof(TParam1));
                        byte* value21 = value13.Name17(value18, out ulong value19, out ulong value20);
                        if (value16 > 0)
                        {
                            byte* value22 = value13.Name18(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                            new ReadOnlySpan<TParam1>(value22, value16).CopyTo(new Span<TParam1>(value21, value17));
                        }

                        if (value15->Name8 > 0)
                        {
                            value13.Name19(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                        }

                        value15->Name12 = value19;
                        value15->Name13 = value20;
                        value15->Name8 = value17;
                        ((TParam1*)value21)[value16] = value14;
                        value15->Name7 = value16 + 1;
                        return;
                    }

                    byte* value23 = value13.Name18(value15->Name12, value15->Name13, value15->Name8 * sizeof(TParam1), nameof(Name4));
                    ((TParam1*)value23)[value16] = value14;
                    value15->Name7 = value16 + 1;
                }
                    private Name41<TParam1>.Name5* Name16(Name15<byte> value63, string value64) { return default!; }
                    private Name41<TParam1>.Name5* Name6(Name2 value65, string value66) { return default!; }
                    private static nuint Name10() { return default!; }
                    public bool Equals(Name41<TParam1> value67) { return default!; }
                    private unsafe partial struct Name5
                    {
                        internal int Name7;
                        internal int Name8;
                        internal ulong Name12;
                        internal ulong Name13;
                    }
                }
                public unsafe partial class Name42 : Name45
                {
                    internal Name42(string value68, string value69, long value70, long value71, string value72, int value73, long value74, Name39 value75) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name43 : Name45
                {
                    internal Name43(string value76, string value77, long value78, long value79, string value80, int value81, long value82, Name39 value83) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name44
                {
                    internal Name39 Name38;
                }
                public unsafe partial class Name45 : global::System.InvalidOperationException
                {
                    internal Name45(string value84, string value85, long value86, long value87, string value88, int value89, long value90, Name39 value91, global::System.Exception? value92 = default, int value93 = 0, int value94 = 0) { }
                }
            }

            """";

        private const string Source1012 =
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
            namespace CanonicalCase_1012
            {
                public unsafe partial class Name4<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static void Name3(Name1* value1, uint value2, uint value3)
                {
                    uint value4 = value3;
                    uint value5 = value4;
                    while (true)
                    {
                        value5 = (value5 + 1) & value2;
                        uint value6 = value1[value5].Name2;
                        if (value6 == 0)   // <- MUST-NOT-FIRE here
                        {
                            value1[value4] = default;
                            return;
                        }

                        uint value7 = value6 & value2;
                        if (((value5 - value7) & value2) >= ((value5 - value4) & value2))
                        {
                            value1[value4] = value1[value5];
                            value4 = value5;
                        }
                    }
                }
            // END_CITED
                    public void Dispose() { }
                    private unsafe partial struct Name1
                    {
                        internal uint Name2;
                    }
                }
            }

            """";

        private const string Source1013 =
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
            namespace CanonicalCase_1013
            {
                public unsafe partial class Name9<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                    public void Name2(int value1)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(value1);
                    Name1(nameof(Name2));
                    if (value1 <= Name3)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    Name4++;
                    Name5(Name6(value1), nameof(Name2));
                }
            // END_CITED
                    private const int Name7 = 16;
                    private const int Name8 = 1073741824;
                    private uint Name4;
                    private int Name3;
                    public void Dispose() { }
                        private static int Name6(int value2)
                {
                    
                    long value3 = ((long)value2 * 8 + 4) / 5;
                    if (value3 < Name7)
                    {
                        value3 = Name7;
                    }

                    ulong value4 = BitOperations.RoundUpToPowerOf2((ulong)value3);
                    if (value4 > Name8)
                    {
                        throw new InvalidOperationException("…1");
                    }

                    return (int)value4;
                }
                    private void Name5(int value5, string value6) { Name3 = value5; }
                    private void Name1(string value7) { }
                }
            }

            """";

        private const string Source1014 =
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
            namespace CanonicalCase_1014
            {
                public unsafe partial class Name8<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private bool Name7(TParam1 value1, uint value2, out Name1* value3)
                {
                    int value4 = Name2;
                    if (value4 != 0)
                    {
                        uint value5 = (uint)value4 - 1;
                        uint value6 = value2 & value5;
                        Name1* value7 = Name3;
                        while (true)
                        {
                            Name1* value8 = value7 + value6;
                            uint value9 = value8->Name4;
                            if (value9 == 0)   // <- MUST-NOT-FIRE here
                            {
                                break;
                            }

                            if (value9 == value2 && Name5(value8->Name6, value1))
                            {
                                value3 = value8;
                                return true;
                            }

                            value6 = (value6 + 1) & value5;
                        }
                    }

                    value3 = null;
                    return false;
                }
            // END_CITED
                    private Name8<TParam1, TParam2>.Name1* Name3;
                    private int Name2;
                    public void Dispose() { }
                    private static bool Name5(TParam1 value10, TParam1 value11) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal TParam1 Name6;
                        internal uint Name4;
                    }
                }
            }

            """";

        private const string Source1015 =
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
            namespace CanonicalCase_1015
            {
                public sealed unsafe partial class Name4<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                private static void Name3(Name1* value1, int value2, Name1* value3, int value4)
                {
                    if (value1 == null)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    uint value5 = (uint)value4 - 1;
                    for (int value6 = 0; value6 < value2; value6++)
                    {
                        uint value7 = value1[value6].Name2;
                        if (value7 != 0)
                        {
                            uint value8 = value7 & value5;
                            while (value3[value8].Name2 != 0)
                            {
                                value8 = (value8 + 1) & value5;
                            }

                            value3[value8] = value1[value6];
                        }
                    }
                }
            // END_CITED
                    private Name1* _slots;
                    private int _capacity;
                    public Name4()
                    {
                        _slots = null;
                        _capacity = 0;
                    }
                    internal void Grow(int nextCapacity)
                    {
                        if (nextCapacity < 16)
                            nextCapacity = 16;
                        Name1* oldSlots = _slots;
                        int oldCapacity = _capacity;
                        Name1* mem = (Name1*)NativeMemory.AllocZeroed((nuint)nextCapacity, (nuint)sizeof(Name1));
                        Name3(oldSlots, oldCapacity, mem, nextCapacity);
                        if (oldSlots != null)
                            NativeMemory.Free(oldSlots);
                        _slots = mem;
                        _capacity = nextCapacity;
                    }
                    public void Dispose()
                    {
                        if (_slots != null)
                        {
                            void* ptr = _slots;
                            _slots = null;
                            _capacity = 0;
                            NativeMemory.Free(ptr);
                        }
                    }
                    private unsafe partial struct Name1
                    {
                        internal uint Name2;
                    }
                }
            }

            """";

        private const string Source1016 =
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
            namespace CanonicalCase_1016
            {
                public unsafe partial class Name13 : Name24
                {
                    private readonly long value3;
                    internal Name13(string value6, string value7, long value8, long value9, string value10, int value11, long value3, Name7 value12) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name21<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name10(string value1)
                {
                    if (Name1 != 0   // <- MUST-NOT-FIRE here
                        && (Name2 is null || Name2.Name3 == Name4)
                        && (Name5 is null || Name5.Name6 == Name7.Name8))
                    {
                        return;
                    }

                    Name9(value1);
                }
            // END_CITED
                    private const string Name14 = "…";
                    private const byte Name17 = 1;
                    private const byte Name19 = 2;
                    private readonly Name22? Name2 = default!;
                    private readonly Name23<byte>? Name5 = default!;
                    private readonly byte Name16;
                    private Name7 Name11;
                    private byte Name1;
                    private ulong Name4;
                    private int Name15;
                    public void Dispose() { }
                        [MethodImpl(MethodImplOptions.NoInlining)]
                private void Name9(string value2)
                {
                    if (Name11 == Name7.Name12)
                    {
                        throw new Name13(
                            $"…1{value2}…2",
                            Name14,
                            0,
                            0,
                            value2,
                            Name15,
                            value3: 0,
                            Name11);
                    }

                    if (Name16 == Name17)
                    {
                        if (Name2!.Name3 != Name4)
                        {
                            Name2.Name18(Name4 & ~(3UL << 62), value4: 0, value5: false, value2);
                        }
                    }
                    else if (Name16 == Name19)
                    {
                        Name5!.Name20(value2);
                    }
                }
                }
                internal unsafe partial class Name22
                {
                    internal ulong Name3;
                    internal void Name18(ulong value13, ulong value4, bool value5, string value14) { }
                }
                public unsafe partial class Name23<TParam3> : global::System.IDisposable where TParam3 : unmanaged
                {
                    internal Name7 Name6 { get; }
                    public void Dispose() { }
                    internal void Name20(string value15) { }
                }
                public unsafe partial class Name24 : global::System.InvalidOperationException
                {
                    internal Name24(string value16, string value17, long value18, long value19, string value20, int value21, long value22, Name7 value23, global::System.Exception? value24 = default, int value25 = 0, int value26 = 0) { }
                }
                public enum Name7
                {
                    Name8 = 0,
                    Name25 = 1,
                    Name26 = 2,
                    Name27 = 3,
                    Name12 = 4,
                    Name28 = 5,
                    Name29 = 6,
                }
            }

            """";

        private const string Source1017 =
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
            namespace CanonicalCase_1017
            {
                public unsafe partial class Name12<TParam1, TParam2> : global::System.IDisposable where TParam1 : unmanaged where TParam2 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name11(string value1)
                {
                    if (Name1 != 0   // <- MUST-NOT-FIRE here
                        && Name2 == 0
                        && (Name3 is null || Name3.Name4 == Name5)
                        && (Name6 is null || Name6.Name7 == Name8.Name9))
                    {
                        return;
                    }

                    Name10(value1);
                }
            // END_CITED
                    private readonly Name13? Name3 = default!;
                    private readonly Name14<byte>? Name6 = default!;
                    private byte Name1;
                    private ulong Name5;
                    private int Name2;
                    public void Dispose() { }
                    private void Name10(string value2) { if (Name1 == 0) { throw new InvalidOperationException(value2); } }
                }
                internal unsafe partial class Name13
                {
                    internal ulong Name4;
                }
                public unsafe partial class Name14<TParam3> : global::System.IDisposable where TParam3 : unmanaged
                {
                    internal Name8 Name7 { get; }
                    public void Dispose() { }
                }
                public enum Name8
                {
                    Name9 = 0,
                    Name15 = 1,
                    Name16 = 2,
                    Name17 = 3,
                    Name18 = 4,
                    Name19 = 5,
                    Name20 = 6,
                }
            }

            """";

        private const string Source1018 =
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
            namespace CanonicalCase_1018
            {
                internal unsafe partial class Name7
                {
                    internal static Name7 Name8(global::System.Runtime.InteropServices.SafeBuffer value5, nuint value6, nuint value7, long value8 = 0L) { return default!; }
                }
                public unsafe partial class Name9 : global::System.IDisposable
                {
            // BEGIN_CITED
                private Name9(string value1, bool value2)
                {
                    ArgumentException.ThrowIfNullOrEmpty(value1);
                    Name1 = !value2;
                    FileStream value3 = new(
                        value1,
                        FileMode.Open,
                        value2 ? FileAccess.ReadWrite : FileAccess.Read,
                        FileShare.Read,
                        bufferSize: 1,
                        FileOptions.None);
                    try
                    {
                        Name2 = value3.Length;
                        if (Name2 == 0)   // <- MUST-NOT-FIRE here
                        {
                            value3.Dispose();
                            return;
                        }

                        MemoryMappedFileAccess value4 = value2 ? MemoryMappedFileAccess.ReadWrite : MemoryMappedFileAccess.Read;
                        Name3 = MemoryMappedFile.CreateFromFile(
                            value3,
                            mapName: null,
                            capacity: 0,
                            value4,
                            HandleInheritability.None,
                            leaveOpen: false);
                        Name4 = Name3.CreateViewAccessor(0, 0, value4);
                        Name5 = Name4.SafeMemoryMappedViewHandle;
                        
                        
                        Name6 = Name7.Name8(Name5, 0, checked((nuint)Name2));
                    }
                    catch
                    {
                        Name4?.Dispose();
                        Name3?.Dispose();
                        value3.Dispose();
                        throw;
                    }
                }
            // END_CITED
                    private readonly global::System.IO.MemoryMappedFiles.MemoryMappedFile? Name3 = default!;
                    private readonly global::System.IO.MemoryMappedFiles.MemoryMappedViewAccessor? Name4 = default!;
                    private readonly global::System.Runtime.InteropServices.SafeBuffer? Name5 = default!;
                    private readonly Name7? Name6 = default!;
                    public long Name2 { get; }
                    public bool Name1 { get; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source1019 =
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
            namespace CanonicalCase_1019
            {
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                
                private static Name1? Name10()
                {
                    foreach (ref readonly Name1 value1 in Name2.Name3.AsSpan(0, Name2.Name4))
                    {
                        if (value1.Name5 is not null   // <- MUST-NOT-FIRE here
                            && value1.Name5.TryGetTarget(out Thread? value2)
                            && value2.IsAlive)
                        {
                            continue;
                        }

                        if (Volatile.Read(ref value1.Name6.Name7) == Name8)
                        {
                            Name9(ref value1.Name6);
                        }

                        Volatile.Write(ref value1.Name6.Name7, long.MinValue);
                        return value1;
                    }

                    return null;
                }
            // END_CITED
                    internal static long Name8 { get; }
                    private static void Name9(ref Name11.Name12 value3) { }
                    internal unsafe partial class Name1
                    {
                        internal Name11.Name12 Name6;
                        internal global::System.WeakReference<global::System.Threading.Thread>? Name5 = default!;
                    }
                    internal unsafe partial struct Name12
                    {
                        internal long Name7;
                    }
                    private static unsafe partial class Name2
                    {
                        internal static Name11.Name1[] Name3 = default!;
                        internal static int Name4;
                    }
                }
            }

            """";

        private const string Source1020 =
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
            namespace CanonicalCase_1020
            {
                internal static unsafe partial class Name18
                {
            // BEGIN_CITED
                private static Name1 Name16(long value1)
                {
                    Name2.Name3(1);
                    lock (Name4.Name5)
                    {
                        Name1?[] value2 = Name6 ??= new Name1[Name7];
                        foreach (ref Name1? value3 in value2.AsSpan())
                        {
                            Name1? value4 = value3;
                            if (value4 is null)
                            {
                                value4 = new Name1();
                                value3 = value4;
                                Name8++;
                            }
                            if (value4.Name9 is not null   // <- MUST-NOT-FIRE here
                                && value4.Name9.TryGetTarget(out Thread? value5)
                                && value5.IsAlive)
                            {
                                continue;
                            }
                            Name2.Name3(2);
                            if (Volatile.Read(ref value4.Name10) == value1)
                            {
                                Name11(ref Name12, value4);
                            }
                            value4.Name13(value1);
                            Name2.Name3(3);
                            Name14 ??= Thread.CurrentThread;
                            value4.Name9 = new WeakReference<Thread>(Name14);
                            return value4;
                        }
                        
                        
                        return Name4.Name15;
                    }
                }
            // END_CITED
                    internal const int Name7 = 64;
                    private static Name18.Name1?[]? Name6 = default!;
                    private static int Name8;
                    private static Name18.Name19 Name12;
                    private static global::System.Threading.Thread? Name14 = default!;
                    private static void Name11(ref Name18.Name19 value7, Name18.Name1 value8) { }
                    private unsafe partial class Name1
                    {
                        internal long Name10;
                        internal global::System.WeakReference<global::System.Threading.Thread>? Name9 = default!;
                        internal void Name13(long value9) { }
                        public Name1() { }
                    }
                    private unsafe partial struct Name19
                    {
                    }
                    private static unsafe partial class Name4
                    {
                        internal static readonly global::System.Threading.Lock Name5 = default!;
                        internal static readonly Name18.Name1 Name15 = default!;
                    }
                }
                internal static unsafe partial class Name2
                {
                    private static int Name17;
                        internal static void Name3(int value6)
                {
                    if (Interlocked.CompareExchange(ref Name17, 0, value6) == value6)
                    {
                        throw new OutOfMemoryException("…1");
                    }
                }
                }
            }

            """";

        private const string Source1021 =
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
            namespace CanonicalCase_1021
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static void Name1(ref long value1, long value2, ref bool value3)
                {
                    while (true)
                    {
                        long value4 = Volatile.Read(ref value1);
                        if (value2 > long.MaxValue - value4)
                        {
                            if (Interlocked.CompareExchange(ref value1, long.MaxValue, value4) != value4)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }
                            Volatile.Write(ref value3, true);
                            return;
                        }
                        if (Interlocked.CompareExchange(ref value1, value4 + value2, value4) == value4)
                        {
                            return;
                        }
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source1022 =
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
            namespace CanonicalCase_1022
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static void Name1(ref long value1, long value2, ref bool value3)
                {
                    while (true)
                    {
                        long value4 = Volatile.Read(ref value1);
                        if (value2 > long.MaxValue - value4)
                        {
                            if (Interlocked.CompareExchange(ref value1, long.MaxValue, value4) != value4)
                            {
                                continue;
                            }
                            Volatile.Write(ref value3, true);
                            return;
                        }
                        if (Interlocked.CompareExchange(ref value1, value4 + value2, value4) == value4)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source1023 =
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
            namespace CanonicalCase_1023
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                private static void Name2(long value1)
                {
                    while (true)
                    {
                        long value2 = Volatile.Read(ref Name1);
                        if (value1 <= value2 || Interlocked.CompareExchange(ref Name1, value1, value2) == value2)   // <- MUST-NOT-FIRE here
                        {
                            break;
                        }
                    }
                }
            // END_CITED
                    private static long Name1;
                }
            }

            """";

        private const string Source1024 =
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
            namespace CanonicalCase_1024
            {
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static void Name8<TParam1>(scoped Span<TParam1> value1)
                {
                    if (!Name1)
                    {
                        value1.Clear();
                        return;
                    }

                    if (value1.IsEmpty)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    Name2 value2 = Name3();
                    value1.Clear();
                    
                    
                    long value3 = (long)value1.Length * Unsafe.SizeOf<TParam1>();
                    Name4(value2, ref value2.Name5, 1);
                    Name4(value2, ref value2.Name6, value3);
                    Name4(value2, ref value2.Name7, value3);
                }
            // END_CITED
                    internal static bool Name1 { get; }
                    private static Name9.Name2 Name3() { return default!; }
                    private static void Name4(Name9.Name2 value4, ref long value5, long value6) { }
                    private unsafe partial class Name2
                    {
                        internal long Name5;
                        internal long Name6;
                        internal long Name7;
                    }
                }
            }

            """";

        private const string Source1025 =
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
            namespace CanonicalCase_1025
            {
                public unsafe partial class Name7
                {
            // BEGIN_CITED
                internal static bool Name6(
                    string value1,
                    string value2,
                    out long value3)
                {
                    value3 = 0;
                    long value4 = long.MaxValue;

                    try
                    {
                        string? value5 = null;
                        string? value6 = null;
                        if (File.Exists(value1))
                        {
                            foreach (string value7 in File.ReadAllLines(value1))
                            {
                                if (value7.StartsWith("…1", StringComparison.Ordinal))
                                {
                                    value5 = value7.Substring(3).Trim().TrimStart('/');
                                }
                                else
                                {
                                    int value8 = value7.IndexOf(':', StringComparison.Ordinal);
                                    if (value8 > 0)
                                    {
                                        int value9 = value7.IndexOf(':', value8 + 1);
                                        if (value9 > value8)
                                        {
                                            ReadOnlySpan<char> value10 = value7.AsSpan(value8 + 1, value9 - value8 - 1);
                                            if (Name1(value10))
                                            {
                                                value6 = value7.Substring(value9 + 1).Trim().TrimStart('/');
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        
                        StringComparison value11 = OperatingSystem.IsWindows()
                            ? StringComparison.OrdinalIgnoreCase
                            : StringComparison.Ordinal;
                        string value12 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value2));
                        if (Directory.Exists(value12))
                        {
                            string value13 = string.IsNullOrEmpty(value5)
                                ? value12
                                : Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(value12, value5)));
                            if (!Directory.Exists(value13))
                            {
                                value13 = value12;
                            }

                            string? value14 = value13;
                            while (Name2(value14, value12, value11))
                            {
                                Name3(Path.Combine(value14!, "…2"), ref value4);
                                if (string.Equals(value14, value12, value11))   // <- MUST-FIRE here
                                {
                                    break;
                                }

                                value14 = Path.GetDirectoryName(value14);
                            }

                            
                            string value15 = Path.TrimEndingDirectorySeparator(Path.Combine(value12, "…3"));
                            if (Directory.Exists(value15))
                            {
                                string value16 = string.IsNullOrEmpty(value6)
                                    ? value15
                                    : Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(value15, value6)));
                                if (!Directory.Exists(value16))
                                {
                                    value16 = value15;
                                }

                                string? value17 = value16;
                                while (Name2(value17, value15, value11))
                                {
                                    Name3(Path.Combine(value17!, "…4"), ref value4);
                                    Name4(Path.Combine(value17!, "…5"), ref value4);
                                    if (string.Equals(value17, value15, value11))
                                    {
                                        break;
                                    }

                                    value17 = Path.GetDirectoryName(value17);
                                }
                            }
                        }
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }

                    if (value4 > 0 && value4 < Name5)
                    {
                        value3 = value4;
                        return true;
                    }

                    return false;
                }
            // END_CITED
                    private const long Name5 = 1152921504606846976L;
                    private static bool Name2(string? value18, string value19, global::System.StringComparison value20)
                    {
                        if (string.IsNullOrEmpty(value18))
                        {
                            return false;
                        }

                        if (string.Equals(value18, value19, value20))
                        {
                            return true;
                        }

                        return value18.Length > value19.Length
                            && value18.StartsWith(value19, value20)
                            && (value18[value19.Length] == Path.DirectorySeparatorChar || value18[value19.Length] == Path.AltDirectorySeparatorChar);
                    }
                    private static bool Name1(global::System.ReadOnlySpan<char> value21) { return default!; }
                    private static void Name3(string value22, ref long value23) { }
                    private static void Name4(string value24, ref long value25) { }
                }
            }

            """";

        private const string Source1026 =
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
            namespace CanonicalCase_1026
            {
                public unsafe partial class Name7
                {
            // BEGIN_CITED
                internal static bool Name6(
                    string value1,
                    string value2,
                    out long value3)
                {
                    value3 = 0;
                    long value4 = long.MaxValue;

                    try
                    {
                        string? value5 = null;
                        string? value6 = null;
                        if (File.Exists(value1))
                        {
                            foreach (string value7 in File.ReadAllLines(value1))
                            {
                                if (value7.StartsWith("…1", StringComparison.Ordinal))
                                {
                                    value5 = value7.Substring(3).Trim().TrimStart('/');
                                }
                                else
                                {
                                    int value8 = value7.IndexOf(':', StringComparison.Ordinal);
                                    if (value8 > 0)
                                    {
                                        int value9 = value7.IndexOf(':', value8 + 1);
                                        if (value9 > value8)
                                        {
                                            ReadOnlySpan<char> value10 = value7.AsSpan(value8 + 1, value9 - value8 - 1);
                                            if (Name1(value10))
                                            {
                                                value6 = value7.Substring(value9 + 1).Trim().TrimStart('/');
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        
                        StringComparison value11 = OperatingSystem.IsWindows()
                            ? StringComparison.OrdinalIgnoreCase
                            : StringComparison.Ordinal;
                        string value12 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value2));
                        if (Directory.Exists(value12))
                        {
                            string value13 = string.IsNullOrEmpty(value5)
                                ? value12
                                : Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(value12, value5)));
                            if (!Directory.Exists(value13))
                            {
                                value13 = value12;
                            }

                            string? value14 = value13;
                            while (Name2(value14, value12, value11))
                            {
                                Name3(Path.Combine(value14!, "…2"), ref value4);
                                if (string.Equals(value14, value12, value11))
                                {
                                    break;
                                }

                                value14 = Path.GetDirectoryName(value14);
                            }

                            
                            string value15 = Path.TrimEndingDirectorySeparator(Path.Combine(value12, "…3"));
                            if (Directory.Exists(value15))
                            {
                                string value16 = string.IsNullOrEmpty(value6)
                                    ? value15
                                    : Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(value15, value6)));
                                if (!Directory.Exists(value16))
                                {
                                    value16 = value15;
                                }

                                string? value17 = value16;
                                while (Name2(value17, value15, value11))
                                {
                                    Name3(Path.Combine(value17!, "…4"), ref value4);
                                    Name4(Path.Combine(value17!, "…5"), ref value4);
                                    if (string.Equals(value17, value15, value11))   // <- MUST-FIRE here
                                    {
                                        break;
                                    }

                                    value17 = Path.GetDirectoryName(value17);
                                }
                            }
                        }
                    }
                    catch (IOException)
                    {
                    }
                    catch (UnauthorizedAccessException)
                    {
                    }

                    if (value4 > 0 && value4 < Name5)
                    {
                        value3 = value4;
                        return true;
                    }

                    return false;
                }
            // END_CITED
                    private const long Name5 = 1152921504606846976L;
                    private static bool Name2(string? value18, string value19, global::System.StringComparison value20)
                    {
                        if (string.IsNullOrEmpty(value18))
                        {
                            return false;
                        }

                        if (string.Equals(value18, value19, value20))
                        {
                            return true;
                        }

                        return value18.Length > value19.Length
                            && value18.StartsWith(value19, value20)
                            && (value18[value19.Length] == Path.DirectorySeparatorChar || value18[value19.Length] == Path.AltDirectorySeparatorChar);
                    }
                    private static bool Name1(global::System.ReadOnlySpan<char> value21) { return default!; }
                    private static void Name3(string value22, ref long value23) { }
                    private static void Name4(string value24, ref long value25) { }
                }
            }

            """";

        private const string Source1027 =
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
            namespace CanonicalCase_1027
            {
                public unsafe partial class Name2
                {
            // BEGIN_CITED
                private static bool Name1(ReadOnlySpan<char> value1)
                {
                    while (!value1.IsEmpty)
                    {
                        int value2 = value1.IndexOf(',');
                        ReadOnlySpan<char> value3 = value2 < 0 ? value1 : value1.Slice(0, value2);
                        if (value3.Equals("…1".AsSpan(), StringComparison.Ordinal))
                        {
                            return true;
                        }

                        if (value2 < 0)   // <- MUST-NOT-FIRE here
                        {
                            break;
                        }

                        value1 = value1.Slice(value2 + 1);
                    }

                    return false;
                }
            // END_CITED
                }
            }

            """";

        private const string Source1028 =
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
            namespace CanonicalCase_1028
            {
                public enum Name1
                {
                    Name27 = 0,
                    Name2 = 1,
                    Name28 = 2,
                    Name29 = 3,
                    Name30 = 4,
                    Name31 = 5,
                    Name32 = 6,
                    Name33 = 7,
                    Name34 = 8,
                    Name35 = 9,
                    Name36 = 10,
                    Name37 = 11,
                    Name38 = 12,
                    Name39 = 13,
                    Name40 = 14,
                    Name41 = 15,
                    Name42 = 16,
                    Name43 = 17,
                    Name44 = 18,
                    Name45 = 19,
                    Name46 = 20,
                    Name47 = 21,
                    Name48 = 22,
                    Name49 = 23,
                    Name50 = 24,
                    Name51 = 25,
                    Name52 = 26,
                    Name53 = 27,
                    Name54 = 28,
                    Name55 = 29,
                    Name56 = 30,
                    Name57 = 31,
                    Name58 = 32,
                    Name59 = 33,
                    Name60 = 34,
                    Name61 = 35,
                    Name62 = 36,
                }
                internal static unsafe partial class Name11
                {
                    internal static void Name12(ref long value13, long value14, ref bool value15) { }
                }
                public unsafe readonly partial record struct Name22
                {
                    internal Name22(long value16, long value17, long value18, long? value19, Name1 value20, nuint value21, nuint value22, long value23, long value24, long value25 = 0L) { }
                    public long? Name24 { get; init; }
                }
                public unsafe partial class Name26
                {
            // BEGIN_CITED
                internal void Name16(nuint value1, long value2 = 0,
                    Name1 value3 = Name1.Name2, long value4 = 0)
                {
                    if (value1 == 0)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    long value5 = checked((long)value1);
                    lock (Name3)
                    {
                        Name4(value5);
                        Name5 -= value5;
                        Name6 += value5;
                        Name7 = Math.Max(Name7, Name6);
                        
                        
                        Name8++;
                        Name9(ref Name10);
                        Name11.Name12(ref Name13, value5, ref Name14);
                        Name15(value3, value2, value1, value6: value4);
                    }
                }
            // END_CITED
                    private readonly global::System.Threading.Lock Name3 = default!;
                    private readonly Name22[] Name17 = default!;
                    private int Name21;
                    private int Name25;
                    private long Name18;
                    private bool Name19;
                    private long Name6;
                    private long Name5;
                    private long Name7;
                    private long Name10;
                    private long Name8;
                    private long Name13;
                    private bool Name14;
                    public long Name23 { get; }
                        private void Name15(Name1 value8, long value9, nuint value10,
                    nuint value11 = 0, long value6 = 0, long? value12 = null)
                {
                    if (Name17.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name18 == long.MaxValue)
                    {
                        Name19 = true;
                        Name20();
                        return;
                    }
                    Name18++;
                    Name17[Name21] = new Name22(
                        Name18, System.Diagnostics.Stopwatch.GetTimestamp(), Name23,
                        value9 == 0 ? null : value9, value8, value10, value11,
                        Name6, Name5, value6)
                    { Name24 = value12 };
                    Name21++;
                    if (Name21 == Name17.Length)
                    {
                        Name21 = 0;
                    }
                    if (Name25 == Name17.Length)
                    {
                        Name20();
                    }
                    else
                    {
                        Name25++;
                    }
                }
                    private void Name20() { }
                    private void Name9(ref long value26) { }
                        private void Name4(long value7)
                {
                    if (value7 > Name5)
                    {
                        throw new InvalidOperationException("…1");
                    }
                }
                }
            }

            """";

        private const string Source1029 =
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
            namespace CanonicalCase_1029
            {
                public unsafe readonly partial record struct Name16
                {
                    internal Name16(long value11, long value12, long value13, long? value14, Name7 value15, nuint value16, nuint value17, long value18, long value19, long value20 = 0L) { }
                    public long? Name19 { get; init; }
                }
                public unsafe partial class Name21
                {
            // BEGIN_CITED
                internal void Name10(nuint value1, long value2 = 0)
                {
                    if (value1 == 0)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    long value3 = checked((long)value1);
                    lock (Name1)
                    {
                        Name2(value3);
                        Name3 -= value3;
                        Name4(ref Name5);
                        Name6(Name7.Name8, value2, value1);
                    }

                    Name9();
                }
            // END_CITED
                    private readonly global::System.Threading.Lock Name1 = default!;
                    private readonly Name16[] Name11 = default!;
                    private int Name15;
                    private int Name20;
                    private long Name12;
                    private bool Name13;
                    private long Name18;
                    private long Name3;
                    private long Name5;
                    public long Name17 { get; }
                    private void Name9() { }
                        private void Name6(Name7 value5, long value6, nuint value7,
                    nuint value8 = 0, long value9 = 0, long? value10 = null)
                {
                    if (Name11.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name12 == long.MaxValue)
                    {
                        Name13 = true;
                        Name14();
                        return;
                    }
                    Name12++;
                    Name11[Name15] = new Name16(
                        Name12, System.Diagnostics.Stopwatch.GetTimestamp(), Name17,
                        value6 == 0 ? null : value6, value5, value7, value8,
                        Name18, Name3, value9)
                    { Name19 = value10 };
                    Name15++;
                    if (Name15 == Name11.Length)
                    {
                        Name15 = 0;
                    }
                    if (Name20 == Name11.Length)
                    {
                        Name14();
                    }
                    else
                    {
                        Name20++;
                    }
                }
                    private void Name14() { }
                    private void Name4(ref long value21) { }
                        private void Name2(long value4)
                {
                    if (value4 > Name3)
                    {
                        throw new InvalidOperationException("…1");
                    }
                }
                }
                public enum Name7
                {
                    Name22 = 0,
                    Name23 = 1,
                    Name24 = 2,
                    Name25 = 3,
                    Name26 = 4,
                    Name8 = 5,
                    Name27 = 6,
                    Name28 = 7,
                    Name29 = 8,
                    Name30 = 9,
                    Name31 = 10,
                    Name32 = 11,
                    Name33 = 12,
                    Name34 = 13,
                    Name35 = 14,
                    Name36 = 15,
                    Name37 = 16,
                    Name38 = 17,
                    Name39 = 18,
                    Name40 = 19,
                    Name41 = 20,
                    Name42 = 21,
                    Name43 = 22,
                    Name44 = 23,
                    Name45 = 24,
                    Name46 = 25,
                    Name47 = 26,
                    Name48 = 27,
                    Name49 = 28,
                    Name50 = 29,
                    Name51 = 30,
                    Name52 = 31,
                    Name53 = 32,
                    Name54 = 33,
                    Name55 = 34,
                    Name56 = 35,
                    Name57 = 36,
                }
            }

            """";

        private const string Source1030 =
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
            namespace CanonicalCase_1030
            {
                public enum Name1
                {
                    Name22 = 0,
                    Name23 = 1,
                    Name24 = 2,
                    Name2 = 3,
                    Name25 = 4,
                    Name26 = 5,
                    Name27 = 6,
                    Name28 = 7,
                    Name29 = 8,
                    Name30 = 9,
                    Name31 = 10,
                    Name32 = 11,
                    Name33 = 12,
                    Name34 = 13,
                    Name35 = 14,
                    Name36 = 15,
                    Name37 = 16,
                    Name38 = 17,
                    Name39 = 18,
                    Name40 = 19,
                    Name41 = 20,
                    Name42 = 21,
                    Name43 = 22,
                    Name44 = 23,
                    Name45 = 24,
                    Name46 = 25,
                    Name47 = 26,
                    Name48 = 27,
                    Name49 = 28,
                    Name50 = 29,
                    Name51 = 30,
                    Name52 = 31,
                    Name53 = 32,
                    Name54 = 33,
                    Name55 = 34,
                    Name56 = 35,
                    Name57 = 36,
                }
                public unsafe readonly partial record struct Name16
                {
                    internal Name16(long value12, long value13, long value14, long? value15, Name1 value16, nuint value17, nuint value18, long value19, long value20, long value21 = 0L) { }
                    public long? Name19 { get; init; }
                }
                public unsafe partial class Name21
                {
            // BEGIN_CITED
                internal void Name10(nuint value1, long value2 = 0,
                    Name1 value3 = Name1.Name2, long value4 = 0)
                {
                    if (value1 == 0)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    long value5 = checked((long)value1);
                    lock (Name3)
                    {
                        if (value5 > Name4 || Name5 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name4 -= value5;
                        Name5--;
                        Name6(ref Name7);
                        Name8(value3, value2, value1, value6: value4);
                    }

                    Name9();
                }
            // END_CITED
                    private readonly global::System.Threading.Lock Name3 = default!;
                    private readonly Name16[] Name11 = default!;
                    private int Name15;
                    private int Name20;
                    private long Name12;
                    private bool Name13;
                    private long Name4;
                    private long Name18;
                    private long Name7;
                    private long Name5;
                    public long Name17 { get; }
                    private void Name9() { }
                        private void Name8(Name1 value7, long value8, nuint value9,
                    nuint value10 = 0, long value6 = 0, long? value11 = null)
                {
                    if (Name11.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name12 == long.MaxValue)
                    {
                        Name13 = true;
                        Name14();
                        return;
                    }
                    Name12++;
                    Name11[Name15] = new Name16(
                        Name12, System.Diagnostics.Stopwatch.GetTimestamp(), Name17,
                        value8 == 0 ? null : value8, value7, value9, value10,
                        Name4, Name18, value6)
                    { Name19 = value11 };
                    Name15++;
                    if (Name15 == Name11.Length)
                    {
                        Name15 = 0;
                    }
                    if (Name20 == Name11.Length)
                    {
                        Name14();
                    }
                    else
                    {
                        Name20++;
                    }
                }
                    private void Name14() { }
                    private void Name6(ref long value22) { }
                }
            }

            """";

        private const string Source1031 =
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
            namespace CanonicalCase_1031
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                internal static void Name2(ref int value1)
                {
                    while (true)
                    {
                        int value2 = Volatile.Read(ref value1);
                        int value3 = value2 & Name1;
                        if (value2 == value3   // <- MUST-NOT-FIRE here
                            || Interlocked.CompareExchange(
                                ref value1,
                                value3,
                                value2)
                            == value2)
                        {
                            return;
                        }
                    }
                }
            // END_CITED
                    private const int Name1 = 2147483647;
                }
            }

            """";

        private const string Source1032 =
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
            namespace CanonicalCase_1032
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name4 { get; set; }
                    internal static void Name15(bool value9) { Name4 = value9; }
                    private static readonly Name1.Name5 Name14 = new Name1.Name5();
                    private static Name1.Name5 Name6() { return Name14; }
                    private static void Name7(Name1.Name5 value6, ref long value7, long value8) { value7 += value8; }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static void Name2(
                    nuint value3,
                    nuint value4)
                {
                    if (!Name4)
                    {
                        return;
                    }

                    Name5 value5 = Name6();
                    Name7(value5, ref value5.Name8, 1);
                    Name7(value5, ref value5.Name9, checked((long)value3));
                    Name7(value5, ref value5.Name10, checked((long)value4));
                }
                    private unsafe partial class Name5
                    {
                        internal long Name8;
                        internal long Name9;
                        internal long Name10;
                    }
                }
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                internal static void Name3(IntPtr value1, nuint value2)
                {
                    if (value2 == 0)   // <- MUST-FIRE here
                    {
                        return;
                    }

                    unsafe
                    {
                        NativeMemory.Clear((void*)value1, value2);
                    }

                    Name1.Name2(value2, value2);
                }
            // END_CITED
                }
            }

            """";

        private const string Source1033 =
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
            namespace CanonicalCase_1033
            {
                internal unsafe partial class Name7<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private protected void Name6(bool value1)
                {
                    if (value1)   // <- MUST-NOT-FIRE here
                    {
                        Volatile.Write(ref Name1, 0);
                        if (Volatile.Read(ref Name2) == Name3) Name4();
                        return;
                    }

                    Name5();
                }
            // END_CITED
                    private protected const int Name3 = 6;
                    private int Name2;
                    private int Name1;
                    private void Name5() { }
                    private void Name4() { }
                }
            }

            """";

        private const string Source1034 =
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
            namespace CanonicalCase_1034
            {
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                    [EditorBrowsable(EditorBrowsableState.Never)]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void Name11<TParam1>(object? value1, ref TParam1 value2, ulong value3, byte value4)
                    where TParam1 : unmanaged
                {
                    if (value4 == Name1)
                    {
                        if (Unsafe.As<Name2>(value1!).Name3 == value3)   // <- MUST-NOT-FIRE here
                        {
                            return;
                        }
                    }
                    else if (value4 == Name4)
                    {
                        if (Unsafe.As<Name5<TParam1>>(value1!).Name6((nint)Unsafe.AsPointer(ref value2), (uint)value3))
                        {
                            return;
                        }
                    }
                    else if (value4 == Name7)
                    {
                        if (Unsafe.As<Name8>(value1!).Name9((int)(uint)value3))
                        {
                            return;
                        }
                    }

                    Name10(value1, ref value2, value3, value4);
                }
            // END_CITED
                    internal const byte Name1 = 1;
                    internal const byte Name4 = 2;
                    internal const byte Name7 = 3;
                    private static void Name10<TParam2>(object? value5, ref TParam2 value6, ulong value7, byte value8) where TParam2 : unmanaged { if (value8 == 0) { throw new InvalidOperationException(); } }
                }
                internal unsafe partial class Name2
                {
                    internal ulong Name3;
                }
                public unsafe partial class Name5<TParam3> : global::System.IDisposable where TParam3 : unmanaged
                {
                    internal bool Name6(nint value9, uint value10) { return default!; }
                    public void Dispose() { }
                }
                internal unsafe partial class Name8
                {
                    internal bool Name9(int value11) { return default!; }
                }
            }

            """";

        private const string Source1035 =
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
            namespace CanonicalCase_1035
            {
                public unsafe delegate void Name1<TParam3, TParam4>(scoped ref TParam3 value17, scoped TParam4 value18) where TParam3 : unmanaged where TParam4 : allows ref struct;
                internal unsafe partial class Name13
                {
                    private Name27 Name20;
                    private int Name17;
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name19(string value16)
                {
                    if (Name20.Name22 != Name23.Name24)
                    {
                        throw Name18(value16);
                    }
                }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name14(string value14, int value15)
                {
                    if (value15 != Name17)
                    {
                        throw Name18(value14);
                    }

                    Name19(value14);
                    Name20.Name21++;
                }
                    internal void Name15() { }
                    private Name26 Name18(string value19) { return default!; }
                }
                public unsafe partial class Name16 : Name28
                {
                    internal Name16(string value20, string value21) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name23
                {
                    Name24 = 0,
                    Name29 = 1,
                    Name30 = 2,
                    Name31 = 3,
                    Name32 = 4,
                    Name33 = 5,
                    Name34 = 6,
                }
                public static unsafe partial class Name25
                {
            // BEGIN_CITED
                    [EditorBrowsable(EditorBrowsableState.Never)]
                public static void Name3<TParam1, TParam2>(object? value1, ref TParam1 value2, ulong value3, byte value4, TParam2 value5, Name1<TParam1, TParam2> value6)
                    where TParam1 : unmanaged
                    where TParam2 : allows ref struct
                {
                    ArgumentNullException.ThrowIfNull(value6);
                    if (value1 is null || value4 == 0)
                    {
                        Name2(nameof(Name3));
                    }

                    nint value7 = (nint)Unsafe.AsPointer(ref value2);
                    if (value4 == Name4)   // <- MUST-NOT-FIRE here
                    {
                        Name5<TParam1> value8 = Unsafe.As<Name5<TParam1>>(value1);
                        uint value9 = (uint)value3;
                        nint value10 = value8.Name6(value7, value9, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value10), value5);
                        }
                        finally
                        {
                            value8.Name7(value7, value9);
                        }

                        return;
                    }

                    if (value4 == Name8)
                    {
                        Name9 value11 = Unsafe.As<Name9>(value1);
                        value11.Name10(value3 & Name11, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                        }
                        finally
                        {
                            value11.Name12();
                        }

                        return;
                    }

                    Name13 value12 = Unsafe.As<Name13>(value1);
                    value12.Name14(nameof(Name3), (int)(uint)value3);
                    try
                    {
                        value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                    }
                    finally
                    {
                        value12.Name15();
                    }
                }
            // END_CITED
                    private const ulong Name11 = 4611686018427387903UL;
                    internal const byte Name8 = 1;
                    internal const byte Name4 = 2;
                        [DoesNotReturn]
                private static void Name2(string value13) =>
                    throw new Name16("…1", value13);
                }
                public unsafe partial class Name26 : Name28
                {
                    internal Name26(string value22, string value23, long value24, long value25, string value26, int value27, long value28, Name23 value29) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name27
                {
                    internal Name23 Name22;
                    internal int Name21;
                }
                public unsafe partial class Name28 : global::System.InvalidOperationException
                {
                    internal Name28(string value30, string value31, long value32, long value33, string value34, int value35, long value36, Name23 value37, global::System.Exception? value38 = default, int value39 = 0, int value40 = 0) { }
                }
                public unsafe partial class Name5<TParam5> : global::System.IDisposable where TParam5 : unmanaged
                {
                    internal nint Name6(nint value41, uint value42, string value43) { return default!; }
                    internal void Name7(nint value44, uint value45) { }
                    public void Dispose() { }
                }
                internal unsafe partial class Name9
                {
                    internal void Name12() { }
                    internal void Name10(ulong value46, string value47) { }
                }
            }

            """";

        private const string Source1036 =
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
            namespace CanonicalCase_1036
            {
                public unsafe delegate void Name1<TParam3, TParam4>(scoped ref TParam3 value17, scoped TParam4 value18) where TParam3 : unmanaged where TParam4 : allows ref struct;
                internal unsafe partial class Name13
                {
                    private Name27 Name20;
                    private int Name17;
                        
                
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private void Name19(string value16)
                {
                    if (Name20.Name22 != Name23.Name24)
                    {
                        throw Name18(value16);
                    }
                }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name14(string value14, int value15)
                {
                    if (value15 != Name17)
                    {
                        throw Name18(value14);
                    }

                    Name19(value14);
                    Name20.Name21++;
                }
                    internal void Name15() { }
                    private Name26 Name18(string value19) { return default!; }
                }
                public unsafe partial class Name16 : Name28
                {
                    internal Name16(string value20, string value21) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name23
                {
                    Name24 = 0,
                    Name29 = 1,
                    Name30 = 2,
                    Name31 = 3,
                    Name32 = 4,
                    Name33 = 5,
                    Name34 = 6,
                }
                public static unsafe partial class Name25
                {
            // BEGIN_CITED
                    [EditorBrowsable(EditorBrowsableState.Never)]
                public static void Name3<TParam1, TParam2>(object? value1, ref TParam1 value2, ulong value3, byte value4, TParam2 value5, Name1<TParam1, TParam2> value6)
                    where TParam1 : unmanaged
                    where TParam2 : allows ref struct
                {
                    ArgumentNullException.ThrowIfNull(value6);
                    if (value1 is null || value4 == 0)
                    {
                        Name2(nameof(Name3));
                    }

                    nint value7 = (nint)Unsafe.AsPointer(ref value2);
                    if (value4 == Name4)
                    {
                        Name5<TParam1> value8 = Unsafe.As<Name5<TParam1>>(value1);
                        uint value9 = (uint)value3;
                        nint value10 = value8.Name6(value7, value9, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value10), value5);
                        }
                        finally
                        {
                            value8.Name7(value7, value9);
                        }

                        return;
                    }

                    if (value4 == Name8)   // <- MUST-NOT-FIRE here
                    {
                        Name9 value11 = Unsafe.As<Name9>(value1);
                        value11.Name10(value3 & Name11, nameof(Name3));
                        try
                        {
                            value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                        }
                        finally
                        {
                            value11.Name12();
                        }

                        return;
                    }

                    Name13 value12 = Unsafe.As<Name13>(value1);
                    value12.Name14(nameof(Name3), (int)(uint)value3);
                    try
                    {
                        value6(ref Unsafe.AsRef<TParam1>((void*)value7), value5);
                    }
                    finally
                    {
                        value12.Name15();
                    }
                }
            // END_CITED
                    private const ulong Name11 = 4611686018427387903UL;
                    internal const byte Name8 = 1;
                    internal const byte Name4 = 2;
                        [DoesNotReturn]
                private static void Name2(string value13) =>
                    throw new Name16("…1", value13);
                }
                public unsafe partial class Name26 : Name28
                {
                    internal Name26(string value22, string value23, long value24, long value25, string value26, int value27, long value28, Name23 value29) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name27
                {
                    internal Name23 Name22;
                    internal int Name21;
                }
                public unsafe partial class Name28 : global::System.InvalidOperationException
                {
                    internal Name28(string value30, string value31, long value32, long value33, string value34, int value35, long value36, Name23 value37, global::System.Exception? value38 = default, int value39 = 0, int value40 = 0) { }
                }
                public unsafe partial class Name5<TParam5> : global::System.IDisposable where TParam5 : unmanaged
                {
                    internal nint Name6(nint value41, uint value42, string value43) { return default!; }
                    internal void Name7(nint value44, uint value45) { }
                    public void Dispose() { }
                }
                internal unsafe partial class Name9
                {
                    internal void Name12() { }
                    internal void Name10(ulong value46, string value47) { }
                }
            }

            """";

        private const string Source1037 =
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
            namespace CanonicalCase_1037
            {
                public enum Name1
                {
                    Name19 = 0,
                    Name29 = 1,
                    Name31 = 0,
                    Name32 = 1,
                }
                internal static unsafe partial class Name10
                {
                    internal static uint Name11(long value19) { return default!; }
                }
                internal unsafe partial struct Name15
                {
                    internal Name15(Name5 value20) { }
                }
                public enum Name17
                {
                    Name18 = 0,
                    Name33 = 1,
                    Name34 = 2,
                    Name35 = 3,
                    Name36 = 4,
                    Name37 = 5,
                    Name38 = 6,
                }
                public unsafe partial class Name2
                {
                }
                internal unsafe partial class Name23
                {
                    internal static Name23 Name24(Name5 value21, Name30 value22) { return default!; }
                }
                public unsafe partial class Name28<TParam1> : global::System.IDisposable, Name30 where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private Name28(
                    int value1,
                    nuint value2,
                    Name1 value3,
                    Name2? value4,
                    bool value5)
                {
                    if (value5)
                    {
                        ArgumentNullException.ThrowIfNull(value4);
                    }

                    Name3.Name4(value3, nameof(value3));
                    Name5 value6 = Name5.Current;
                    Name6 = Name7.Name8(value6);
                    Name9 = Name10.Name11(Name6);
                    ArgumentOutOfRangeException.ThrowIfNegative(value1);
                    Name12 = value3;
                    if (value4 is not null)
                    {
                        Name13 = value4;
                    }

                    Name14 = new Name15(value6);
                    Name16 = Name17.Name18;
                    if (value3 == Name1.Name19   // <- MUST-NOT-FIRE here
                        && value1 == 0
                        && value2 == 0
                        && (value4 is null
                            ? Name20(value6)
                            : Name21(value6, value4)))
                    {
                        return;
                    }

                    Name22 = Name23.Name24(value6, this);

                    try
                    {
                        if (value1 != 0)
                        {
                            nuint value7 = Name25(value1);
                            _ = Name26(value1, value7, "…1", value8: false, value9: value1, value10: value7, value11: true);
                        }

                        if (value2 != 0)
                        {
                            nuint value12 = (nuint)Unsafe.SizeOf<TParam1>();
                            nuint value13 = value2 / value12;
                            int value14 = value13 > int.MaxValue ? int.MaxValue : (int)value13;
                            _ = Name26(value14, value2, "…2", value8: false, value9: value14, value10: value2, value11: true);
                        }
                    }
                    catch
                    {
                        Name27();
                        throw;
                    }
                }
            // END_CITED
                    public long Name6 { get; }
                    private readonly Name1 Name12;
                    private readonly uint Name9;
                    private Name2? Name13 = default!;
                    private Name15 Name14;
                    private Name17 Name16;
                    private Name23? Name22 = default!;
                    private int Name26(int value23, nuint value24, string value25, bool value8, int value9, nuint value10, bool value11 = false, nuint value26 = 0U) { return default!; }
                    public void Dispose() { }
                    private int Name30;
                    private bool Name20(Name5 value27) { Name30 = 1; return true; }
                    private bool Name21(Name5 value28, Name2 value29) { Name30 = 2; return true; }
                    private void Name27() { }
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static nuint Name25(int value17)
                {
                    if (IntPtr.Size == 4)
                    {
                        ulong value18 = (ulong)(uint)value17 * (uint)Unsafe.SizeOf<TParam1>();
                        if (value18 > uint.MaxValue)
                        {
                            throw new OverflowException("…1");
                        }
                    }

                    return (nuint)(uint)value17 * (nuint)Unsafe.SizeOf<TParam1>();
                }
                    void Name30.Name39() { }
                }
                internal static unsafe partial class Name3
                {
                        internal static void Name4(Name1 value15, string value16)
                {
                    if (value15 is not Name1.Name19 and not Name1.Name29) throw new ArgumentOutOfRangeException(value16, value15, "…1");
                }
                }
                internal unsafe partial interface Name30
                {
                    void Name39();
                }
                internal unsafe partial class Name5
                {
                    internal static Name5 Current { get; }
                }
                internal static unsafe partial class Name7
                {
                    internal static long Name8(Name5 value30) { return default!; }
                }
            }

            """";

        private const string Source1038 =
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
            namespace CanonicalCase_1038
            {
                public unsafe partial class Name21<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name20(nint value1, uint value2, int value3)
                {
                    if (((uint)Name1 | (value2 & Name2)) == 0)
                    {
                        uint* value4 = Name3(value1);
                        uint value5 = *value4;
                        if (value5 != value2 || value5 >= Name4 - 1)   // <- MUST-NOT-FIRE here
                        {
                            Name5(value1, value2, value3, (Name6*)(value1 & ~(nint)Name7), value4);
                            return;
                        }

                        *value4 = value5 + 1;
                        Name8 -= (long)(uint)value3 * Unsafe.SizeOf<TParam1>();
                        ref nint value6 = ref Name9(BitOperations.LeadingZeroCount((uint)(value3 - 1)));
                        *(nint*)value1 = value6;
                        value6 = value1;
                        return;
                    }

                    if (Name1 == 0 && value1 == Name10 && value1 != 0)
                    {
                        int value7 = Name11;
                        ref Name12 value8 = ref Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(Name13!), value7);
                        if (value8.Name14 == value2 && value2 < (Name2 | (Name4 - 1)))
                        {
                            value8.Name14 = value2 + 1;
                            Name8 -= (long)(uint)value3 * Unsafe.SizeOf<TParam1>();
                            ref int value9 = ref Unsafe.Add(ref Unsafe.As<Name15, int>(ref Name16), Name17);
                            value8.Name18 = value9;
                            value9 = value7 + 1;
                            return;
                        }
                    }

                    Name19(value1, value2, value3);
                }
            // END_CITED
                    private const nuint Name7 = 65535U;
                    internal const uint Name2 = 1073741824U;
                    internal const uint Name4 = 1073741822U;
                    private int Name1;
                    private int Name11;
                    private int Name17;
                    private nint Name10;
                    private long Name8;
                    private Name21<TParam1>.Name15 Name16;
                    private Name21<TParam1>.Name12[]? Name13 = default!;
                    private ref nint Name9(int value10) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<nint>(); }
                    private static uint* Name3(nint value11) { return default!; }
                    private void Name5(nint value12, uint value13, int value14, Name6* value15, uint* value16) { }
                    private void Name19(nint value17, uint value18, int value19) { }
                    public void Dispose() { }
                    internal unsafe partial struct Name12
                    {
                        internal uint Name14;
                        internal int Name18;
                    }
                    [global::System.Runtime.CompilerServices.InlineArray(31)]
                    private unsafe partial struct Name15
                    {
                        private int Name22;
                    }
                }
                internal unsafe partial struct Name6
                {
                }
            }

            """";

        private const string Source1039 =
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
            namespace CanonicalCase_1039
            {
                public unsafe partial class Name7<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name6(nint value1, uint value2, string value3)
                {
                    if (((uint)Name1 | (value2 & Name2)) == 0 && (*Name3(value1) & ~Name4) == value2)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    Name5(value1, value2, value3);
                }
            // END_CITED
                    internal const uint Name2 = 1073741824U;
                    internal const uint Name4 = 2147483648U;
                    private int Name1;
                    private static uint* Name3(nint value4) { return default!; }
                    private void Name5(nint value5, uint value6, string value7) { if (value6 == 0) { throw new InvalidOperationException(value7); } }
                    public void Dispose() { }
                }
            }

            """";

        [Fact(DisplayName = "CC-0990")]
        public Task CC0990Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0990",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0990);

        [Fact(DisplayName = "CC-0991")]
        public Task CC0991Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0991",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0991);

        [Fact(DisplayName = "CC-0992")]
        public Task CC0992Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0992",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0992);

        [Fact(DisplayName = "CC-0993")]
        public Task CC0993Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0993",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0993);

        [Fact(DisplayName = "CC-0994")]
        public Task CC0994Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0994",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0994);

        [Fact(DisplayName = "CC-0995")]
        public Task CC0995Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0995",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0995);

        [Fact(DisplayName = "CC-0996")]
        public Task CC0996Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0996",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source0996);

        [Fact(DisplayName = "CC-0997")]
        public Task CC0997Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0997",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0997);

        [Fact(DisplayName = "CC-0998")]
        public Task CC0998Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 20 Dec 2026 (Overwatch ruling, b8): the equivalence of the early return needs the segment list to be acyclic, and its links live in unsafe
                // memory any pointer write can reach, so it is not proven: the Info is the answer. The stub source `return default!` is a list source now.
                "CC-0998",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0998);

        [Fact(DisplayName = "CC-0999")]
        public Task CC0999Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0999",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0999);

        [Fact(DisplayName = "CC-1000")]
        public Task CC1000Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1000",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1000);

        [Fact(DisplayName = "CC-1001")]
        public Task CC1001Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1001",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1001);

        [Fact(DisplayName = "CC-1002")]
        public Task CC1002Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1002",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1002);

        [Fact(DisplayName = "CC-1003")]
        public Task CC1003Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1003",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1003);

        [Fact(DisplayName = "CC-1004")]
        public Task CC1004Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1004",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1004);

        [Fact(DisplayName = "CC-1005")]
        public Task CC1005Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1005",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1005);

        [Fact(DisplayName = "CC-1006")]
        public Task CC1006Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1006",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1006);

        [Fact(DisplayName = "CC-1007")]
        public Task CC1007Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1007",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1007);

        [Fact(DisplayName = "CC-1008")]
        public Task CC1008Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1008",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1008);

        [Fact(DisplayName = "CC-1009")]
        public Task CC1009Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1009",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1009);

        [Fact(DisplayName = "CC-1010")]
        public Task CC1010Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1010",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1010);

        [Fact(DisplayName = "CC-1011")]
        public Task CC1011Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1011",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1011);

        [Fact(DisplayName = "CC-1012")]
        public Task CC1012Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1012",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1012);

        [Fact(DisplayName = "CC-1013")]
        public Task CC1013Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1013",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1013);

        [Fact(DisplayName = "CC-1014")]
        public Task CC1014Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1014",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1014);

        [Fact(DisplayName = "CC-1015")]
        public Task CC1015Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1015",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1015);

        [Fact(DisplayName = "CC-1016")]
        public Task CC1016Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1016",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1016);

        [Fact(DisplayName = "CC-1017")]
        public Task CC1017Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1017",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1017);

        [Fact(DisplayName = "CC-1018")]
        public Task CC1018Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1018",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1018);

        [Fact(DisplayName = "CC-1019")]
        public Task CC1019Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1019",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1019);

        [Fact(DisplayName = "CC-1020")]
        public Task CC1020Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1020",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1020);

        [Fact(DisplayName = "CC-1021")]
        public Task CC1021Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1021",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1021);

        [Fact(DisplayName = "CC-1022")]
        public Task CC1022Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1022",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1022);

        [Fact(DisplayName = "CC-1023")]
        public Task CC1023Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1023",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1023);

        [Fact(DisplayName = "CC-1024")]
        public Task CC1024Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1024",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1024);

        [Fact(DisplayName = "CC-1025")]
        public Task CC1025Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1025",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1025);

        [Fact(DisplayName = "CC-1026")]
        public Task CC1026Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1026",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1026);

        [Fact(DisplayName = "CC-1027")]
        public Task CC1027Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1027",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1027);

        [Fact(DisplayName = "CC-1028")]
        public Task CC1028Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1028",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1028);

        [Fact(DisplayName = "CC-1029")]
        public Task CC1029Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1029",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1029);

        [Fact(DisplayName = "CC-1030")]
        public Task CC1030Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1030",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1030);

        [Fact(DisplayName = "CC-1031")]
        public Task CC1031Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1031",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1031);

        [Fact(DisplayName = "CC-1032")]
        public Task CC1032Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1032",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1032);

        [Fact(DisplayName = "CC-1033")]
        public Task CC1033Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1033",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1033);

        [Fact(DisplayName = "CC-1034")]
        public Task CC1034Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1034",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1034);

        [Fact(DisplayName = "CC-1035")]
        public Task CC1035Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1035",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1035);

        [Fact(DisplayName = "CC-1036")]
        public Task CC1036Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1036",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1036);

        [Fact(DisplayName = "CC-1037")]
        public Task CC1037Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1037",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1037);

        [Fact(DisplayName = "CC-1038")]
        public Task CC1038Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1038",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1038);

        [Fact(DisplayName = "CC-1039")]
        public Task CC1039Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1039",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1039);
    }
}
