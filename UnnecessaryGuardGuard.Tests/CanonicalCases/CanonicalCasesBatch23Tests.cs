using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch23Tests
    {
        private const string Source1040 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1040
            {
                public unsafe partial class Name15 : Name21
                {
                    private readonly long value12;
                    private readonly long value13;
                    private readonly int value14;
                    private readonly long value15;
                    internal Name15(string value16, string value17, long value12, long value13, string value18, int value14, long value15, Name20 value19) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name19<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.NoInlining)]
                private void Name14(nint value1, uint value2, string value3)
                {
                    if (Name1 == 0   // <- MUST-NOT-FIRE here
                        && value1 == Name2
                        && value1 != 0
                        && (Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(Name3!), Name4).Name5 & ~Name6) == value2)
                    {
                        return;
                    }

                    Name7(value3);
                    if ((value2 & Name8) == 0)
                    {
                        Name9* value4 = (Name9*)(value1 & ~(nint)Name10);
                        if (!Name11(value4, value1, out uint* value5))
                        {
                            Name12(value2, 0, value3);
                        }

                        uint value6 = *value5;
                        if ((value6 & ~Name6) != value2)
                        {
                            Name12(value2, value6, value3);
                        }

                        GC.KeepAlive(this);
                        return;
                    }

                    int value7 = Name13(value1);
                    if (value7 < 0)
                    {
                        Name12(value2, 0, value3);
                    }

                    uint value8 = Name3![value7].Name5;
                    if ((value8 & ~Name6) != value2)
                    {
                        Name12(value2, value8, value3);
                    }

                    GC.KeepAlive(this);
                }
            // END_CITED
                    private const nuint Name10 = 65535U;
                    private const string Name16 = "…";
                    internal const uint Name8 = 1073741824U;
                    internal const uint Name6 = 2147483648U;
                    internal const uint Name17 = 1073741823U;
                    private Name20 Name18;
                    private int Name1;
                    private int Name4;
                    private nint Name2;
                    private Name19<TParam1>.Name22[]? Name3 = default!;
                    private int Name13(nint value20) { return default!; }
                    private bool Name11(Name9* value21, nint value22, scoped out uint* value23) { value23 = default!; return default!; }
                    public void Dispose() { }
                    private void Name7(string value24) { if (Name1 != 0) { throw new InvalidOperationException(value24); } }
                        [DoesNotReturn]
                private void Name12(uint value9, uint value10, string value11) =>
                    throw new Name15(
                        "…1",
                        Name16,
                        value12: value9 & Name17,
                        value13: value10 & Name17,
                        value11,
                        value14: (value10 & Name6) != 0 ? 1 : 0,
                        value15: 0,
                        Name18);
                    internal unsafe partial struct Name22
                    {
                        internal uint Name5;
                    }
                }
                public enum Name20
                {
                    Name23 = 0,
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name27 = 4,
                    Name28 = 5,
                    Name29 = 6,
                }
                public unsafe partial class Name21 : global::System.InvalidOperationException
                {
                    internal Name21(string value25, string value26, long value27, long value28, string value29, int value30, long value31, Name20 value32, global::System.Exception? value33 = default, int value34 = 0, int value35 = 0) { }
                }
                internal unsafe partial struct Name9
                {
                }
            }

            """";

        private const string Source1041 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1041
            {
                public unsafe partial class Name9<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name8(nint value1, uint value2)
                {
                    Name1--;
                    if ((value2 & Name2) == 0)   // <- MUST-NOT-FIRE here
                    {
                        if (Name3 is not null && Name4(value1))
                        {
                            GC.KeepAlive(this);
                            return;
                        }

                        *Name5(value1) &= ~Name6;
                        GC.KeepAlive(this);
                        return;
                    }

                    Name7(value1);
                    GC.KeepAlive(this);
                }
            // END_CITED
                    internal const uint Name2 = 1073741824U;
                    internal const uint Name6 = 2147483648U;
                    private int Name1;
                    private global::System.Collections.Generic.Dictionary<nint, int>? Name3 = default!;
                    private static uint* Name5(nint value3) { return default!; }
                    private void Name7(nint value4) { }
                    public void Dispose() { }
                    private bool Name4(nint value5) { return default!; }
                }
            }

            """";

        private const string Source1042 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1042
            {
                public unsafe partial class Name9<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name8(nint value1, uint value2)
                {
                    Name1--;
                    if ((value2 & Name2) == 0)
                    {
                        if (Name3 is not null && Name4(value1))   // <- MUST-NOT-FIRE here
                        {
                            GC.KeepAlive(this);
                            return;
                        }

                        *Name5(value1) &= ~Name6;
                        GC.KeepAlive(this);
                        return;
                    }

                    Name7(value1);
                    GC.KeepAlive(this);
                }
            // END_CITED
                    internal const uint Name2 = 1073741824U;
                    internal const uint Name6 = 2147483648U;
                    private int Name1;
                    private global::System.Collections.Generic.Dictionary<nint, int>? Name3 = default!;
                    private static uint* Name5(nint value3) { return default!; }
                    private void Name7(nint value4) { }
                    public void Dispose() { }
                    private bool Name4(nint value5) { return default!; }
                }
            }

            """";

        private const string Source1043 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1043
            {
                public unsafe partial class Name6<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name5(nint value1, int value2)
                {
                    int[]? value3 = Name1;
                    int value4 = Math.Max(8, (int)BitOperations.RoundUpToPowerOf2((uint)(Name2!.Length * 2)));
                    if (value3 is null || value3.Length < value4)   // <- MUST-NOT-FIRE here
                    {
                        Name3(value4);
                        return;
                    }

                    int value5 = value3.Length - 1;
                    int value6 = Name4(value1, value5);
                    while (value3[value6] != 0)
                    {
                        value6 = (value6 + 1) & value5;
                    }

                    value3[value6] = value2 + 1;
                }
            // END_CITED
                    private Name6<TParam1>.Name7[]? Name2 = default!;
                    private int[]? Name1 = default!;
                    private static int Name4(nint value7, int value8) { return default!; }
                    private void Name3(int value9) { }
                    public void Dispose() { }
                    internal unsafe partial struct Name7
                    {
                    }
                }
            }

            """";

        private const string Source1044 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1044
            {
                public unsafe partial class Name9<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name8(int value1)
                {
                    int[]? value2 = Name1;
                    if (value2 is null || value2.Length < value1)
                    {
                        value2 = Name1 = new int[value1];
                    }
                    else
                    {
                        value2.AsSpan().Clear();
                    }

                    Name2[]? value3 = Name3;
                    if (value3 is null || Name4 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    int value4 = value2.Length - 1;
                    Span<Name2> value5 = value3.AsSpan(0, Name4);
                    for (int value6 = 0; value6 < value5.Length; value6++)
                    {
                        ref readonly Name2 value7 = ref value5[value6];
                        if (value7.Name5 || value7.Name6 == 0)
                        {
                            continue;
                        }

                        int value8 = Name7(value7.Name6, value4);
                        while (value2[value8] != 0)
                        {
                            value8 = (value8 + 1) & value4;
                        }

                        value2[value8] = value6 + 1;
                    }
                }
            // END_CITED
                    private Name9<TParam1>.Name2[]? Name3 = default!;
                    private int[]? Name1 = default!;
                    private int Name4;
                    private static int Name7(nint value9, int value10) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name2
                    {
                        internal nint Name6;
                        internal bool Name5;
                    }
                }
            }

            """";

        private const string Source1045 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1045
            {
                public unsafe partial class Name9<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name8(int value1)
                {
                    int[]? value2 = Name1;
                    if (value2 is null || value2.Length < value1)
                    {
                        value2 = Name1 = new int[value1];
                    }
                    else
                    {
                        value2.AsSpan().Clear();
                    }

                    Name2[]? value3 = Name3;
                    if (value3 is null || Name4 == 0)
                    {
                        return;
                    }

                    int value4 = value2.Length - 1;
                    Span<Name2> value5 = value3.AsSpan(0, Name4);
                    for (int value6 = 0; value6 < value5.Length; value6++)
                    {
                        ref readonly Name2 value7 = ref value5[value6];
                        if (value7.Name5 || value7.Name6 == 0)   // <- MUST-FIRE here
                        {
                            continue;
                        }

                        int value8 = Name7(value7.Name6, value4);
                        while (value2[value8] != 0)
                        {
                            value8 = (value8 + 1) & value4;
                        }

                        value2[value8] = value6 + 1;
                    }
                }
            // END_CITED
                    private Name9<TParam1>.Name2[]? Name3 = default!;
                    private int[]? Name1 = default!;
                    private int Name4;
                    private static int Name7(nint value9, int value10) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name2
                    {
                        internal nint Name6;
                        internal bool Name5;
                    }
                }
            }

            """";

        private const string Source1046 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1046
            {
                public unsafe partial class Name26<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name25()
                {
                    Name1 = default;
                    Name2 = false;
                    Name3 = 0;
                    Name4 = 0;
                    Name5 = 0;
                    Name6[]? value1 = Name7;
                    if (value1 is null || Name8 == 0)
                    {
                        Name9?.AsSpan().Clear();
                        return;
                    }

                    int value2 = Math.Max(8, (int)BitOperations.RoundUpToPowerOf2((uint)(value1.Length * 2)));
                    int[]? value3 = Name9;
                    if (value3 is null || value3.Length < value2)
                    {
                        value3 = Name9 = new int[value2];
                    }
                    else
                    {
                        value3.AsSpan().Clear();
                    }

                    int value4 = value3.Length - 1;
                    Span<Name6> value5 = value1.AsSpan(0, Name8);
                    for (int value6 = 0; value6 < value5.Length; value6++)
                    {
                        ref Name6 value7 = ref value5[value6];
                        value7.Name10 = 0;
                        if (value7.Name11 || value7.Name12 == 0)   // <- MUST-NOT-FIRE here
                        {
                            value7.Name13 = -1;
                            continue;
                        }

                        int value8 = Name14(value7.Name12, value4);
                        while (value3[value8] != 0)
                        {
                            value8 = (value8 + 1) & value4;
                        }

                        value3[value8] = value6 + 1;
                        if (value7.Name15 == 0)
                        {
                            value7.Name13 = -1;
                            if ((value7.Name16 & (Name17 | Name18)) == 0 && (value7.Name16 & Name19) < Name20 - 1 && Name5 == 0)
                            {
                                Name5 = value6 + 1;
                            }

                            continue;
                        }

                        sbyte value9 = !value7.Name21
                            && value7.Name22 > 0
                            && BitOperations.IsPow2((uint)value7.Name22)
                            ? (sbyte)BitOperations.Log2((uint)value7.Name22)
                            : (sbyte)-1;
                        value7.Name13 = value9;
                        if (value9 < 0)
                        {
                            Name2 = true;
                        }
                        else if (!Name2 && (value7.Name16 & (Name17 | Name18)) == 0)
                        {
                            ref int value10 = ref Name23(value9);
                            value7.Name10 = value10;
                            value10 = value6 + 1;
                        }
                    }

                    if (Name2)
                    {
                        Name24();
                    }
                }
            // END_CITED
                    internal const uint Name17 = 1U;
                    internal const uint Name18 = 2147483648U;
                    internal const uint Name19 = 1073741823U;
                    internal const uint Name20 = 1073741822U;
                    private nint Name3;
                    private Name26<TParam1>.Name27 Name1;
                    private Name26<TParam1>.Name6[]? Name7 = default!;
                    private int[]? Name9 = default!;
                    private int Name8;
                    private int Name4;
                    private int Name5;
                    private bool Name2;
                    private ref int Name23(int value11) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<int>(); }
                    private static int Name14(nint value12, int value13) { return default!; }
                    private void Name24() { }
                    public void Dispose() { }
                    [global::System.Runtime.CompilerServices.InlineArray(31)]
                    private unsafe partial struct Name27
                    {
                        private int Name28;
                    }
                    internal unsafe partial struct Name6
                    {
                        internal nint Name12;
                        internal nuint Name15;
                        internal int Name22;
                        internal uint Name16;
                        internal int Name10;
                        internal sbyte Name13;
                        internal bool Name21;
                        internal bool Name11;
                    }
                }
            }

            """";

        private const string Source1047 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1047
            {
                public unsafe partial class Name26<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name25()
                {
                    Name1 = default;
                    Name2 = false;
                    Name3 = 0;
                    Name4 = 0;
                    Name5 = 0;
                    Name6[]? value1 = Name7;
                    if (value1 is null || Name8 == 0)
                    {
                        Name9?.AsSpan().Clear();
                        return;
                    }

                    int value2 = Math.Max(8, (int)BitOperations.RoundUpToPowerOf2((uint)(value1.Length * 2)));
                    int[]? value3 = Name9;
                    if (value3 is null || value3.Length < value2)
                    {
                        value3 = Name9 = new int[value2];
                    }
                    else
                    {
                        value3.AsSpan().Clear();
                    }

                    int value4 = value3.Length - 1;
                    Span<Name6> value5 = value1.AsSpan(0, Name8);
                    for (int value6 = 0; value6 < value5.Length; value6++)
                    {
                        ref Name6 value7 = ref value5[value6];
                        value7.Name10 = 0;
                        if (value7.Name11 || value7.Name12 == 0)
                        {
                            value7.Name13 = -1;
                            continue;
                        }

                        int value8 = Name14(value7.Name12, value4);
                        while (value3[value8] != 0)
                        {
                            value8 = (value8 + 1) & value4;
                        }

                        value3[value8] = value6 + 1;
                        if (value7.Name15 == 0)   // <- MUST-NOT-FIRE here
                        {
                            value7.Name13 = -1;
                            if ((value7.Name16 & (Name17 | Name18)) == 0 && (value7.Name16 & Name19) < Name20 - 1 && Name5 == 0)
                            {
                                Name5 = value6 + 1;
                            }

                            continue;
                        }

                        sbyte value9 = !value7.Name21
                            && value7.Name22 > 0
                            && BitOperations.IsPow2((uint)value7.Name22)
                            ? (sbyte)BitOperations.Log2((uint)value7.Name22)
                            : (sbyte)-1;
                        value7.Name13 = value9;
                        if (value9 < 0)
                        {
                            Name2 = true;
                        }
                        else if (!Name2 && (value7.Name16 & (Name17 | Name18)) == 0)
                        {
                            ref int value10 = ref Name23(value9);
                            value7.Name10 = value10;
                            value10 = value6 + 1;
                        }
                    }

                    if (Name2)
                    {
                        Name24();
                    }
                }
            // END_CITED
                    internal const uint Name17 = 1U;
                    internal const uint Name18 = 2147483648U;
                    internal const uint Name19 = 1073741823U;
                    internal const uint Name20 = 1073741822U;
                    private nint Name3;
                    private Name26<TParam1>.Name27 Name1;
                    private Name26<TParam1>.Name6[]? Name7 = default!;
                    private int[]? Name9 = default!;
                    private int Name8;
                    private int Name4;
                    private int Name5;
                    private bool Name2;
                    private ref int Name23(int value11) { return ref global::System.Runtime.CompilerServices.Unsafe.NullRef<int>(); }
                    private static int Name14(nint value12, int value13) { return default!; }
                    private void Name24() { }
                    public void Dispose() { }
                    [global::System.Runtime.CompilerServices.InlineArray(31)]
                    private unsafe partial struct Name27
                    {
                        private int Name28;
                    }
                    internal unsafe partial struct Name6
                    {
                        internal nint Name12;
                        internal nuint Name15;
                        internal int Name22;
                        internal uint Name16;
                        internal int Name10;
                        internal sbyte Name13;
                        internal bool Name21;
                        internal bool Name11;
                    }
                }
            }

            """";

        private const string Source1048 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1048
            {
                public unsafe partial class Name18<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private int Name17(int value1)
                {
                    Name1[]? value2 = Name2;
                    if (value2 is null)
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
                            if (value9 == value1)   // <- MUST-NOT-FIRE here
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

        private const string Source1049 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1049
            {
                public unsafe partial class Name21<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private (int Name1, int Name2, long Name3) Name20()
                {
                    int value1 = 0;
                    int value2 = 0;
                    long value3 = 0;
                    int value4 = Unsafe.SizeOf<TParam1>();

                    for (nint value5 = Name4; value5 != 0; value5 = ((Name5*)value5)->Name6)
                    {
                        Name5* value6 = (Name5*)value5;
                        value1++;
                        if (Name7(value6))
                        {
                            value2++;
                        }

                        long value7 = (1L << value6->Name8) * value4;
                        value3 = checked(value3 + (value6->Name9 - value6->Name10) * value7);
                    }

                    if (Name11 is not null)
                    {
                        foreach (ref readonly Name12 value8 in Name11.AsSpan(0, Name13))
                        {
                            if (value8.Name14 || value8.Name15 == 0)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            value1++;
                            if ((value8.Name16 & (Name17 | Name18)) == 0)
                            {
                                value2++;
                            }

                            value3 = checked(value3 + (long)value8.Name19 * value4);
                        }
                    }

                    return (value1, value2, value3);
                }
            // END_CITED
                    internal const uint Name17 = 1U;
                    internal const uint Name18 = 2147483648U;
                    private nint Name4;
                    private Name21<TParam1>.Name12[]? Name11 = default!;
                    private int Name13;
                    private static bool Name7(Name5* value9) { return default!; }
                    public void Dispose() { }
                    internal unsafe partial struct Name12
                    {
                        internal nuint Name15;
                        internal int Name19;
                        internal uint Name16;
                        internal bool Name14;
                    }
                }
                internal unsafe partial struct Name5
                {
                    internal int Name8;
                    internal int Name9;
                    internal int Name10;
                    internal nint Name6;
                }
            }

            """";

        private const string Source1050 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1050
            {
                internal static unsafe partial class Name26
                {
                    internal static void Name27(ref long value14, long value15, ref bool value16) { }
                }
                public unsafe partial class Name31<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                internal nuint Name30(nuint value1)
                {
                    Name1(nameof(Name2));
                    Name3(nameof(Name2));
                    Name4(ref Name5);
                    nuint value2 = 0;

                    nint value3 = 0;
                    ulong value4 = 0;
                    nint value5 = Name6;
                    while (value5 != 0 && value2 < value1)
                    {
                        Name7* value6 = (Name7*)value5;
                        nint value7 = value6->Name8;
                        if (Name9(value6))
                        {
                            Name10(value6);
                            value6->Name11 = -1;
                            value4 |= 1UL << value6->Name12;
                            value6->Name8 = value3;
                            value3 = (nint)value6;
                            value2 = checked(value2 + Name13);
                        }

                        value5 = value7;
                    }

                    if (value3 != 0)
                    {
                        Name14(value4);
                        nint value8 = value3;
                        while (value8 != 0)
                        {
                            Name7* value9 = (Name7*)value8;
                            nint value10 = value9->Name8;
                            Name15(value9);
                            value8 = value10;
                        }
                    }

                    if (Name16 is not null)
                    {
                        bool value11 = false;
                        foreach (ref Name17 value12 in Name16.AsSpan(0, Name18))
                        {
                            if (value2 >= value1)   // <- MUST-NOT-FIRE here
                            {
                                break;
                            }

                            if (!value12.Name19
                                && value12.Name20 != 0
                                && (value12.Name21 & (Name22 | Name23)) == 0)
                            {
                                nuint value13 = value12.Name20;
                                Name24(ref value12);
                                value2 = checked(value2 + value13);
                                value11 = true;
                            }
                        }

                        if (value11)
                        {
                            Name25();
                        }
                    }

                    Name26.Name27(ref Name28, checked((long)value2), ref Name29);
                    return value2;
                }
            // END_CITED
                    internal const int Name13 = 65536;
                    internal const uint Name22 = 1U;
                    internal const uint Name23 = 2147483648U;
                    private long Name28;
                    private long Name5;
                    private bool Name29;
                    private nint Name6;
                    private Name31<TParam1>.Name17[]? Name16 = default!;
                    private int Name18;
                    private void Name25() { }
                    private void Name10(Name7* value17) { }
                    private void Name15(Name7* value18) { }
                    private void Name14(ulong value19) { }
                    private void Name24(ref Name31<TParam1>.Name17 value20) { }
                    private static bool Name9(Name7* value21) { return default!; }
                            public nuint Name2() =>
                    Name30(nuint.MaxValue);
                    public void Dispose() { }
                    private void Name3(string value22) { }
                    private void Name1(string value23) { }
                    private void Name4(ref long value24) { }
                    internal unsafe partial struct Name17
                    {
                        internal nuint Name20;
                        internal uint Name21;
                        internal bool Name19;
                    }
                }
                internal unsafe partial struct Name7
                {
                    internal int Name12;
                    internal int Name11;
                    internal nint Name8;
                }
            }

            """";

        private const string Source1051 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1051
            {
                public unsafe partial class Name22<TParam1> : global::System.IDisposable where TParam1 : unmanaged
                {
            // BEGIN_CITED
                private void Name21()
                {
                    if (Name1 is null)
                    {
                        return;
                    }

                    bool value1 = false;
                    foreach (ref Name2 value2 in Name1.AsSpan(0, Name3))
                    {
                        if (value2.Name4   // <- MUST-NOT-FIRE here
                            || value2.Name5 == 0
                            || (value2.Name6 & (Name7 | Name8)) != 0)
                        {
                            continue;
                        }

                        if (Name9.Name10((void*)value2.Name11, value2.Name5, value2.Name12, Name13, Name14, value2.Name15))
                        {
                            Name16 -= checked((long)value2.Name5);
                            value2.Name11 = 0;
                            value2.Name5 = 0;
                            value2.Name17 = 0;
                            value2.Name18 = 0;
                            value2.Name19 = -1;
                            value2.Name4 = true;
                            value1 = true;
                        }
                    }

                    if (value1)
                    {
                        Name20();
                    }
                }
            // END_CITED
                    public long Name14 { get; }
                    internal const uint Name7 = 1U;
                    internal const uint Name8 = 2147483648U;
                    private Name23? Name13 = default!;
                    private long Name16;
                    private Name22<TParam1>.Name2[]? Name1 = default!;
                    private int Name3;
                    private void Name20() { }
                    private void Name31()
                    {
                        Name21();
                        if (Name1 is null)
                        {
                            return;
                        }

                        foreach (ref Name2 value1 in Name1.AsSpan(0, Name3))
                        {
                            _ = Name9.Name10((void*)value1.Name11, value1.Name5, value1.Name12, Name13, Name16, value1.Name15);
                            value1 = default;
                        }
                    }
                    public void Dispose() { }
                    internal unsafe partial struct Name2
                    {
                        internal nint Name11;
                        internal nuint Name5;
                        internal int Name17;
                        internal uint Name6;
                        internal int Name18;
                        internal long Name12;
                        internal long Name15;
                        internal sbyte Name19;
                        internal bool Name4;
                    }
                }
                public unsafe partial class Name23
                {
                }
                internal static unsafe partial class Name9
                {
                    internal static bool Name10(void* value3, nuint value4, long value5, Name23? value6, long value7, long value8) { return default!; }
                }
            }

            """";

        private const string Source1052 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1052
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                public abstract unsafe partial class Name13
                {
            // BEGIN_CITED
                private (int Name1, int Name2, long Name3) Name12(int value1)
                {
                    int value2 = 0;
                    int value3 = 0;
                    long value4 = 0;
                    foreach (ref readonly Name4.Name5 value5 in Name6.AsSpan())
                    {
                        if (value5.Name7 == 0)   // <- MUST-FIRE here
                        {
                            continue;
                        }
                        value2++;
                        value3 += Name8(value5) ? 1 : 0;
                        value4 += checked((long)value5.Name9 * Name10.Name11 * value1);
                    }
                    return (value2, value3, value4);
                }
            // END_CITED
                    private protected readonly Name4.Name5[] Name6 = OpaqueStub.Value<Name4.Name5[]>();
                    private protected readonly Name14 Name10;
                    private bool Name8(in Name4.Name5 value6) => OpaqueStub.Value<bool>();
                }
                public unsafe readonly partial record struct Name14
                {
                    internal int Name11 { get; }
                }
                internal static unsafe partial class Name4
                {
                    internal unsafe readonly partial struct Name5
                    {
                        internal readonly nuint Name7;
                        internal readonly int Name9;
                    }
                }
            }

            """";

        private const string Source1053 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1053
            {
                internal static unsafe partial class Name14
                {
                    internal static void Name15(ref long value8, long value9, ref bool value10) { }
                }
                public abstract unsafe partial class Name21
                {
            // BEGIN_CITED
                private protected nuint Name20(nuint value1)
                {
                    Name1("…1");
                    Name2("…2");
                    Name3(ref Name4);
                    nuint value2 = 0;
                    foreach (ref Name5.Name6 value3 in Name7.AsSpan())
                    {
                        if (value2 >= value1 || value3.Name8 == 0 || !Name9(value3))   // <- MUST-NOT-FIRE here
                        {
                            continue;
                        }
                        value2 = checked(value2 + value3.Name8);
                        Name10.AsSpan(value3.Name11, value3.Name12).Clear();
                        Name13(ref value3, value4: true);
                    }
                    Name14.Name15(ref Name16, checked((long)value2), ref Name17);
                    Name18 = -1;
                    
                    
                    foreach (ref readonly Name5.Name6 value5 in Name7.AsSpan())
                    {
                        if (value5.Name8 == 0)
                        {
                            continue;
                        }
                        int value6 = value5.Name11 + value5.Name12;
                        for (int value7 = value5.Name11; value7 < value6; value7++)
                        {
                            if (Name10[value7].Name19 >= -1)
                            {
                                Name10[value7].Name19 = Name18;
                                Name18 = value7;
                            }
                        }
                    }
                    return value2;
                }
            // END_CITED
                    private protected readonly Name5.Name22[] Name10 = default!;
                    private protected readonly Name5.Name6[] Name7 = default!;
                    private protected int Name18;
                    private protected long Name16;
                    private protected long Name4;
                    private protected bool Name17;
                    private protected void Name2(string value11) { }
                    private protected void Name1(string value12) { }
                    private bool Name9(in Name5.Name6 value13) { return default!; }
                    private void Name13(ref Name5.Name6 value14, bool value4 = false) { }
                    private protected void Name3(ref long value15) { }
                }
                internal static unsafe partial class Name5
                {
                    internal unsafe partial struct Name22
                    {
                        internal int Name19;
                    }
                    internal unsafe readonly partial struct Name6
                    {
                        internal readonly nuint Name8;
                        internal readonly int Name11;
                        internal readonly int Name12;
                    }
                }
            }

            """";

        private const string Source1054 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1054
            {
                internal static unsafe partial class Name14
                {
                    internal static void Name15(ref long value8, long value9, ref bool value10) { }
                }
                public abstract unsafe partial class Name21
                {
            // BEGIN_CITED
                private protected nuint Name20(nuint value1)
                {
                    Name1("…1");
                    Name2("…2");
                    Name3(ref Name4);
                    nuint value2 = 0;
                    foreach (ref Name5.Name6 value3 in Name7.AsSpan())
                    {
                        if (value2 >= value1 || value3.Name8 == 0 || !Name9(value3))
                        {
                            continue;
                        }
                        value2 = checked(value2 + value3.Name8);
                        Name10.AsSpan(value3.Name11, value3.Name12).Clear();
                        Name13(ref value3, value4: true);
                    }
                    Name14.Name15(ref Name16, checked((long)value2), ref Name17);
                    Name18 = -1;
                    
                    
                    foreach (ref readonly Name5.Name6 value5 in Name7.AsSpan())
                    {
                        if (value5.Name8 == 0)   // <- MUST-FIRE here
                        {
                            continue;
                        }
                        int value6 = value5.Name11 + value5.Name12;
                        for (int value7 = value5.Name11; value7 < value6; value7++)
                        {
                            if (Name10[value7].Name19 >= -1)
                            {
                                Name10[value7].Name19 = Name18;
                                Name18 = value7;
                            }
                        }
                    }
                    return value2;
                }
            // END_CITED
                    private protected readonly Name5.Name22[] Name10 = [];
                    private protected readonly Name5.Name6[] Name7 = [];
                    private protected int Name18 = -1;
                    private protected long Name16;
                    private protected long Name4;
                    private protected bool Name17;
                    private protected Name21(int slotCount, int slotCapacity, int slotsPerPage, int elementSize)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slotCount);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slotCapacity);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slotsPerPage);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(elementSize);
                        nuint stride = checked((nuint)slotCapacity * (nuint)elementSize);
                        Name5.Acquire(slotCount, slotsPerPage, stride, out Name10, out Name7);
                        Name18 = slotCount - 1;
                    }
                    private protected void Name2(string value11) { }
                    private protected void Name1(string value12) { }
                    private bool Name9(in Name5.Name6 value13)
                    {
                        foreach (ref readonly Name5.Name22 slab in Name10.AsSpan(value13.Name11, value13.Name12))
                        {
                            if (slab.Name19 < -1)
                                return false;
                        }
                        return true;
                    }
                    private void Name13(ref Name5.Name6 value14, bool value4 = false)
                    {
                        if (value14.Name8 == 0)
                            return;
                        NativeMemory.AlignedFree((void*)value14.Pointer);
                        value14 = default;
                    }
                    private protected void Name3(ref long value15) { value15++; }
                }
                internal static unsafe partial class Name5
                {
                    internal static void Acquire(int slotCount, int slotsPerPage, nuint stride, out Name22[] slots, out Name6[] pages)
                    {
                        slots = new Name22[slotCount];
                        pages = new Name6[1 + (slotCount - 1) / slotsPerPage];
                        int prepared = 0;
                        foreach (ref Name6 page in pages.AsSpan())
                        {
                            int first = prepared;
                            int count = Math.Min(slotsPerPage, slotCount - first);
                            nuint bytes = checked(stride * (nuint)count);
                            void* mem = NativeMemory.AlignedAlloc(bytes, 64);
                            page = new Name6((IntPtr)mem, bytes, first, count);
                            prepared += count;
                        }
                    }
                    internal unsafe partial struct Name22
                    {
                        internal int Name19;
                    }
                    internal unsafe readonly partial struct Name6
                    {
                        internal Name6(IntPtr pointer, nuint allocationBytes, int firstSlot, int slotCount)
                        {
                            Pointer = pointer;
                            Name8 = allocationBytes;
                            Name11 = firstSlot;
                            Name12 = slotCount;
                        }
                        internal readonly IntPtr Pointer;
                        internal readonly nuint Name8;
                        internal readonly int Name11;
                        internal readonly int Name12;
                    }
                }
            }

            """";

        private const string Source1055 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1055
            {
                internal static unsafe partial class Name1
                {
                    internal unsafe readonly partial struct Name2
                    {
                        internal readonly nint Name4;
                        internal readonly nuint Name3;
                        internal readonly long Name14;
                        internal readonly long Name11;
                    }
                }
                internal static unsafe partial class Name12
                {
                    internal static void Name13(nuint value16, bool value4, long value17) { }
                }
                public unsafe readonly partial record struct Name29
                {
                    internal Name29(long value18, long value19, long value20, long? value21, Name8 value22, nuint value23, nuint value24, long value25, long value26, long value27 = 0L) { }
                    public long? Name32 { get; init; }
                }
                public abstract unsafe partial class Name34
                {
            // BEGIN_CITED
                private void Name16(ref Name1.Name2 value1, bool value2 = false)
                {
                    if (value1.Name3 == 0)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }
                    nuint value3 = value1.Name3;
                    NativeMemory.AlignedFree((void*)value1.Name4);
                    Name5?.Name6(value3, Name7,
                        value2 ? Name8.Name9 : Name8.Name10,
                        value1.Name11);
                    Name12.Name13(value3, value4: false, value1.Name14);
                    Name15 -= checked((long)value3);
                    value1 = default;
                }
            // END_CITED
                    private protected Name35? Name5 = default!;
                    private protected long Name15;
                    private protected readonly long Name7;
                }
                public unsafe partial class Name35
                {
                    private readonly global::System.Threading.Lock Name17 = default!;
                    private readonly Name29[] Name24 = default!;
                    private int Name28;
                    private int Name33;
                    private long Name25;
                    private bool Name26;
                    private long Name18;
                    private long Name31;
                    private long Name21;
                    private long Name19;
                    public long Name30 { get; }
                        internal void Name6(nuint value5, long value6 = 0,
                    Name8 value7 = Name8.Name10, long value8 = 0)
                {
                    if (value5 == 0)
                    {
                        return;
                    }

                    long value9 = checked((long)value5);
                    lock (Name17)
                    {
                        if (value9 > Name18 || Name19 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name18 -= value9;
                        Name19--;
                        Name20(ref Name21);
                        Name22(value7, value6, value5, value10: value8);
                    }

                    Name23();
                }
                    private void Name23() { }
                        private void Name22(Name8 value11, long value12, nuint value13,
                    nuint value14 = 0, long value10 = 0, long? value15 = null)
                {
                    if (Name24.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name25 == long.MaxValue)
                    {
                        Name26 = true;
                        Name27();
                        return;
                    }
                    Name25++;
                    Name24[Name28] = new Name29(
                        Name25, System.Diagnostics.Stopwatch.GetTimestamp(), Name30,
                        value12 == 0 ? null : value12, value11, value13, value14,
                        Name18, Name31, value10)
                    { Name32 = value15 };
                    Name28++;
                    if (Name28 == Name24.Length)
                    {
                        Name28 = 0;
                    }
                    if (Name33 == Name24.Length)
                    {
                        Name27();
                    }
                    else
                    {
                        Name33++;
                    }
                }
                    private void Name27() { }
                    private void Name20(ref long value28) { }
                }
                public enum Name8
                {
                    Name36 = 0,
                    Name37 = 1,
                    Name38 = 2,
                    Name10 = 3,
                    Name39 = 4,
                    Name40 = 5,
                    Name41 = 6,
                    Name42 = 7,
                    Name9 = 8,
                    Name43 = 9,
                    Name44 = 10,
                    Name45 = 11,
                    Name46 = 12,
                    Name47 = 13,
                    Name48 = 14,
                    Name49 = 15,
                    Name50 = 16,
                    Name51 = 17,
                    Name52 = 18,
                    Name53 = 19,
                    Name54 = 20,
                    Name55 = 21,
                    Name56 = 22,
                    Name57 = 23,
                    Name58 = 24,
                    Name59 = 25,
                    Name60 = 26,
                    Name61 = 27,
                    Name62 = 28,
                    Name63 = 29,
                    Name64 = 30,
                    Name65 = 31,
                    Name66 = 32,
                    Name67 = 33,
                    Name68 = 34,
                    Name69 = 35,
                    Name70 = 36,
                }
            }

            """";

        private const string Source1056 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1056
            {
                public unsafe readonly partial record struct Name1
                {
                    public int Name9 { get; }
                    public int Name10 { get; }
                }
                public unsafe partial class Name13 : Name55
                {
                    internal Name13(nuint value45, string value46, long value47, string value48, Name5 value49, global::System.Exception? value50 = default) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                internal static unsafe partial class Name14
                {
                    internal const nuint Name15 = 64U;
                }
                internal static unsafe partial class Name16
                {
                    internal static long Name17(nuint value51, bool value19) { return default!; }
                    internal static void Name23(nuint value52, bool value24, long value53) { }
                }
                public enum Name19
                {
                    Name56 = 0,
                    Name57 = 1,
                    Name58 = 2,
                    Name29 = 3,
                    Name59 = 4,
                    Name60 = 5,
                    Name20 = 6,
                    Name61 = 7,
                    Name62 = 8,
                    Name63 = 9,
                    Name64 = 10,
                    Name65 = 11,
                    Name66 = 12,
                    Name67 = 13,
                    Name68 = 14,
                    Name69 = 15,
                    Name70 = 16,
                    Name71 = 17,
                    Name72 = 18,
                    Name73 = 19,
                    Name74 = 20,
                    Name75 = 21,
                    Name76 = 22,
                    Name77 = 23,
                    Name78 = 24,
                    Name79 = 25,
                    Name80 = 26,
                    Name81 = 27,
                    Name82 = 28,
                    Name83 = 29,
                    Name84 = 30,
                    Name85 = 31,
                    Name86 = 32,
                    Name87 = 33,
                    Name88 = 34,
                    Name89 = 35,
                    Name90 = 36,
                }
                public unsafe partial class Name2
                {
                    private readonly global::System.Threading.Lock Name38 = default!;
                    private readonly Name50[] Name45 = default!;
                    private int Name49;
                    private int Name53;
                    private long Name46;
                    private bool Name47;
                    private long Name39;
                    private long Name51;
                    private long Name42;
                    private long Name40;
                    public long Name35 { get; }
                    public long Name36 { get; }
                        internal void Name6(nuint value27, long value28 = 0)
                {
                    if (!Name33(value27, out long value29, value28))
                    {
                        throw new Name34(
                            Name35, Name36, value27, value29);
                    }
                }
                    internal bool Name33(nuint value54, scoped out long value55, long value56 = 0L) { value55 = default!; return default!; }
                    internal void Name18(nuint value57, long value58 = 0L, Name19 value59 = (Name19)1, long value60 = 0L) { }
                    internal void Name25(nuint value61, long value62 = 0L) { }
                        internal void Name28(nuint value34, long value35 = 0,
                    Name19 value36 = Name19.Name29, long value37 = 0)
                {
                    if (value34 == 0)
                    {
                        return;
                    }

                    long value38 = checked((long)value34);
                    lock (Name38)
                    {
                        if (value38 > Name39 || Name40 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name39 -= value38;
                        Name40--;
                        Name41(ref Name42);
                        Name43(value36, value35, value34, value39: value37);
                    }

                    Name44();
                }
                    private void Name44() { }
                    internal void Name24(nuint value63, long value64) { }
                        private void Name43(Name19 value40, long value41, nuint value42,
                    nuint value43 = 0, long value39 = 0, long? value44 = null)
                {
                    if (Name45.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name46 == long.MaxValue)
                    {
                        Name47 = true;
                        Name48();
                        return;
                    }
                    Name46++;
                    Name45[Name49] = new Name50(
                        Name46, System.Diagnostics.Stopwatch.GetTimestamp(), Name35,
                        value41 == 0 ? null : value41, value40, value42, value43,
                        Name39, Name51, value39)
                    { Name52 = value44 };
                    Name49++;
                    if (Name49 == Name45.Length)
                    {
                        Name49 = 0;
                    }
                    if (Name53 == Name45.Length)
                    {
                        Name48();
                    }
                    else
                    {
                        Name53++;
                    }
                }
                    private void Name48() { }
                    private void Name41(ref long value65) { }
                }
                public unsafe partial class Name34 : global::System.InvalidOperationException
                {
                    internal Name34(long value66, long value67, nuint value68, long value69) { }
                }
                public enum Name5
                {
                    Name11 = 0,
                    Name91 = 1,
                    Name92 = 2,
                    Name93 = 3,
                    Name94 = 4,
                    Name95 = 5,
                    Name96 = 6,
                }
                public unsafe readonly partial record struct Name50
                {
                    internal Name50(long value70, long value71, long value72, long? value73, Name19 value74, nuint value75, nuint value76, long value77, long value78, long value79 = 0L) { }
                    public long? Name52 { get; init; }
                }
                internal static unsafe partial class Name54
                {
            // BEGIN_CITED
                internal static void Name32(Name1 value1, nuint value2,
                    nuint value3, Name2? value4, long value5,
                    out Name3[] value6, out Name4[] value7, out Name5 value8)
                {
                    value6 = [];
                    value7 = [];
                    value8 = default;
                    value4?.Name6(value3, value5);
                    nuint value9 = value3;
                    bool value10 = false;
                    int value11 = 0;
                    long value12 = 0;
                    try
                    {
                        Name7.Name8("…1", 1, "…2");
                        value6 = new Name3[value1.Name9];
                        value7 = new Name4[1 + (value1.Name9 - 1) / value1.Name10];
                        value8 = Name5.Name11;
                        foreach (ref Name4 value20 in value7.AsSpan())
                        {
                            value12 = checked(value12 + 1);
                            Name7.Name8("…3",
                                checked((int)value12 + 1), "…4");
                            int value13 = value11;
                            int value14 = Math.Min(value1.Name10, value1.Name9 - value13);
                            nuint value15 = checked(value2 * (nuint)value14);
                            void* value16 = null;
                            bool value17 = false;
                            long value18 = 0;
                            try
                            {
                                if (Name7.Name12())
                                {
                                    throw new Name13(value15, "…5", 0,
                                        "…6", value8);
                                }
                                
                                
                                value16 = NativeMemory.AlignedAlloc(value15, Name14.Name15);
                                if (value16 == null)
                                {
                                    throw new Name13(value15, "…7", 0,
                                        "…8", value8);
                                }
                                value18 = Name16.Name17(value15, value19: false);
                                value4?.Name18(value15, value5, Name19.Name20, value12);
                                value9 -= value15;
                                value17 = true;
                                value20 = new Name4((IntPtr)value16, value15, value13, value14, value18, value12);
                                
                                
                                byte* value21 = (byte*)value16;
                                for (int value22 = 0; value22 < value14; value22++)
                                {
                                    int value23 = value11++;
                                    value6[value23] = new Name3
                                    {
                                        Name21 = (IntPtr)value21,
                                        Name22 = value23 - 1
                                    };
                                    value21 += value2;
                                }
                            }
                            finally
                            {
                                if (!value17 && value16 != null)
                                {
                                    NativeMemory.AlignedFree(value16);
                                    Name16.Name23(value15, value24: false, value18);
                                }
                            }
                        }
                        Name7.Name8("…9",
                            value7.Length + 2, "…10");
                        value4?.Name24(value3, value5);
                        value10 = true;
                    }
                    catch (OutOfMemoryException value25)
                    {
                        throw new Name13(value3, "…11", 0,
                            "…12", value8, value25);
                    }
                    finally
                    {
                        if (value9 != 0)
                        {
                            value4?.Name25(value9, value5);
                        }
                        if (!value10)
                        {
                            Array.Clear(value6);
                            foreach (ref Name4 value26 in value7.AsSpan())
                            {
                                if (value26.Name26 == 0)   // <- MUST-FIRE here
                                {
                                    continue;
                                }
                                NativeMemory.AlignedFree((void*)value26.Name27);
                                value4?.Name28(value26.Name26, value5,
                                    Name19.Name29, value26.Name30);
                                Name16.Name23(value26.Name26,
                                    value24: false, value26.Name31);
                                value26 = default;
                            }
                        }
                    }
                }
            // END_CITED
                    internal unsafe partial struct Name3
                    {
                        internal nint Name21;
                        internal int Name22;
                    }
                    internal unsafe readonly partial struct Name4
                    {
                        internal Name4(nint value80, nuint value81, int value82, int value83, long value84, long value85) { }
                        internal readonly nint Name27;
                        internal readonly nuint Name26;
                        internal readonly long Name31;
                        internal readonly long Name30;
                    }
                }
                public unsafe partial class Name55 : global::System.InvalidOperationException
                {
                    internal Name55(string value86, string value87, long value88, long value89, string value90, int value91, long value92, Name5 value93, global::System.Exception? value94 = default, int value95 = 0, int value96 = 0) { }
                }
                internal static unsafe partial class Name7
                {
                    private static int Name37;
                    internal static bool Name12() { return default!; }
                        internal static void Name8(
                    string value30,
                    int value31,
                    string value32)
                {
                    int value33 = Volatile.Read(
                        ref Name37);
                    if (value33 != value31
                        || Interlocked.CompareExchange(
                            ref Name37,
                            0,
                            value33) != value33)
                    {
                        return;
                    }

                    throw new InvalidOperationException(
                        $"…1{value30}…2{value32}…3");
                }
                }
            }

            """";

        private const string Source1057 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1057
            {
                internal static unsafe partial class Name12
                {
                    internal static void Name13(nuint value19, bool value8, long value20) { }
                }
                public enum Name23
                {
                    Name44 = 0,
                    Name45 = 1,
                    Name46 = 2,
                    Name24 = 3,
                    Name47 = 4,
                    Name48 = 5,
                    Name49 = 6,
                    Name50 = 7,
                    Name51 = 8,
                    Name52 = 9,
                    Name53 = 10,
                    Name54 = 11,
                    Name55 = 12,
                    Name56 = 13,
                    Name57 = 14,
                    Name58 = 15,
                    Name59 = 16,
                    Name60 = 17,
                    Name61 = 18,
                    Name62 = 19,
                    Name63 = 20,
                    Name64 = 21,
                    Name65 = 22,
                    Name66 = 23,
                    Name67 = 24,
                    Name68 = 25,
                    Name69 = 26,
                    Name70 = 27,
                    Name71 = 28,
                    Name72 = 29,
                    Name73 = 30,
                    Name74 = 31,
                    Name75 = 32,
                    Name76 = 33,
                    Name77 = 34,
                    Name78 = 35,
                    Name79 = 36,
                }
                public unsafe readonly partial record struct Name37
                {
                    internal Name37(long value21, long value22, long value23, long? value24, Name23 value25, nuint value26, nuint value27, long value28, long value29, long value30 = 0L) { }
                    public long? Name40 { get; init; }
                }
                internal unsafe partial class Name42
                {
            // BEGIN_CITED
                
                
                
                private void Name22(Name1* value1)
                {
                    Name1* value2 = Name2;
                    while (value2 != null)
                    {
                        Name1* value3 = value2->Name3;
                        if (value2 != value1)
                        {
                            nuint value4 = value2->Name4;
                            long value5 = value2->Name5;
                            int value6 = value2->Name6;
                            if (!Name7.Name8(value2, value4, value5, Name9, Name10, value6))
                            {
                                NativeMemory.AlignedFree(value2);
                                Name9?.Name11(value4, Name10, value7: value6);
                                Name12.Name13(value4, value8: false, value5);
                            }
                        }

                        value2 = value3;
                    }

                    if (value1 == null)   // <- MUST-NOT-FIRE here
                    {
                        Name2 = null;
                        Name14 = null;
                        Name15 = null;
                        Name16 = null;
                        Name17 = 0;
                        Name18 = 0;
                        Name19();
                        return;
                    }

                    
                    
                    
                    value1->Name3 = null;
                    value1->Name6 = 1;
                    value1->Name20 = 0;
                    Name21 = 0;
                    Name2 = value1;
                    Name14 = value1;
                    Name17 = 1;
                    Name18 = checked((long)value1->Name4);
                }
            // END_CITED
                    private Name43? Name9 = default!;
                    internal long Name10 { get; set; }
                    private Name42.Name1* Name2;
                    private Name42.Name1* Name14;
                    private byte* Name15;
                    private byte* Name16;
                    private long Name18;
                    private int Name17;
                    private int Name21;
                    private void Name19() { }
                    private unsafe partial struct Name1
                    {
                        internal Name42.Name1* Name3;
                        internal nuint Name4;
                        internal long Name5;
                        internal int Name6;
                        internal uint Name20;
                    }
                }
                public unsafe partial class Name43
                {
                    private readonly global::System.Threading.Lock Name25 = default!;
                    private readonly Name37[] Name32 = default!;
                    private int Name36;
                    private int Name41;
                    private long Name33;
                    private bool Name34;
                    private long Name26;
                    private long Name39;
                    private long Name29;
                    private long Name27;
                    public long Name38 { get; }
                        internal void Name11(nuint value9, long value10 = 0,
                    Name23 value11 = Name23.Name24, long value7 = 0)
                {
                    if (value9 == 0)
                    {
                        return;
                    }

                    long value12 = checked((long)value9);
                    lock (Name25)
                    {
                        if (value12 > Name26 || Name27 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name26 -= value12;
                        Name27--;
                        Name28(ref Name29);
                        Name30(value11, value10, value9, value13: value7);
                    }

                    Name31();
                }
                    private void Name31() { }
                        private void Name30(Name23 value14, long value15, nuint value16,
                    nuint value17 = 0, long value13 = 0, long? value18 = null)
                {
                    if (Name32.Length == 0)
                    {
                        return;
                    }

                    
                    
                    if (Name33 == long.MaxValue)
                    {
                        Name34 = true;
                        Name35();
                        return;
                    }
                    Name33++;
                    Name32[Name36] = new Name37(
                        Name33, System.Diagnostics.Stopwatch.GetTimestamp(), Name38,
                        value15 == 0 ? null : value15, value14, value16, value17,
                        Name26, Name39, value13)
                    { Name40 = value18 };
                    Name36++;
                    if (Name36 == Name32.Length)
                    {
                        Name36 = 0;
                    }
                    if (Name41 == Name32.Length)
                    {
                        Name35();
                    }
                    else
                    {
                        Name41++;
                    }
                }
                    private void Name35() { }
                    private void Name28(ref long value31) { }
                }
                internal static unsafe partial class Name7
                {
                    internal static bool Name8(void* value32, nuint value33, long value34, Name43? value35, long value36, long value37) { return default!; }
                }
            }

            """";

        private const string Source1058 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1058
            {
                public unsafe partial class Name20 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static ulong Name19(Name1* value1, ulong value2)
                {
                    if (Volatile.Read(ref value1->Name2) != Name3 || Volatile.Read(ref value1->Name4) != Name5)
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

                        if (Interlocked.CompareExchange(ref value1->Name14, Name15, value6) == value6)   // <- MUST-NOT-FIRE here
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

        private const string Source1059 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1059
            {
                public unsafe readonly partial struct Name1 : global::System.IEquatable<Name1>
                {
                    public bool Name9 { get; }
                    internal uint Name3 { get; }
                    internal int Name4 { get; }
                    public bool Equals(Name1 value14) { return default!; }
                }
                public unsafe partial class Name10 : Name23
                {
                    internal Name10(string value15, string value16) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name11 : Name23
                {
                    private readonly long value6;
                    private readonly long value7;
                    private readonly int value8;
                    private readonly long value9;
                    internal Name11(string value17, string value18, long value6, long value7, string value19, int value8, long value9, Name19 value20) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public enum Name19
                {
                    Name24 = 0,
                    Name25 = 1,
                    Name26 = 2,
                    Name27 = 3,
                    Name20 = 4,
                    Name28 = 5,
                    Name29 = 6,
                }
                public unsafe partial class Name21 : Name23
                {
                    private readonly int value12;
                    private readonly long value13;
                    internal Name21(string value21, string value22, long value23, long value24, string value25, int value12, long value13, Name19 value26) : base(default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, default!) { }
                }
                public unsafe partial class Name22 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal void Name7(Name1 value1, string value2)
                {
                    uint value3 = Name2;
                    if (value3 != 0   // <- MUST-NOT-FIRE here
                        && value1.Name3 == value3
                        && (uint)value1.Name4 < (uint)Name5)
                    {
                        return;
                    }

                    _ = Name6(value1, value2);
                }
            // END_CITED
                    private const string Name12 = "…";
                    private Name19 Name14;
                    private uint Name2;
                    private long Name13;
                    private Name22.Name15* Name16;
                    private int Name5;
                    public void Dispose() { }
                        [MethodImpl(MethodImplOptions.NoInlining)]
                private ReadOnlySpan<byte> Name6(Name1 value4, string value5)
                {
                    Name8(value5);
                    if (value4.Name9)
                    {
                        throw new Name10(nameof(Name1), value5);
                    }

                    if (value4.Name3 != Name2 || (uint)value4.Name4 >= (uint)Name5)
                    {
                        throw new Name11(
                            $"…1{value5}…2",
                            Name12,
                            value6: 0,
                            value7: Name13,
                            value5,
                            value8: 0,
                            value9: 0,
                            Name14);
                    }

                    Name15* value10 = Name16 + value4.Name4;
                    return new ReadOnlySpan<byte>(value10->Name17, value10->Name18);
                }
                        [MethodImpl(MethodImplOptions.NoInlining)]
                private void Name8(string value11)
                {
                    if (Name14 == Name19.Name20)
                    {
                        throw new Name21(
                            $"…1{value11}…2",
                            Name12,
                            Name13,
                            Name13,
                            value11,
                            value12: 0,
                            value13: 0,
                            Name14);
                    }
                }
                    private unsafe partial struct Name15
                    {
                        internal byte* Name17;
                        internal int Name18;
                    }
                }
                public unsafe partial class Name23 : global::System.InvalidOperationException
                {
                    internal Name23(string value27, string value28, long value29, long value30, string value31, int value32, long value33, Name19 value34, global::System.Exception? value35 = default, int value36 = 0, int value37 = 0) { }
                }
            }

            """";

        private const string Source1060 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1060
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
                            if (value10.Name7 == 0)   // <- MUST-NOT-FIRE here
                            {
                                break;
                            }

                            if (value10.Name7 == value2)
                            {
                                Name5* value11 = value9 + value10.Name8;
                                if (value11->Name9 == value1.Length && value11->Name10 == value3 && Name11(value11->Name12, value1))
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

        private const string Source1061 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1061
            {
                public unsafe readonly partial struct Name1 : global::System.IEquatable<Name1>
                {
                    internal Name1(uint value16, int value17) { }
                    public bool Equals(Name1 value18) { return default!; }
                }
                public unsafe partial class Name21 : global::System.IDisposable
                {
            // BEGIN_CITED
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                internal Name1 Name19(scoped ReadOnlySpan<byte> value1, uint value2, ulong value3)
                {
                    int value4 = Name2;
                    if (value4 != 0)
                    {
                        uint value5 = (uint)value4 - 1;
                        uint value6 = value2 & value5;
                        Name3* value7 = Name4;
                        Name5* value8 = Name6;
                        while (true)
                        {
                            Name3 value9 = value7[value6];
                            if (value9.Name7 == 0)   // <- MUST-NOT-FIRE here
                            {
                                if (Name8 < Name9 && Name8 < Name10)
                                {
                                    return Name11(value1, value2, value3, value6);
                                }

                                break;
                            }

                            if (value9.Name7 == value2)
                            {
                                Name5* value10 = value8 + value9.Name12;
                                if (value10->Name13 == value1.Length && value10->Name14 == value3 && Name15(value10->Name16, value1))
                                {
                                    return new Name1(Name17, value9.Name12);
                                }
                            }

                            value6 = (value6 + 1) & value5;
                        }
                    }

                    return Name18(value1, value2, value3);
                }
            // END_CITED
                    private uint Name17;
                    private Name21.Name3* Name4;
                    private int Name2;
                    private int Name9;
                    private Name21.Name5* Name6;
                    private int Name10;
                    private int Name8;
                    public void Dispose() { }
                    private Name1 Name11(scoped global::System.ReadOnlySpan<byte> value19, uint value20, ulong value21, uint value22) { return default!; }
                        [MethodImpl(MethodImplOptions.NoInlining)]
                private Name1 Name18(scoped ReadOnlySpan<byte> value11, uint value12, ulong value13)
                {
                    if (Name8 == int.MaxValue)
                    {
                        throw new InvalidOperationException("…1");
                    }

                    Name20(Name8 + 1);
                    uint value14 = (uint)Name2 - 1;
                    uint value15 = value12 & value14;
                    while (Name4[value15].Name7 != 0)
                    {
                        value15 = (value15 + 1) & value14;
                    }

                    return Name11(value11, value12, value13, value15);
                }
                    private void Name20(int value23) { }
                    private static bool Name15(byte* value24, scoped global::System.ReadOnlySpan<byte> value25) { return default!; }
                    private unsafe partial struct Name3
                    {
                        internal uint Name7;
                        internal int Name12;
                    }
                    private unsafe partial struct Name5
                    {
                        internal byte* Name16;
                        internal int Name13;
                        internal ulong Name14;
                    }
                }
            }

            """";

        private const string Source1062 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1062
            {
                public enum Name13
                {
                    Name34 = 0,
                    Name35 = 1,
                    Name36 = 2,
                    Name14 = 3,
                    Name37 = 4,
                    Name38 = 5,
                    Name39 = 6,
                    Name40 = 7,
                    Name41 = 8,
                    Name42 = 9,
                    Name43 = 10,
                    Name44 = 11,
                    Name45 = 12,
                    Name46 = 13,
                    Name47 = 14,
                    Name48 = 15,
                    Name49 = 16,
                    Name50 = 17,
                    Name51 = 18,
                    Name52 = 19,
                    Name53 = 20,
                    Name54 = 21,
                    Name55 = 22,
                    Name56 = 23,
                    Name57 = 24,
                    Name58 = 25,
                    Name59 = 26,
                    Name60 = 27,
                    Name61 = 28,
                    Name62 = 29,
                    Name63 = 30,
                    Name64 = 31,
                    Name65 = 32,
                    Name66 = 33,
                    Name67 = 34,
                    Name68 = 35,
                    Name69 = 36,
                }
                public unsafe readonly partial record struct Name27
                {
                    internal Name27(long value18, long value19, long value20, long? value21, Name13 value22, nuint value23, nuint value24, long value25, long value26, long value27 = 0L) { }
                    public long? Name30 { get; init; }
                }
                public unsafe partial class Name32 : global::System.IDisposable
                {
            // BEGIN_CITED
                private void Name12(ref Name1 value1)
                {
                    if (value1.Name2 == null)   // <- MUST-NOT-FIRE here
                    {
                        return;
                    }

                    void* value2 = value1.Name2;
                    nuint value3 = value1.Name3;
                    long value4 = value1.Name4;
                    long value5 = value1.Name5;
                    value1 = default;

                    NativeMemory.Free(value2);
                    Name6.Name7(value3, value6: false, value4);
                    Name8?.Name9(value3, Name10, value7: value5);
                    Name11 -= (long)value3;
                }
            // END_CITED
                    private readonly Name33? Name8 = default!;
                    private long Name11;
                    public long Name10 { get; }
                    public void Dispose() { }
                    private unsafe partial struct Name1
                    {
                        internal void* Name2;
                        internal nuint Name3;
                        internal long Name4;
                        internal long Name5;
                    }
                }
                public unsafe partial class Name33
                {
                    private readonly global::System.Threading.Lock Name15 = default!;
                    private readonly Name27[] Name22 = default!;
                    private int Name26;
                    private int Name31;
                    private long Name23;
                    private bool Name24;
                    private long Name16;
                    private long Name29;
                    private long Name19;
                    private long Name17;
                    public long Name28 { get; }
                        internal void Name9(nuint value8, long value9 = 0,
                    Name13 value10 = Name13.Name14, long value7 = 0)
                {
                    if (value8 == 0)
                    {
                        return;
                    }

                    long value11 = checked((long)value8);
                    lock (Name15)
                    {
                        if (value11 > Name16 || Name17 == 0)
                        {
                            throw new InvalidOperationException("…1");
                        }

                        Name16 -= value11;
                        Name17--;
                        Name18(ref Name19);
                        Name20(value10, value9, value8, value12: value7);
                    }

                    Name21();
                }
                    private void Name21() { }
                        private void Name20(Name13 value13, long value14, nuint value15,
                    nuint value16 = 0, long value12 = 0, long? value17 = null)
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
                        value14 == 0 ? null : value14, value13, value15, value16,
                        Name16, Name29, value12)
                    { Name30 = value17 };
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
                    private void Name18(ref long value28) { }
                }
                internal static unsafe partial class Name6
                {
                    internal static void Name7(nuint value29, bool value6, long value30) { }
                }
            }

            """";

        private const string Source1063 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1063
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        Name3 value4 = new(
                            value2.Compilation,
                            value3);
                        value4.Name4(value2);

                        value2.RegisterOperationBlockAction(value5 =>
                        {
                            if (!value3.Name5(
                                    value5.OwningSymbol)
                                && !value5.OperationBlocks.Any(
                                    value3.Name6))
                            {
                                return;
                            }

                            value5.CancellationToken.ThrowIfCancellationRequested();
                            Name7 value6 = new(value5, value3);
                            foreach (IOperation value7 in value5.OperationBlocks)
                            {
                                value6.Name8(value7);
                            }

                            value6.Name9();
                        });
                        value2.RegisterOperationAction(value8 =>
                        {
                            if (value8.Operation is not IAnonymousFunctionOperation value9)
                            {
                                return;
                            }

                            if (!value3.Name5(value9.Symbol)
                                && !value3.Name6(value9.Body))
                            {
                                return;
                            }

                            Name7 value10 = new(value8, value3);
                            value10.Name8(value9.Body);
                            value10.Name9();
                        }, OperationKind.AnonymousFunction);
                        value2.RegisterOperationAction(value11 =>
                        {
                            if (value11.Operation is ILocalFunctionOperation value12
                                && value3.Name5(value12.Symbol))
                            {
                                new Name7(value11, value3)
                                    .Name10(value12.Symbol);
                            }
                        }, OperationKind.LocalFunction);
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    internal unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ISymbol? value15) { return default!; }
                    }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value16, Name11.Name1 value17) { }
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value18, Name11.Name1 value19) { }
                        internal void Name8(global::Microsoft.CodeAnalysis.IOperation value20) { }
                        internal void Name9() { }
                        internal void Name10(global::Microsoft.CodeAnalysis.IMethodSymbol value21) { }
                    }
                }
                internal unsafe partial class Name3
                {
                    internal Name3(global::Microsoft.CodeAnalysis.Compilation value22, Name11.Name1 value23) { }
                    internal void Name4(global::Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext value24) { }
                }
            }

            """";

        private const string Source1064 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1064
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)
                        {
                            return;
                        }

                        Name3 value4 = new(
                            value2.Compilation,
                            value3);
                        value4.Name4(value2);

                        value2.RegisterOperationBlockAction(value5 =>
                        {
                            if (!value3.Name5(   // <- MUST-FIRE here
                                    value5.OwningSymbol)
                                && !value5.OperationBlocks.Any(
                                    value3.Name6))
                            {
                                return;
                            }

                            value5.CancellationToken.ThrowIfCancellationRequested();
                            Name7 value6 = new(value5, value3);
                            foreach (IOperation value7 in value5.OperationBlocks)
                            {
                                value6.Name8(value7);
                            }

                            value6.Name9();
                        });
                        value2.RegisterOperationAction(value8 =>
                        {
                            if (value8.Operation is not IAnonymousFunctionOperation value9)
                            {
                                return;
                            }

                            if (!value3.Name5(value9.Symbol)
                                && !value3.Name6(value9.Body))
                            {
                                return;
                            }

                            Name7 value10 = new(value8, value3);
                            value10.Name8(value9.Body);
                            value10.Name9();
                        }, OperationKind.AnonymousFunction);
                        value2.RegisterOperationAction(value11 =>
                        {
                            if (value11.Operation is ILocalFunctionOperation value12
                                && value3.Name5(value12.Symbol))
                            {
                                new Name7(value11, value3)
                                    .Name10(value12.Symbol);
                            }
                        }, OperationKind.LocalFunction);
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    internal unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ISymbol? value15) { return default!; }
                    }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private readonly global::System.Collections.Generic.List<global::Microsoft.CodeAnalysis.IOperation> _blocks = new();
                        private readonly global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext? _blockCtx;
                        private readonly global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext? _opCtx;
                        private readonly Name11.Name1 _symbols;
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value16, Name11.Name1 value17) { _blockCtx = value16; _symbols = value17; }
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value18, Name11.Name1 value19) { _opCtx = value18; _symbols = value19; }
                        internal void Name8(global::Microsoft.CodeAnalysis.IOperation value20) { if (_symbols.Name6(value20)) _blocks.Add(value20); Visit(value20); }
                        internal void Name9() { if (_blocks.Count > 0 && _blockCtx is { } ctx) _ = ctx.OwningSymbol; else if (_blocks.Count > 0 && _opCtx is { } octx) _ = octx.Operation; }
                        internal void Name10(global::Microsoft.CodeAnalysis.IMethodSymbol value21) { if (_symbols.Name5(value21)) _ = value21.Parameters; }
                    }
                }
                internal unsafe partial class Name3
                {
                    internal Name3(global::Microsoft.CodeAnalysis.Compilation value22, Name11.Name1 value23) { }
                    internal void Name4(global::Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext value24) { }
                }
            }

            """";

        private const string Source1065 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1065
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)
                        {
                            return;
                        }

                        Name3 value4 = new(
                            value2.Compilation,
                            value3);
                        value4.Name4(value2);

                        value2.RegisterOperationBlockAction(value5 =>
                        {
                            if (!value3.Name5(
                                    value5.OwningSymbol)
                                && !value5.OperationBlocks.Any(
                                    value3.Name6))
                            {
                                return;
                            }

                            value5.CancellationToken.ThrowIfCancellationRequested();
                            Name7 value6 = new(value5, value3);
                            foreach (IOperation value7 in value5.OperationBlocks)
                            {
                                value6.Name8(value7);
                            }

                            value6.Name9();
                        });
                        value2.RegisterOperationAction(value8 =>
                        {
                            if (value8.Operation is not IAnonymousFunctionOperation value9)   // <- MUST-FIRE here
                            {
                                return;
                            }

                            if (!value3.Name5(value9.Symbol)
                                && !value3.Name6(value9.Body))
                            {
                                return;
                            }

                            Name7 value10 = new(value8, value3);
                            value10.Name8(value9.Body);
                            value10.Name9();
                        }, OperationKind.AnonymousFunction);
                        value2.RegisterOperationAction(value11 =>
                        {
                            if (value11.Operation is ILocalFunctionOperation value12
                                && value3.Name5(value12.Symbol))
                            {
                                new Name7(value11, value3)
                                    .Name10(value12.Symbol);
                            }
                        }, OperationKind.LocalFunction);
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    internal unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ISymbol? value15) { return default!; }
                    }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value16, Name11.Name1 value17) { }
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value18, Name11.Name1 value19) { }
                        internal void Name8(global::Microsoft.CodeAnalysis.IOperation value20) { }
                        internal void Name9() { }
                        internal void Name10(global::Microsoft.CodeAnalysis.IMethodSymbol value21) { }
                    }
                }
                internal unsafe partial class Name3
                {
                    internal Name3(global::Microsoft.CodeAnalysis.Compilation value22, Name11.Name1 value23) { }
                    internal void Name4(global::Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext value24) { }
                }
            }

            """";

        private const string Source1066 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1066
            {
                public unsafe partial class Name11 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
            // BEGIN_CITED
                    public override void Initialize(AnalysisContext value1)
                {
                    if (value1 is null)
                    {
                        throw new ArgumentNullException(nameof(value1));
                    }

                    value1.EnableConcurrentExecution();
                    value1.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                    value1.RegisterCompilationStartAction(value2 =>
                    {
                        Name1 value3 = new(value2.Compilation);
                        if (!value3.Name2)
                        {
                            return;
                        }

                        Name3 value4 = new(
                            value2.Compilation,
                            value3);
                        value4.Name4(value2);

                        value2.RegisterOperationBlockAction(value5 =>
                        {
                            if (!value3.Name5(
                                    value5.OwningSymbol)
                                && !value5.OperationBlocks.Any(
                                    value3.Name6))
                            {
                                return;
                            }

                            value5.CancellationToken.ThrowIfCancellationRequested();
                            Name7 value6 = new(value5, value3);
                            foreach (IOperation value7 in value5.OperationBlocks)
                            {
                                value6.Name8(value7);
                            }

                            value6.Name9();
                        });
                        value2.RegisterOperationAction(value8 =>
                        {
                            if (value8.Operation is not IAnonymousFunctionOperation value9)
                            {
                                return;
                            }

                            if (!value3.Name5(value9.Symbol)   // <- MUST-FIRE here
                                && !value3.Name6(value9.Body))
                            {
                                return;
                            }

                            Name7 value10 = new(value8, value3);
                            value10.Name8(value9.Body);
                            value10.Name9();
                        }, OperationKind.AnonymousFunction);
                        value2.RegisterOperationAction(value11 =>
                        {
                            if (value11.Operation is ILocalFunctionOperation value12
                                && value3.Name5(value12.Symbol))
                            {
                                new Name7(value11, value3)
                                    .Name10(value12.Symbol);
                            }
                        }, OperationKind.LocalFunction);
                    });
                }
            // END_CITED
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    internal unsafe partial class Name1
                    {
                        internal Name1(global::Microsoft.CodeAnalysis.Compilation value13) { }
                        internal bool Name2 { get; }
                        internal bool Name6(global::Microsoft.CodeAnalysis.IOperation value14) { return default!; }
                        internal bool Name5(global::Microsoft.CodeAnalysis.ISymbol? value15) { return default!; }
                    }
                    private unsafe partial class Name7 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private readonly global::System.Collections.Generic.List<global::Microsoft.CodeAnalysis.IOperation> _blocks = new();
                        private readonly global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext? _blockCtx;
                        private readonly global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext? _opCtx;
                        private readonly Name11.Name1 _symbols;
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext value16, Name11.Name1 value17) { _blockCtx = value16; _symbols = value17; }
                        internal Name7(global::Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext value18, Name11.Name1 value19) { _opCtx = value18; _symbols = value19; }
                        internal void Name8(global::Microsoft.CodeAnalysis.IOperation value20) { if (_symbols.Name6(value20)) _blocks.Add(value20); Visit(value20); }
                        internal void Name9() { if (_blocks.Count > 0 && _blockCtx is { } ctx) _ = ctx.OwningSymbol; else if (_blocks.Count > 0 && _opCtx is { } octx) _ = octx.Operation; }
                        internal void Name10(global::Microsoft.CodeAnalysis.IMethodSymbol value21) { if (_symbols.Name5(value21)) _ = value21.Parameters; }
                    }
                }
                internal unsafe partial class Name3
                {
                    internal Name3(global::Microsoft.CodeAnalysis.Compilation value22, Name11.Name1 value23) { }
                    internal void Name4(global::Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext value24) { }
                }
            }

            """";

        private const string Source1067 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1067
            {
                public unsafe partial class Name48 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value6) { }
                    [global::System.Flags]
                    internal enum Name4
                    {
                        Name5 = 0,
                        Name8 = 1,
                        Name10 = 2,
                        Name12 = 4,
                        Name14 = 8,
                        Name24 = 16,
                        Name26 = 32,
                        Name28 = 64,
                        Name39 = 128,
                        Name34 = 256,
                        Name35 = 512,
                        Name49 = 7,
                        Name50 = 56,
                        Name51 = 199,
                        Name52 = 192,
                        Name53 = 767,
                    }
                    internal unsafe partial class Name47
                    {
            // BEGIN_CITED
                    internal Name47(Compilation value1)
                    {
                        Name1 = value1.GetSpecialType(SpecialType.System_IDisposable);
                        Name2 = value1.GetTypeByMetadataName(Name3 + "…1");
                        IAssemblySymbol? value2 = Name2?.ContainingAssembly;
                        if (value2 is null)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        INamedTypeSymbol? Name7(string value3, Name4 value4 = Name4.Name5)
                        {
                            INamedTypeSymbol? value5 = value2.GetTypeByMetadataName(Name3 + value3);
                            if (value5 is not null && value4 != Name4.Name5)
                            {
                                Name6[value5] = value4;
                            }

                            return value5;
                        }

                        Name6[Name2!] = Name4.Name8;
                        Name9 = Name7("…2", Name4.Name10);
                        Name11 = Name7("…3", Name4.Name12);
                        Name13 = Name7("…4", Name4.Name14);
                        Name15 = Name7("…5", Name4.Name8);
                        Name16 = Name7("…6", Name4.Name14);
                        Name17 = Name7("…7", Name4.Name8);
                        Name18 = Name7("…8", Name4.Name14);
                        Name19 = Name7("…9", Name4.Name8);
                        Name20 = Name7("…10", Name4.Name8);
                        Name21 = Name7("…11");
                        Name22 = Name7("…12", Name4.Name8);
                        Name23 = Name7("…13", Name4.Name24);
                        Name25 = Name7("…14", Name4.Name26);
                        Name27 = Name7("…15", Name4.Name28);
                        Name29 = Name7("…16");
                        Name30 = Name7("…17");
                        Name31 = Name7("…18", Name4.Name28);
                        Name32 = Name7("…19", Name4.Name28);
                        Name33 = Name7("…20", Name4.Name34 | Name4.Name35);
                        Name36 = Name7("…21", Name4.Name34 | Name4.Name35);
                        Name37 = Name7("…22", Name4.Name34 | Name4.Name35);
                        Name38 = Name7("…23", Name4.Name39);
                        Name40 = Name7("…24", Name4.Name34);
                        Name41 = Name7("…25");
                        Name42 = Name7("…26");
                        Name43 = Name7("…27");
                        Name44 = value1.GetTypeByMetadataName("…28");
                        Name45 = value1.GetTypeByMetadataName("…29");
                        Name46 = value1.GetTypeByMetadataName("…30");
                    }
            // END_CITED
                        private const string Name3 = "…";
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.INamedTypeSymbol, Name48.Name4> Name6 = default!;
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol Name1 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name2 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name9 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name11 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name13 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name15 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name16 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name17 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name18 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name19 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name20 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name21 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name22 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name23 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name25 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name27 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name29 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name37 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name30 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name31 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name32 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name33 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name36 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name38 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name40 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name41 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name42 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name43 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name44 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name45 { get; }
                        internal global::Microsoft.CodeAnalysis.INamedTypeSymbol? Name46 { get; }
                    }
                }
            }

            """";

        private const string Source1068 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1068
            {
                public unsafe partial class Name14 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value8) { }
                    private unsafe partial class Name15 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    internal void Name13(IOperation value1)
                    {
                        Name1.Name2.ThrowIfCancellationRequested();
                        Name3 = value1;
                        IAnonymousFunctionOperation? value2 =
                            value1.Parent as IAnonymousFunctionOperation;
                        Name4 = value2 is not null;
                        IMethodSymbol? value3 = value2?.Symbol
                            ?? Name1.Name5 as IMethodSymbol;
                        Name6(value3, value4: false);
                        Name7(value3);

                        if (value1 is IMethodBodyOperation value5)
                        {
                            Name8(ControlFlowGraph.Create(value5, Name1.Name2));
                            Name9(value1.Syntax);
                            return;
                        }

                        if (value1.Parent is IMethodBodyOperation value6)
                        {
                            Name8(ControlFlowGraph.Create(value6, Name1.Name2));
                            Name9(value1.Syntax);
                            return;
                        }

                        if (value1 is IBlockOperation value7 && value7.Parent is null)   // <- MUST-NOT-FIRE here
                        {
                            Name8(ControlFlowGraph.Create(value7, Name1.Name2));
                            Name9(value1.Syntax);
                            return;
                        }

                        Name10 = false;
                        Visit(value1);
                        Name9(value1.Syntax);
                        Name11.Add(Name12());
                    }
            // END_CITED
                        private readonly Name14.Name16 Name1 = default!;
                        private readonly global::System.Collections.Generic.List<Name14.Name15.Name17> Name11 = default!;
                        private bool Name10;
                        private global::Microsoft.CodeAnalysis.IOperation? Name3 = default!;
                        private bool Name4;
                        private void Name6(global::Microsoft.CodeAnalysis.IMethodSymbol? value9, bool value4) { }
                        private void Name7(global::Microsoft.CodeAnalysis.IMethodSymbol? value10) { }
                        private void Name8(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value11) { }
                        private Name14.Name15.Name17 Name12() { return default!; }
                        private void Name9(global::Microsoft.CodeAnalysis.SyntaxNode value12) { }
                        private unsafe partial class Name17
                        {
                        }
                    }
                    private unsafe partial interface Name16
                    {
                        global::System.Threading.CancellationToken Name2 { get; }
                        global::Microsoft.CodeAnalysis.ISymbol? Name5 { get; }
                    }
                }
            }

            """";

        private const string Source1069 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1069
            {
                public unsafe partial class Name36 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value29) { }
                    private unsafe partial class Name37 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name28(IMethodSymbol? value1, bool value2)
                    {
                        if (value1 is null)   // <- MUST-NOT-FIRE here (corrected 2026-12-21, Claude.Overwatch 9cf43836e: exclusion (ii), method is null only when OwningSymbol is not a method)
                        {
                            return;
                        }

                        foreach (IParameterSymbol value3 in value1.Parameters)
                        {
                            if (!value2 && Name1(value3.Type) && Name2.Add(value3))
                            {
                                Name3(
                                    Name4.Name5,
                                    Name6(value3, value1, value4: true),
                                    value3.Name);
                            }

                            if (!value2 && Name7(value3.Type) && !Name8.ContainsKey(value3))
                            {
                                Name8.Add(
                                    value3,
                                    new Name9(
                                        value3,
                                        value3.Type,
                                        Name1(value3.Type),
                                        Name10(value3.Type),
                                        value5: false,
                                        value6: false,
                                        value7: false,
                                        Name6(value3, value1))
                                    {
                                        Name11 = true,
                                        Name12 = true,
                                        Name13 = false
                                    });
                            }

                            if (Name14(value3.Type) && !Name15.ContainsKey(value3))
                            {
                                SyntaxNode value8 = Name6(value3, value1);
                                if (value3.RefKind != RefKind.None)
                                {
                                    Name3(
                                        Name4.Name16,
                                        value8,
                                        value3.Name,
                                        Name17(value3.RefKind));
                                    Name15.Add(
                                        value3,
                                        value3.RefKind == RefKind.Out
                                            ? Name18.Name19(value3, value8, Name20.Name21, value9: false, value10: false)
                                            : Name18.Name22(value3, value8));
                                }
                                else
                                {
                                    Name15.Add(value3, Name18.Name22(value3, value8, value11: true));
                                }
                            }
                            else if (Name23(value3.Type) && !Name15.ContainsKey(value3))
                            {
                                SyntaxNode value12 = Name6(value3, value1);
                                if (value3.RefKind != RefKind.In || value3.ScopedKind == ScopedKind.None)
                                {
                                    Name3(
                                        Name4.Name24,
                                        value12,
                                        value3.Name,
                                        Name25(value3.RefKind));
                                }

                                Name15.Add(value3, Name18.Name22(value3, value12, Name26.Name27));
                            }
                        }
                    }
            // END_CITED
                        private readonly Name36.Name38 Name31 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name36.Name37.Name9> Name8 = default!;
                        private global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name36.Name37.Name18> Name15 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name34 = default!;
                        private readonly global::System.Collections.Generic.HashSet<global::Microsoft.CodeAnalysis.ISymbol> Name2 = default!;
                        private bool Name33;
                                private SyntaxNode Name6(IParameterSymbol value17, IMethodSymbol value18, bool value4 = false) =>
                        value17.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(Name31.Name32)
                        ?? (value4
                            ? value18.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(Name31.Name32)
                                ?? throw new InvalidOperationException("…1")
                            : value18.DeclaringSyntaxReferences.First().GetSyntax(Name31.Name32));
                        private static string Name25(global::Microsoft.CodeAnalysis.RefKind value30) { return default!; }
                        private static string Name17(global::Microsoft.CodeAnalysis.RefKind value31) { return default!; }
                        private bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value32) { return default!; }
                        private bool Name14(global::Microsoft.CodeAnalysis.ITypeSymbol? value33) { return default!; }
                        private bool Name23(global::Microsoft.CodeAnalysis.ITypeSymbol? value34) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value35) { return default!; }
                        private bool Name10(global::Microsoft.CodeAnalysis.ITypeSymbol? value36) { return default!; }
                                private void Name3(DiagnosticDescriptor value13, SyntaxNode value14, params object[] value15) =>
                        Name29(value13, value14, value16: null, value15);
                                private void Name29(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value16,
                        params object[] value21)
                    {
                        if (Name33)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name34.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value16
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name31.Name35(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        internal void AnalyzeOperationBlock(IOperation operationBlock, ISymbol owningSymbol)
                        {
                            IAnonymousFunctionOperation? closure = operationBlock.Parent as IAnonymousFunctionOperation;
                            IMethodSymbol? method = closure?.Symbol ?? owningSymbol as IMethodSymbol;
                            Name28(method, value2: false);
                        }
                        internal void ReportLocalFunctionParameters(IMethodSymbol method) =>
                            Name28(method, value2: true);
                        private unsafe partial class Name18
                        {
                            internal static Name36.Name37.Name18 Name22(global::Microsoft.CodeAnalysis.ISymbol value37, global::Microsoft.CodeAnalysis.SyntaxNode value38, Name36.Name37.Name26 value39 = (Name36.Name37.Name26)0, bool value11 = false) { return default!; }
                            internal static Name36.Name37.Name18 Name19(global::Microsoft.CodeAnalysis.ISymbol value40, global::Microsoft.CodeAnalysis.SyntaxNode value41, Name36.Name37.Name20 value42, bool value9, bool value10, Name36.Name37.Name26 value43 = (Name36.Name37.Name26)0) { return default!; }
                        }
                        private enum Name20
                        {
                            Name21 = 0,
                            Name39 = 1,
                            Name40 = 2,
                            Name41 = 3,
                            Name42 = 4,
                        }
                        private enum Name26
                        {
                            Name43 = 0,
                            Name44 = 1,
                            Name27 = 2,
                        }
                        private unsafe partial class Name9
                        {
                            private readonly bool value5;
                            private readonly bool value6;
                            private readonly bool value7;
                            internal Name9(global::Microsoft.CodeAnalysis.ISymbol? value44, global::Microsoft.CodeAnalysis.ITypeSymbol value45, bool value46, bool value47, bool value5, bool value6, bool value7, global::Microsoft.CodeAnalysis.SyntaxNode value48, global::Microsoft.CodeAnalysis.Text.TextSpan? value49 = default) { }
                            internal bool Name13 { get; set; }
                            internal bool Name11 { get; set; }
                            internal bool Name12 { get; set; }
                        }
                    }
                    private unsafe partial interface Name38
                    {
                        global::System.Threading.CancellationToken Name32 { get; }
                        void Name35(global::Microsoft.CodeAnalysis.Diagnostic value50);
                    }
                }
                internal static unsafe partial class Name4
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name5 = Name30(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name16 = Name30(
                    "…1",
                    "…2",
                    "…3");
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name24 = Name30(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name30(string value51, string value52, string value53, global::Microsoft.CodeAnalysis.DiagnosticSeverity value54 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value55 = default) { return default!; }
                }
            }

            """";

        private const string Source1070 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1070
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
                        if (value1 is null || value1.IsStatic)   // <- MUST-FIRE here
                        {
                            return;
                        }

                        foreach (IFieldSymbol value2 in value1.ContainingType
                            .GetMembers()
                            .OfType<IFieldSymbol>()
                            .Where(Name1))
                        {
                            if (Name2.ContainsKey(value2))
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

        private const string Source1071 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1071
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
                                if (value12.Length == 0)   // <- MUST-NOT-FIRE here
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

                            if (!Name17.Contains(value20.Ordinal))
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

        private const string Source1072 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1072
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

                            if (value4.TryGetValue(value7, out Name7? value13)   // <- MUST-NOT-FIRE here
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

                            if (!Name17.Contains(value20.Ordinal))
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

        private const string Source1073 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1073
            {
                // A value from outside the analysed code (the approved opaque form, as in CC-1224 to CC-1226).
                internal static class OpaqueStub { internal static extern T Value<T>(); }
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
                            if (!value4.TryGetValue(value20, out Name7? value21))   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            if (!Name17.Contains(value20.Ordinal))
                            {
                                continue;
                            }

                            Name18(value21);
                            Name19(value20);
                        }

                        Name9 = false;
                    }
            // END_CITED
                        private readonly Name24.Name26 Name1 = OpaqueStub.Value<Name24.Name26>();
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol> Name4 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.CaptureId, global::Microsoft.CodeAnalysis.ISymbol>>();
                        private readonly global::System.Collections.Generic.List<Name24.Name25.Name7> Name22 = OpaqueStub.Value<global::System.Collections.Generic.List<Name24.Name25.Name7>>();
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name24.Name25.Name27>> Name3 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name24.Name25.Name27>>>();
                        private readonly global::System.Collections.Generic.HashSet<int> Name17 = OpaqueStub.Value<global::System.Collections.Generic.HashSet<int>>();
                        private bool Name9;
                        private bool Name10;
                        private void Name6(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value23) { }
                        private void Name21(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value24, global::System.Collections.Generic.IReadOnlyDictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock, Name24.Name25.Name7> value25) { }
                        private void Name19(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value26) { }
                        private void Name5(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value27) { }
                        private Name24.Name25.Name7 Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value28, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value29, Name24.Name25.Name7 value30, bool value11) => OpaqueStub.Value<Name24.Name25.Name7>();
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[] Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value31, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value32) => OpaqueStub.Value<global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock[]>();
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value33, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value34, bool value35 = false) => OpaqueStub.Value<global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch>>();
                        private static bool Name13(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value37) => OpaqueStub.Value<bool>();
                        private Name24.Name25.Name7 Name8() => OpaqueStub.Value<Name24.Name25.Name7>();
                        private void Name18(Name24.Name25.Name7 value38) { }
                        private static Name24.Name25.Name7 Name15(global::System.Collections.Generic.IReadOnlyList<Name24.Name25.Name7> value39) => OpaqueStub.Value<Name24.Name25.Name7>();
                        private static Name24.Name25.Name7 Name11(Name24.Name25.Name7 value40) => OpaqueStub.Value<Name24.Name25.Name7>();
                        private static bool Name16(Name24.Name25.Name7 value41, Name24.Name25.Name7 value42) => OpaqueStub.Value<bool>();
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

        private const string Source1074 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1074
            {
                internal static unsafe partial class Name17
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name40(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name40(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    private unsafe partial class Name46 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name38(
                        BasicBlock value1,
                        BasicBlock? value2,
                        Name1 value3,
                        bool value4,
                        bool value5)
                    {
                        HashSet<ISymbol> value8 = new(
                            Name2
                                .Where(value6 => Name3(value6.Value, value1.Ordinal)
                                    && (value2 is null || !Name3(value6.Value, value2.Ordinal)))
                                .Select(value7 => value7.Key),
                            SymbolEqualityComparer.Default);
                        if (value8.Count == 0)
                        {
                            return value3;
                        }

                        foreach (Name4 value9 in value3.Name5.Values)
                        {
                            if (value9.Name6 is null || !value8.Contains(value9.Name6))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            if (value5 && value9.Name7 && value9.Name8.Name9 is not null
                                && !value8.Contains(value9.Name8.Name9))
                            {
                                continue;
                            }

                            if (!Name10(value9, value1, value2) && value4)
                            {
                                if (value9.Name7
                                    && value9.Name8.Name9 is not null
                                    && !value8.Contains(value9.Name8.Name9))
                                {
                                    if (value3.Name11.TryGetValue(value9.Name8.Name9, out Name12? value10))
                                    {
                                        value10.Name13 = true;
                                    }
                                }
                                else if (value9.Name7)
                                {
                                    Name14(value9.Name8, value9.Name15);
                                }
                                else
                                {
                                    Name16(
                                        Name17.Name18,
                                        value9.Name15,
                                        value9.Name19);
                                }
                            }
                        }

                        foreach (Name12 value11 in value3.Name11.Values)
                        {
                            if (value11.Name9 is null || !value8.Contains(value11.Name9))
                            {
                                continue;
                            }

                            if ((value11.Name20 || value11.Name21)
                                && !value11.Name22
                                && !value11.Name23
                                && !Name24(value11)
                                && value4)
                            {
                                Name16(
                                    Name17.Name18,
                                    value11.Name25,
                                    value11.Name26);
                            }

                            if (value11.Name13 && value4)
                            {
                                Name14(value11, value11.Name25);
                            }
                        }

                        foreach (Name27 value12 in value3.Name28.Values)
                        {
                            if (value12.Name29 is not null
                                && value8.Contains(value12.Name29)
                                && value12.Name30
                                && !value12.Name31
                                && value12.Name32 is Name33.Name34 or Name33.Name35
                                && value4)
                            {
                                Name36(value12, value12.Name37);
                            }
                        }

                        foreach (ISymbol value13 in value8)
                        {
                            if (value5
                                && value3.Name5.TryGetValue(value13, out Name4? value14)
                                && value14.Name7
                                && value14.Name8.Name9 is not null
                                && !value8.Contains(value14.Name8.Name9))
                            {
                                continue;
                            }

                            value3.Name5.Remove(value13);
                            value3.Name11.Remove(value13);
                            value3.Name28.Remove(value13);
                        }

                        return value3;
                    }
            // END_CITED
                        private readonly Name45.Name47 Name43 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name42 = default!;
                        private bool Name41;
                        private bool Name10(Name45.Name46.Name4 value35, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock? value37) { return default!; }
                        private void Complete(global::System.Collections.Generic.List<Name1> exits)
                        {
                            foreach (Name1 exit in exits)
                            {
                                foreach (Name4 item in exit.Name5.Values)
                                {
                                    Name16(Name17.Name18, item.Name15, item.Name19);
                                }

                                foreach (Name12 transfer in exit.Name11.Values)
                                {
                                    Name16(Name17.Name18, transfer.Name25, transfer.Name26);
                                }
                            }
                        }
                        private static bool Name24(Name45.Name46.Name12 value38) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value39, int value40) { return default!; }
                        private void Name36(Name45.Name46.Name27 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42) { }
                        private void Name14(Name45.Name46.Name12 value43, global::Microsoft.CodeAnalysis.SyntaxNode value44) { }
                                private void Name16(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name39(value15, value16, value18: null, value17);
                                private void Name39(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name41)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name42.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name43.Name44(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name12> Name11 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name4> Name5 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name27> Name28 { get; }
                        }
                        private unsafe partial class Name12
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name9 { get; }
                            internal bool Name23 { get; }
                            internal bool Name22 { get; }
                            internal bool Name20 { get; }
                            internal bool Name21 { get; set; }
                            internal bool Name13 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name25 { get; }
                            internal string Name26 { get; }
                        }
                        private unsafe partial class Name27
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name29 { get; set; }
                            internal Name45.Name46.Name33 Name32 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name37 { get; set; }
                        }
                        private enum Name33
                        {
                            Name48 = 0,
                            Name34 = 1,
                            Name49 = 2,
                            Name50 = 3,
                            Name35 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name6 { get; }
                            internal Name45.Name46.Name12 Name8 { get; set; }
                            internal bool Name7 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name15 { get; }
                            internal string Name19 { get; }
                        }
                    }
                    private unsafe partial interface Name47
                    {
                        void Name44(global::Microsoft.CodeAnalysis.Diagnostic value45);
                    }
                }
            }

            """";

        private const string Source1075 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1075
            {
                internal static unsafe partial class Name17
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name40(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name40(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34)
                    {
                        if (value34 is null)
                        {
                            throw new ArgumentNullException(nameof(value34));
                        }

                        value34.EnableConcurrentExecution();
                        value34.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value34.RegisterCompilationStartAction(value410 =>
                        {
                            Name300 value411 = new(value410.Compilation);
                            if (!value411.Name312)
                            {
                                return;
                            }

                            value410.RegisterOperationBlockAction(value412 =>
                            {
                                Name46 value413 = new(value412, value411);
                                foreach (IOperation value414 in value412.OperationBlocks)
                                {
                                    value413.Name316(value414);
                                }
                            });
                        });
                    }
                    private unsafe partial class Name46 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private readonly Name45.Name47 Name43;
                        private readonly Name45.Name300 Name301;
                        private Dictionary<ISymbol, Name45.Name46.Name4> Name302 = new(SymbolEqualityComparer.Default);
                        private Dictionary<ISymbol, Name45.Name46.Name12> Name303 = new(SymbolEqualityComparer.Default);
                        private Dictionary<ISymbol, Name45.Name46.Name27> Name304 = new(SymbolEqualityComparer.Default);
                        private List<Name45.Name46.Name346> Name305 = [];
                        private HashSet<Name45.Name46.Name12> Name306 = [];
                        private readonly Dictionary<ISymbol, ControlFlowRegion> Name2 = new(SymbolEqualityComparer.Default);
                        private readonly HashSet<string> Name42 = new(StringComparer.Ordinal);
                        private bool Name41;

                        internal Name46(OperationBlockAnalysisContext value300, Name45.Name300 value301)
                        {
                            Name43 = new Name45.Name307(value300);
                            Name301 = value301;
                        }

                        internal void Name316(IOperation value302)
                        {
                            Name43.Name305.ThrowIfCancellationRequested();
                            if (value302 is IMethodBodyOperation value303)
                            {
                                Name211(ControlFlowGraph.Create(value303, Name43.Name305));
                                return;
                            }

                            if (value302.Parent is IMethodBodyOperation value304)
                            {
                                Name211(ControlFlowGraph.Create(value304, Name43.Name305));
                                return;
                            }

                            if (value302 is IBlockOperation value305 && value305.Parent is null)
                            {
                                Name211(ControlFlowGraph.Create(value305, Name43.Name305));
                                return;
                            }
                        }

                        private bool Name202(ITypeSymbol? value306) => Name301.Name365(value306, Name45.Name348.Name360);
                        private bool Name205(ITypeSymbol? value307) => Name301.Name365(value307, Name45.Name348.Name361);
                        private bool Name207(ITypeSymbol? value308) => Name301.Name365(value308, Name45.Name348.Name356);
                        private bool Name209(ITypeSymbol? value309) => Name301.Name365(value309, Name45.Name348.Name357);

                        private void Name211(ControlFlowGraph value310)
                        {
                            Name212(value310);
                            if (Name43.Name375 is IMethodSymbol owningMethod)
                            {
                                foreach (IParameterSymbol p in owningMethod.Parameters)
                                {
                                    if (Name202(p.Type) && !Name303.ContainsKey(p))
                                    {
                                        SyntaxNode pSyntax = p.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() ?? value310.OriginalOperation.Syntax;
                                        Name318(p, p.Type, Name301.Name365(p.Type, Name45.Name348.Name350), false, Name301.Name365(p.Type, Name45.Name348.Name352), pSyntax);
                                    }
                                }
                            }

                            Name1 initial = Name317();
                            Dictionary<BasicBlock, Name1> entryStates = new();
                            Dictionary<BasicBlock, Name1> value311 = new();
                            Queue<BasicBlock> work = new();
                            foreach (BasicBlock b in value310.Blocks)
                            {
                                if (b.Kind == BasicBlockKind.Entry)
                                {
                                    work.Enqueue(b);
                                }
                            }

                            Name41 = true;
                            while (work.Count != 0)
                            {
                                Name43.Name305.ThrowIfCancellationRequested();
                                BasicBlock value312 = work.Dequeue();
                                Name1 incoming;
                                if (value312.Kind == BasicBlockKind.Entry)
                                {
                                    incoming = Name217(initial);
                                }
                                else
                                {
                                    Name1[] preds = value312.Predecessors
                                        .Where(br => br.Source is not null && value311.ContainsKey(br.Source))
                                        .Select(br => Name216(value310, br, value311[br.Source!], false))
                                        .ToArray();
                                    if (preds.Length == 0)
                                    {
                                        continue;
                                    }

                                    incoming = MergeFlowSnapshots(preds);
                                }

                                if (entryStates.TryGetValue(value312, out Name1? prevEntry) && FlowSnapshotsEqual(prevEntry, incoming))
                                {
                                    continue;
                                }

                                entryStates[value312] = incoming;
                                Name319(incoming);
                                VisitFlowBlock(value312);
                                Name1 outgoing = Name317();
                                bool changed = !value311.TryGetValue(value312, out Name1? prevExit) || !FlowSnapshotsEqual(prevExit, outgoing);
                                value311[value312] = outgoing;
                                if (changed)
                                {
                                    if (value312.FallThroughSuccessor?.Destination is { } fallDest)
                                    {
                                        work.Enqueue(fallDest);
                                    }

                                    if (value312.ConditionalSuccessor?.Destination is { } condDest)
                                    {
                                        work.Enqueue(condDest);
                                    }
                                }
                            }

                            Name41 = false;
                            Name213(value310, value311);
                            foreach (BasicBlock block in value310.Blocks)
                            {
                                Name43.Name305.ThrowIfCancellationRequested();
                                if (!entryStates.TryGetValue(block, out Name1? stableIncoming))
                                {
                                    continue;
                                }

                                Name319(stableIncoming);
                                VisitFlowBlock(block);
                            }
                        }

                        private void VisitFlowBlock(BasicBlock block)
                        {
                            foreach (IOperation op in block.Operations)
                            {
                                Visit(op);
                            }

                            if (block.BranchValue is not null)
                            {
                                Visit(block.BranchValue);
                            }
                        }

                        private static bool FlowSnapshotsEqual(Name1 left, Name1 right)
                        {
                            if (left.Name11.Count != right.Name11.Count || left.Name5.Count != right.Name5.Count || left.Name28.Count != right.Name28.Count)
                            {
                                return false;
                            }

                            foreach (KeyValuePair<ISymbol, Name12> pair in left.Name11)
                            {
                                if (!right.Name11.TryGetValue(pair.Key, out Name12? other)
                                    || pair.Value.Name21 != other.Name21
                                    || pair.Value.Name13 != other.Name13
                                    || pair.Value.Name342 != other.Name342
                                    || pair.Value.Name343 != other.Name343)
                                {
                                    return false;
                                }
                            }

                            foreach (KeyValuePair<ISymbol, Name4> pair in left.Name5)
                            {
                                if (!right.Name5.TryGetValue(pair.Key, out Name4? other)
                                    || pair.Value.Name7 != other.Name7
                                    || pair.Value.Name372 != other.Name372
                                    || pair.Value.Name373 != other.Name373
                                    || pair.Value.Name335 != other.Name335)
                                {
                                    return false;
                                }
                            }

                            foreach (KeyValuePair<ISymbol, Name27> pair in left.Name28)
                            {
                                if (!right.Name28.TryGetValue(pair.Key, out Name27? other)
                                    || pair.Value.Name32 != other.Name32
                                    || pair.Value.Name30 != other.Name30
                                    || pair.Value.Name31 != other.Name31)
                                {
                                    return false;
                                }
                            }

                            return true;
                        }

                        private static Name1 MergeFlowSnapshots(Name1[] states)
                        {
                            Name1 merged = Name217(states[0]);
                            for (int i = 1; i < states.Length; i++)
                            {
                                Name1 next = states[i];
                                foreach (KeyValuePair<ISymbol, Name12> pair in next.Name11)
                                {
                                    if (!merged.Name11.TryGetValue(pair.Key, out Name12? cur))
                                    {
                                        merged.Name11[pair.Key] = pair.Value.Name344();
                                    }
                                    else
                                    {
                                        if (cur.Name21 != pair.Value.Name21)
                                        {
                                            cur.Name342 = true;
                                        }

                                        cur.Name21 &= pair.Value.Name21;
                                        cur.Name13 |= pair.Value.Name13;
                                    }
                                }

                                foreach (KeyValuePair<ISymbol, Name4> pair in next.Name5)
                                {
                                    if (!merged.Name5.TryGetValue(pair.Key, out Name4? cur))
                                    {
                                        Name12 ownerCopy = merged.Name11.TryGetValue(pair.Value.Name8.Name9 ?? pair.Key, out Name12? mapped) ? mapped : pair.Value.Name8.Name344();
                                        merged.Name5[pair.Key] = pair.Value.Name337(ownerCopy);
                                    }
                                    else
                                    {
                                        if (cur.Name372 != pair.Value.Name372)
                                        {
                                            cur.Name373 = true;
                                        }

                                        cur.Name372 &= pair.Value.Name372;
                                        cur.Name7 |= pair.Value.Name7;
                                    }
                                }

                                foreach (KeyValuePair<ISymbol, Name27> pair in next.Name28)
                                {
                                    if (!merged.Name28.TryGetValue(pair.Key, out Name27? cur))
                                    {
                                        merged.Name28[pair.Key] = pair.Value.Name366();
                                    }
                                    else if (cur.Name32 != pair.Value.Name32)
                                    {
                                        cur.Name32 = Name33.Name35;
                                    }
                                }
                            }

                            return merged;
                        }

                        private static IOperation? UnwrapFlowOp(IOperation? op)
                        {
                            while (op is IConversionOperation { IsImplicit: true } conv)
                            {
                                op = conv.Operand;
                            }

                            return op;
                        }

                        private static ISymbol? GetFlowSymbol(IOperation? op) =>
                            op switch
                            {
                                ILocalReferenceOperation l => l.Local,
                                IParameterReferenceOperation p => p.Parameter,
                                IFieldReferenceOperation f => f.Field,
                                IPropertyReferenceOperation pr => pr.Property,
                                _ => null,
                            };

                        private static ISymbol? GetPreparedOutSymbol(IOperation op) =>
                            op is IDeclarationExpressionOperation decl
                                ? GetFlowSymbol(UnwrapFlowOp(decl.Expression))
                                : GetFlowSymbol(UnwrapFlowOp(op));

                        private static bool IsUsingSyntaxNode(SyntaxNode syntax, ISymbol? symbol) =>
                            symbol is ILocalSymbol
                            && syntax.AncestorsAndSelf().OfType<LocalDeclarationStatementSyntax>().Any(d => d.UsingKeyword.RawKind != 0);

                        private static bool IsDirectScopedLocalInit(SyntaxNode syntax, ISymbol? symbol) =>
                            symbol is ILocalSymbol
                            && syntax.Parent is EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax };

                        private Name12? GetFlowOwner(IOperation? op) =>
                            GetFlowSymbol(op) is { } sym && Name303.TryGetValue(sym, out Name12? owner) ? owner : null;

                        public override void VisitVariableDeclarator(IVariableDeclaratorOperation operation)
                        {
                            if (operation.Initializer?.Value is { } init)
                            {
                                BindFlowAssignment(operation.Symbol, operation.Symbol.Type, UnwrapFlowOp(init), operation.Syntax);
                            }

                            base.VisitVariableDeclarator(operation);
                        }

                        public override void VisitSimpleAssignment(ISimpleAssignmentOperation operation)
                        {
                            ISymbol? sym = GetFlowSymbol(UnwrapFlowOp(operation.Target));
                            if (sym is not null && operation.Target.Type is { } targetType)
                            {
                                BindFlowAssignment(sym, targetType, UnwrapFlowOp(operation.Value), operation.Syntax);
                            }

                            base.VisitSimpleAssignment(operation);
                        }

                        private void BindFlowAssignment(ISymbol targetSym, ITypeSymbol targetType, IOperation? value, SyntaxNode syntax)
                        {
                            if (Name202(targetType))
                            {
                                Name318(
                                    targetSym,
                                    targetType,
                                    Name301.Name365(targetType, Name45.Name348.Name350),
                                    IsUsingSyntaxNode(syntax, targetSym),
                                    Name301.Name365(targetType, Name45.Name348.Name352),
                                    syntax);
                            }
                            else if (Name205(targetType))
                            {
                                if (value is IDefaultValueOperation
                                    or IObjectCreationOperation { Constructor.IsImplicitlyDeclared: true, Arguments.IsEmpty: true })
                                {
                                    if (targetSym is ILocalSymbol localSym)
                                    {
                                        Name12 defaultOwner = new(null, targetType, Name301.Name365(targetType, Name45.Name348.Name350), false, false, false, false, syntax);
                                        Name302[localSym] = new Name4(localSym, defaultOwner, 0, isUsing: false, syntax) { Name372 = true };
                                    }
                                }
                                else if (value is IInvocationOperation acq)
                                {
                                    RegisterAcquiredHandle(targetSym, acq);
                                }
                            }
                            else if (Name207(targetType))
                            {
                                Name304[targetSym] = new Name27
                                {
                                    Name29 = targetSym,
                                    Name30 = targetSym is ILocalSymbol,
                                    Name31 = IsUsingSyntaxNode(syntax, targetSym),
                                    Name32 = Name33.Name34,
                                    Name37 = syntax,
                                };
                            }
                        }

                        private void RegisterAcquiredHandle(ISymbol targetSym, IInvocationOperation acq)
                        {
                            Name12? owner = GetFlowOwner(UnwrapFlowOp(acq.Instance));
                            if (owner is null)
                            {
                                return;
                            }

                            bool scoped = acq.TargetMethod.Parameters.Any(p => p.ScopedKind != ScopedKind.None)
                                || acq.TargetMethod.ReturnType.IsRefLikeType;
                            Name4 handle = new(targetSym, owner, owner.Name343, IsUsingSyntaxNode(acq.Syntax, targetSym), acq.Syntax);
                            if (scoped && owner.Name341 && IsDirectScopedLocalInit(acq.Syntax, targetSym))
                            {
                                handle.Name7 = true;
                                owner.Name342 = false;
                                owner.Name13 = true;
                            }

                            Name302[targetSym] = handle;
                        }

                        private void RegisterScopedGroupFlowHandles(IInvocationOperation invocation)
                        {
                            Name12? owner = GetFlowOwner(UnwrapFlowOp(invocation.Instance ?? invocation.Arguments.FirstOrDefault()?.Value));
                            if (owner is null)
                            {
                                return;
                            }

                            foreach (IArgumentOperation argument in invocation.Arguments)
                            {
                                if (argument.Parameter?.RefKind != RefKind.Out || !Name205(argument.Value.Type))
                                {
                                    continue;
                                }

                                ISymbol? sym = GetPreparedOutSymbol(argument.Value);
                                if (sym is not ILocalSymbol)
                                {
                                    Name16(Name17.Name18, argument.Syntax, invocation.TargetMethod.Name);
                                    continue;
                                }

                                Name4 handle = new(sym, owner, owner.Name343, isUsing: false, argument.Syntax)
                                {
                                    Name7 = true,
                                };
                                Name302[sym] = handle;
                                owner.Name342 = false;
                                owner.Name13 = true;
                            }
                        }

                        public override void VisitInvocation(IInvocationOperation operation)
                        {
                            if (operation.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                                && operation.Arguments.Any(a => a.Parameter?.RefKind == RefKind.Out && Name205(a.Parameter.Type)))
                            {
                                bool group = operation.Arguments.Length >= 11;
                                IOperation? ownerOp = group
                                    ? operation.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == 1)?.Value
                                    : operation.Instance;
                                if (GetFlowOwner(UnwrapFlowOp(ownerOp)) is { } owner)
                                {
                                    Name224(operation, owner, group);
                                }
                            }
                            else if (operation.TargetMethod.ReturnsVoid
                                && operation.Arguments.Any(a => a.Parameter?.RefKind == RefKind.Out && Name205(a.Parameter.Type)))
                            {
                                RegisterScopedGroupFlowHandles(operation);
                            }
                            else if (operation.Instance is { } inst && GetFlowSymbol(UnwrapFlowOp(inst)) is { } recvSym)
                            {
                                if (operation.TargetMethod.Parameters.IsEmpty && operation.TargetMethod.ReturnsVoid)
                                {
                                    if (Name302.TryGetValue(recvSym, out Name4? h))
                                    {
                                        h.Name372 = true;
                                    }

                                    if (Name303.TryGetValue(recvSym, out Name12? o))
                                    {
                                        if (o.Name13)
                                        {
                                            o.Name13 = false;
                                            o.Name343++;
                                        }
                                        else
                                        {
                                            o.Name21 = true;
                                        }
                                    }

                                    if (Name304.TryGetValue(recvSym, out Name27? t))
                                    {
                                        t.Name32 = Name33.Name49;
                                    }
                                }
                            }

                            base.VisitInvocation(operation);
                        }

                        private Name1 Name317() =>
                            Name217(new Name1(Name303, Name302, Name304, Name305, Name306));

                        private void Name319(Name1 value420)
                        {
                            Name1 value421 = Name217(value420);
                            Name303 = value421.Name11;
                            Name302 = value421.Name5;
                            Name304 = value421.Name28;
                            Name305 = value421.Name345;
                            Name306 = value421.Name347;
                        }

                        private void Name212(ControlFlowGraph value313)
                        {
                            Name2.Clear();
                            foreach (ControlFlowRegion value314 in Name214(value313.Root))
                            {
                                if (value314.Kind != ControlFlowRegionKind.LocalLifetime)
                                {
                                    continue;
                                }

                                foreach (ILocalSymbol value315 in value314.Locals)
                                {
                                    if (Name202(value315.Type)
                                        || Name205(value315.Type)
                                        || Name207(value315.Type)
                                        || Name209(value315.Type))
                                    {
                                        Name2[value315] = value314;
                                    }
                                }
                            }
                        }

                        private void Name213(
                            ControlFlowGraph value316,
                            IReadOnlyDictionary<BasicBlock, Name1> value317)
                        {
                            foreach (KeyValuePair<BasicBlock, Name1> value318 in value317)
                            {
                                if (Name215(value316, value318.Key))
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch? value319 in new[] { value318.Key.ConditionalSuccessor, value318.Key.FallThroughSuccessor })
                                {
                                    if (value319 is null)
                                    {
                                        continue;
                                    }

                                    _ = Name216(value316, value319, value318.Value, true);
                                }
                            }
                        }

                        private Name1 Name216(
                            ControlFlowGraph value320,
                            ControlFlowBranch value321,
                            Name1 value322,
                            bool value323)
                        {
                            Name1 value324 = Name217(value322);
                            ControlFlowRegion[] value325 = Name218(value320, value321);
                            bool value326 = value325.Length != 0;
                            return value321.Source is null
                                ? value324
                                : Name38(
                                    value321.Source,
                                    value321.Destination,
                                    value324,
                                    value323,
                                    value326);
                        }

                        private static ControlFlowRegion[] Name218(
                            ControlFlowGraph value327,
                            ControlFlowBranch value328)
                        {
                            if (!value328.FinallyRegions.IsDefaultOrEmpty)
                            {
                                return value328.FinallyRegions.ToArray();
                            }

                            if (value328.Destination is null
                                && value328.Source is not null
                                && (value328.Semantics == ControlFlowBranchSemantics.Throw
                                    || (value328.Semantics == ControlFlowBranchSemantics.StructuredExceptionHandling
                                        && !Name215(value327, value328.Source))))
                            {
                                return Name214(value327.Root)
                                .Where(value329 => value329.Kind == ControlFlowRegionKind.TryAndFinally)
                                .Where(value330 => value330.NestedRegions.Any(value331 =>
                                    value331.Kind == ControlFlowRegionKind.Try
                                    && Name3(value331, value328.Source.Ordinal)))
                                .OrderBy(value332 => value332.LastBlockOrdinal - value332.FirstBlockOrdinal)
                                .SelectMany(value333 => value333.NestedRegions
                                    .Where(value334 => value334.Kind == ControlFlowRegionKind.Finally))
                                .ToArray();
                            }

                            return [];
                        }

                        private static bool Name215(ControlFlowGraph value335, BasicBlock value336) =>
                            Name214(value335.Root)
                                .Where(value337 => value337.Kind == ControlFlowRegionKind.Finally)
                                .Any(value338 => Name3(value338, value336.Ordinal));

                        private static IEnumerable<ControlFlowRegion> Name214(ControlFlowRegion value339)
                        {
                            yield return value339;
                            foreach (ControlFlowRegion value340 in value339.NestedRegions)
                            {
                                foreach (ControlFlowRegion value341 in Name214(value340))
                                {
                                    yield return value341;
                                }
                            }
                        }

                        private static Name1 Name217(Name1 value342)
                        {
                            Dictionary<ISymbol, Name12> value343 = new(SymbolEqualityComparer.Default);
                            Dictionary<Name12, Name12> value344 = new();
                            foreach (KeyValuePair<ISymbol, Name12> value345 in value342.Name11)
                            {
                                Name12 value346 = value345.Value.Name344();
                                value343.Add(value345.Key, value346);
                                value344.Add(value345.Value, value346);
                            }

                            Dictionary<ISymbol, Name4> value347 = new(SymbolEqualityComparer.Default);
                            foreach (KeyValuePair<ISymbol, Name4> value348 in value342.Name5)
                            {
                                Name12 value349 = value344.TryGetValue(value348.Value.Name8, out Name12? value350)
                                    ? value350
                                    : value348.Value.Name8.Name344();
                                value347.Add(value348.Key, value348.Value.Name337(value349));
                            }

                            Dictionary<ISymbol, Name27> value351 = new(SymbolEqualityComparer.Default);
                            foreach (KeyValuePair<ISymbol, Name27> value352 in value342.Name28)
                            {
                                value351.Add(value352.Key, value352.Value.Name366());
                            }

                            HashSet<Name12> value353 = [];
                            foreach (Name12 value354 in value342.Name347)
                            {
                                value353.Add(value344.TryGetValue(value354, out Name12? value355) ? value355 : value354.Name344());
                            }

                            return new Name1(value343, value347, value351, [.. value342.Name345], value353);
                        }

                        private void Name318(
                            ISymbol? value356,
                            ITypeSymbol value357,
                            bool value358,
                            bool value359,
                            bool value360,
                            SyntaxNode value361)
                        {
                            Name12 value362 = new(
                                value356,
                                value357,
                                value358,
                                Name301.Name365(value357, Name45.Name348.Name352),
                                value359,
                                value356 is IFieldSymbol,
                                value360,
                                value361);
                            value362.Name341 = value356 is ILocalSymbol
                                && (!value358 || value359);
                            if (value356 is not null)
                            {
                                Name303[value356] = value362;
                            }
                        }

                        private void Name224(
                            IInvocationOperation value363,
                            Name12 value364,
                            bool value365)
                        {
                            bool value366 = value365 || string.Equals(value363.TargetMethod.Name, "…1", StringComparison.Ordinal);
                            foreach (IArgumentOperation value367 in value363.Arguments)
                            {
                                if (value367.Parameter?.RefKind != RefKind.Out || !Name205(value367.Parameter.Type))
                                {
                                    continue;
                                }

                                ISymbol? value368 = GetPreparedOutSymbol(value367.Value);
                                if (value368 is not ILocalSymbol)
                                {
                                    continue;
                                }

                                Name302[value368] = new Name4(value368, value364, value364.Name343,
                                    isUsing: false, value363.Syntax)
                                {
                                    Name335 = true,
                                    Name336 = value364.Name13,
                                    Name7 = value366 && value364.Name341
                                };
                            }

                            if (value366 && value364.Name341)
                            {
                                value364.Name342 |= !value364.Name13;
                                value364.Name13 = true;
                            }
                        }
                        private static bool Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value39, int value40)
                        {
                            return value40 >= value39.FirstBlockOrdinal && value40 <= value39.LastBlockOrdinal;
                        }
            // BEGIN_CITED
                    private Name1 Name38(
                        BasicBlock value1,
                        BasicBlock? value2,
                        Name1 value3,
                        bool value4,
                        bool value5)
                    {
                        HashSet<ISymbol> value8 = new(
                            Name2
                                .Where(value6 => Name3(value6.Value, value1.Ordinal)
                                    && (value2 is null || !Name3(value6.Value, value2.Ordinal)))
                                .Select(value7 => value7.Key),
                            SymbolEqualityComparer.Default);
                        if (value8.Count == 0)
                        {
                            return value3;
                        }

                        foreach (Name4 value9 in value3.Name5.Values)
                        {
                            if (value9.Name6 is null || !value8.Contains(value9.Name6))
                            {
                                continue;
                            }

                            if (value5 && value9.Name7 && value9.Name8.Name9 is not null   // <- MUST-FIRE here
                                && !value8.Contains(value9.Name8.Name9))
                            {
                                continue;
                            }

                            if (!Name10(value9, value1, value2) && value4)
                            {
                                if (value9.Name7
                                    && value9.Name8.Name9 is not null
                                    && !value8.Contains(value9.Name8.Name9))
                                {
                                    if (value3.Name11.TryGetValue(value9.Name8.Name9, out Name12? value10))
                                    {
                                        value10.Name13 = true;
                                    }
                                }
                                else if (value9.Name7)
                                {
                                    Name14(value9.Name8, value9.Name15);
                                }
                                else
                                {
                                    Name16(
                                        Name17.Name18,
                                        value9.Name15,
                                        value9.Name19);
                                }
                            }
                        }

                        foreach (Name12 value11 in value3.Name11.Values)
                        {
                            if (value11.Name9 is null || !value8.Contains(value11.Name9))
                            {
                                continue;
                            }

                            if ((value11.Name20 || value11.Name21)
                                && !value11.Name22
                                && !value11.Name23
                                && !Name24(value11)
                                && value4)
                            {
                                Name16(
                                    Name17.Name18,
                                    value11.Name25,
                                    value11.Name26);
                            }

                            if (value11.Name13 && value4)
                            {
                                Name14(value11, value11.Name25);
                            }
                        }

                        foreach (Name27 value12 in value3.Name28.Values)
                        {
                            if (value12.Name29 is not null
                                && value8.Contains(value12.Name29)
                                && value12.Name30
                                && !value12.Name31
                                && value12.Name32 is Name33.Name34 or Name33.Name35
                                && value4)
                            {
                                Name36(value12, value12.Name37);
                            }
                        }

                        foreach (ISymbol value13 in value8)
                        {
                            if (value5
                                && value3.Name5.TryGetValue(value13, out Name4? value14)
                                && value14.Name7
                                && value14.Name8.Name9 is not null
                                && !value8.Contains(value14.Name8.Name9))
                            {
                                continue;
                            }

                            value3.Name5.Remove(value13);
                            value3.Name11.Remove(value13);
                            value3.Name28.Remove(value13);
                        }

                        return value3;
                    }
            // END_CITED
                        private bool Name10(Name45.Name46.Name4 value35, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock? value37)
                        {
                            if (value35.Name7)
                            {
                                return value35.Name372 && !value35.Name373;
                            }

                            if (value35.Name371 || (value35.Name372 && !value35.Name373))
                            {
                                return true;
                            }

                            return value35.Name8.Name339
                                || (value35.Name8.Name23
                                    && value35.Name8.Name9 is not null
                                    && Name2.TryGetValue(value35.Name8.Name9, out ControlFlowRegion? reg)
                                    && Name3(reg, value36.Ordinal)
                                    && (value37 is null || !Name3(reg, value37.Ordinal)));
                        }
                        private static bool Name24(Name45.Name46.Name12 value38) => value38.Name21 && !value38.Name342;
                        private void Name36(Name45.Name46.Name27 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42) =>
                            Name16(Name17.Name18, value42, value41.Name29?.Name ?? "…");
                        private void Name14(Name45.Name46.Name12 value43, global::Microsoft.CodeAnalysis.SyntaxNode value44) =>
                            Name16(Name17.Name18, value44, value43.Name26);
                                private void Name16(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name39(value15, value16, value18: null, value17);
                                private void Name39(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name41)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name42.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name43.Name44(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private sealed unsafe partial class Name1
                        {
                            internal Name1(
                                Dictionary<ISymbol, Name12> value370,
                                Dictionary<ISymbol, Name4> value371,
                                Dictionary<ISymbol, Name27> value372,
                                List<Name346> value373,
                                HashSet<Name12> value374)
                            {
                                Name11 = value370;
                                Name5 = value371;
                                Name28 = value372;
                                Name345 = value373;
                                Name347 = value374;
                            }

                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name12> Name11 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name4> Name5 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name27> Name28 { get; }
                            internal List<Name346> Name345 { get; }
                            internal HashSet<Name12> Name347 { get; }
                        }
                        private readonly struct Name346
                        {
                            internal Name346(string value375, Microsoft.CodeAnalysis.Text.TextSpan value376, int value377)
                            {
                                Name367 = value375;
                                Name368 = value376;
                                Name369 = value377;
                            }

                            internal string Name367 { get; }
                            internal Microsoft.CodeAnalysis.Text.TextSpan Name368 { get; }
                            internal int Name369 { get; }
                        }
                        private sealed unsafe partial class Name12
                        {
                            internal Name12(
                                ISymbol? value378,
                                ITypeSymbol value379,
                                bool value380,
                                bool value381,
                                bool value382,
                                bool value383,
                                bool value384,
                                SyntaxNode value385)
                            {
                                Name9 = value378;
                                Name338 = value379;
                                Name23 = value380;
                                Name339 = value381;
                                Name22 = value382;
                                Name340 = value383;
                                Name20 = value384;
                                Name25 = value385;
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol? Name9 { get; }
                            internal ITypeSymbol Name338 { get; }
                            internal bool Name23 { get; }
                            internal bool Name339 { get; }
                            internal bool Name22 { get; }
                            internal bool Name340 { get; }
                            internal bool Name20 { get; }
                            internal bool Name21 { get; set; }
                            internal bool Name341 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name342 { get; set; }
                            internal int Name343 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name25 { get; }
                            internal string Name26 => Name9?.Name ?? Name338.Name;
                            internal Name12 Name344() => (Name12)MemberwiseClone();
                        }
                        private sealed unsafe partial class Name27
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name29 { get; set; }
                            internal Name45.Name46.Name33 Name32 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name37 { get; set; }
                            internal Name27 Name366() => (Name27)MemberwiseClone();
                        }
                        private enum Name33
                        {
                            Name48 = 0,
                            Name34 = 1,
                            Name49 = 2,
                            Name50 = 3,
                            Name35 = 4,
                        }
                        private sealed unsafe partial class Name4
                        {
                            internal Name4(ISymbol? value386, Name12 value387, int value388, bool isUsing, SyntaxNode value389)
                            {
                                Name6 = value386;
                                Name8 = value387;
                                Name370 = value388;
                                Name371 = isUsing;
                                Name15 = value389;
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol? Name6 { get; }
                            internal Name45.Name46.Name12 Name8 { get; private set; }
                            internal int Name370 { get; set; }
                            internal bool Name371 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name372 { get; set; }
                            internal bool Name373 { get; set; }
                            internal bool Name374 { get; set; }
                            internal bool Name335 { get; set; }
                            internal bool Name336 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name15 { get; }
                            internal string Name19 => Name6?.Name ?? Name8.Name338.Name;
                            internal Name4 Name337(Name12 value390)
                            {
                                Name4 value391 = (Name4)MemberwiseClone();
                                value391.Name8 = value390;
                                return value391;
                            }
                        }
                    }

                    private interface Name47
                    {
                        Compilation Name304 { get; }
                        CancellationToken Name305 { get; }
                        ISymbol? Name375 { get; }
                        void Name44(Diagnostic value45);
                    }
                    private sealed unsafe partial class Name307 : Name47
                    {
                        private readonly OperationBlockAnalysisContext value392;
                        internal Name307(OperationBlockAnalysisContext value393)
                        {
                            value392 = value393;
                        }

                        public Compilation Name304 => value392.Compilation;
                        public CancellationToken Name305 => value392.CancellationToken;
                        public ISymbol? Name375 => value392.OwningSymbol;
                        public void Name44(Diagnostic value394) => value392.ReportDiagnostic(value394);
                    }
                    [Flags]
                    internal enum Name348
                    {
                        Name349 = 0,
                        Name350 = 1 << 0,
                        Name351 = 1 << 1,
                        Name352 = 1 << 2,
                        Name353 = 1 << 3,
                        Name354 = 1 << 4,
                        Name355 = 1 << 5,
                        Name356 = 1 << 6,
                        Name357 = 1 << 7,
                        Name358 = 1 << 8,
                        Name359 = 1 << 9,
                        Name360 = Name350 | Name351 | Name352,
                        Name361 = Name353 | Name354 | Name355,
                    }
                    internal sealed unsafe partial class Name300
                    {
                        private const string Name376 = "…30";
                        private readonly Dictionary<INamedTypeSymbol, Name348> Name377 = new(SymbolEqualityComparer.Default);
                        internal Name300(Compilation value395)
                        {
                            Name378 = value395.GetTypeByMetadataName(Name376 + "…31");
                            IAssemblySymbol? value396 = Name378?.ContainingAssembly;
                            if (value396 is null)
                            {
                                return;
                            }

                            INamedTypeSymbol? Name379(string value397, Name348 value398 = Name348.Name349)
                            {
                                INamedTypeSymbol? value399 = value396.GetTypeByMetadataName(Name376 + value397);
                                if (value399 is not null && value398 != Name348.Name349)
                                {
                                    Name377[value399] = value398;
                                }

                                return value399;
                            }

                            Name377[Name378!] = Name348.Name350;
                            Name379("…32", Name348.Name351);
                            Name379("…33", Name348.Name352);
                            Name379("…34", Name348.Name353);
                            Name379("…35", Name348.Name350);
                            Name379("…36", Name348.Name353);
                            Name379("…37", Name348.Name350);
                            Name379("…38", Name348.Name353);
                            Name379("…39", Name348.Name350);
                            Name379("…40", Name348.Name350);
                            Name379("…41", Name348.Name350);
                            Name379("…42", Name348.Name354);
                            Name379("…43", Name348.Name355);
                            Name379("…44", Name348.Name356);
                            Name379("…45", Name348.Name356);
                            Name379("…46", Name348.Name356);
                            Name379("…47", Name348.Name357);
                        }

                        internal INamedTypeSymbol? Name378 { get; }
                        internal bool Name312 => Name378 is not null;
                        internal bool Name365(ITypeSymbol? value400, Name348 value401)
                        {
                            if (value400 is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } value402)
                            {
                                value400 = value402.TypeArguments[0];
                            }

                            return value400 is INamedTypeSymbol value403
                                && Name377.TryGetValue(value403.OriginalDefinition, out Name348 value404)
                                && (value404 & value401) != Name348.Name349;
                        }
                    }
                }
            }

            """";

        private const string Source1076 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1076
            {
                internal static unsafe partial class Name17
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name40(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name40(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34) { }
                    private unsafe partial class Name46 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name38(
                        BasicBlock value1,
                        BasicBlock? value2,
                        Name1 value3,
                        bool value4,
                        bool value5)
                    {
                        HashSet<ISymbol> value8 = new(
                            Name2
                                .Where(value6 => Name3(value6.Value, value1.Ordinal)
                                    && (value2 is null || !Name3(value6.Value, value2.Ordinal)))
                                .Select(value7 => value7.Key),
                            SymbolEqualityComparer.Default);
                        if (value8.Count == 0)
                        {
                            return value3;
                        }

                        foreach (Name4 value9 in value3.Name5.Values)
                        {
                            if (value9.Name6 is null || !value8.Contains(value9.Name6))
                            {
                                continue;
                            }

                            if (value5 && value9.Name7 && value9.Name8.Name9 is not null
                                && !value8.Contains(value9.Name8.Name9))
                            {
                                continue;
                            }

                            if (!Name10(value9, value1, value2) && value4)
                            {
                                if (value9.Name7
                                    && value9.Name8.Name9 is not null
                                    && !value8.Contains(value9.Name8.Name9))
                                {
                                    if (value3.Name11.TryGetValue(value9.Name8.Name9, out Name12? value10))
                                    {
                                        value10.Name13 = true;
                                    }
                                }
                                else if (value9.Name7)
                                {
                                    Name14(value9.Name8, value9.Name15);
                                }
                                else
                                {
                                    Name16(
                                        Name17.Name18,
                                        value9.Name15,
                                        value9.Name19);
                                }
                            }
                        }

                        foreach (Name12 value11 in value3.Name11.Values)
                        {
                            if (value11.Name9 is null || !value8.Contains(value11.Name9))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            if ((value11.Name20 || value11.Name21)
                                && !value11.Name22
                                && !value11.Name23
                                && !Name24(value11)
                                && value4)
                            {
                                Name16(
                                    Name17.Name18,
                                    value11.Name25,
                                    value11.Name26);
                            }

                            if (value11.Name13 && value4)
                            {
                                Name14(value11, value11.Name25);
                            }
                        }

                        foreach (Name27 value12 in value3.Name28.Values)
                        {
                            if (value12.Name29 is not null
                                && value8.Contains(value12.Name29)
                                && value12.Name30
                                && !value12.Name31
                                && value12.Name32 is Name33.Name34 or Name33.Name35
                                && value4)
                            {
                                Name36(value12, value12.Name37);
                            }
                        }

                        foreach (ISymbol value13 in value8)
                        {
                            if (value5
                                && value3.Name5.TryGetValue(value13, out Name4? value14)
                                && value14.Name7
                                && value14.Name8.Name9 is not null
                                && !value8.Contains(value14.Name8.Name9))
                            {
                                continue;
                            }

                            value3.Name5.Remove(value13);
                            value3.Name11.Remove(value13);
                            value3.Name28.Remove(value13);
                        }

                        return value3;
                    }
            // END_CITED
                        private readonly Name45.Name47 Name43 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<string> Name42 = default!;
                        private bool Name41;
                        private bool Name10(Name45.Name46.Name4 value35, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock? value37) { return default!; }
                        private void Complete(global::System.Collections.Generic.List<Name1> exits)
                        {
                            foreach (Name1 exit in exits)
                            {
                                foreach (Name4 item in exit.Name5.Values)
                                {
                                    Name16(Name17.Name18, item.Name15, item.Name19);
                                }

                                foreach (Name12 transfer in exit.Name11.Values)
                                {
                                    Name16(Name17.Name18, transfer.Name25, transfer.Name26);
                                }
                            }
                        }
                        private static bool Name24(Name45.Name46.Name12 value38) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value39, int value40) { return default!; }
                        private void Name36(Name45.Name46.Name27 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42) { }
                        private void Name14(Name45.Name46.Name12 value43, global::Microsoft.CodeAnalysis.SyntaxNode value44) { }
                                private void Name16(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name39(value15, value16, value18: null, value17);
                                private void Name39(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name41)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name42.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name43.Name44(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name12> Name11 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name4> Name5 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name27> Name28 { get; }
                        }
                        private unsafe partial class Name12
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name9 { get; }
                            internal bool Name23 { get; }
                            internal bool Name22 { get; }
                            internal bool Name20 { get; }
                            internal bool Name21 { get; set; }
                            internal bool Name13 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name25 { get; }
                            internal string Name26 { get; }
                        }
                        private unsafe partial class Name27
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name29 { get; set; }
                            internal Name45.Name46.Name33 Name32 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name37 { get; set; }
                        }
                        private enum Name33
                        {
                            Name48 = 0,
                            Name34 = 1,
                            Name49 = 2,
                            Name50 = 3,
                            Name35 = 4,
                        }
                        private unsafe partial class Name4
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol? Name6 { get; }
                            internal Name45.Name46.Name12 Name8 { get; set; }
                            internal bool Name7 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name15 { get; }
                            internal string Name19 { get; }
                        }
                    }
                    private unsafe partial interface Name47
                    {
                        void Name44(global::Microsoft.CodeAnalysis.Diagnostic value45);
                    }
                }
            }

            """";

        private const string Source1077 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1077
            {
                internal static unsafe partial class Name17
                {
                    internal static readonly global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name18 = Name40(
                    "…1",
                    "…2",
                    "…3");
                    private static global::Microsoft.CodeAnalysis.DiagnosticDescriptor Name40(string value29, string value30, string value31, global::Microsoft.CodeAnalysis.DiagnosticSeverity value32 = (global::Microsoft.CodeAnalysis.DiagnosticSeverity)3, string? value33 = default) { return default!; }
                }
                public unsafe partial class Name45 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value34)
                    {
                        if (value34 is null)
                        {
                            throw new ArgumentNullException(nameof(value34));
                        }

                        value34.EnableConcurrentExecution();
                        value34.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
                        value34.RegisterCompilationStartAction(value410 =>
                        {
                            Name300 value411 = new(value410.Compilation);
                            if (!value411.Name312)
                            {
                                return;
                            }

                            value410.RegisterOperationBlockAction(value412 =>
                            {
                                Name46 value413 = new(value412, value411);
                                foreach (IOperation value414 in value412.OperationBlocks)
                                {
                                    value413.Name316(value414);
                                }
                            });
                        });
                    }
                    private unsafe partial class Name46 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
                        private readonly Name45.Name47 Name43;
                        private readonly Name45.Name300 Name301;
                        private Dictionary<ISymbol, Name45.Name46.Name4> Name302 = new(SymbolEqualityComparer.Default);
                        private Dictionary<ISymbol, Name45.Name46.Name12> Name303 = new(SymbolEqualityComparer.Default);
                        private Dictionary<ISymbol, Name45.Name46.Name27> Name304 = new(SymbolEqualityComparer.Default);
                        private List<Name45.Name46.Name346> Name305 = [];
                        private HashSet<Name45.Name46.Name12> Name306 = [];
                        private readonly Dictionary<ISymbol, ControlFlowRegion> Name2 = new(SymbolEqualityComparer.Default);
                        private readonly HashSet<string> Name42 = new(StringComparer.Ordinal);
                        private bool Name41;

                        internal Name46(OperationBlockAnalysisContext value300, Name45.Name300 value301)
                        {
                            Name43 = new Name45.Name307(value300);
                            Name301 = value301;
                        }

                        internal void Name316(IOperation value302)
                        {
                            Name43.Name305.ThrowIfCancellationRequested();
                            if (value302 is IMethodBodyOperation value303)
                            {
                                Name211(ControlFlowGraph.Create(value303, Name43.Name305));
                                return;
                            }

                            if (value302.Parent is IMethodBodyOperation value304)
                            {
                                Name211(ControlFlowGraph.Create(value304, Name43.Name305));
                                return;
                            }

                            if (value302 is IBlockOperation value305 && value305.Parent is null)
                            {
                                Name211(ControlFlowGraph.Create(value305, Name43.Name305));
                                return;
                            }
                        }

                        private bool Name202(ITypeSymbol? value306) => Name301.Name365(value306, Name45.Name348.Name360);
                        private bool Name205(ITypeSymbol? value307) => Name301.Name365(value307, Name45.Name348.Name361);
                        private bool Name207(ITypeSymbol? value308) => Name301.Name365(value308, Name45.Name348.Name356);
                        private bool Name209(ITypeSymbol? value309) => Name301.Name365(value309, Name45.Name348.Name357);

                        private void Name211(ControlFlowGraph value310)
                        {
                            Name212(value310);
                            if (Name43.Name375 is IMethodSymbol owningMethod)
                            {
                                foreach (IParameterSymbol p in owningMethod.Parameters)
                                {
                                    if (Name202(p.Type) && !Name303.ContainsKey(p))
                                    {
                                        SyntaxNode pSyntax = p.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() ?? value310.OriginalOperation.Syntax;
                                        Name318(p, p.Type, Name301.Name365(p.Type, Name45.Name348.Name350), false, Name301.Name365(p.Type, Name45.Name348.Name352), pSyntax);
                                    }
                                }
                            }

                            Name1 initial = Name317();
                            Dictionary<BasicBlock, Name1> entryStates = new();
                            Dictionary<BasicBlock, Name1> value311 = new();
                            Queue<BasicBlock> work = new();
                            foreach (BasicBlock b in value310.Blocks)
                            {
                                if (b.Kind == BasicBlockKind.Entry)
                                {
                                    work.Enqueue(b);
                                }
                            }

                            Name41 = true;
                            while (work.Count != 0)
                            {
                                Name43.Name305.ThrowIfCancellationRequested();
                                BasicBlock value312 = work.Dequeue();
                                Name1 incoming;
                                if (value312.Kind == BasicBlockKind.Entry)
                                {
                                    incoming = Name217(initial);
                                }
                                else
                                {
                                    Name1[] preds = value312.Predecessors
                                        .Where(br => br.Source is not null && value311.ContainsKey(br.Source))
                                        .Select(br => Name216(value310, br, value311[br.Source!], false))
                                        .ToArray();
                                    if (preds.Length == 0)
                                    {
                                        continue;
                                    }

                                    incoming = MergeFlowSnapshots(preds);
                                }

                                if (entryStates.TryGetValue(value312, out Name1? prevEntry) && FlowSnapshotsEqual(prevEntry, incoming))
                                {
                                    continue;
                                }

                                entryStates[value312] = incoming;
                                Name319(incoming);
                                VisitFlowBlock(value312);
                                Name1 outgoing = Name317();
                                bool changed = !value311.TryGetValue(value312, out Name1? prevExit) || !FlowSnapshotsEqual(prevExit, outgoing);
                                value311[value312] = outgoing;
                                if (changed)
                                {
                                    if (value312.FallThroughSuccessor?.Destination is { } fallDest)
                                    {
                                        work.Enqueue(fallDest);
                                    }

                                    if (value312.ConditionalSuccessor?.Destination is { } condDest)
                                    {
                                        work.Enqueue(condDest);
                                    }
                                }
                            }

                            Name41 = false;
                            Name213(value310, value311);
                            foreach (BasicBlock block in value310.Blocks)
                            {
                                Name43.Name305.ThrowIfCancellationRequested();
                                if (!entryStates.TryGetValue(block, out Name1? stableIncoming))
                                {
                                    continue;
                                }

                                Name319(stableIncoming);
                                VisitFlowBlock(block);
                            }
                        }

                        private void VisitFlowBlock(BasicBlock block)
                        {
                            foreach (IOperation op in block.Operations)
                            {
                                Visit(op);
                            }

                            if (block.BranchValue is not null)
                            {
                                Visit(block.BranchValue);
                            }
                        }

                        private static bool FlowSnapshotsEqual(Name1 left, Name1 right)
                        {
                            if (left.Name11.Count != right.Name11.Count || left.Name5.Count != right.Name5.Count || left.Name28.Count != right.Name28.Count)
                            {
                                return false;
                            }

                            foreach (KeyValuePair<ISymbol, Name12> pair in left.Name11)
                            {
                                if (!right.Name11.TryGetValue(pair.Key, out Name12? other)
                                    || pair.Value.Name21 != other.Name21
                                    || pair.Value.Name13 != other.Name13
                                    || pair.Value.Name342 != other.Name342
                                    || pair.Value.Name343 != other.Name343)
                                {
                                    return false;
                                }
                            }

                            foreach (KeyValuePair<ISymbol, Name4> pair in left.Name5)
                            {
                                if (!right.Name5.TryGetValue(pair.Key, out Name4? other)
                                    || pair.Value.Name7 != other.Name7
                                    || pair.Value.Name372 != other.Name372
                                    || pair.Value.Name373 != other.Name373
                                    || pair.Value.Name335 != other.Name335)
                                {
                                    return false;
                                }
                            }

                            foreach (KeyValuePair<ISymbol, Name27> pair in left.Name28)
                            {
                                if (!right.Name28.TryGetValue(pair.Key, out Name27? other)
                                    || pair.Value.Name32 != other.Name32
                                    || pair.Value.Name30 != other.Name30
                                    || pair.Value.Name31 != other.Name31)
                                {
                                    return false;
                                }
                            }

                            return true;
                        }

                        private static Name1 MergeFlowSnapshots(Name1[] states)
                        {
                            Name1 merged = Name217(states[0]);
                            for (int i = 1; i < states.Length; i++)
                            {
                                Name1 next = states[i];
                                foreach (KeyValuePair<ISymbol, Name12> pair in next.Name11)
                                {
                                    if (!merged.Name11.TryGetValue(pair.Key, out Name12? cur))
                                    {
                                        merged.Name11[pair.Key] = pair.Value.Name344();
                                    }
                                    else
                                    {
                                        if (cur.Name21 != pair.Value.Name21)
                                        {
                                            cur.Name342 = true;
                                        }

                                        cur.Name21 &= pair.Value.Name21;
                                        cur.Name13 |= pair.Value.Name13;
                                    }
                                }

                                foreach (KeyValuePair<ISymbol, Name4> pair in next.Name5)
                                {
                                    if (!merged.Name5.TryGetValue(pair.Key, out Name4? cur))
                                    {
                                        Name12 ownerCopy = merged.Name11.TryGetValue(pair.Value.Name8.Name9 ?? pair.Key, out Name12? mapped) ? mapped : pair.Value.Name8.Name344();
                                        merged.Name5[pair.Key] = pair.Value.Name337(ownerCopy);
                                    }
                                    else
                                    {
                                        if (cur.Name372 != pair.Value.Name372)
                                        {
                                            cur.Name373 = true;
                                        }

                                        cur.Name372 &= pair.Value.Name372;
                                        cur.Name7 |= pair.Value.Name7;
                                    }
                                }

                                foreach (KeyValuePair<ISymbol, Name27> pair in next.Name28)
                                {
                                    if (!merged.Name28.TryGetValue(pair.Key, out Name27? cur))
                                    {
                                        merged.Name28[pair.Key] = pair.Value.Name366();
                                    }
                                    else if (cur.Name32 != pair.Value.Name32)
                                    {
                                        cur.Name32 = Name33.Name35;
                                    }
                                }
                            }

                            return merged;
                        }

                        private static IOperation? UnwrapFlowOp(IOperation? op)
                        {
                            while (op is IConversionOperation { IsImplicit: true } conv)
                            {
                                op = conv.Operand;
                            }

                            return op;
                        }

                        private static ISymbol? GetFlowSymbol(IOperation? op) =>
                            op switch
                            {
                                ILocalReferenceOperation l => l.Local,
                                IParameterReferenceOperation p => p.Parameter,
                                IFieldReferenceOperation f => f.Field,
                                IPropertyReferenceOperation pr => pr.Property,
                                _ => null,
                            };

                        private static ISymbol? GetPreparedOutSymbol(IOperation op) =>
                            op is IDeclarationExpressionOperation decl
                                ? GetFlowSymbol(UnwrapFlowOp(decl.Expression))
                                : GetFlowSymbol(UnwrapFlowOp(op));

                        private static bool IsUsingSyntaxNode(SyntaxNode syntax, ISymbol? symbol) =>
                            symbol is ILocalSymbol
                            && syntax.AncestorsAndSelf().OfType<LocalDeclarationStatementSyntax>().Any(d => d.UsingKeyword.RawKind != 0);

                        private static bool IsDirectScopedLocalInit(SyntaxNode syntax, ISymbol? symbol) =>
                            symbol is ILocalSymbol
                            && syntax.Parent is EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax };

                        private Name12? GetFlowOwner(IOperation? op) =>
                            GetFlowSymbol(op) is { } sym && Name303.TryGetValue(sym, out Name12? owner) ? owner : null;

                        public override void VisitVariableDeclarator(IVariableDeclaratorOperation operation)
                        {
                            if (operation.Initializer?.Value is { } init)
                            {
                                BindFlowAssignment(operation.Symbol, operation.Symbol.Type, UnwrapFlowOp(init), operation.Syntax);
                            }

                            base.VisitVariableDeclarator(operation);
                        }

                        public override void VisitSimpleAssignment(ISimpleAssignmentOperation operation)
                        {
                            ISymbol? sym = GetFlowSymbol(UnwrapFlowOp(operation.Target));
                            if (sym is not null && operation.Target.Type is { } targetType)
                            {
                                BindFlowAssignment(sym, targetType, UnwrapFlowOp(operation.Value), operation.Syntax);
                            }

                            base.VisitSimpleAssignment(operation);
                        }

                        private void BindFlowAssignment(ISymbol targetSym, ITypeSymbol targetType, IOperation? value, SyntaxNode syntax)
                        {
                            if (Name202(targetType))
                            {
                                Name318(
                                    targetSym,
                                    targetType,
                                    Name301.Name365(targetType, Name45.Name348.Name350),
                                    IsUsingSyntaxNode(syntax, targetSym),
                                    Name301.Name365(targetType, Name45.Name348.Name352),
                                    syntax);
                            }
                            else if (Name205(targetType))
                            {
                                if (value is IDefaultValueOperation
                                    or IObjectCreationOperation { Constructor.IsImplicitlyDeclared: true, Arguments.IsEmpty: true })
                                {
                                    if (targetSym is ILocalSymbol localSym)
                                    {
                                        Name12 defaultOwner = new(null, targetType, Name301.Name365(targetType, Name45.Name348.Name350), false, false, false, false, syntax);
                                        Name302[localSym] = new Name4(localSym, defaultOwner, 0, isUsing: false, syntax) { Name372 = true };
                                    }
                                }
                                else if (value is IInvocationOperation acq)
                                {
                                    RegisterAcquiredHandle(targetSym, acq);
                                }
                            }
                            else if (Name207(targetType))
                            {
                                Name304[targetSym] = new Name27
                                {
                                    Name29 = targetSym,
                                    Name30 = targetSym is ILocalSymbol,
                                    Name31 = IsUsingSyntaxNode(syntax, targetSym),
                                    Name32 = Name33.Name34,
                                    Name37 = syntax,
                                };
                            }
                        }

                        private void RegisterAcquiredHandle(ISymbol targetSym, IInvocationOperation acq)
                        {
                            Name12? owner = GetFlowOwner(UnwrapFlowOp(acq.Instance));
                            if (owner is null)
                            {
                                return;
                            }

                            bool scoped = acq.TargetMethod.Parameters.Any(p => p.ScopedKind != ScopedKind.None)
                                || acq.TargetMethod.ReturnType.IsRefLikeType;
                            Name4 handle = new(targetSym, owner, owner.Name343, IsUsingSyntaxNode(acq.Syntax, targetSym), acq.Syntax);
                            if (scoped && owner.Name341 && IsDirectScopedLocalInit(acq.Syntax, targetSym))
                            {
                                handle.Name7 = true;
                                owner.Name342 = false;
                                owner.Name13 = true;
                            }

                            Name302[targetSym] = handle;
                        }

                        private void RegisterScopedGroupFlowHandles(IInvocationOperation invocation)
                        {
                            Name12? owner = GetFlowOwner(UnwrapFlowOp(invocation.Instance ?? invocation.Arguments.FirstOrDefault()?.Value));
                            if (owner is null)
                            {
                                return;
                            }

                            foreach (IArgumentOperation argument in invocation.Arguments)
                            {
                                if (argument.Parameter?.RefKind != RefKind.Out || !Name205(argument.Value.Type))
                                {
                                    continue;
                                }

                                ISymbol? sym = GetPreparedOutSymbol(argument.Value);
                                if (sym is not ILocalSymbol)
                                {
                                    Name16(Name17.Name18, argument.Syntax, invocation.TargetMethod.Name);
                                    continue;
                                }

                                Name4 handle = new(sym, owner, owner.Name343, isUsing: false, argument.Syntax)
                                {
                                    Name7 = true,
                                };
                                Name302[sym] = handle;
                                owner.Name342 = false;
                                owner.Name13 = true;
                            }
                        }

                        public override void VisitInvocation(IInvocationOperation operation)
                        {
                            if (operation.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                                && operation.Arguments.Any(a => a.Parameter?.RefKind == RefKind.Out && Name205(a.Parameter.Type)))
                            {
                                bool group = operation.Arguments.Length >= 11;
                                IOperation? ownerOp = group
                                    ? operation.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == 1)?.Value
                                    : operation.Instance;
                                if (GetFlowOwner(UnwrapFlowOp(ownerOp)) is { } owner)
                                {
                                    Name224(operation, owner, group);
                                }
                            }
                            else if (operation.TargetMethod.ReturnsVoid
                                && operation.Arguments.Any(a => a.Parameter?.RefKind == RefKind.Out && Name205(a.Parameter.Type)))
                            {
                                RegisterScopedGroupFlowHandles(operation);
                            }
                            else if (operation.Instance is { } inst && GetFlowSymbol(UnwrapFlowOp(inst)) is { } recvSym)
                            {
                                if (operation.TargetMethod.Parameters.IsEmpty && operation.TargetMethod.ReturnsVoid)
                                {
                                    if (Name302.TryGetValue(recvSym, out Name4? h))
                                    {
                                        h.Name372 = true;
                                    }

                                    if (Name303.TryGetValue(recvSym, out Name12? o))
                                    {
                                        if (o.Name13)
                                        {
                                            o.Name13 = false;
                                            o.Name343++;
                                        }
                                        else
                                        {
                                            o.Name21 = true;
                                        }
                                    }

                                    if (Name304.TryGetValue(recvSym, out Name27? t))
                                    {
                                        t.Name32 = Name33.Name49;
                                    }
                                }
                            }

                            base.VisitInvocation(operation);
                        }

                        private Name1 Name317() =>
                            Name217(new Name1(Name303, Name302, Name304, Name305, Name306));

                        private void Name319(Name1 value420)
                        {
                            Name1 value421 = Name217(value420);
                            Name303 = value421.Name11;
                            Name302 = value421.Name5;
                            Name304 = value421.Name28;
                            Name305 = value421.Name345;
                            Name306 = value421.Name347;
                        }

                        private void Name212(ControlFlowGraph value313)
                        {
                            Name2.Clear();
                            foreach (ControlFlowRegion value314 in Name214(value313.Root))
                            {
                                if (value314.Kind != ControlFlowRegionKind.LocalLifetime)
                                {
                                    continue;
                                }

                                foreach (ILocalSymbol value315 in value314.Locals)
                                {
                                    if (Name202(value315.Type)
                                        || Name205(value315.Type)
                                        || Name207(value315.Type)
                                        || Name209(value315.Type))
                                    {
                                        Name2[value315] = value314;
                                    }
                                }
                            }
                        }

                        private void Name213(
                            ControlFlowGraph value316,
                            IReadOnlyDictionary<BasicBlock, Name1> value317)
                        {
                            foreach (KeyValuePair<BasicBlock, Name1> value318 in value317)
                            {
                                if (Name215(value316, value318.Key))
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch? value319 in new[] { value318.Key.ConditionalSuccessor, value318.Key.FallThroughSuccessor })
                                {
                                    if (value319 is null)
                                    {
                                        continue;
                                    }

                                    _ = Name216(value316, value319, value318.Value, true);
                                }
                            }
                        }

                        private Name1 Name216(
                            ControlFlowGraph value320,
                            ControlFlowBranch value321,
                            Name1 value322,
                            bool value323)
                        {
                            Name1 value324 = Name217(value322);
                            ControlFlowRegion[] value325 = Name218(value320, value321);
                            bool value326 = value325.Length != 0;
                            return value321.Source is null
                                ? value324
                                : Name38(
                                    value321.Source,
                                    value321.Destination,
                                    value324,
                                    value323,
                                    value326);
                        }

                        private static ControlFlowRegion[] Name218(
                            ControlFlowGraph value327,
                            ControlFlowBranch value328)
                        {
                            if (!value328.FinallyRegions.IsDefaultOrEmpty)
                            {
                                return value328.FinallyRegions.ToArray();
                            }

                            if (value328.Destination is null
                                && value328.Source is not null
                                && (value328.Semantics == ControlFlowBranchSemantics.Throw
                                    || (value328.Semantics == ControlFlowBranchSemantics.StructuredExceptionHandling
                                        && !Name215(value327, value328.Source))))
                            {
                                return Name214(value327.Root)
                                .Where(value329 => value329.Kind == ControlFlowRegionKind.TryAndFinally)
                                .Where(value330 => value330.NestedRegions.Any(value331 =>
                                    value331.Kind == ControlFlowRegionKind.Try
                                    && Name3(value331, value328.Source.Ordinal)))
                                .OrderBy(value332 => value332.LastBlockOrdinal - value332.FirstBlockOrdinal)
                                .SelectMany(value333 => value333.NestedRegions
                                    .Where(value334 => value334.Kind == ControlFlowRegionKind.Finally))
                                .ToArray();
                            }

                            return [];
                        }

                        private static bool Name215(ControlFlowGraph value335, BasicBlock value336) =>
                            Name214(value335.Root)
                                .Where(value337 => value337.Kind == ControlFlowRegionKind.Finally)
                                .Any(value338 => Name3(value338, value336.Ordinal));

                        private static IEnumerable<ControlFlowRegion> Name214(ControlFlowRegion value339)
                        {
                            yield return value339;
                            foreach (ControlFlowRegion value340 in value339.NestedRegions)
                            {
                                foreach (ControlFlowRegion value341 in Name214(value340))
                                {
                                    yield return value341;
                                }
                            }
                        }

                        private static Name1 Name217(Name1 value342)
                        {
                            Dictionary<ISymbol, Name12> value343 = new(SymbolEqualityComparer.Default);
                            Dictionary<Name12, Name12> value344 = new();
                            foreach (KeyValuePair<ISymbol, Name12> value345 in value342.Name11)
                            {
                                Name12 value346 = value345.Value.Name344();
                                value343.Add(value345.Key, value346);
                                value344.Add(value345.Value, value346);
                            }

                            Dictionary<ISymbol, Name4> value347 = new(SymbolEqualityComparer.Default);
                            foreach (KeyValuePair<ISymbol, Name4> value348 in value342.Name5)
                            {
                                Name12 value349 = value344.TryGetValue(value348.Value.Name8, out Name12? value350)
                                    ? value350
                                    : value348.Value.Name8.Name344();
                                value347.Add(value348.Key, value348.Value.Name337(value349));
                            }

                            Dictionary<ISymbol, Name27> value351 = new(SymbolEqualityComparer.Default);
                            foreach (KeyValuePair<ISymbol, Name27> value352 in value342.Name28)
                            {
                                value351.Add(value352.Key, value352.Value.Name366());
                            }

                            HashSet<Name12> value353 = [];
                            foreach (Name12 value354 in value342.Name347)
                            {
                                value353.Add(value344.TryGetValue(value354, out Name12? value355) ? value355 : value354.Name344());
                            }

                            return new Name1(value343, value347, value351, [.. value342.Name345], value353);
                        }

                        private void Name318(
                            ISymbol? value356,
                            ITypeSymbol value357,
                            bool value358,
                            bool value359,
                            bool value360,
                            SyntaxNode value361)
                        {
                            Name12 value362 = new(
                                value356,
                                value357,
                                value358,
                                Name301.Name365(value357, Name45.Name348.Name352),
                                value359,
                                value356 is IFieldSymbol,
                                value360,
                                value361);
                            value362.Name341 = value356 is ILocalSymbol
                                && (!value358 || value359);
                            if (value356 is not null)
                            {
                                Name303[value356] = value362;
                            }
                        }

                        private void Name224(
                            IInvocationOperation value363,
                            Name12 value364,
                            bool value365)
                        {
                            bool value366 = value365 || string.Equals(value363.TargetMethod.Name, "…1", StringComparison.Ordinal);
                            foreach (IArgumentOperation value367 in value363.Arguments)
                            {
                                if (value367.Parameter?.RefKind != RefKind.Out || !Name205(value367.Parameter.Type))
                                {
                                    continue;
                                }

                                ISymbol? value368 = GetPreparedOutSymbol(value367.Value);
                                if (value368 is not ILocalSymbol)
                                {
                                    continue;
                                }

                                Name302[value368] = new Name4(value368, value364, value364.Name343,
                                    isUsing: false, value363.Syntax)
                                {
                                    Name335 = true,
                                    Name336 = value364.Name13,
                                    Name7 = value366 && value364.Name341
                                };
                            }

                            if (value366 && value364.Name341)
                            {
                                value364.Name342 |= !value364.Name13;
                                value364.Name13 = true;
                            }
                        }
                        private static bool Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value39, int value40)
                        {
                            return value40 >= value39.FirstBlockOrdinal && value40 <= value39.LastBlockOrdinal;
                        }
            // BEGIN_CITED
                    private Name1 Name38(
                        BasicBlock value1,
                        BasicBlock? value2,
                        Name1 value3,
                        bool value4,
                        bool value5)
                    {
                        HashSet<ISymbol> value8 = new(
                            Name2
                                .Where(value6 => Name3(value6.Value, value1.Ordinal)
                                    && (value2 is null || !Name3(value6.Value, value2.Ordinal)))
                                .Select(value7 => value7.Key),
                            SymbolEqualityComparer.Default);
                        if (value8.Count == 0)
                        {
                            return value3;
                        }

                        foreach (Name4 value9 in value3.Name5.Values)
                        {
                            if (value9.Name6 is null || !value8.Contains(value9.Name6))
                            {
                                continue;
                            }

                            if (value5 && value9.Name7 && value9.Name8.Name9 is not null
                                && !value8.Contains(value9.Name8.Name9))
                            {
                                continue;
                            }

                            if (!Name10(value9, value1, value2) && value4)
                            {
                                if (value9.Name7
                                    && value9.Name8.Name9 is not null
                                    && !value8.Contains(value9.Name8.Name9))
                                {
                                    if (value3.Name11.TryGetValue(value9.Name8.Name9, out Name12? value10))
                                    {
                                        value10.Name13 = true;
                                    }
                                }
                                else if (value9.Name7)
                                {
                                    Name14(value9.Name8, value9.Name15);
                                }
                                else
                                {
                                    Name16(
                                        Name17.Name18,
                                        value9.Name15,
                                        value9.Name19);
                                }
                            }
                        }

                        foreach (Name12 value11 in value3.Name11.Values)
                        {
                            if (value11.Name9 is null || !value8.Contains(value11.Name9))
                            {
                                continue;
                            }

                            if ((value11.Name20 || value11.Name21)
                                && !value11.Name22
                                && !value11.Name23
                                && !Name24(value11)
                                && value4)
                            {
                                Name16(
                                    Name17.Name18,
                                    value11.Name25,
                                    value11.Name26);
                            }

                            if (value11.Name13 && value4)
                            {
                                Name14(value11, value11.Name25);
                            }
                        }

                        foreach (Name27 value12 in value3.Name28.Values)
                        {
                            if (value12.Name29 is not null
                                && value8.Contains(value12.Name29)
                                && value12.Name30
                                && !value12.Name31
                                && value12.Name32 is Name33.Name34 or Name33.Name35
                                && value4)
                            {
                                Name36(value12, value12.Name37);
                            }
                        }

                        foreach (ISymbol value13 in value8)
                        {
                            if (value5   // <- MUST-FIRE here
                                && value3.Name5.TryGetValue(value13, out Name4? value14)
                                && value14.Name7
                                && value14.Name8.Name9 is not null
                                && !value8.Contains(value14.Name8.Name9))
                            {
                                continue;
                            }

                            value3.Name5.Remove(value13);
                            value3.Name11.Remove(value13);
                            value3.Name28.Remove(value13);
                        }

                        return value3;
                    }
            // END_CITED
                        private bool Name10(Name45.Name46.Name4 value35, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value36, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock? value37)
                        {
                            if (value35.Name7)
                            {
                                return value35.Name372 && !value35.Name373;
                            }

                            if (value35.Name371 || (value35.Name372 && !value35.Name373))
                            {
                                return true;
                            }

                            return value35.Name8.Name339
                                || (value35.Name8.Name23
                                    && value35.Name8.Name9 is not null
                                    && Name2.TryGetValue(value35.Name8.Name9, out ControlFlowRegion? reg)
                                    && Name3(reg, value36.Ordinal)
                                    && (value37 is null || !Name3(reg, value37.Ordinal)));
                        }
                        private static bool Name24(Name45.Name46.Name12 value38) => value38.Name21 && !value38.Name342;
                        private void Name36(Name45.Name46.Name27 value41, global::Microsoft.CodeAnalysis.SyntaxNode value42) =>
                            Name16(Name17.Name18, value42, value41.Name29?.Name ?? "…");
                        private void Name14(Name45.Name46.Name12 value43, global::Microsoft.CodeAnalysis.SyntaxNode value44) =>
                            Name16(Name17.Name18, value44, value43.Name26);
                                private void Name16(DiagnosticDescriptor value15, SyntaxNode value16, params object[] value17) =>
                        Name39(value15, value16, value18: null, value17);
                                private void Name39(
                        DiagnosticDescriptor value19,
                        SyntaxNode value20,
                        string? value18,
                        params object[] value21)
                    {
                        if (Name41)
                        {
                            return;
                        }

                        string value22 = value19.Id + "…1" + value20.SpanStart + "…2" + string.Join("…3", value21);
                        if (!Name42.Add(value22))
                        {
                            return;
                        }

                        FileLinePositionSpan value23 = value20.GetLocation().GetLineSpan();
                        string value25 = value18
                            ?? string.Join("…4", value21.Select(value24 => value24?.ToString() ?? string.Empty));
                        string value27 = string.IsNullOrEmpty(value23.Path)
                            ? value20.SyntaxTree.FilePath is { Length: > 0 } value26 ? value26 : "…5"
                            : value23.Path;
                        ImmutableDictionary<string, string?> value28 = ImmutableDictionary<string, string?>.Empty
                            .Add("…6", value19.Id)
                            .Add("…7", value25)
                            .Add("…8", value25)
                            .Add("…9", $"{value27}…10{value23.StartLinePosition.Line + 1}…11{value23.StartLinePosition.Character + 1}")
                            .Add("…12", value27)
                            .Add("…13", (value23.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…14", (value23.StartLinePosition.Character + 1).ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…15", value19.Title.ToString(System.Globalization.CultureInfo.InvariantCulture))
                            .Add("…16", value19.Id);
                        Name43.Name44(Diagnostic.Create(
                            value19,
                            value20.GetLocation(),
                            properties: value28,
                            messageArgs: value21));
                    }
                        private sealed unsafe partial class Name1
                        {
                            internal Name1(
                                Dictionary<ISymbol, Name12> value370,
                                Dictionary<ISymbol, Name4> value371,
                                Dictionary<ISymbol, Name27> value372,
                                List<Name346> value373,
                                HashSet<Name12> value374)
                            {
                                Name11 = value370;
                                Name5 = value371;
                                Name28 = value372;
                                Name345 = value373;
                                Name347 = value374;
                            }

                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name12> Name11 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name4> Name5 { get; }
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name45.Name46.Name27> Name28 { get; }
                            internal List<Name346> Name345 { get; }
                            internal HashSet<Name12> Name347 { get; }
                        }
                        private readonly struct Name346
                        {
                            internal Name346(string value375, Microsoft.CodeAnalysis.Text.TextSpan value376, int value377)
                            {
                                Name367 = value375;
                                Name368 = value376;
                                Name369 = value377;
                            }

                            internal string Name367 { get; }
                            internal Microsoft.CodeAnalysis.Text.TextSpan Name368 { get; }
                            internal int Name369 { get; }
                        }
                        private sealed unsafe partial class Name12
                        {
                            internal Name12(
                                ISymbol? value378,
                                ITypeSymbol value379,
                                bool value380,
                                bool value381,
                                bool value382,
                                bool value383,
                                bool value384,
                                SyntaxNode value385)
                            {
                                Name9 = value378;
                                Name338 = value379;
                                Name23 = value380;
                                Name339 = value381;
                                Name22 = value382;
                                Name340 = value383;
                                Name20 = value384;
                                Name25 = value385;
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol? Name9 { get; }
                            internal ITypeSymbol Name338 { get; }
                            internal bool Name23 { get; }
                            internal bool Name339 { get; }
                            internal bool Name22 { get; }
                            internal bool Name340 { get; }
                            internal bool Name20 { get; }
                            internal bool Name21 { get; set; }
                            internal bool Name341 { get; set; }
                            internal bool Name13 { get; set; }
                            internal bool Name342 { get; set; }
                            internal int Name343 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name25 { get; }
                            internal string Name26 => Name9?.Name ?? Name338.Name;
                            internal Name12 Name344() => (Name12)MemberwiseClone();
                        }
                        private sealed unsafe partial class Name27
                        {
                            internal global::Microsoft.CodeAnalysis.ISymbol Name29 { get; set; }
                            internal Name45.Name46.Name33 Name32 { get; set; }
                            internal bool Name30 { get; set; }
                            internal bool Name31 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name37 { get; set; }
                            internal Name27 Name366() => (Name27)MemberwiseClone();
                        }
                        private enum Name33
                        {
                            Name48 = 0,
                            Name34 = 1,
                            Name49 = 2,
                            Name50 = 3,
                            Name35 = 4,
                        }
                        private sealed unsafe partial class Name4
                        {
                            internal Name4(ISymbol? value386, Name12 value387, int value388, bool isUsing, SyntaxNode value389)
                            {
                                Name6 = value386;
                                Name8 = value387;
                                Name370 = value388;
                                Name371 = isUsing;
                                Name15 = value389;
                            }

                            internal global::Microsoft.CodeAnalysis.ISymbol? Name6 { get; }
                            internal Name45.Name46.Name12 Name8 { get; private set; }
                            internal int Name370 { get; set; }
                            internal bool Name371 { get; set; }
                            internal bool Name7 { get; set; }
                            internal bool Name372 { get; set; }
                            internal bool Name373 { get; set; }
                            internal bool Name374 { get; set; }
                            internal bool Name335 { get; set; }
                            internal bool Name336 { get; set; }
                            internal global::Microsoft.CodeAnalysis.SyntaxNode Name15 { get; }
                            internal string Name19 => Name6?.Name ?? Name8.Name338.Name;
                            internal Name4 Name337(Name12 value390)
                            {
                                Name4 value391 = (Name4)MemberwiseClone();
                                value391.Name8 = value390;
                                return value391;
                            }
                        }
                    }

                    private interface Name47
                    {
                        Compilation Name304 { get; }
                        CancellationToken Name305 { get; }
                        ISymbol? Name375 { get; }
                        void Name44(Diagnostic value45);
                    }
                    private sealed unsafe partial class Name307 : Name47
                    {
                        private readonly OperationBlockAnalysisContext value392;
                        internal Name307(OperationBlockAnalysisContext value393)
                        {
                            value392 = value393;
                        }

                        public Compilation Name304 => value392.Compilation;
                        public CancellationToken Name305 => value392.CancellationToken;
                        public ISymbol? Name375 => value392.OwningSymbol;
                        public void Name44(Diagnostic value394) => value392.ReportDiagnostic(value394);
                    }
                    [Flags]
                    internal enum Name348
                    {
                        Name349 = 0,
                        Name350 = 1 << 0,
                        Name351 = 1 << 1,
                        Name352 = 1 << 2,
                        Name353 = 1 << 3,
                        Name354 = 1 << 4,
                        Name355 = 1 << 5,
                        Name356 = 1 << 6,
                        Name357 = 1 << 7,
                        Name358 = 1 << 8,
                        Name359 = 1 << 9,
                        Name360 = Name350 | Name351 | Name352,
                        Name361 = Name353 | Name354 | Name355,
                    }
                    internal sealed unsafe partial class Name300
                    {
                        private const string Name376 = "…30";
                        private readonly Dictionary<INamedTypeSymbol, Name348> Name377 = new(SymbolEqualityComparer.Default);
                        internal Name300(Compilation value395)
                        {
                            Name378 = value395.GetTypeByMetadataName(Name376 + "…31");
                            IAssemblySymbol? value396 = Name378?.ContainingAssembly;
                            if (value396 is null)
                            {
                                return;
                            }

                            INamedTypeSymbol? Name379(string value397, Name348 value398 = Name348.Name349)
                            {
                                INamedTypeSymbol? value399 = value396.GetTypeByMetadataName(Name376 + value397);
                                if (value399 is not null && value398 != Name348.Name349)
                                {
                                    Name377[value399] = value398;
                                }

                                return value399;
                            }

                            Name377[Name378!] = Name348.Name350;
                            Name379("…32", Name348.Name351);
                            Name379("…33", Name348.Name352);
                            Name379("…34", Name348.Name353);
                            Name379("…35", Name348.Name350);
                            Name379("…36", Name348.Name353);
                            Name379("…37", Name348.Name350);
                            Name379("…38", Name348.Name353);
                            Name379("…39", Name348.Name350);
                            Name379("…40", Name348.Name350);
                            Name379("…41", Name348.Name350);
                            Name379("…42", Name348.Name354);
                            Name379("…43", Name348.Name355);
                            Name379("…44", Name348.Name356);
                            Name379("…45", Name348.Name356);
                            Name379("…46", Name348.Name356);
                            Name379("…47", Name348.Name357);
                        }

                        internal INamedTypeSymbol? Name378 { get; }
                        internal bool Name312 => Name378 is not null;
                        internal bool Name365(ITypeSymbol? value400, Name348 value401)
                        {
                            if (value400 is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } value402)
                            {
                                value400 = value402.TypeArguments[0];
                            }

                            return value400 is INamedTypeSymbol value403
                                && Name377.TryGetValue(value403.OriginalDefinition, out Name348 value404)
                                && (value404 & value401) != Name348.Name349;
                        }
                    }
                }
            }

            """";

        private const string Source1078 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1078
            {
                public unsafe partial class Name5 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value3) { }
                    private unsafe partial class Name6 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name4(BasicBlock value1)
                    {
                        if (!Name1.Contains(value1.Ordinal))   // <- MUST-FIRE here
                        {
                            return;
                        }

                        foreach (IOperation value2 in value1.Operations)
                        {
                            Visit(value2);
                        }

                        if (value1.BranchValue is not null)
                        {
                            Visit(value1.BranchValue);
                            Name2(
                                value1,
                                value1.BranchValue);
                            Name3(
                                value1,
                                value1.BranchValue);
                        }
                    }
            // END_CITED

                        // The four role tests are _symbols.HasRole(type, role) (:7241-7244), a table built from the compilation: a value from outside the analysed code.
                        private readonly global::System.Collections.Generic.HashSet<int> Name1 = [];
                        private static extern bool Name7(global::Microsoft.CodeAnalysis.ITypeSymbol? value10, int value11);
                        private void Name8(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value12)
                        {
                            Name1.Clear();
                            foreach (BasicBlock value13 in value12.Blocks)
                            {
                                bool value14 = value13.Operations.Any(Name9)
                                    || value13.BranchValue is not null
                                        && Name9(value13.BranchValue);
                                if (value14)
                                {
                                    Name1.Add(value13.Ordinal);
                                }
                            }
                        }
                        private bool Name9(global::Microsoft.CodeAnalysis.IOperation value15)
                        {
                            return value15.DescendantsAndSelf().Any(value16 =>
                                Name7(value16.Type, 0)
                                || Name7(value16.Type, 1)
                                || Name7(value16.Type, 2)
                                || Name7(value16.Type, 3)
                                || value16 is IAwaitOperation
                                || value16 is IReturnOperation
                                || value16 is IThrowOperation);
                        }
                        private void Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value4, global::Microsoft.CodeAnalysis.IOperation value5) { }
                        private void Name3(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value6, global::Microsoft.CodeAnalysis.IOperation value7) { }
                    }
                }
            }

            """";

        private const string Source1079 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1079
            {
                public unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name10 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name8(
                        BasicBlock value1,
                        IOperation value2)
                    {
                        if (value1.FallThroughSuccessor?.Semantics   // <- MUST-NOT-FIRE here
                                != ControlFlowBranchSemantics.Return
                            || !Name1(value2.Type)
                            || Name2(value2) is IObjectCreationOperation
                            || Name3(value2))
                        {
                            return;
                        }

                        if (Name4(value2) is Name5 value3)
                        {
                            Name6(
                                value3,
                                new Name7(null, value2.Syntax));
                        }
                    }
            // END_CITED
                        private void VisitBlock(BasicBlock block)
                        {
                            foreach (IOperation op in block.Operations)
                            {
                                Visit(op);
                                Name8(block, op);
                            }
                        }
                        private void Name6(Name9.Name10.Name5 value5, Name9.Name10.Name7 value6) { }
                        private Name9.Name10.Name5? Name4(global::Microsoft.CodeAnalysis.IOperation? value7) { return default!; }
                        private bool Name3(global::Microsoft.CodeAnalysis.IOperation value8) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name2(global::Microsoft.CodeAnalysis.IOperation? value9) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value10) { return default!; }
                        private unsafe partial class Name5
                        {
                        }
                        private unsafe readonly partial struct Name7
                        {
                            internal Name7(global::Microsoft.CodeAnalysis.ISymbol? value11, global::Microsoft.CodeAnalysis.SyntaxNode value12) { }
                        }
                    }
                }
            }

            """";

        private const string Source1080 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1080
            {
                public unsafe partial class Name8 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value4) { }
                    private unsafe partial class Name9 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name7(
                        BasicBlock value1,
                        IOperation value2)
                    {
                        if (value1.FallThroughSuccessor?.Semantics   // <- MUST-NOT-FIRE here
                                != ControlFlowBranchSemantics.Return
                            || !Name1(value2.Type)
                            || Name2(value2))
                        {
                            return;
                        }

                        if (Name3(value2) is Name4 value3)
                        {
                            Name5(
                                value3,
                                value2.Syntax,
                                "…1");
                        }
                        else
                        {
                            Name6(
                                value2.Syntax,
                                "…2");
                        }
                    }
            // END_CITED
                        private void VisitBlock(BasicBlock block)
                        {
                            foreach (IOperation op in block.Operations)
                            {
                                Visit(op);
                                Name7(block, op);
                            }
                        }
                        private Name8.Name9.Name4? Name3(global::Microsoft.CodeAnalysis.IOperation? value5) { return default!; }
                        private void Name5(Name8.Name9.Name4 value6, global::Microsoft.CodeAnalysis.SyntaxNode value7, string value8) { }
                        private void Name6(global::Microsoft.CodeAnalysis.SyntaxNode value9, string value10) { }
                        private bool Name2(global::Microsoft.CodeAnalysis.IOperation? value11) { return default!; }
                        private bool Name1(global::Microsoft.CodeAnalysis.ITypeSymbol? value12) { return default!; }
                        private unsafe partial class Name4
                        {
                        }
                    }
                }
            }

            """";

        private const string Source1081 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1081
            {
                public unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name19(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)) return;   // <- MUST-NOT-FIRE here
                        IOperation? value5;
                        bool value6;
                        if (value3 is IIsNullOperation value7) { value5 = value7.Operand; value6 = true; }
                        else if (value3 is IPropertyReferenceOperation value8 && Name3(value8.Property, "…1"))
                        { value5 = value8.Instance; value6 = false; }
                        else return;
                        if (value5 is null) return;
                        ISymbol? value9 = Name4(Name5(value5)) ?? Name6(value5);
                        if (value9 is null || Name7(value9) is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
                            || !value2.Name8.TryGetValue(value9, out Name9? value10)) return;
                        bool value11 = value4 == value6;
                        if (value11)
                        {
                            value10.Name10 = Name11.Name12;
                            value10.Name13 = false;
                            value10.Name14 = false;
                            value10.Name15 = false;
                            value10.Name16 = false;
                        }
                        else if (value10.Name10 == Name11.Name17 && !value10.Name15)
                        {
                            
                            
                            value10.Name10 = Name11.Name18;
                        }
                    }
            // END_CITED
                        private void ProcessBranch(ControlFlowBranch branch, Name1 state)
                        {
                            _ = Name2(branch, out _, out _);
                            Name19(branch, state);
                        }
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value13, scoped out global::Microsoft.CodeAnalysis.IOperation? value14, scoped out bool value15) { value14 = default!; value15 = default!; return default!; }
                        private global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name5(global::Microsoft.CodeAnalysis.IOperation? value17) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.ISymbol value19, string value20) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name7(global::Microsoft.CodeAnalysis.ISymbol value21) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name20.Name21.Name9> Name8 { get; }
                        }
                        private enum Name11
                        {
                            Name12 = 0,
                            Name18 = 1,
                            Name22 = 2,
                            Name23 = 3,
                            Name17 = 4,
                        }
                        private unsafe partial class Name9
                        {
                            internal Name20.Name21.Name11 Name10 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name16 { get; set; }
                            internal bool Name13 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1082 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1082
            {
                public unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name19(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)) return;
                        IOperation? value5;
                        bool value6;
                        if (value3 is IIsNullOperation value7) { value5 = value7.Operand; value6 = true; }
                        else if (value3 is IPropertyReferenceOperation value8 && Name3(value8.Property, "…1"))   // <- MUST-NOT-FIRE here
                        { value5 = value8.Instance; value6 = false; }
                        else return;
                        if (value5 is null) return;
                        ISymbol? value9 = Name4(Name5(value5)) ?? Name6(value5);
                        if (value9 is null || Name7(value9) is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
                            || !value2.Name8.TryGetValue(value9, out Name9? value10)) return;
                        bool value11 = value4 == value6;
                        if (value11)
                        {
                            value10.Name10 = Name11.Name12;
                            value10.Name13 = false;
                            value10.Name14 = false;
                            value10.Name15 = false;
                            value10.Name16 = false;
                        }
                        else if (value10.Name10 == Name11.Name17 && !value10.Name15)
                        {
                            
                            
                            value10.Name10 = Name11.Name18;
                        }
                    }
            // END_CITED
                        private void ProcessBranch(ControlFlowBranch branch, Name1 state)
                        {
                            _ = Name2(branch, out _, out _);
                            Name19(branch, state);
                        }
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value13, scoped out global::Microsoft.CodeAnalysis.IOperation? value14, scoped out bool value15) { value14 = default!; value15 = default!; return default!; }
                        private global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name5(global::Microsoft.CodeAnalysis.IOperation? value17) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.ISymbol value19, string value20) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name7(global::Microsoft.CodeAnalysis.ISymbol value21) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name20.Name21.Name9> Name8 { get; }
                        }
                        private enum Name11
                        {
                            Name12 = 0,
                            Name18 = 1,
                            Name22 = 2,
                            Name23 = 3,
                            Name17 = 4,
                        }
                        private unsafe partial class Name9
                        {
                            internal Name20.Name21.Name11 Name10 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name16 { get; set; }
                            internal bool Name13 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1083 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1083
            {
                public unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name19(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)) return;
                        IOperation? value5;
                        bool value6;
                        if (value3 is IIsNullOperation value7) { value5 = value7.Operand; value6 = true; }
                        else if (value3 is IPropertyReferenceOperation value8 && Name3(value8.Property, "…1"))
                        { value5 = value8.Instance; value6 = false; }
                        else return;
                        if (value5 is null) return;   // <- MUST-NOT-FIRE here
                        ISymbol? value9 = Name4(Name5(value5)) ?? Name6(value5);
                        if (value9 is null || Name7(value9) is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
                            || !value2.Name8.TryGetValue(value9, out Name9? value10)) return;
                        bool value11 = value4 == value6;
                        if (value11)
                        {
                            value10.Name10 = Name11.Name12;
                            value10.Name13 = false;
                            value10.Name14 = false;
                            value10.Name15 = false;
                            value10.Name16 = false;
                        }
                        else if (value10.Name10 == Name11.Name17 && !value10.Name15)
                        {
                            
                            
                            value10.Name10 = Name11.Name18;
                        }
                    }
            // END_CITED
                        private void ProcessBranch(ControlFlowBranch branch, Name1 state)
                        {
                            _ = Name2(branch, out _, out _);
                            Name19(branch, state);
                        }
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value13, scoped out global::Microsoft.CodeAnalysis.IOperation? value14, scoped out bool value15) { value14 = default!; value15 = default!; return default!; }
                        private global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name5(global::Microsoft.CodeAnalysis.IOperation? value17) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.ISymbol value19, string value20) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name7(global::Microsoft.CodeAnalysis.ISymbol value21) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name20.Name21.Name9> Name8 { get; }
                        }
                        private enum Name11
                        {
                            Name12 = 0,
                            Name18 = 1,
                            Name22 = 2,
                            Name23 = 3,
                            Name17 = 4,
                        }
                        private unsafe partial class Name9
                        {
                            internal Name20.Name21.Name11 Name10 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name16 { get; set; }
                            internal bool Name13 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1084 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1084
            {
                public unsafe partial class Name20 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value12) { }
                    private unsafe partial class Name21 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private void Name19(ControlFlowBranch value1, Name1 value2)
                    {
                        if (!Name2(value1, out IOperation? value3, out bool value4)) return;
                        IOperation? value5;
                        bool value6;
                        if (value3 is IIsNullOperation value7) { value5 = value7.Operand; value6 = true; }
                        else if (value3 is IPropertyReferenceOperation value8 && Name3(value8.Property, "…1"))
                        { value5 = value8.Instance; value6 = false; }
                        else return;
                        if (value5 is null) return;
                        ISymbol? value9 = Name4(Name5(value5)) ?? Name6(value5);
                        if (value9 is null || Name7(value9) is not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }   // <- MUST-NOT-FIRE here
                            || !value2.Name8.TryGetValue(value9, out Name9? value10)) return;
                        bool value11 = value4 == value6;
                        if (value11)
                        {
                            value10.Name10 = Name11.Name12;
                            value10.Name13 = false;
                            value10.Name14 = false;
                            value10.Name15 = false;
                            value10.Name16 = false;
                        }
                        else if (value10.Name10 == Name11.Name17 && !value10.Name15)
                        {
                            
                            
                            value10.Name10 = Name11.Name18;
                        }
                    }
            // END_CITED
                        private void ProcessBranch(ControlFlowBranch branch, Name1 state)
                        {
                            _ = Name2(branch, out _, out _);
                            Name19(branch, state);
                        }
                        private static bool Name2(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value13, scoped out global::Microsoft.CodeAnalysis.IOperation? value14, scoped out bool value15) { value14 = default!; value15 = default!; return default!; }
                        private global::Microsoft.CodeAnalysis.ISymbol? Name6(global::Microsoft.CodeAnalysis.IOperation value16) { return default!; }
                        private static global::Microsoft.CodeAnalysis.IOperation? Name5(global::Microsoft.CodeAnalysis.IOperation? value17) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ISymbol? Name4(global::Microsoft.CodeAnalysis.IOperation? value18) { return default!; }
                        private static bool Name3(global::Microsoft.CodeAnalysis.ISymbol value19, string value20) { return default!; }
                        private static global::Microsoft.CodeAnalysis.ITypeSymbol? Name7(global::Microsoft.CodeAnalysis.ISymbol value21) { return default!; }
                        private unsafe partial class Name1
                        {
                            internal global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.ISymbol, Name20.Name21.Name9> Name8 { get; }
                        }
                        private enum Name11
                        {
                            Name12 = 0,
                            Name18 = 1,
                            Name22 = 2,
                            Name23 = 3,
                            Name17 = 4,
                        }
                        private unsafe partial class Name9
                        {
                            internal Name20.Name21.Name11 Name10 { get; set; }
                            internal bool Name14 { get; set; }
                            internal bool Name15 { get; set; }
                            internal bool Name16 { get; set; }
                            internal bool Name13 { get; set; }
                        }
                    }
                }
            }

            """";

        private const string Source1085 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1085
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
                        if (!Name2(value1, out IOperation? value3, out bool value4)   // <- MUST-NOT-FIRE here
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
                        private void ProcessBranch(ControlFlowBranch branch, Name1 state)
                        {
                            _ = Name2(branch, out _, out _);
                            Name31(branch, state);
                        }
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

        private const string Source1086 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1086
            {
                public unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value58) { }
                    private unsafe partial class Name29 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name26(
                        ControlFlowGraph value1,
                        ControlFlowRegion value2,
                        Name1 value3,
                        bool value4)
                    {
                        if (value2.Kind == ControlFlowRegionKind.TryAndFinally)
                        {
                            value2 = value2.NestedRegions
                                .FirstOrDefault(value5 => value5.Kind == ControlFlowRegionKind.Finally)
                                ?? value2;
                        }

                        if (Name2.TryGetValue(
                            value2,
                            out List<Name3>? value6))
                        {
                            Name3? value8 = value6.FirstOrDefault(
                                value7 => Name4(value7.Name5, value3));
                            if (value8 is not null
                                && (!value4 || value8.Name6))
                            {
                                return Name7(value8.Name8);
                            }
                        }
                        else
                        {
                            value6 = [];
                            Name2.Add(value2, value6);
                        }

                        BasicBlock[] value10 = value1.Blocks
                            .Where(value9 => Name9(value2, value9.Ordinal))
                            .ToArray();
                        if (value10.Length == 0)
                        {
                            return value3;
                        }

                        HashSet<int> value12 = [.. value10.Select(value11 => value11.Ordinal)];
                        (ControlFlowBranch[] Name10, ControlFlowBranch[] Name11) Name13(BasicBlock value13)
                        {
                            ControlFlowBranch[] value14 = Name12(value1, value13);
                            return (
                                value14.Where(value15 => value15.Destination is not null && value12.Contains(value15.Destination.Ordinal)).ToArray(),
                                value14.Where(value16 => value16.Destination is null || !value12.Contains(value16.Destination.Ordinal)).ToArray());
                        }

                        BasicBlock[] value20 = value10
                            .Where(value17 => Name14(value1, value17, value18: true).Any(value19 =>
                                value19.Source is null || !value12.Contains(value19.Source.Ordinal)))
                            .ToArray();
                        if (value20.Length == 0)
                        {
                            value20 = [value10[0]];
                        }

                        Dictionary<BasicBlock, Name1> value21 = new();
                        Dictionary<BasicBlock, Name1> value22 = new();
                        Queue<BasicBlock> value23 = new();
                        foreach (BasicBlock value24 in value20)
                        {
                            value21[value24] = Name7(value3);
                            value23.Enqueue(value24);
                        }

                        bool value25 = Name15;
                        try
                        {
                            Name15 = true;
                            while (value23.Count != 0)
                            {
                                Name16.Name17.ThrowIfCancellationRequested();
                                BasicBlock value26 = value23.Dequeue();
                                if (!value21.TryGetValue(value26, out Name1? value27))   // <- MUST-FIRE here
                                {
                                    continue;
                                }

                                Name1 value28;
                                if (Name18.Contains(value26.Ordinal))
                                {
                                    Name19(value27);
                                    Name20(value26);
                                    value28 = Name21();
                                }
                                else
                                {
                                    value28 = value27;
                                }
                                bool value30 = !value22.TryGetValue(value26, out Name1? value29)
                                    || !Name4(value29, value28);
                                value22[value26] = value28;
                                if (!value30)
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch value31 in Name13(value26).Name10)
                                {
                                    BasicBlock value32 = value31.Destination!;
                                    Name1 value34 = Name22(
                                        value1,
                                        value31,
                                        value28,
                                        value33: false);
                                    if (value21.TryGetValue(value32, out Name1? value35))
                                    {
                                        value34 = Name23(value35, value34);
                                    }

                                    if (!value21.TryGetValue(value32, out value35)
                                        || !Name4(value35, value34))
                                    {
                                        value21[value32] = Name7(value34);
                                        value23.Enqueue(value32);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Name15 = value25;
                        }

                        if (value4)
                        {
                            bool value36 = Name15;
                            try
                            {
                                Name15 = false;
                                foreach (BasicBlock value37 in value10)
                                {
                                    if (!value21.TryGetValue(value37, out Name1? value38))
                                    {
                                        continue;
                                    }

                                    Name19(value38);
                                    Name20(value37);
                                    Name19(value38);
                                    if (!value22.TryGetValue(value37, out Name1? value39))
                                    {
                                        continue;
                                    }

                                    foreach (ControlFlowBranch value40 in Name13(value37).Name11)
                                    {
                                        _ = Name24(value1, value40, value39, value41: true, out _);
                                    }
                                }
                            }
                            finally
                            {
                                Name15 = value36;
                            }
                        }

                        List<Name1> value42 = [];
                        foreach (BasicBlock value43 in value10)
                        {
                            if (!value22.TryGetValue(value43, out Name1? value44))
                            {
                                continue;
                            }

                            (ControlFlowBranch[] value45, ControlFlowBranch[] value46) = Name13(value43);
                            foreach (ControlFlowBranch value47 in value46)
                            {
                                value42.Add(Name24(value1, value47, value44, value41: false, out _));
                            }

                            if (value46.Length == 0 && value45.Length == 0)
                            {
                                value42.Add(value44);
                            }
                        }

                        Name1 value48 = value42.Count == 0
                            ? value3
                            : Name25(value42);
                        Name3? value50 = value6.FirstOrDefault(
                            value49 => Name4(value49.Name5, value3));
                        if (value50 is null)
                        {
                            value6.Add(new Name3(
                                Name7(value3),
                                Name7(value48),
                                value4));
                        }
                        else
                        {
                            value50.Name8 = Name7(value48);
                            value50.Name6 |= value4;
                        }

                        return value48;
                    }
            // END_CITED
                        private readonly Name28.Name30 Name16 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name28.Name29.Name3>> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name18 = default!;
                        private bool Name15;
                        private void Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value59) { }
                        private Name28.Name29.Name1 Name22(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value60, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value61, Name28.Name29.Name1 value62, bool value33) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion[] Name27(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value63, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value64) { return default!; }
                                private Name1 Name24(
                        ControlFlowGraph value51,
                        ControlFlowBranch value52,
                        Name1 value53,
                        bool value41,
                        out bool value54)
                    {
                        ControlFlowRegion[] value55 = Name27(value51, value52);
                        value54 = value55.Length != 0;
                        Name1 value56 = value53;
                        foreach (ControlFlowRegion value57 in value55)
                        {
                            value56 = Name26(value51, value57, value56, value41);
                        }

                        return value56;
                    }
                        private static bool Name9(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value65, int value66) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value67, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value68) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value69, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value70, bool value18 = false) { return default!; }
                        private Name28.Name29.Name1 Name21() { return default!; }
                        private void Name19(Name28.Name29.Name1 value71) { }
                        private static Name28.Name29.Name1 Name23(Name28.Name29.Name1 value72, Name28.Name29.Name1 value73) { return default!; }
                        private static Name28.Name29.Name1 Name25(global::System.Collections.Generic.IReadOnlyList<Name28.Name29.Name1> value74) { return default!; }
                        private static Name28.Name29.Name1 Name7(Name28.Name29.Name1 value75) { return default!; }
                        private static bool Name4(Name28.Name29.Name1 value76, Name28.Name29.Name1 value77) { return default!; }
                        private unsafe partial class Name1
                        {
                        }
                        private unsafe partial class Name3
                        {
                            public Name3(Name28.Name29.Name1 value78, Name28.Name29.Name1 value79, bool value80) { }
                            internal Name28.Name29.Name1 Name5 { get; }
                            internal Name28.Name29.Name1 Name8 { get; set; }
                            internal bool Name6 { get; set; }
                        }
                    }
                    private unsafe partial interface Name30
                    {
                        global::System.Threading.CancellationToken Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1087 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1087
            {
                public unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value58) { }
                    private unsafe partial class Name29 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name26(
                        ControlFlowGraph value1,
                        ControlFlowRegion value2,
                        Name1 value3,
                        bool value4)
                    {
                        if (value2.Kind == ControlFlowRegionKind.TryAndFinally)
                        {
                            value2 = value2.NestedRegions
                                .FirstOrDefault(value5 => value5.Kind == ControlFlowRegionKind.Finally)
                                ?? value2;
                        }

                        if (Name2.TryGetValue(
                            value2,
                            out List<Name3>? value6))
                        {
                            Name3? value8 = value6.FirstOrDefault(
                                value7 => Name4(value7.Name5, value3));
                            if (value8 is not null
                                && (!value4 || value8.Name6))
                            {
                                return Name7(value8.Name8);
                            }
                        }
                        else
                        {
                            value6 = [];
                            Name2.Add(value2, value6);
                        }

                        BasicBlock[] value10 = value1.Blocks
                            .Where(value9 => Name9(value2, value9.Ordinal))
                            .ToArray();
                        if (value10.Length == 0)
                        {
                            return value3;
                        }

                        HashSet<int> value12 = [.. value10.Select(value11 => value11.Ordinal)];
                        (ControlFlowBranch[] Name10, ControlFlowBranch[] Name11) Name13(BasicBlock value13)
                        {
                            ControlFlowBranch[] value14 = Name12(value1, value13);
                            return (
                                value14.Where(value15 => value15.Destination is not null && value12.Contains(value15.Destination.Ordinal)).ToArray(),
                                value14.Where(value16 => value16.Destination is null || !value12.Contains(value16.Destination.Ordinal)).ToArray());
                        }

                        BasicBlock[] value20 = value10
                            .Where(value17 => Name14(value1, value17, value18: true).Any(value19 =>
                                value19.Source is null || !value12.Contains(value19.Source.Ordinal)))
                            .ToArray();
                        if (value20.Length == 0)
                        {
                            value20 = [value10[0]];
                        }

                        Dictionary<BasicBlock, Name1> value21 = new();
                        Dictionary<BasicBlock, Name1> value22 = new();
                        Queue<BasicBlock> value23 = new();
                        foreach (BasicBlock value24 in value20)
                        {
                            value21[value24] = Name7(value3);
                            value23.Enqueue(value24);
                        }

                        bool value25 = Name15;
                        try
                        {
                            Name15 = true;
                            while (value23.Count != 0)
                            {
                                Name16.Name17.ThrowIfCancellationRequested();
                                BasicBlock value26 = value23.Dequeue();
                                if (!value21.TryGetValue(value26, out Name1? value27))
                                {
                                    continue;
                                }

                                Name1 value28;
                                if (Name18.Contains(value26.Ordinal))
                                {
                                    Name19(value27);
                                    Name20(value26);
                                    value28 = Name21();
                                }
                                else
                                {
                                    value28 = value27;
                                }
                                bool value30 = !value22.TryGetValue(value26, out Name1? value29)
                                    || !Name4(value29, value28);
                                value22[value26] = value28;
                                if (!value30)   // <- MUST-NOT-FIRE here
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch value31 in Name13(value26).Name10)
                                {
                                    BasicBlock value32 = value31.Destination!;
                                    Name1 value34 = Name22(
                                        value1,
                                        value31,
                                        value28,
                                        value33: false);
                                    if (value21.TryGetValue(value32, out Name1? value35))
                                    {
                                        value34 = Name23(value35, value34);
                                    }

                                    if (!value21.TryGetValue(value32, out value35)
                                        || !Name4(value35, value34))
                                    {
                                        value21[value32] = Name7(value34);
                                        value23.Enqueue(value32);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Name15 = value25;
                        }

                        if (value4)
                        {
                            bool value36 = Name15;
                            try
                            {
                                Name15 = false;
                                foreach (BasicBlock value37 in value10)
                                {
                                    if (!value21.TryGetValue(value37, out Name1? value38))
                                    {
                                        continue;
                                    }

                                    Name19(value38);
                                    Name20(value37);
                                    Name19(value38);
                                    if (!value22.TryGetValue(value37, out Name1? value39))
                                    {
                                        continue;
                                    }

                                    foreach (ControlFlowBranch value40 in Name13(value37).Name11)
                                    {
                                        _ = Name24(value1, value40, value39, value41: true, out _);
                                    }
                                }
                            }
                            finally
                            {
                                Name15 = value36;
                            }
                        }

                        List<Name1> value42 = [];
                        foreach (BasicBlock value43 in value10)
                        {
                            if (!value22.TryGetValue(value43, out Name1? value44))
                            {
                                continue;
                            }

                            (ControlFlowBranch[] value45, ControlFlowBranch[] value46) = Name13(value43);
                            foreach (ControlFlowBranch value47 in value46)
                            {
                                value42.Add(Name24(value1, value47, value44, value41: false, out _));
                            }

                            if (value46.Length == 0 && value45.Length == 0)
                            {
                                value42.Add(value44);
                            }
                        }

                        Name1 value48 = value42.Count == 0
                            ? value3
                            : Name25(value42);
                        Name3? value50 = value6.FirstOrDefault(
                            value49 => Name4(value49.Name5, value3));
                        if (value50 is null)
                        {
                            value6.Add(new Name3(
                                Name7(value3),
                                Name7(value48),
                                value4));
                        }
                        else
                        {
                            value50.Name8 = Name7(value48);
                            value50.Name6 |= value4;
                        }

                        return value48;
                    }
            // END_CITED
                        private readonly Name28.Name30 Name16 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name28.Name29.Name3>> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name18 = default!;
                        private bool Name15;
                        private void Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value59) { }
                        private Name28.Name29.Name1 Name22(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value60, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value61, Name28.Name29.Name1 value62, bool value33) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion[] Name27(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value63, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value64) { return default!; }
                                private Name1 Name24(
                        ControlFlowGraph value51,
                        ControlFlowBranch value52,
                        Name1 value53,
                        bool value41,
                        out bool value54)
                    {
                        ControlFlowRegion[] value55 = Name27(value51, value52);
                        value54 = value55.Length != 0;
                        Name1 value56 = value53;
                        foreach (ControlFlowRegion value57 in value55)
                        {
                            value56 = Name26(value51, value57, value56, value41);
                        }

                        return value56;
                    }
                        private static bool Name9(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value65, int value66) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value67, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value68) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value69, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value70, bool value18 = false) { return default!; }
                        private Name28.Name29.Name1 Name21() { return default!; }
                        private void Name19(Name28.Name29.Name1 value71) { }
                        private static Name28.Name29.Name1 Name23(Name28.Name29.Name1 value72, Name28.Name29.Name1 value73) { return default!; }
                        private static Name28.Name29.Name1 Name25(global::System.Collections.Generic.IReadOnlyList<Name28.Name29.Name1> value74) { return default!; }
                        private static Name28.Name29.Name1 Name7(Name28.Name29.Name1 value75) { return default!; }
                        private static bool Name4(Name28.Name29.Name1 value76, Name28.Name29.Name1 value77) { return default!; }
                        private unsafe partial class Name1
                        {
                        }
                        private unsafe partial class Name3
                        {
                            public Name3(Name28.Name29.Name1 value78, Name28.Name29.Name1 value79, bool value80) { }
                            internal Name28.Name29.Name1 Name5 { get; }
                            internal Name28.Name29.Name1 Name8 { get; set; }
                            internal bool Name6 { get; set; }
                        }
                    }
                    private unsafe partial interface Name30
                    {
                        global::System.Threading.CancellationToken Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1088 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1088
            {
                public unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value58) { }
                    private unsafe partial class Name29 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name26(
                        ControlFlowGraph value1,
                        ControlFlowRegion value2,
                        Name1 value3,
                        bool value4)
                    {
                        if (value2.Kind == ControlFlowRegionKind.TryAndFinally)
                        {
                            value2 = value2.NestedRegions
                                .FirstOrDefault(value5 => value5.Kind == ControlFlowRegionKind.Finally)
                                ?? value2;
                        }

                        if (Name2.TryGetValue(
                            value2,
                            out List<Name3>? value6))
                        {
                            Name3? value8 = value6.FirstOrDefault(
                                value7 => Name4(value7.Name5, value3));
                            if (value8 is not null
                                && (!value4 || value8.Name6))
                            {
                                return Name7(value8.Name8);
                            }
                        }
                        else
                        {
                            value6 = [];
                            Name2.Add(value2, value6);
                        }

                        BasicBlock[] value10 = value1.Blocks
                            .Where(value9 => Name9(value2, value9.Ordinal))
                            .ToArray();
                        if (value10.Length == 0)
                        {
                            return value3;
                        }

                        HashSet<int> value12 = [.. value10.Select(value11 => value11.Ordinal)];
                        (ControlFlowBranch[] Name10, ControlFlowBranch[] Name11) Name13(BasicBlock value13)
                        {
                            ControlFlowBranch[] value14 = Name12(value1, value13);
                            return (
                                value14.Where(value15 => value15.Destination is not null && value12.Contains(value15.Destination.Ordinal)).ToArray(),
                                value14.Where(value16 => value16.Destination is null || !value12.Contains(value16.Destination.Ordinal)).ToArray());
                        }

                        BasicBlock[] value20 = value10
                            .Where(value17 => Name14(value1, value17, value18: true).Any(value19 =>
                                value19.Source is null || !value12.Contains(value19.Source.Ordinal)))
                            .ToArray();
                        if (value20.Length == 0)
                        {
                            value20 = [value10[0]];
                        }

                        Dictionary<BasicBlock, Name1> value21 = new();
                        Dictionary<BasicBlock, Name1> value22 = new();
                        Queue<BasicBlock> value23 = new();
                        foreach (BasicBlock value24 in value20)
                        {
                            value21[value24] = Name7(value3);
                            value23.Enqueue(value24);
                        }

                        bool value25 = Name15;
                        try
                        {
                            Name15 = true;
                            while (value23.Count != 0)
                            {
                                Name16.Name17.ThrowIfCancellationRequested();
                                BasicBlock value26 = value23.Dequeue();
                                if (!value21.TryGetValue(value26, out Name1? value27))
                                {
                                    continue;
                                }

                                Name1 value28;
                                if (Name18.Contains(value26.Ordinal))
                                {
                                    Name19(value27);
                                    Name20(value26);
                                    value28 = Name21();
                                }
                                else
                                {
                                    value28 = value27;
                                }
                                bool value30 = !value22.TryGetValue(value26, out Name1? value29)
                                    || !Name4(value29, value28);
                                value22[value26] = value28;
                                if (!value30)
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch value31 in Name13(value26).Name10)
                                {
                                    BasicBlock value32 = value31.Destination!;
                                    Name1 value34 = Name22(
                                        value1,
                                        value31,
                                        value28,
                                        value33: false);
                                    if (value21.TryGetValue(value32, out Name1? value35))
                                    {
                                        value34 = Name23(value35, value34);
                                    }

                                    if (!value21.TryGetValue(value32, out value35)
                                        || !Name4(value35, value34))
                                    {
                                        value21[value32] = Name7(value34);
                                        value23.Enqueue(value32);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Name15 = value25;
                        }

                        if (value4)
                        {
                            bool value36 = Name15;
                            try
                            {
                                Name15 = false;
                                foreach (BasicBlock value37 in value10)
                                {
                                    if (!value21.TryGetValue(value37, out Name1? value38))   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    Name19(value38);
                                    Name20(value37);
                                    Name19(value38);
                                    if (!value22.TryGetValue(value37, out Name1? value39))
                                    {
                                        continue;
                                    }

                                    foreach (ControlFlowBranch value40 in Name13(value37).Name11)
                                    {
                                        _ = Name24(value1, value40, value39, value41: true, out _);
                                    }
                                }
                            }
                            finally
                            {
                                Name15 = value36;
                            }
                        }

                        List<Name1> value42 = [];
                        foreach (BasicBlock value43 in value10)
                        {
                            if (!value22.TryGetValue(value43, out Name1? value44))
                            {
                                continue;
                            }

                            (ControlFlowBranch[] value45, ControlFlowBranch[] value46) = Name13(value43);
                            foreach (ControlFlowBranch value47 in value46)
                            {
                                value42.Add(Name24(value1, value47, value44, value41: false, out _));
                            }

                            if (value46.Length == 0 && value45.Length == 0)
                            {
                                value42.Add(value44);
                            }
                        }

                        Name1 value48 = value42.Count == 0
                            ? value3
                            : Name25(value42);
                        Name3? value50 = value6.FirstOrDefault(
                            value49 => Name4(value49.Name5, value3));
                        if (value50 is null)
                        {
                            value6.Add(new Name3(
                                Name7(value3),
                                Name7(value48),
                                value4));
                        }
                        else
                        {
                            value50.Name8 = Name7(value48);
                            value50.Name6 |= value4;
                        }

                        return value48;
                    }
            // END_CITED
                        private readonly Name28.Name30 Name16 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name28.Name29.Name3>> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name18 = default!;
                        private bool Name15;
                        private void Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value59) { }
                        private Name28.Name29.Name1 Name22(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value60, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value61, Name28.Name29.Name1 value62, bool value33) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion[] Name27(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value63, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value64) { return default!; }
                                private Name1 Name24(
                        ControlFlowGraph value51,
                        ControlFlowBranch value52,
                        Name1 value53,
                        bool value41,
                        out bool value54)
                    {
                        ControlFlowRegion[] value55 = Name27(value51, value52);
                        value54 = value55.Length != 0;
                        Name1 value56 = value53;
                        foreach (ControlFlowRegion value57 in value55)
                        {
                            value56 = Name26(value51, value57, value56, value41);
                        }

                        return value56;
                    }
                        private static bool Name9(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value65, int value66) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value67, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value68) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value69, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value70, bool value18 = false) { return default!; }
                        private Name28.Name29.Name1 Name21() { return default!; }
                        private void Name19(Name28.Name29.Name1 value71) { }
                        private static Name28.Name29.Name1 Name23(Name28.Name29.Name1 value72, Name28.Name29.Name1 value73) { return default!; }
                        private static Name28.Name29.Name1 Name25(global::System.Collections.Generic.IReadOnlyList<Name28.Name29.Name1> value74) { return default!; }
                        private static Name28.Name29.Name1 Name7(Name28.Name29.Name1 value75) { return default!; }
                        private static bool Name4(Name28.Name29.Name1 value76, Name28.Name29.Name1 value77) { return default!; }
                        private unsafe partial class Name1
                        {
                        }
                        private unsafe partial class Name3
                        {
                            public Name3(Name28.Name29.Name1 value78, Name28.Name29.Name1 value79, bool value80) { }
                            internal Name28.Name29.Name1 Name5 { get; }
                            internal Name28.Name29.Name1 Name8 { get; set; }
                            internal bool Name6 { get; set; }
                        }
                    }
                    private unsafe partial interface Name30
                    {
                        global::System.Threading.CancellationToken Name17 { get; }
                    }
                }
            }

            """";

        private const string Source1089 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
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
            namespace CanonicalCase_1089
            {
                public unsafe partial class Name28 : global::Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
                {
                    public override global::System.Collections.Immutable.ImmutableArray<global::Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics { get; }
                    public override void Initialize(global::Microsoft.CodeAnalysis.Diagnostics.AnalysisContext value58) { }
                    private unsafe partial class Name29 : global::Microsoft.CodeAnalysis.Operations.OperationWalker
                    {
            // BEGIN_CITED
                    private Name1 Name26(
                        ControlFlowGraph value1,
                        ControlFlowRegion value2,
                        Name1 value3,
                        bool value4)
                    {
                        if (value2.Kind == ControlFlowRegionKind.TryAndFinally)
                        {
                            value2 = value2.NestedRegions
                                .FirstOrDefault(value5 => value5.Kind == ControlFlowRegionKind.Finally)
                                ?? value2;
                        }

                        if (Name2.TryGetValue(
                            value2,
                            out List<Name3>? value6))
                        {
                            Name3? value8 = value6.FirstOrDefault(
                                value7 => Name4(value7.Name5, value3));
                            if (value8 is not null
                                && (!value4 || value8.Name6))
                            {
                                return Name7(value8.Name8);
                            }
                        }
                        else
                        {
                            value6 = [];
                            Name2.Add(value2, value6);
                        }

                        BasicBlock[] value10 = value1.Blocks
                            .Where(value9 => Name9(value2, value9.Ordinal))
                            .ToArray();
                        if (value10.Length == 0)
                        {
                            return value3;
                        }

                        HashSet<int> value12 = [.. value10.Select(value11 => value11.Ordinal)];
                        (ControlFlowBranch[] Name10, ControlFlowBranch[] Name11) Name13(BasicBlock value13)
                        {
                            ControlFlowBranch[] value14 = Name12(value1, value13);
                            return (
                                value14.Where(value15 => value15.Destination is not null && value12.Contains(value15.Destination.Ordinal)).ToArray(),
                                value14.Where(value16 => value16.Destination is null || !value12.Contains(value16.Destination.Ordinal)).ToArray());
                        }

                        BasicBlock[] value20 = value10
                            .Where(value17 => Name14(value1, value17, value18: true).Any(value19 =>
                                value19.Source is null || !value12.Contains(value19.Source.Ordinal)))
                            .ToArray();
                        if (value20.Length == 0)
                        {
                            value20 = [value10[0]];
                        }

                        Dictionary<BasicBlock, Name1> value21 = new();
                        Dictionary<BasicBlock, Name1> value22 = new();
                        Queue<BasicBlock> value23 = new();
                        foreach (BasicBlock value24 in value20)
                        {
                            value21[value24] = Name7(value3);
                            value23.Enqueue(value24);
                        }

                        bool value25 = Name15;
                        try
                        {
                            Name15 = true;
                            while (value23.Count != 0)
                            {
                                Name16.Name17.ThrowIfCancellationRequested();
                                BasicBlock value26 = value23.Dequeue();
                                if (!value21.TryGetValue(value26, out Name1? value27))
                                {
                                    continue;
                                }

                                Name1 value28;
                                if (Name18.Contains(value26.Ordinal))
                                {
                                    Name19(value27);
                                    Name20(value26);
                                    value28 = Name21();
                                }
                                else
                                {
                                    value28 = value27;
                                }
                                bool value30 = !value22.TryGetValue(value26, out Name1? value29)
                                    || !Name4(value29, value28);
                                value22[value26] = value28;
                                if (!value30)
                                {
                                    continue;
                                }

                                foreach (ControlFlowBranch value31 in Name13(value26).Name10)
                                {
                                    BasicBlock value32 = value31.Destination!;
                                    Name1 value34 = Name22(
                                        value1,
                                        value31,
                                        value28,
                                        value33: false);
                                    if (value21.TryGetValue(value32, out Name1? value35))
                                    {
                                        value34 = Name23(value35, value34);
                                    }

                                    if (!value21.TryGetValue(value32, out value35)
                                        || !Name4(value35, value34))
                                    {
                                        value21[value32] = Name7(value34);
                                        value23.Enqueue(value32);
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Name15 = value25;
                        }

                        if (value4)
                        {
                            bool value36 = Name15;
                            try
                            {
                                Name15 = false;
                                foreach (BasicBlock value37 in value10)
                                {
                                    if (!value21.TryGetValue(value37, out Name1? value38))
                                    {
                                        continue;
                                    }

                                    Name19(value38);
                                    Name20(value37);
                                    Name19(value38);
                                    if (!value22.TryGetValue(value37, out Name1? value39))   // <- MUST-FIRE here
                                    {
                                        continue;
                                    }

                                    foreach (ControlFlowBranch value40 in Name13(value37).Name11)
                                    {
                                        _ = Name24(value1, value40, value39, value41: true, out _);
                                    }
                                }
                            }
                            finally
                            {
                                Name15 = value36;
                            }
                        }

                        List<Name1> value42 = [];
                        foreach (BasicBlock value43 in value10)
                        {
                            if (!value22.TryGetValue(value43, out Name1? value44))
                            {
                                continue;
                            }

                            (ControlFlowBranch[] value45, ControlFlowBranch[] value46) = Name13(value43);
                            foreach (ControlFlowBranch value47 in value46)
                            {
                                value42.Add(Name24(value1, value47, value44, value41: false, out _));
                            }

                            if (value46.Length == 0 && value45.Length == 0)
                            {
                                value42.Add(value44);
                            }
                        }

                        Name1 value48 = value42.Count == 0
                            ? value3
                            : Name25(value42);
                        Name3? value50 = value6.FirstOrDefault(
                            value49 => Name4(value49.Name5, value3));
                        if (value50 is null)
                        {
                            value6.Add(new Name3(
                                Name7(value3),
                                Name7(value48),
                                value4));
                        }
                        else
                        {
                            value50.Name8 = Name7(value48);
                            value50.Name6 |= value4;
                        }

                        return value48;
                    }
            // END_CITED
                        private readonly Name28.Name30 Name16 = default!;
                        private readonly global::System.Collections.Generic.Dictionary<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion, global::System.Collections.Generic.List<Name28.Name29.Name3>> Name2 = default!;
                        private readonly global::System.Collections.Generic.HashSet<int> Name18 = default!;
                        private bool Name15;
                        private void Name20(global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value59) { }
                        private Name28.Name29.Name1 Name22(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value60, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value61, Name28.Name29.Name1 value62, bool value33) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion[] Name27(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value63, global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch value64) { return default!; }
                                private Name1 Name24(
                        ControlFlowGraph value51,
                        ControlFlowBranch value52,
                        Name1 value53,
                        bool value41,
                        out bool value54)
                    {
                        ControlFlowRegion[] value55 = Name27(value51, value52);
                        value54 = value55.Length != 0;
                        Name1 value56 = value53;
                        foreach (ControlFlowRegion value57 in value55)
                        {
                            value56 = Name26(value51, value57, value56, value41);
                        }

                        return value56;
                    }
                        private static bool Name9(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowRegion value65, int value66) { return default!; }
                        private static global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch[] Name12(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value67, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value68) { return default!; }
                        private static global::System.Collections.Generic.IEnumerable<global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch> Name14(global::Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph value69, global::Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock value70, bool value18 = false) { return default!; }
                        private Name28.Name29.Name1 Name21() { return default!; }
                        private void Name19(Name28.Name29.Name1 value71) { }
                        private static Name28.Name29.Name1 Name23(Name28.Name29.Name1 value72, Name28.Name29.Name1 value73) { return default!; }
                        private static Name28.Name29.Name1 Name25(global::System.Collections.Generic.IReadOnlyList<Name28.Name29.Name1> value74) { return default!; }
                        private static Name28.Name29.Name1 Name7(Name28.Name29.Name1 value75) { return default!; }
                        private static bool Name4(Name28.Name29.Name1 value76, Name28.Name29.Name1 value77) { return default!; }
                        private unsafe partial class Name1
                        {
                        }
                        private unsafe partial class Name3
                        {
                            public Name3(Name28.Name29.Name1 value78, Name28.Name29.Name1 value79, bool value80) { }
                            internal Name28.Name29.Name1 Name5 { get; }
                            internal Name28.Name29.Name1 Name8 { get; set; }
                            internal bool Name6 { get; set; }
                        }
                    }
                    private unsafe partial interface Name30
                    {
                        global::System.Threading.CancellationToken Name17 { get; }
                    }
                }
            }

            """";

        [Fact(DisplayName = "CC-1040")]
        public Task CC1040Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1040",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1040);

        [Fact(DisplayName = "CC-1041")]
        public Task CC1041Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1041",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1041);

        [Fact(DisplayName = "CC-1042")]
        public Task CC1042Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1042",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1042);

        [Fact(DisplayName = "CC-1043")]
        public Task CC1043Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1043",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1043);

        [Fact(DisplayName = "CC-1044")]
        public Task CC1044Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1044",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1044);

        [Fact(DisplayName = "CC-1045")]
        public Task CC1045Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1045",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1045);

        [Fact(DisplayName = "CC-1046")]
        public Task CC1046Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1046",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1046);

        [Fact(DisplayName = "CC-1047")]
        public Task CC1047Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1047",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1047);

        [Fact(DisplayName = "CC-1048")]
        public Task CC1048Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1048",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1048);

        [Fact(DisplayName = "CC-1049")]
        public Task CC1049Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1049",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1049);

        [Fact(DisplayName = "CC-1050")]
        public Task CC1050Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1050",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1050);

        [Fact(DisplayName = "CC-1051")]
        public Task CC1051Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1051",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1051);

        [Fact(DisplayName = "CC-1052")]
        public Task CC1052Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1052",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1052);

        [Fact(DisplayName = "CC-1053")]
        public Task CC1053Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1053",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1053);

        [Fact(DisplayName = "CC-1054")]
        public Task CC1054Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1054",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1054);

        [Fact(DisplayName = "CC-1055")]
        public Task CC1055Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1055",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1055);

        [Fact(DisplayName = "CC-1056")]
        public Task CC1056Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1056",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1056);

        [Fact(DisplayName = "CC-1057")]
        public Task CC1057Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1057",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1057);

        [Fact(DisplayName = "CC-1058")]
        public Task CC1058Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1058",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1058);

        [Fact(DisplayName = "CC-1059")]
        public Task CC1059Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1059",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1059);

        [Fact(DisplayName = "CC-1060")]
        public Task CC1060Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1060",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1060);

        [Fact(DisplayName = "CC-1061")]
        public Task CC1061Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1061",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1061);

        [Fact(DisplayName = "CC-1062")]
        public Task CC1062Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1062",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1062);

        // Corrected 2026-12-21 per Claude.Overwatch d294f4082 / 9cf43836e: pre-14:29:29Z Info updated to SilentSkip.
        [Fact(DisplayName = "CC-1063")]
        public Task CC1063Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1063",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1063,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch d294f4082 / 9cf43836e: pre-14:29:29Z Info updated to SilentSkip; MethodFlowAnalyzer wrapper carries input-reading body.
        [Fact(DisplayName = "CC-1064")]
        public Task CC1064Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1064",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1064,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1065")]
        public Task CC1065Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1065",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source1065,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch d294f4082 / 9cf43836e: pre-14:29:29Z Info updated to SilentSkip; MethodFlowAnalyzer wrapper carries input-reading body.
        [Fact(DisplayName = "CC-1066")]
        public Task CC1066Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1066",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1066,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch d294f4082 / 9cf43836e: pre-14:29:29Z Info updated to SilentSkip.
        [Fact(DisplayName = "CC-1067")]
        public Task CC1067Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1067",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1067,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1068")]
        public Task CC1068Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1068",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1068,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch 9cf43836e: carries callers NAA:381 and :4544; MUST-NOT-FIRE for Class 3 by exclusion (ii).
        [Fact(DisplayName = "CC-1069")]
        public Task CC1069Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1069",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1069,
                roslynReferences: true);

        // Corrected 2026-12-21 per Claude.Overwatch d294f4082 / 9cf43836e: pre-14:29:29Z Info updated to SilentSkip.
        [Fact(DisplayName = "CC-1070")]
        public Task CC1070Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1070",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1070,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1071")]
        public Task CC1071Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1071",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1071,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1072")]
        public Task CC1072Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1072",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1072,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1073")]
        public Task CC1073Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1073",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1073,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1074")]
        public Task CC1074Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1074",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1074,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1075")]
        public Task CC1075Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1075",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1075,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1076")]
        public Task CC1076Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1076",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1076,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1077")]
        public Task CC1077Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1077",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1077,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1078")]
        public Task CC1078Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1078",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1078,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1079")]
        public Task CC1079Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1079",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1079,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1080")]
        public Task CC1080Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1080",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1080,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1081")]
        public Task CC1081Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1081",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1081,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1082")]
        public Task CC1082Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1082",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1082,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1083")]
        public Task CC1083Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1083",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1083,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1084")]
        public Task CC1084Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1084",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1084,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1085")]
        public Task CC1085Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1085",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1085,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1086")]
        public Task CC1086Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1086",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1086,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1087")]
        public Task CC1087Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1087",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1087,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1088")]
        public Task CC1088Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1088",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1088,
                roslynReferences: true);

        [Fact(DisplayName = "CC-1089")]
        public Task CC1089Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1089",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1089,
                roslynReferences: true);
    }
}
