using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch27Tests
    {
        private const string Source1240 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1240
            {
                public enum Name4
                {
                    Name9 = 0,
                    Name10 = 1,
                    Name11 = 2,
                    Name12 = 3,
                    Name5 = 4,
                    Name13 = 5,
                    Name14 = 6,
                }
                public abstract unsafe partial class Name8
                {
            // BEGIN_CITED
                private protected void Name7()
                {
                    int value1 = Interlocked.CompareExchange(
                        ref Name1,
                        2,
                        1);
                    if (value1 != 1)   // <- MUST-NOT-FIRE here
                    {
                        Name2(value1);
                    }

                    Name3 = Name4.Name5;
                    Name6();
                }
            // END_CITED
                    private protected Name4 Name3;
                    private protected int Name1;
                        [DoesNotReturn]
                private static void Name2(int value2) =>
                    throw new InvalidOperationException(
                        value2 == 0
                            ? "…1"
                            : "…2");
                    private protected void Name6() { }
                }
            }

            """";

        private const string Source1241 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1241
            {
                internal static unsafe partial class Name2
                {
                    internal const ulong Name4 = 9223372036854775808UL;
                    internal static uint Name6(long value12) { return default!; }
                    internal static ulong Name3(ulong value13) { return default!; }
                    internal static uint Name5(ulong value14) { return default!; }
                    internal static void Name9(ulong value15, ulong value16, scoped out uint value17, scoped out uint value18, scoped out nuint value19) { value17 = default!; value18 = default!; value19 = default!; }
                    internal static (ulong A, ulong B) Name34(ulong value51, long value52, uint value53, uint value54, nuint value55) =>
                        (value51 | ((ulong)Name6(value52) << 32) | value53,
                         ((ulong)value54 << 40) | (value55 & 0xFF_FFFF_FFFFUL));
                }
                public enum Name21
                {
                    Name22 = 0,
                    Name28 = 1,
                    Name29 = 2,
                    Name30 = 3,
                    Name31 = 4,
                    Name32 = 5,
                    Name33 = 6,
                }
                internal unsafe partial class Name23
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal byte* Name18(ulong value1, ulong value2, nuint value3, string value4)
                {
                    Name1(value4);
                    if (Name2.Name3(value1) != Name2.Name4   // <- MUST-NOT-FIRE here
                        || Name2.Name5(value1) != Name2.Name6(Name7))
                    {
                        throw Name8(value4, $"…1{value4}…2");
                    }

                    Name2.Name9(value1, value2, out uint value5, out uint value6, out nuint value7);
                    if (value5 != (uint)Name10)
                    {
                        throw Name11(value4);
                    }

                    Name12* value8 = Name13(value6);
                    if (value8 == null)
                    {
                        throw Name11(value4);
                    }

                    byte* value9 = (byte*)value8 + Name14;
                    nuint value10 = value8 == Name15
                        ? (nuint)(Name16 - value9)
                        : value8->Name17;
                    if (value7 > value10 || value3 > value10 - value7)
                    {
                        throw Name11(value4);
                    }

                    return value9 + value7;
                }
            // END_CITED
                    internal void Name35(out ulong value56, out ulong value57, uint value58, uint value59, nuint value60)
                    {
                        (value56, value57) = Name2.Name34(Name2.Name4, Name7, value58, value59, value60);
                    }
                    private static readonly nuint Name14;
                    internal long Name7 { get; set; }
                    private Name26 Name19;
                    private Name23.Name12* Name15;
                    private byte* Name16;
                    private int Name10;
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name1(string value11)
                {
                    if (Name19.Name20 != Name21.Name22)
                    {
                        throw Name11(value11);
                    }
                }
                    private Name24 Name8(string value20, string value21) { return default!; }
                    private Name25 Name11(string value22) { return default!; }
                    private Name23.Name12* Name13(uint value23) { return default!; }
                    private unsafe partial struct Name12
                    {
                        internal nuint Name17;
                    }
                }
                public unsafe partial class Name24 : Name27
                {
                    internal Name24(string value24, string value25, long value26, long value27, string value28, int value29, long value30, Name21 value31) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name25 : Name27
                {
                    internal Name25(string value32, string value33, long value34, long value35, string value36, int value37, long value38, Name21 value39) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal unsafe partial struct Name26
                {
                    internal Name21 Name20;
                }
                public unsafe partial class Name27 : global::System.InvalidOperationException
                {
                    internal Name27(string value40, string value41, long value42, long value43, string value44, int value45, long value46, Name21 value47, global::System.Exception? value48 = default, int value49 = 0, int value50 = 0) { }
                }
            }

            """";

        private const string Source1242 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1242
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
                    if (value3 == Name8 && !Name9(value1))   // <- MUST-NOT-FIRE here
                    {
                        throw new InvalidOperationException("…1");
                    }

                    Name10 = false;
                    Name11 = 0;

                    Volatile.Write(ref value2->Name12, 0UL);
                    Volatile.Write(ref value2->Name13, 0UL);
                    uint value4 = unchecked(Volatile.Read(ref value2->Name14) + 1u);
                    if (value4 == 0)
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

        private const string Source1243 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1243
            {
                public unsafe partial class Name11 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name10(Name1* value1)
                {
                    if (Volatile.Read(ref value1->Name2) != Name3   // <- MUST-NOT-FIRE here
                        || Volatile.Read(ref value1->Name4) != Name5
                        || Volatile.Read(ref value1->Name6) != Name7)
                    {
                        Name8("…1");
                    }

                    uint value2 = Volatile.Read(ref value1->Name9);
                    if (value2 == 0)
                    {
                        Name8("…2");
                    }

                    return value2;
                }
            // END_CITED
                    private const ulong Name3 = 5638873280242339399UL;
                    private const uint Name5 = 1U;
                    private readonly ulong Name7;
                    public void Dispose() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name8(string value3) =>
                    throw new InvalidDataException(value3);
                    private unsafe partial struct Name1
                    {
                        public ulong Name2;
                        public uint Name4;
                        public uint Name9;
                        public ulong Name6;
                    }
                }
            }

            """";

        private const string Source1244 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1244
            {
                public unsafe partial class Name11 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private uint Name10(Name1* value1)
                {
                    if (Volatile.Read(ref value1->Name2) != Name3
                        || Volatile.Read(ref value1->Name4) != Name5   // <- MUST-NOT-FIRE here
                        || Volatile.Read(ref value1->Name6) != Name7)
                    {
                        Name8("…1");
                    }

                    uint value2 = Volatile.Read(ref value1->Name9);
                    if (value2 == 0)
                    {
                        Name8("…2");
                    }

                    return value2;
                }
            // END_CITED
                    private const ulong Name3 = 5638873280242339399UL;
                    private const uint Name5 = 1U;
                    private readonly ulong Name7;
                    public void Dispose() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name8(string value3) =>
                    throw new InvalidDataException(value3);
                    private unsafe partial struct Name1
                    {
                        public ulong Name2;
                        public uint Name4;
                        public uint Name9;
                        public ulong Name6;
                    }
                }
            }

            """";

        private const string Source1245 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1245
            {
                public unsafe partial class Name18 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static void Name17(Name1* value1, ulong value2)
                {
                    if (Volatile.Read(ref value1->Name2) == Name3 && Volatile.Read(ref value1->Name4) == Name5)
                    {
                        int value3 = Volatile.Read(ref value1->Name6);
                        int value4 = Volatile.Read(ref value1->Name7);
                        if (value3 == Name8 && value4 != Environment.ProcessId && Name9(value4))   // <- MUST-NOT-FIRE here
                        {
                            throw new IOException($"…1{value4}…2");
                        }

                        int value5 = Volatile.Read(ref value1->Name10);
                        int value6 = Volatile.Read(ref value1->Name11);
                        if (value5 == Name8 && Name9(value6))
                        {
                            if (Volatile.Read(ref value1->Name12) != value2)
                            {
                                Name13("…3");
                            }

                            Volatile.Write(ref value1->Name7, Environment.ProcessId);
                            Volatile.Write(ref value1->Name14, Environment.TickCount64);
                            Volatile.Write(ref value1->Name6, Name8);
                            return;
                        }
                    }

                    NativeMemory.Clear(value1, Name15);
                    value1->Name12 = value2;
                    value1->Name4 = Name5;
                    value1->Name16 = 1u;
                    value1->Name7 = Environment.ProcessId;
                    value1->Name14 = Environment.TickCount64;
                    value1->Name6 = Name8;
                    Volatile.Write(ref value1->Name2, Name3);
                }
            // END_CITED
                    private const ulong Name3 = 5638873280242339399UL;
                    private const uint Name5 = 1U;
                    private const int Name15 = 256;
                    private const int Name8 = 1;
                    public void Dispose() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name13(string value7) =>
                    throw new InvalidDataException(value7);
                    private static bool Name9(int value8) { return default!; }
                    private unsafe partial struct Name1
                    {
                        public ulong Name2;
                        public uint Name4;
                        public uint Name16;
                        public ulong Name12;
                        public long Name14;
                        public int Name7;
                        public int Name6;
                        public int Name11;
                        public int Name10;
                    }
                }
            }

            """";

        private const string Source1246 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1246
            {
                public unsafe partial class Name20 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static ulong Name19(Name1* value1, ulong value2)
                {
                    if (Volatile.Read(ref value1->Name2) != Name3 || Volatile.Read(ref value1->Name4) != Name5)   // <- MUST-NOT-FIRE here
                    {
                        Name6("…1");
                    }

                    ulong value3 = Volatile.Read(ref value1->Name7);
                    if (value3 < (ulong)Name8
                        || value3 > (ulong)Name9
                        || !BitOperations.IsPow2(value3)
                        || (ulong)Name10 + value3 > value2)
                    {
                        Name6("…2");
                    }

                    if (Volatile.Read(ref value1->Name11) == 0)
                    {
                        Name6("…3");
                    }

                    ulong value4 = Volatile.Read(ref value1->Name12);
                    ulong value5 = Volatile.Read(ref value1->Name13);
                    if (value4 < value5 || (value4 - value5) > value3 || (value4 & 7UL) != 0 || (value5 & 7UL) != 0)
                    {
                        Name6("…4");
                    }

                    while (true)
                    {
                        int value6 = Volatile.Read(ref value1->Name14);
                        if (value6 == Name15)
                        {
                            int value7 = Volatile.Read(ref value1->Name16);
                            if (value7 != Environment.ProcessId && Name17(value7))
                            {
                                throw new IOException($"…5{value7}…6");
                            }

                            Volatile.Write(ref value1->Name16, Environment.ProcessId);
                            Volatile.Write(ref value1->Name18, Environment.TickCount64);
                            break;
                        }

                        if (Interlocked.CompareExchange(ref value1->Name14, Name15, value6) == value6)
                        {
                            Volatile.Write(ref value1->Name16, Environment.ProcessId);
                            Volatile.Write(ref value1->Name18, Environment.TickCount64);
                            break;
                        }
                    }

                    return value3;
                }
            // END_CITED
                    private const ulong Name3 = 5638873280242339399UL;
                    private const uint Name5 = 1U;
                    private const int Name10 = 256;
                    private const long Name8 = 4096L;
                    private const long Name9 = 1073741824L;
                    private const int Name15 = 1;
                    public void Dispose() { }
                        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
                private static void Name6(string value8) =>
                    throw new InvalidDataException(value8);
                    private static bool Name17(int value9) { return default!; }
                    private unsafe partial struct Name1
                    {
                        public ulong Name2;
                        public uint Name4;
                        public uint Name11;
                        public ulong Name7;
                        public ulong Name12;
                        public ulong Name13;
                        public long Name18;
                        public int Name16;
                        public int Name14;
                    }
                }
            }

            """";

        private const string Source1247 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1247
            {
                public unsafe partial class Name2 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value2) { }
                    private unsafe partial class Name3 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private static bool Name1(IOperation value1) =>
                        value1.ConstantValue.HasValue
                        && value1.ConstantValue.Value is null;   // <- MUST-FIRE here
            // END_CITED
                    }
                }
            }

            """";

        private const string Source1248 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1248
            {
                public unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name5(
                        DiagnosticDescriptor value1,
                        SyntaxNode value2,
                        string? value3,
                        params object[] value4)
                    {
                        if (Name1)
                        {
                            return;
                        }

                        string value5 = value1.Id + "…1" + value2.SpanStart + "…2" + string.Join("…3", value4);
                        if (!Name2.Add(value5))
                        {
                            return;
                        }

                        FileLinePositionSpan value6 = value2.GetLocation().GetLineSpan();
                        string value8 = value3
                            ?? string.Join("…4", value4.Select(value7 => value7?.ToString() ?? string.Empty));   // <- MUST-FIRE here
                        string value10 = string.IsNullOrEmpty(value6.Path)
                            ? value2.SyntaxTree.FilePath is { Length: > 0 } value9 ? value9 : "…5"
                            : value6.Path;
                        ImmutableDictionary<string, string?> value11 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value1.Id)
                            .Add("…7", value8)
                            .Add("…8", value8)
                            .Add("…9", $"{value10}…10{value6.StartLinePosition.Line + 1}…11{value6.StartLinePosition.Character + 1}")
                            .Add("…12", value10)
                            .Add("…13", (value6.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value6.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value1.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value1.Id);
                        Name3.Name4(Diagnostic.Create(
                            value1,
                            value2.GetLocation(),
                            properties: value11,
                            messageArgs: value4));
                    }
            // END_CITED
                        private readonly Name6.Name8 Name3 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name2 = default!;
                        private bool Name1;
                    }
                    private unsafe partial interface Name8
                    {
                        void Name4(global::Microsoft.CodeAnalysis.Diagnostic value13);
                    }
                }
            }

            """";

        private const string Source1249 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1249
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name10(
                    IInvocationOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    
                    if (value1.Instance is not null
                        && value2.Name2(value1.TargetMethod.ContainingType)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1   // <- MUST-FIRE here
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name5(value1.Arguments[0].Value) is ISymbol value7
                        && !SymbolEqualityComparer.Default.Equals(value6, value7))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Syntax.GetLocation(),
                            value5.Local.Name,
                            value6.Name,
                            value7.Name));
                        return;
                    }

                    
                    if (value1.Instance is not null
                        && value2.Name7(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value8
                        && value3.TryGetValue(value8.Local, out ISymbol? value9)
                        && value1.Arguments.Length >= 1
                        && value2.Name8(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && !SymbolEqualityComparer.Default.Equals(value11, value9))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value9.Name));
                        return;
                    }

                    
                    IMethodSymbol value12 = value1.TargetMethod;
                    if (value12.Name is not ("…1" or "…2" or "…3" or "…4" or "…5" or "…6" or "…7"))
                    {
                        return;
                    }

                    IOperation? value13 = null;
                    IOperation? value14 = null;
                    if (value1.Instance is not null && value2.Name4(value1.Instance.Type))
                    {
                        value13 = value1.Instance;
                        if (value1.Arguments.Length >= 1 && value2.Name9(value1.Arguments[0].Parameter?.Type))
                        {
                            value14 = value1.Arguments[0].Value;
                        }
                    }
                    else if (value1.Instance is null
                        && value1.Arguments.Length >= 2
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && value2.Name9(value1.Arguments[1].Parameter?.Type))
                    {
                        value13 = value1.Arguments[0].Value;
                        value14 = value1.Arguments[1].Value;
                    }

                    if (value13 is not null
                        && value14 is not null
                        && Name3(value14) is ILocalReferenceOperation value15
                        && value3.TryGetValue(value15.Local, out ISymbol? value16)
                        && Name5(value13) is ISymbol value17
                        && !SymbolEqualityComparer.Default.Equals(value16, value17))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value14.Syntax.GetLocation(),
                            value15.Local.Name,
                            value16.Name,
                            value17.Name));
                    }
                }
            // END_CITED
                    private const string Name11 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name11,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value18) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value19) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name5(global::Microsoft.CodeAnalysis.IOperation? value20) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                    private unsafe partial class Name1
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) => OpaqueStub.Value<bool>();
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value22) => OpaqueStub.Value<bool>();
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value23) => OpaqueStub.Value<bool>();
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value24) => OpaqueStub.Value<bool>();
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value25) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1250 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1250
            {
                public unsafe partial class Name12 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name10(
                    IInvocationOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    
                    if (value1.Instance is not null
                        && value2.Name2(value1.TargetMethod.ContainingType)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name5(value1.Arguments[0].Value) is ISymbol value7
                        && !SymbolEqualityComparer.Default.Equals(value6, value7))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Syntax.GetLocation(),
                            value5.Local.Name,
                            value6.Name,
                            value7.Name));
                        return;
                    }

                    
                    if (value1.Instance is not null
                        && value2.Name7(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value8
                        && value3.TryGetValue(value8.Local, out ISymbol? value9)
                        && value1.Arguments.Length >= 1   // <- MUST-FIRE here
                        && value2.Name8(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && !SymbolEqualityComparer.Default.Equals(value11, value9))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value9.Name));
                        return;
                    }

                    
                    IMethodSymbol value12 = value1.TargetMethod;
                    if (value12.Name is not ("…1" or "…2" or "…3" or "…4" or "…5" or "…6" or "…7"))
                    {
                        return;
                    }

                    IOperation? value13 = null;
                    IOperation? value14 = null;
                    if (value1.Instance is not null && value2.Name4(value1.Instance.Type))
                    {
                        value13 = value1.Instance;
                        if (value1.Arguments.Length >= 1 && value2.Name9(value1.Arguments[0].Parameter?.Type))
                        {
                            value14 = value1.Arguments[0].Value;
                        }
                    }
                    else if (value1.Instance is null
                        && value1.Arguments.Length >= 2
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && value2.Name9(value1.Arguments[1].Parameter?.Type))
                    {
                        value13 = value1.Arguments[0].Value;
                        value14 = value1.Arguments[1].Value;
                    }

                    if (value13 is not null
                        && value14 is not null
                        && Name3(value14) is ILocalReferenceOperation value15
                        && value3.TryGetValue(value15.Local, out ISymbol? value16)
                        && Name5(value13) is ISymbol value17
                        && !SymbolEqualityComparer.Default.Equals(value16, value17))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name6,
                            value14.Syntax.GetLocation(),
                            value15.Local.Name,
                            value16.Name,
                            value17.Name));
                    }
                }
            // END_CITED
                    private const string Name11 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name6 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name11,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value18) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value19) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name5(global::Microsoft.CodeAnalysis.IOperation? value20) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                    private unsafe partial class Name1
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value21) => OpaqueStub.Value<bool>();
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value22) => OpaqueStub.Value<bool>();
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value23) => OpaqueStub.Value<bool>();
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value24) => OpaqueStub.Value<bool>();
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value25) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1251 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1251
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name9(
                    IPropertyReferenceOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    if (value1.Instance is not null
                        && value2.Name2(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1   // <- MUST-FIRE here
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value7
                        && value3.TryGetValue(value7.Local, out ISymbol? value8)
                        && !SymbolEqualityComparer.Default.Equals(value8, value6))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value7.Local.Name,
                            value8.Name,
                            value6.Name));
                        return;
                    }

                    if (value1.Instance is null
                        || !value2.Name6(value1.Instance.Type)
                        || value1.Arguments.Length < 1
                        || !value2.Name7(value1.Arguments[0].Parameter?.Type))
                    {
                        return;
                    }

                    IOperation value9 = value1.Arguments[0].Value;
                    if (Name3(value9) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && Name8(value1.Instance) is ISymbol value12
                        && !SymbolEqualityComparer.Default.Equals(value11, value12))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value9.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value12.Name));
                    }
                }
            // END_CITED
                    private const string Name10 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name10,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value13) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value14) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.IOperation>();
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name8(global::Microsoft.CodeAnalysis.IOperation? value15) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.ISymbol?>();
                    private unsafe partial class Name1
                    {
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) => OpaqueStub.Value<bool>();
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value17) => OpaqueStub.Value<bool>();
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) => OpaqueStub.Value<bool>();
                        internal bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) => OpaqueStub.Value<bool>();
                    }
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
            }

            """";

        private const string Source1252 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1252
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                private static void Name9(
                    IPropertyReferenceOperation value1,
                    Name1 value2,
                    Dictionary<ILocalSymbol, ISymbol> value3,
                    OperationBlockAnalysisContext value4)
                {
                    if (value1.Instance is not null
                        && value2.Name2(value1.Instance.Type)
                        && Name3(value1.Instance) is ILocalReferenceOperation value5
                        && value3.TryGetValue(value5.Local, out ISymbol? value6)
                        && value1.Arguments.Length >= 1
                        && value2.Name4(value1.Arguments[0].Parameter?.Type)
                        && Name3(value1.Arguments[0].Value) is ILocalReferenceOperation value7
                        && value3.TryGetValue(value7.Local, out ISymbol? value8)
                        && !SymbolEqualityComparer.Default.Equals(value8, value6))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value1.Arguments[0].Value.Syntax.GetLocation(),
                            value7.Local.Name,
                            value8.Name,
                            value6.Name));
                        return;
                    }

                    if (value1.Instance is null
                        || !value2.Name6(value1.Instance.Type)
                        || value1.Arguments.Length < 1   // <- MUST-FIRE here
                        || !value2.Name7(value1.Arguments[0].Parameter?.Type))
                    {
                        return;
                    }

                    IOperation value9 = value1.Arguments[0].Value;
                    if (Name3(value9) is ILocalReferenceOperation value10
                        && value3.TryGetValue(value10.Local, out ISymbol? value11)
                        && Name8(value1.Instance) is ISymbol value12
                        && !SymbolEqualityComparer.Default.Equals(value11, value12))
                    {
                        value4.ReportDiagnostic(Diagnostic.Create(
                            Name5,
                            value9.Syntax.GetLocation(),
                            value10.Local.Name,
                            value11.Name,
                            value12.Name));
                    }
                }
            // END_CITED
                    private const string Name10 = "…";
                    private static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = new(
                    "…1",
                    "…2",
                    "…3",
                    Name10,
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true,
                    description: "…4",
                    helpLinkUri: "…5",
                    customTags: WellKnownDiagnosticTags.Telemetry);
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value13) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name3(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name8(global::Microsoft.CodeAnalysis.IOperation? value15) { return default!; }
                    private unsafe partial class Name1
                    {
                        internal bool Name4(global::Microsoft.CodeAnalysis.ITypeSymbol? value16) { return default!; }
                        internal bool Name2(global::Microsoft.CodeAnalysis.ITypeSymbol? value17) { return default!; }
                        internal bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value18) { return default!; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.ITypeSymbol? value19) { return default!; }
                    }
                }
            }

            """";

        private const string Source1253 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1253
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25) { }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26)
                    {
                        while (value26 is global::Microsoft.CodeAnalysis.Operations.IConversionOperation value33)
                        {
                            value26 = value33.Operand;
                        }
    
                        return value26;
                    }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) => value27 is null ? null : Name11(value27) switch
                    {
                        global::Microsoft.CodeAnalysis.Operations.ILocalReferenceOperation value28 => value28.Local,
                        global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation { Property.Name: "…20", Instance: { } value29 }
                            when value29.Type?.OriginalDefinition.SpecialType == global::Microsoft.CodeAnalysis.SpecialType.System_Nullable_T => Name2(value29),
                        global::Microsoft.CodeAnalysis.Operations.IParameterReferenceOperation value30 => value30.Parameter,
                        global::Microsoft.CodeAnalysis.Operations.IFieldReferenceOperation value31 => value31.Field,
                        global::Microsoft.CodeAnalysis.Operations.IPropertyReferenceOperation value32 => value32.Property,
                        _ => null
                    };
                    private unsafe partial class Name19
                    {
            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2   // <- MUST-FIRE here
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private readonly Name18.Name20 value4;
                        private readonly Name18.Name6 value7;
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29) { }
                    }
                    private unsafe partial class Name20
                    {
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                    }
                    private unsafe partial class Name21
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; }
                        internal bool Name16 { get; }
                    }
                    private unsafe partial class Name6
                    {
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) { return default!; }
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) { return default!; }
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32) { return default!; }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) { return default!; }
                    }
                }
            }

            """";

        private const string Source1254 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1254
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25)
                    {
                        if (value25 is null)
                        {
                            throw new ArgumentNullException(nameof(value25));
                        }

                        value25.EnableConcurrentExecution();
                        value25.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value25.RegisterCompilationStartAction(value53 =>
                        {
                            Name18.Name6 value54 = new(value53.Compilation);
                            if (!value54.Name82)
                            {
                                return;
                            }

                            value53.RegisterOperationBlockAction(value55 => Name56(value55, value54));
                        });
                    }
                    private static void Name56(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value56, Name18.Name6 value57)
                    {
                        foreach (IOperation value58 in value56.OperationBlocks)
                        {
                            ControlFlowGraph value59 = value56.GetControlFlowGraph(value58);
                            Name60(value59, value57);
                        }
                    }
                    private static void Name60(ControlFlowGraph value60, Name18.Name6 value61)
                    {
                        Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> value62 = Name150(value60, value61);
                        ImmutableArray<BasicBlock> value63 = value60.Blocks;
                        Name18.Name20?[] value64 = new Name18.Name20?[value63.Length];
                        value64[0] = new Name18.Name20();
                        Queue<int> value65 = new();
                        value65.Enqueue(0);
                        int value66 = value63.Length * 64;
                        while (value65.Count != 0 && value66-- > 0)
                        {
                            int value67 = value65.Dequeue();
                            Name18.Name20 value68 = value64[value67]!.Name53();
                            Name18.Name19 value69 = new(value61, value62, value68, null);
                            value69.Name57(value63[value67]);
                            foreach (ControlFlowBranch? value70 in new[] { value63[value67].FallThroughSuccessor, value63[value67].ConditionalSuccessor })
                            {
                                if (value70?.Destination is not BasicBlock value71)
                                {
                                    continue;
                                }

                                Name18.Name20 value72 = value68;
                                Name18.Name20? value73 = value64[value71.Ordinal];
                                Name18.Name20 value74 = value73 is null ? value72.Name53() : value73.Name54(value72);
                                if (value73 is null || !value74.Name55(value73))
                                {
                                    value64[value71.Ordinal] = value74;
                                    value65.Enqueue(value71.Ordinal);
                                }
                            }
                        }
                    }
                    private static bool Name153(IMethodSymbol value150) =>
            value150.Name.IndexOf("…2", StringComparison.Ordinal) >= 0;
                    private static Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> Name150(ControlFlowGraph value151, Name18.Name6 value152)
                    {
            Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> value153 = new(SymbolEqualityComparer.Default);
            foreach (IOperation value154 in value151.Blocks
                .SelectMany(value155 => value155.Operations)
                .SelectMany(value156 => value156.DescendantsAndSelf()))
            {
                if (value154 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value157 } value158
                    && value152.Name3(value157.Local.Type)
                    && Name11(value158.Value) is IInvocationOperation value159
                    && value152.Name151(value159.TargetMethod))
                {
                    value153[value157.Local] = (
                        value159.TargetMethod.IsStatic
                            ? value159.TargetMethod.ContainingType.GetMembers("…3").OfType<IPropertySymbol>().FirstOrDefault()
                            : Name2(value159.Instance),
                        Name153(value159.TargetMethod));
                }
                else if (value154 is IInvocationOperation value160
                    && value152.Name151(value160.TargetMethod))
                {
                    foreach (IArgumentOperation value161 in value160.Arguments)
                    {
                        if (value161.Parameter?.RefKind == RefKind.Out
                            && Name11(value161.Value) is ILocalReferenceOperation value162
                            && value152.Name3(value162.Local.Type))
                        {
                            value153[value162.Local] = (
                                Name2(value160.Instance),
                                Name153(value160.TargetMethod));
                        }
                    }
                }
                else if (value154 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value163 } value164
                    && value152.Name13(value163.Local.Type)
                    && Name11(value164.Value) is IObjectCreationOperation value165)
                {
                    foreach (IArgumentOperation value166 in value165.Arguments)
                    {
                        if (value152.Name152(value166.Parameter?.Type) && Name2(value166.Value) is ISymbol value167)
                        {
                            value153[value163.Local] = (value167, false);
                            break;
                        }
                    }
                }
            }

            return value153;
                    }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26)
                    {
                        while (value26 is IConversionOperation value75)
                        {
                            value26 = value75.Operand;
                        }

                        return value26;
                    }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) => value27 is null ? null : Name11(value27) switch
                    {
                        ILocalReferenceOperation value76 => value76.Local,
                        IPropertyReferenceOperation { Property.Name: "…1", Instance: { } value77 }
                            when value77.Type?.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T => Name2(value77),
                        IParameterReferenceOperation value78 => value78.Parameter,
                        IFieldReferenceOperation value79 => value79.Field,
                        IPropertyReferenceOperation value80 => value80.Property,
                        _ => null
                    };
                    private sealed unsafe partial class Name19(
                        Name18.Name6 value7,
                        global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Owner, bool Scoped)> value81,
                        Name18.Name20 value4,
                        global::System.Action<global::Microsoft.CodeAnalysis.SyntaxNode, string, string>? value82)
                    {
                        internal void Name57(BasicBlock value83)
                        {
                            foreach (IOperation value84 in value83.Operations)
                            {
                                Name58(value84);
                            }

                            if (value83.BranchValue is not null)
                            {
                                Name58(value83.BranchValue);
                            }
                        }

                        private void Name58(IOperation value85)
                        {
                            switch (value85)
                            {
                                case IInvocationOperation value86:
                                    if (value86.Instance is not null)
                                    {
                                        Name58(value86.Instance);
                                    }

                                    foreach (IArgumentOperation value87 in value86.Arguments)
                                    {
                                        Name58(value87);
                                    }

                                    Name17(value86);
                                    return;
                            }

                            foreach (IOperation value88 in value85.ChildOperations)
                            {
                                Name58(value88);
                            }
                        }

            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1   // <- MUST-FIRE here
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29)
                        {
                            foreach (ILocalSymbol value89 in value4.Name50.Keys.ToArray())
                            {
                                Name18.Name21 value90 = value4.Name50[value89];
                                if (value90.Name51 is null && value28(value90))
                                {
                                    value4.Name50[value89] = value90.Name52(value29);
                                }
                            }
                        }
                    }
                    private sealed unsafe partial class Name20
                    {
                        internal Name20()
                        {
                            Name50 = new(SymbolEqualityComparer.Default);
                            Name1 = [];
                        }

                        private Name20(Name20 value91)
                        {
                            Name50 = new(value91.Name50, SymbolEqualityComparer.Default);
                            Name1 = new(value91.Name1);
                        }

                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, Name18.Name21> Name50 { get; }
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                        internal Name20 Name53() => new(this);
                        internal Name20 Name54(Name20 value92)
                        {
                            Name20 value93 = Name53();
                            foreach (KeyValuePair<CaptureId, ISymbol> value94 in value92.Name1)
                            {
                                value93.Name1[value94.Key] = value94.Value;
                            }

                            foreach (KeyValuePair<ILocalSymbol, Name18.Name21> value95 in value92.Name50)
                            {
                                if (!value93.Name50.TryGetValue(value95.Key, out Name18.Name21? value96) || (value96.Name51 is null && value95.Value.Name51 is not null))
                                {
                                    value93.Name50[value95.Key] = value95.Value;
                                }
                            }

                            return value93;
                        }

                        internal bool Name55(Name20 value97) =>
                            Name50.Count == value97.Name50.Count
                            && Name50.All(value98 => value97.Name50.TryGetValue(value98.Key, out Name18.Name21? value99) && value99.Name56(value98.Value));
                    }
                    private sealed unsafe partial class Name21(ISymbol? value100, ISymbol? value101, bool value102, string? value103)
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; } = value100;
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; } = value101;
                        internal bool Name16 { get; } = value102;
                        internal string? Name51 { get; } = value103;
                        internal Name21 Name52(string value104) => new(Name5, Name15, Name16, value104);
                        internal bool Name56(Name21 value105) =>
                            SymbolEqualityComparer.Default.Equals(Name5, value105.Name5)
                            && SymbolEqualityComparer.Default.Equals(Name15, value105.Name15)
                            && Name16 == value105.Name16
                            && string.Equals(Name51, value105.Name51, StringComparison.Ordinal);
                    }
                    private sealed unsafe partial class Name6
                    {
                        private const string Name61 = "…29";
                        private readonly INamedTypeSymbol? value110;
                        private readonly INamedTypeSymbol? value111;
                        private readonly INamedTypeSymbol? value112;
                        private readonly INamedTypeSymbol? value113;
                        private readonly INamedTypeSymbol? value114;
                        private readonly INamedTypeSymbol? value115;
                        private readonly INamedTypeSymbol? value116;
                        private readonly INamedTypeSymbol? value117;
                        private readonly INamedTypeSymbol? value118;
                        private readonly INamedTypeSymbol? value119;
                        private readonly INamedTypeSymbol? value120;
                        private readonly INamedTypeSymbol? value121;
                        private readonly INamedTypeSymbol? value122;
                        private readonly INamedTypeSymbol? value123;
                        private readonly INamedTypeSymbol? value124;
                        private readonly INamedTypeSymbol? value125;

                        internal Name6(Compilation value106)
                        {
                            value110 = value106.GetTypeByMetadataName(Name61 + "…30");
                            IAssemblySymbol? value107 = value110?.ContainingAssembly;
                            if (value107 is null)
                            {
                                return;
                            }

                            value111 = value107.GetTypeByMetadataName(Name61 + "…31");
                            value112 = value107.GetTypeByMetadataName(Name61 + "…32");
                            value113 = value107.GetTypeByMetadataName(Name61 + "…33");
                            value114 = value107.GetTypeByMetadataName(Name61 + "…34");
                            value115 = value107.GetTypeByMetadataName(Name61 + "…35");
                            value116 = value107.GetTypeByMetadataName(Name61 + "…36");
                            value117 = value107.GetTypeByMetadataName(Name61 + "…37");
                            value118 = value107.GetTypeByMetadataName(Name61 + "…38");
                            value119 = value107.GetTypeByMetadataName(Name61 + "…39");
                            value120 = value107.GetTypeByMetadataName(Name61 + "…40");
                            value121 = value107.GetTypeByMetadataName(Name61 + "…41");
                            value122 = value107.GetTypeByMetadataName(Name61 + "…42");
                            value123 = value107.GetTypeByMetadataName(Name61 + "…43");
                            value124 = value107.GetTypeByMetadataName(Name61 + "…44");
                            value125 = value107.GetTypeByMetadataName(Name61 + "…45");
                        }

                        internal bool Name82 => value110 is not null;
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) => Name62(value30, value118);
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) => Name62(value31, value120) || Name62(value31, value121);
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32)
                        {
                            IMethodSymbol value108 = value32.ReducedFrom ?? value32;
                            if (value108.ContainingType is not INamedTypeSymbol value109)
                            {
                                return false;
                            }

                            foreach (AttributeData value140 in value109.GetAttributes())
                            {
                                if (string.Equals(value140.AttributeClass?.ToDisplayString(), "…46", StringComparison.Ordinal)
                                    && value140.ConstructorArguments.Length >= 1
                                    && string.Equals(value140.ConstructorArguments[0].Value as string, "…47", StringComparison.Ordinal))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) => Name62(value33, value123);
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) => Name62(value34, value124);
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) => Name62(value35, value125);
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) =>
                            Name62(value36, value110) || Name62(value36, value111) || Name62(value36, value112) || Name62(value36, value113) || Name62(value36, value116);
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) =>
                            Name62(value37, value114) || Name62(value37, value115) || Name62(value37, value117) || Name62(value37, value122);
                        internal bool Name152(ITypeSymbol? value170) => Name62(value170, value118) || Name62(value170, value114) || Name62(value170, value115);
            internal bool Name151(IMethodSymbol value171) =>
                value171.Name is "…4" or "…5" or "…6" or "…7" or "…8" or "…9" or "…10"
                    or "…11" or "…12" or "…13" or "…14" or "…15" or "…16" or "…17" or "…18"
                && Name3(value171.ReturnType is INamedTypeSymbol { SpecialType: SpecialType.System_Boolean }
                    ? value171.Parameters.LastOrDefault(value172 => value172.RefKind == RefKind.Out && Name3(value172.Type))?.Type
                    : value171.ReturnType);
            private static bool Name62(ITypeSymbol? value141, INamedTypeSymbol? value142) =>
                            value142 is not null
                            && value141 is INamedTypeSymbol value143
                            && SymbolEqualityComparer.Default.Equals(value143.OriginalDefinition, value142);
                    }
                }
            }

            """";

        private const string Source1255 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1255
            {
                public unsafe partial class Name18 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value25)
                    {
                        if (value25 is null)
                        {
                            throw new ArgumentNullException(nameof(value25));
                        }

                        value25.EnableConcurrentExecution();
                        value25.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value25.RegisterCompilationStartAction(value53 =>
                        {
                            Name18.Name6 value54 = new(value53.Compilation);
                            if (!value54.Name82)
                            {
                                return;
                            }

                            value53.RegisterOperationBlockAction(value55 => Name56(value55, value54));
                        });
                    }
                    private static void Name56(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value56, Name18.Name6 value57)
                    {
                        foreach (IOperation value58 in value56.OperationBlocks)
                        {
                            ControlFlowGraph value59 = value56.GetControlFlowGraph(value58);
                            Name60(value59, value57);
                        }
                    }
                    private static void Name60(ControlFlowGraph value60, Name18.Name6 value61)
                    {
                        Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> value62 = Name150(value60, value61);
                        ImmutableArray<BasicBlock> value63 = value60.Blocks;
                        Name18.Name20?[] value64 = new Name18.Name20?[value63.Length];
                        value64[0] = new Name18.Name20();
                        Queue<int> value65 = new();
                        value65.Enqueue(0);
                        int value66 = value63.Length * 64;
                        while (value65.Count != 0 && value66-- > 0)
                        {
                            int value67 = value65.Dequeue();
                            Name18.Name20 value68 = value64[value67]!.Name53();
                            Name18.Name19 value69 = new(value61, value62, value68, null);
                            value69.Name57(value63[value67]);
                            foreach (ControlFlowBranch? value70 in new[] { value63[value67].FallThroughSuccessor, value63[value67].ConditionalSuccessor })
                            {
                                if (value70?.Destination is not BasicBlock value71)
                                {
                                    continue;
                                }

                                Name18.Name20 value72 = value68;
                                Name18.Name20? value73 = value64[value71.Ordinal];
                                Name18.Name20 value74 = value73 is null ? value72.Name53() : value73.Name54(value72);
                                if (value73 is null || !value74.Name55(value73))
                                {
                                    value64[value71.Ordinal] = value74;
                                    value65.Enqueue(value71.Ordinal);
                                }
                            }
                        }
                    }
                    private static bool Name153(IMethodSymbol value150) =>
            value150.Name.IndexOf("…2", StringComparison.Ordinal) >= 0;
                    private static Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> Name150(ControlFlowGraph value151, Name18.Name6 value152)
                    {
            Dictionary<ISymbol, (ISymbol? Owner, bool Scoped)> value153 = new(SymbolEqualityComparer.Default);
            foreach (IOperation value154 in value151.Blocks
                .SelectMany(value155 => value155.Operations)
                .SelectMany(value156 => value156.DescendantsAndSelf()))
            {
                if (value154 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value157 } value158
                    && value152.Name3(value157.Local.Type)
                    && Name11(value158.Value) is IInvocationOperation value159
                    && value152.Name151(value159.TargetMethod))
                {
                    value153[value157.Local] = (
                        value159.TargetMethod.IsStatic
                            ? value159.TargetMethod.ContainingType.GetMembers("…3").OfType<IPropertySymbol>().FirstOrDefault()
                            : Name2(value159.Instance),
                        Name153(value159.TargetMethod));
                }
                else if (value154 is IInvocationOperation value160
                    && value152.Name151(value160.TargetMethod))
                {
                    foreach (IArgumentOperation value161 in value160.Arguments)
                    {
                        if (value161.Parameter?.RefKind == RefKind.Out
                            && Name11(value161.Value) is ILocalReferenceOperation value162
                            && value152.Name3(value162.Local.Type))
                        {
                            value153[value162.Local] = (
                                Name2(value160.Instance),
                                Name153(value160.TargetMethod));
                        }
                    }
                }
                else if (value154 is ISimpleAssignmentOperation { Target: ILocalReferenceOperation value163 } value164
                    && value152.Name13(value163.Local.Type)
                    && Name11(value164.Value) is IObjectCreationOperation value165)
                {
                    foreach (IArgumentOperation value166 in value165.Arguments)
                    {
                        if (value152.Name152(value166.Parameter?.Type) && Name2(value166.Value) is ISymbol value167)
                        {
                            value153[value163.Local] = (value167, false);
                            break;
                        }
                    }
                }
            }

            return value153;
                    }
                    private static global::Microsoft.CodeAnalysis.IOperation Name11(global::Microsoft.CodeAnalysis.IOperation value26)
                    {
                        while (value26 is IConversionOperation value75)
                        {
                            value26 = value75.Operand;
                        }

                        return value26;
                    }
                    private static global::Microsoft.CodeAnalysis.ISymbol? Name2(global::Microsoft.CodeAnalysis.IOperation? value27) => value27 is null ? null : Name11(value27) switch
                    {
                        ILocalReferenceOperation value76 => value76.Local,
                        IPropertyReferenceOperation { Property.Name: "…1", Instance: { } value77 }
                            when value77.Type?.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T => Name2(value77),
                        IParameterReferenceOperation value78 => value78.Parameter,
                        IFieldReferenceOperation value79 => value79.Field,
                        IPropertyReferenceOperation value80 => value80.Property,
                        _ => null
                    };
                    private sealed unsafe partial class Name19(
                        Name18.Name6 value7,
                        global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, (global::Microsoft.CodeAnalysis.ISymbol? Owner, bool Scoped)> value81,
                        Name18.Name20 value4,
                        global::System.Action<global::Microsoft.CodeAnalysis.SyntaxNode, string, string>? value82)
                    {
                        internal void Name57(BasicBlock value83)
                        {
                            foreach (IOperation value84 in value83.Operations)
                            {
                                Name58(value84);
                            }

                            if (value83.BranchValue is not null)
                            {
                                Name58(value83.BranchValue);
                            }
                        }

                        private void Name58(IOperation value85)
                        {
                            switch (value85)
                            {
                                case IInvocationOperation value86:
                                    if (value86.Instance is not null)
                                    {
                                        Name58(value86.Instance);
                                    }

                                    foreach (IArgumentOperation value87 in value86.Arguments)
                                    {
                                        Name58(value87);
                                    }

                                    Name17(value86);
                                    return;
                            }

                            foreach (IOperation value88 in value85.ChildOperations)
                            {
                                Name58(value88);
                            }
                        }

            // BEGIN_CITED
                    private void Name17(IInvocationOperation value1)
                    {
                        string value2 = value1.TargetMethod.Name;
                        ISymbol? value6 = value1.Instance is IFlowCaptureReferenceOperation value3
                            && value4.Name1.TryGetValue(value3.Id, out ISymbol? value5)
                                ? value5
                                : Name2(value1.Instance);
                        if (string.Equals(value2, "…1", StringComparison.Ordinal)
                            && value1.Instance is null
                            && value7.Name3(value1.TargetMethod.ContainingType))
                        {
                            foreach (IArgumentOperation value8 in value1.Arguments)
                            {
                                if (value8.Parameter?.RefKind == RefKind.Ref && Name2(value8.Value) is ISymbol value9)
                                {
                                    Name4(value10 => SymbolEqualityComparer.Default.Equals(value10.Name5, value9), value9.Name + "…2");
                                }
                            }

                            return;
                        }

                        if (value2 is "…3" or "…4")
                        {
                            if (value1.Instance is null
                                && Name6.Name7(value1.TargetMethod)
                                && value1.Arguments.Length >= 2
                                && Name2(value1.Arguments[1].Value) is ISymbol value11)
                            {
                                Name4(value12 => SymbolEqualityComparer.Default.Equals(value12.Name5, value11), value11.Name + "…5");
                                return;
                            }

                            if (value1.Instance is not null)
                            {
                                if (value7.Name8(value1.TargetMethod.ContainingType)
                                    && value1.Arguments.Length >= 1
                                    && Name2(value1.Arguments[0].Value) is ISymbol value13)
                                {
                                    Name4(value14 => SymbolEqualityComparer.Default.Equals(value14.Name5, value13), value13.Name + "…6");
                                    return;
                                }

                                if (value7.Name9(value1.TargetMethod.ContainingType) && value6 is not null)
                                {
                                    Name4(value15 => SymbolEqualityComparer.Default.Equals(value15.Name5, value6), value6.Name + "…7");
                                    return;
                                }
                            }
                        }

                        if (value1.Instance is null
                            && value7.Name10(value1.TargetMethod.ContainingType)
                            && value2 is "…8" or "…9" or "…10" or "…11"
                            && value1.Arguments.Length >= 1   // <- MUST-FIRE here
                            && Name2(value1.Arguments[0].Value) is ISymbol value16)
                        {
                            Name4(value17 => SymbolEqualityComparer.Default.Equals(value17.Name5, value16), value16.Name + "…12" + value2 + "…13");
                            return;
                        }

                        if (value6 is null)
                        {
                            return;
                        }

                        
                        bool value18 = value1.Instance is IFlowCaptureReferenceOperation;
                        ITypeSymbol? value19 = value1.Instance is null ? null : Name11(value1.Instance).Type;
                        if (string.Equals(value2, "…14", StringComparison.Ordinal)
                            && (value18
                                || value7.Name3(value1.TargetMethod.ContainingType)
                                || value7.Name8(value1.TargetMethod.ContainingType)
                                || value7.Name12(value1.TargetMethod.ContainingType)
                                || value7.Name13(value1.TargetMethod.ContainingType)
                                || value7.Name14(value1.TargetMethod.ContainingType)
                                || value7.Name3(value19)
                                || value7.Name8(value19)
                                || value7.Name12(value19)
                                || value7.Name13(value19)
                                || value7.Name14(value19)))
                        {
                            Name4(
                                value20 => SymbolEqualityComparer.Default.Equals(value20.Name5, value6)
                                    || SymbolEqualityComparer.Default.Equals(value20.Name15, value6),
                                value6.Name + "…15");
                        }
                        else if ((value7.Name14(value1.TargetMethod.ContainingType) || value7.Name14(value19))
                            && value2 is "…16" or "…17")
                        {
                            Name4(value21 => SymbolEqualityComparer.Default.Equals(value21.Name5, value6), value6.Name + "…18" + value2 + "…19");
                        }
                        else if ((value7.Name13(value1.TargetMethod.ContainingType) || value7.Name13(value19))
                            && value2 is "…20" or "…21" or "…22" or "…23" or "…24" or "…25")
                        {
                            Name4(value22 => SymbolEqualityComparer.Default.Equals(value22.Name5, value6), value6.Name + "…26" + value2 + "…27");
                        }
                        else if (value7.Name8(value1.TargetMethod.ContainingType)
                            && value2 is "…28" or "…29" or "…30")
                        {
                            
                        }
                        else if (value7.Name12(value1.TargetMethod.ContainingType))
                        {
                            if (value2 is "…31" or "…32")
                            {
                                Name4(value23 => SymbolEqualityComparer.Default.Equals(value23.Name15, value6), value6.Name + "…33" + value2 + "…34");
                            }
                            else if (string.Equals(value2, "…35", StringComparison.Ordinal))
                            {
                                Name4(value24 => value24.Name16 && SymbolEqualityComparer.Default.Equals(value24.Name15, value6), value6.Name + "…36");
                            }
                        }
                    }
            // END_CITED
                        private void Name4(global::System.Func<Name18.Name21, bool> value28, string value29)
                        {
                            foreach (ILocalSymbol value89 in value4.Name50.Keys.ToArray())
                            {
                                Name18.Name21 value90 = value4.Name50[value89];
                                if (value90.Name51 is null && value28(value90))
                                {
                                    value4.Name50[value89] = value90.Name52(value29);
                                }
                            }
                        }
                    }
                    private sealed unsafe partial class Name20
                    {
                        internal Name20()
                        {
                            Name50 = new(SymbolEqualityComparer.Default);
                            Name1 = [];
                        }

                        private Name20(Name20 value91)
                        {
                            Name50 = new(value91.Name50, SymbolEqualityComparer.Default);
                            Name1 = new(value91.Name1);
                        }

                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ILocalSymbol, Name18.Name21> Name50 { get; }
                        internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name1 { get; }
                        internal Name20 Name53() => new(this);
                        internal Name20 Name54(Name20 value92)
                        {
                            Name20 value93 = Name53();
                            foreach (KeyValuePair<CaptureId, ISymbol> value94 in value92.Name1)
                            {
                                value93.Name1[value94.Key] = value94.Value;
                            }

                            foreach (KeyValuePair<ILocalSymbol, Name18.Name21> value95 in value92.Name50)
                            {
                                if (!value93.Name50.TryGetValue(value95.Key, out Name18.Name21? value96) || (value96.Name51 is null && value95.Value.Name51 is not null))
                                {
                                    value93.Name50[value95.Key] = value95.Value;
                                }
                            }

                            return value93;
                        }

                        internal bool Name55(Name20 value97) =>
                            Name50.Count == value97.Name50.Count
                            && Name50.All(value98 => value97.Name50.TryGetValue(value98.Key, out Name18.Name21? value99) && value99.Name56(value98.Value));
                    }
                    private sealed unsafe partial class Name21(ISymbol? value100, ISymbol? value101, bool value102, string? value103)
                    {
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; } = value100;
                        internal global::Microsoft.CodeAnalysis.ISymbol? Name15 { get; } = value101;
                        internal bool Name16 { get; } = value102;
                        internal string? Name51 { get; } = value103;
                        internal Name21 Name52(string value104) => new(Name5, Name15, Name16, value104);
                        internal bool Name56(Name21 value105) =>
                            SymbolEqualityComparer.Default.Equals(Name5, value105.Name5)
                            && SymbolEqualityComparer.Default.Equals(Name15, value105.Name15)
                            && Name16 == value105.Name16
                            && string.Equals(Name51, value105.Name51, StringComparison.Ordinal);
                    }
                    private sealed unsafe partial class Name6
                    {
                        private const string Name61 = "…29";
                        private readonly INamedTypeSymbol? value110;
                        private readonly INamedTypeSymbol? value111;
                        private readonly INamedTypeSymbol? value112;
                        private readonly INamedTypeSymbol? value113;
                        private readonly INamedTypeSymbol? value114;
                        private readonly INamedTypeSymbol? value115;
                        private readonly INamedTypeSymbol? value116;
                        private readonly INamedTypeSymbol? value117;
                        private readonly INamedTypeSymbol? value118;
                        private readonly INamedTypeSymbol? value119;
                        private readonly INamedTypeSymbol? value120;
                        private readonly INamedTypeSymbol? value121;
                        private readonly INamedTypeSymbol? value122;
                        private readonly INamedTypeSymbol? value123;
                        private readonly INamedTypeSymbol? value124;
                        private readonly INamedTypeSymbol? value125;

                        internal Name6(Compilation value106)
                        {
                            value110 = value106.GetTypeByMetadataName(Name61 + "…30");
                            IAssemblySymbol? value107 = value110?.ContainingAssembly;
                            if (value107 is null)
                            {
                                return;
                            }

                            value111 = value107.GetTypeByMetadataName(Name61 + "…31");
                            value112 = value107.GetTypeByMetadataName(Name61 + "…32");
                            value113 = value107.GetTypeByMetadataName(Name61 + "…33");
                            value114 = value107.GetTypeByMetadataName(Name61 + "…34");
                            value115 = value107.GetTypeByMetadataName(Name61 + "…35");
                            value116 = value107.GetTypeByMetadataName(Name61 + "…36");
                            value117 = value107.GetTypeByMetadataName(Name61 + "…37");
                            value118 = value107.GetTypeByMetadataName(Name61 + "…38");
                            value119 = value107.GetTypeByMetadataName(Name61 + "…39");
                            value120 = value107.GetTypeByMetadataName(Name61 + "…40");
                            value121 = value107.GetTypeByMetadataName(Name61 + "…41");
                            value122 = value107.GetTypeByMetadataName(Name61 + "…42");
                            value123 = value107.GetTypeByMetadataName(Name61 + "…43");
                            value124 = value107.GetTypeByMetadataName(Name61 + "…44");
                            value125 = value107.GetTypeByMetadataName(Name61 + "…45");
                        }

                        internal bool Name82 => value110 is not null;
                        internal bool Name8(global::Microsoft.CodeAnalysis.ITypeSymbol? value30) => Name62(value30, value118);
                        internal bool Name9(global::Microsoft.CodeAnalysis.ITypeSymbol? value31) => Name62(value31, value120) || Name62(value31, value121);
                        internal static bool Name7(global::Microsoft.CodeAnalysis.IMethodSymbol value32)
                        {
                            IMethodSymbol value108 = value32.ReducedFrom ?? value32;
                            if (value108.ContainingType is not INamedTypeSymbol value109)
                            {
                                return false;
                            }

                            foreach (AttributeData value140 in value109.GetAttributes())
                            {
                                if (string.Equals(value140.AttributeClass?.ToDisplayString(), "…46", StringComparison.Ordinal)
                                    && value140.ConstructorArguments.Length >= 1
                                    && string.Equals(value140.ConstructorArguments[0].Value as string, "…47", StringComparison.Ordinal))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }
                        internal bool Name13(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) => Name62(value33, value123);
                        internal bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) => Name62(value34, value124);
                        internal bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) => Name62(value35, value125);
                        internal bool Name3(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) =>
                            Name62(value36, value110) || Name62(value36, value111) || Name62(value36, value112) || Name62(value36, value113) || Name62(value36, value116);
                        internal bool Name12(global::Microsoft.CodeAnalysis.ITypeSymbol? value37) =>
                            Name62(value37, value114) || Name62(value37, value115) || Name62(value37, value117) || Name62(value37, value122);
                        internal bool Name152(ITypeSymbol? value170) => Name62(value170, value118) || Name62(value170, value114) || Name62(value170, value115);
            internal bool Name151(IMethodSymbol value171) =>
                value171.Name is "…4" or "…5" or "…6" or "…7" or "…8" or "…9" or "…10"
                    or "…11" or "…12" or "…13" or "…14" or "…15" or "…16" or "…17" or "…18"
                && Name3(value171.ReturnType is INamedTypeSymbol { SpecialType: SpecialType.System_Boolean }
                    ? value171.Parameters.LastOrDefault(value172 => value172.RefKind == RefKind.Out && Name3(value172.Type))?.Type
                    : value171.ReturnType);
            private static bool Name62(ITypeSymbol? value141, INamedTypeSymbol? value142) =>
                            value142 is not null
                            && value141 is INamedTypeSymbol value143
                            && SymbolEqualityComparer.Default.Equals(value143.OriginalDefinition, value142);
                    }
                }
            }

            """";

        private const string Source1256 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1256
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static long Name1(scoped ReadOnlySpan<byte> value1)
                {
                    long value2 = 0;
                    foreach (ref readonly byte value3 in value1)
                    {
                        if (value3 != 7) throw new InvalidDataException("…1");   // <- MUST-NOT-FIRE here
                        value2 += value3;
                    }
                    return value2;
                }
            // END_CITED
                }
            }

            """";

        private const string Source1257 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1257
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static long Name4(ReadOnlySpan<byte> value1, ReadOnlySpan<int> value2, ReadOnlySpan<long> value3)
                {
                    if (value1.Length != Name1 || value2.Length != Name2 || value3.Length != Name3)
                        throw new InvalidDataException("…1");
                    long value4 = 0;
                    foreach (ref readonly byte value5 in value1) { if (value5 != 3) throw new InvalidDataException("…2"); value4 += value5; }   // <- MUST-NOT-FIRE here
                    foreach (ref readonly int value6 in value2) { if (value6 != 7) throw new InvalidDataException("…3"); value4 += value6; }
                    foreach (ref readonly long value7 in value3) { if (value7 != 11) throw new InvalidDataException("…4"); value4 += value7; }
                    return value4;
                }
            // END_CITED
                    internal const int Name1 = 1024;
                    internal const int Name2 = 64;
                    internal const int Name3 = 128;
                }
            }

            """";

        private const string Source1258 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1258
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static long Name4(ReadOnlySpan<byte> value1, ReadOnlySpan<int> value2, ReadOnlySpan<long> value3)
                {
                    if (value1.Length != Name1 || value2.Length != Name2 || value3.Length != Name3)
                        throw new InvalidDataException("…1");
                    long value4 = 0;
                    foreach (ref readonly byte value5 in value1) { if (value5 != 3) throw new InvalidDataException("…2"); value4 += value5; }
                    foreach (ref readonly int value6 in value2) { if (value6 != 7) throw new InvalidDataException("…3"); value4 += value6; }   // <- MUST-NOT-FIRE here
                    foreach (ref readonly long value7 in value3) { if (value7 != 11) throw new InvalidDataException("…4"); value4 += value7; }
                    return value4;
                }
            // END_CITED
                    internal const int Name1 = 1024;
                    internal const int Name2 = 64;
                    internal const int Name3 = 128;
                }
            }

            """";

        private const string Source1259 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1259
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static long Name4(ReadOnlySpan<byte> value1, ReadOnlySpan<int> value2, ReadOnlySpan<long> value3)
                {
                    if (value1.Length != Name1 || value2.Length != Name2 || value3.Length != Name3)
                        throw new InvalidDataException("…1");
                    long value4 = 0;
                    foreach (ref readonly byte value5 in value1) { if (value5 != 3) throw new InvalidDataException("…2"); value4 += value5; }
                    foreach (ref readonly int value6 in value2) { if (value6 != 7) throw new InvalidDataException("…3"); value4 += value6; }
                    foreach (ref readonly long value7 in value3) { if (value7 != 11) throw new InvalidDataException("…4"); value4 += value7; }   // <- MUST-NOT-FIRE here
                    return value4;
                }
            // END_CITED
                    internal const int Name1 = 1024;
                    internal const int Name2 = 64;
                    internal const int Name3 = 128;
                }
            }

            """";

        private const string Source1260 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1260
            {
                internal static unsafe partial class Name2
                {
                    internal unsafe partial class Name3 : global::System.IDisposable
                    {
            // BEGIN_CITED
                    private static void Name1(
                        ReadOnlySpan<short> value1,
                        int value2,
                        byte[] value3)
                    {
                        Span<byte> value4 = value3.AsSpan(
                            value2 * SHA256.HashSizeInBytes,
                            SHA256.HashSizeInBytes);   // <- MUST-NOT-FIRE here
                        SHA256.HashData(
                            MemoryMarshal.AsBytes(value1),
                            value4);
                    }
            // END_CITED
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1261 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1261
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                private const byte Name1 = 7;   // <- MUST-FIRE here (Corrected 2026-12-21, Overwatch e83504740: moved from const-only use to declaration)
                internal static long Name2(scoped ReadOnlySpan<byte> value1)
                {
                    long value2 = 0;
                    foreach (ref readonly byte value3 in value1)
                    {
                        if (value3 != Name1) throw new InvalidDataException("…1");   // Corrected 2026-12-21 (Overwatch e83504740): MUST-FIRE moved to const declaration.
                        value2 += value3;
                    }
                    return value2;
                }
            // END_CITED
                    internal static bool Name4(long value4, long value5) => value4 == Name1 * value5;
                }
            }

            """";

        private const string Source1262 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1262
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static int Name17(string[] value1)
                {
                    int value2 = Name1;
                    int value3 = Name2;
                    bool value4 = false;
                    int? value5 = null;
                    int? value6 = null;
                    string? value7 = null;
                    for (int value8 = 1; value8 < value1.Length; value8++)
                    {
                        if (string.Equals(value1[value8], "…1", StringComparison.Ordinal))
                        {
                            value4 = true;
                        }
                        else if (string.Equals(value1[value8], "…2", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value2 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…3", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value3 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…4", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value5 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…5", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value6 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…6", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value7 = value1[++value8];
                        }
                    }

                    if (value4)
                    {
                        return Name3(value3, value5, value6, value7);
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…7{Name4}…8{value2}…9{value3}…10{Name5.Name6}…11"));
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…12{DateTimeOffset.UtcNow:O}…13{Name7()}…14"));

                    Name8<int> value9 = Name8<int>.Name9;

                    
                    
                    
                    Name10(value9, Math.Min(value2, 128), value10: 1);
                    Thread.Sleep(150);   // <- MUST-FIRE here
                    Name10(value9, Math.Min(value2, 128), value10: 35);
                    Thread.Sleep(250);
                    Name10(value9, Math.Min(value2, 256), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 512), value10: 40);
                    Thread.Sleep(350);
                    Name10(value9, Math.Min(value2, 20_000), value10: 1);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    
                    double[] value11 = new double[Name11.Length * value3 * Name12];
                    double[] value12 = new double[Name11.Length * value3 * Name12];
                    long value13 = 0;

                    for (int value14 = 0; value14 < value3; value14++)
                    {
                        string value15 = Name7();
                        for (int value16 = 0; value16 < Name12; value16++)
                        {
                            int value17 = (value14 + value16) % Name11.Length;
                            for (int value18 = 0; value18 < Name11.Length; value18++)
                            {
                                int value19 = (value17 + value18) % Name11.Length;
                                (double value20, double value21, long value22) = Name13(value19, value16, value2, value9);
                                int value23 = ((value19 * value3 + value14) * Name12) + value16;
                                value12[value23] = value20;
                                value11[value23] = value21;
                                if (value19 != 3 && value19 != 5)
                                {
                                    value13 += value22;
                                }
                            }
                        }

                        string value24 = Name7();
                        double value25 = Name14(value11, value3, 0, value14);
                        double value26 = Name14(value11, value3, 1, value14);
                        double value27 = Name14(value11, value3, 2, value14);
                        double value28 = Name14(value11, value3, 3, value14);
                        double value29 = Name14(value11, value3, 4, value14);
                        double value30 = Name14(value11, value3, 5, value14);
                        double value31 = Name14(value12, value3, 0, value14);
                        double value32 = Name14(value12, value3, 1, value14);
                        double value33 = Name14(value12, value3, 2, value14);
                        double value34 = Name14(value12, value3, 3, value14);
                        double value35 = Name14(value12, value3, 4, value14);
                        double value36 = Name14(value12, value3, 5, value14);

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…15{value14 + 1}…16{value25:F3}…17{value26:F3}…18{value27:F3}…19{value28:F3}…20{value29:F3}…21{value30:F3}…22"
                            + $"…23{value25 / value28:F4}…24{value26 / value28:F4}…25{value27 / value28:F4}…26{value29 / value30:F4}…27"
                            + $"…28{value31:F3}…29{value32:F3}…30{value33:F3}…31{value34:F3}…32{value35:F3}…33{value36:F3}…34"
                            + $"…35{value15}…36{value24}…37"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…38");
                    for (int value37 = 0; value37 < Name11.Length; value37++)
                    {
                        double[] value38 = new double[Name12];
                        for (int value39 = 0; value39 < Name12; value39++)
                        {
                            double[] value40 = new double[value3];
                            for (int value41 = 0; value41 < value3; value41++)
                            {
                                value40[value41] = value11[((value37 * value3 + value41) * Name12) + value39];
                            }

                            value38[value39] = Name15(value40);
                        }

                        double value42 = value38.Average();
                        double value43 = value38.Min();
                        double value44 = value38.Max();
                        string value46 = string.Join("…39", value38.Select(static value45 => value45.ToString("…40", CultureInfo.InvariantCulture)));
                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…41{Name11[value37],-16}…42{value42:F3}…43{value43:F3}…44{value44:F3}…45{value44 - value43:F3}…46{value46}…47"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…48");
                    bool value47 = Name16(value11, value3, "…49");
                    Console.WriteLine();
                    Console.WriteLine("…50");
                    bool value48 = Name16(value12, value3, "…51");

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…52{value13}"));
                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…53{DateTimeOffset.UtcNow:O}…54{value47}…55{value48}"));
                    return 0;
                }
            // END_CITED
                    private const int Name4 = 64;
                    private const int Name1 = 2000000;
                    private const int Name2 = 9;
                    private const int Name12 = 8;
                    private static readonly string[] Name11 = default!;
                        private static bool Name16(double[] value49, int value50, string value51)
                {
                    bool value52 = true;
                    ReadOnlySpan<(int Name18, int Name19)> value53 =
                    [
                        (0, 3),
                        (1, 3),
                        (2, 3),
                        (4, 5)
                    ];
                    foreach ((int value54, int value55) in value53)
                    {
                        double[] value56 = new double[value50];
                        double[] value57 = new double[value50];
                        double[] value58 = new double[value50];
                        double[] value59 = new double[value50];
                        for (int value60 = 0; value60 < value50; value60++)
                        {
                            value56[value60] = Name14(value49, value50, value54, value60);
                            value57[value60] = Name14(value49, value50, value55, value60);
                            value58[value60] = value57[value60] - value56[value60];
                            value59[value60] = value56[value60] / value57[value60];
                        }

                        double value61 = Name20(value56);
                        double value62 = Name20(value58);
                        double value63 = value56.Max() - value56.Min();
                        double value64 = Name15(value58);
                        double value65 = value58.Min();
                        double value66 = Name15(value59);
                        bool value67 = value65 > 0;
                        bool value68 = value64 > 2.0 * Math.Max(value61, value62);
                        bool value69 = value65 > 2.0 * value63;
                        if ((value54 == 0 || value54 == 1 || value54 == 2) && (!value67 || !value68))
                        {
                            value52 = false;
                        }

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"{value51}…1{Name11[value54],-18}…2{Name11[value55],-16}…3{Name15(value56):F3}…4{value56.Min():F3}…5"
                            + $"…6{Name15(value57):F3}…7{value66:F4}…8{value64:F3}…9{value65:F3}…10"
                            + $"…11{value61:F3}…12{value62:F3}…13{value63:F3}…14{value67}…15"
                            + $"…16{value68}…17{value69}"));
                    }

                    return value52;
                }
                    private static void Name10(Name8<int> value70, int value71, int value10) { }
                    private static (double Name22, double Name23, long Name24) Name13(int value72, int value73, int value74, Name8<int> value75) { return default!; }
                    private static double Name14(double[] value76, int value77, int value78, int value79) { return default!; }
                    private static double Name15(global::System.ReadOnlySpan<double> value80) { return default!; }
                    private static double Name20(global::System.ReadOnlySpan<double> value81) { return default!; }
                    private static string Name7() { return default!; }
                    private static int Name3(int value82, int? value83, int? value84, string? value85) { return default!; }
                }
                public static unsafe partial class Name5
                {
                    public static bool Name6 { get; }
                }
                public unsafe partial class Name8<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public static Name8<TParam1> Name9 { get; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source1263 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1263
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static int Name17(string[] value1)
                {
                    int value2 = Name1;
                    int value3 = Name2;
                    bool value4 = false;
                    int? value5 = null;
                    int? value6 = null;
                    string? value7 = null;
                    for (int value8 = 1; value8 < value1.Length; value8++)
                    {
                        if (string.Equals(value1[value8], "…1", StringComparison.Ordinal))
                        {
                            value4 = true;
                        }
                        else if (string.Equals(value1[value8], "…2", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value2 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…3", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value3 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…4", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value5 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…5", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value6 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…6", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value7 = value1[++value8];
                        }
                    }

                    if (value4)
                    {
                        return Name3(value3, value5, value6, value7);
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…7{Name4}…8{value2}…9{value3}…10{Name5.Name6}…11"));
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…12{DateTimeOffset.UtcNow:O}…13{Name7()}…14"));

                    Name8<int> value9 = Name8<int>.Name9;

                    
                    
                    
                    Name10(value9, Math.Min(value2, 128), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 128), value10: 35);
                    Thread.Sleep(250);   // <- MUST-FIRE here
                    Name10(value9, Math.Min(value2, 256), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 512), value10: 40);
                    Thread.Sleep(350);
                    Name10(value9, Math.Min(value2, 20_000), value10: 1);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    
                    double[] value11 = new double[Name11.Length * value3 * Name12];
                    double[] value12 = new double[Name11.Length * value3 * Name12];
                    long value13 = 0;

                    for (int value14 = 0; value14 < value3; value14++)
                    {
                        string value15 = Name7();
                        for (int value16 = 0; value16 < Name12; value16++)
                        {
                            int value17 = (value14 + value16) % Name11.Length;
                            for (int value18 = 0; value18 < Name11.Length; value18++)
                            {
                                int value19 = (value17 + value18) % Name11.Length;
                                (double value20, double value21, long value22) = Name13(value19, value16, value2, value9);
                                int value23 = ((value19 * value3 + value14) * Name12) + value16;
                                value12[value23] = value20;
                                value11[value23] = value21;
                                if (value19 != 3 && value19 != 5)
                                {
                                    value13 += value22;
                                }
                            }
                        }

                        string value24 = Name7();
                        double value25 = Name14(value11, value3, 0, value14);
                        double value26 = Name14(value11, value3, 1, value14);
                        double value27 = Name14(value11, value3, 2, value14);
                        double value28 = Name14(value11, value3, 3, value14);
                        double value29 = Name14(value11, value3, 4, value14);
                        double value30 = Name14(value11, value3, 5, value14);
                        double value31 = Name14(value12, value3, 0, value14);
                        double value32 = Name14(value12, value3, 1, value14);
                        double value33 = Name14(value12, value3, 2, value14);
                        double value34 = Name14(value12, value3, 3, value14);
                        double value35 = Name14(value12, value3, 4, value14);
                        double value36 = Name14(value12, value3, 5, value14);

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…15{value14 + 1}…16{value25:F3}…17{value26:F3}…18{value27:F3}…19{value28:F3}…20{value29:F3}…21{value30:F3}…22"
                            + $"…23{value25 / value28:F4}…24{value26 / value28:F4}…25{value27 / value28:F4}…26{value29 / value30:F4}…27"
                            + $"…28{value31:F3}…29{value32:F3}…30{value33:F3}…31{value34:F3}…32{value35:F3}…33{value36:F3}…34"
                            + $"…35{value15}…36{value24}…37"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…38");
                    for (int value37 = 0; value37 < Name11.Length; value37++)
                    {
                        double[] value38 = new double[Name12];
                        for (int value39 = 0; value39 < Name12; value39++)
                        {
                            double[] value40 = new double[value3];
                            for (int value41 = 0; value41 < value3; value41++)
                            {
                                value40[value41] = value11[((value37 * value3 + value41) * Name12) + value39];
                            }

                            value38[value39] = Name15(value40);
                        }

                        double value42 = value38.Average();
                        double value43 = value38.Min();
                        double value44 = value38.Max();
                        string value46 = string.Join("…39", value38.Select(static value45 => value45.ToString("…40", CultureInfo.InvariantCulture)));
                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…41{Name11[value37],-16}…42{value42:F3}…43{value43:F3}…44{value44:F3}…45{value44 - value43:F3}…46{value46}…47"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…48");
                    bool value47 = Name16(value11, value3, "…49");
                    Console.WriteLine();
                    Console.WriteLine("…50");
                    bool value48 = Name16(value12, value3, "…51");

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…52{value13}"));
                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…53{DateTimeOffset.UtcNow:O}…54{value47}…55{value48}"));
                    return 0;
                }
            // END_CITED
                    private const int Name4 = 64;
                    private const int Name1 = 2000000;
                    private const int Name2 = 9;
                    private const int Name12 = 8;
                    private static readonly string[] Name11 = default!;
                        private static bool Name16(double[] value49, int value50, string value51)
                {
                    bool value52 = true;
                    ReadOnlySpan<(int Name18, int Name19)> value53 =
                    [
                        (0, 3),
                        (1, 3),
                        (2, 3),
                        (4, 5)
                    ];
                    foreach ((int value54, int value55) in value53)
                    {
                        double[] value56 = new double[value50];
                        double[] value57 = new double[value50];
                        double[] value58 = new double[value50];
                        double[] value59 = new double[value50];
                        for (int value60 = 0; value60 < value50; value60++)
                        {
                            value56[value60] = Name14(value49, value50, value54, value60);
                            value57[value60] = Name14(value49, value50, value55, value60);
                            value58[value60] = value57[value60] - value56[value60];
                            value59[value60] = value56[value60] / value57[value60];
                        }

                        double value61 = Name20(value56);
                        double value62 = Name20(value58);
                        double value63 = value56.Max() - value56.Min();
                        double value64 = Name15(value58);
                        double value65 = value58.Min();
                        double value66 = Name15(value59);
                        bool value67 = value65 > 0;
                        bool value68 = value64 > 2.0 * Math.Max(value61, value62);
                        bool value69 = value65 > 2.0 * value63;
                        if ((value54 == 0 || value54 == 1 || value54 == 2) && (!value67 || !value68))
                        {
                            value52 = false;
                        }

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"{value51}…1{Name11[value54],-18}…2{Name11[value55],-16}…3{Name15(value56):F3}…4{value56.Min():F3}…5"
                            + $"…6{Name15(value57):F3}…7{value66:F4}…8{value64:F3}…9{value65:F3}…10"
                            + $"…11{value61:F3}…12{value62:F3}…13{value63:F3}…14{value67}…15"
                            + $"…16{value68}…17{value69}"));
                    }

                    return value52;
                }
                    private static void Name10(Name8<int> value70, int value71, int value10) { }
                    private static (double Name22, double Name23, long Name24) Name13(int value72, int value73, int value74, Name8<int> value75) { return default!; }
                    private static double Name14(double[] value76, int value77, int value78, int value79) { return default!; }
                    private static double Name15(global::System.ReadOnlySpan<double> value80) { return default!; }
                    private static double Name20(global::System.ReadOnlySpan<double> value81) { return default!; }
                    private static string Name7() { return default!; }
                    private static int Name3(int value82, int? value83, int? value84, string? value85) { return default!; }
                }
                public static unsafe partial class Name5
                {
                    public static bool Name6 { get; }
                }
                public unsafe partial class Name8<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public static Name8<TParam1> Name9 { get; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source1264 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1264
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static int Name17(string[] value1)
                {
                    int value2 = Name1;
                    int value3 = Name2;
                    bool value4 = false;
                    int? value5 = null;
                    int? value6 = null;
                    string? value7 = null;
                    for (int value8 = 1; value8 < value1.Length; value8++)
                    {
                        if (string.Equals(value1[value8], "…1", StringComparison.Ordinal))
                        {
                            value4 = true;
                        }
                        else if (string.Equals(value1[value8], "…2", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value2 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…3", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value3 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…4", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value5 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…5", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value6 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…6", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value7 = value1[++value8];
                        }
                    }

                    if (value4)
                    {
                        return Name3(value3, value5, value6, value7);
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…7{Name4}…8{value2}…9{value3}…10{Name5.Name6}…11"));
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…12{DateTimeOffset.UtcNow:O}…13{Name7()}…14"));

                    Name8<int> value9 = Name8<int>.Name9;

                    
                    
                    
                    Name10(value9, Math.Min(value2, 128), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 128), value10: 35);
                    Thread.Sleep(250);
                    Name10(value9, Math.Min(value2, 256), value10: 1);
                    Thread.Sleep(150);   // <- MUST-FIRE here
                    Name10(value9, Math.Min(value2, 512), value10: 40);
                    Thread.Sleep(350);
                    Name10(value9, Math.Min(value2, 20_000), value10: 1);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    
                    double[] value11 = new double[Name11.Length * value3 * Name12];
                    double[] value12 = new double[Name11.Length * value3 * Name12];
                    long value13 = 0;

                    for (int value14 = 0; value14 < value3; value14++)
                    {
                        string value15 = Name7();
                        for (int value16 = 0; value16 < Name12; value16++)
                        {
                            int value17 = (value14 + value16) % Name11.Length;
                            for (int value18 = 0; value18 < Name11.Length; value18++)
                            {
                                int value19 = (value17 + value18) % Name11.Length;
                                (double value20, double value21, long value22) = Name13(value19, value16, value2, value9);
                                int value23 = ((value19 * value3 + value14) * Name12) + value16;
                                value12[value23] = value20;
                                value11[value23] = value21;
                                if (value19 != 3 && value19 != 5)
                                {
                                    value13 += value22;
                                }
                            }
                        }

                        string value24 = Name7();
                        double value25 = Name14(value11, value3, 0, value14);
                        double value26 = Name14(value11, value3, 1, value14);
                        double value27 = Name14(value11, value3, 2, value14);
                        double value28 = Name14(value11, value3, 3, value14);
                        double value29 = Name14(value11, value3, 4, value14);
                        double value30 = Name14(value11, value3, 5, value14);
                        double value31 = Name14(value12, value3, 0, value14);
                        double value32 = Name14(value12, value3, 1, value14);
                        double value33 = Name14(value12, value3, 2, value14);
                        double value34 = Name14(value12, value3, 3, value14);
                        double value35 = Name14(value12, value3, 4, value14);
                        double value36 = Name14(value12, value3, 5, value14);

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…15{value14 + 1}…16{value25:F3}…17{value26:F3}…18{value27:F3}…19{value28:F3}…20{value29:F3}…21{value30:F3}…22"
                            + $"…23{value25 / value28:F4}…24{value26 / value28:F4}…25{value27 / value28:F4}…26{value29 / value30:F4}…27"
                            + $"…28{value31:F3}…29{value32:F3}…30{value33:F3}…31{value34:F3}…32{value35:F3}…33{value36:F3}…34"
                            + $"…35{value15}…36{value24}…37"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…38");
                    for (int value37 = 0; value37 < Name11.Length; value37++)
                    {
                        double[] value38 = new double[Name12];
                        for (int value39 = 0; value39 < Name12; value39++)
                        {
                            double[] value40 = new double[value3];
                            for (int value41 = 0; value41 < value3; value41++)
                            {
                                value40[value41] = value11[((value37 * value3 + value41) * Name12) + value39];
                            }

                            value38[value39] = Name15(value40);
                        }

                        double value42 = value38.Average();
                        double value43 = value38.Min();
                        double value44 = value38.Max();
                        string value46 = string.Join("…39", value38.Select(static value45 => value45.ToString("…40", CultureInfo.InvariantCulture)));
                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…41{Name11[value37],-16}…42{value42:F3}…43{value43:F3}…44{value44:F3}…45{value44 - value43:F3}…46{value46}…47"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…48");
                    bool value47 = Name16(value11, value3, "…49");
                    Console.WriteLine();
                    Console.WriteLine("…50");
                    bool value48 = Name16(value12, value3, "…51");

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…52{value13}"));
                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…53{DateTimeOffset.UtcNow:O}…54{value47}…55{value48}"));
                    return 0;
                }
            // END_CITED
                    private const int Name4 = 64;
                    private const int Name1 = 2000000;
                    private const int Name2 = 9;
                    private const int Name12 = 8;
                    private static readonly string[] Name11 = default!;
                        private static bool Name16(double[] value49, int value50, string value51)
                {
                    bool value52 = true;
                    ReadOnlySpan<(int Name18, int Name19)> value53 =
                    [
                        (0, 3),
                        (1, 3),
                        (2, 3),
                        (4, 5)
                    ];
                    foreach ((int value54, int value55) in value53)
                    {
                        double[] value56 = new double[value50];
                        double[] value57 = new double[value50];
                        double[] value58 = new double[value50];
                        double[] value59 = new double[value50];
                        for (int value60 = 0; value60 < value50; value60++)
                        {
                            value56[value60] = Name14(value49, value50, value54, value60);
                            value57[value60] = Name14(value49, value50, value55, value60);
                            value58[value60] = value57[value60] - value56[value60];
                            value59[value60] = value56[value60] / value57[value60];
                        }

                        double value61 = Name20(value56);
                        double value62 = Name20(value58);
                        double value63 = value56.Max() - value56.Min();
                        double value64 = Name15(value58);
                        double value65 = value58.Min();
                        double value66 = Name15(value59);
                        bool value67 = value65 > 0;
                        bool value68 = value64 > 2.0 * Math.Max(value61, value62);
                        bool value69 = value65 > 2.0 * value63;
                        if ((value54 == 0 || value54 == 1 || value54 == 2) && (!value67 || !value68))
                        {
                            value52 = false;
                        }

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"{value51}…1{Name11[value54],-18}…2{Name11[value55],-16}…3{Name15(value56):F3}…4{value56.Min():F3}…5"
                            + $"…6{Name15(value57):F3}…7{value66:F4}…8{value64:F3}…9{value65:F3}…10"
                            + $"…11{value61:F3}…12{value62:F3}…13{value63:F3}…14{value67}…15"
                            + $"…16{value68}…17{value69}"));
                    }

                    return value52;
                }
                    private static void Name10(Name8<int> value70, int value71, int value10) { }
                    private static (double Name22, double Name23, long Name24) Name13(int value72, int value73, int value74, Name8<int> value75) { return default!; }
                    private static double Name14(double[] value76, int value77, int value78, int value79) { return default!; }
                    private static double Name15(global::System.ReadOnlySpan<double> value80) { return default!; }
                    private static double Name20(global::System.ReadOnlySpan<double> value81) { return default!; }
                    private static string Name7() { return default!; }
                    private static int Name3(int value82, int? value83, int? value84, string? value85) { return default!; }
                }
                public static unsafe partial class Name5
                {
                    public static bool Name6 { get; }
                }
                public unsafe partial class Name8<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public static Name8<TParam1> Name9 { get; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source1265 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1265
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                internal static int Name17(string[] value1)
                {
                    int value2 = Name1;
                    int value3 = Name2;
                    bool value4 = false;
                    int? value5 = null;
                    int? value6 = null;
                    string? value7 = null;
                    for (int value8 = 1; value8 < value1.Length; value8++)
                    {
                        if (string.Equals(value1[value8], "…1", StringComparison.Ordinal))
                        {
                            value4 = true;
                        }
                        else if (string.Equals(value1[value8], "…2", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value2 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…3", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value3 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…4", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value5 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…5", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value6 = int.Parse(value1[++value8], CultureInfo.InvariantCulture);
                        }
                        else if (string.Equals(value1[value8], "…6", StringComparison.Ordinal) && value8 + 1 < value1.Length)
                        {
                            value7 = value1[++value8];
                        }
                    }

                    if (value4)
                    {
                        return Name3(value3, value5, value6, value7);
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…7{Name4}…8{value2}…9{value3}…10{Name5.Name6}…11"));
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…12{DateTimeOffset.UtcNow:O}…13{Name7()}…14"));

                    Name8<int> value9 = Name8<int>.Name9;

                    
                    
                    
                    Name10(value9, Math.Min(value2, 128), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 128), value10: 35);
                    Thread.Sleep(250);
                    Name10(value9, Math.Min(value2, 256), value10: 1);
                    Thread.Sleep(150);
                    Name10(value9, Math.Min(value2, 512), value10: 40);
                    Thread.Sleep(350);   // <- MUST-FIRE here
                    Name10(value9, Math.Min(value2, 20_000), value10: 1);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    
                    double[] value11 = new double[Name11.Length * value3 * Name12];
                    double[] value12 = new double[Name11.Length * value3 * Name12];
                    long value13 = 0;

                    for (int value14 = 0; value14 < value3; value14++)
                    {
                        string value15 = Name7();
                        for (int value16 = 0; value16 < Name12; value16++)
                        {
                            int value17 = (value14 + value16) % Name11.Length;
                            for (int value18 = 0; value18 < Name11.Length; value18++)
                            {
                                int value19 = (value17 + value18) % Name11.Length;
                                (double value20, double value21, long value22) = Name13(value19, value16, value2, value9);
                                int value23 = ((value19 * value3 + value14) * Name12) + value16;
                                value12[value23] = value20;
                                value11[value23] = value21;
                                if (value19 != 3 && value19 != 5)
                                {
                                    value13 += value22;
                                }
                            }
                        }

                        string value24 = Name7();
                        double value25 = Name14(value11, value3, 0, value14);
                        double value26 = Name14(value11, value3, 1, value14);
                        double value27 = Name14(value11, value3, 2, value14);
                        double value28 = Name14(value11, value3, 3, value14);
                        double value29 = Name14(value11, value3, 4, value14);
                        double value30 = Name14(value11, value3, 5, value14);
                        double value31 = Name14(value12, value3, 0, value14);
                        double value32 = Name14(value12, value3, 1, value14);
                        double value33 = Name14(value12, value3, 2, value14);
                        double value34 = Name14(value12, value3, 3, value14);
                        double value35 = Name14(value12, value3, 4, value14);
                        double value36 = Name14(value12, value3, 5, value14);

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…15{value14 + 1}…16{value25:F3}…17{value26:F3}…18{value27:F3}…19{value28:F3}…20{value29:F3}…21{value30:F3}…22"
                            + $"…23{value25 / value28:F4}…24{value26 / value28:F4}…25{value27 / value28:F4}…26{value29 / value30:F4}…27"
                            + $"…28{value31:F3}…29{value32:F3}…30{value33:F3}…31{value34:F3}…32{value35:F3}…33{value36:F3}…34"
                            + $"…35{value15}…36{value24}…37"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…38");
                    for (int value37 = 0; value37 < Name11.Length; value37++)
                    {
                        double[] value38 = new double[Name12];
                        for (int value39 = 0; value39 < Name12; value39++)
                        {
                            double[] value40 = new double[value3];
                            for (int value41 = 0; value41 < value3; value41++)
                            {
                                value40[value41] = value11[((value37 * value3 + value41) * Name12) + value39];
                            }

                            value38[value39] = Name15(value40);
                        }

                        double value42 = value38.Average();
                        double value43 = value38.Min();
                        double value44 = value38.Max();
                        string value46 = string.Join("…39", value38.Select(static value45 => value45.ToString("…40", CultureInfo.InvariantCulture)));
                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"…41{Name11[value37],-16}…42{value42:F3}…43{value43:F3}…44{value44:F3}…45{value44 - value43:F3}…46{value46}…47"));
                    }

                    Console.WriteLine();
                    Console.WriteLine("…48");
                    bool value47 = Name16(value11, value3, "…49");
                    Console.WriteLine();
                    Console.WriteLine("…50");
                    bool value48 = Name16(value12, value3, "…51");

                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…52{value13}"));
                    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"…53{DateTimeOffset.UtcNow:O}…54{value47}…55{value48}"));
                    return 0;
                }
            // END_CITED
                    private const int Name4 = 64;
                    private const int Name1 = 2000000;
                    private const int Name2 = 9;
                    private const int Name12 = 8;
                    private static readonly string[] Name11 = default!;
                        private static bool Name16(double[] value49, int value50, string value51)
                {
                    bool value52 = true;
                    ReadOnlySpan<(int Name18, int Name19)> value53 =
                    [
                        (0, 3),
                        (1, 3),
                        (2, 3),
                        (4, 5)
                    ];
                    foreach ((int value54, int value55) in value53)
                    {
                        double[] value56 = new double[value50];
                        double[] value57 = new double[value50];
                        double[] value58 = new double[value50];
                        double[] value59 = new double[value50];
                        for (int value60 = 0; value60 < value50; value60++)
                        {
                            value56[value60] = Name14(value49, value50, value54, value60);
                            value57[value60] = Name14(value49, value50, value55, value60);
                            value58[value60] = value57[value60] - value56[value60];
                            value59[value60] = value56[value60] / value57[value60];
                        }

                        double value61 = Name20(value56);
                        double value62 = Name20(value58);
                        double value63 = value56.Max() - value56.Min();
                        double value64 = Name15(value58);
                        double value65 = value58.Min();
                        double value66 = Name15(value59);
                        bool value67 = value65 > 0;
                        bool value68 = value64 > 2.0 * Math.Max(value61, value62);
                        bool value69 = value65 > 2.0 * value63;
                        if ((value54 == 0 || value54 == 1 || value54 == 2) && (!value67 || !value68))
                        {
                            value52 = false;
                        }

                        Console.WriteLine(string.Create(
                            CultureInfo.InvariantCulture,
                            $"{value51}…1{Name11[value54],-18}…2{Name11[value55],-16}…3{Name15(value56):F3}…4{value56.Min():F3}…5"
                            + $"…6{Name15(value57):F3}…7{value66:F4}…8{value64:F3}…9{value65:F3}…10"
                            + $"…11{value61:F3}…12{value62:F3}…13{value63:F3}…14{value67}…15"
                            + $"…16{value68}…17{value69}"));
                    }

                    return value52;
                }
                    private static void Name10(Name8<int> value70, int value71, int value10) { }
                    private static (double Name22, double Name23, long Name24) Name13(int value72, int value73, int value74, Name8<int> value75) { return default!; }
                    private static double Name14(double[] value76, int value77, int value78, int value79) { return default!; }
                    private static double Name15(global::System.ReadOnlySpan<double> value80) { return default!; }
                    private static double Name20(global::System.ReadOnlySpan<double> value81) { return default!; }
                    private static string Name7() { return default!; }
                    private static int Name3(int value82, int? value83, int? value84, string? value85) { return default!; }
                }
                public static unsafe partial class Name5
                {
                    public static bool Name6 { get; }
                }
                public unsafe partial class Name8<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public static Name8<TParam1> Name9 { get; }
                    public void Dispose() { }
                }
            }

            """";

        private const string Source1266 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1266
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);   // <- MUST-FIRE here
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1267 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1267
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);   // <- MUST-FIRE here
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1268 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1268
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);   // <- MUST-FIRE here
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1269 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1269
            {
                public enum Name10
                {
                    Name11 = 0,
                    Name12 = 1,
                    Name13 = 0,
                    Name14 = 1,
                }
                public unsafe partial class Name3<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
                    public Name3(int value21 = 0, Name10 value22 = (Name10)0) { }
                    public void Dispose() { }
                }
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                private static int Name8(int value1, int? value2, int? value3, string? value4)
                {
                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…1{DateTimeOffset.UtcNow:O}…2{value1}…3{Name1}…4{Environment.ProcessorCount}…5{Name2()}…6"));

                    int[] value5 = [16, 64, 1024, 16384];
                    int[] value6 = [1, 2, 4];
                    bool[] value7 = [false, true];

                    using Name3<int> value8 = new();

                    
                    Name4(value8, value9: 128, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 128, value10: 14);
                    Thread.Sleep(250);
                    Name4(value8, value9: 256, value10: 1);
                    Thread.Sleep(150);
                    Name4(value8, value9: 512, value10: 16);
                    Thread.Sleep(350);   // <- MUST-FIRE here
                    Name4(value8, value9: 4_000, value10: 1);

                    int value11 = 0;
                    int value12 = 0;
                    int value13 = 0;

                    foreach (bool value14 in value7)
                    {
                        string value15 = value14 ? "…7" : "…8";
                        if (value4 is not null && !string.Equals(value4, value15, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        foreach (int value16 in value6)
                        {
                            if (value2 is not null && value2.Value != value16)
                            {
                                continue;
                            }

                            using Name5? value17 = value16 > 1 ? new Name5(value16) : null;
                            foreach (int value18 in value5)
                            {
                                if (value3 is not null && value3.Value != value18)
                                {
                                    continue;
                                }

                                value11++;
                                (bool value19, bool value20) = Name6(value18, value14, value16, value1, value8, value17);
                                if (value19)
                                {
                                    value12++;
                                }

                                if (value20)
                                {
                                    value13++;
                                }
                            }
                        }
                    }

                    Console.WriteLine(string.Create(
                        CultureInfo.InvariantCulture,
                        $"…9{value12}…10{value11}…11{value13}…12{value11}…13{Name2()}…14{Name7}"));
                    return value12 == value11 && value13 == value11 ? 0 : 2;
                }
            // END_CITED
                    private const int Name1 = 8;
                    private static string Name2() { return default!; }
                    private static long Name7;
                    private static void Name4(Name3<int> value23, int value9, int value10) { }
                    private static (bool Name15, bool Name16) Name6(int value24, bool value25, int value26, int value27, Name3<int> value28, Name9.Name5? value29) { return default!; }
                    private unsafe partial class Name5 : global::System.IDisposable
                    {
                        internal Name5(int value30) { }
                        public void Dispose() { }
                    }
                }
            }

            """";

        private const string Source1270 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1270
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                private static IEnumerable<MetadataReference> Name1()
                {
                    string value1 = AppContext.GetData("…1") as string   // <- MUST-NOT-FIRE here
                        ?? throw new InvalidOperationException("…2");
                    return value1.Split(Path.PathSeparator).Select(value2 => MetadataReference.CreateFromFile(value2));
                }
            // END_CITED
                }
            }

            """";

        private const string Source1271 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1271
            {
                internal unsafe readonly partial record struct Name10
                {
                    public long Name12 { get; init; }
                    public long Name22 { get; init; }
                    internal long Name21 { get; }
                }
                internal static unsafe partial class Name30
                {
            // BEGIN_CITED
                private static Name1 Name29(string value1)
                {
                    Action<Name2> value2 = value1 switch
                    {
                        "…1" => Name3,
                        "…2" => Name4,
                        "…3" => Name5,
                        "…4" => Name6,
                        "…5" => Name7,
                        _ => throw new ArgumentOutOfRangeException(nameof(value1), value1, "…6")
                    };

                    Name8.Name9();
                    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                    long value3 = Process.GetCurrentProcess().WorkingSet64;
                    Name10 value4 = Name8.Name11();
                    Name2 value5 = new(value3, value4.Name12);
                    if (string.Equals(value1, "…7", StringComparison.Ordinal))
                    {
                        Name13(value5);
                    }

                    long value6 = GC.GetTotalAllocatedBytes(precise: true);
                    int value7 = GC.CollectionCount(0);
                    int value8 = GC.CollectionCount(1);
                    int value9 = GC.CollectionCount(2);
                    long value10 = Name14();
                    Name10 value11 = Name8.Name11();

                    Stopwatch value12 = Stopwatch.StartNew();
                    value2(value5);
                    value12.Stop();

                    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                    long value13 = GC.GetTotalAllocatedBytes(precise: true) - value6;
                    Name10 value14 = Name8.Name11();
                    long value15 = Name14();
                    return new Name1(
                        value1,
                        value12.Elapsed.TotalMilliseconds,
                        Name15 * Name16 / Math.Max(value12.Elapsed.TotalSeconds, double.Epsilon),   // <- MUST-NOT-FIRE here
                        value13,
                        GC.CollectionCount(0) - value7,
                        GC.CollectionCount(1) - value8,
                        GC.CollectionCount(2) - value9,
                        value10,
                        value15,
                        value15 - value10,
                        value11.Name12,
                        Math.Max(value14.Name12, value5.Name17),
                        value5.Name18,
                        value5.Name19,
                        value5.Name20,
                        value14.Name21,
                        value14.Name22,
                        value14.Name12,
                        value5.Name23,
                        value5.Name24,
                        value5.Name25,
                        value5.Name26,
                        value5.Name27,
                        value5.Name28);
                }
            // END_CITED
                    private const int Name15 = 500;
                    private const int Name16 = 3;
                    private static void Name3(Name30.Name2 value16) { }
                    private static void Name4(Name30.Name2 value17) { }
                    private static void Name5(Name30.Name2 value18) { }
                    private static void Name6(Name30.Name2 value19) { }
                    private static void Name7(Name30.Name2 value20) { }
                    private static void Name13(Name30.Name2 value21) { }
                    private static long Name14() { return default!; }
                    private unsafe partial record Name1
                    {
                        public Name1(string value22, double value23, double value24, long value25, int value26, int value27, int value28, long value29, long value30, long value31, long value32, long value33, long value34, long value35, long value36, long value37, long value38, long value39, double value40, double value41, double value42, double value43, double value44, long value45) { }
                    }
                    private unsafe partial class Name2
                    {
                        internal Name2(long value46, long value47) { }
                        internal long Name17 { get; set; }
                        internal long Name18 { get; set; }
                        internal long Name19 { get; set; }
                        internal long Name20 { get; set; }
                        internal long Name28 { get; set; }
                        internal double Name23 { get; }
                        internal double Name24 { get; }
                        internal double Name25 { get; }
                        internal double Name26 { get; }
                        internal double Name27 { get; }
                    }
                }
                internal static unsafe partial class Name8
                {
                    internal static void Name9() { }
                    internal static Name10 Name11() { return default!; }
                }
            }

            """";

        private const string Source1272 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1272
            {
                internal static unsafe partial class Name21
                {
            // BEGIN_CITED
                private static void Name7(string? value1)
                {
                    if (value1 is not null && !string.Equals(value1, "…1", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    for (int value2 = 0; value2 < 2; value2++)
                    {
                        for (int value3 = 0; value3 < 4; value3++)
                        {
                            for (int value4 = 0; value4 < 64; value4++)
                            {
                                bool value5 = (value4 & 1) != 0;
                                _ = Name1("…2", Name2.Name3, value3, 64, value5, 256, 1);
                                _ = Name1("…3", Name2.Name4, value3, 64, value5, 256, 1);
                                _ = Name1("…4", Name2.Name5, value3, 64, value5, 256, 1);
                                _ = Name1("…5", Name2.Name3, value3, 65536, value5, 16, 1);
                                _ = Name1("…6", Name2.Name4, value3, 65536, value5, 16, 1);
                                _ = Name1("…7", Name2.Name3, value3, 64, value5, 256, 2);
                                _ = Name1("…8", Name2.Name4, value3, 64, value5, 256, 2);
                                _ = Name1("…9", Name2.Name5, value3, 64, value5, 256, 2);
                            }
                        }

                        Thread.Sleep(50);   // <- MUST-FIRE here
                    }

                    Name6();
                }
            // END_CITED
                    private static long Name17;
                    private static int Name10;
                    private static void Name6() { }
                        private static long Name1(string value6, Name2 value7, int value8, int value9, bool value10, int value11, int value12)
                {
                    if (!string.Equals(value6, "…1", StringComparison.Ordinal))
                    {
                        throw new ArgumentException(value6, nameof(value6));
                    }

                    int value13 = value8 switch
                    {
                        0 => Name8.Name9(Name10),
                        1 => Name11.Name12(Name10),
                        2 => Name13.Name14(Name10),
                        _ => Name15.Name16(Name10),
                    };
                    Interlocked.Add(ref Name17, value13);

                    if (value12 == 1)
                    {
                        Name18(value7, value8, value9, value10, value11);
                    }
                    else
                    {
                        Name19(value12).Name20(value7, value8, value9, value10, value11);
                    }

                    return (long)value11 * value12;
                }
                    private static void Name18(Name21.Name2 value14, int value15, int value16, bool value17, int value18) { }
                    private static Name21.Name22 Name19(int value19) { return default!; }
                    private unsafe readonly partial struct Name11
                    {
                        public static int Name12(int value20) { return default!; }
                    }
                    private unsafe readonly partial struct Name13
                    {
                        public static int Name14(int value21) { return default!; }
                    }
                    private unsafe readonly partial struct Name15
                    {
                        public static int Name16(int value22) { return default!; }
                    }
                    private enum Name2
                    {
                        Name3 = 0,
                        Name4 = 1,
                        Name5 = 2,
                    }
                    private unsafe partial class Name22 : global::System.IDisposable
                    {
                        public void Name20(Name21.Name2 value23, int value24, int value25, bool value26, int value27) { }
                        public void Dispose() { }
                    }
                    private unsafe readonly partial struct Name8
                    {
                        public static int Name9(int value28) { return default!; }
                    }
                }
            }

            """";

        private const string Source1273 =
            """"
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_1273
            {
            // BEGIN_CITED
            internal sealed class Name1
            {
                public int Name2 { get; init; } = 3;
                public bool Name3 { get; init; }
                public int Name4 { get; init; } = 4;
                public bool Name5 { get; init; }
                public void Validate()
                {
                    if (Name2 is < 1 or > 4)
                        throw new InvalidDataException("…");
                }
            }
            internal sealed class Name6
            {
                public Name6(int value1, int value2)
                {
                    Name7 = Math.Max(value1, 1);
                    Name8 = value2;
                }
                public int Name7 { get; }
                public int Name8 { get; }
                public bool Name9 => Name8 > 2;
            }
            internal static class Name10
            {
                public static Name6 Name11(int value3, int value4)
                {
                    if (value4 > 2 && value3 < (2 * value4) - 1)
                        throw new InvalidDataException("…");
                    return new Name6(value3, value4);
                }
            }
            internal sealed class Name12
            {
                public Name12(Name1 value5, Name6 value6)
                {
                    value5.Validate();
                    if (!value6.Name9)
                        throw new InvalidOperationException("…");
                    if (value5.Name3 && value5.Name2 > value6.Name7)
                        throw new InvalidOperationException("…");
                    var value7 = (2 * value5.Name4) - 1;
                    if (value5.Name5 && value7 > value6.Name7)
                        throw new InvalidOperationException("…");
                    var value8 = Math.Min(value5.Name2, value6.Name7);   // <- MUST-NOT-FIRE here
                }
            }
            // END_CITED
            internal sealed class Name30
            {
                public int? Name31 { get; set; }
                public int? Name32 { get; set; }
            }
            internal static class Name35
            {
                public static Name1 Name36(byte[] value20)
                {
                    var value21 = JsonSerializer.Deserialize<Name30>(value20);
                    return new Name1
                    {
                        Name2 = value21?.Name31 ?? 3,
                        Name3 = value21?.Name31 is not null,
                        Name4 = value21?.Name32 ?? 4,
                        Name5 = value21?.Name32 is not null,
                    };
                }
            }
            }
            """";

        private const string Source1275 =
            """"
            using System;
            namespace CanonicalCase_1275
            {
            internal static class Name10
            {
                private static long Name2(int value1, int value2, bool value3, int value4, int value5) => 0;

            // BEGIN_CITED
            private static int Name1(int value1, bool value2)
            {
                if (!value2)
                {
                    return value1 <= 4096 ? 200_000 : 100_000;
                }

                return value1 switch
                {
                    <= 64 => 500_000,
                    <= 4096 => 40_000,
                    <= 131072 => 4_000,
                    _ => 256,
                };
            }

            private static bool Name3(int value1, int value2, bool value3, int value4)
            {
                int value5 = Name1(value2, value3);
                int value6 = Math.Max(64, value5 / 4);

                for (int value7 = 0; value7 < 8; value7++)
                {
                    int value8 = value7 & 3;
                    int value9 = value2 >= 65536 ? Math.Min(value6, 64) : value6;   // <- MUST-FIRE here
                    _ = Name2(value8, value2, value3, value9, value1);
                    _ = Name2(value8, value2, value3, value6, value1);
                }

                return true;
            }
            // END_CITED
            }
            }
            """";

        private const string Source1276 =
            """"
            using System;
            namespace CanonicalCase_1276
            {
            internal static class Name10
            {
                private enum Name4 { Name5, Name6, Name7 }
                private static readonly Name4[][] Name8 =
                [
                    [Name4.Name5, Name4.Name6, Name4.Name7],
                    [Name4.Name5, Name4.Name7, Name4.Name6],
                ];
                private static long Name2(Name4 value1, int value2, int value3, bool value4, int value5, int value6) => 0;

            // BEGIN_CITED
            private static int Name1(int value1, bool value2)
            {
                if (!value2)
                {
                    return value1 <= 4096 ? 200_000 : 100_000;
                }

                return value1 switch
                {
                    <= 64 => 500_000,
                    <= 4096 => 40_000,
                    <= 131072 => 4_000,
                    _ => 256,
                };
            }

            private static bool Name3(int value1, int value2, bool value3, int value4)
            {
                int value5 = Name1(value2, value3);

                for (int value6 = 0; value6 < value4; value6++)
                {
                    int value7 = value6 & 3;
                    Name4[] value8 = Name8[value6 % Name8.Length];
                    foreach (Name4 value9 in value8)
                    {
                        if (value2 >= 65536 && value9 != Name4.Name7)
                        {
                            _ = Name2(value9, value7, value2, value3, Math.Min(value5, 8), value1);   // <- MUST-FIRE here
                        }

                        _ = Name2(value9, value7, value2, value3, value5, value1);
                    }
                }

                return true;
            }
            // END_CITED
            }
            }
            """";

        private const string Source1277 =
            """"
            using System;
            namespace CanonicalCase_1277
            {
            internal static class Name10
            {
            // BEGIN_CITED
                private const int Name1 = 8;

                private static int Name2(int value1, bool value2) =>
                    !value2
                        ? (value1 <= 1024 ? 1_000_000 : 400_000)
                        : value1 switch
                        {
                            <= 64 => 400_000,
                            <= 1024 => 150_000,
                            _ => 32_000
                        };

                private static long Name3(int value1, int value2) => 0;

                private static void Name4(int value1, bool value2)
                {
                    int value3 = Math.Max(2_000, Name2(value1, value2) / Name1);
                    int value4 = Math.Max(512, value3 / 4);

                    int value5 = Math.Max(8, (350_000 / Math.Max(1, value4 * Name1)) + 4);   // <- MUST-FIRE here
                    for (int value6 = 0; value6 < value5; value6++)
                    {
                        for (int value7 = 0; value7 < Name1; value7++)
                        {
                            _ = Name3(value7, value4);
                        }
                    }
                }
            // END_CITED
            }
            }
            """";

        private const string Source1278 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1278
            {
            public sealed class Name2
            {
                public long Name4, Name5, Name6, Name7, Name8, Name9, Name10;
                public int Name17;
                public static readonly Name2 Name18 = new();
            }
            public sealed class Name3
            {
                public long Name19, Name20;
            }
            public sealed class Name21 { public static readonly Name21 Name22 = new(); public int Name23; public void Name24() { } public int Name25; }
            public sealed class Name26 { public int Name27; }
            public sealed class Name28 { }
            public sealed class Name29 { public int Name30; }
            public enum Name31 { Name32 }
            internal static class Name40
            {
                public static void Name41(Name28 value1, Name31 value2) { }
                public static void Name42(IEnumerable<Name29> value1, Name31 value2) { }
                public static Name31 Name43(Name21 value1) => Name31.Name32;
                public static int Name44(int value1) => value1;
                public static Name3 Name45(int value1) => new();
                public static void Name46(int value1) { }
                public static Name47 Name48(Name28 value1, Name2 value2) => new();
            }
            public sealed class Name47 { }
            // BEGIN_CITED
            internal static class Name1
            {
                internal static void Name11(Name2 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1); // <- MUST-FIRE here
                    Name13(value1.Name4, nameof(Name2.Name4), "…1");
                    Name13(value1.Name5, nameof(Name2.Name5), "…2");
                    Name13(value1.Name6, nameof(Name2.Name6), "…3");
                    Name13(value1.Name7, nameof(Name2.Name7), "…4");
                    Name13(value1.Name8, nameof(Name2.Name8), "…5");
                    if (value1.Name17 < 0)
                    {
                        throw Name15(nameof(Name2.Name17), value1.Name17, "…6");
                    }
                    if (value1.Name9 > int.MaxValue)
                    {
                        throw Name15(nameof(Name2.Name9), value1.Name9, "…7");
                    }
                    if (value1.Name9 < 1)
                    {
                        throw Name15(nameof(Name2.Name9), value1.Name9, "…8");
                    }
                }

                internal static void Name12(Name2 value1, Name3 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    Name14(value1.Name4, value2.Name19, nameof(Name2.Name4), "…9", "…10");
                    Name14(value1.Name7, value2.Name19, nameof(Name2.Name7), "…9", "…10");
                    Name14(value1.Name5, value2.Name20, nameof(Name2.Name5), "…11", "…12");
                    Name14(value1.Name6, value2.Name20, nameof(Name2.Name6), "…11", "…12");
                }

                private static void Name13(long value1, string value2, string value3)
                {
                    if (value1 >= 1)
                        return;
                    throw Name15(value2, value1, value3);
                }

                private static void Name14(long value1, long value2, string value3, string value4, string value5)
                {
                    if (value1 <= value2)
                        return;
                    throw Name15(value3, value1, value4 + value5);
                }

                private static ArgumentOutOfRangeException Name15(string value1, long value2, string value3) =>
                    new(value1, value2, value3);
            }
            // END_CITED
            public static class Name50
            {
                private static Name31 Name51(Name28 value1) => Name31.Name32;
            // BEGIN_CITED
                public static Name47[] Name52(
                    string value1,
                    bool value2,
                    IReadOnlyList<Name28> value3,
                    IReadOnlyList<Name29> value4,
                    IReadOnlyList<Name29?> value5,
                    Name2 value6,
                    Name21 value7)
                {
                    ArgumentNullException.ThrowIfNull(value7);
                    value7.Name24();
                    Name1.Name11(value6);
                    ArgumentException.ThrowIfNullOrWhiteSpace(value1);
                    ArgumentNullException.ThrowIfNull(value3);
                    ArgumentNullException.ThrowIfNull(value4);
                    ArgumentNullException.ThrowIfNull(value5);
                    if (value4.Count != value3.Count || value5.Count != value3.Count)
                        throw new ArgumentException("…13", nameof(value4));

                    var value8 = Name40.Name43(value7);
                    foreach (var value9 in value3)
                        Name40.Name41(value9, value8);
                    foreach (var value10 in value4)
                        Name40.Name42(new[] { value10 }, value8);

                    Name1.Name12(value6, Name40.Name45(value6.Name17));
                    return new Name47[value3.Count];
                }
            // END_CITED
            }
            internal static class Name60
            {
                private static int Name61(Name26 value1, Name28 value2, Name2 value3, Name21 value4, bool value5) => 0;
                private static Name62 Name63(Name26 value1, int value2, Name2 value3, Name21 value4) => new();
                public sealed class Name62 { }
            // BEGIN_CITED
                internal static Name62 Name64(
                    Name26 value1,
                    Name28 value2,
                    Name2 value3,
                    Name21 value4)
                {
                    Name1.Name11(value3);
                    var value5 = Name61(value1, value2, value3, value4, true);
                    Name40.Name46(value3.Name17);
                    Name1.Name12(value3, Name40.Name45(value3.Name17));
                    return Name63(value1, value5, value3, value4);
                }
            // END_CITED
            }
            }
            """";

        private const string Source1279 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1279
            {
            public sealed class Name2
            {
                public long Name4, Name5, Name6, Name7, Name8, Name9, Name10;
                public int Name17;
                public static readonly Name2 Name18 = new();
            }
            public sealed class Name3
            {
                public long Name19, Name20;
            }
            public sealed class Name21 { public static readonly Name21 Name22 = new(); public int Name23; public void Name24() { } public int Name25; }
            public sealed class Name26 { public int Name27; }
            public sealed class Name28 { }
            public sealed class Name29 { public int Name30; }
            public enum Name31 { Name32 }
            internal static class Name40
            {
                public static void Name41(Name28 value1, Name31 value2) { }
                public static void Name42(IEnumerable<Name29> value1, Name31 value2) { }
                public static Name31 Name43(Name21 value1) => Name31.Name32;
                public static int Name44(int value1) => value1;
                public static Name3 Name45(int value1) => new();
                public static void Name46(int value1) { }
                public static Name47 Name48(Name28 value1, Name2 value2) => new();
            }
            public sealed class Name47 { }
            // BEGIN_CITED
            internal static class Name1
            {
                internal static void Name11(Name2 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    Name13(value1.Name4, nameof(Name2.Name4), "…1");
                    Name13(value1.Name5, nameof(Name2.Name5), "…2");
                    Name13(value1.Name6, nameof(Name2.Name6), "…3");
                    Name13(value1.Name7, nameof(Name2.Name7), "…4");
                    Name13(value1.Name8, nameof(Name2.Name8), "…5");
                    if (value1.Name17 < 0)
                    {
                        throw Name15(nameof(Name2.Name17), value1.Name17, "…6");
                    }
                    if (value1.Name9 > int.MaxValue)
                    {
                        throw Name15(nameof(Name2.Name9), value1.Name9, "…7");
                    }
                    if (value1.Name9 < 1)
                    {
                        throw Name15(nameof(Name2.Name9), value1.Name9, "…8");
                    }
                }

                internal static void Name12(Name2 value1, Name3 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1); // <- MUST-FIRE here
                    Name14(value1.Name4, value2.Name19, nameof(Name2.Name4), "…9", "…10");
                    Name14(value1.Name7, value2.Name19, nameof(Name2.Name7), "…9", "…10");
                    Name14(value1.Name5, value2.Name20, nameof(Name2.Name5), "…11", "…12");
                    Name14(value1.Name6, value2.Name20, nameof(Name2.Name6), "…11", "…12");
                }

                private static void Name13(long value1, string value2, string value3)
                {
                    if (value1 >= 1)
                        return;
                    throw Name15(value2, value1, value3);
                }

                private static void Name14(long value1, long value2, string value3, string value4, string value5)
                {
                    if (value1 <= value2)
                        return;
                    throw Name15(value3, value1, value4 + value5);
                }

                private static ArgumentOutOfRangeException Name15(string value1, long value2, string value3) =>
                    new(value1, value2, value3);
            }
            // END_CITED
            public static class Name50
            {
                private static Name31 Name51(Name28 value1) => Name31.Name32;
            // BEGIN_CITED
                public static Name47[] Name52(
                    string value1,
                    bool value2,
                    IReadOnlyList<Name28> value3,
                    IReadOnlyList<Name29> value4,
                    IReadOnlyList<Name29?> value5,
                    Name2 value6,
                    Name21 value7)
                {
                    ArgumentNullException.ThrowIfNull(value7);
                    value7.Name24();
                    Name1.Name11(value6);
                    ArgumentException.ThrowIfNullOrWhiteSpace(value1);
                    ArgumentNullException.ThrowIfNull(value3);
                    ArgumentNullException.ThrowIfNull(value4);
                    ArgumentNullException.ThrowIfNull(value5);
                    if (value4.Count != value3.Count || value5.Count != value3.Count)
                        throw new ArgumentException("…13", nameof(value4));

                    var value8 = Name40.Name43(value7);
                    foreach (var value9 in value3)
                        Name40.Name41(value9, value8);
                    foreach (var value10 in value4)
                        Name40.Name42(new[] { value10 }, value8);

                    Name1.Name12(value6, Name40.Name45(value6.Name17));
                    return new Name47[value3.Count];
                }
            // END_CITED
            }
            internal static class Name60
            {
                private static int Name61(Name26 value1, Name28 value2, Name2 value3, Name21 value4, bool value5) => 0;
                private static Name62 Name63(Name26 value1, int value2, Name2 value3, Name21 value4) => new();
                public sealed class Name62 { }
            // BEGIN_CITED
                internal static Name62 Name64(
                    Name26 value1,
                    Name28 value2,
                    Name2 value3,
                    Name21 value4)
                {
                    Name1.Name11(value3);
                    var value5 = Name61(value1, value2, value3, value4, true);
                    Name40.Name46(value3.Name17);
                    Name1.Name12(value3, Name40.Name45(value3.Name17));
                    return Name63(value1, value5, value3, value4);
                }
            // END_CITED
            }
            }
            """";

        private const string Source1280 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1280
            {
                internal unsafe partial class Name1
                {
                    internal readonly struct Name2
                    {
                        internal readonly int Name3;
                        internal readonly int Name4;
                    }

                    internal readonly struct Name5
                    {
                        internal readonly int Name6;
                        internal readonly int Name7;
                    }

                    private readonly Name2[] Name8 = default!;

            // BEGIN_CITED
                    private bool Name9(in Name5 value1)
                    {
                        foreach (ref readonly Name2 value2 in Name8.AsSpan(value1.Name6, value1.Name7))
                        {
                            if (value2.Name3 < -1 || value2.Name4 != 0)   // <- MUST-FIRE here
                            {
                                return false;
                            }
                        }

                        return true;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1281 =
            """"
            using System;

            namespace CanonicalCase_1281
            {
                internal sealed class Name1
                {
            // BEGIN_CITED
                    private int Name2(object value1, bool value2)
                    {
                        string? value3 = value1 is string value4 ? value4 : null;
                        if (value3 is null || value2)   // <- MUST-NOT-FIRE here
                        {
                            return 1;
                        }

                        return 0;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1282 =
            """"
            using System;

            namespace CanonicalCase_1282
            {
                internal sealed class Name1
                {
            // BEGIN_CITED
                    private int Name2(object value1, bool value2)
                    {
                        string? value3 = value1 is string value4 ? value4 : null;
                        if (value2 || value3 is null)   // <- MUST-FIRE here
                        {
                            return 1;
                        }

                        return 0;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1283 =
            """"
            using System;

            namespace CanonicalCase_1283
            {
                internal sealed class Name1
                {
            // BEGIN_CITED
                    private int Name2(object value1, bool value2)
                    {
                        string? value3 = value1 is string value4 ? value4 : null;
                        if (!(value3 is not null && value2))   // <- MUST-NOT-FIRE here
                        {
                            return 1;
                        }

                        return 0;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1284 =
            """"
            using System;

            namespace CanonicalCase_1284
            {
                internal sealed class Name1
                {
            // BEGIN_CITED
                    private int Name2(object value1, bool value2)
                    {
                        string? value3 = value1 is string value4 ? value4 : null;
                        if (!(value2 && value3 is not null))   // <- MUST-FIRE here
                        {
                            return 1;
                        }

                        return 0;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1298 =
            """"
            using System;
            using System.Text.Json;

            namespace CanonicalCase_1298
            {
                internal sealed class Name1 { public int? Name2 { get; set; } }

                internal static class Name9
                {
            // BEGIN_CITED
                    internal static int Name10(string value1, int[] value2)
                    {
                        var value3 = JsonSerializer.Deserialize<Name1>(value1)!;
                        var value4 = value3.Name2 ?? 3;   // <- MUST-FIRE here
                        var value5 = 0;
                        for (var value6 = 0; value6 < value4 && value6 < value2.Length; value6++)
                        {
                            value5 += value2[value6];
                        }

                        return value5;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1299 =
            """"
            using System;
            using System.Text.Json;

            namespace CanonicalCase_1299
            {
                internal sealed record Name1(string Name2, int? Name3);

                internal static class Name9
                {
            // BEGIN_CITED
                    internal static int Name10(string value1, int[] value2)
                    {
                        var value3 = JsonSerializer.Deserialize<Name1>(value1)!;
                        var value4 = value3.Name3 ?? 1;   // <- MUST-FIRE here
                        var value5 = 0;
                        for (var value6 = 0; value6 < value4 && value6 < value2.Length; value6++)
                        {
                            value5 += value2[value6];
                        }

                        return value5;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1285 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1285
            {
                internal interface IProbe { }
                internal sealed class WeightedProbe : IProbe { public int Rows; }
                internal sealed record Feasibility(int Rows)
                {
                    internal static Feasibility? From(IProbe probe)
                    {
                        if (probe is not WeightedProbe weighted)
                            return null;
                        return new Feasibility(weighted.Rows);
                    }

                    internal IReadOnlyList<string> ValidateErrors() => Rows > 0 ? Array.Empty<string>() : new[] { "no rows" };
                }

                internal sealed record Measured(int Cohort, Feasibility? Feasibility = null);

                internal static class Checker
                {
                    private static bool Report(string message) { Console.Error.WriteLine(message); return true; }

                    public static void Check(IProbe probe, string note)
                    {
                        var measured = new Measured(3, Feasibility.From(probe));
            // BEGIN_CITED
                        foreach (var error in measured.Feasibility?.ValidateErrors() ?? [])   // <- MUST-NOT-FIRE here
                            _ = Report(error + note);
            // END_CITED
                    }
                }
            }
            """";

        private const string Source1352 =
            """"
            using System;

            namespace CanonicalCase_1352
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Count(int[]? values)
                    {
                        var copy = values;
                        return (copy ?? []).Length;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1353 =
            """"
            using System;

            namespace CanonicalCase_1353
            {
                internal static class Holder
                {
                    private static int[]? Load() => null;

            // BEGIN_CITED
                    public static int Count(int[]? values, bool reload)
                    {
                        var copy = values;
                        if (reload)
                            copy = Load();
                        return (copy ?? []).Length;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1240")]
        public Task CC1240Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1240",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1240);

        [Fact(DisplayName = "CC-1241")]
        public Task CC1241Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1241",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1241);

        [Fact(DisplayName = "CC-1242")]
        public Task CC1242Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1242",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1242);

        [Fact(DisplayName = "CC-1243")]
        public Task CC1243Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1243",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1243);

        [Fact(DisplayName = "CC-1244")]
        public Task CC1244Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1244",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1244);

        [Fact(DisplayName = "CC-1245")]
        public Task CC1245Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1245",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1245);

        [Fact(DisplayName = "CC-1246")]
        public Task CC1246Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1246",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1246);

        [Fact(DisplayName = "CC-1247")]
        public Task CC1247Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1247",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightUntypedReadError,
                Source1247,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1248")]
        public Task CC1248Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1248",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightUntypedReadError,
                Source1248,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1249")]
        public Task CC1249Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1249",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1249,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1250")]
        public Task CC1250Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1250",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1250,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1251")]
        public Task CC1251Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1251",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1251,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1252")]
        public Task CC1252Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1252",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1252,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1253")]
        public Task CC1253Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1253",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1253,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1254")]
        public Task CC1254Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1254",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1254,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1255")]
        public Task CC1255Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1255",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1255,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1256")]
        public Task CC1256Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1256",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1256);

        [Fact(DisplayName = "CC-1257")]
        public Task CC1257Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1257",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1257);

        [Fact(DisplayName = "CC-1258")]
        public Task CC1258Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1258",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1258);

        [Fact(DisplayName = "CC-1259")]
        public Task CC1259Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1259",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1259);

        [Fact(DisplayName = "CC-1260")]
        public Task CC1260Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1260",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1260);

        [Fact(DisplayName = "CC-1261")]
        public Task CC1261Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1261",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitNamedConstantMessage,
                Source1261);

        [Fact(DisplayName = "CC-1262")]
        public Task CC1262Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1262",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1262);

        [Fact(DisplayName = "CC-1263")]
        public Task CC1263Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1263",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1263);

        [Fact(DisplayName = "CC-1264")]
        public Task CC1264Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1264",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1264);

        [Fact(DisplayName = "CC-1265")]
        public Task CC1265Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1265",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1265);

        [Fact(DisplayName = "CC-1266")]
        public Task CC1266Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1266",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1266);

        [Fact(DisplayName = "CC-1267")]
        public Task CC1267Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1267",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1267);

        [Fact(DisplayName = "CC-1268")]
        public Task CC1268Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1268",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1268);

        [Fact(DisplayName = "CC-1269")]
        public Task CC1269Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1269",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1269);

        [Fact(DisplayName = "CC-1270")]
        public Task CC1270Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1270",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass4,
                Source1270,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1271")]
        public Task CC1271Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1271",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1271,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1272")]
        public Task CC1272Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1272",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1272);

        [Fact(DisplayName = "CC-1273")]
        public Task CC1273Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1273",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1273);

        [Fact(DisplayName = "CC-1275")]
        public Task CC1275Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1275",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2LoopInvariant,
                Source1275);

        [Fact(DisplayName = "CC-1276")]
        public Task CC1276Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1276",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2LoopInvariant,
                Source1276);

        [Fact(DisplayName = "CC-1277")]
        public Task CC1277Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1277",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1277);

        [Fact(DisplayName = "CC-1278")]
        public Task CC1278Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1278",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2Duplicated,
                Source1278,
                isPackable: true);

        [Fact(DisplayName = "CC-1279")]
        public Task CC1279Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1279",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class2Duplicated,
                Source1279,
                isPackable: true);


        [Fact(DisplayName = "CC-1280")]
        public Task CC1280Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1280",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1280);

        [Fact(DisplayName = "CC-1281")]
        public Task CC1281Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1281",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1281);

        [Fact(DisplayName = "CC-1282")]
        public Task CC1282Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1282",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source1282);

        [Fact(DisplayName = "CC-1283")]
        public Task CC1283Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1283",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1283);

        [Fact(DisplayName = "CC-1284")]
        public Task CC1284Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1284",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1PartlyRedundant,
                Source1284);

        [Fact(DisplayName = "CC-1298")]
        public Task CC1298Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1298",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source1298);

        [Fact(DisplayName = "CC-1299")]
        public Task CC1299Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1299",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source1299);

        [Fact(DisplayName = "CC-1285")]
        public Task CC1285Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1285",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1285);

        [Fact(DisplayName = "CC-1352")]
        public Task CC1352Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1352",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
                Source1352);

        [Fact(DisplayName = "CC-1353")]
        public Task CC1353Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1353",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1353);
    }
}
