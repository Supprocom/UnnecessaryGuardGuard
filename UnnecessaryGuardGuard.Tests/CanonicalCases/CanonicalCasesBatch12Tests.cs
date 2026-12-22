using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch12Tests
    {
        private const string Source0490 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0490
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(int value5, int value6) { return default!; }
                }
                public static unsafe partial class Name4
                {
                    private unsafe partial class Name5 : global::System.IO.TextReader
                    {
            // BEGIN_CITED
                    private static bool Name3(
                        char value1,
                        char value2,
                        char value3,
                        ref int value4)
                    {
                        if (value1 == value2)
                        {
                            value4 = Name1.Name2(value4 + 1, 2);
                            return false;
                        }
                        if (value1 == value3 && value4 == 2)   // <- MUST-NOT-FIRE here
                        {
                            value4 = 0;
                            return true;
                        }
                        value4 = 0;
                        return false;
                    }
            // END_CITED
                    }
                }
            }

            """";

        private const string Source0491 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0491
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
                    if (value1 is >= 0f and <= int.MaxValue && value1 == Name1.Name2(value1))   // <- MUST-NOT-FIRE here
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

        private const string Source0492 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0492
            {
                internal unsafe partial record Name1
                {
                    public Name14 Name3 { get; init; }
                    public Name15 Name9 { get; init; }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                
                internal static bool Name11(string value1, out Name1 value2)
                {
                    var value3 = Name2;
                    for (var value4 = 0; value4 < value3.Count; value4++)
                    {
                        var value5 = value3[value4].Name3.Name4;
                        if (value5 is not null &&   // <- MUST-NOT-FIRE here
                            (value5 is Name5 || Name6.Contains(value3[value4].Name3.Name7.Name8)) &&
                            string.Equals(value3[value4].Name9.Name10, value1, StringComparison.Ordinal))
                        {
                            value2 = value3[value4];
                            return true;
                        }
                    }
                    value2 = null!;
                    return false;
                }
            // END_CITED
                    private static global::System.Lazy<Name1[]> Name20 = default!;
                    internal static void Name21(global::System.Func<Name1[]> value147) { Name20 = new(value147); }
                    internal static global::System.Collections.Generic.IReadOnlyList<Name1> Name2 => Name20.Value;
                    private static readonly global::System.Collections.Generic.HashSet<string> Name6 = default!;
                }
                internal abstract unsafe partial class Name13
                {
                    internal abstract void Name17(object? value6, global::System.Collections.Generic.IReadOnlyList<Name16> value7, int value8, int value9, float value10, global::System.Span<float> value11, global::System.Span<bool> value12);
                }
                internal unsafe partial class Name14
                {
                    private readonly Name15 value143;
                    private readonly Name13? value144;
                    internal Name14(Name15 value145, Name13? value146 = null)
                    {
                        value143 = value145;
                        value144 = value146;
                    }
    
                    internal Name15 Name7 => value143;
                    internal Name13? Name4 => value144;
                }
                public unsafe partial class Name15
                {
                    public string Name8 { get; }
                    public string Name10 { get; }
                }
                public unsafe readonly partial struct Name16
                {
                }
                internal unsafe partial class Name5 : Name13
                {
                    internal override void Name17(object? value13, global::System.Collections.Generic.IReadOnlyList<Name16> value14, int value15, int value16, float value17, global::System.Span<float> value18, global::System.Span<bool> value19) { }
                }
            }

            """";

        private const string Source0493 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0493
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                private static int Name1(int value1)
                {
                    switch (value1)
                    {
                        case 0: return 0xa2f983;
                        case 1: return 0x6e4e44;
                        case 2: return 0x1529fc;
                        case 3: return 0x2757d1;
                        case 4: return 0xf534dd;
                        case 5: return 0xc0db62;
                        case 6: return 0x95993c;
                        case 7: return 0x439041;
                        case 8: return 0xfe5163;
                        case 9: return 0xabdebb;
                        case 10: return 0xc561b7;
                        case 11: return 0x246e3a;
                        case 12: return 0x424dd2;
                        case 13: return 0xe00649;
                        case 14: return 0x2eea09;
                        case 15: return 0xd1921c;
                        case 16: return 0xfe1deb;
                        case 17: return 0x1cb129;
                        case 18: return 0xa73ee8;
                        case 19: return 0x8235f5;
                        case 20: return 0x2ebb44;
                        case 21: return 0x84e99c;
                        case 22: return 0x7026b4;
                        case 23: return 0x5f7e41;
                        case 24: return 0x3991d6;
                        case 25: return 0x398353;
                        case 26: return 0x39f49c;
                        case 27: return 0x845f8b;
                        case 28: return 0xbdf928;
                        case 29: return 0x3b1ff8;
                        case 30: return 0x97ffde;
                        case 31: return 0x05980f;
                        case 32: return 0xef2f11;
                        case 33: return 0x8b5a0a;
                        case 34: return 0x6d1f6d;
                        case 35: return 0x367ecf;
                        case 36: return 0x27cb09;
                        case 37: return 0xb74f46;
                        case 38: return 0x3f669e;
                        case 39: return 0x5fea2d;
                        case 40: return 0x7527ba;
                        case 41: return 0xc7ebe5;
                        case 42: return 0xf17b3d;
                        case 43: return 0x0739f7;
                        case 44: return 0x8a5292;
                        case 45: return 0xea6bfb;
                        case 46: return 0x5fb11f;
                        case 47: return 0x8d5d08;
                        case 48: return 0x560330;
                        case 49: return 0x46fc7b;
                        case 50: return 0x6babf0;
                        case 51: return 0xcfbc20;
                        case 52: return 0x9af436;
                        case 53: return 0x1da9e3;
                        case 54: return 0x91615e;
                        case 55: return 0xe61b08;
                        case 56: return 0x659985;
                        case 57: return 0x5f14a0;
                        case 58: return 0x68408d;
                        case 59: return 0xffd880;
                        case 60: return 0x4d7327;
                        case 61: return 0x310606;
                        case 62: return 0x1556ca;
                        case 63: return 0x73a8c9;
                        case 64: return 0x60e27b;
                        case 65: return 0xc08c6b;
                        default:   // <- MUST-FIRE here
                            return 0;
                    }
                }
            // END_CITED
                }
            }

            """";

        private const string Source0494 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0494
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                private static double Name1(int value1)
                {
                    switch (value1)
                    {
                        case 0: return 1.57079625129699707031e+00;
                        case 1: return 7.54978941586159635335e-08;
                        case 2: return 5.39030252995776476554e-15;
                        case 3: return 3.28200341580791294123e-22;
                        case 4: return 1.27065575308067607349e-29;
                        case 5: return 1.22933308981111328932e-36;
                        case 6: return 2.73370053816464559624e-44;
                        default: return 2.16741683877804819444e-51;   // <- MUST-FIRE here
                    }
                }
            // END_CITED
                internal static int Name3(double value2, double value3, double value4, int value5, int value6, out double value7, out double value8)
                {
                    const int value9 = 4;
                    var value10 = new double[3];
                    value10[0] = value2;
                    value10[1] = value3;
                    value10[2] = value4;
                    var value11 = new int[20];
                    var value12 = new double[20];
                    var value13 = new double[20];
                    var value14 = value5 - 1;
                    var value15 = (value6 - 3) / 24;
                    if (value15 < 0)
                        value15 = 0;
                    var value16 = value6 - 24 * (value15 + 1);
                    var value17 = value9;
                    for (var value18 = 0; value18 <= value9; value18++)
                        value13[value18] = value10[0];
                    value11[0] = 1;
                    for (var value19 = value17; value19 >= 0; value19--)
                    {
                        var value20 = 0.0;
                        for (var value21 = 0; value21 <= value9 && value21 <= value17 - value19; value21++)
                            value20 += Name1(value21) * value13[value19 + value21];
                        value12[value17 - value19] = value20;
                    }
                    value7 = value12[0];
                    value8 = value12[1];
                    return value16 & 7;
                }
                }
            }

            """";

        private const string Source0495 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0495
            {
                internal static unsafe partial class Name16
                {
            // BEGIN_CITED
                    public static double Name8(double value1)
                {
                    if (Name1(value1))
                        return Name2.Name3();
                    var value2 = Name2.Name4(value1) & 0x7fffffff;
                    if (value2 <= 0x3fe921fb)
                        return Name5(value1, 0.0, 0);
                    var value5 = Name6(value1, out var value3, out var value4);
                    switch (value5 & 3)
                    {
                        case 0: return Name5(value3, value4, 1);
                        case 1: return Name7(value3, value4);
                        case 2: return -Name5(value3, value4, 1);
                        default: return -Name7(value3, value4);   // <- MUST-NOT-FIRE here
                    }
                }
            // END_CITED
                    private const double Name15 = 0.5d;
                    private const double Name14 = -0.16666666666666632d;
                    private const double Name9 = 0.00833333333332249d;
                    private const double Name10 = -0.0001984126982985795d;
                    private const double Name11 = 2.7557313707070068E-06d;
                    private const double Name12 = -2.5050760253406863E-08d;
                    private const double Name13 = 1.58969099521155E-10d;
                            internal static double Name5(double value6, double value7, int value8)
                {
                    var value9 = Name2.Name4(value6) & 0x7fffffff;
                    if (value9 < 0x3e400000)
                        return value6;
                    var value10 = value6 * value6;
                    var value11 = value10 * value6;
                    var value12 = Name9 + value10 * (Name10 + value10 * (Name11 + value10 * (Name12 + value10 * Name13)));
                    if (value8 == 0)
                        return value6 + value11 * (Name14 + value10 * value12);
                    return value6 - ((value10 * (Name15 * value7 - value11 * value12) - value7) - value11 * Name14);
                }
                    internal static double Name7(double value13, double value14) { return default!; }
                    internal static int Name6(double value15, scoped out double value16, scoped out double value17) { value16 = default!; value17 = default!; return default!; }
                    private static bool Name1(double value18) { return default!; }
                }
                internal static unsafe partial class Name2
                {
                    public static int Name4(double value19) { return default!; }
                    public static double Name3() { return default!; }
                }
            }

            """";

        private const string Source0496 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0496
            {
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                    public static double Name8(double value1)
                {
                    if (Name1(value1))
                        return Name2.Name3();
                    var value2 = Name2.Name4(value1) & 0x7fffffff;
                    if (value2 <= 0x3fe921fb)
                        return Name5(value1, 0.0);
                    var value5 = Name6(value1, out var value3, out var value4);
                    switch (value5 & 3)
                    {
                        case 0: return Name5(value3, value4);
                        case 1: return -Name7(value3, value4, 1);
                        case 2: return -Name5(value3, value4);
                        default: return Name7(value3, value4, 1);   // <- MUST-NOT-FIRE here
                    }
                }
            // END_CITED
                    private const double Name15 = 0.5d;
                    private const double Name9 = 0.0416666666666666d;
                    private const double Name10 = -0.001388888888887411d;
                    private const double Name11 = 2.480158728947673E-05d;
                    private const double Name12 = -2.7557314351390663E-07d;
                    private const double Name13 = 2.087572321298175E-09d;
                    private const double Name14 = -1.1359647557788195E-11d;
                    internal static double Name7(double value14, double value15, int value16) { return default!; }
                            internal static double Name5(double value6, double value7)
                {
                    var value8 = Name2.Name4(value6) & 0x7fffffff;
                    if (value8 < 0x3e400000)
                        return 1.0;
                    var value9 = value6 * value6;
                    var value10 = value9 * (Name9 + value9 * (Name10 + value9 * (Name11 + value9 * (Name12 + value9 * (Name13 + value9 * Name14)))));
                    if (value8 < 0x3FD33333)
                        return 1.0 - (Name15 * value9 - (value9 * value10 - value6 * value7));
                    double value11;
                    if (value8 > 0x3fe90000)
                        value11 = 0.28125;
                    else
                        value11 = Name2.Name16(value8 - 0x00200000, 0u);
                    var value12 = Name15 * value9 - value11;
                    var value13 = 1.0 - value11;
                    return value13 - (value12 - (value9 * value10 - value6 * value7));
                }
                    internal static int Name6(double value17, scoped out double value18, scoped out double value19) { value18 = default!; value19 = default!; return default!; }
                    private static bool Name1(double value20) { return default!; }
                }
                internal static unsafe partial class Name2
                {
                    public static int Name4(double value21) { return default!; }
                    public static double Name16(int value22, uint value23) { return default!; }
                    public static double Name3() { return default!; }
                }
            }

            """";

        private const string Source0497 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0497
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                private static int Name4(int value1) => value1 switch
                {
                    Name1 => 2,
                    Name2 or Name3 => 1,
                    _ => 0,   // <- MUST-NOT-FIRE here
                };
            // END_CITED
                    internal const int Name2 = 0;
                    internal const int Name3 = 2;
                    internal const int Name1 = 3;
                    internal const int Name6 = 1;
                    internal const int Name7 = 4;
                }
            }

            """";

        private const string Source0498 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0498
            {
                public unsafe readonly partial struct Name1
                {
                    public static Name1 Name6(global::System.Collections.Generic.IEnumerable<float> value4, Name11 value5 = default) { return default!; }
                    public static Name1 Name2(global::System.Collections.Generic.IEnumerable<bool> value6) { return default!; }
                }
                internal static unsafe partial class Name10
                {
            // BEGIN_CITED
                private static Name1 Name9(int value1, bool value2)
                {
                    if (value2)
                        return Name1.Name2([false, false, true, true]);
                    var value3 = value1 == Name3 ? 0f : Name4;
                    return value1 switch
                    {
                        Name5 => Name1.Name6([value3, value3, 2.5f, 3.25f]),
                        Name7 => Name1.Name6([value3, value3, 4f, 8f]),
                        Name8 => Name1.Name6([value3, value3, 2f, 5f]),
                        Name3 => Name1.Name6([value3, value3, -1f, 1f]),
                        _ => Name1.Name6([value3, value3, 1f, 4f]),   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                    internal const int Name5 = 0;
                    internal const int Name7 = 1;
                    internal const int Name8 = 2;
                    internal const int Name3 = 3;
                    private const float Name4 = -1f;
                }
                public unsafe readonly partial record struct Name11
                {
                }
            }

            """";

        private const string Source0499 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0499
            {
                public unsafe readonly partial struct Name1
                {
                    public Name26 Name3 { get; }
                    public bool Name2 { get; }
                    public Name9 Name8 { get; }
                    public Name27 Name11() { return default!; }
                    public Name28 Name13() { return default!; }
                    public Name29 Name16() { return default!; }
                    public Name30 Name19() { return default!; }
                }
                public static unsafe partial class Name25
                {
            // BEGIN_CITED
                private static int Name24(Name1 value1, int value2)
                {
                    if (!value1.Name2)
                        return value1.Name3.Name4;
                    return value1.Name3.Name5 switch
                    {
                        Name6.Name7 => value1.Name8 == Name9.Name10 ? value1.Name11().Name12 : value1.Name13().Name14,
                        Name6.Name15 => value1.Name16().Name17,
                        Name6.Name18 => value1.Name19().Name20,
                        Name6.Name21 or Name6.Name22 or Name6.Name23 => 0,
                        _ => value2   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name26
                {
                    public Name6 Name5 { get; init; }
                    public int Name4 { get; init; }
                }
                public unsafe partial class Name27
                {
                    public int Name12 { get; }
                }
                public unsafe partial class Name28
                {
                    public int Name14 { get; }
                }
                public unsafe partial class Name29
                {
                    public int Name17 { get; }
                }
                public unsafe partial class Name30 : global::System.Collections.Generic.IReadOnlyList<Name31>
                {
                    public int Name20 { get; }
                    public int Count { get; }
                    public Name31 this[int value3] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name31> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name31
                {
                }
                public enum Name6
                {
                    Name21 = 1,
                    Name22 = 2,
                    Name23 = 3,
                    Name32 = 4,
                    Name7 = 5,
                    Name33 = 6,
                    Name15 = 7,
                    Name34 = 8,
                    Name18 = 9,
                    Name35 = 10,
                    Name36 = 11,
                }
                public enum Name9
                {
                    Name37 = 0,
                    Name10 = 1,
                }
            }

            """";

        private const string Source0500 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0500
            {
                public unsafe readonly partial struct Name1
                {
                    public Name20 Name3 { get; }
                    public bool Name2 { get; }
                    public Name9 Name8 { get; }
                    public Name21 Name11() { return default!; }
                    public Name22 Name13() { return default!; }
                    public Name23 Name16() { return default!; }
                }
                public static unsafe partial class Name19
                {
            // BEGIN_CITED
                private static int Name18(Name1 value1)
                {
                    if (!value1.Name2)
                        return value1.Name3.Name4;
                    return value1.Name3.Name5 switch
                    {
                        Name6.Name7 => value1.Name8 == Name9.Name10 ? value1.Name11().Name12 : value1.Name13().Name14,
                        Name6.Name15 => value1.Name16().Name17,
                        _ => 0   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                }
                public unsafe readonly partial record struct Name20
                {
                    public Name6 Name5 { get; init; }
                    public int Name4 { get; init; }
                }
                public unsafe partial class Name21
                {
                    public int Name12 { get; }
                }
                public unsafe partial class Name22
                {
                    public int Name14 { get; }
                }
                public unsafe partial class Name23
                {
                    public int Name17 { get; }
                }
                public enum Name6
                {
                    Name24 = 1,
                    Name25 = 2,
                    Name26 = 3,
                    Name27 = 4,
                    Name7 = 5,
                    Name28 = 6,
                    Name15 = 7,
                    Name29 = 8,
                    Name30 = 9,
                    Name31 = 10,
                    Name32 = 11,
                }
                public enum Name9
                {
                    Name33 = 0,
                    Name10 = 1,
                }
            }

            """";

        private const string Source0501 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0501
            {
                internal static unsafe partial class Name6
                {
            // BEGIN_CITED
                
                
                
                
                
                internal static long Name3(int value1, long value2) => value1 switch
                {
                    >= Name1 => Name2(value1 - Name1, value2),
                    44 or 47 or 48 => value2,
                    2 or 3 or 4 or 8 or 21 => value2 * 2,
                    22 => value2 * (value2 - 1),
                    15 => value2 * (value2 + 1),
                    53 or 54 => 118,
                    55 or 56 or 57 or 58 => 236,
                    _ => 0   // <- MUST-FIRE here
                };
            // END_CITED
                    internal const int Name1 = 59;
                    internal static readonly int[] Name4 = default!;
                    internal static int Name5(int value8) { return default!; }
                        
                
                
                
                internal static long Name2(int value3, long value4)
                {
                    var value5 = Name4[value3];
                    var value6 = value5 == 25 ? 0 : Name5(value5);
                    var value7 = value5 == 25 ? 2 : 1;
                    return Name3(value5, value4) + ((value6 + value7) * value4);
                }
                }
            }

            """";

        private const string Source0502 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0502
            {
                public unsafe partial class Name1
                {
                    public int Name5 { get; init; }
                }
                public unsafe partial class Name7 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static long Name4(string value1, long value2, long value3, long value4, int[] value5, Name1 value6)
                {
                    if (Name2(value1, value2) is { } value7)
                        return value7;
                    return value1 switch
                    {
                        "…1" or "…2" or
                            "…3" => value2,
                        "…4" or "…5" => checked(value2 + value3 * 2),
                        "…6" or
                            "…7" or
                            "…8" => checked(value2 + value3 * 2),
                        "…9" => checked(value2 * 2),
                        "…10" => checked(value2 * 3),
                        "…11" or
                            "…12" => checked(value2 * 2),
                        "…13" => checked(value2 * 3),
                        "…14" or "…15" => checked(value3 * 3),
                        "…16" => checked(value4 * value4 * 2 + value4 * 2),
                        "…17" => checked(value2 * 10),
                        "…18" => checked(value2 + 1),
                        
                        "…19" or "…20" => checked(value2 + 1),
                        "…21" => value2,
                        "…22" => checked(value3 + value4),
                        "…23" => checked(value2 * 3),
                        "…24" or
                            "…25" or
                            "…26" => value2,
                        "…27" => checked(
                            2 * (value5[1] + 1)),
                        "…28" => checked(value4 * 2),
                        "…29" => checked(value4 * value4 + value4 * 2),
                        "…30" => value4,
                        "…31" => checked(value2 * value2 * 2 + value2),
                        "…32" => checked(value2 * 2),
                        "…33" => checked(value2 * value2 + value2),
                        "…34" => checked(
                            value2 * value5[1]),
                        "…35" => checked(value3 * value3 * 2 + value3 * 2),
                        "…36" or "…37" => checked(value3 * 2),
                        "…38" => checked(
                            2 * (value3 - 1) * (value3 - 1) + 2 * (value3 - 1)),
                        
                        "…39" => checked(value2 * 4 + value3 * 2),
                        "…40" => checked(value3 * 2),
                        "…41" => checked(value3 * value3),
                        "…42" => value3,
                        "…43" => value2,
                        "…44" => value3,
                        "…45" => checked(value2 * 3),
                        "…46" or
                            "…47" or
                            "…48" => value2,
                        "…49" => Name3(checked((int)value3), value6),
                        "…50" => checked(value2 + value3 + value4),
                        "…51" => checked(
                            value2 + value5[2]),
                        _ => 0   // <- MUST-FIRE here
                    };
                }
            // END_CITED
                    public void Dispose() { }
                    private static long? Name2(string value10, long value11) { return default!; }
                        private static int Name3(int value8, Name1 value9)
                {
                    if (value8 < 0 || value8 > value9.Name5)
                        throw new Name6("…1");
                    return checked(2 * (1 << value8));
                }
                    private unsafe partial class Name6 : global::System.InvalidOperationException
                    {
                        public Name6(string value12) { }
                    }
                }
            }

            """";

        private const string Source0503 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0503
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
                            _ => Name5.Name23(value16.Name20, value3)   // <- MUST-NOT-FIRE here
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

        private const string Source0504 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0504
            {
                public enum Name1
                {
                    Name2 = 0,
                    Name3 = 1,
                }
                internal static unsafe partial class Name6
                {
            // BEGIN_CITED
                
                internal static bool Name5(string value1, Name1 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    return value2 switch
                    {
                        Name1.Name2 => true,
                        Name1.Name3 => Name4.Contains(value1),
                        _ => false   // <- MUST-NOT-FIRE here
                    };
                }
            // END_CITED
                    private static readonly global::System.Collections.Generic.HashSet<string> Name4 = default!;
                    internal static void Name7(string value3, Name1 value4)
                    {
                        if (!Name5(value3, value4))
                            throw new NotSupportedException("…3");
                    }
                }
            }

            """";

        private const string Source0505 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0505
            {
                public unsafe readonly partial struct Name1
                {
            // BEGIN_CITED
                    public bool Name43(Name1 value1, float value2 = 2e-6f)
                {
                    if (Name2 != value1.Name2 || Name3 != value1.Name3)
                        return false;
                    if (Name4 != value1.Name4)
                        return false;
                    if (!Name3)
                        return true;
                    if (Name4 == Name5.Name6)
                        return Name7(value1, value2);
                    return Name2.Name8 switch
                    {
                        Name9.Name10 => Name11(Name12, value1.Name12, value2),
                        Name9.Name13 => Name14 == value1.Name14,
                        Name9.Name15 => Name11(Name16.Name17, value1.Name16.Name17, value2) &&
                                                      Name11(Name16.Name18, value1.Name16.Name18, value2),
                        Name9.Name19 => Name20(Name21(), value1.Name21(), value2),
                        Name9.Name22 => Name23(Name24(), value1.Name24(), value2),
                        Name9.Name25 => Name26(Name27(), value1.Name27(), value2),
                        Name9.Name28 => Name29(Name30(), value1.Name30(), value2),
                        Name9.Name31 => Name32(Name33(), value1.Name33(), value2),
                        Name9.Name34 => Name35(Name36(), value1.Name36(), value2),
                        Name9.Name37 => Name38(Name39(), value1.Name39(), value2),
                        Name9.Name40 => Name41(Name42(), value1.Name42()),
                        _ => false   // <- MUST-FIRE here
                    };
                }
            // END_CITED
                    private readonly float Name12;
                    private readonly bool Name14;
                    private readonly Name45 Name16;
                    public Name44 Name2 { get; }
                    public bool Name3 { get; }
                    public Name5 Name4 { get; }
                    public Name46 Name21() { return default!; }
                    public Name47 Name24() { return default!; }
                    public Name48 Name27() { return default!; }
                    public Name53 Name42() { return default!; }
                    public Name49 Name30() { return default!; }
                    public Name50 Name33() { return default!; }
                    public Name51 Name36() { return default!; }
                    public Name52 Name39() { return default!; }
                    private bool Name7(Name1 value3, double value4) { return default!; }
                    private static bool Name11(float value5, float value6, float value7) { return default!; }
                    private static bool Name20(Name46 value8, Name46 value9, float value10) { return default!; }
                    private static bool Name23(Name47 value11, Name47 value12, float value13) { return default!; }
                    private static bool Name26(Name48 value14, Name48 value15, float value16) { return default!; }
                    private static bool Name29(Name49 value17, Name49 value18, float value19) { return default!; }
                    private static bool Name32(Name50 value20, Name50 value21, float value22) { return default!; }
                    private static bool Name35(Name51 value23, Name51 value24, float value25) { return default!; }
                    private static bool Name38(Name52 value26, Name52 value27, float value28) { return default!; }
                    private static bool Name41(Name53 value29, Name53 value30) { return default!; }
                }
                public unsafe readonly partial record struct Name44
                {
                    public Name9 Name8 { get; init; }
                }
                public unsafe readonly partial struct Name45 : global::System.IEquatable<Name45>
                {
                    public float Name17 { get; }
                    public float Name18 { get; }
                    public bool Equals(Name45 value31) { return default!; }
                }
                public unsafe partial class Name46 : global::System.Collections.Generic.IReadOnlyList<float>
                {
                    public int Count { get; }
                    public float this[int value32] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<float> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name47
                {
                }
                public unsafe partial class Name48 : global::System.Collections.Generic.IReadOnlyList<Name45>
                {
                    public int Count { get; }
                    public Name45 this[int value33] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name45> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name49
                {
                }
                public enum Name5
                {
                    Name57 = 0,
                    Name6 = 1,
                }
                public unsafe partial class Name50 : global::System.Collections.Generic.IReadOnlyList<Name54>
                {
                    public int Count { get; }
                    public Name54 this[int value34] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name54> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name51 : global::System.Collections.Generic.IReadOnlyList<Name55>
                {
                    public int Count { get; }
                    public Name55 this[int value35] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name55> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name52 : global::System.Collections.Generic.IReadOnlyList<Name56>
                {
                    public int Count { get; }
                    public Name56 this[int value36] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<Name56> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe partial class Name53 : global::System.Collections.Generic.IReadOnlyList<bool>
                {
                    public int Count { get; }
                    public bool this[int value37] { get => default!; }
                    public global::System.Collections.Generic.IEnumerator<bool> GetEnumerator() { return default!; }
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return default!; }
                }
                public unsafe readonly partial record struct Name54
                {
                }
                public unsafe readonly partial record struct Name55
                {
                }
                public unsafe readonly partial record struct Name56
                {
                }
                public enum Name9
                {
                    Name10 = 1,
                    Name13 = 2,
                    Name15 = 3,
                    Name19 = 4,
                    Name22 = 5,
                    Name25 = 6,
                    Name28 = 7,
                    Name31 = 8,
                    Name34 = 9,
                    Name37 = 10,
                    Name40 = 11,
                }
            }

            """";

        private const string Source0506 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0506
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name2(global::System.ReadOnlySpan<float> value3) { return default!; }
                }
                internal static unsafe partial class Name10
                {
                    internal static global::System.Span<float> Name11(int value4) { return default!; }
                }
                internal unsafe partial class Name14 : Name15
                {
            // BEGIN_CITED
                protected override float Name13(ReadOnlySpan<float> value1)
                {
                    if (!Name1.Name2(value1))
                        return float.NaN;
                    switch (value2)
                    {
                        case Name3.Name4:
                            return Name5.Name6(value1);
                        case Name3.Name7:
                            return 1f - Name8.Name9(value1, Name10.Name11(value1.Length));
                        default:   // <- MUST-NOT-FIRE here
                            return Name5.Name6(value1) / Name5.Name12;
                    }
                }
            // END_CITED
                    private readonly Name14.Name3 value2;
                    internal enum Name3
                    {
                        Name4 = 0,
                        Name7 = 1,
                        Name18 = 2,
                    }
                }
                internal abstract unsafe partial class Name15 : Name16
                {
                    protected abstract float Name13(global::System.ReadOnlySpan<float> value5);
                    internal override void Name19(object? value6, global::System.Collections.Generic.IReadOnlyList<Name17> value7, int value8, int value9, float value10, global::System.Span<float> value11, global::System.Span<bool> value12) { }
                }
                internal abstract unsafe partial class Name16
                {
                    internal abstract void Name19(object? value13, global::System.Collections.Generic.IReadOnlyList<Name17> value14, int value15, int value16, float value17, global::System.Span<float> value18, global::System.Span<bool> value19);
                }
                public unsafe readonly partial struct Name17
                {
                }
                public static unsafe partial class Name5
                {
                    internal const float Name12 = 0.6931472f;
                    internal static float Name6(global::System.ReadOnlySpan<float> value20) { return default!; }
                }
                public static unsafe partial class Name8
                {
                    internal static float Name9(global::System.ReadOnlySpan<float> value21, global::System.Span<float> value22) { return default!; }
                }
            }

            """";

        private const string Source0507 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0507
            {
                internal unsafe partial class Name11 : Name12
                {
            // BEGIN_CITED
                protected override float Name10(ReadOnlySpan<float> value1) => value2 switch
                {
                    Name1.Name2 => Name3.Name4(value1),
                    Name1.Name5 => Name3.Name6(value1),
                    Name1.Name7 => Name3.Name8(value1),
                    _ => Name3.Name9(value1)   // <- MUST-NOT-FIRE here
                };
            // END_CITED
                    private readonly Name11.Name1 value2;
                    internal enum Name1
                    {
                        Name2 = 0,
                        Name5 = 1,
                        Name7 = 2,
                        Name15 = 3,
                    }
                }
                internal abstract unsafe partial class Name12 : Name13
                {
                    protected abstract float Name10(global::System.ReadOnlySpan<float> value15);
                    internal override void Name16(object? value16, global::System.Collections.Generic.IReadOnlyList<Name14> value17, int value18, int value19, float value20, global::System.Span<float> value21, global::System.Span<bool> value22) { }
                }
                internal abstract unsafe partial class Name13
                {
                    internal abstract void Name16(object? value23, global::System.Collections.Generic.IReadOnlyList<Name14> value24, int value25, int value26, float value27, global::System.Span<float> value28, global::System.Span<bool> value29);
                }
                public unsafe readonly partial struct Name14
                {
                }
                public static unsafe partial class Name3
                {
                    internal static float Name4(global::System.ReadOnlySpan<float> value30) { return default!; }
                    internal static float Name6(global::System.ReadOnlySpan<float> value31) { return default!; }
                    internal static int Name8(global::System.ReadOnlySpan<float> value32) { return default!; }
                        
                
                
                
                
                
                internal static int Name9(ReadOnlySpan<float> value3)
                {
                    const int value4 = 0x7FFFFFFF;
                    const int value5 = 0x7F800000;
                    var value6 = 0;
                    var value7 = 0;
                    var value8 = 0;
                    for (var value9 = 0; value9 < value3.Length; value9++)
                    {
                        var value10 = BitConverter.SingleToInt32Bits(value3[value9]);
                        var value11 = value10 & value4;
                        value8 |= value5 - value11;
                        var value12 = (int)((uint)-value11 >> 31);
                        var value13 = ((value10 >> 31) | 1) & -value12;
                        value6 += (int)((uint)(value13 * value7) >> 31);
                        var value14 = value12 - 1;
                        value7 = (value13 & ~value14) | (value7 & value14);
                    }

                    if (value8 < 0)
                        throw new ArithmeticException();
                    return value6;
                }
                }
            }

            """";

        private const string Source0508 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0508
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(string value5, string value6, string value7) { }
                }
                public static unsafe partial class Name4
                {
            // BEGIN_CITED
                private static bool Name3(
                    string value1,
                    int value2,
                    out Name1 value3)
                {
                    var value4 = value1 switch
                    {
                        "…1" => ("…2", "…3"),
                        "…4" => ("…5", "…6"),
                        "…7" => ("…8", "…9"),
                        "…10" => ("…11", "…12"),
                        "…13" => ("…14", "…15"),
                        "…16" => ("…17", "…18"),
                        "…19" => ("…20", "…21"),
                        "…22" => ("…23", "…24"),
                        "…25" => ("…26", "…27"),
                        "…28" => ("…29", "…30"),
                        "…31" => ("…32", "…33"),
                        "…34" => ("…35", "…36"),
                        "…37" => ("…38", "…39"),
                        "…40" => ("…41", "…42"),
                        "…43" => ("…44", "…45"),
                        "…46" => ("…47", "…48"),
                        "…49" => ("…50", "…51"),
                        "…52" => ("…53", "…54"),
                        "…55" => ("…56", "…57"),
                        "…58" => ("…59", "…60"),
                        "…61" => ("…62", "…63"),
                        "…64" => ("…65", "…66"),
                        "…67" when value2 == 1 => ("…68", "…69"),
                        "…70" when value2 == 2 => ("…71", "…72"),
                        "…73" => ("…74", "…75"),
                        "…76" => ("…77", "…78"),
                        "…79" => ("…80", "…81"),
                        "…82" => ("…83", "…84"),
                        "…85" => ("…86", "…87"),
                        "…88" => ("…89", "…90"),
                        "…91" => ("…92", "…93"),
                        "…94" => ("…95", "…96"),
                        "…97" => ("…98", "…99"),
                        "…100" => ("…101", "…102"),
                        "…103" => ("…104", "…105"),
                        _ => default   // <- MUST-NOT-FIRE here
                    };
                    if (value4 == default)
                    {
                        value3 = default;
                        return false;
                    }
                    value3 = new Name1(
                        Name2,
                        value4.Item1,
                        value4.Item2);
                    return true;
                }
            // END_CITED
                    public const string Name2 = "…";
                }
            }

            """";

        private const string Source0509 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0509
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(string value8, string value9, string value10) { }
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static Name1 Name10(
                    Name2 value1,
                    string value2,
                    string value3,
                    out Name3 value4)
                {
                    var value5 = value1.Name4 switch
                    {
                        "…1" => ("…2", "…3"),
                        "…4" => ("…5", "…6"),
                        "…7" => ("…8", "…9"),
                        "…10" => ("…11", "…12"),
                        "…13" => ("…14", "…15"),
                        "…16" => ("…17", "…18"),
                        "…19" => ("…20", "…21"),
                        "…22" => ("…23", "…24"),
                        "…25" => ("…26", "…27"),
                        "…28" => ("…29", "…30"),
                        "…31" => ("…32", "…33"),
                        "…34" => ("…35", "…36"),
                        "…37" => ("…38", "…39"),
                        "…40" => ("…41", "…42"),
                        "…43" => ("…44", "…45"),
                        "…46" => ("…47", "…48"),
                        "…49" => ("…50", "…51"),
                        "…52" => ("…53", "…54"),
                        "…55" => ("…56", "…57"),
                        "…58" => ("…59", "…60"),
                        "…61" => ("…62", "…63"),
                        "…64" => ("…65", "…66"),
                        "…67" => ("…68", "…69"),
                        "…70" => ("…71", "…72"),
                        "…73" => ("…74", "…75"),
                        "…76" => ("…77", "…78"),
                        "…79" => ("…80", "…81"),
                        "…82" => ("…83", "…84"),
                        "…85" => ("…86", "…87"),
                        "…88" => ("…89", "…90"),
                        "…91" => ("…92", "…93"),
                        "…94" => ("…95", "…96"),
                        "…97" => ("…98", "…99"),
                        "…100" => ("…101", "…102"),
                        "…103" => ("…104", "…105"),
                        "…106" => ("…107", "…108"),
                        "…109" => ("…110", "…111"),
                        "…112" => ("…113", "…114"),
                        _ => default   // <- MUST-NOT-FIRE here
                    };

                    if (value5 != default)
                    {
                        value4 = Name3.Name5;
                        return new Name1(
                            Name6,
                            value5.Item1,
                            value5.Item2);
                    }

                    value4 = Name3.Name7;
                    return new Name1(
                        value2,
                        value3,
                        Name8(value1.Name9));
                }
            // END_CITED
                    public const string Name6 = "…";
                        private static string Name8(string value6)
                {
                    var value7 = value6.LastIndexOf('@');
                    if (value7 <= 0 || value7 == value6.Length - 1)
                        throw new InvalidOperationException("…1");
                    return string.Concat("…2", value6[..value7], "…3", value6[(value7 + 1)..]);
                }
                }
                public unsafe partial class Name2
                {
                    public string Name4 { get; }
                    public string Name9 { get; }
                }
                public enum Name3
                {
                    Name12 = 0,
                    Name5 = 1,
                    Name7 = 2,
                }
            }

            """";

        private const string Source0510 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0510
            {
                public static unsafe partial class Name12
                {
                    private enum Name1
                    {
                        Name3 = 0,
                        Name5 = 1,
                        Name6 = 2,
                        Name8 = 3,
                        Name7 = 4,
                        Name9 = 5,
                        Name10 = 6,
                    }
                    private unsafe partial class Name13
                    {
            // BEGIN_CITED
                    public Name1 Name11() => Name2 switch
                    {
                        Name1.Name3 when Name4 == 0 => Name1.Name5,
                        Name1.Name5 when Name4 == 1 => Name1.Name6,
                        Name1.Name5 when Name4 == 2 => Name1.Name7,
                        Name1.Name6 when Name4 > 0 => Name1.Name8,
                        Name1.Name7 when Name4 > 0 => Name1.Name9,
                        _ => Name1.Name10   // <- MUST-NOT-FIRE here
                    };
            // END_CITED
                        public Name12.Name1 Name2 { get; }
                        public int Name4 { get; }
                    }
                }
            }

            """";

        private const string Source0511 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0511
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name3 Name2 { get; init; }
                    public Name22 Name17 { get; init; }
                    public int Name7 { get; init; }
                    public int Name8 { get; init; }
                }
                public static unsafe partial class Name21
                {
            // BEGIN_CITED
                private static void Name20(Name1 value1, bool value2)
                {
                    var value3 = value1.Name2 switch
                    {
                        Name3.Name4 or
                        Name3.Name5 or
                        Name3.Name6 => value1.Name7 == 0 && value1.Name8 == 0,
                        Name3.Name9 or
                        Name3.Name10 or
                        Name3.Name11 or
                        Name3.Name12 or
                        Name3.Name13 or
                        Name3.Name14 => value1.Name7 >= 0 && value1.Name8 == 0,
                        Name3.Name15 or
                        Name3.Name16 => value1.Name7 >= 0 && value1.Name8 >= 0,
                        _ => false   // <- MUST-NOT-FIRE here
                    };
                    if ((value1.Name2 == Name3.Name5 ||
                         value1.Name2 == Name3.Name14) &&
                        !value1.Name17.Name18)
                    {
                        value3 = false;
                    }
                    if (!value3)
                    {
                        if (value2)
                            throw Name19("…1");
                        throw new InvalidOperationException("…2");
                    }
                }
            // END_CITED
                    private static global::System.FormatException Name19(string value4) { return default!; }
                }
                public unsafe readonly partial record struct Name22
                {
                    public bool Name18 { get; }
                }
                public enum Name3
                {
                    Name4 = 1,
                    Name5 = 2,
                    Name6 = 3,
                    Name9 = 4,
                    Name15 = 5,
                    Name10 = 6,
                    Name16 = 7,
                    Name11 = 8,
                    Name12 = 9,
                    Name13 = 10,
                    Name14 = 11,
                }
            }

            """";

        private const string Source0512 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0512
            {
                internal static unsafe partial class Name1
                {
                    public static float Name2(float value9, float value10) { return default!; }
                }
                public static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                internal static float Name4(long value1, int value2)
                {
                    if (value2 < 0 || value2 > value1)   // <- MUST-FIRE here
                        return 0f;
                    value2 = (int)Name1.Name2(value2, value1 - value2);
                    if (value2 >= 600)
                        return float.PositiveInfinity;
                    var value3 = 1f;
                    for (var value4 = 1; value4 <= value2; value4++)
                    {
                        value3 = value3 * (float)(value1 - value2 + value4) / value4;
                        
                        if (float.IsInfinity(value3))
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

        private const string Source0513 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0513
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
                    if (value2 >= 600)   // <- MUST-NOT-FIRE here
                        return float.PositiveInfinity;
                    var value3 = 1f;
                    for (var value4 = 1; value4 <= value2; value4++)
                    {
                        value3 = value3 * (float)(value1 - value2 + value4) / value4;
                        
                        if (float.IsInfinity(value3))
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

        private const string Source0514 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0514
            {
                public unsafe readonly partial record struct Name1
                {
                    public Name1(float value14, float value15) { Name4 = value14; Name5 = value15; }
                    public float Name4 { get; init; }
                    public float Name5 { get; init; }
                }
                internal static unsafe partial class Name2
                {
                    public static float Name3 => System.BitConverter.Int32BitsToSingle(0x7fc0_0000);
                    public static int Name7(int value16, int value17) => value16 > value17 ? value16 : value17;
                    public static bool Name6(float value18) => ((uint)System.BitConverter.SingleToInt32Bits(value18) & 0x7fff_ffffu) > 0x7f80_0000u;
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
                        if (value6 == 0f && value7 == 0f)
                        {
                            value3++;
                            continue;
                        }

                        value4.Add(new Name1(value6, value7));
                    }

                    if (value4.Count == 0)   // <- MUST-FIRE here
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

        private const string Source0515 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0515
            {
                internal static unsafe partial class Name25
                {
                    public static uint Name26(float value70) => (uint)System.BitConverter.SingleToInt32Bits(value70);
                    public static float Name27(uint value71) => System.BitConverter.Int32BitsToSingle((int)value71);
                    public static float Name28(float value72) => Name27(Name26(value72) & 0x7fff_ffffu);
                    public static bool Name29(float value73) => (Name26(value73) & 0x7f80_0000u) != 0x7f80_0000u;
                }
                public sealed unsafe partial class Name1 : global::System.Collections.Generic.IReadOnlyList<Name10>
                {
                    private readonly Name10[] value10;
                    public Name1(int value7, global::System.Collections.Generic.IEnumerable<Name10> value8)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(value7);
                        ArgumentNullException.ThrowIfNull(value8);
                        Name3 = value7;
                        this.value10 = Name11.Name12(value8);
                        for (var value9 = 0; value9 < this.value10.Length; value9++)
                            this.value10[value9] = this.value10[value9].Name13(value7);
                    }
                    public int Name3 { get; }
                    public int Count => value10.Length;
                    public Name10 this[int value3] => value10[value3];
                    public global::System.Collections.Generic.IEnumerator<Name10> GetEnumerator() => ((global::System.Collections.Generic.IEnumerable<Name10>)value10).GetEnumerator();
                    global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() => value10.GetEnumerator();
                }
                public readonly unsafe partial record struct Name10(int Name14, int Name15, float Name16)
                {
                    public Name10 Name13(int value11)
                    {
                        if ((uint)Name14 >= (uint)value11 || (uint)Name15 >= (uint)value11)
                            throw new InvalidDataException("A graph edge has invalid vertices.");
                        if (!Name25.Name29(Name16))
                            throw new InvalidDataException("A graph edge must have a finite weight.");
                        return this;
                    }
                }
                internal static unsafe partial class Name11
                {
                    public static T[] Name12<T>(global::System.Collections.Generic.IEnumerable<T> value12)
                    {
                        var value13 = new T[4];
                        var value14 = 0;
                        foreach (var value15 in value12)
                        {
                            if (value14 == value13.Length)
                            {
                                if (value13.Length > int.MaxValue / 2)
                                    throw new InvalidOperationException("The sequence is too large.");
                                var value16 = new T[value13.Length * 2];
                                for (var value17 = 0; value17 < value14; value17++)
                                    value16[value17] = value13[value17];
                                value13 = value16;
                            }
                            value13[value14++] = value15;
                        }

                        var value18 = new T[value14];
                        for (var value19 = 0; value19 < value14; value19++)
                            value18[value19] = value13[value19];
                        return value18;
                    }
                }
                internal unsafe partial class Name2
                {
                }
                public static unsafe partial class Name4
                {
                    internal static float[]? Name5(Name9 value4, Name2 value5) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                internal static float? Name7(Name1 value1, Name2 value2)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (value1.Name3 <= 1)   // <- MUST-FIRE here
                        return 0f;
                    return Name4.Name5(Name6(value1), value2)?[1];
                }
            // END_CITED
                    public static Name9 Name6(Name1 value6) { return default!; }
                }
                public unsafe partial class Name9
                {
                }
            }

            """";

        private const string Source0516 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0516
            {
                internal static unsafe partial class Name25
                {
                    public static uint Name26(float value70) => (uint)System.BitConverter.SingleToInt32Bits(value70);
                    public static float Name27(uint value71) => System.BitConverter.Int32BitsToSingle((int)value71);
                    public static float Name28(float value72) => Name27(Name26(value72) & 0x7fff_ffffu);
                    public static bool Name29(float value73) => (Name26(value73) & 0x7f80_0000u) != 0x7f80_0000u;
                }
                public sealed unsafe partial class Name1
                {
                    private readonly float[] value30;
                    public Name1(int value31, int value32, global::System.Collections.Generic.IEnumerable<float> value33)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value31);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value32);
                        ArgumentNullException.ThrowIfNull(value33);
                        this.value30 = Name21.Name22(value33);
                        if (value31 > int.MaxValue / value32 || this.value30.Length != value31 * value32)
                            throw new ArgumentException("The matrix value count does not match its shape.", nameof(value33));
                        for (var value34 = 0; value34 < this.value30.Length; value34++)
                            if (!Name25.Name29(this.value30[value34]))
                                throw new ArgumentException("A valid matrix must contain finite values.", nameof(value33));
                        Name3 = value31;
                        Name20 = value32;
                    }
                    internal Name1(int value35, int value36, float[] value37, bool value38)
                    {
                        Name3 = value35;
                        Name20 = value36;
                        this.value30 = value38 ? value37 : Name21.Name23(value37);
                    }
                    public int Name3 { get; }
                    public int Name20 { get; }
                    public float this[int value39, int value40] => value30[Name45(value39, value40)];
                    public float[] Name2() => Name21.Name23(value30);
                    private int Name45(int value41, int value42)
                    {
                        if ((uint)value41 >= (uint)Name3)
                            throw new ArgumentOutOfRangeException(nameof(value41));
                        if ((uint)value42 >= (uint)Name20)
                            throw new ArgumentOutOfRangeException(nameof(value42));
                        return value41 * Name20 + value42;
                    }
                }
                internal static unsafe partial class Name21
                {
                    public static T[] Name23<T>(global::System.Collections.Generic.IReadOnlyList<T> value50)
                    {
                        var value51 = new T[value50.Count];
                        for (var value52 = 0; value52 < value50.Count; value52++)
                            value51[value52] = value50[value52];
                        return value51;
                    }

                    public static T[] Name22<T>(global::System.Collections.Generic.IEnumerable<T> value53)
                    {
                        var value54 = new T[4];
                        var value55 = 0;
                        foreach (var value56 in value53)
                        {
                            if (value55 == value54.Length)
                            {
                                if (value54.Length > int.MaxValue / 2)
                                    throw new InvalidOperationException("The sequence is too large.");
                                var value57 = new T[value54.Length * 2];
                                for (var value58 = 0; value58 < value55; value58++)
                                    value57[value58] = value54[value58];
                                value54 = value57;
                            }
                            value54[value55++] = value56;
                        }

                        var value59 = new T[value55];
                        for (var value60 = 0; value60 < value55; value60++)
                            value59[value60] = value54[value60];
                        return value59;
                    }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                    public static float Name7(Name1 value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value2 = value1.Name2();
                    var value3 = value1.Name3;
                    var value4 = 1f;
                    for (var value5 = 0; value5 < value3; value5++)
                    {
                        var value6 = value5;
                        for (var value7 = value5 + 1; value7 < value3; value7++)
                            if (Name25.Name28(value2[value7 * value3 + value5]) > Name25.Name28(value2[value6 * value3 + value5]))
                                value6 = value7;
                        if (value2[value6 * value3 + value5] == 0f)   // <- MUST-FIRE here
                            return 0f;
                        if (value6 != value5)
                        {
                            Name6(value2, value3, value5, value6);
                            value4 = -value4;
                        }

                        var value8 = value2[value5 * value3 + value5];
                        value4 *= value8;
                        for (var value9 = value5 + 1; value9 < value3; value9++)
                        {
                            var value10 = value2[value9 * value3 + value5] / value8;
                            for (var value11 = value5 + 1; value11 < value3; value11++)
                                value2[value9 * value3 + value11] -= value10 * value2[value5 * value3 + value11];
                        }
                    }

                    return value4;
                }
            // END_CITED
                    private static void Name6(float[] value13, int value14, int value15, int value16) { }
                }
            }

            """";

        private const string Source0517 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0517
            {
                internal static unsafe partial class Name25
                {
                    public static uint Name26(float value70) => (uint)System.BitConverter.SingleToInt32Bits(value70);
                    public static float Name27(uint value71) => System.BitConverter.Int32BitsToSingle((int)value71);
                    public static float Name28(float value72) => Name27(Name26(value72) & 0x7fff_ffffu);
                    public static bool Name29(float value73) => (Name26(value73) & 0x7f80_0000u) != 0x7f80_0000u;
                }
                public sealed unsafe partial class Name1
                {
                    private readonly float[] value30;
                    public Name1(int value31, int value32, global::System.Collections.Generic.IEnumerable<float> value33)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value31);
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value32);
                        ArgumentNullException.ThrowIfNull(value33);
                        this.value30 = Name21.Name22(value33);
                        if (value31 > int.MaxValue / value32 || this.value30.Length != value31 * value32)
                            throw new ArgumentException("The matrix value count does not match its shape.", nameof(value33));
                        for (var value34 = 0; value34 < this.value30.Length; value34++)
                            if (!Name25.Name29(this.value30[value34]))
                                throw new ArgumentException("A valid matrix must contain finite values.", nameof(value33));
                        Name5 = value31;
                        Name6 = value32;
                    }
                    internal Name1(int value35, int value36, float[] value37, bool value38)
                    {
                        Name5 = value35;
                        Name6 = value36;
                        this.value30 = value38 ? value37 : Name21.Name23(value37);
                    }
                    public int Name5 { get; }
                    public int Name6 { get; }
                    public float this[int value39, int value40] => value30[Name45(value39, value40)];
                    public float[] Name20() => Name21.Name23(value30);
                    private int Name45(int value41, int value42)
                    {
                        if ((uint)value41 >= (uint)Name5)
                            throw new ArgumentOutOfRangeException(nameof(value41));
                        if ((uint)value42 >= (uint)Name6)
                            throw new ArgumentOutOfRangeException(nameof(value42));
                        return value41 * Name6 + value42;
                    }
                }
                internal static unsafe partial class Name21
                {
                    public static T[] Name23<T>(global::System.Collections.Generic.IReadOnlyList<T> value50)
                    {
                        var value51 = new T[value50.Count];
                        for (var value52 = 0; value52 < value50.Count; value52++)
                            value51[value52] = value50[value52];
                        return value51;
                    }

                    public static T[] Name22<T>(global::System.Collections.Generic.IEnumerable<T> value53)
                    {
                        var value54 = new T[4];
                        var value55 = 0;
                        foreach (var value56 in value53)
                        {
                            if (value55 == value54.Length)
                            {
                                if (value54.Length > int.MaxValue / 2)
                                    throw new InvalidOperationException("The sequence is too large.");
                                var value57 = new T[value54.Length * 2];
                                for (var value58 = 0; value58 < value55; value58++)
                                    value57[value58] = value54[value58];
                                value54 = value57;
                            }
                            value54[value55++] = value56;
                        }

                        var value59 = new T[value55];
                        for (var value60 = 0; value60 < value55; value60++)
                            value59[value60] = value54[value60];
                        return value59;
                    }
                }
                public static unsafe partial class Name12
                {
            // BEGIN_CITED
                
                
                internal static float Name11(Name1 value1, Name2 value2, out bool value3)
                {
                    value3 = false;
                    var value4 = Name3.Name4(value1);
                    for (var value5 = 0; value5 < value4.Name5; value5++)
                    {
                        for (var value6 = 0; value6 < value4.Name6; value6++)
                        {
                            if (!float.IsFinite(value4[value5, value6]))   // <- MUST-FIRE here
                            {
                                return float.NaN;
                            }
                        }
                    }

                    var value7 = Name3.Name7(value4, value2);
                    if (value7 is null)
                    {
                        value3 = true;
                        return float.NaN;
                    }

                    return Name8.Name9(Name8.Name10(0f, value7[^1]));
                }
            // END_CITED
                }
                internal unsafe partial class Name2
                {
                }
                public static unsafe partial class Name3
                {
                    public static Name1 Name4(Name1 value10) => Name24(Name25(value10), value10);
                    public static Name1 Name24(Name1 value61, Name1 value62)
                    {
                        ArgumentNullException.ThrowIfNull(value61);
                        ArgumentNullException.ThrowIfNull(value62);
                        var value63 = new float[value61.Name5 * value62.Name6];
                        for (var value64 = 0; value64 < value61.Name5; value64++)
                        {
                            for (var value65 = 0; value65 < value61.Name6; value65++)
                            {
                                var value66 = value61[value64, value65];
                                for (var value67 = 0; value67 < value62.Name6; value67++)
                                    value63[value64 * value62.Name6 + value67] += value66 * value62[value65, value67];
                            }
                        }
                        return new Name1(value61.Name5, value62.Name6, value63, true);
                    }
                    public static Name1 Name25(Name1 value68)
                    {
                        ArgumentNullException.ThrowIfNull(value68);
                        var value69 = new float[value68.Name5 * value68.Name6];
                        for (var value70 = 0; value70 < value68.Name5; value70++)
                            for (var value71 = 0; value71 < value68.Name6; value71++)
                                value69[value71 * value68.Name5 + value70] = value68[value70, value71];
                        return new Name1(value68.Name6, value68.Name5, value69, true);
                    }
                    internal static float[]? Name7(Name1 value11, Name2 value12) { return default!; }
                }
                internal static unsafe partial class Name8
                {
                    public static float Name10(float value13, float value14) { return default!; }
                    public static float Name9(float value15) { return default!; }
                }
            }

            """";

        private const string Source0518 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0518
            {
                public static unsafe partial class Name2
                {
            // BEGIN_CITED
                    public static float[] Name1(IReadOnlyList<float> value1, float value2, float value3)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    var value4 = new float[value1.Count];
                    var value5 = 0f;
                    for (var value6 = 0; value6 < value1.Count; value6++)
                    {
                        if (value1[value6] >= value3)
                            value5 = 1f;
                        else if (value1[value6] <= value2)   // <- MUST-NOT-FIRE here
                            value5 = -1f;
                        value4[value6] = value5;
                    }

                    return value4;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0519 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0519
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
                    
                    
                    
                    if (value1 == 0f)   // <- MUST-FIRE here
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

        private const string Source0520 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0520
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
                    if (Name5(value5) < -104f)   // <- MUST-FIRE here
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

        private const string Source0521 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0521
            {
                internal static unsafe partial class Name2
                {
                    public const float Name3 = 3.1415927f;
                    public static float Name4(float value3, float value4) { return default!; }
                }
                public static unsafe partial class Name6
                {
            // BEGIN_CITED
                    public static float Name5(float value1, float value2)
                {
                    if (value2 > 0f)
                        return Name1(value1 / value2);
                    if (value2 < 0f)
                        return !float.IsNegative(value1) ? Name1(value1 / value2) + Name2.Name3 : Name1(value1 / value2) - Name2.Name3;
                    if (value1 > 0f)   // <- MUST-FIRE here
                        return Name2.Name3 / 2f;
                    if (value1 < 0f)
                        return -Name2.Name3 / 2f;
                    
                    return float.IsNegative(value2) ? Name2.Name4(Name2.Name3, value1) : value1;
                }
            // END_CITED
                    private static float Name1(float value5) { return default!; }
                }
            }

            """";

        private const string Source0522 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0522
            {
                internal static unsafe partial class Name2
                {
                    public const float Name3 = 3.1415927f;
                    public static float Name4(float value3, float value4) { return default!; }
                }
                public static unsafe partial class Name6
                {
            // BEGIN_CITED
                    public static float Name5(float value1, float value2)
                {
                    if (value2 > 0f)
                        return Name1(value1 / value2);
                    if (value2 < 0f)
                        return !float.IsNegative(value1) ? Name1(value1 / value2) + Name2.Name3 : Name1(value1 / value2) - Name2.Name3;
                    if (value1 > 0f)
                        return Name2.Name3 / 2f;
                    if (value1 < 0f)   // <- MUST-FIRE here
                        return -Name2.Name3 / 2f;
                    
                    return float.IsNegative(value2) ? Name2.Name4(Name2.Name3, value1) : value1;
                }
            // END_CITED
                    private static float Name1(float value5) { return default!; }
                }
            }

            """";

        private const string Source0523 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0523
            {
                public static unsafe partial class Name1
                {
                    public static float Name2(float value8) { return default!; }
                    public static float Name5(float value9) { return default!; }
                    public static float Name4(float value10) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                internal static float Name7(
                    float value1,
                    float value2,
                    float value3,
                    int value4,
                    float value5,
                    out bool value6)
                {
                    value6 = true;
                    if (value1 == 0f)   // <- MUST-FIRE here
                        return 0f;
                    if (value1 == 1f)
                        return 1f;
                    var value7 = Name1.Name2(Name3(value2 + value3) - Name3(value2) - Name3(value3) + value2 * Name1.Name4(value1) + value3 * Name1.Name5(-value1));
                    return value1 < (value2 + 1f) / (value2 + value3 + 2f)
                        ? value7 * Name6(value1, value2, value3, value4, value5, out value6) / value2
                        : 1f - value7 * Name6(1f - value1, value3, value2, value4, value5, out value6) / value3;
                }
            // END_CITED
                    public static float Name3(float value11) { return default!; }
                    private static float Name6(float value12, float value13, float value14, int value15, float value16, scoped out bool value17) { value17 = default!; return default!; }
                }
            }

            """";

        private const string Source0524 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0524
            {
                public static unsafe partial class Name1
                {
                    public static float Name2(float value8) { return default!; }
                    public static float Name5(float value9) { return default!; }
                    public static float Name4(float value10) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                internal static float Name7(
                    float value1,
                    float value2,
                    float value3,
                    int value4,
                    float value5,
                    out bool value6)
                {
                    value6 = true;
                    if (value1 == 0f)
                        return 0f;
                    if (value1 == 1f)   // <- MUST-FIRE here
                        return 1f;
                    var value7 = Name1.Name2(Name3(value2 + value3) - Name3(value2) - Name3(value3) + value2 * Name1.Name4(value1) + value3 * Name1.Name5(-value1));
                    return value1 < (value2 + 1f) / (value2 + value3 + 2f)
                        ? value7 * Name6(value1, value2, value3, value4, value5, out value6) / value2
                        : 1f - value7 * Name6(1f - value1, value3, value2, value4, value5, out value6) / value3;
                }
            // END_CITED
                    public static float Name3(float value11) { return default!; }
                    private static float Name6(float value12, float value13, float value14, int value15, float value16, scoped out bool value17) { value17 = default!; return default!; }
                }
            }

            """";

        private const string Source0525 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0525
            {
                public unsafe readonly partial record struct Name1
                {
                }
                public static unsafe partial class Name11
                {
            // BEGIN_CITED
                    public static float[] Name10(IReadOnlyList<Name1> value1)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    if (value1.Count <= 1)   // <- MUST-FIRE here
                        return [];
                    var value2 = new List<Name2>(value1.Count * (value1.Count - 1) / 2);
                    for (var value3 = 0; value3 < value1.Count; value3++)
                        for (var value4 = value3 + 1; value4 < value1.Count; value4++)
                            value2.Add(new Name2(value3, value4, Name3(value1[value3], value1[value4])));
                    
                    
                    var value5 = Name4.Name5(value1.Count, value2);
                    var value6 = new float[value5.Count];
                    for (var value7 = 0; value7 < value5.Count; value7++)
                        value6[value7] = value5[value7].Name6;
                    Name7.Name8(
                        value6,
                        Name7.Name9);
                    return value6;
                }
            // END_CITED
                    public static float Name3(Name1 value8, Name1 value9) { return default!; }
                }
                public unsafe readonly partial record struct Name2
                {
                    public Name2(int value10, int value11, float value12) { Name20 = value10; Name21 = value11; Name6 = value12; }
                    public int Name20 { get; init; }
                    public int Name21 { get; init; }
                    public float Name6 { get; init; }
                }
                public static unsafe partial class Name4
                {

                    internal static global::System.Collections.Generic.List<Name2> Name5(int value13, global::System.Collections.Generic.IReadOnlyList<Name2> value14)
                    {
                        var value15 = Name7.Name10(value13);
                        var value16 = new byte[value13];
                        var value17 = new global::System.Collections.Generic.List<Name2>();
                        var value18 = Name7.Name11(
                            value14,
                            (value19, value20) =>
                            {
                                if (value19.Name6 < value20.Name6)
                                    return -1;
                                if (value19.Name6 > value20.Name6)
                                    return 1;
                                if (value19.Name20 != value20.Name20)
                                    return value19.Name20.CompareTo(value20.Name20);
                                return value19.Name21.CompareTo(value20.Name21);
                            });
                        for (var value21 = 0; value21 < value18.Length; value21++)
                        {
                            var value22 = value18[value21];
                            var value23 = Name12(value15, value22.Name20);
                            var value24 = Name12(value15, value22.Name21);
                            if (value23 == value24)
                                continue;
                            if (value16[value23] < value16[value24])
                                value15[value23] = value24;
                            else if (value16[value23] > value16[value24])
                                value15[value24] = value23;
                            else
                            {
                                value15[value24] = value23;
                                value16[value23]++;
                            }

                            value17.Add(value22);
                        }

                        return value17;
                    }
                    private static int Name12(int[] value25, int value26)
                    {
                        while (value25[value26] != value26)
                        {
                            value25[value26] = value25[value25[value26]];
                            value26 = value25[value26];
                        }
                        return value26;
                    }
                }
                internal static unsafe partial class Name7
                {
                    public static int Name9(float value15, float value16) { return value15 < value16 ? -1 : value15 > value16 ? 1 : 0; }

                    public static int[] Name10(int value30)
                    {
                        var value31 = new int[value30];
                        for (var value32 = 0; value32 < value30; value32++)
                            value31[value32] = value32;
                        return value31;
                    }
                    public static TParam2[] Name11<TParam2>(global::System.Collections.Generic.IReadOnlyList<TParam2> value33, global::System.Comparison<TParam2> value34)
                    {
                        var value35 = new TParam2[value33.Count];
                        for (var value36 = 0; value36 < value33.Count; value36++)
                            value35[value36] = value33[value36];
                        Name8(value35, value34);
                        return value35;
                    }
                    public static void Name8<TParam1>(TParam1[] value17, global::System.Comparison<TParam1> value18)
                    {
                        if (value17.Length < 2)
                            return;
                        Name13(value17.AsSpan(), new TParam1[value17.Length].AsSpan(), value18);
                    }
                    internal static void Name13<TParam3>(global::System.Span<TParam3> value40, global::System.Span<TParam3> value41, global::System.Comparison<TParam3> value42)
                    {
                        if (value40.Length < 2)
                            return;
                        var value43 = 1;
                        while (true)
                        {
                            var value44 = 0;
                            while (value44 < value40.Length)
                            {
                                var value45 = value40.Length - value44;
                                var value46 = value43 < value45 ? value44 + value43 : value40.Length;
                                var value47 = value43 > int.MaxValue - value43 ? int.MaxValue : value43 + value43;
                                var value48 = value47 < value45 ? value44 + value47 : value40.Length;
                                var value49 = value44;
                                var value50 = value46;
                                var value51 = value44;
                                while (value49 < value46 && value50 < value48)
                                    value41[value51++] = value42(value40[value49], value40[value50]) <= 0
                                        ? value40[value49++]
                                        : value40[value50++];
                                while (value49 < value46)
                                    value41[value51++] = value40[value49++];
                                while (value50 < value48)
                                    value41[value51++] = value40[value50++];
                                for (var value52 = value44; value52 < value48; value52++)
                                    value40[value52] = value41[value52];
                                value44 = value48;
                            }

                            if (value43 >= value40.Length - value43)
                                return;
                            value43 += value43;
                        }
                    }
                }
            }

            """";

        private const string Source0526 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0526
            {
                public unsafe readonly partial struct Name1 : global::System.IEquatable<Name1>
                {
                    public float Name4 { get; }
                    public float Name5 { get; }
                    public bool Equals(Name1 value5) { return default!; }
                }
                internal static unsafe partial class Name2
                {
                    public static float Name3(float value6) { return default!; }
                    public static float Name6(float value7) { return default!; }
                }
                public static unsafe partial class Name8
                {
            // BEGIN_CITED
                    public static float Name7(Name1 value1)
                {
                    var value2 = Name2.Name3(value1.Name4);
                    var value3 = Name2.Name3(value1.Name5);
                    if (value2 < value3)
                        (value2, value3) = (value3, value2);
                    if (value2 == 0f)   // <- MUST-FIRE here
                        return 0f;
                    var value4 = value3 / value2;
                    return value2 * Name2.Name6(1f + value4 * value4);
                }
            // END_CITED
                }
            }

            """";

        private const string Source0527 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0527
            {
                internal static unsafe partial class Name6
                {
            // BEGIN_CITED
                
                public static int Name5(float value1)
                {
                    var value2 = Name1(value1);
                    var value3 = value2 & Name2;
                    if (value3 == 0u || value3 > Name3)   // <- MUST-FIRE here
                        return 0;
                    return (value2 & Name4) != 0u ? -1 : 1;
                }
            // END_CITED
                    public const uint Name4 = 2147483648U;
                    public const uint Name3 = 2139095040U;
                    public const uint Name2 = 2147483647U;
                    public static uint Name1(float value4) { return (uint)value4; }
                }
            }

            """";

        private const string Source0528 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0528
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                public static int Name1(uint value1)
                {
                    if (value1 == 0u)   // <- MUST-FIRE here
                        return 32;
                    var value2 = 0;
                    if ((value1 >> 16) == 0u)
                    {
                        value2 += 16;
                        value1 <<= 16;
                    }

                    if ((value1 >> 24) == 0u)
                    {
                        value2 += 8;
                        value1 <<= 8;
                    }

                    if ((value1 >> 28) == 0u)
                    {
                        value2 += 4;
                        value1 <<= 4;
                    }

                    if ((value1 >> 30) == 0u)
                    {
                        value2 += 2;
                        value1 <<= 2;
                    }

                    if ((value1 >> 31) == 0u)
                        value2 += 1;
                    return value2;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0529 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0529
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                public static int Name6(float value1)
                {
                    var value2 = Name1(value1) & Name2;
                    var value3 = (int)(value2 >> Name3);
                    if (value3 == 0xff)   // <- MUST-FIRE here
                        return int.MaxValue;
                    if (value3 != 0)
                        return value3 - Name4;
                    if (value2 == 0u)
                        return int.MinValue;
                    return 31 - Name5(value2) - 149;
                }
            // END_CITED
                    public const int Name3 = 23;
                    public const int Name4 = 127;
                    public const uint Name2 = 2147483647U;
                    public static uint Name1(float value4) => (uint)System.BitConverter.SingleToInt32Bits(value4);
                    public static int Name5(uint value5)
                    {
                        if (value5 == 0u)
                            return 32;
                        var value6 = 0;
                        if ((value5 >> 16) == 0u)
                        {
                            value6 += 16;
                            value5 <<= 16;
                        }

                        if ((value5 >> 24) == 0u)
                        {
                            value6 += 8;
                            value5 <<= 8;
                        }

                        if ((value5 >> 28) == 0u)
                        {
                            value6 += 4;
                            value5 <<= 4;
                        }

                        if ((value5 >> 30) == 0u)
                        {
                            value6 += 2;
                            value5 <<= 2;
                        }

                        if ((value5 >> 31) == 0u)
                            value6 += 1;
                        return value6;
                    }
                }
            }

            """";

        private const string Source0530 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0530
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                public static int Name6(float value1)
                {
                    var value2 = Name1(value1) & Name2;
                    var value3 = (int)(value2 >> Name3);
                    if (value3 == 0xff)
                        return int.MaxValue;
                    if (value3 != 0)
                        return value3 - Name4;
                    if (value2 == 0u)   // <- MUST-FIRE here
                        return int.MinValue;
                    return 31 - Name5(value2) - 149;
                }
            // END_CITED
                    public const int Name3 = 23;
                    public const int Name4 = 127;
                    public const uint Name2 = 2147483647U;
                    public static uint Name1(float value4) => (uint)System.BitConverter.SingleToInt32Bits(value4);
                    public static int Name5(uint value5) { return default!; }
                }
            }

            """";

        private const string Source0531 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0531
            {
                internal static unsafe partial class Name6
                {
            // BEGIN_CITED
                
                public static int Name5(double value1)
                {
                    var value2 = Name1(value1);
                    var value3 = value2 & Name2;
                    if (value3 == 0ul || value3 > Name3)   // <- MUST-FIRE here
                        return 0;
                    return (value2 & Name4) != 0ul ? -1 : 1;
                }
            // END_CITED
                    public const ulong Name4 = 9223372036854775808UL;
                    public const ulong Name3 = 9218868437227405312UL;
                    public const ulong Name2 = 9223372036854775807UL;
                    public static ulong Name1(double value4) { return (ulong)value4; }
                }
            }

            """";

        private const string Source0532 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0532
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                public static int Name1(ulong value1)
                {
                    if (value1 == 0ul)   // <- MUST-FIRE here
                        return 64;
                    var value2 = 0;
                    if ((value1 >> 32) == 0ul)
                    {
                        value2 += 32;
                        value1 <<= 32;
                    }

                    if ((value1 >> 48) == 0ul)
                    {
                        value2 += 16;
                        value1 <<= 16;
                    }

                    if ((value1 >> 56) == 0ul)
                    {
                        value2 += 8;
                        value1 <<= 8;
                    }

                    if ((value1 >> 60) == 0ul)
                    {
                        value2 += 4;
                        value1 <<= 4;
                    }

                    if ((value1 >> 62) == 0ul)
                    {
                        value2 += 2;
                        value1 <<= 2;
                    }

                    if ((value1 >> 63) == 0ul)
                        value2 += 1;
                    return value2;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0533 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0533
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                public static int Name6(double value1)
                {
                    var value2 = Name1(value1) & Name2;
                    var value3 = (int)(value2 >> Name3);
                    if (value3 == 0x7ff)   // <- MUST-FIRE here
                        return int.MaxValue;
                    if (value3 != 0)
                        return value3 - Name4;
                    if (value2 == 0ul)
                        return int.MinValue;
                    return 63 - Name5(value2) - 1074;
                }
            // END_CITED
                    public const int Name3 = 52;
                    public const int Name4 = 1023;
                    public const ulong Name2 = 9223372036854775807UL;
                    public static ulong Name1(double value4) { return default!; }
                    public static int Name5(ulong value5) { return default!; }
                }
            }

            """";

        private const string Source0534 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0534
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                public static int Name6(double value1)
                {
                    var value2 = Name1(value1) & Name2;
                    var value3 = (int)(value2 >> Name3);
                    if (value3 == 0x7ff)
                        return int.MaxValue;
                    if (value3 != 0)
                        return value3 - Name4;
                    if (value2 == 0ul)   // <- MUST-FIRE here
                        return int.MinValue;
                    return 63 - Name5(value2) - 1074;
                }
            // END_CITED
                    public const int Name3 = 52;
                    public const int Name4 = 1023;
                    public const ulong Name2 = 9223372036854775807UL;
                    public static ulong Name1(double value4) => (ulong)System.BitConverter.DoubleToInt64Bits(value4);
                    public static int Name5(ulong value5) { return default!; }
                }
            }

            """";

        private const string Source0535 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0535
            {
                internal static unsafe partial class Name1
                {
                    public const ulong Name21 = 0x7ff0_0000_0000_0000ul;
                    public const ulong Name22 = 0x7fff_ffff_ffff_fffful;
                    public const ulong Name23 = 0x7ff8_0000_0000_0000ul;
                    public static ulong Name20(double value11) => (ulong)System.BitConverter.DoubleToInt64Bits(value11);
                    public static double Name24(ulong value12) => System.BitConverter.Int64BitsToDouble((long)value12);
                    public static bool Name2(double value3) => (Name20(value3) & Name22) > Name21;
                    public static double Name8(double value4) => Name24(Name20(value4) & Name22);
                }
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                    public static double Name13(double value1)
                {
                    if (Name1.Name2(value1))
                        return Name3.Name4();
                    var value2 = Name3.Name5(value1) & 0x7fffffff;
                    if (value2 >= 0x7ff00000)
                        return Name3.Name6();
                    if (value2 < 0x3c800000)   // <- MUST-FIRE here
                        return 1.0;
                    if (value2 < 0x40360000)
                        return Name7(Name1.Name8(value1));
                    if (value2 < 0x40862E42)
                        return 0.5 * Name9.Name10(Name1.Name8(value1));
                    if (Name11(value2, value1))
                        return Name12(Name1.Name8(value1));
                    return Name3.Name6();
                }
            // END_CITED
                    private static bool Name11(int value5, double value6) { return default!; }
                    private static double Name12(double value7) { return default!; }
                    private static double Name7(double value8) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    public static int Name5(double value9) => (int)(Name1.Name20(value9) >> 32);
                    public static double Name4() => Name1.Name24(Name1.Name23);
                    public static double Name6() => Name1.Name24(Name1.Name21);
                }
                internal static unsafe partial class Name9
                {
                    public static double Name10(double value10) { return default!; }
                }
            }

            """";

        private const string Source0536 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0536
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                private static int Name1(int value1, uint value2)
                {
                    if (value1 >= 0x43400000)   // <- MUST-FIRE here
                        return 2;
                    if (value1 < 0x3ff00000)
                        return 0;
                    var value3 = (value1 >> 20) - 0x3ff;
                    if (value3 > 20)
                    {
                        var value4 = value2 >> (52 - value3);
                        if ((value4 << (52 - value3)) == value2)
                            return 2 - (int)(value4 & 1u);
                    }
                    else if (value2 == 0u)
                    {
                        var value5 = value1 >> (20 - value3);
                        if ((value5 << (20 - value3)) == value1)
                            return 2 - (value5 & 1);
                    }

                    return 0;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0537 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0537
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                private static int Name1(int value1, uint value2)
                {
                    if (value1 >= 0x43400000)
                        return 2;
                    if (value1 < 0x3ff00000)   // <- MUST-FIRE here
                        return 0;
                    var value3 = (value1 >> 20) - 0x3ff;
                    if (value3 > 20)
                    {
                        var value4 = value2 >> (52 - value3);
                        if ((value4 << (52 - value3)) == value2)
                            return 2 - (int)(value4 & 1u);
                    }
                    else if (value2 == 0u)
                    {
                        var value5 = value1 >> (20 - value3);
                        if ((value5 << (20 - value3)) == value1)
                            return 2 - (value5 & 1);
                    }

                    return 0;
                }
            // END_CITED
                }
            }

            """";

        private const string Source0538 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0538
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value16) { return default!; }
                    public static uint Name3(double value17) { return default!; }
                    public static double Name6() { return default!; }
                    public static double Name10() { return default!; }
                    public static double Name8(double value18) { return default!; }
                }
                internal static unsafe partial class Name15
                {
            // BEGIN_CITED
                    public static double Name14(double value1, double value2)
                {
                    var value3 = Name1.Name2(value1);
                    var value4 = Name1.Name3(value1);
                    var value5 = Name1.Name2(value2);
                    var value6 = Name1.Name3(value2);
                    var value7 = value3 & 0x7fffffff;
                    var value8 = value5 & 0x7fffffff;
                    if ((value8 | (int)value6) == 0)   // <- MUST-FIRE here
                        return 1.0;
                    if (Name4.Name5(value1) || Name4.Name5(value2))
                        return Name1.Name6();
                    var value9 = value3 < 0 ? Name7(value8, value6) : 0;
                    if (value6 == 0u)
                    {
                        if (value8 == 0x7ff00000)
                        {
                            if (((value7 - 0x3ff00000) | (int)value4) == 0)
                                return Name1.Name6();
                            if (value7 >= 0x3ff00000)
                                return value5 >= 0 ? value2 : 0.0;
                            return value5 < 0 ? -value2 : 0.0;
                        }

                        if (value8 == 0x3ff00000)
                            return value5 < 0 ? 1.0 / value1 : value1;
                        if (value5 == 0x40000000)
                            return value1 * value1;
                        if (value5 == 0x3fe00000 && value3 >= 0)
                            return Name1.Name8(value1);
                    }

                    var value10 = Name4.Name9(value1);
                    if (value4 == 0u && (value7 == 0x7ff00000 || value7 == 0 || value7 == 0x3ff00000))
                    {
                        var value11 = value10;
                        if (value5 < 0)
                            value11 = 1.0 / value11;
                        if (value3 < 0)
                        {
                            if (((value7 - 0x3ff00000) | value9) == 0)
                                return Name1.Name6();
                            if (value9 == 1)
                                value11 = -value11;
                        }

                        return value11;
                    }

                    var value12 = (value3 >> 31) + 1;
                    if ((value12 | value9) == 0)
                        return Name1.Name6();
                    var value13 = 1.0;
                    if ((value12 | (value9 - 1)) == 0)
                        value13 = -1.0;
                    double value14;
                    double value15;
                    if (value8 > 0x41e00000)
                    {
                        if (value8 > 0x43f00000)
                        {
                            if (value7 <= 0x3fefffff)
                                return value5 < 0 ? Name1.Name10() : 0.0;
                            if (value7 >= 0x3ff00000)
                                return value5 > 0 ? Name1.Name10() : 0.0;
                        }

                        if (value7 < 0x3fefffff)
                            return value5 < 0 ? value13 * Name1.Name10() : value13 * 0.0;
                        if (value7 > 0x3ff00000)
                            return value5 > 0 ? value13 * Name1.Name10() : value13 * 0.0;
                        Name11(value10, out value14, out value15);
                    }
                    else
                    {
                        Name12(value10, value7, out value14, out value15);
                    }

                    return Name13(value2, value14, value15, value13);
                }
            // END_CITED
                    private static int Name7(int value19, uint value20) { return default!; }
                    private static void Name11(double value21, scoped out double value22, scoped out double value23) { value22 = default!; value23 = default!; }
                    private static void Name12(double value24, int value25, scoped out double value26, scoped out double value27) { value26 = default!; value27 = default!; }
                    private static double Name13(double value28, double value29, double value30, double value31) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static bool Name5(double value32) { return default!; }
                    public static double Name9(double value33) { return default!; }
                }
            }

            """";

        private const string Source0539 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0539
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value16) { return default!; }
                    public static uint Name3(double value17) { return default!; }
                    public static double Name6() { return default!; }
                    public static double Name10() { return default!; }
                    public static double Name8(double value18) { return default!; }
                }
                internal static unsafe partial class Name15
                {
            // BEGIN_CITED
                    public static double Name14(double value1, double value2)
                {
                    var value3 = Name1.Name2(value1);
                    var value4 = Name1.Name3(value1);
                    var value5 = Name1.Name2(value2);
                    var value6 = Name1.Name3(value2);
                    var value7 = value3 & 0x7fffffff;
                    var value8 = value5 & 0x7fffffff;
                    if ((value8 | (int)value6) == 0)
                        return 1.0;
                    if (Name4.Name5(value1) || Name4.Name5(value2))
                        return Name1.Name6();
                    var value9 = value3 < 0 ? Name7(value8, value6) : 0;
                    if (value6 == 0u)
                    {
                        if (value8 == 0x7ff00000)
                        {
                            if (((value7 - 0x3ff00000) | (int)value4) == 0)
                                return Name1.Name6();
                            if (value7 >= 0x3ff00000)
                                return value5 >= 0 ? value2 : 0.0;
                            return value5 < 0 ? -value2 : 0.0;
                        }

                        if (value8 == 0x3ff00000)
                            return value5 < 0 ? 1.0 / value1 : value1;
                        if (value5 == 0x40000000)
                            return value1 * value1;
                        if (value5 == 0x3fe00000 && value3 >= 0)
                            return Name1.Name8(value1);
                    }

                    var value10 = Name4.Name9(value1);
                    if (value4 == 0u && (value7 == 0x7ff00000 || value7 == 0 || value7 == 0x3ff00000))
                    {
                        var value11 = value10;
                        if (value5 < 0)
                            value11 = 1.0 / value11;
                        if (value3 < 0)
                        {
                            if (((value7 - 0x3ff00000) | value9) == 0)
                                return Name1.Name6();
                            if (value9 == 1)
                                value11 = -value11;
                        }

                        return value11;
                    }

                    var value12 = (value3 >> 31) + 1;
                    if ((value12 | value9) == 0)
                        return Name1.Name6();
                    var value13 = 1.0;
                    if ((value12 | (value9 - 1)) == 0)   // <- MUST-NOT-FIRE here
                        value13 = -1.0;
                    double value14;
                    double value15;
                    if (value8 > 0x41e00000)
                    {
                        if (value8 > 0x43f00000)
                        {
                            if (value7 <= 0x3fefffff)
                                return value5 < 0 ? Name1.Name10() : 0.0;
                            if (value7 >= 0x3ff00000)
                                return value5 > 0 ? Name1.Name10() : 0.0;
                        }

                        if (value7 < 0x3fefffff)
                            return value5 < 0 ? value13 * Name1.Name10() : value13 * 0.0;
                        if (value7 > 0x3ff00000)
                            return value5 > 0 ? value13 * Name1.Name10() : value13 * 0.0;
                        Name11(value10, out value14, out value15);
                    }
                    else
                    {
                        Name12(value10, value7, out value14, out value15);
                    }

                    return Name13(value2, value14, value15, value13);
                }
            // END_CITED
                    private static int Name7(int value19, uint value20) { return default!; }
                    private static void Name11(double value21, scoped out double value22, scoped out double value23) { value22 = default!; value23 = default!; }
                    private static void Name12(double value24, int value25, scoped out double value26, scoped out double value27) { value26 = default!; value27 = default!; }
                    private static double Name13(double value28, double value29, double value30, double value31) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public static bool Name5(double value32) { return default!; }
                    public static double Name9(double value33) { return default!; }
                }
            }

            """";

        [Fact(DisplayName = "CC-0490")]
        public Task CC0490Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0490",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0490);

        [Fact(DisplayName = "CC-0491")]
        public Task CC0491Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0491",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0491);

        [Fact(DisplayName = "CC-0492")]
        public Task CC0492Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0492",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0492);

        [Fact(DisplayName = "CC-0493")]
        public Task CC0493Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0493",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0493);

        [Fact(DisplayName = "CC-0494")]
        public Task CC0494Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0494",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0494);

        [Fact(DisplayName = "CC-0495")]
        public Task CC0495Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0495",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0495);

        [Fact(DisplayName = "CC-0496")]
        public Task CC0496Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0496",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0496);

        [Fact(DisplayName = "CC-0497")]
        public Task CC0497Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0497",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0497);

        [Fact(DisplayName = "CC-0498")]
        public Task CC0498Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0498",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0498);

        [Fact(DisplayName = "CC-0499")]
        public Task CC0499Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0499",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0499);

        [Fact(DisplayName = "CC-0500")]
        public Task CC0500Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0500",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0500);

        [Fact(DisplayName = "CC-0501")]
        public Task CC0501Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0501",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0501);

        [Fact(DisplayName = "CC-0502")]
        public Task CC0502Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0502",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0502);

        [Fact(DisplayName = "CC-0503")]
        public Task CC0503Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0503",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0503);

        [Fact(DisplayName = "CC-0504")]
        public Task CC0504Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0504",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0504);

        [Fact(DisplayName = "CC-0505")]
        public Task CC0505Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0505",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source0505);

        [Fact(DisplayName = "CC-0506")]
        public Task CC0506Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0506",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0506);

        [Fact(DisplayName = "CC-0507")]
        public Task CC0507Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0507",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0507);

        [Fact(DisplayName = "CC-0508")]
        public Task CC0508Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0508",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0508);

        [Fact(DisplayName = "CC-0509")]
        public Task CC0509Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0509",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0509);

        [Fact(DisplayName = "CC-0510")]
        public Task CC0510Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0510",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0510);

        [Fact(DisplayName = "CC-0511")]
        public Task CC0511Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0511",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0511);

        [Fact(DisplayName = "CC-0512")]
        public Task CC0512Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0512",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0512);

        // Overwatch 21 Dec: without the guard the fallback loop (index <= k, int) never ends at k = int.MaxValue (carried generic callers/callees).
        [Fact(DisplayName = "CC-0513")]
        public Task CC0513Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0513",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0513);

        [Fact(DisplayName = "CC-0514")]
        public Task CC0514Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0514",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0514);

        [Fact(DisplayName = "CC-0515")]
        public Task CC0515Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0515",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0515);

        [Fact(DisplayName = "CC-0516")]
        public Task CC0516Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0516",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0516);

        [Fact(DisplayName = "CC-0517")]
        public Task CC0517Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0517",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0517);

        [Fact(DisplayName = "CC-0518")]
        public Task CC0518Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0518",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0518);

        [Fact(DisplayName = "CC-0519")]
        public Task CC0519Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0519",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0519);

        [Fact(DisplayName = "CC-0520")]
        public Task CC0520Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0520",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0520);

        [Fact(DisplayName = "CC-0521")]
        public Task CC0521Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0521",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0521);

        [Fact(DisplayName = "CC-0522")]
        public Task CC0522Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0522",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0522);

        [Fact(DisplayName = "CC-0523")]
        public Task CC0523Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0523",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0523);

        [Fact(DisplayName = "CC-0524")]
        public Task CC0524Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0524",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0524);

        // 22 Dec 2026, moved to 0.1.2. With `value1.Count <= 1` the pair loops add nothing to value2, but the call
        // `Name4.Name5(value1.Count, value2)` returns a list whose count the proof does not know. So the loop
        // `for (value7 < value5.Count) value6[value7] = value5[value7].Name6;` stays reachable, and its array element write can
        // never be quiet: the forward run returns null there (MethodFacts.RunForward, rejected by BlockCanEverBeQuiet). Which
        // block it rejects is by reading, not shown by a run. Needed: a return-count summary for Name5 saying its result's Count
        // is at most value14.Count (it only adds elements of value18, a copy of value14, each at most once, to a new list), so
        // that an empty value2 gives an empty value5, value6 is `new float[0]` and Name8 returns on `Length < 2`.
        [Fact(DisplayName = "CC-0525")]
        public Task CC0525Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0525",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0525);

        [Fact(DisplayName = "CC-0526")]
        public Task CC0526Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0526",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0526);

        [Fact(DisplayName = "CC-0527")]
        public Task CC0527Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0527",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0527);

        [Fact(DisplayName = "CC-0528")]
        public Task CC0528Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0528",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0528);

        [Fact(DisplayName = "CC-0529")]
        public Task CC0529Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 21 Dec 2026 (b8): the stub `return default!` was a value (0) the code below was judged on, and a right shift by a known count now keeps it, so the case carried

                "CC-0529",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0529);

        [Fact(DisplayName = "CC-0530")]
        public Task CC0530Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0530",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0530);

        [Fact(DisplayName = "CC-0531")]
        public Task CC0531Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0531",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0531);

        [Fact(DisplayName = "CC-0532")]
        public Task CC0532Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0532",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0532);

        [Fact(DisplayName = "CC-0533")]
        public Task CC0533Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0533",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0533);

        [Fact(DisplayName = "CC-0534")]
        public Task CC0534Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0534",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0534);

        [Fact(DisplayName = "CC-0535")]
        public Task CC0535Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0535",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0535);

        [Fact(DisplayName = "CC-0536")]
        public Task CC0536Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0536",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0536);

        [Fact(DisplayName = "CC-0537")]
        public Task CC0537Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0537",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0537);

        [Fact(DisplayName = "CC-0538")]
        public Task CC0538Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0538",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0538);

        [Fact(DisplayName = "CC-0539")]
        public Task CC0539Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0539",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0539);
    }
}
