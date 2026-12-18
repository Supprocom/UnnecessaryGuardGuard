using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch18Tests
    {
        private const string Source0790 =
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
            namespace CanonicalCase_0790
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

                    if (value4 > 0 && value4 < Name5)   // <- MUST-NOT-FIRE here
                    {
                        value3 = value4;
                        return true;
                    }

                    return false;
                }
            // END_CITED
                    private const long Name5 = 1152921504606846976L;
                    private static bool Name2(string? value18, string value19, global::System.StringComparison value20) { return default!; }
                    private static bool Name1(global::System.ReadOnlySpan<char> value21) { return default!; }
                    private static void Name3(string value22, ref long value23) { }
                    private static void Name4(string value24, ref long value25) { }
                }
            }

            """";

        private const string Source0791 =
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
            namespace CanonicalCase_0791
            {
                public unsafe partial class Name9
                {
            // BEGIN_CITED
                private static unsafe bool Name8(out long value1)
                {
                    value1 = 0;
                    const uint value2 = 0x0000_0100u;
                    const uint value3 = 0x0000_0200u;
                    const int value4 = 9;

                    Name1 value5 = default;
                    if (!Name2(
                            IntPtr.Zero,
                            value4,
                            &value5,
                            (uint)sizeof(Name1),
                            out _))
                    {
                        return false;
                    }

                    long value6 = long.MaxValue;
                    if ((value5.Name3.Name4 & value2) != 0
                        && value5.Name5 > 0
                        && (ulong)value5.Name5 < (ulong)Name6)
                    {
                        value6 = Math.Min(value6, (long)value5.Name5);
                    }

                    if ((value5.Name3.Name4 & value3) != 0
                        && value5.Name7 > 0
                        && (ulong)value5.Name7 < (ulong)Name6)
                    {
                        value6 = Math.Min(value6, (long)value5.Name7);
                    }

                    if (value6 > 0 && value6 < Name6)   // <- MUST-NOT-FIRE here
                    {
                        value1 = value6;
                        return true;
                    }

                    return false;
                }
            // END_CITED
                    private const long Name6 = 1152921504606846976L;
                    private static bool Name2(nint value7, int value8, Name9.Name1* value9, uint value10, scoped out uint value11) { value11 = default!; return default!; }
                    private unsafe partial struct Name1
                    {
                        public Name9.Name10 Name3;
                        public nuint Name5;
                        public nuint Name7;
                    }
                    private unsafe partial struct Name10
                    {
                        public uint Name4;
                    }
                }
            }

            """";

        private const string Source0792 =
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
            namespace CanonicalCase_0792
            {
                public enum Name1
                {
                    Name15 = 0,
                    Name16 = 1,
                    Name17 = 2,
                    Name18 = 3,
                    Name19 = 4,
                    Name20 = 5,
                    Name21 = 6,
                    Name22 = 7,
                    Name23 = 8,
                    Name24 = 9,
                    Name25 = 10,
                    Name26 = 11,
                    Name27 = 12,
                    Name28 = 13,
                    Name29 = 14,
                    Name30 = 15,
                    Name31 = 16,
                    Name32 = 17,
                    Name33 = 18,
                    Name34 = 19,
                    Name35 = 20,
                    Name36 = 21,
                    Name37 = 22,
                    Name38 = 23,
                    Name39 = 24,
                    Name40 = 25,
                    Name41 = 26,
                    Name42 = 27,
                    Name43 = 28,
                    Name44 = 29,
                    Name45 = 30,
                    Name46 = 31,
                    Name47 = 32,
                    Name48 = 33,
                    Name49 = 34,
                    Name50 = 35,
                    Name51 = 36,
                }
                public unsafe partial class Name14
                {
            // BEGIN_CITED
                private void Name13(Name1 value1, long value2, nuint value3,
                    nuint value4 = 0, long value5 = 0, long? value6 = null)
                {
                    if (Name2.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name3 == long.MaxValue)
                    {
                        Name4 = true;
                        Name5();
                        return;
                    }
                    Name3++;
                    Name2[Name6] = new Name7(
                        Name3, System.Diagnostics.Stopwatch.GetTimestamp(), Name8,
                        value2 == 0 ? null : value2, value1, value3, value4,
                        Name9, Name10, value5)
                    { Name11 = value6 };
                    Name6++;
                    if (Name6 == Name2.Length)   // <- MUST-NOT-FIRE here
                    {
                        Name6 = 0;
                    }
                    if (Name12 == Name2.Length)
                    {
                        Name5();
                    }
                    else
                    {
                        Name12++;
                    }
                }
            // END_CITED
                    private readonly Name7[] Name2 = default!;
                    private int Name6;
                    private int Name12;
                    private long Name3;
                    private bool Name4;
                    private long Name9;
                    private long Name10;
                    public long Name8 { get; }
                    private void Name5() { }
                }
                public unsafe readonly partial record struct Name7
                {
                    internal Name7(long value7, long value8, long value9, long? value10, Name1 value11, nuint value12, nuint value13, long value14, long value15, long value16 = 0L) { }
                    public long? Name11 { get; init; }
                }
            }

            """";

        private const string Source0793 =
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
            namespace CanonicalCase_0793
            {
                internal static unsafe partial class Name4
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static bool Name3(ref int value1, out int value2)
                {
                    int value3 = Interlocked.Increment(ref value1);
                    value2 = value3 & Name1;
                    if (value3 > 0)   // <- MUST-NOT-FIRE here
                    {
                        return true;
                    }

                    Interlocked.Decrement(ref value1);
                    if (value3 == Name2)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }

                    return false;
                }
            // END_CITED
                    private const int Name2 = int.MinValue;
                    private const int Name1 = 2147483647;
                }
            }

            """";

        private const string Source0794 =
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
            namespace CanonicalCase_0794
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                internal static bool Name2()
                {
                    while (true)
                    {
                        int value1 = Volatile.Read(ref Name1);
                        if (value1 == 0)
                        {
                            return false;
                        }

                        if (Interlocked.CompareExchange(ref Name1, value1 - 1, value1) == value1)   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }
                    }
                }
            // END_CITED
                    private static int Name1;
                }
            }

            """";

        private const string Source0795 =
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
            namespace CanonicalCase_0795
            {
                internal unsafe partial class Name9<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [System.Diagnostics.CodeAnalysis.SuppressMessage("…1", "…2", Justification = "…3")]
                internal bool Name8()
                {
                    if (Volatile.Read(ref Name1) != 0) return true;   // <- MUST-NOT-FIRE here
                    if (Name2 != 0
                        || Interlocked.CompareExchange(ref Name3, Name4, Name5) != Name5) return false;
                    try
                    {
                        Name6("…4");
                        Volatile.Write(ref Name3, Name7);
                        GC.SuppressFinalize(this);
                        return true;
                    }
                    catch
                    {
                        bool value1 = Volatile.Read(ref Name1) != 0;
                        Volatile.Write(ref Name3, value1 ? Name7 : Name5);
                        if (value1) GC.SuppressFinalize(this);
                        throw;
                    }
                }
            // END_CITED
                    private protected const int Name4 = 4;
                    private protected const int Name7 = 5;
                    private protected const int Name5 = 6;
                    private int Name3;
                    private int Name1;
                    private int Name2 { get; }
                    private void Name6(string value2) { }
                }
            }

            """";

        private const string Source0796 =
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
            namespace CanonicalCase_0796
            {
                internal static unsafe partial class Name10
                {
                    internal static void Name11(Name38 value24) { }
                }
                internal static unsafe partial class Name13
                {
                    internal static void Name14(ref long value25, ref bool value26) { }
                }
                public enum Name20
                {
                    Name71 = 0,
                    Name72 = 1,
                    Name73 = 2,
                    Name74 = 3,
                    Name75 = 4,
                    Name76 = 5,
                    Name77 = 6,
                    Name78 = 7,
                    Name79 = 8,
                    Name80 = 9,
                    Name81 = 10,
                    Name82 = 11,
                    Name83 = 12,
                    Name84 = 13,
                    Name85 = 14,
                    Name86 = 15,
                    Name21 = 16,
                    Name87 = 17,
                    Name88 = 18,
                    Name89 = 19,
                    Name90 = 20,
                    Name91 = 21,
                    Name92 = 22,
                    Name93 = 23,
                    Name94 = 24,
                    Name56 = 25,
                    Name52 = 26,
                    Name95 = 27,
                    Name53 = 28,
                    Name96 = 29,
                    Name55 = 30,
                    Name97 = 31,
                    Name98 = 32,
                    Name99 = 33,
                    Name100 = 34,
                    Name101 = 35,
                    Name102 = 36,
                }
                public enum Name26
                {
                    Name103 = 0,
                    Name27 = 1,
                    Name28 = 2,
                    Name104 = 3,
                    Name50 = 4,
                    Name105 = 5,
                    Name29 = 6,
                    Name106 = 7,
                    Name54 = 8,
                }
                public unsafe partial class Name3
                {
                    private Name3.Name40? Name41 = default!;
                    internal void Name35(nuint value27, long value28, long value29) { }
                        internal void Name30(Name38 value9, nuint value10, bool value11,
                    Name26 value12, long value13)
                {
                    lock (Name39)
                    {
                        Name40 value14 = Name41!;
                        long value15 = checked((long)value10);
                        if (value14.Name42 == 0 || value15 > (value11 ? value14.Name43 : value14.Name44))
                            throw new InvalidOperationException("…1");
                        if (value11)
                        {
                            
                            
                            
                            Name10.Name11(value9);
                            value14.Name43 -= value15;
                        }
                        else
                        {
                            Name45(value15);
                            Name46 -= value15;
                            value14.Name44 -= value15;
                        }
                        value14.Name42--;
                        Name47();
                        if (value12 == Name26.Name29) Name48(ref value14.Name49);
                        else if (value12 == Name26.Name50) Name48(ref value14.Name51);
                        Name20 value16 = value12 switch
                        {
                            Name26.Name50 => Name20.Name52,
                            Name26.Name29 => Name20.Name53,
                            Name26.Name54 => Name20.Name55,
                            _ => Name20.Name56
                        };
                        Name57(value16, value13, value10,
                            value17: value9.Name58 == 0 ? 0 : 1, value18: value13);
                    }
                }
                    private readonly global::System.Threading.Lock Name39 = default!;
                    private readonly Name64[] Name59 = default!;
                    private int Name63;
                    private int Name68;
                    private long Name60;
                    private bool Name61;
                    private long Name66;
                    private long Name46;
                    public long Name65 { get; }
                    internal bool Name6 { get; }
                    private void Name47() { }
                        private void Name57(Name20 value20, long value21, nuint value22,
                    nuint value23 = 0, long value17 = 0, long? value18 = null)
                {
                    if (Name59.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name60 == long.MaxValue)
                    {
                        Name61 = true;
                        Name62();
                        return;
                    }
                    Name60++;
                    Name59[Name63] = new Name64(
                        Name60, System.Diagnostics.Stopwatch.GetTimestamp(), Name65,
                        value21 == 0 ? null : value21, value20, value22, value23,
                        Name66, Name46, value17)
                    { Name67 = value18 };
                    Name63++;
                    if (Name63 == Name59.Length)
                    {
                        Name63 = 0;
                    }
                    if (Name68 == Name59.Length)
                    {
                        Name62();
                    }
                    else
                    {
                        Name68++;
                    }
                }
                    private void Name62() { }
                    private void Name48(ref long value30) { }
                        private void Name45(long value19)
                {
                    if (value19 > Name46)
                    {
                        throw new InvalidOperationException("…1");
                    }
                }
                    private unsafe partial class Name40
                    {
                        internal long Name42;
                        internal long Name44;
                        internal long Name43;
                        internal long Name51;
                        internal long Name49;
                    }
                }
                internal unsafe readonly partial record struct Name38
                {
                    internal readonly nuint Name58;
                }
                public unsafe readonly partial record struct Name64
                {
                    internal Name64(long value31, long value32, long value33, long? value34, Name20 value35, nuint value36, nuint value37, long value38, long value39, long value40 = 0L) { }
                    public long? Name67 { get; init; }
                }
                internal unsafe partial class Name69<TParam1> where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name36(string value1)
                {
                    if (Name1) return;
                    if (Name2 != 0)
                    {
                        Name3? value2 = Name4.Name5;
                        long value3 = value2 is { Name6: true } ? Name7 : 0;
                        try
                        {
                            Name8.Name9(value1, 4, "…1");
                            Name10.Name11(Name4.Name12);
                        }
                        catch
                        {
                            Name13.Name14(ref Name15, ref Name16);
                            throw;
                        }

                        Name4.Name17();
                        Volatile.Write(ref Name18, 1);
                        Name8.Name9(value1, 5, "…2");
                        Name19(value2, Name20.Name21, value3);
                        return;
                    }

                    Name3 value4 = Name22;
                    if (Volatile.Read(ref Name23) == Name24 && Name25 is Name26.Name27 or Name26.Name28)   // <- MUST-NOT-FIRE here
                        Name25 = Name26.Name29;
                    try
                    {
                        Name8.Name9(value1, 4, "…3");
                        value4.Name30(Name31, Name32, Name33, Name25, Name34);
                    }
                    catch
                    {
                        Name13.Name14(ref Name15, ref Name16);
                        value4.Name35(Name32, Name34, Name7);
                        throw;
                    }

                    Name4.Name17();
                    Volatile.Write(ref Name18, 1);
                    Name8.Name9(value1, 5, "…4");
                }
            // END_CITED
                    private protected const int Name24 = 7;
                    private readonly long Name34;
                    private Name70 Name4;
                    private int Name23;
                    private int Name18;
                    private long Name15;
                    private bool Name16;
                    private long Name2;
                    private Name26 Name25;
                    private bool Name33;
                    private protected Name38 Name31 { get; }
                    private protected long Name7 { get; }
                    private protected bool Name1 { get; }
                    private nuint Name32 { get; }
                    private Name3 Name22 { get; }
                    private void Name19(Name3? value41, Name20 value42, long? value43 = default) { }
                }
                internal unsafe partial struct Name70
                {
                    internal Name3? Name5 { get; }
                    internal Name38 Name12 { get; }
                    internal void Name17() { }
                }
                internal static unsafe partial class Name8
                {
                    private static int Name37;
                        internal static void Name9(
                    string value5,
                    int value6,
                    string value7)
                {
                    int value8 = Volatile.Read(
                        ref Name37);
                    if (value8 != value6
                        || Interlocked.CompareExchange(
                            ref Name37,
                            0,
                            value8) != value8)
                    {
                        return;
                    }

                    throw new InvalidOperationException(
                        $"…1{value5}…2{value7}…3");
                }
                }
            }

            """";

        private const string Source0797 =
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
            namespace CanonicalCase_0797
            {
                public unsafe partial class Name5<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static nuint Name4(nuint value1)
                {
                    if ((value1 & (Name1 - 1)) == 0)   // <- MUST-NOT-FIRE here
                    {
                        return Name1;
                    }

                    if ((value1 & (Name2 - 1)) == 0)
                    {
                        return Name2;
                    }

                    return Name3;
                }
            // END_CITED
                    private const nuint Name3 = 64U;
                    private const nuint Name2 = 4096U;
                    private const nuint Name1 = 2097152U;
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0798 =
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
            namespace CanonicalCase_0798
            {
                public unsafe partial class Name5<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static nuint Name4(nuint value1)
                {
                    if ((value1 & (Name1 - 1)) == 0)
                    {
                        return Name1;
                    }

                    if ((value1 & (Name2 - 1)) == 0)   // <- MUST-NOT-FIRE here
                    {
                        return Name2;
                    }

                    return Name3;
                }
            // END_CITED
                    private const nuint Name3 = 64U;
                    private const nuint Name2 = 4096U;
                    private const nuint Name1 = 2097152U;
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0799 =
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
            namespace CanonicalCase_0799
            {
                public unsafe partial class Name1<TParam1> : global::System.IDisposable, Name20 where TParam1 : unmanaged
                {
                    private const int Name16 = 1;
                    private Name11 Name10;
                    private int Name15;
                    private nint Name17;
                    private int Name13;
                    private void Name3() { }
                    bool Name20.Name22(Name21? value4) { return default!; }
                    void Name20.Name23() { }
                    public void Dispose() { }
                    private unsafe partial class Name24
                    {
            // BEGIN_CITED
                    public void Name18()
                    {
                        Name1<TParam1>? value1 = Name2;
                        Name2 = null;
                        while (value1 is not null)
                        {
                            value1.Name3();
                            value1 = Name4?.Name5();
                        }

                        Name6.Name7(ref Name8, value2: null);

                        Name1<TParam1>? value3 = Name9;
                        Name9 = null;
                        if (value3 is not null   // <- MUST-NOT-FIRE here
                            && value3.Name10 == Name11.Name12
                            && Interlocked.CompareExchange(ref value3.Name13, 2, 0) == 0)
                        {
                            value3.Name10 = Name11.Name14;
                            value3.Name15 |= Name16;
                            value3.Name17 = 0;
                            value3.Name3();
                        }
                    }
            // END_CITED
                        internal Name1<TParam1>? Name2 = default!;
                        internal Name19<Name1<TParam1>>? Name4 = default!;
                        internal Name1<TParam1>? Name9 = default!;
                        internal Name1<TParam1>? Name8 = default!;
                    }
                }
                public enum Name11
                {
                    Name12 = 0,
                    Name25 = 1,
                    Name26 = 2,
                    Name27 = 3,
                    Name14 = 4,
                    Name28 = 5,
                    Name29 = 6,
                }
                internal unsafe partial class Name19<TParam2> where TParam2 : class
                {
                    internal TParam2? Name5() { return default!; }
                }
                internal unsafe partial interface Name20
                {
                    bool Name22(Name21? value5);
                    void Name23();
                }
                public unsafe partial class Name21
                {
                }
                internal static unsafe partial class Name6
                {
                    internal static void Name7<TParam3>(ref TParam3? value6, Name21? value2) where TParam3 : class, Name20 { }
                }
            }

            """";

        private const string Source0800 =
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
            namespace CanonicalCase_0800
            {
                internal static unsafe partial class Name1
                {
                    internal static nuint Name2(nuint value35) { return default!; }
                }
                internal static unsafe partial class Name14
                {
                    internal static bool Name15() { return default!; }
                }
                internal static unsafe partial class Name17
                {
                    internal static void* Name18(nuint value36, nuint value37, Name56? value38, scoped out nuint value39, scoped out long value40) { value39 = default!; value40 = default!; return default!; }
                }
                internal static unsafe partial class Name20
                {
                    internal static void Name21(void* value41, nuint value42) { }
                }
                internal static unsafe partial class Name23
                {
                    internal static long Name24(nuint value43, bool value24) { return default!; }
                    internal static void Name51(nuint value44, bool value31, long value45) { }
                }
                public unsafe partial class Name48 : Name59
                {
                    internal Name48(nuint value46, string value47, long value48, string value49, Name58 value50, global::System.Exception? value51 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name55<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private int Name53(
                    int value1,
                    nuint value2,
                    string value3,
                    bool value4,
                    int value5,
                    nuint value6,
                    bool value7 = false,
                    nuint value8 = 0)
                {
                    nuint value9;
                    nuint value10;
                    int value11;

                    if (value8 != 0)
                    {
                        nuint value12 = Name1.Name2(value2);
                        value9 = value8;
                        if (value8 >= value12)
                        {
                            value10 = value2;
                            value11 = value1;
                        }
                        else
                        {
                            value10 = value6;
                            value11 = value5;
                        }
                    }
                    else
                    {
                        value9 = Name1.Name2(value2);
                        value10 = value2;
                        value11 = value1;
                        if (OperatingSystem.IsLinux()   // <- MUST-NOT-FIRE here
                            && Name3
                            && Name4 is null
                            && !value7
                            && value10 >= 512 * 1024
                            && value10 < Name5)
                        {
                            value9 = Name5;
                            value10 = Name5;
                        }

                        if (Name4 is not null)
                        {
                            if (value4 && value2 != value6)
                            {
                                nuint value13 = Name1.Name2(value6);
                                if (!Name4.Name6(value9, value13, out nuint value14, out long value15, Name7))
                                {
                                    throw new Name8(Name4.Name9, Name4.Name10, value13, value15);
                                }

                                if (value14 != value9)
                                {
                                    value9 = value14;
                                    value10 = value6;
                                    value11 = value5;
                                }
                            }
                            else
                            {
                                Name4.Name11(value9, Name7);
                            }
                        }
                    }

                    void* value16 = null;
                    long value17 = 0;
                    bool value18 = false;
                    bool value19 = false;
                    try
                    {
                        long value20 = value10 == 0 ? 0 : checked(Name12 + 1);
                        long value21 = checked(Name13 + checked((long)value9));
                        if (value10 != 0)
                        {
                            if (Name14.Name15())
                            {
                                throw Name16(value10, value3);
                            }

                            value16 = Name17.Name18(value9, value9, Name4, out nuint value22, out value17);
                            if (value16 != null)
                            {
                                value9 = value22;
                                value21 = checked(Name13 + checked((long)value9));
                                value18 = true;
                            }
                            else
                            {
                                nuint value23 = Name19(value10);
                                value16 = NativeMemory.AlignedAlloc(value10, value23);
                                if (value16 != null && value23 == Name5)
                                {
                                    Name20.Name21(value16, value10);
                                }
                            }

                            if (value16 == null)
                            {
                                throw Name16(value10, value3);
                            }

                            Name12 = value20;
                            Name22 = Math.Max(Name22, value21);
                            if (!value18)
                            {
                                value17 = Name23.Name24(value9, value24: false);
                                value18 = true;
                            }
                        }

                        int value25 = Name25();
                        uint value26 = (Name26 & ~Name27) | Name28;
                        nint value27 = value16 == null ? Name29(value25) : (nint)value16;
                        sbyte value28 = !Name30
                            && !value7
                            && value9 != 0
                            && value11 > 0
                            && BitOperations.IsPow2((uint)value11)
                            ? (sbyte)BitOperations.Log2((uint)value11)
                            : (sbyte)-1;

                        Name4?.Name31(value9, Name7, value29: value20);
                        value19 = true;

                        Name32![value25] = new Name33
                        {
                            Name34 = value27,
                            Name35 = value9,
                            Name36 = value11,
                            Name37 = value26,
                            Name38 = value17,
                            Name39 = value20,
                            Name40 = value28,
                            Name41 = value7,
                            Name42 = false
                        };

                        if (value10 != 0 && value28 < 0 && !Name30)
                        {
                            Name30 = true;
                            Name43();
                        }

                        Name44(value27, value25);
                        Name45 = value25;

                        Name13 = value21;
                        if (value10 != 0)
                        {
                            Name46(ref Name47);
                        }

                        return value25;
                    }
                    catch (OutOfMemoryException value30)
                    {
                        throw new Name48(value10, Name49, 0, value3, Name50, value30);
                    }
                    finally
                    {
                        if (!value19)
                        {
                            if (value16 != null)
                            {
                                NativeMemory.AlignedFree(value16);
                                if (value18)
                                {
                                    Name23.Name51(value9, value31: false, value17);
                                }
                            }

                            Name4?.Name52(value9, Name7);
                        }
                    }
                }
            // END_CITED
                    public long Name7 { get; }
                    private const nuint Name5 = 2097152U;
                    private static nuint Name19(nuint value52) { return default!; }
                    private const string Name49 = "…";
                    internal const uint Name27 = 1U;
                    internal const uint Name28 = 1073741824U;
                    private Name56? Name4 = default!;
                    private bool Name3;
                    private Name58 Name50;
                    private long Name13;
                    private long Name22;
                    private long Name47;
                    private long Name12;
                    private uint Name26;
                    private Name55<TParam1>.Name33[]? Name32 = default!;
                    private int Name45;
                    private bool Name30;
                    private int Name25() { return default!; }
                    private void Name44(nint value53, int value54) { }
                    private void Name43() { }
                    private static nint Name29(int value55) { return default!; }
                    public void Dispose() { }
                    private Name48 Name16(nuint value56, string value57) { return default!; }
                    private void Name46(ref long value58) { }
                    internal unsafe partial struct Name33
                    {
                        internal nint Name34;
                        internal nuint Name35;
                        internal int Name36;
                        internal uint Name37;
                        internal long Name38;
                        internal long Name39;
                        internal sbyte Name40;
                        internal bool Name41;
                        internal bool Name42;
                    }
                }
                public unsafe partial class Name56
                {
                    public long Name9 { get; }
                    public long Name10 { get; }
                        internal void Name11(nuint value32, long value33 = 0)
                {
                    if (!Name54(value32, out long value34, value33))
                    {
                        throw new Name8(
                            Name9, Name10, value32, value34);
                    }
                }
                    internal bool Name54(nuint value59, scoped out long value60, long value61 = 0L) { value60 = default!; return default!; }
                    internal bool Name6(nuint value62, nuint value63, scoped out nuint value64, scoped out long value65, long value66 = 0L, nuint value67 = 0U) { value64 = default!; value65 = default!; return default!; }
                    internal void Name31(nuint value68, long value69 = 0L, Name57 value70 = (Name57)1, long value29 = 0L) { }
                    internal void Name52(nuint value71, long value72 = 0L) { }
                }
                public enum Name57
                {
                    Name60 = 0,
                    Name61 = 1,
                    Name62 = 2,
                    Name63 = 3,
                    Name64 = 4,
                    Name65 = 5,
                    Name66 = 6,
                    Name67 = 7,
                    Name68 = 8,
                    Name69 = 9,
                    Name70 = 10,
                    Name71 = 11,
                    Name72 = 12,
                    Name73 = 13,
                    Name74 = 14,
                    Name75 = 15,
                    Name76 = 16,
                    Name77 = 17,
                    Name78 = 18,
                    Name79 = 19,
                    Name80 = 20,
                    Name81 = 21,
                    Name82 = 22,
                    Name83 = 23,
                    Name84 = 24,
                    Name85 = 25,
                    Name86 = 26,
                    Name87 = 27,
                    Name88 = 28,
                    Name89 = 29,
                    Name90 = 30,
                    Name91 = 31,
                    Name92 = 32,
                    Name93 = 33,
                    Name94 = 34,
                    Name95 = 35,
                    Name96 = 36,
                }
                public enum Name58
                {
                    Name97 = 0,
                    Name98 = 1,
                    Name99 = 2,
                    Name100 = 3,
                    Name101 = 4,
                    Name102 = 5,
                    Name103 = 6,
                }
                public unsafe partial class Name59 : global::System.InvalidOperationException
                {
                    internal Name59(string value73, string value74, long value75, long value76, string value77, int value78, long value79, Name58 value80, global::System.Exception? value81 = default, int value82 = 0, int value83 = 0) { }
                }
                public unsafe partial class Name8 : global::System.InvalidOperationException
                {
                    internal Name8(long value84, long value85, nuint value86, long value87) { }
                }
            }

            """";

        private const string Source0801 =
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
            namespace CanonicalCase_0801
            {
                internal static unsafe partial class Name1
                {
                    internal static nuint Name2(nuint value35) { return default!; }
                }
                internal static unsafe partial class Name14
                {
                    internal static bool Name15() { return default!; }
                }
                internal static unsafe partial class Name17
                {
                    internal static void* Name18(nuint value36, nuint value37, Name56? value38, scoped out nuint value39, scoped out long value40) { value39 = default!; value40 = default!; return default!; }
                }
                internal static unsafe partial class Name20
                {
                    internal static void Name21(void* value41, nuint value42) { }
                }
                internal static unsafe partial class Name23
                {
                    internal static long Name24(nuint value43, bool value24) { return default!; }
                    internal static void Name51(nuint value44, bool value31, long value45) { }
                }
                public unsafe partial class Name48 : Name59
                {
                    internal Name48(nuint value46, string value47, long value48, string value49, Name58 value50, global::System.Exception? value51 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name55<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private int Name53(
                    int value1,
                    nuint value2,
                    string value3,
                    bool value4,
                    int value5,
                    nuint value6,
                    bool value7 = false,
                    nuint value8 = 0)
                {
                    nuint value9;
                    nuint value10;
                    int value11;

                    if (value8 != 0)
                    {
                        nuint value12 = Name1.Name2(value2);
                        value9 = value8;
                        if (value8 >= value12)
                        {
                            value10 = value2;
                            value11 = value1;
                        }
                        else
                        {
                            value10 = value6;
                            value11 = value5;
                        }
                    }
                    else
                    {
                        value9 = Name1.Name2(value2);
                        value10 = value2;
                        value11 = value1;
                        if (OperatingSystem.IsLinux()
                            && Name3
                            && Name4 is null
                            && !value7
                            && value10 >= 512 * 1024
                            && value10 < Name5)
                        {
                            value9 = Name5;
                            value10 = Name5;
                        }

                        if (Name4 is not null)
                        {
                            if (value4 && value2 != value6)
                            {
                                nuint value13 = Name1.Name2(value6);
                                if (!Name4.Name6(value9, value13, out nuint value14, out long value15, Name7))
                                {
                                    throw new Name8(Name4.Name9, Name4.Name10, value13, value15);
                                }

                                if (value14 != value9)
                                {
                                    value9 = value14;
                                    value10 = value6;
                                    value11 = value5;
                                }
                            }
                            else
                            {
                                Name4.Name11(value9, Name7);
                            }
                        }
                    }

                    void* value16 = null;
                    long value17 = 0;
                    bool value18 = false;
                    bool value19 = false;
                    try
                    {
                        long value20 = value10 == 0 ? 0 : checked(Name12 + 1);
                        long value21 = checked(Name13 + checked((long)value9));
                        if (value10 != 0)
                        {
                            if (Name14.Name15())
                            {
                                throw Name16(value10, value3);
                            }

                            value16 = Name17.Name18(value9, value9, Name4, out nuint value22, out value17);
                            if (value16 != null)
                            {
                                value9 = value22;
                                value21 = checked(Name13 + checked((long)value9));
                                value18 = true;
                            }
                            else
                            {
                                nuint value23 = Name19(value10);
                                value16 = NativeMemory.AlignedAlloc(value10, value23);
                                if (value16 != null && value23 == Name5)
                                {
                                    Name20.Name21(value16, value10);
                                }
                            }

                            if (value16 == null)
                            {
                                throw Name16(value10, value3);
                            }

                            Name12 = value20;
                            Name22 = Math.Max(Name22, value21);
                            if (!value18)
                            {
                                value17 = Name23.Name24(value9, value24: false);
                                value18 = true;
                            }
                        }

                        int value25 = Name25();
                        uint value26 = (Name26 & ~Name27) | Name28;
                        nint value27 = value16 == null ? Name29(value25) : (nint)value16;
                        sbyte value28 = !Name30
                            && !value7
                            && value9 != 0
                            && value11 > 0
                            && BitOperations.IsPow2((uint)value11)
                            ? (sbyte)BitOperations.Log2((uint)value11)
                            : (sbyte)-1;

                        Name4?.Name31(value9, Name7, value29: value20);
                        value19 = true;

                        Name32![value25] = new Name33
                        {
                            Name34 = value27,
                            Name35 = value9,
                            Name36 = value11,
                            Name37 = value26,
                            Name38 = value17,
                            Name39 = value20,
                            Name40 = value28,
                            Name41 = value7,
                            Name42 = false
                        };

                        if (value10 != 0 && value28 < 0 && !Name30)   // <- MUST-NOT-FIRE here
                        {
                            Name30 = true;
                            Name43();
                        }

                        Name44(value27, value25);
                        Name45 = value25;

                        Name13 = value21;
                        if (value10 != 0)
                        {
                            Name46(ref Name47);
                        }

                        return value25;
                    }
                    catch (OutOfMemoryException value30)
                    {
                        throw new Name48(value10, Name49, 0, value3, Name50, value30);
                    }
                    finally
                    {
                        if (!value19)
                        {
                            if (value16 != null)
                            {
                                NativeMemory.AlignedFree(value16);
                                if (value18)
                                {
                                    Name23.Name51(value9, value31: false, value17);
                                }
                            }

                            Name4?.Name52(value9, Name7);
                        }
                    }
                }
            // END_CITED
                    public long Name7 { get; }
                    private const nuint Name5 = 2097152U;
                    private static nuint Name19(nuint value52) { return default!; }
                    private const string Name49 = "…";
                    internal const uint Name27 = 1U;
                    internal const uint Name28 = 1073741824U;
                    private Name56? Name4 = default!;
                    private bool Name3;
                    private Name58 Name50;
                    private long Name13;
                    private long Name22;
                    private long Name47;
                    private long Name12;
                    private uint Name26;
                    private Name55<TParam1>.Name33[]? Name32 = default!;
                    private int Name45;
                    private bool Name30;
                    private int Name25() { return default!; }
                    private void Name44(nint value53, int value54) { }
                    private void Name43() { }
                    private static nint Name29(int value55) { return default!; }
                    public void Dispose() { }
                    private Name48 Name16(nuint value56, string value57) { return default!; }
                    private void Name46(ref long value58) { }
                    internal unsafe partial struct Name33
                    {
                        internal nint Name34;
                        internal nuint Name35;
                        internal int Name36;
                        internal uint Name37;
                        internal long Name38;
                        internal long Name39;
                        internal sbyte Name40;
                        internal bool Name41;
                        internal bool Name42;
                    }
                }
                public unsafe partial class Name56
                {
                    public long Name9 { get; }
                    public long Name10 { get; }
                        internal void Name11(nuint value32, long value33 = 0)
                {
                    if (!Name54(value32, out long value34, value33))
                    {
                        throw new Name8(
                            Name9, Name10, value32, value34);
                    }
                }
                    internal bool Name54(nuint value59, scoped out long value60, long value61 = 0L) { value60 = default!; return default!; }
                    internal bool Name6(nuint value62, nuint value63, scoped out nuint value64, scoped out long value65, long value66 = 0L, nuint value67 = 0U) { value64 = default!; value65 = default!; return default!; }
                    internal void Name31(nuint value68, long value69 = 0L, Name57 value70 = (Name57)1, long value29 = 0L) { }
                    internal void Name52(nuint value71, long value72 = 0L) { }
                }
                public enum Name57
                {
                    Name60 = 0,
                    Name61 = 1,
                    Name62 = 2,
                    Name63 = 3,
                    Name64 = 4,
                    Name65 = 5,
                    Name66 = 6,
                    Name67 = 7,
                    Name68 = 8,
                    Name69 = 9,
                    Name70 = 10,
                    Name71 = 11,
                    Name72 = 12,
                    Name73 = 13,
                    Name74 = 14,
                    Name75 = 15,
                    Name76 = 16,
                    Name77 = 17,
                    Name78 = 18,
                    Name79 = 19,
                    Name80 = 20,
                    Name81 = 21,
                    Name82 = 22,
                    Name83 = 23,
                    Name84 = 24,
                    Name85 = 25,
                    Name86 = 26,
                    Name87 = 27,
                    Name88 = 28,
                    Name89 = 29,
                    Name90 = 30,
                    Name91 = 31,
                    Name92 = 32,
                    Name93 = 33,
                    Name94 = 34,
                    Name95 = 35,
                    Name96 = 36,
                }
                public enum Name58
                {
                    Name97 = 0,
                    Name98 = 1,
                    Name99 = 2,
                    Name100 = 3,
                    Name101 = 4,
                    Name102 = 5,
                    Name103 = 6,
                }
                public unsafe partial class Name59 : global::System.InvalidOperationException
                {
                    internal Name59(string value73, string value74, long value75, long value76, string value77, int value78, long value79, Name58 value80, global::System.Exception? value81 = default, int value82 = 0, int value83 = 0) { }
                }
                public unsafe partial class Name8 : global::System.InvalidOperationException
                {
                    internal Name8(long value84, long value85, nuint value86, long value87) { }
                }
            }

            """";

        private const string Source0802 =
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
            namespace CanonicalCase_0802
            {
                public unsafe partial class Name18<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private int Name17(int value1)
                {
                    Name1[]? value2 = Name2;
                    if (value2 is null)   // <- MUST-NOT-FIRE here
                    {
                        return -1;
                    }

                    if (!Name3)
                    {
                        int value3 = Name4(value1);
                        if ((uint)value3 < 31u)
                        {
                            ref int value4 = ref Name5(value3);
                            int value5 = value4;
                            if (value5 != 0)
                            {
                                int value6 = value5 - 1;
                                ref Name1 value7 = ref value2[value6];
                                value4 = value7.Name6;
                                value7.Name6 = 0;
                                Name7 = value6;
                                return value6;
                            }
                        }

                        return -1;
                    }

                    int value8 = -1;
                    int value9 = int.MaxValue;
                    int value10 = Name8(value1);
                    Span<Name1> value11 = value2.AsSpan(0, Name9);
                    for (int value12 = 0; value12 < value11.Length; value12++)
                    {
                        ref Name1 value13 = ref value11[value12];
                        if (!value13.Name10
                            && value13.Name11 != 0
                            && (value13.Name12 & (Name13 | Name14)) == 0
                            && value13.Name15 >= value1
                            && (value13.Name16 || value13.Name15 <= value10)
                            && value13.Name15 < value9)
                        {
                            value8 = value12;
                            value9 = value13.Name15;
                            if (value9 == value1)
                            {
                                break;
                            }
                        }
                    }

                    if (value8 >= 0)
                    {
                        Name7 = value8;
                    }

                    return value8;
                }
            // END_CITED
                    internal const uint Name13 = 1U;
                    internal const uint Name14 = 2147483648U;
                    private Name18<TParam1>.Name1[]? Name2 = default!;
                    private int Name9;
                    private int Name7;
                    private bool Name3;
                    private static int Name4(int value14) { return default!; }
                    private ref int Name5(int value15) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<int>(); }
                    public void Dispose() { }
                    private static int Name8(int value16) { return default!; }
                    internal unsafe partial struct Name1
                    {
                        internal nuint Name11;
                        internal int Name15;
                        internal uint Name12;
                        internal int Name6;
                        internal bool Name16;
                        internal bool Name10;
                    }
                }
            }

            """";

        private const string Source0803 =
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
            namespace CanonicalCase_0803
            {
                public unsafe partial class Name10<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private int Name9(nint value1)
                {
                    Name1[]? value2 = Name2;
                    if (value2 is null || value1 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return -1;
                    }

                    int value3 = Name3;
                    if ((uint)value3 < (uint)Name4 && !value2[value3].Name5 && value2[value3].Name6 == value1)
                    {
                        return value3;
                    }

                    int[]? value4 = Name7;
                    if (value4 is not null)
                    {
                        int value5 = value4.Length - 1;
                        int value6 = Name8(value1, value5);
                        while (true)
                        {
                            int value7 = value4[value6];
                            if (value7 == 0)
                            {
                                return -1;
                            }

                            int value8 = value7 - 1;
                            if ((uint)value8 < (uint)Name4 && !value2[value8].Name5 && value2[value8].Name6 == value1)
                            {
                                Name3 = value8;
                                return value8;
                            }

                            value6 = (value6 + 1) & value5;
                        }
                    }

                    return -1;
                }
            // END_CITED
                    private Name10<TParam1>.Name1[]? Name2 = default!;
                    private int[]? Name7 = default!;
                    private int Name4;
                    private int Name3;
                    private static int Name8(nint value9, int value10) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name1
                    {
                        internal nint Name6;
                        internal bool Name5;
                    }
                }
            }

            """";

        private const string Source0804 =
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
            namespace CanonicalCase_0804
            {
                public unsafe partial class Name10<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private int Name9(nint value1)
                {
                    Name1[]? value2 = Name2;
                    if (value2 is null || value1 == 0)
                    {
                        return -1;
                    }

                    int value3 = Name3;
                    if ((uint)value3 < (uint)Name4 && !value2[value3].Name5 && value2[value3].Name6 == value1)
                    {
                        return value3;
                    }

                    int[]? value4 = Name7;
                    if (value4 is not null)
                    {
                        int value5 = value4.Length - 1;
                        int value6 = Name8(value1, value5);
                        while (true)
                        {
                            int value7 = value4[value6];
                            if (value7 == 0)   // <- MUST-NOT-FIRE here
                            {
                                return -1;
                            }

                            int value8 = value7 - 1;
                            if ((uint)value8 < (uint)Name4 && !value2[value8].Name5 && value2[value8].Name6 == value1)
                            {
                                Name3 = value8;
                                return value8;
                            }

                            value6 = (value6 + 1) & value5;
                        }
                    }

                    return -1;
                }
            // END_CITED
                    private Name10<TParam1>.Name1[]? Name2 = default!;
                    private int[]? Name7 = default!;
                    private int Name4;
                    private int Name3;
                    private static int Name8(nint value9, int value10) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name1
                    {
                        internal nint Name6;
                        internal bool Name5;
                    }
                }
            }

            """";

        private const string Source0805 =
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
            namespace CanonicalCase_0805
            {
                public unsafe partial class Name14<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private bool Name13()
                {
                    for (nint value1 = Name1; value1 != 0; value1 = ((Name2*)value1)->Name3)
                    {
                        if (!Name4((Name2*)value1))
                        {
                            return true;
                        }
                    }

                    if (Name5 is not null)
                    {
                        foreach (ref readonly Name6 value2 in Name5.AsSpan(0, Name7))
                        {
                            if (!value2.Name8 && value2.Name9 != 0 && (value2.Name10 & (Name11 | Name12)) != 0)   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
                        }
                    }

                    return false;
                }
            // END_CITED
                    internal const uint Name11 = 1U;
                    internal const uint Name12 = 2147483648U;
                    private nint Name1;
                    private Name14<TParam1>.Name6[]? Name5 = default!;
                    private int Name7;
                    private static bool Name4(Name2* value3) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name6
                    {
                        internal nint Name9;
                        internal uint Name10;
                        internal bool Name8;
                    }
                }
                internal unsafe partial struct Name2
                {
                    internal nint Name3;
                }
            }

            """";

        private const string Source0806 =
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
            namespace CanonicalCase_0806
            {
                internal unsafe partial class Name1
                {
                    internal int Name13;
                    internal TParam2? Name7<TParam2>(int value4) where TParam2 : class { return default!; }
                }
                internal unsafe partial class Name14<TParam3> where TParam3 : class
                {
                    internal bool Name17(long value5) { return default!; }
                    internal void Name18(TParam3 value6, long value7) { }
                    public Name14() { }
                }
                public unsafe partial class Name15<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private bool Name19(Name1 value1)
                {
                    if (Name2 is not null)
                    {
                        return Name3(value1);
                    }

                    if (Name4 > Name5)
                    {
                        return false;
                    }

                    Name6 value2 = value1.Name7<Name6>(Name8.Name9) ?? Name10(value1);
                    if (value2.Name11 is null)   // <- MUST-NOT-FIRE here
                    {
                        Name12 = value1.Name13;
                        value2.Name11 = this;
                        return true;
                    }

                    Name14<Name15<TParam1>> value3 = value2.Name16 ??= new();
                    if (!value3.Name17(Name4))
                    {
                        return false;
                    }

                    Name12 = value1.Name13;
                    value3.Name18(this, Name4);
                    return true;
                }
            // END_CITED
                    private const long Name5 = 1048576L;
                    private Name20? Name2 = default!;
                    private long Name4;
                    private int Name12;
                    public void Dispose() { }
                    private bool Name3(Name1 value8) { return default!; }
                    private static Name15<TParam1>.Name6 Name10(Name1 value9) { return default!; }
                    private unsafe partial class Name6
                    {
                        internal Name15<TParam1>? Name11 = default!;
                        internal Name14<Name15<TParam1>>? Name16 = default!;
                    }
                    private static unsafe partial class Name8
                    {
                        internal static readonly int Name9;
                    }
                }
                public unsafe partial class Name20
                {
                }
            }

            """";

        private const string Source0807 =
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
            namespace CanonicalCase_0807
            {
                public enum Name1
                {
                    Name10 = 0,
                    Name6 = 1,
                    Name9 = 2,
                }
                public unsafe partial class Name12<TParam1> : Name14, global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private Name1 Name11(int value1)
                {
                    if (value1 > Name2.Name3)   // <- MUST-NOT-FIRE here
                    {
                        Name4(ref Name5);
                        return Name1.Name6;
                    }
                    if (Name7 < 0)
                    {
                        Name4(ref Name8);
                        return Name1.Name9;
                    }
                    return Name1.Name10;
                }
            // END_CITED
                    public Name12(Name13 value2, Name15? value3) : base(default!, default!, default!) { }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name13
                {
                    internal int Name3 { get; }
                }
                public abstract unsafe partial class Name14
                {
                    private protected readonly Name13 Name2;
                    private protected int Name7;
                    private protected long Name5;
                    private protected long Name8;
                    private protected Name14(Name13 value4, Name15? value5, int value6) { }
                    private protected void Name4(ref long value7) { }
                }
                public unsafe partial class Name15
                {
                }
            }

            """";

        private const string Source0808 =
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
            namespace CanonicalCase_0808
            {
                public enum Name1
                {
                    Name10 = 0,
                    Name6 = 1,
                    Name9 = 2,
                }
                public unsafe partial class Name12<TParam1> : Name14, global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private Name1 Name11(int value1)
                {
                    if (value1 > Name2.Name3)
                    {
                        Name4(ref Name5);
                        return Name1.Name6;
                    }
                    if (Name7 < 0)   // <- MUST-NOT-FIRE here
                    {
                        Name4(ref Name8);
                        return Name1.Name9;
                    }
                    return Name1.Name10;
                }
            // END_CITED
                    public Name12(Name13 value2, Name15? value3) : base(default!, default!, default!) { }
                    public void Dispose() { }
                }
                public unsafe readonly partial record struct Name13
                {
                    internal int Name3 { get; }
                }
                public abstract unsafe partial class Name14
                {
                    private protected readonly Name13 Name2;
                    private protected int Name7;
                    private protected long Name5;
                    private protected long Name8;
                    private protected Name14(Name13 value4, Name15? value5, int value6) { }
                    private protected void Name4(ref long value7) { }
                }
                public unsafe partial class Name15
                {
                }
            }

            """";

        private const string Source0809 =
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
            namespace CanonicalCase_0809
            {
                internal unsafe partial class Name17
                {
            // BEGIN_CITED
                private Name1* Name16(
                    nuint value1,
                    string value2,
                    nuint value3 = 0)
                {
                    
                    
                    int value4 = checked(Name2 + 1);
                    Name1* value5 = Name3(
                        value1,
                        value2,
                        value4,
                        value3);
                    value1 = value5->Name4;
                    if (Name5 == null)
                    {
                        Name6 = value5;
                    }
                    else
                    {
                        Name5->Name7 = value5;
                    }

                    Name5 = value5;
                    Name8 = (byte*)value5 + Name9;
                    Name10 = Name8 + value1;
                    Name11 = checked(
                        Name11 + checked((long)value5->Name12));
                    Name2 = value4;

                    
                    
                    
                    if ((value5 != Name6 || (long)value1 > Name13)   // <- MUST-NOT-FIRE here
                        && ReferenceEquals(Name14.Name15, this))
                    {
                        Name14.Name15 = null;
                    }

                    return value5;
                }
            // END_CITED
                    private static readonly nuint Name9;
                    internal const long Name13 = 1048576L;
                    private readonly Name18 Name14 = default!;
                    private Name17.Name1* Name6;
                    private Name17.Name1* Name5;
                    private byte* Name8;
                    private byte* Name10;
                    private long Name11;
                    private int Name2;
                    private Name17.Name1* Name3(nuint value6, string value7, int value8, nuint value9 = 0U) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal Name17.Name1* Name7;
                        internal nuint Name4;
                        internal nuint Name12;
                    }
                }
                internal unsafe partial class Name18
                {
                    internal Name17? Name15 = default!;
                }
            }

            """";

        private const string Source0810 =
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
            namespace CanonicalCase_0810
            {
                internal unsafe partial class Name7
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name6(Name1* value1)
                {
                    if (value1 == null)   // <- MUST-FIRE here
                    {
                        return 0;
                    }

                    if (value1 == Name2 && Name3 == 0)
                    {
                        return 0;
                    }

                    if (value1->Name4 != 0)
                    {
                        return value1->Name4 - 1;
                    }

                    return Name5(value1);
                }
            // END_CITED
                    private Name7.Name1* Name2;
                    private int Name3;
                    private uint Name5(Name7.Name1* value2) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal uint Name4;
                    }
                }
            }

            """";

        private const string Source0811 =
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
            namespace CanonicalCase_0811
            {
                internal unsafe partial class Name7
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name6(Name1* value1)
                {
                    if (value1 == null)
                    {
                        return 0;
                    }

                    if (value1 == Name2 && Name3 == 0)   // <- MUST-FIRE here
                    {
                        return 0;
                    }

                    if (value1->Name4 != 0)
                    {
                        return value1->Name4 - 1;
                    }

                    return Name5(value1);
                }
            // END_CITED
                    private Name7.Name1* Name2;
                    private int Name3;
                    private uint Name5(Name7.Name1* value2) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal uint Name4;
                    }
                }
            }

            """";

        private const string Source0812 =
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
            namespace CanonicalCase_0812
            {
                internal unsafe partial class Name8
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.NoInlining)]
                private uint Name7(Name1* value1)
                {
                    if (Name2 == 0 && Name3 != null && Name3 != value1)   // <- MUST-NOT-FIRE here
                    {
                        Name4(2);
                        Name5[0] = (nint)Name3;
                        Name3->Name6 = 1;
                        Name2 = 1;
                    }

                    int value2 = Name2;
                    Name4(value2 + 1);
                    Name5[value2] = (nint)value1;
                    value1->Name6 = (uint)(value2 + 1);
                    Name2 = value2 + 1;
                    return (uint)value2;
                }
            // END_CITED
                    private Name8.Name1* Name3;
                    private nint* Name5;
                    private int Name2;
                    private void Name4(int value3) { }
                    private unsafe partial struct Name1
                    {
                        internal uint Name6;
                    }
                }
            }

            """";

        private const string Source0813 =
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
            namespace CanonicalCase_0813
            {
                public unsafe partial class Name25 : global::System.IDisposable
                {
            // BEGIN_CITED
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Name24(out ReadOnlySpan<byte> value1)
                {
                    Name1();
                    if (Name2)
                    {
                        throw new InvalidOperationException("…1");
                    }

                    Name3* value2 = Name4;
                    uint value3 = Name5(value2);
                    if (value3 != Name6)   // <- MUST-NOT-FIRE here
                    {
                        Name7 = false;
                        Name6 = value3;
                    }

                    ulong value4 = Volatile.Read(ref value2->Name8);
                    ulong value5 = Volatile.Read(ref value2->Name9);
                    Name10(value4, value5);

                    if (Name7)
                    {
                        if (Name11 < value5 || Name11 > value4 || (Name11 & 7UL) != 0)
                        {
                            Name12("…2");
                        }

                        value5 = Name11;
                        Volatile.Write(ref value2->Name9, value5);
                        Name7 = false;
                    }

                    if ((++Name13 & 255u) == 0)
                    {
                        Volatile.Write(ref value2->Name14, Environment.TickCount64);
                    }

                    if (value5 == value4)
                    {
                        value1 = default;
                        return false;
                    }

                    ulong value6 = value4 - value5;
                    if (value6 < 8UL)
                    {
                        Name12("…3");
                    }

                    ulong value7 = value5 & Name15;
                    Name16 value8 = *(Name16*)(Name17 + value7);
                    if (value8.Name18 != Name19(value8.Name20))
                    {
                        Name12("…4");
                    }

                    if (value8.Name20 == Name21)
                    {
                        ulong value9 = Name22 - value7;
                        if (value6 < value9)
                        {
                            Name12("…5");
                        }

                        value5 += value9;
                        Volatile.Write(ref value2->Name9, value5);
                        value6 = value4 - value5;
                        if (value6 == 0)
                        {
                            value1 = default;
                            return false;
                        }

                        if (value6 < 8UL)
                        {
                            Name12("…6");
                        }

                        value7 = 0;
                        value8 = *(Name16*)Name17;
                        if (value8.Name18 != Name19(value8.Name20))
                        {
                            Name12("…7");
                        }
                    }

                    if (value8.Name20 < 0 || value8.Name20 > Name23)
                    {
                        Name12($"…8{value8.Name20}…9");
                    }

                    ulong value10 = ((ulong)(uint)value8.Name20 + 7UL) & ~7UL;
                    ulong value11 = 8UL + value10;
                    if (value7 + value11 > Name22 || value11 > value6)
                    {
                        Name12("…10");
                    }

                    Name11 = value5 + value11;
                    Name7 = true;
                    value1 = new ReadOnlySpan<byte>(Name17 + value7 + 8, value8.Name20);
                    return true;
                }
            // END_CITED
                    private const int Name21 = -1;
                    private readonly ulong Name22;
                    private readonly ulong Name15;
                    private readonly int Name23;
                    private readonly bool Name2;
                    private Name25.Name3* Name4;
                    private byte* Name17;
                    private uint Name6;
                    private ulong Name11;
                    private bool Name7;
                    private uint Name13;
                    public void Dispose() { }
                    private static uint Name19(int value13) { return default!; }
                    private uint Name5(Name25.Name3* value14) { return default!; }
                    private void Name10(ulong value15, ulong value16) { }
                    private void Name1() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name12(string value12) =>
                    throw new InvalidDataException(value12);
                    private unsafe partial struct Name16
                    {
                        public int Name20;
                        public uint Name18;
                    }
                    private unsafe partial struct Name3
                    {
                        public ulong Name8;
                        public ulong Name9;
                        public long Name14;
                    }
                }
            }

            """";

        private const string Source0814 =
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
            namespace CanonicalCase_0814
            {
                public unsafe partial class Name15 : global::System.IDisposable
                {
            // BEGIN_CITED
                    public bool Name14(TimeSpan value1)
                {
                    Name1();
                    ArgumentOutOfRangeException.ThrowIfLessThan(value1, TimeSpan.Zero);
                    Name2* value2 = Name3;
                    Name4(value2);

                    int value3 = Name5
                        ? Volatile.Read(ref value2->Name6)
                        : Volatile.Read(ref value2->Name7);
                    if (value3 != Name8)
                    {
                        return false;
                    }

                    int value4 = Name5
                        ? Volatile.Read(ref value2->Name9)
                        : Volatile.Read(ref value2->Name10);
                    if (!Name11(value4))
                    {
                        return true;
                    }

                    if (value1 > TimeSpan.Zero)
                    {
                        long value5 = Name5
                            ? Volatile.Read(ref value2->Name12)
                            : Volatile.Read(ref value2->Name13);
                        long value6 = Environment.TickCount64 - value5;
                        if (value6 > (long)Math.Ceiling(value1.TotalMilliseconds))   // <- MUST-NOT-FIRE here
                        {
                            return true;
                        }
                    }

                    return false;
                }
            // END_CITED
                    private const int Name8 = 1;
                    private readonly bool Name5;
                    private Name15.Name2* Name3;
                    public void Dispose() { }
                    private uint Name4(Name15.Name2* value7) { return default!; }
                    private void Name1() { }
                    private static bool Name11(int value8) { return default!; }
                    private unsafe partial struct Name2
                    {
                        public long Name13;
                        public int Name10;
                        public int Name7;
                        public long Name12;
                        public int Name9;
                        public int Name6;
                    }
                }
            }

            """";

        private const string Source0815 =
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
            namespace CanonicalCase_0815
            {
                public unsafe partial class Name22 : global::System.IDisposable
                {
            // BEGIN_CITED
                    public void Name21(TimeSpan value1 = default)
                {
                    Name1();
                    ArgumentOutOfRangeException.ThrowIfLessThan(value1, TimeSpan.Zero);
                    Name2* value2 = Name3;
                    Name4(value2);

                    int value3 = Name5
                        ? Volatile.Read(ref value2->Name6)
                        : Volatile.Read(ref value2->Name7);
                    if (value3 == Name8 && !Name9(value1))
                    {
                        throw new InvalidOperationException("…1");
                    }

                    Name10 = false;
                    Name11 = 0;

                    Volatile.Write(ref value2->Name12, 0UL);
                    Volatile.Write(ref value2->Name13, 0UL);
                    uint value4 = unchecked(Volatile.Read(ref value2->Name14) + 1u);
                    if (value4 == 0)   // <- MUST-NOT-FIRE here
                    {
                        value4 = 1u;
                    }

                    Volatile.Write(ref value2->Name14, value4);
                    Name15 = value4;

                    long value5 = Environment.TickCount64;
                    if (Name5)
                    {
                        Volatile.Write(ref value2->Name16, 0);
                        Volatile.Write(ref value2->Name17, 0);
                        Volatile.Write(ref value2->Name6, Name18);
                        Volatile.Write(ref value2->Name19, value5);
                    }
                    else
                    {
                        Volatile.Write(ref value2->Name20, 0);
                        Volatile.Write(ref value2->Name19, 0);
                        Volatile.Write(ref value2->Name7, Name18);
                        Volatile.Write(ref value2->Name17, value5);
                    }
                }
            // END_CITED
                    private const int Name18 = 0;
                    private const int Name8 = 1;
                    private readonly bool Name5;
                    private Name22.Name2* Name3;
                    private uint Name15;
                    private ulong Name11;
                    private bool Name10;
                    public bool Name9(global::System.TimeSpan value6) { return default!; }
                    public void Dispose() { }
                    private uint Name4(Name22.Name2* value7) { return default!; }
                    private void Name1() { }
                    private unsafe partial struct Name2
                    {
                        public uint Name14;
                        public ulong Name12;
                        public long Name19;
                        public int Name20;
                        public int Name7;
                        public ulong Name13;
                        public long Name17;
                        public int Name16;
                        public int Name6;
                    }
                }
            }

            """";

        private const string Source0816 =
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
            namespace CanonicalCase_0816
            {
                public unsafe partial class Name6 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static bool Name5(int value1)
                {
                    if (value1 <= 0)
                    {
                        return false;
                    }

                    if (OperatingSystem.IsLinux())
                    {
                        if (Name1(value1, 0) == 0)   // <- MUST-NOT-FIRE here
                        {
                            
                            string value2 = $"…1{value1.ToString(CultureInfo.InvariantCulture)}…2";
                            try
                            {
                                if (File.Exists(value2))
                                {
                                    string value3 = File.ReadAllText(value2);
                                    int value4 = value3.LastIndexOf(')');
                                    if (value4 > 0 && value4 + 2 < value3.Length && value3[value4 + 2] == 'Z')
                                    {
                                        return false;
                                    }
                                }
                            }
                            catch (IOException)
                            {
                            }

                            return true;
                        }

                        int value5 = Marshal.GetLastPInvokeError();
                        
                        return value5 == 1;
                    }

                    if (OperatingSystem.IsWindows())
                    {
                        const uint value6 = 0x0010_0000u;
                        IntPtr value8 = Name2(value6, value7: false, (uint)value1);
                        if (value8 == IntPtr.Zero)
                        {
                            return Marshal.GetLastPInvokeError() == 5; 
                        }

                        try
                        {
                            return Name3(value8, 0) == 0x0000_0102u; 
                        }
                        finally
                        {
                            _ = Name4(value8);
                        }
                    }

                    try
                    {
                        using Process value9 = Process.GetProcessById(value1);
                        return !value9.HasExited;
                    }
                    catch (ArgumentException)
                    {
                        return false;
                    }
                    catch (InvalidOperationException)
                    {
                        return false;
                    }
                }
            // END_CITED
                    public void Dispose() { }
                    private static int Name1(int value10, int value11) { return default!; }
                    private static nint Name2(uint value12, bool value7, uint value13) { return default!; }
                    private static uint Name3(nint value14, uint value15) { return default!; }
                    private static bool Name4(nint value16) { return default!; }
                }
            }

            """";

        private const string Source0817 =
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
            namespace CanonicalCase_0817
            {
                public unsafe readonly partial struct Name1 : global::System.IEquatable<Name1>
                {
                    internal Name1(uint value12, int value13) { }
                    public bool Equals(Name1 value14) { return default!; }
                }
                public unsafe partial class Name15 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal bool Name14(scoped ReadOnlySpan<byte> value1, uint value2, ulong value3, out Name1 value4)
                {
                    int value5 = Name2;
                    if (value5 != 0)
                    {
                        uint value6 = (uint)value5 - 1;
                        uint value7 = value2 & value6;
                        Name3* value8 = Name4;
                        Name5* value9 = Name6;
                        while (true)
                        {
                            Name3 value10 = value8[value7];
                            if (value10.Name7 == 0)
                            {
                                break;
                            }

                            if (value10.Name7 == value2)
                            {
                                Name5* value11 = value9 + value10.Name8;
                                if (value11->Name9 == value1.Length && value11->Name10 == value3 && Name11(value11->Name12, value1))   // <- MUST-NOT-FIRE here
                                {
                                    value4 = new Name1(Name13, value10.Name8);
                                    return true;
                                }
                            }

                            value7 = (value7 + 1) & value6;
                        }
                    }

                    value4 = default;
                    return false;
                }
            // END_CITED
                    private uint Name13;
                    private Name15.Name3* Name4;
                    private int Name2;
                    private Name15.Name5* Name6;
                    public void Dispose() { }
                    private static bool Name11(byte* value15, scoped global::System.ReadOnlySpan<byte> value16) { return default!; }
                    private unsafe partial struct Name3
                    {
                        internal uint Name7;
                        internal int Name8;
                    }
                    private unsafe partial struct Name5
                    {
                        internal byte* Name12;
                        internal int Name9;
                        internal ulong Name10;
                    }
                }
            }

            """";

        private const string Source0818 =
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
            namespace CanonicalCase_0818
            {
                public unsafe partial class Name9 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private byte* Name8(scoped ReadOnlySpan<byte> value1)
                {
                    int value2 = value1.Length;
                    if (value2 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return null;
                    }

                    nuint value3 = (nuint)value2;
                    Name1* value4 = Name2;
                    if (value4 != null && value3 <= value4->Name3 - value4->Name4)
                    {
                        byte* value5 = (byte*)value4 + Name5 + value4->Name4;
                        value4->Name4 += value3;
                        Name6 += value2;
                        value1.CopyTo(new Span<byte>(value5, value2));
                        return value5;
                    }

                    return Name7(value1);
                }
            // END_CITED
                    private const int Name5 = 64;
                    private Name9.Name1* Name2;
                    private long Name6;
                    public void Dispose() { }
                    private byte* Name7(scoped global::System.ReadOnlySpan<byte> value6) { return default!; }
                    private unsafe partial struct Name1
                    {
                        internal nuint Name3;
                        internal nuint Name4;
                    }
                }
            }

            """";

        private const string Source0819 =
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
            namespace CanonicalCase_0819
            {
                public unsafe partial class Name3 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static uint Name2(scoped ReadOnlySpan<byte> value1, out ulong value2)
                {
                    int value3 = value1.Length;
                    if (value3 == 0)   // <- MUST-NOT-FIRE here
                    {
                        value2 = 0;
                        return 0x811C_9DC5u;
                    }

                    ref byte value4 = ref MemoryMarshal.GetReference(value1);
                    ulong value5;
                    if (value3 >= 8)
                    {
                        ulong value6 = Unsafe.ReadUnaligned<ulong>(ref value4);
                        value2 = value6;
                        if (value3 <= 16)
                        {
                            ulong value7 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value4, value3 - 8));
                            value5 = (value6 * 0xBF58_476D_1CE4_E5B9UL) ^ (value7 * 0x94D0_49BB_1331_11EBUL) ^ (uint)value3;
                        }
                        else
                        {
                            return Name1(ref value4, value3, value6);
                        }
                    }
                    else if (value3 >= 4)
                    {
                        uint value8 = Unsafe.ReadUnaligned<uint>(ref value4);
                        uint value9 = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref value4, value3 - 4));
                        ulong value10 = ((ulong)value9 << 32) | value8;
                        value2 = value10;
                        value5 = value10 ^ ((ulong)(uint)value3 * 0x9E37_79B9_7F4A_7C15UL);
                    }
                    else
                    {
                        uint value11 = value4;
                        uint value12 = Unsafe.Add(ref value4, value3 >> 1);
                        uint value13 = Unsafe.Add(ref value4, value3 - 1);
                        ulong value14 = value11 | (value12 << 8) | (value13 << 16);
                        value2 = value14;
                        value5 = value14 | ((ulong)(uint)value3 << 24);
                    }

                    value5 ^= value5 >> 30;
                    value5 *= 0xBF58_476D_1CE4_E5B9UL;
                    uint value15 = (uint)(value5 >> 32) ^ (uint)value5;
                    return value15 == 0 ? 1u : value15;
                }
            // END_CITED
                    public void Dispose() { }
                    private static uint Name1(ref byte value16, int value17, ulong value18) { return default!; }
                }
            }

            """";

        private const string Source0820 =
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
            namespace CanonicalCase_0820
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal static ulong Name1(scoped ReadOnlySpan<byte> value1)
                {
                    int value2 = value1.Length;
                    if (value2 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return 0;
                    }

                    ref byte value3 = ref MemoryMarshal.GetReference(value1);
                    if (value2 >= 8)
                    {
                        return Unsafe.ReadUnaligned<ulong>(ref value3);
                    }

                    if (value2 >= 4)
                    {
                        uint value4 = Unsafe.ReadUnaligned<uint>(ref value3);
                        uint value5 = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref value3, value2 - 4));
                        return ((ulong)value5 << 32) | value4;
                    }

                    uint value6 = value3;
                    uint value7 = Unsafe.Add(ref value3, value2 >> 1);
                    uint value8 = Unsafe.Add(ref value3, value2 - 1);
                    return value6 | (value7 << 8) | (value8 << 16);
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0821 =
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
            namespace CanonicalCase_0821
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static bool Name1(byte* value1, scoped ReadOnlySpan<byte> value2)
                {
                    int value3 = value2.Length;
                    if (value3 <= 8)   // <- MUST-NOT-FIRE here
                    {
                        return true;
                    }

                    ref byte value4 = ref MemoryMarshal.GetReference(value2);
                    if (value3 <= 16)
                    {
                        return Unsafe.ReadUnaligned<ulong>(value1 + value3 - 8)
                            == Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref value4, value3 - 8));
                    }

                    return new ReadOnlySpan<byte>(value1 + 8, value3 - 8).SequenceEqual(value2.Slice(8));
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0822 =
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
            namespace CanonicalCase_0822
            {
                public unsafe partial class Name4 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value5) { }
                    private unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private unsafe partial class Name6
                        {
            // BEGIN_CITED
                        internal IEnumerable<ControlFlowBranch> Name3(
                            BasicBlock value1,
                            bool value2)
                        {
                            if (!Name1.TryGetValue(   // <- MUST-NOT-FIRE here
                                value1.Ordinal,
                                out ControlFlowBranch[]? value3))
                            {
                                return [];
                            }

                            return value2
                                ? value3
                                : value3.Where(
                                    value4 => value4.Source is null
                                        || !Name2.Contains(value4.Source.Ordinal));
                        }
            // END_CITED
                            private readonly global::System.Collections.Generic.Dictionary<int, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[]> Name1 = default!;
                            private readonly global::System.Collections.Generic.HashSet<int> Name2 = default!;
                        }
                    }
                }
            }

            """";

        private const string Source0823 =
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
            namespace CanonicalCase_0823
            {
                public unsafe partial class Name60 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value57) { }
                    private unsafe partial class Name61 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name59(IReadOnlyList<Name1> value1)
                    {
                        HashSet<ISymbol> Name2<TParam1>(Func<Name1, Dictionary<ISymbol, TParam1>> value2)
                        {
                            HashSet<ISymbol> value3 = new(SymbolEqualityComparer.Default);
                            foreach (Name1 value4 in value1)
                            {
                                value3.UnionWith(value2(value4).Keys);
                            }

                            return value3;
                        }

                        Dictionary<ISymbol, Name3> value5 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value8 in Name2(static value6 => value6.Name4))
                        {
                            Name3[] value10 = value1
                                .Select(value7 => value7.Name4.TryGetValue(value8, out Name3? value9) ? value9 : null)
                                .OfType<Name3>()
                                .ToArray();
                            if (value10.Length == 0)
                            {
                                continue;
                            }

                            Name3 value11 = value10[0];
                            Name3 value12 = value11.Name5();
                            bool value13 = value10.Length == value1.Count;
                            foreach (Name3 value14 in value10)
                            {
                                value12.Name6 &= value14.Name6;
                                value12.Name7 &= value14.Name7;
                                value12.Name8 &= value14.Name8;
                                value12.Name9 &= value14.Name9;
                                value12.Name10 |= value14.Name10;
                                value12.Name11 |= value14.Name11;
                                value12.Name12 &= value14.Name12;
                                value12.Name13 |= value14.Name13;
                                foreach (Name14 value16 in value14.Name15)
                                {
                                    if (!value12.Name15.Any(value15 => value15.Name16(value16)))
                                    {
                                        value12.Name15.Add(value16);
                                    }
                                }
                            }

                            bool value17 = value12.Name17 && value10.All(Name18);
                            if (!value13 && !value17)
                            {
                                value12.Name10 = true;
                                value12.Name9 = false;
                            }

                            if (value10.Any(value18 => value18.Name6 != value12.Name6
                                || value18.Name7 != value12.Name7
                                || value18.Name8 != value12.Name8))
                            {
                                value12.Name10 = true;
                            }

                            if (value10.Any(value19 => value19.Name11 != value12.Name11) && !value12.Name12)
                            {
                                value12.Name13 = true;
                            }

                            value12.Name19 = !value13 && value17
                                ? Name20.Name21
                                : Name22(value10, value1.Count, value11);
                            if (value12.Name19 == Name20.Name23)
                            {
                                value12.Name24 = value10.Max(static value20 => value20.Name24);
                            }

                            value5.Add(value8, value12);
                        }

                        Dictionary<ISymbol, Name25> value21 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value24 in Name2(static value22 => value22.Name26))
                        {
                            Name25[] value26 = value1
                                .Select(value23 => value23.Name26.TryGetValue(value24, out Name25? value25) ? value25 : null)
                                .OfType<Name25>()
                                .ToArray();
                            if (value26.Length == 0)
                            {
                                continue;
                            }

                            Name25 value27 = value26[0];
                            Name3 value29 = value27.Name27.Name28 is not null
                                && value5.TryGetValue(value27.Name27.Name28, out Name3? value28)
                                ? value28
                                : value27.Name27.Name5();
                            Name25 value30 = value27.Name29(value29);
                            bool value31 = value26.Length == value1.Count;
                            foreach (Name25 value32 in value26)
                            {
                                value30.Name30 &= value32.Name30;
                                value30.Name31 |= value32.Name31;
                                value30.Name32 |= value32.Name32;
                                value30.Name33 |= value32.Name33;
                            }

                            if (!value31)
                            {
                                if (value26.All(Name34))
                                {
                                    value30.Name30 = true;
                                    value30.Name31 = false;
                                    value30.Name35 = Name20.Name36;
                                }
                                else
                                {
                                    value30.Name31 = true;
                                }
                            }

                            if (value26.Any(value33 => value33.Name30 != value30.Name30))
                            {
                                value30.Name31 = true;
                            }

                            value30.Name35 = Name37(value26, value1.Count, value27, value30);
                            if (!value31 && !value30.Name31 && value30.Name30)
                            {
                                value30.Name35 = Name20.Name36;
                            }

                            if (value30.Name35 == Name20.Name23)
                            {
                                value30.Name38 = value26.Max(static value34 => value34.Name38);
                            }

                            value21.Add(value24, value30);
                        }

                        Dictionary<ISymbol, Name39> value35 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value38 in Name2(static value36 => value36.Name40))
                        {
                            Name39[] value40 = value1
                                .Select(value37 => value37.Name40.TryGetValue(value38, out Name39? value39) ? value39 : null)
                                .OfType<Name39>()
                                .ToArray();
                            if (value40.Length == 0)
                            {
                                continue;
                            }

                            Name39 value41 = value40[0];
                            Name39 value42 = value41.Name41();
                            if (value40.Length != value1.Count   // <- MUST-NOT-FIRE here
                                || value40.Any(value43 => value43.Name42 != value41.Name42
                                    || value43.Name43 != value41.Name43
                                    || !string.Equals(value43.Name44, value41.Name44, StringComparison.Ordinal)))
                            {
                                value42.Name43 = Name45.Name46;
                            }

                            value42.Name47 = value40.Any(static value44 => value44.Name47);
                            value42.Name48 = value40.Any(static value45 => value45.Name48);
                            value42.Name49 = value40.Any(static value46 => value46.Name49);
                            value42.Name50 = value40.Length == value1.Count && value40.All(static value47 => value47.Name50);
                            if (value40.Length == value1.Count && value40.All(static value48 => value48.Name43 is Name45.Name51 or Name45.Name52 or Name45.Name53))
                            {
                                value42.Name43 = Name45.Name51;
                                value42.Name47 = false;
                            }

                            value35.Add(value38, value42);
                        }

                        List<Name54> value49 = [];
                        foreach (Name1 value50 in value1)
                        {
                            foreach (Name54 value52 in value50.Name55)
                            {
                                if (!value49.Any(value51 => string.Equals(value51.Name56, value52.Name56, StringComparison.Ordinal) && value51.Name57 == value52.Name57))
                                {
                                    value49.Add(value52);
                                }
                            }
                        }

                        HashSet<Name3> value53 = [];
                        foreach (Name1 value54 in value1)
                        {
                            foreach (Name3 value55 in value54.Name58)
                            {
                                if (value55.Name28 is not null && value5.TryGetValue(value55.Name28, out Name3? value56))
                                {
                                    value53.Add(value56);
                                }
                            }
                        }

                        return new Name1(value5, value21, value35, value49, value53);
                    }
            // END_CITED
                        private static bool Name34(Name60.Name61.Name25 value58) { return default!; }
                        private static bool Name18(Name60.Name61.Name3 value59) { return default!; }
                        private static Name60.Name61.Name20 Name22(Name60.Name61.Name3[] value60, int value61, Name60.Name61.Name3 value62) { return default!; }
                        private static Name60.Name61.Name20 Name37(Name60.Name61.Name25[] value63, int value64, Name60.Name61.Name25 value65, Name60.Name61.Name25 value66) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal Name1(global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> value67, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> value68, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> value69, global::System.Collections.Generic.List<Name60.Name61.Name54> value70, global::System.Collections.Generic.HashSet<Name60.Name61.Name3> value71) { }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> Name4 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> Name26 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> Name40 { get; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name54> Name55 { get; }
                            internal global::System.Collections.Generic.HashSet<Name60.Name61.Name3> Name58 { get; }
                        }
                        private unsafe partial class Name14
                        {
                            internal bool Name16(Name60.Name61.Name14 value72) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name36 = 1,
                            Name23 = 2,
                        }
                        private unsafe partial class Name25
                        {
                            internal Name60.Name61.Name3 Name27 { get; set; }
                            internal int Name38 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal bool Name32 { get; set; }
                            internal bool Name33 { get; set; }
                            internal Name60.Name61.Name20 Name35 { get; set; }
                            internal Name60.Name61.Name25 Name29(Name60.Name61.Name3 value73) { return default!; }
                        }
                        private unsafe partial class Name3
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name28 { get; }
                            internal bool Name6 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name17 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name12 { get; set; }
                            internal int Name24 { get; set; }
                            internal Name60.Name61.Name20 Name19 { get; set; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name14> Name15 { get; set; }
                            internal Name60.Name61.Name3 Name5() { return default!; }
                        }
                        private unsafe partial class Name39
                        {
                            internal string Name44 { get; }
                            internal Name60.Name61.Name62 Name42 { get; }
                            internal Name60.Name61.Name45 Name43 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name49 { get; set; }
                            internal bool Name50 { get; set; }
                            internal bool Name47 { get; set; }
                            internal Name60.Name61.Name39 Name41() { return default!; }
                        }
                        private enum Name45
                        {
                            Name51 = 0,
                            Name63 = 1,
                            Name53 = 2,
                            Name52 = 3,
                            Name46 = 4,
                        }
                        private unsafe readonly partial struct Name54
                        {
                            internal string Name56 { get; }
                            internal int Name57 { get; }
                        }
                        private enum Name62
                        {
                            Name64 = 0,
                            Name65 = 1,
                            Name66 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source0824 =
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
            namespace CanonicalCase_0824
            {
                public unsafe partial class Name60 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value57) { }
                    private unsafe partial class Name61 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name59(IReadOnlyList<Name1> value1)
                    {
                        HashSet<ISymbol> Name2<TParam1>(Func<Name1, Dictionary<ISymbol, TParam1>> value2)
                        {
                            HashSet<ISymbol> value3 = new(SymbolEqualityComparer.Default);
                            foreach (Name1 value4 in value1)
                            {
                                value3.UnionWith(value2(value4).Keys);
                            }

                            return value3;
                        }

                        Dictionary<ISymbol, Name3> value5 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value8 in Name2(static value6 => value6.Name4))
                        {
                            Name3[] value10 = value1
                                .Select(value7 => value7.Name4.TryGetValue(value8, out Name3? value9) ? value9 : null)
                                .OfType<Name3>()
                                .ToArray();
                            if (value10.Length == 0)
                            {
                                continue;
                            }

                            Name3 value11 = value10[0];
                            Name3 value12 = value11.Name5();
                            bool value13 = value10.Length == value1.Count;
                            foreach (Name3 value14 in value10)
                            {
                                value12.Name6 &= value14.Name6;
                                value12.Name7 &= value14.Name7;
                                value12.Name8 &= value14.Name8;
                                value12.Name9 &= value14.Name9;
                                value12.Name10 |= value14.Name10;
                                value12.Name11 |= value14.Name11;
                                value12.Name12 &= value14.Name12;
                                value12.Name13 |= value14.Name13;
                                foreach (Name14 value16 in value14.Name15)
                                {
                                    if (!value12.Name15.Any(value15 => value15.Name16(value16)))
                                    {
                                        value12.Name15.Add(value16);
                                    }
                                }
                            }

                            bool value17 = value12.Name17 && value10.All(Name18);
                            if (!value13 && !value17)
                            {
                                value12.Name10 = true;
                                value12.Name9 = false;
                            }

                            if (value10.Any(value18 => value18.Name6 != value12.Name6
                                || value18.Name7 != value12.Name7
                                || value18.Name8 != value12.Name8))
                            {
                                value12.Name10 = true;
                            }

                            if (value10.Any(value19 => value19.Name11 != value12.Name11) && !value12.Name12)
                            {
                                value12.Name13 = true;
                            }

                            value12.Name19 = !value13 && value17
                                ? Name20.Name21
                                : Name22(value10, value1.Count, value11);
                            if (value12.Name19 == Name20.Name23)
                            {
                                value12.Name24 = value10.Max(static value20 => value20.Name24);
                            }

                            value5.Add(value8, value12);
                        }

                        Dictionary<ISymbol, Name25> value21 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value24 in Name2(static value22 => value22.Name26))
                        {
                            Name25[] value26 = value1
                                .Select(value23 => value23.Name26.TryGetValue(value24, out Name25? value25) ? value25 : null)
                                .OfType<Name25>()
                                .ToArray();
                            if (value26.Length == 0)
                            {
                                continue;
                            }

                            Name25 value27 = value26[0];
                            Name3 value29 = value27.Name27.Name28 is not null
                                && value5.TryGetValue(value27.Name27.Name28, out Name3? value28)
                                ? value28
                                : value27.Name27.Name5();
                            Name25 value30 = value27.Name29(value29);
                            bool value31 = value26.Length == value1.Count;
                            foreach (Name25 value32 in value26)
                            {
                                value30.Name30 &= value32.Name30;
                                value30.Name31 |= value32.Name31;
                                value30.Name32 |= value32.Name32;
                                value30.Name33 |= value32.Name33;
                            }

                            if (!value31)
                            {
                                if (value26.All(Name34))
                                {
                                    value30.Name30 = true;
                                    value30.Name31 = false;
                                    value30.Name35 = Name20.Name36;
                                }
                                else
                                {
                                    value30.Name31 = true;
                                }
                            }

                            if (value26.Any(value33 => value33.Name30 != value30.Name30))
                            {
                                value30.Name31 = true;
                            }

                            value30.Name35 = Name37(value26, value1.Count, value27, value30);
                            if (!value31 && !value30.Name31 && value30.Name30)
                            {
                                value30.Name35 = Name20.Name36;
                            }

                            if (value30.Name35 == Name20.Name23)
                            {
                                value30.Name38 = value26.Max(static value34 => value34.Name38);
                            }

                            value21.Add(value24, value30);
                        }

                        Dictionary<ISymbol, Name39> value35 = new(SymbolEqualityComparer.Default);
                        foreach (ISymbol value38 in Name2(static value36 => value36.Name40))
                        {
                            Name39[] value40 = value1
                                .Select(value37 => value37.Name40.TryGetValue(value38, out Name39? value39) ? value39 : null)
                                .OfType<Name39>()
                                .ToArray();
                            if (value40.Length == 0)
                            {
                                continue;
                            }

                            Name39 value41 = value40[0];
                            Name39 value42 = value41.Name41();
                            if (value40.Length != value1.Count
                                || value40.Any(value43 => value43.Name42 != value41.Name42
                                    || value43.Name43 != value41.Name43
                                    || !string.Equals(value43.Name44, value41.Name44, StringComparison.Ordinal)))
                            {
                                value42.Name43 = Name45.Name46;
                            }

                            value42.Name47 = value40.Any(static value44 => value44.Name47);
                            value42.Name48 = value40.Any(static value45 => value45.Name48);
                            value42.Name49 = value40.Any(static value46 => value46.Name49);
                            value42.Name50 = value40.Length == value1.Count && value40.All(static value47 => value47.Name50);
                            if (value40.Length == value1.Count && value40.All(static value48 => value48.Name43 is Name45.Name51 or Name45.Name52 or Name45.Name53))   // <- MUST-NOT-FIRE here
                            {
                                value42.Name43 = Name45.Name51;
                                value42.Name47 = false;
                            }

                            value35.Add(value38, value42);
                        }

                        List<Name54> value49 = [];
                        foreach (Name1 value50 in value1)
                        {
                            foreach (Name54 value52 in value50.Name55)
                            {
                                if (!value49.Any(value51 => string.Equals(value51.Name56, value52.Name56, StringComparison.Ordinal) && value51.Name57 == value52.Name57))
                                {
                                    value49.Add(value52);
                                }
                            }
                        }

                        HashSet<Name3> value53 = [];
                        foreach (Name1 value54 in value1)
                        {
                            foreach (Name3 value55 in value54.Name58)
                            {
                                if (value55.Name28 is not null && value5.TryGetValue(value55.Name28, out Name3? value56))
                                {
                                    value53.Add(value56);
                                }
                            }
                        }

                        return new Name1(value5, value21, value35, value49, value53);
                    }
            // END_CITED
                        private static bool Name34(Name60.Name61.Name25 value58) { return default!; }
                        private static bool Name18(Name60.Name61.Name3 value59) { return default!; }
                        private static Name60.Name61.Name20 Name22(Name60.Name61.Name3[] value60, int value61, Name60.Name61.Name3 value62) { return default!; }
                        private static Name60.Name61.Name20 Name37(Name60.Name61.Name25[] value63, int value64, Name60.Name61.Name25 value65, Name60.Name61.Name25 value66) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal Name1(global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> value67, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> value68, global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> value69, global::System.Collections.Generic.List<Name60.Name61.Name54> value70, global::System.Collections.Generic.HashSet<Name60.Name61.Name3> value71) { }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name3> Name4 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name25> Name26 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name60.Name61.Name39> Name40 { get; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name54> Name55 { get; }
                            internal global::System.Collections.Generic.HashSet<Name60.Name61.Name3> Name58 { get; }
                        }
                        private unsafe partial class Name14
                        {
                            internal bool Name16(Name60.Name61.Name14 value72) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name36 = 1,
                            Name23 = 2,
                        }
                        private unsafe partial class Name25
                        {
                            internal Name60.Name61.Name3 Name27 { get; set; }
                            internal int Name38 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal bool Name32 { get; set; }
                            internal bool Name33 { get; set; }
                            internal Name60.Name61.Name20 Name35 { get; set; }
                            internal Name60.Name61.Name25 Name29(Name60.Name61.Name3 value73) { return default!; }
                        }
                        private unsafe partial class Name3
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name28 { get; }
                            internal bool Name6 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name17 { get; set; }
                            internal bool Name10 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name12 { get; set; }
                            internal int Name24 { get; set; }
                            internal Name60.Name61.Name20 Name19 { get; set; }
                            internal global::System.Collections.Generic.List<Name60.Name61.Name14> Name15 { get; set; }
                            internal Name60.Name61.Name3 Name5() { return default!; }
                        }
                        private unsafe partial class Name39
                        {
                            internal string Name44 { get; }
                            internal Name60.Name61.Name62 Name42 { get; }
                            internal Name60.Name61.Name45 Name43 { get; set; }
                            internal bool Name48 { get; set; }
                            internal bool Name49 { get; set; }
                            internal bool Name50 { get; set; }
                            internal bool Name47 { get; set; }
                            internal Name60.Name61.Name39 Name41() { return default!; }
                        }
                        private enum Name45
                        {
                            Name51 = 0,
                            Name63 = 1,
                            Name53 = 2,
                            Name52 = 3,
                            Name46 = 4,
                        }
                        private unsafe readonly partial struct Name54
                        {
                            internal string Name56 { get; }
                            internal int Name57 { get; }
                        }
                        private enum Name62
                        {
                            Name64 = 0,
                            Name65 = 1,
                            Name66 = 2,
                        }
                    }
                }
            }

            """";

        private const string Source0825 =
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
            namespace CanonicalCase_0825
            {
                public unsafe partial class Name13 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name12(
                        Name2[] value1,
                        int value2,
                        Name2 value3)
                    {
                        if (value1.Length != value2 || value1.Any(static value4 => value4.Name3))   // <- MUST-FIRE here
                        {
                            return Name1.Name4;
                        }

                        Name1 value6 = Name5(value1.Select(static value5 => value5.Name6));
                        if (value1.Any(value7 => value7.Name7 != value3.Name7
                            || value7.Name8 != value3.Name8
                            || value7.Name9 != value3.Name9))
                        {
                            return Name1.Name4;
                        }

                        return value1.Any(value8 => value8.Name10 != value3.Name10)
                            ? value6 == Name1.Name4 ? Name1.Name4 : Name1.Name11
                            : value6;
                    }
            // END_CITED
                        private static Name13.Name14.Name1 Name5(global::System.Collections.Generic.IEnumerable<Name13.Name14.Name1> value10) { return default!; }
                        private enum Name1
                        {
                            Name15 = 0,
                            Name11 = 1,
                            Name4 = 2,
                        }
                        private unsafe partial class Name2
                        {
                            internal bool Name7 { get; set; }
                            internal bool Name8 { get; set; }
                            internal bool Name9 { get; set; }
                            internal bool Name3 { get; set; }
                            internal int Name10 { get; set; }
                            internal Name13.Name14.Name1 Name6 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0826 =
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
            namespace CanonicalCase_0826
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value10) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static Name1 Name10(
                        Name2[] value1,
                        int value2,
                        Name2 value3,
                        Name2 value4)
                    {
                        if (value1.Length != value2 || value1.Any(static value5 => value5.Name3))   // <- MUST-FIRE here
                        {
                            return Name1.Name4;
                        }

                        Name1 value7 = Name5(value1.Select(static value6 => value6.Name6));
                        if (value1.Any(value8 => value8.Name7 != value3.Name7))
                        {
                            return Name1.Name4;
                        }

                        if (!value1.Any(value9 => value9.Name8 != value3.Name8))
                        {
                            return value7;
                        }

                        
                        
                        
                        return value4.Name7
                            ? value7 == Name1.Name4 ? Name1.Name4 : Name1.Name9
                            : Name1.Name4;
                    }
            // END_CITED
                        private static Name11.Name12.Name1 Name5(global::System.Collections.Generic.IEnumerable<Name11.Name12.Name1> value11) { return default!; }
                        private enum Name1
                        {
                            Name13 = 0,
                            Name9 = 1,
                            Name4 = 2,
                        }
                        private unsafe partial class Name2
                        {
                            internal int Name8 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name3 { get; set; }
                            internal Name11.Name12.Name1 Name6 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0827 =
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
            namespace CanonicalCase_0827
            {
                public unsafe partial class Name47 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value19) { }
                    internal unsafe partial class Name1
                    {
                        internal Name1(
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value57,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value58,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value59,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value60,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value61,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value62,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value63,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value64,
                            global::Microsoft.CodeAnalysis.INamedTypeSymbol? value65)
                        {
                            Name4 = value57;
                            Name5 = value58;
                            Name14 = value59;
                            Name51 = value60;
                            Name52 = value61;
                            Name53 = value62;
                            Name54 = value63;
                            Name55 = value64;
                            Name56 = value65;
                        }
    
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name4 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name14 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name51 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name52 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name53 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name54 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name55 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name56 { get; }
                        internal static bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value20, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value21)
                        {
                            if (value20 is global::Microsoft.CodeAnalysis.INamedTypeSymbol { OriginalDefinition.SpecialType: global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T } value66)
                            {
                                value20 = value66.TypeArguments[0];
                            }
    
                            return value20 is global::Microsoft.CodeAnalysis.INamedTypeSymbol value67
                                && global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default.Equals(value67.OriginalDefinition, value21);
                        }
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
                            
                            if (Name19(value1.Instance) is IFlowCaptureReferenceOperation { } value3   // <- MUST-NOT-FIRE here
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
                                if (value16.Parameter?.RefKind == RefKind.Out)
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
                        private readonly Name47.Name1 Name3;
                        private readonly global::System.Threading.CancellationToken Name79;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name47.Name48.Name22> Name72 = new(global::Microsoft.CodeAnalysis.SymbolEqualityComparer.Default);
                        public Name48(Name47.Name1 value105, global::System.Threading.CancellationToken value106)
                        {
                            Name3 = value105;
                            Name79 = value106;
                        }
                        private global::System.Collections.Generic.HashSet<Name47.Name48.Name24> Name40 = default!;
                        private readonly global::System.Collections.Generic.List<(global::Microsoft.CodeAnalysis.ISymbol? Name49, string Name50)> Name41 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name20 = [];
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
                        private Name47.Name48.Name22? Name21(global::Microsoft.CodeAnalysis.IOperation? value45)
                        {
                            if (value45 is null || !Name68(value45.Type))
                            {
                                return null;
                            }
    
                            global::Microsoft.CodeAnalysis.ISymbol? value69 = Name70(value45);
                            if (value69 is null && value45 is IFlowCaptureReferenceOperation value71)
                            {
                                Name20.TryGetValue(value71.Id, out value69);
                            }
    
                            if (value69 is not null && Name72.TryGetValue(value69, out Name47.Name48.Name22? value73))
                            {
                                return value73;
                            }
    
                            Name47.Name48.Name24 value74 = new(
                                null,
                                value45.Type!,
                                Name75(value45.Type),
                                false,
                                false,
                                false,
                                false,
                                value45.Syntax);
                            Name47.Name48.Name22 value76 = new(value69, value74, 0, false, value45.Syntax)
                            {
                                Name77 = value69 is global::Microsoft.CodeAnalysis.IParameterSymbol { RefKind: global::Microsoft.CodeAnalysis.RefKind.In or global::Microsoft.CodeAnalysis.RefKind.Ref or global::Microsoft.CodeAnalysis.RefKind.RefReadOnlyParameter }
                            };
                            if (value69 is not null)
                            {
                                Name72[value69] = value76;
                            }
    
                            if (value69 is global::Microsoft.CodeAnalysis.ILocalSymbol { DeclaringSyntaxReferences.Length: 1 } value78
                                && value78.DeclaringSyntaxReferences[0].GetSyntax(Name79) is global::Microsoft.CodeAnalysis.CSharp.Syntax.SingleVariableDesignationSyntax { Parent.Parent: global::Microsoft.CodeAnalysis.CSharp.Syntax.SubpatternSyntax { Parent: global::Microsoft.CodeAnalysis.CSharp.Syntax.PositionalPatternClauseSyntax } } value80)
                            {
                                value76.Name77 = true;
                                global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax? value81 = null;
                                for (global::Microsoft.CodeAnalysis.SyntaxNode? value82 = value80; value81 is null && value82 is not null; value82 = value82.Parent)
                                {
                                    value81 = value82 switch
                                    {
                                        global::Microsoft.CodeAnalysis.CSharp.Syntax.IsPatternExpressionSyntax value83 => value83.Expression,
                                        global::Microsoft.CodeAnalysis.CSharp.Syntax.SwitchExpressionSyntax value84 => value84.GoverningExpression,
                                        global::Microsoft.CodeAnalysis.CSharp.Syntax.SwitchStatementSyntax value85 => value85.Expression,
                                        _ => null
                                    };
                                }
    
                                Name86(value80, value81?.ToString() ?? value45.Type!.Name, value80.Identifier.ValueText);
                            }
    
                            return value76;
                        }
    
                        private void Name86(global::Microsoft.CodeAnalysis.SyntaxNode value87, string value88, string value89) { }
                        private bool Name68(global::Microsoft.CodeAnalysis.ITypeSymbol? value90)
                        {
                            return Name91(value90) || Name75(value90) || Name92(value90);
                        }
    
                        private bool Name91(global::Microsoft.CodeAnalysis.ITypeSymbol? value93)
                        {
                            return Name1.Name2(value93, Name3.Name51)
                                || Name1.Name2(value93, Name3.Name52)
                                || Name1.Name2(value93, Name3.Name53);
                        }
    
                        private bool Name75(global::Microsoft.CodeAnalysis.ITypeSymbol? value94)
                        {
                            return Name1.Name2(value94, Name3.Name54);
                        }
    
                        private bool Name92(global::Microsoft.CodeAnalysis.ITypeSymbol? value95)
                        {
                            return Name1.Name2(value95, Name3.Name55)
                                || Name1.Name2(value95, Name3.Name56);
                        }
    
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name70(global::Microsoft.CodeAnalysis.IOperation? value96)
                        {
                            return value96 switch
                            {
                                global::Microsoft.CodeAnalysis.Operations.ILocalReferenceOperation value97 => value97.Local,
                                global::Microsoft.CodeAnalysis.Operations.IFieldReferenceOperation value98 => value98.Field,
                                global::Microsoft.CodeAnalysis.Operations.IParameterReferenceOperation value99 => value99.Parameter,
                                global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value100 when Name93(value100) => Name70(Name19(value100.Instance)),
                                global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value101 when Name93(value101) => Name70(Name19(value101.Instance)),
                                global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value102 => value102.Property,
                                _ => null
                            };
                        }
    
                        private static bool Name93(global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value103) =>
                            value103.Property.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value103.Property.Name, "Value", StringComparison.Ordinal);
    
                        private static bool Name93(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value104) =>
                            value104.TargetMethod.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value104.TargetMethod.Name, "GetValueOrDefault", StringComparison.Ordinal)
                            && value104.Arguments.Length == 0;
                        private string? Name31(global::Microsoft.CodeAnalysis.IMethodSymbol value46, global::Microsoft.CodeAnalysis.IParameterSymbol? value47) { return default!; }
                        private bool Name29(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value48) { return default!; }
                        private bool Name34(global::Microsoft.CodeAnalysis.IOperation value49) { return default!; }
                        private bool Name46(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value50) { return default!; }
                        private bool Name36(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value51) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name19(global::Microsoft.CodeAnalysis.IOperation? value52)
                        {
                            while (true)
                            {
                                switch (value52)
                                {
                                    case global::Microsoft.CodeAnalysis.Operations.IConversionOperation value131:
                                        value52 = value131.Operand;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value132 when Name93(value132):
                                        value52 = value132.Instance;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value133 when Name93(value133):
                                        value52 = value133.Instance;
                                        break;
                                    default:
                                        return value52;
                                }
                            }
                        }
                        private static bool Name7(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value53) { return default!; }
                        private bool Name30(global::Microsoft.CodeAnalysis.ITypeSymbol? value54) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value55) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ITypeSymbol? value56) { return default!; }
                        private unsafe partial class Name22
                        {
                            internal Name22(global::Microsoft.CodeAnalysis.ISymbol? value107, Name47.Name48.Name24 value108, int value109, bool value110, global::Microsoft.CodeAnalysis.SyntaxNode value111)
                            {
                                Name112 = value107;
                                Name27 = value108;
                                Name113 = value109;
                                Name114 = value110;
                                Name115 = value111;
                            }
    
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name112 { get; }
                            internal Name47.Name48.Name24 Name27 { get; }
                            internal int Name113 { get; set; }
                            internal bool Name114 { get; set; }
                            internal bool Name77 { get; set; }
                            internal bool Name23 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name115 { get; }
                            internal string Name43 => Name112?.Name ?? Name27.Name116.Name;
                        }
                        private unsafe partial class Name24
                        {
                            internal Name24(global::Microsoft.CodeAnalysis.ISymbol? value117, global::Microsoft.CodeAnalysis.ITypeSymbol value118, bool value119, bool value120, bool value121, bool value122, bool value123, global::Microsoft.CodeAnalysis.SyntaxNode value124)
                            {
                                Name42 = value117;
                                Name116 = value118;
                                Name125 = value119;
                                Name126 = value120;
                                Name127 = value121;
                                Name128 = value122;
                                Name129 = value123;
                                Name130 = value124;
                            }
    
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name42 { get; }
                            internal global::Microsoft.CodeAnalysis.ITypeSymbol Name116 { get; }
                            internal bool Name125 { get; }
                            internal bool Name126 { get; }
                            internal bool Name127 { get; }
                            internal bool Name128 { get; }
                            internal bool Name129 { get; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name130 { get; }
                            internal string Name44 => Name42?.Name ?? Name116.Name;
                        }
                    }
                }
            }

            """";

        private const string Source0828 =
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
            namespace CanonicalCase_0828
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name7(
                        IInvocationOperation value1,
                        Name1 value2)
                    {
                        if (!string.Equals(value1.TargetMethod.Name, "…1", StringComparison.Ordinal))
                        {
                            return false;
                        }

                        for (IOperation? value3 = value1.Parent;
                            value3 is not null;
                            value3 = value3.Parent)
                        {
                            if (value3 is IConditionalAccessOperation value4   // <- MUST-NOT-FIRE here
                                && SymbolEqualityComparer.Default.Equals(
                                    Name2(Name3(value4.Operation)),
                                    value2.Name4))
                            {
                                return true;
                            }
                        }

                        ConditionalAccessExpressionSyntax? value5 = value1.Syntax
                            .AncestorsAndSelf()
                            .OfType<ConditionalAccessExpressionSyntax>()
                            .FirstOrDefault();
                        if (value5 is not null
                            && Name5(
                                value5.Expression,
                                value2.Name4))
                        {
                            return true;
                        }

                        return value1.Syntax.Ancestors()
                            .OfType<IfStatementSyntax>()
                            .Any(value6 => value6.Statement.Span.Contains(
                                    value1.Syntax.Span)
                                && Name6(
                                    value6.Condition,
                                    value2.Name4));
                    }
            // END_CITED
                        private bool Name6(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value8, global::Microsoft.CodeAnalysis.ISymbol? value9) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value10, global::Microsoft.CodeAnalysis.ISymbol value11) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name3(global::Microsoft.CodeAnalysis.IOperation? value12) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name4 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0829 =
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
            namespace CanonicalCase_0829
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name7(
                        IInvocationOperation value1,
                        Name1 value2)
                    {
                        if (!string.Equals(value1.TargetMethod.Name, "…1", StringComparison.Ordinal))
                        {
                            return false;
                        }

                        for (IOperation? value3 = value1.Parent;
                            value3 is not null;
                            value3 = value3.Parent)
                        {
                            if (value3 is IConditionalAccessOperation value4
                                && SymbolEqualityComparer.Default.Equals(
                                    Name2(Name3(value4.Operation)),
                                    value2.Name4))
                            {
                                return true;
                            }
                        }

                        ConditionalAccessExpressionSyntax? value5 = value1.Syntax
                            .AncestorsAndSelf()
                            .OfType<ConditionalAccessExpressionSyntax>()
                            .FirstOrDefault();
                        if (value5 is not null   // <- MUST-NOT-FIRE here
                            && Name5(
                                value5.Expression,
                                value2.Name4))
                        {
                            return true;
                        }

                        return value1.Syntax.Ancestors()
                            .OfType<IfStatementSyntax>()
                            .Any(value6 => value6.Statement.Span.Contains(
                                    value1.Syntax.Span)
                                && Name6(
                                    value6.Condition,
                                    value2.Name4));
                    }
            // END_CITED
                        private bool Name6(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value8, global::Microsoft.CodeAnalysis.ISymbol? value9) { return default!; }
                        private bool Name5(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value10, global::Microsoft.CodeAnalysis.ISymbol value11) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name3(global::Microsoft.CodeAnalysis.IOperation? value12) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value13) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name4 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source0830 =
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
            namespace CanonicalCase_0830
            {
                public unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name9(
                        ExpressionSyntax value1,
                        ISymbol? value2)
                    {
                        if (value2 is null)
                        {
                            return false;
                        }

                        SemanticModel value3 = Name1.Name2.GetSemanticModel(value1.SyntaxTree);
                        if (Name3(value3.GetOperation(value1, Name1.Name4)) is IPropertyReferenceOperation value4   // <- MUST-NOT-FIRE here
                            && Name5(value4.Property, "…1")
                            && SymbolEqualityComparer.Default.Equals(Name6(Name3(value4.Instance)), value2))
                        {
                            return true;
                        }

                        if (value1 is BinaryExpressionSyntax value5
                            && value5.IsKind(SyntaxKind.NotEqualsExpression))
                        {
                            return Name7(value5.Left)
                                    && Name8(
                                        value5.Right,
                                        value2)
                                || Name7(value5.Right)
                                    && Name8(
                                        value5.Left,
                                        value2);
                        }

                        return value1 is IsPatternExpressionSyntax
                        {
                            Expression: { } value6,
                            Pattern: UnaryPatternSyntax
                            {
                                Pattern: ConstantPatternSyntax
                                {
                                    Expression: LiteralExpressionSyntax value7
                                }
                            } value8
                        }
                            && value8.IsKind(SyntaxKind.NotPattern)
                            && value7.IsKind(SyntaxKind.NullLiteralExpression)
                            && Name8(
                                value6,
                                value2);
                    }
            // END_CITED
                        private readonly Name10.Name12 Name1 = default!;
                        private static bool Name7(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value10) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax value11, global::Microsoft.CodeAnalysis.ISymbol value12) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name3(global::Microsoft.CodeAnalysis.IOperation? value13)
                        {
                            while (true)
                            {
                                switch (value13)
                                {
                                    case global::Microsoft.CodeAnalysis.Operations.IConversionOperation value90:
                                        value13 = value90.Operand;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value91 when Name92(value91):
                                        value13 = value91.Instance;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value93 when Name92(value93):
                                        value13 = value93.Instance;
                                        break;
                                    default:
                                        return value13;
                                }
                            }
                        }
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value94) =>
                            value94.Property.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value94.Property.Name, "…90", StringComparison.Ordinal);
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value95) =>
                            value95.TargetMethod.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value95.TargetMethod.Name, "…91", StringComparison.Ordinal)
                            && value95.Arguments.Length == 0;
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation? value14) { return default!; }
                        private static bool Name5(global::Microsoft.CodeAnalysis.ISymbol value15, string value16) { return default!; }
                    }
                    private unsafe partial interface Name12
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name2 { get; }
                        global::System.Threading.CancellationToken Name4 { get; }
                    }
                }
            }

            """";

        private const string Source0831 =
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
            namespace CanonicalCase_0831
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static bool Name1(
                        IOperation value1,
                        IOperation value2)
                    {
                        for (IOperation? value3 = value1.Parent;
                            value3 is not null
                                && !ReferenceEquals(value3, value2);
                            value3 = value3.Parent)
                        {
                            if (value3 is IAnonymousFunctionOperation   // <- MUST-NOT-FIRE here
                                or ILocalFunctionOperation)
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source0832 =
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
            namespace CanonicalCase_0832
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value7) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name4(
                        IArgumentOperation value1)
                    {
                        if (value1.Parameter is not
                            {
                                Ordinal: 0,
                                RefKind: RefKind.None
                            }
                            || value1.Parent is not IInvocationOperation value2
                            || !string.Equals(value2.TargetMethod.Name, "…1", StringComparison.Ordinal) || !string.Equals(value2.TargetMethod.ContainingType.OriginalDefinition.ToDisplayString()
            , "…2", StringComparison.Ordinal) || Name1(value2.Instance) is not IPropertyReferenceOperation
            {
                Property.Name: "…3",
                Instance: { } value3
            })
                        {
                            return false;
                        }

                        IOperation? value4 = Name1(value3);
                        return value4 switch
                        {
                            ILocalReferenceOperation value5 =>
                                Name2(value5.Local),
                            IInvocationOperation value6 =>
                                Name3(value6),
                            _ => false   // <- MUST-NOT-FIRE here
                        };
                    }
            // END_CITED
                        private bool Name2(global::Microsoft.CodeAnalysis.ILocalSymbol value8) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value9) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value10) { return default!; }
                    }
                }
            }

            """";

        private const string Source0833 =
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
            namespace CanonicalCase_0833
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value14) { }
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static bool Name1(
                        ILocalReferenceOperation value1)
                    {
                        IOperation value2 = value1;
                        while (value2.Parent is IConversionOperation value3
                                && value3.Operand == value2
                            || value2.Parent is IParenthesizedOperation value4
                                && value4.Operand == value2)
                        {
                            value2 = value2.Parent;
                        }

                        if (value2.Parent is ISimpleAssignmentOperation value5   // <- MUST-NOT-FIRE here
                                && value5.Target == value2
                            || value2.Parent is ICompoundAssignmentOperation value6
                                && value6.Target == value2
                            || value2.Parent is ICoalesceAssignmentOperation value7
                                && value7.Target == value2
                            || value2.Parent is IIncrementOrDecrementOperation value8
                                && value8.Target == value2
                            || value2.Parent is IArgumentOperation value9
                                && value9.Parameter?.RefKind is RefKind.Ref or RefKind.Out)
                        {
                            return true;
                        }

                        IOperation? value10 = value2.Parent;
                        while (value10 is not null
                            && value10 is not IDeconstructionAssignmentOperation)
                        {
                            value10 = value10.Parent;
                        }

                        IDeconstructionAssignmentOperation? value11 =
                            value10 as IDeconstructionAssignmentOperation;
                        return value11?.Target.DescendantsAndSelf()
                                .Any(value12 => ReferenceEquals(value12, value1)) == true
                            || value1.Syntax.AncestorsAndSelf()
                                .Any(value13 => value13 is RefExpressionSyntax);
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source0834 =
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
            namespace CanonicalCase_0834
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static string Name6(Name1 value1, string value2)
                    {
                        return value1 switch
                        {
                            Name1.Name2
                                => string.Equals(value2, "…1", StringComparison.Ordinal)
                                    ? "…2"
                                    : "…3",
                            Name1.Name3 when string.Equals(value2, "…4", StringComparison.Ordinal)
                                => "…5",
                            Name1.Name3
                                => "…6",
                            Name1.Name4
                                => "…7",
                            Name1.Name5
                                => "…8",
                            _ => "…9"   // <- MUST-FIRE here
                        };
                    }
            // END_CITED
                        private enum Name1
                        {
                            Name2 = 0,
                            Name3 = 1,
                            Name4 = 2,
                            Name5 = 3,
                        }
                    }
                }
            }

            """";

        private const string Source0835 =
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
            namespace CanonicalCase_0835
            {
                public unsafe partial class Name19 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name15 : Name19.Name21
                    {
                        public global::Microsoft.CodeAnalysis.Compilation Name6 { get; }
                        public global::System.Threading.CancellationToken Name7 { get; }
                        public global::Microsoft.CodeAnalysis.ISymbol? Name22 { get; }
                        public void Name23(global::Microsoft.CodeAnalysis.Diagnostic value13) { }
                    }
                    private unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1? Name18(IOperation? value1)
                    {
                        if (value1 is null)
                        {
                            return null;
                        }

                        ISymbol? value2 = Name2(value1) ?? Name3(value1);
                        if (value2 is not null && Name4.TryGetValue(value2, out Name1? value3))
                        {
                            return value3;
                        }

                        SemanticModel value4 = Name5.Name6.GetSemanticModel(value1.Syntax.SyntaxTree);
                        ITypeSymbol? value5 = value1.Type
                            ?? (value2 as ILocalSymbol)?.Type
                            ?? value4.GetTypeInfo(value1.Syntax, Name5.Name7).Type;
                        if (!Name8(value5))
                        {
                            return null;
                        }

                        Name1 value8 = new(
                            value2,
                            value5!,
                            Name9(value5),
                            Name10(value5),
                            value6: false,
                            value2 is IFieldSymbol,
                            value7: false,
                            value1.Syntax);
                        value8.Name11 = value2 switch
                        {
                            IParameterSymbol => true,
                            IFieldSymbol value9 => Name12(value9),
                            IPropertySymbol { IsStatic: true, Name: "…1" } value10 when Name13(value10.ContainingType) => true,
                            _ => false   // <- MUST-NOT-FIRE here
                        };
                        if (value2 is not null)
                        {
                            value8.Name14 = Name5 is Name15
                                || Name16
                                || value1.Syntax.Ancestors().Any(value11 => value11 is AnonymousFunctionExpressionSyntax)
                                || !Name17(value2);
                            Name4[value2] = value8;
                        }

                        return value8;
                    }
            // END_CITED
                        private readonly Name19.Name21 Name5 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name19.Name20.Name1> Name4 = default!;
                        private bool Name16;
                        private bool Name12(global::Microsoft.CodeAnalysis.IFieldSymbol value14) { return default!; }
                        private bool Name17(global::Microsoft.CodeAnalysis.ISymbol value15) { return default!; }
                        private global::Microsoft.CodeAnalysis.ISymbol? Name3(global::Microsoft.CodeAnalysis.IOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value17) { return default!; }
                        private bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) { return default!; }
                        private bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                        private bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value20) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) { return default!; }
                        private unsafe partial class Name1
                        {
                            private readonly bool value6;
                            private readonly bool value7;
                            internal Name1(global::Microsoft.CodeAnalysis.ISymbol? value22, global::Microsoft.CodeAnalysis.ITypeSymbol value23, bool value24, bool value25, bool value6, bool value26, bool value7, global::Microsoft.CodeAnalysis.SyntaxNode value27, global::Microsoft.CodeAnalysis.Text.TextSpan? value28 = default) { }
                            internal bool Name14 { get; set; }
                            internal bool Name11 { get; set; }
                        }
                    }
                    private unsafe partial interface Name21
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name6 { get; }
                        global::System.Threading.CancellationToken Name7 { get; }
                    }
                }
            }

            """";

        private const string Source0836 =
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
            namespace CanonicalCase_0836
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name6(IFieldSymbol value1)
                    {
                        foreach (SyntaxReference value2 in
                            value1.DeclaringSyntaxReferences)
                        {
                            if (value2.GetSyntax(Name1.Name2)
                                    is not VariableDeclaratorSyntax
                                    {
                                        Initializer.Value: ExpressionSyntax value3
                                    })
                            {
                                continue;
                            }

                            SemanticModel value4 = Name1.Name3
                                .GetSemanticModel(value3.SyntaxTree);
                            if (Name4(value4.GetOperation(   // <- MUST-NOT-FIRE here
                                    value3,
                                    Name1.Name2))
                                    is IObjectCreationOperation value5
                                && Name5(value5.Type))
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                        private readonly Name7.Name9 Name1 = default!;
                        private static global::Microsoft.CodeAnalysis.IOperation? Name4(global::Microsoft.CodeAnalysis.IOperation? value7)
                        {
                            while (true)
                            {
                                switch (value7)
                                {
                                    case global::Microsoft.CodeAnalysis.Operations.IConversionOperation value90:
                                        value7 = value90.Operand;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value91 when Name92(value91):
                                        value7 = value91.Instance;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value93 when Name92(value93):
                                        value7 = value93.Instance;
                                        break;
                                    default:
                                        return value7;
                                }
                            }
                        }
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value94) =>
                            value94.Property.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value94.Property.Name, "…90", StringComparison.Ordinal);
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value95) =>
                            value95.TargetMethod.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value95.TargetMethod.Name, "…91", StringComparison.Ordinal)
                            && value95.Arguments.Length == 0;
                        private bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value8) { return default!; }
                    }
                    private unsafe partial interface Name9
                    {
                        global::Microsoft.CodeAnalysis.Compilation Name3 { get; }
                        global::System.Threading.CancellationToken Name2 { get; }
                    }
                }
            }

            """";

        private const string Source0837 =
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
            namespace CanonicalCase_0837
            {
                public unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name6(
                        IInvocationOperation value1,
                        IFieldSymbol value2,
                        HashSet<ISymbol> value3)
                    {
                        IOperation? value4 = Name1(value1.Instance);
                        if ((value4 is IFieldReferenceOperation value5   // <- MUST-NOT-FIRE here
                                && SymbolEqualityComparer.Default.Equals(
                                    value5.Field,
                                    value2)
                            || value4 is IFlowCaptureReferenceOperation
                                && SymbolEqualityComparer.Default.Equals(
                                    Name2(value4),
                                    value2))
                            && Name3(value1.TargetMethod.Name) is not null)
                        {
                            return true;
                        }

                        if (value4 is IInstanceReferenceOperation
                            && value1.TargetMethod.DeclaringSyntaxReferences.Length != 0)
                        {
                            IMethodSymbol value6 = Name4(value1.TargetMethod, value2);
                            bool? value8 = value1.Arguments.Length == 1
                                && value1.Arguments[0].Value.ConstantValue.HasValue
                                && value1.Arguments[0].Value.ConstantValue.Value is bool value7
                                ? value7
                                : null;
                            return Name5(value6, value2, value3, value8);
                        }

                        return false;
                    }
            // END_CITED
                        private global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation value10)
                        {
                            global::Microsoft.CodeAnalysis.SemanticModel value102 = Name43.Name41.GetSemanticModel(value10.Syntax.SyntaxTree);
                            return value102.GetSymbolInfo(value10.Syntax, Name43.Name42).Symbol;
                        }

                        private readonly Name8.Name40 Name43 = default!;
                        private unsafe partial interface Name40
                        {
                            global::Microsoft.CodeAnalysis.Compilation Name41 { get; }
                            global::System.Threading.CancellationToken Name42 { get; }
                        }
                        private bool Name5(global::Microsoft.CodeAnalysis.IMethodSymbol value11, global::Microsoft.CodeAnalysis.IFieldSymbol value12, global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> value13, bool? value14 = default) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IMethodSymbol Name4(global::Microsoft.CodeAnalysis.IMethodSymbol value15, global::Microsoft.CodeAnalysis.IFieldSymbol value16) { return default!; }
                        private static string? Name3(string value17)
                {
                    return value17 switch
                    {
                        "…92" => "…100",
                        "…93" => "…101",
                        "…94" => "…102",
                        "…95" => "…103",
                        "…96" => "…104",
                        "…97" => "…105",
                        "…98" => "…106",
                        "…99" => "…107",
                        _ => null
                    };
                }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name1(global::Microsoft.CodeAnalysis.IOperation? value18)
                        {
                            while (true)
                            {
                                switch (value18)
                                {
                                    case global::Microsoft.CodeAnalysis.Operations.IConversionOperation value90:
                                        value18 = value90.Operand;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value91 when Name92(value91):
                                        value18 = value91.Instance;
                                        break;
                                    case global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value93 when Name92(value93):
                                        value18 = value93.Instance;
                                        break;
                                    default:
                                        return value18;
                                }
                            }
                        }
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value94) =>
                            value94.Property.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value94.Property.Name, "…90", StringComparison.Ordinal);
    
                        private static bool Name92(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value95) =>
                            value95.TargetMethod.ContainingType.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T
                            && string.Equals(value95.TargetMethod.Name, "…91", StringComparison.Ordinal)
                            && value95.Arguments.Length == 0;
                    }
                }
            }

            """";

        private const string Source0838 =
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
            namespace CanonicalCase_0838
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value9) { }
                    private unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private bool Name10(
                        IParameterReferenceOperation value1,
                        SyntaxNode value2)
                    {
                        for (IOperation? value3 = value1.Parent;
                            value3 is not null;
                            value3 = value3.Parent)
                        {
                            if (value3.Syntax == value2)
                            {
                                break;
                            }

                            if (value3 is IAnonymousFunctionOperation
                                or ILocalFunctionOperation)
                            {
                                return false;
                            }
                        }

                        IOperation value4 = Name1(value1);

                        if (value4.Parent is IInvocationOperation value5
                            && ReferenceEquals(Name2(value5.Instance), value1))
                        {
                            return Name3(value5);
                        }

                        if (value4.Parent is not IArgumentOperation value6)
                        {
                            return false;
                        }

                        if (value6.Parent is IObjectCreationOperation value7   // <- MUST-NOT-FIRE here
                            && Name4.Name5(value7.Type, Name6.Name7))
                        {
                            return true;
                        }

                        if (value6.Parent is not IInvocationOperation value8)
                        {
                            return false;
                        }

                        return Name8(value8, value6)
                            || Name9(
                                value8.TargetMethod,
                                value6.Parameter);
                    }
            // END_CITED
                        private readonly Name11.Name4 Name6 = default!;
                        private bool Name9(global::Microsoft.CodeAnalysis.IMethodSymbol value10, global::Microsoft.CodeAnalysis.IParameterSymbol? value11) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value12) { return default!; }
                        private static bool Name8(global::Microsoft.CodeAnalysis.Operations.IInvocationOperation value13, global::Microsoft.CodeAnalysis.Operations.IArgumentOperation value14) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation Name1(global::Microsoft.CodeAnalysis.IOperation value15) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value16) { return default!; }
                    }
                    internal unsafe partial class Name4
                    {
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name7 { get; }
                        internal static bool Name5(global::Microsoft.CodeAnalysis.ITypeSymbol? value17, global::Microsoft.CodeAnalysis.INamedTypeSymbol? value18) { return default!; }
                    }
                }
            }

            """";

        private const string Source0839 =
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
            namespace CanonicalCase_0839
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static bool Name1(IInvocationOperation value1)
                    {
                        IMethodSymbol value2 = value1.TargetMethod.ReducedFrom ?? value1.TargetMethod;
                        INamedTypeSymbol? value3 = value2.ContainingType;
                        if (value3 is null)
                        {
                            return false;
                        }

                        if (string.Equals(value3.ContainingNamespace?.ToDisplayString(), "…1", StringComparison.Ordinal))
                        {
                            if (value3.MetadataName is "…2" or "…3" or "…4" or "…5" or "…6" or "…7")
                            {
                                return true;
                            }

                            if (value3.MetadataName is "…8" or "…9" or "…10" or "…11"
                                && value2.Name is "…12" or "…13" or "…14" or "…15" or "…16" or "…17"
                                    or "…18" or "…19" or "…20" or "…21" or "…22")
                            {
                                return true;
                            }
                        }

                        foreach (AttributeData value4 in value3.GetAttributes())
                        {
                            string? value5 = value4.AttributeClass?.ToDisplayString();
                            if (string.Equals(value5, "…23", StringComparison.Ordinal))
                            {
                                return true;
                            }

                            if (string.Equals(value5, "…24", StringComparison.Ordinal)   // <- MUST-NOT-FIRE here
                                && value4.ConstructorArguments.Length >= 1
                                && string.Equals(value4.ConstructorArguments[0].Value as string, "…25", StringComparison.Ordinal))
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-0790")]
        public Task CC0790Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0790",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0790);

        [Fact(DisplayName = "CC-0791")]
        public Task CC0791Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0791",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0791);

        [Fact(DisplayName = "CC-0792")]
        public Task CC0792Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0792",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0792);

        [Fact(DisplayName = "CC-0793")]
        public Task CC0793Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0793",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0793);

        [Fact(DisplayName = "CC-0794")]
        public Task CC0794Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0794",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0794);

        [Fact(DisplayName = "CC-0795")]
        public Task CC0795Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0795",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0795);

        [Fact(DisplayName = "CC-0796")]
        public Task CC0796Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0796",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0796);

        [Fact(DisplayName = "CC-0797")]
        public Task CC0797Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0797",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0797);

        [Fact(DisplayName = "CC-0798")]
        public Task CC0798Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0798",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0798);

        [Fact(DisplayName = "CC-0799")]
        public Task CC0799Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0799",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0799);

        [Fact(DisplayName = "CC-0800")]
        public Task CC0800Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0800",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0800);

        [Fact(DisplayName = "CC-0801")]
        public Task CC0801Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0801",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0801);

        [Fact(DisplayName = "CC-0802")]
        public Task CC0802Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0802",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0802);

        [Fact(DisplayName = "CC-0803")]
        public Task CC0803Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0803",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0803);

        [Fact(DisplayName = "CC-0804")]
        public Task CC0804Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0804",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0804);

        [Fact(DisplayName = "CC-0805")]
        public Task CC0805Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0805",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0805);

        [Fact(DisplayName = "CC-0806")]
        public Task CC0806Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0806",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0806);

        [Fact(DisplayName = "CC-0807")]
        public Task CC0807Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0807",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0807);

        [Fact(DisplayName = "CC-0808")]
        public Task CC0808Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0808",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0808);

        [Fact(DisplayName = "CC-0809")]
        public Task CC0809Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0809",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0809);

        [Fact(DisplayName = "CC-0810")]
        public Task CC0810Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0810",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0810);

        [Fact(DisplayName = "CC-0811")]
        public Task CC0811Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0811",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0811);

        [Fact(DisplayName = "CC-0812")]
        public Task CC0812Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0812",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0812);

        [Fact(DisplayName = "CC-0813")]
        public Task CC0813Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0813",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0813);

        [Fact(DisplayName = "CC-0814")]
        public Task CC0814Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0814",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0814);

        [Fact(DisplayName = "CC-0815")]
        public Task CC0815Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0815",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0815);

        [Fact(DisplayName = "CC-0816")]
        public Task CC0816Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0816",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0816);

        [Fact(DisplayName = "CC-0817")]
        public Task CC0817Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0817",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0817);

        [Fact(DisplayName = "CC-0818")]
        public Task CC0818Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0818",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0818);

        [Fact(DisplayName = "CC-0819")]
        public Task CC0819Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0819",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0819);

        [Fact(DisplayName = "CC-0820")]
        public Task CC0820Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0820",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0820);

        [Fact(DisplayName = "CC-0821")]
        public Task CC0821Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0821",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0821);

        [Fact(DisplayName = "CC-0822")]
        public Task CC0822Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0822",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0822,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0823")]
        public Task CC0823Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0823",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0823,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0824")]
        public Task CC0824Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0824",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0824,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0825")]
        public Task CC0825Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0825",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0825,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0826")]
        public Task CC0826Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0826",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0826,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0827")]
        public Task CC0827Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0827",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0827,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0828")]
        public Task CC0828Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0828",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0828,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0829")]
        public Task CC0829Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0829",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0829,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0830")]
        public Task CC0830Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0830",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0830,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0831")]
        public Task CC0831Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0831",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0831,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0832")]
        public Task CC0832Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0832",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0832,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0833")]
        public Task CC0833Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0833",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0833,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0834")]
        public Task CC0834Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0834",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0834,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0835")]
        public Task CC0835Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0835",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0835,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0836")]
        public Task CC0836Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0836",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0836,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0837")]
        public Task CC0837Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0837",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0837,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0838")]
        public Task CC0838Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0838",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0838,
                roslynReferences: true);

        [Fact(DisplayName = "CC-0839")]
        public Task CC0839Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0839",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0839,
                roslynReferences: true);
    }
}
