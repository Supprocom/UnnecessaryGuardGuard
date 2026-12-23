using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch13Tests
    {
        private const string Source0540 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0540
            {
                internal static unsafe partial class Name1
                {
                    public const ulong Name20 = 0x7fff_ffff_ffff_fffful;
                    public static ulong Name21(double value6) => (ulong)System.BitConverter.DoubleToInt64Bits(value6);
                    public static double Name22(ulong value7) => System.BitConverter.Int64BitsToDouble((long)value7);
                    public static double Name2(double value3) => Name22(Name21(value3) & Name20);
                    public static double Name4(double value4) { return default!; }
                    public static double Name5(double value5) { return default!; }
                }
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                private static double Name6(double value1)
                {
                    if (Name1.Name2(value1) <= 0.34657359027997264d)   // <- MUST-FIRE here
                        return 0d;
                    var value2 = Name3 * value1;
                    return value1 >= 0d ? Name1.Name4(value2 + 0.5d) : Name1.Name5(value2 - 0.5d);
                }
            // END_CITED
                    internal const double Name3 = 1.4426950408889634d;
                }
            }

            """";

        private const string Source0541 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0541
            {
                internal static unsafe partial class Name1
                {
                    public static bool Name2(double value5) { return default!; }
                    public static double Name9(double value6, int value7) { return default!; }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                    public static double Name11(double value1)
                {
                    if (Name1.Name2(value1))
                        return Name3.Name4();
                    if (value1 > 709.782712893383973096d)
                        return Name3.Name5();
                    if (value1 < -745.13321910194110842d)   // <- MUST-FIRE here
                        return 0d;
                    var value2 = Name6(value1);
                    var value3 = value1 - value2 * Name7;
                    var value4 = value2 * Name8;
                    return Name1.Name9(Name10(value3, value4), (int)value2);
                }
            // END_CITED
                    internal const double Name7 = 0.6931471803691238d;
                    internal const double Name8 = 1.9082149292705877E-10d;
                    internal static double Name10(double value8, double value9) { return default!; }
                    private static double Name6(double value10) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    public static double Name4() { return default!; }
                    public static double Name5() { return default!; }
                }
            }

            """";

        private const string Source0542 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0542
            {
                internal static unsafe partial class Name1
                {
                    public static bool Name2(double value6) { return default!; }
                    public static double Name6(double value7) { return default!; }
                    public static double Name8(double value8, int value9) { return default!; }
                }
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                    public static double Name10(double value1)
                {
                    if (Name1.Name2(value1))
                        return Name3.Name4();
                    if (value1 >= 1024d)
                        return Name3.Name5();
                    if (value1 < -1075d)   // <- MUST-FIRE here
                        return 0d;
                    
                    var value2 = Name1.Name6(value1 + 0.5d);
                    var value3 = value1 - value2;
                    var value4 = value3 * 0.69314718055994528622676398299518041312694549560546875d;
                    var value5 = Name7(value3, 0.69314718055994528622676398299518041312694549560546875d, value4)
                               + value3 * 0.0000000000000000231904681384629961548730545043945312500d;
                    return Name1.Name8(Name9(value4, -value5), (int)value2);
                }
            // END_CITED
                    internal static double Name7(double value10, double value11, double value12) { return default!; }
                    internal static double Name9(double value13, double value14) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    public static double Name4() { return default!; }
                    public static double Name5() { return default!; }
                }
            }

            """";

        private const string Source0543 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0543
            {
                internal static unsafe partial class Name1
                {
                    public static bool Name2(double value15) { return default!; }
                    public static double Name6(double value16) { return default!; }
                    public static double Name10(double value17, int value18) { return default!; }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                    public static double Name11(double value1)
                {
                    if (Name1.Name2(value1))
                        return Name3.Name4();
                    if (value1 > 709.782712893383973096d)
                        return Name3.Name5();
                    if (value1 < -38.816242111356935d)   // <- MUST-FIRE here
                        return -1d;
                    if (Name1.Name6(value1) < 5.5511151231257827e-17d)
                        return value1;
                    var value2 = Name7(value1);
                    var value3 = (int)value2;
                    var value4 = value1;
                    var value5 = 0d;
                    if (value3 != 0)
                    {
                        var value6 = value1 - value2 * Name8;
                        var value7 = value2 * Name9;
                        value4 = value6 - value7;
                        value5 = (value6 - value4) - value7;
                    }

                    var value8 = 0.5d * value4;
                    var value9 = value4 * value8;
                    var value10 = 1d + value9 * (-3.33333333333331316428e-02d + value9 * (1.58730158725481460165e-03d + value9 * (-7.93650757867487942473e-05d
                        + value9 * (4.00821782732936239552e-06d + value9 * -2.01099218183624371326e-07d))));
                    var value11 = 3d - value10 * value8;
                    var value12 = value9 * ((value10 - value11) / (6d - value4 * value11));
                    if (value3 == 0)
                        return value4 - (value4 * value12 - value9);
                    value12 = (value4 * (value12 - value5) - value5) - value9;
                    if (value3 == -1)
                        return 0.5d * (value4 - value12) - 0.5d;
                    if (value3 == 1)
                        return value4 < -0.25d ? -2d * (value12 - (value4 + 0.5d)) : 1d + 2d * (value4 - value12);
                    if (value3 <= -2 || value3 > 56)
                        return Name1.Name10(1d - (value12 - value4), value3) - 1d;
                    if (value3 < 20)
                    {
                        var value13 = 1d - Name1.Name10(1d, -value3);
                        return Name1.Name10(value13 - (value12 - value4), value3);
                    }

                    var value14 = (value4 - (value12 + Name1.Name10(1d, -value3))) + 1d;
                    return Name1.Name10(value14, value3);
                }
            // END_CITED
                    internal const double Name8 = 0.6931471803691238d;
                    internal const double Name9 = 1.9082149292705877E-10d;
                    private static double Name7(double value19) { return default!; }
                }
                internal static unsafe partial class Name3
                {
                    public static double Name4() { return default!; }
                    public static double Name5() { return default!; }
                }
            }

            """";

        private const string Source0544 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0544
            {
                internal static unsafe partial class Name1
                {
                    public static bool Name2(double value14) { return default!; }
                    public static bool Name6(double value15) { return default!; }
                    public static double Name8(double value16) { return default!; }
                    public static int Name9(double value17) { return default!; }
                    public static double Name10(double value18, int value19) { return default!; }
                }
                internal static unsafe partial class Name14
                {
            // BEGIN_CITED
                    public static double Name13(double value1)
                {
                    if (Name1.Name2(value1) || value1 < -1d)
                        return Name3.Name4();
                    if (value1 == -1d)
                        return Name3.Name5();
                    if (Name1.Name6(value1))
                        return Name3.Name7();
                    var value2 = Name1.Name8(value1);
                    if (value2 < 1.862645149230957e-09d)
                        return value2 < 5.5511151231257827e-17d ? value1 : value1 - value1 * value1 * 0.5d;
                    var value3 = 0;
                    var value4 = value1;
                    var value5 = 0d;
                    var value6 = false;
                    if (value1 > 0.41421356237309503d || value1 <= -0.29289321881345254d)
                    {
                        
                        value6 = true;
                        double value7;
                        if (value1 < 9007199254740992d)
                        {
                            value7 = 1d + value1;
                            value3 = Name1.Name9(value7);
                            value5 = value3 > 0 ? 1d - (value7 - value1) : value1 - (value7 - 1d);
                            value5 /= value7;
                        }
                        else
                        {
                            value7 = value1;
                            value3 = Name1.Name9(value7);
                        }

                        var value8 = Name1.Name10(value7, -value3);
                        if (value8 >= 1.4142135623730951d)
                        {
                            value8 *= 0.5d;
                            value3++;
                        }

                        value4 = value8 - 1d;
                    }

                    var value9 = 0.5d * value4 * value4;
                    if (value6 && Name1.Name8(value4) < 9.5367431640625e-07d)
                    {
                        if (value4 == 0d)
                        {
                            if (value3 == 0)   // <- MUST-FIRE here
                                return 0d;
                            value5 += value3 * Name11;
                            return value3 * Name12 + value5;
                        }

                        var value10 = value9 * (1d - 0.66666666666666666d * value4);
                        if (value3 == 0)
                            return value4 - value10;
                        return value3 * Name12 - ((value10 - (value3 * Name11 + value5)) - value4);
                    }

                    var value11 = value4 / (2d + value4);
                    var value12 = value11 * value11;
                    var value13 = value12 * (6.666666666666735130e-01d + value12 * (3.999999999940941908e-01d + value12 * (2.857142874366239149e-01d + value12 * (2.222219843214978396e-01d
                        + value12 * (1.818357216161805012e-01d + value12 * (1.531383769920937332e-01d + value12 * 1.479819860511658591e-01d))))));
                    if (value3 == 0)
                        return value4 - (value9 - value11 * (value9 + value13));
                    return value3 * Name12 - ((value9 - (value11 * (value9 + value13) + (value3 * Name11 + value5))) - value4);
                }
            // END_CITED
                    internal const double Name12 = 0.6931471803691238d;
                    internal const double Name11 = 1.9082149292705877E-10d;
                }
                internal static unsafe partial class Name3
                {
                    public static double Name4() { return default!; }
                    public static double Name7() { return default!; }
                    public static double Name5() { return default!; }
                }
            }

            """";

        private const string Source0545 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0545
            {
                internal static unsafe partial class Name1
                {
                    public static ulong Name20(double value12) => (ulong)System.BitConverter.DoubleToInt64Bits(value12);
                    public static int Name2(double value9) => (int)(Name20(value9) >> 32);
                    public static double Name10(int value10, uint value11) { return default!; }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                    internal static double Name11(double value1, double value2)
                {
                    var value3 = Name1.Name2(value1) & 0x7fffffff;
                    if (value3 < 0x3e400000)   // <- MUST-FIRE here
                        return 1.0;
                    var value4 = value1 * value1;
                    var value5 = value4 * (Name3 + value4 * (Name4 + value4 * (Name5 + value4 * (Name6 + value4 * (Name7 + value4 * Name8)))));
                    if (value3 < 0x3FD33333)
                        return 1.0 - (Name9 * value4 - (value4 * value5 - value1 * value2));
                    double value6;
                    if (value3 > 0x3fe90000)
                        value6 = 0.28125;
                    else
                        value6 = Name1.Name10(value3 - 0x00200000, 0u);
                    var value7 = Name9 * value4 - value6;
                    var value8 = 1.0 - value6;
                    return value8 - (value7 - (value4 * value5 - value1 * value2));
                }
            // END_CITED
                    private const double Name9 = 0.5d;
                    private const double Name3 = 0.0416666666666666d;
                    private const double Name4 = -0.001388888888887411d;
                    private const double Name5 = 2.480158728947673E-05d;
                    private const double Name6 = -2.7557314351390663E-07d;
                    private const double Name7 = 2.087572321298175E-09d;
                    private const double Name8 = -1.1359647557788195E-11d;
                }
            }

            """";

        private const string Source0546 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0546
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
                    if (value15 < 0)   // <- MUST-FIRE here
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
                            if (value17 == 0)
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
            // 20 Dec 2026 (Overwatch ruling, b8): the one caller, carried in from the real code (carried generic callers/callees): e0 = (ix >> 20) - 1046 with ix >= 0x413921fc.
            internal static int Name10(int value40, out double value41, out double value42)
            {
                value41 = 0;
                value42 = 0;
                int value43 = 0;
                if (value40 >= 0x413921fc)
                {
                    value43 = Name9.Name8(1.0, 2.0, 3.0, 3, (value40 >> 20) - 1046, out value41, out value42);
                }

                return value43;
            }
                }
            }

            """";

        private const string Source0547 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0547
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
                        else if (value22 >= 0.5)   // <- MUST-NOT-FIRE here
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
                            if (value17 == 0)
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

        private const string Source0548 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0548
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

                        if (value24 > 0)   // <- MUST-NOT-FIRE here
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
                            if (value17 == 0)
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

        private const string Source0549 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0549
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
                                    if (value17 != 0)   // <- MUST-NOT-FIRE here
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
                            if (value17 == 0)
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

        private const string Source0550 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0550
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value21) { return (int)value21; }
                    public static uint Name14(double value22) { return (uint)value22; }
                    public static double Name13(int value23, uint value24) { return value23 + value24; }
                }
                internal static unsafe partial class Name18
                {
            // BEGIN_CITED
                
                internal static int Name17(double value1, out double value2, out double value3)
                {
                    var value4 = Name1.Name2(value1);
                    var value5 = value4 & 0x7fffffff;
                    double value6;
                    double value7;
                    double value8;
                    if (value5 < 0x4002d97c)   // <- MUST-FIRE here
                    {
                        if (value4 > 0)
                        {
                            value6 = value1 - Name3;
                            if (value5 != 0x3ff921fb)
                            {
                                value7 = value6 - Name4;
                                value8 = (value6 - value7) - Name4;
                            }
                            else
                            {
                                value6 -= Name5;
                                value7 = value6 - Name6;
                                value8 = (value6 - value7) - Name6;
                            }

                            value2 = value7;
                            value3 = value8;
                            return 1;
                        }

                        value6 = value1 + Name3;
                        if (value5 != 0x3ff921fb)
                        {
                            value7 = value6 + Name4;
                            value8 = (value6 - value7) + Name4;
                        }
                        else
                        {
                            value6 += Name5;
                            value7 = value6 + Name6;
                            value8 = (value6 - value7) + Name6;
                        }

                        value2 = value7;
                        value3 = value8;
                        return -1;
                    }

                    if (value5 <= 0x413921fb)
                    {
                        var value9 = Name7.Name8(value1);
                        var value10 = (int)(value9 * Name9 + Name10);
                        var value11 = (double)value10;
                        var value12 = value9 - value11 * Name3;
                        var value13 = value11 * Name4;
                        var value14 = value5 >> 20;
                        value7 = value12 - value13;
                        var value15 = value14 - ((Name1.Name2(value7) >> 20) & 0x7ff);
                        if (value15 > 16)
                        {
                            value9 = value12;
                            value13 = value11 * Name5;
                            value12 = value9 - value13;
                            value13 = value11 * Name6 - ((value9 - value12) - value13);
                            value7 = value12 - value13;
                            value15 = value14 - ((Name1.Name2(value7) >> 20) & 0x7ff);
                            if (value15 > 49)
                            {
                                value9 = value12;
                                value13 = value11 * Name11;
                                value12 = value9 - value13;
                                value13 = value11 * Name12 - ((value9 - value12) - value13);
                                value7 = value12 - value13;
                            }
                        }

                        value8 = (value12 - value7) - value13;
                        if (value4 < 0)
                        {
                            value2 = -value7;
                            value3 = -value8;
                            return -value10;
                        }

                        value2 = value7;
                        value3 = value8;
                        return value10;
                    }

                    
                    var value16 = (value5 >> 20) - 1046;
                    value6 = Name1.Name13(value5 - (value16 << 20), Name1.Name14(value1));
                    var value17 = (int)value6;
                    value6 = (value6 - value17) * Name15;
                    var value18 = (int)value6;
                    value6 = (value6 - value18) * Name15;
                    var value19 = 3;
                    if (value6 == 0.0)
                    {
                        value19 = value18 == 0 ? 1 : 2;
                    }

                    var value20 = Name16(value17, value18, value6, value19, value16, out value7, out value8);
                    if (value4 < 0)
                    {
                        value2 = -value7;
                        value3 = -value8;
                        return -value20;
                    }

                    value2 = value7;
                    value3 = value8;
                    return value20;
                }
            // END_CITED
                    private const double Name10 = 0.5d;
                    private const double Name9 = 0.6366197723675814d;
                    private const double Name3 = 1.5707963267341256d;
                    private const double Name4 = 6.077100506506192E-11d;
                    private const double Name5 = 6.077100506303966E-11d;
                    private const double Name6 = 2.0222662487959506E-21d;
                    private const double Name11 = 2.0222662487111665E-21d;
                    private const double Name12 = 8.4784276603689E-32d;
                    private const double Name15 = 16777216d;
                    internal static int Name16(double value25, double value26, double value27, int value28, int value29, scoped out double value30, scoped out double value31) { value30 = value25; value31 = value26; return value28; }
                }
                internal static unsafe partial class Name7
                {
                    public static double Name8(double value32) { return value32; }
                }
            }

            """";

        private const string Source0551 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0551
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value21) { return (int)value21; }
                    public static uint Name14(double value22) { return (uint)value22; }
                    public static double Name13(int value23, uint value24) { return value23 + value24; }
                }
                internal static unsafe partial class Name18
                {
            // BEGIN_CITED
                
                internal static int Name17(double value1, out double value2, out double value3)
                {
                    var value4 = Name1.Name2(value1);
                    var value5 = value4 & 0x7fffffff;
                    double value6;
                    double value7;
                    double value8;
                    if (value5 < 0x4002d97c)
                    {
                        if (value4 > 0)   // <- MUST-FIRE here
                        {
                            value6 = value1 - Name3;
                            if (value5 != 0x3ff921fb)
                            {
                                value7 = value6 - Name4;
                                value8 = (value6 - value7) - Name4;
                            }
                            else
                            {
                                value6 -= Name5;
                                value7 = value6 - Name6;
                                value8 = (value6 - value7) - Name6;
                            }

                            value2 = value7;
                            value3 = value8;
                            return 1;
                        }

                        value6 = value1 + Name3;
                        if (value5 != 0x3ff921fb)
                        {
                            value7 = value6 + Name4;
                            value8 = (value6 - value7) + Name4;
                        }
                        else
                        {
                            value6 += Name5;
                            value7 = value6 + Name6;
                            value8 = (value6 - value7) + Name6;
                        }

                        value2 = value7;
                        value3 = value8;
                        return -1;
                    }

                    if (value5 <= 0x413921fb)
                    {
                        var value9 = Name7.Name8(value1);
                        var value10 = (int)(value9 * Name9 + Name10);
                        var value11 = (double)value10;
                        var value12 = value9 - value11 * Name3;
                        var value13 = value11 * Name4;
                        var value14 = value5 >> 20;
                        value7 = value12 - value13;
                        var value15 = value14 - ((Name1.Name2(value7) >> 20) & 0x7ff);
                        if (value15 > 16)
                        {
                            value9 = value12;
                            value13 = value11 * Name5;
                            value12 = value9 - value13;
                            value13 = value11 * Name6 - ((value9 - value12) - value13);
                            value7 = value12 - value13;
                            value15 = value14 - ((Name1.Name2(value7) >> 20) & 0x7ff);
                            if (value15 > 49)
                            {
                                value9 = value12;
                                value13 = value11 * Name11;
                                value12 = value9 - value13;
                                value13 = value11 * Name12 - ((value9 - value12) - value13);
                                value7 = value12 - value13;
                            }
                        }

                        value8 = (value12 - value7) - value13;
                        if (value4 < 0)
                        {
                            value2 = -value7;
                            value3 = -value8;
                            return -value10;
                        }

                        value2 = value7;
                        value3 = value8;
                        return value10;
                    }

                    
                    var value16 = (value5 >> 20) - 1046;
                    value6 = Name1.Name13(value5 - (value16 << 20), Name1.Name14(value1));
                    var value17 = (int)value6;
                    value6 = (value6 - value17) * Name15;
                    var value18 = (int)value6;
                    value6 = (value6 - value18) * Name15;
                    var value19 = 3;
                    if (value6 == 0.0)
                    {
                        value19 = value18 == 0 ? 1 : 2;
                    }

                    var value20 = Name16(value17, value18, value6, value19, value16, out value7, out value8);
                    if (value4 < 0)
                    {
                        value2 = -value7;
                        value3 = -value8;
                        return -value20;
                    }

                    value2 = value7;
                    value3 = value8;
                    return value20;
                }
            // END_CITED
                    private const double Name10 = 0.5d;
                    private const double Name9 = 0.6366197723675814d;
                    private const double Name3 = 1.5707963267341256d;
                    private const double Name4 = 6.077100506506192E-11d;
                    private const double Name5 = 6.077100506303966E-11d;
                    private const double Name6 = 2.0222662487959506E-21d;
                    private const double Name11 = 2.0222662487111665E-21d;
                    private const double Name12 = 8.4784276603689E-32d;
                    private const double Name15 = 16777216d;
                    internal static int Name16(double value25, double value26, double value27, int value28, int value29, scoped out double value30, scoped out double value31) { value30 = value25; value31 = value26; return value28; }
                }
                internal static unsafe partial class Name7
                {
                    public static double Name8(double value32) { return value32; }
                }
            }

            """";

        private const string Source0552 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0552
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value13) { return (int)(BitConverter.DoubleToInt64Bits(value13) >> 32); }
                    public static uint Name3(double value14) { return (uint)BitConverter.DoubleToInt64Bits(value14); }
                    public static double Name10(double value15) { return BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(value15) & unchecked((long)0xffff_ffff_0000_0000UL)); }
                    public static double Name6() { return BitConverter.UInt64BitsToDouble(0x7ff8_0000_0000_0000UL); }
                    public static double Name9(double value16) { return Math.Sqrt(value16); }
                }
                internal static unsafe partial class Name12
                {
            // BEGIN_CITED
                    public static double Name11(double value1)
                {
                    var value2 = Name1.Name2(value1);
                    var value3 = value2 & 0x7fffffff;
                    if (value3 >= 0x3ff00000)
                    {
                        if (((value3 - 0x3ff00000) | (int)Name1.Name3(value1)) == 0)
                            return value2 > 0 ? 0.0 : Name4 + 2.0 * Name5;
                        return Name1.Name6();
                    }

                    if (value3 < 0x3fe00000)
                    {
                        if (value3 <= 0x3c600000)   // <- MUST-FIRE here
                            return Name7 + Name5;
                        var value4 = Name8(value1 * value1);
                        return Name7 - (value1 - (Name5 - value1 * value4));
                    }

                    if (value2 < 0)
                    {
                        var value5 = (1.0 + value1) * 0.5;
                        var value6 = Name1.Name9(value5);
                        var value7 = Name8(value5) * value6 - Name5;
                        return Name4 - 2.0 * (value6 + value7);
                    }

                    var value8 = (1.0 - value1) * 0.5;
                    var value9 = Name1.Name9(value8);
                    var value10 = Name1.Name10(value9);
                    var value11 = (value8 - value10 * value10) / (value9 + value10);
                    var value12 = Name8(value8) * value9 + value11;
                    return 2.0 * (value10 + value12);
                }
            // END_CITED
                    internal const double Name7 = 1.5707963267948966d;
                    internal const double Name5 = 6.123233995736766E-17d;
                    internal const double Name4 = 3.141592653589793d;
                    private const double Name13 = 1.66666666666666657415e-01, Name14 = -3.25565818622400915405e-01, Name15 = 2.01212532134862925881e-01, Name16 = -4.00555345006794114027e-02, Name17 = 7.91534994289814532176e-04, Name18 = 3.47933107596021167570e-05;
                    private const double Name19 = -2.40339491173441421878e+00, Name20 = 2.02094576023350569471e+00, Name21 = -6.88283971605453293030e-01, Name22 = 7.70381505559019352791e-02;
                    private static double Name8(double value17)
                    {
                        var value18 = value17 * (Name13 + value17 * (Name14 + value17 * (Name15 + value17 * (Name16 + value17 * (Name17 + value17 * Name18)))));
                        var value19 = 1.0 + value17 * (Name19 + value17 * (Name20 + value17 * (Name21 + value17 * Name22)));
                        return value18 / value19;
                    }
                }
            }

            """";

        private const string Source0553 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0553
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value12) { return (int)(BitConverter.DoubleToInt64Bits(value12) >> 32); }
                    public static uint Name3(double value13) { return (uint)BitConverter.DoubleToInt64Bits(value13); }
                    public static double Name6() { return BitConverter.UInt64BitsToDouble(0x7ff8_0000_0000_0000UL); }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                    public static double Name16(double value1, double value2)
                {
                    var value3 = Name1.Name2(value2);
                    var value4 = value3 & 0x7fffffff;
                    var value5 = Name1.Name3(value2);
                    var value6 = Name1.Name2(value1);
                    var value7 = value6 & 0x7fffffff;
                    var value8 = Name1.Name3(value1);
                    if (Name4.Name5(value2) || Name4.Name5(value1))
                        return Name1.Name6();
                    if (((value3 - 0x3ff00000) | (int)value5) == 0)
                        return Name7(value1);
                    var value9 = ((value6 >> 31) & 1) | ((value3 >> 30) & 2);
                    if ((value7 | (int)value8) == 0)
                    {
                        if (value9 == 0 || value9 == 1)
                            return value1;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if ((value4 | (int)value5) == 0)
                        return value6 < 0 ? -Name9 : Name9;
                    if (value4 == 0x7ff00000)
                    {
                        if (value7 == 0x7ff00000)
                        {
                            if (value9 == 0)   // <- MUST-FIRE here
                                return Name10;
                            if (value9 == 1)
                                return -Name10;
                            return value9 == 2 ? 3.0 * Name10 : -3.0 * Name10;
                        }

                        if (value9 == 0)
                            return 0.0;
                        if (value9 == 1)
                            return -0.0;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if (value7 == 0x7ff00000)
                        return value6 < 0 ? -Name9 : Name9;
                    var value10 = (value7 - value4) >> 20;
                    double value11;
                    if (value10 > 60)
                        value11 = Name9 + 0.5 * Name11;
                    else if (value3 < 0 && value10 < -60)
                        value11 = 0.0;
                    else
                        value11 = Name7(Name4.Name12(value1 / value2));
                    if (value9 == 0)
                        return value11;
                    if (value9 == 1)
                        return Name4.Name13(Name4.Name14(value11) ^ Name4.Name15);
                    if (value9 == 2)
                        return Name8 - (value11 - Name11);
                    return (value11 - Name11) - Name8;
                }
            // END_CITED
                    internal const double Name9 = 1.5707963267948966d;
                    internal const double Name10 = 0.7853981633974483d;
                    internal const double Name8 = 3.141592653589793d;
                    internal const double Name11 = 1.2246467991473532E-16d;
                    public static double Name7(double value14) { return OpaqueStub.Value<double>(); } // ArcTangent, a large function whose result does not decide the marked guard
                }
                internal static unsafe partial class Name4
                {
                    public const ulong Name15 = 9223372036854775808UL;
                    public static ulong Name14(double value15) { return BitConverter.DoubleToUInt64Bits(value15); }
                    public static double Name13(ulong value16) { return BitConverter.UInt64BitsToDouble(value16); }
                    public static bool Name5(double value17) { return double.IsNaN(value17); }
                    public static double Name12(double value18) { return Math.Abs(value18); }
                }
            }

            """";

        private const string Source0554 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0554
            {
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value12) { return (int)(BitConverter.DoubleToInt64Bits(value12) >> 32); }
                    public static uint Name3(double value13) { return (uint)BitConverter.DoubleToInt64Bits(value13); }
                    public static double Name6() { return BitConverter.UInt64BitsToDouble(0x7ff8_0000_0000_0000UL); }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                    public static double Name16(double value1, double value2)
                {
                    var value3 = Name1.Name2(value2);
                    var value4 = value3 & 0x7fffffff;
                    var value5 = Name1.Name3(value2);
                    var value6 = Name1.Name2(value1);
                    var value7 = value6 & 0x7fffffff;
                    var value8 = Name1.Name3(value1);
                    if (Name4.Name5(value2) || Name4.Name5(value1))
                        return Name1.Name6();
                    if (((value3 - 0x3ff00000) | (int)value5) == 0)
                        return Name7(value1);
                    var value9 = ((value6 >> 31) & 1) | ((value3 >> 30) & 2);
                    if ((value7 | (int)value8) == 0)
                    {
                        if (value9 == 0 || value9 == 1)
                            return value1;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if ((value4 | (int)value5) == 0)
                        return value6 < 0 ? -Name9 : Name9;
                    if (value4 == 0x7ff00000)
                    {
                        if (value7 == 0x7ff00000)
                        {
                            if (value9 == 0)
                                return Name10;
                            if (value9 == 1)   // <- MUST-FIRE here
                                return -Name10;
                            return value9 == 2 ? 3.0 * Name10 : -3.0 * Name10;
                        }

                        if (value9 == 0)
                            return 0.0;
                        if (value9 == 1)
                            return -0.0;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if (value7 == 0x7ff00000)
                        return value6 < 0 ? -Name9 : Name9;
                    var value10 = (value7 - value4) >> 20;
                    double value11;
                    if (value10 > 60)
                        value11 = Name9 + 0.5 * Name11;
                    else if (value3 < 0 && value10 < -60)
                        value11 = 0.0;
                    else
                        value11 = Name7(Name4.Name12(value1 / value2));
                    if (value9 == 0)
                        return value11;
                    if (value9 == 1)
                        return Name4.Name13(Name4.Name14(value11) ^ Name4.Name15);
                    if (value9 == 2)
                        return Name8 - (value11 - Name11);
                    return (value11 - Name11) - Name8;
                }
            // END_CITED
                    internal const double Name9 = 1.5707963267948966d;
                    internal const double Name10 = 0.7853981633974483d;
                    internal const double Name8 = 3.141592653589793d;
                    internal const double Name11 = 1.2246467991473532E-16d;
                    public static double Name7(double value14) { return OpaqueStub.Value<double>(); } // ArcTangent, a large function whose result does not decide the marked guard
                }
                internal static unsafe partial class Name4
                {
                    public const ulong Name15 = 9223372036854775808UL;
                    public static ulong Name14(double value15) { return BitConverter.DoubleToUInt64Bits(value15); }
                    public static double Name13(ulong value16) { return BitConverter.UInt64BitsToDouble(value16); }
                    public static bool Name5(double value17) { return double.IsNaN(value17); }
                    public static double Name12(double value18) { return Math.Abs(value18); }
                }
            }

            """";

        private const string Source0555 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0555
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value12) => (int)(Name18(value12) >> 32);
                    public static ulong Name18(double value19) => (ulong)global::System.BitConverter.DoubleToInt64Bits(value19);
                    public static uint Name3(double value13) { return default!; }
                    public static double Name6() { return default!; }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                    public static double Name16(double value1, double value2)
                {
                    var value3 = Name1.Name2(value2);
                    var value4 = value3 & 0x7fffffff;
                    var value5 = Name1.Name3(value2);
                    var value6 = Name1.Name2(value1);
                    var value7 = value6 & 0x7fffffff;
                    var value8 = Name1.Name3(value1);
                    if (Name4.Name5(value2) || Name4.Name5(value1))
                        return Name1.Name6();
                    if (((value3 - 0x3ff00000) | (int)value5) == 0)
                        return Name7(value1);
                    var value9 = ((value6 >> 31) & 1) | ((value3 >> 30) & 2);
                    if ((value7 | (int)value8) == 0)
                    {
                        if (value9 == 0 || value9 == 1)
                            return value1;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if ((value4 | (int)value5) == 0)
                        return value6 < 0 ? -Name9 : Name9;
                    if (value4 == 0x7ff00000)
                    {
                        if (value7 == 0x7ff00000)
                        {
                            if (value9 == 0)
                                return Name10;
                            if (value9 == 1)
                                return -Name10;
                            return value9 == 2 ? 3.0 * Name10 : -3.0 * Name10;
                        }

                        if (value9 == 0)   // <- MUST-NOT-FIRE here
                            return 0.0;
                        if (value9 == 1)
                            return -0.0;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if (value7 == 0x7ff00000)
                        return value6 < 0 ? -Name9 : Name9;
                    var value10 = (value7 - value4) >> 20;
                    double value11;
                    if (value10 > 60)
                        value11 = Name9 + 0.5 * Name11;
                    else if (value3 < 0 && value10 < -60)
                        value11 = 0.0;
                    else
                        value11 = Name7(Name4.Name12(value1 / value2));
                    if (value9 == 0)
                        return value11;
                    if (value9 == 1)
                        return Name4.Name13(Name4.Name14(value11) ^ Name4.Name15);
                    if (value9 == 2)
                        return Name8 - (value11 - Name11);
                    return (value11 - Name11) - Name8;
                }
            // END_CITED
                    internal const double Name9 = 1.5707963267948966d;
                    internal const double Name10 = 0.7853981633974483d;
                    internal const double Name8 = 3.141592653589793d;
                    internal const double Name11 = 1.2246467991473532E-16d;
                    public static double Name7(double value14) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public const ulong Name15 = 9223372036854775808UL;
                    public static ulong Name14(double value15) { return default!; }
                    public static double Name13(ulong value16) { return default!; }
                    public static bool Name5(double value17) { return default!; }
                    public static double Name12(double value18) { return default!; }
                }
            }

            """";

        private const string Source0556 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0556
            {
                internal static unsafe partial class Name1
                {
                    public static int Name2(double value12) => (int)(Name18(value12) >> 32);
                    public static ulong Name18(double value19) => (ulong)global::System.BitConverter.DoubleToInt64Bits(value19);
                    public static uint Name3(double value13) { return default!; }
                    public static double Name6() { return default!; }
                }
                internal static unsafe partial class Name17
                {
            // BEGIN_CITED
                    public static double Name16(double value1, double value2)
                {
                    var value3 = Name1.Name2(value2);
                    var value4 = value3 & 0x7fffffff;
                    var value5 = Name1.Name3(value2);
                    var value6 = Name1.Name2(value1);
                    var value7 = value6 & 0x7fffffff;
                    var value8 = Name1.Name3(value1);
                    if (Name4.Name5(value2) || Name4.Name5(value1))
                        return Name1.Name6();
                    if (((value3 - 0x3ff00000) | (int)value5) == 0)
                        return Name7(value1);
                    var value9 = ((value6 >> 31) & 1) | ((value3 >> 30) & 2);
                    if ((value7 | (int)value8) == 0)
                    {
                        if (value9 == 0 || value9 == 1)
                            return value1;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if ((value4 | (int)value5) == 0)
                        return value6 < 0 ? -Name9 : Name9;
                    if (value4 == 0x7ff00000)
                    {
                        if (value7 == 0x7ff00000)
                        {
                            if (value9 == 0)
                                return Name10;
                            if (value9 == 1)
                                return -Name10;
                            return value9 == 2 ? 3.0 * Name10 : -3.0 * Name10;
                        }

                        if (value9 == 0)
                            return 0.0;
                        if (value9 == 1)   // <- MUST-NOT-FIRE here
                            return -0.0;
                        return value9 == 2 ? Name8 : -Name8;
                    }

                    if (value7 == 0x7ff00000)
                        return value6 < 0 ? -Name9 : Name9;
                    var value10 = (value7 - value4) >> 20;
                    double value11;
                    if (value10 > 60)
                        value11 = Name9 + 0.5 * Name11;
                    else if (value3 < 0 && value10 < -60)
                        value11 = 0.0;
                    else
                        value11 = Name7(Name4.Name12(value1 / value2));
                    if (value9 == 0)
                        return value11;
                    if (value9 == 1)
                        return Name4.Name13(Name4.Name14(value11) ^ Name4.Name15);
                    if (value9 == 2)
                        return Name8 - (value11 - Name11);
                    return (value11 - Name11) - Name8;
                }
            // END_CITED
                    internal const double Name9 = 1.5707963267948966d;
                    internal const double Name10 = 0.7853981633974483d;
                    internal const double Name8 = 3.141592653589793d;
                    internal const double Name11 = 1.2246467991473532E-16d;
                    public static double Name7(double value14) { return default!; }
                }
                internal static unsafe partial class Name4
                {
                    public const ulong Name15 = 9223372036854775808UL;
                    public static ulong Name14(double value15) { return default!; }
                    public static double Name13(ulong value16) { return default!; }
                    public static bool Name5(double value17) { return default!; }
                    public static double Name12(double value18) { return default!; }
                }
            }

            """";

        private const string Source0557 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0557
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                
                public static ulong Name4(long value1)
                {
                    if (value1 == 0L) return 0UL;   // <- MUST-FIRE here
                    ulong value2 = value1 < 0L ? Name1 : 0UL;
                    ulong value3 = value1 < 0L ? 0UL - (ulong)value1 : (ulong)value1;   
                    int value4 = Name2(value3);
                    ulong value5 = value4 >= 1 ? value3 << (value4 - 1) : (value3 >> 1) | (value3 & 1UL);
                    return Name3(value2, 1023 + 63 - value4, value5);
                }
            // END_CITED
                    public const ulong Name1 = 9223372036854775808UL;
                    public const ulong Name6 = 9218868437227405312UL;
                    public static int Name2(ulong value6)
                    {
                        int value10 = 0;
                        if ((value6 >> 32) == 0UL) { value10 += 32; value6 <<= 32; }
                        if ((value6 >> 48) == 0UL) { value10 += 16; value6 <<= 16; }
                        if ((value6 >> 56) == 0UL) { value10 += 8; value6 <<= 8; }
                        if ((value6 >> 60) == 0UL) { value10 += 4; value6 <<= 4; }
                        if ((value6 >> 62) == 0UL) { value10 += 2; value6 <<= 2; }
                        if ((value6 >> 63) == 0UL) { value10 += 1; }
                        return value10;
                    }
                    public static ulong Name3(ulong value7, int value8, ulong value9)
                    {
                        if (value8 >= 2047) return value7 | Name6;
                        bool value11 = value8 <= 0;
                        if (value11) { value9 = Name7(value9, 1 - value8); }
                        ulong value12 = value9 & 1023UL;
                        value9 = (value9 + 512UL) >> 10;
                        if (value12 == 512UL) value9 &= ~1UL;
                        if (value11) return value7 | value9;
                        return value7 | (((ulong)(value8 - 1) << 52) + value9);
                    }
                    public static ulong Name7(ulong value13, int value14)
                    {
                        if (value14 <= 0) return value13;
                        if (value14 >= 63) return value13 != 0UL ? 1UL : 0UL;
                        ulong value15 = value13 & ((1UL << value14) - 1UL);
                        return (value13 >> value14) | (value15 != 0UL ? 1UL : 0UL);
                    }
                }
            }

            """";

        private const string Source0558 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0558
            {
                internal static unsafe partial class Name4
                {
            // BEGIN_CITED
                
                public static long Name3(ulong value1)
                {
                    if (Name1(value1)) return 0L;
                    bool value2 = (value1 & Name2) != 0UL;
                    int value3 = (int)((value1 >> 52) & 0x7FFUL) - 1023;
                    if (value3 < 0) return 0L;   // <- MUST-FIRE here
                    if (value3 >= 63) return value2 ? long.MinValue : long.MaxValue;
                    ulong value4 = (value1 & 0xFFFFFFFFFFFFFUL) | 0x10000000000000UL;
                    ulong value5 = value3 >= 52 ? value4 << (value3 - 52) : value4 >> (52 - value3);
                    return value2 ? -(long)value5 : (long)value5;
                }
            // END_CITED
                    public const ulong Name2 = 9223372036854775808UL;
                    public static bool Name1(ulong value6) { return default!; }
                }
            }

            """";

        private const string Source0559 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0559
            {
                internal static unsafe partial class Name5
                {
            // BEGIN_CITED
                

                
                private static ulong Name4(ulong value1, int value2)
                {
                    ulong value3 = value1 & 0x7FFFFFFFFFFFFFFFUL;
                    ulong value4 = value1 & Name1;
                    if (value3 > Name2) return Name3;   // <- MUST-FIRE here
                    int value5 = (int)(value3 >> 52) - 1023;
                    if (value5 >= 52) return value1;
                    if (value5 < 0)
                    {
                        if (value3 == 0UL) return value1;
                        bool value6 = value2 == 0 ? value4 != 0UL : (value2 == 1 ? value4 == 0UL : (value2 == 3 ? value3 > 0x3FE0000000000000UL : (value2 == 4 && value3 >= 0x3FE0000000000000UL)));
                        return value6 ? value4 | 0x3FF0000000000000UL : value4;
                    }
                    int value7 = 52 - value5;
                    ulong value8 = (1UL << value7) - 1UL;
                    ulong value9 = value1 & value8;
                    if (value9 == 0UL) return value1;
                    ulong value10 = value1 & ~value8;
                    ulong value11 = 1UL << value7;
                    ulong value12 = value11 >> 1;
                    bool value13 = value2 == 0 ? value4 != 0UL : (value2 == 1 ? value4 == 0UL : (value2 == 3 ? (value9 > value12 || (value9 == value12 && (value10 & value11) != 0UL)) : (value2 == 4 && value9 >= value12)));
                    return value13 ? value10 + value11 : value10;
                }
            // END_CITED
                    public const ulong Name3 = 9221120237041090560UL;
                    public const ulong Name2 = 9218868437227405312UL;
                    public const ulong Name1 = 9223372036854775808UL;
                }
            }

            """";

        private const string Source0560 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0560
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                public static int Name2(ulong value1)
                {
                    int value2 = (int)((value1 >> 52) & 0x7FFUL);
                    ulong value3 = value1 & 0xFFFFFFFFFFFFFUL;
                    if (value2 == 0x7FF) return int.MaxValue;   // <- MUST-FIRE here
                    if (value2 == 0)
                    {
                        if (value3 == 0UL) return int.MinValue;
                        return 1 - (Name1(value3) - 11) - 1023;
                    }
                    return value2 - 1023;
                }
            // END_CITED
                    public static int Name1(ulong value4) { return default!; }
                }
            }

            """";

        private const string Source0561 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0561
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                public static int Name2(ulong value1)
                {
                    int value2 = (int)((value1 >> 52) & 0x7FFUL);
                    ulong value3 = value1 & 0xFFFFFFFFFFFFFUL;
                    if (value2 == 0x7FF) return int.MaxValue;
                    if (value2 == 0)
                    {
                        if (value3 == 0UL) return int.MinValue;   // <- MUST-FIRE here
                        return 1 - (Name1(value3) - 11) - 1023;
                    }
                    return value2 - 1023;
                }
            // END_CITED
                    public static int Name1(ulong value4) { return default!; }
                }
            }

            """";

        private const string Source0562 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0562
            {
                internal static unsafe partial class Name8
                {
            // BEGIN_CITED
                
                
                

                public static ulong Name7(ulong value1, ulong value2)
                {
                    ulong value3 = value1 & Name1, value4 = value2 & Name1;
                    int value5 = (int)((value1 >> 52) & 0x7FFUL), value6 = (int)((value2 >> 52) & 0x7FFUL);
                    ulong value7 = value1 & 0xFFFFFFFFFFFFFUL, value8 = value2 & 0xFFFFFFFFFFFFFUL;
                    if (value5 == 0x7FF || value6 == 0x7FF)
                    {
                        if (Name2(value1) || Name2(value2)) return Name3;
                        if (value5 == 0x7FF && value6 == 0x7FF) return value3 == value4 ? value1 : Name3;
                        return value5 == 0x7FF ? value1 : value2;
                    }
                    if (value5 == 0 && value7 == 0UL && value6 == 0 && value8 == 0UL) return value3 == value4 ? value3 : 0UL;
                    if (value5 == 0) value5 = 1; else value7 |= 0x10000000000000UL;
                    if (value6 == 0) value6 = 1; else value8 |= 0x10000000000000UL;
                    ulong value9 = value7 << 10, value10 = value8 << 10;
                    if (value5 < value6 || (value5 == value6 && value9 < value10)) { ulong value11 = value9; value9 = value10; value10 = value11; int value12 = value5; value5 = value6; value6 = value12; ulong value13 = value3; value3 = value4; value4 = value13; }
                    value10 = Name4(value10, value5 - value6);
                    int value14 = value5;
                    ulong value15;
                    if (value3 == value4)
                    {
                        value15 = value9 + value10;
                        if ((value15 >> 63) != 0UL) { value15 = Name4(value15, 1); value14 += 1; }
                    }
                    else
                    {
                        value15 = value9 - value10;
                        if (value15 == 0UL) return 0UL;   // <- MUST-FIRE here
                    }
                    if (value15 < 0x4000000000000000UL) { int value16 = Name5(value15) - 1; value15 <<= value16; value14 -= value16; }
                    return Name6(value3, value14, value15);
                }
            // END_CITED
                    public const ulong Name3 = 9221120237041090560UL;
                    public const ulong Name1 = 9223372036854775808UL;
                    public static int Name5(ulong value17)
                    {

                        int value60 = 0;
                        if ((value17 >> 32) == 0UL) { value60 += 32; value17 <<= 32; }
                        if ((value17 >> 48) == 0UL) { value60 += 16; value17 <<= 16; }
                        if ((value17 >> 56) == 0UL) { value60 += 8; value17 <<= 8; }
                        if ((value17 >> 60) == 0UL) { value60 += 4; value17 <<= 4; }
                        if ((value17 >> 62) == 0UL) { value60 += 2; value17 <<= 2; }
                        if ((value17 >> 63) == 0UL) { value60 += 1; }
                        return value60;
                    }

                    public static ulong Name4(ulong value18, int value19)
                    {
                        if (value19 <= 0) return value18;
                        if (value19 >= 63) return value18 != 0UL ? 1UL : 0UL;
                        ulong value61 = value18 & ((1UL << value19) - 1UL);
                        return (value18 >> value19) | (value61 != 0UL ? 1UL : 0UL);
                    }
                    public static bool Name2(ulong value20) { return (value20 & 0x7FFFFFFFFFFFFFFFUL) > 0x7FF0000000000000UL; }

                    public static ulong Name6(ulong value21, int value22, ulong value23)
                    {
                        if (value22 >= 0x7FF) return value21 | 0x7FF0000000000000UL;
                        bool value62 = value22 <= 0;
                        if (value62) { value23 = Name4(value23, 1 - value22); }
                        ulong value63 = value23 & 0x3FFUL;
                        value23 = (value23 + 0x200UL) >> 10;
                        if (value63 == 0x200UL) value23 &= ~1UL;
                        if (value62) return value21 | value23;
                        return value21 | (((ulong)(value22 - 1) << 52) + value23);
                    }
                }
            }

            """";

        private const string Source0563 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0563
            {
                internal static unsafe partial class Name9
                {
            // BEGIN_CITED
                
                
                
                public static ulong Name8(ulong value1, ulong value2)
                {
                    ulong value3 = (value1 ^ value2) & Name1;
                    int value4 = (int)((value1 >> 52) & 0x7FFUL), value5 = (int)((value2 >> 52) & 0x7FFUL);
                    ulong value6 = value1 & 0xFFFFFFFFFFFFFUL, value7 = value2 & 0xFFFFFFFFFFFFFUL;
                    bool value8 = value4 == 0 && value6 == 0UL, value9 = value5 == 0 && value7 == 0UL;
                    if (value4 == 0x7FF || value5 == 0x7FF)
                    {
                        if (Name2(value1) || Name2(value2)) return Name3;
                        if (value4 == 0x7FF && value5 == 0x7FF) return Name3;   // <- MUST-FIRE here
                        if (value4 == 0x7FF) return value3 | Name4;
                        return value3;
                    }
                    if (value9) { if (value8) return Name3; return value3 | Name4; }
                    if (value8) return value3;
                    if (value4 == 0) { int value10 = Name5(value6) - 11; value6 <<= value10; value4 = 1 - value10; } else value6 |= 0x10000000000000UL;
                    if (value5 == 0) { int value11 = Name5(value7) - 11; value7 <<= value11; value5 = 1 - value11; } else value7 |= 0x10000000000000UL;
                    int value12 = value4 - value5 + 1023;
                    ulong value13 = value6;
                    if (value13 < value7) { value13 <<= 1; value12 -= 1; }
                    ulong value14 = Name6(value13, value7);
                    return Name7(value3, value12, value14);
                }
            // END_CITED
                    public const ulong Name3 = 9221120237041090560UL;
                    public const ulong Name4 = 9218868437227405312UL;
                    public const ulong Name1 = 9223372036854775808UL;
                    public static int Name5(ulong value15) { return default!; }
                    public static bool Name2(ulong value16) { return default!; }
                    public static ulong Name7(ulong value17, int value18, ulong value19) { return default!; }
                    private static ulong Name6(ulong value20, ulong value21) { return default!; }
                }
            }

            """";

        private const string Source0564 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0564
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                
                public static ulong Name6(ulong value1)
                {
                    ulong value2 = value1 & Name1;
                    int value3 = (int)((value1 >> 52) & 0x7FFUL);
                    ulong value4 = value1 & 0xFFFFFFFFFFFFFUL;
                    if (value3 == 0x7FF)
                    {
                        if (value4 != 0UL) return Name2;   // <- MUST-FIRE here
                        return value2 != 0UL ? Name2 : value1;
                    }
                    if (value3 == 0 && value4 == 0UL) return value1;
                    if (value2 != 0UL) return Name2;
                    if (value3 == 0) { int value5 = Name3(value4) - 11; value4 <<= value5; value3 = 1 - value5; } else value4 |= 0x10000000000000UL;
                    int value6 = value3 - 1023;
                    if ((value6 & 1) != 0) { value4 <<= 1; value6 -= 1; }
                    ulong value7 = Name4(value4);
                    return Name5(0UL, (value6 >> 1) + 1023, value7);
                }
            // END_CITED
                    public const ulong Name2 = 9221120237041090560UL;
                    public const ulong Name1 = 9223372036854775808UL;
                    public static int Name3(ulong value8) { return default!; }
                    public static ulong Name5(ulong value9, int value10, ulong value11) { return default!; }
                    private static ulong Name4(ulong value12) { return default!; }
                }
            }

            """";

        private const string Source0565 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0565
            {
                internal static unsafe partial class Name7
                {
            // BEGIN_CITED
                
                
                public static ulong Name6(ulong value1)
                {
                    ulong value2 = value1 & Name1;
                    int value3 = (int)((value1 >> 52) & 0x7FFUL);
                    ulong value4 = value1 & 0xFFFFFFFFFFFFFUL;
                    if (value3 == 0x7FF)
                    {
                        if (value4 != 0UL) return Name2;
                        return value2 != 0UL ? Name2 : value1;
                    }
                    if (value3 == 0 && value4 == 0UL) return value1;
                    if (value2 != 0UL) return Name2;   // <- MUST-FIRE here
                    if (value3 == 0) { int value5 = Name3(value4) - 11; value4 <<= value5; value3 = 1 - value5; } else value4 |= 0x10000000000000UL;
                    int value6 = value3 - 1023;
                    if ((value6 & 1) != 0) { value4 <<= 1; value6 -= 1; }
                    ulong value7 = Name4(value4);
                    return Name5(0UL, (value6 >> 1) + 1023, value7);
                }
            // END_CITED
                    public const ulong Name2 = 9221120237041090560UL;
                    public const ulong Name1 = 9223372036854775808UL;
                    public static int Name3(ulong value8) { return default!; }
                    public static ulong Name5(ulong value9, int value10, ulong value11) { return default!; }
                    private static ulong Name4(ulong value12) { return default!; }
                }
            }

            """";

        private const string Source0566 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0566
            {
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static ulong Name10(ulong value1, ulong value2, ulong value3, bool value4)
                {
                    if (Name1(value1) || Name1(value2) || Name1(value3)) return Name2;
                    ulong value5 = (value1 ^ value2) & Name3, value6 = value3 & Name3;
                    int value7 = (int)((value1 >> 52) & 0x7FFUL), value8 = (int)((value2 >> 52) & 0x7FFUL), value9 = (int)((value3 >> 52) & 0x7FFUL);
                    ulong value10 = value1 & 0xFFFFFFFFFFFFFUL, value11 = value2 & 0xFFFFFFFFFFFFFUL, value12 = value3 & 0xFFFFFFFFFFFFFUL;
                    bool value13 = value7 == 0 && value10 == 0UL, value14 = value8 == 0 && value11 == 0UL, value15 = value9 == 0 && value12 == 0UL;
                    if (value7 == 0x7FF || value8 == 0x7FF)
                    {
                        if (value13 || value14) return Name2;
                        if (value9 == 0x7FF && value6 != value5) return Name2;   // <- MUST-FIRE here
                        return value5 | Name4;
                    }
                    if (value9 == 0x7FF) return value3;
                    if (value13 || value14)
                    {
                        if (value15) return value5 == value6 ? value5 : 0UL;
                        return value3;
                    }
                    if (value7 == 0) { int value16 = Name5(value10) - 11; value10 <<= value16; value7 = 1 - value16; } else value10 |= 0x10000000000000UL;
                    if (value8 == 0) { int value17 = Name5(value11) - 11; value11 <<= value17; value8 = 1 - value17; } else value11 |= 0x10000000000000UL;
                    ulong value18;
                    ulong value19 = value4 ? Name6(value10, value11, out value18) : Name7(value10, value11, out value18);
                    int value20 = (value19 >> 41) != 0UL ? 21 : 22;
                    ulong value21 = (value19 << value20) | (value18 >> (64 - value20));
                    ulong value22 = value18 << value20;
                    int value23 = value7 + value8 - 2150 - value20;          
                    ulong value24 = 0UL, value25 = 0UL;
                    int value26 = value23;
                    if (!value15)
                    {
                        if (value9 == 0) { int value27 = Name5(value12) - 11; value12 <<= value27; value9 = 1 - value27; } else value12 |= 0x10000000000000UL;
                        value24 = value12 << 10;                    
                        value25 = 0UL;
                        value26 = value9 - 1075 - 74;
                    }
                    int value28 = value23 - value26;
                    ulong value29, value30, value31, value32;                 
                    ulong value33, value34;
                    int value35;
                    if (value15)
                    {
                        value29 = value21; value30 = value22; value31 = 0UL; value32 = 0UL; value33 = value5; value34 = value5; value35 = value23;
                    }
                    else if (value28 > 0)
                    {
                        value29 = value21; value30 = value22; value33 = value5; value34 = value6; value35 = value23;
                        Name8(value24, value25, value28, out value31, out value32);
                    }
                    else if (value28 < 0)
                    {
                        value29 = value24; value30 = value25; value33 = value6; value34 = value5; value35 = value26;
                        Name8(value21, value22, -value28, out value31, out value32);
                    }
                    else
                    {
                        value35 = value23;
                        if (value21 > value24 || (value21 == value24 && value22 >= value25)) { value29 = value21; value30 = value22; value33 = value5; value31 = value24; value32 = value25; value34 = value6; }
                        else { value29 = value24; value30 = value25; value33 = value6; value31 = value21; value32 = value22; value34 = value5; }
                    }
                    ulong value36, value37;
                    if (value33 == value34)
                    {
                        value37 = value30 + value32;
                        value36 = value29 + value31 + (value37 < value30 ? 1UL : 0UL);
                    }
                    else
                    {
                        value37 = value30 - value32;
                        value36 = value29 - value31 - (value30 < value32 ? 1UL : 0UL);
                        if ((value36 | value37) == 0UL) return 0UL;
                    }
                    int value38 = value36 != 0UL ? Name5(value36) : 64 + Name5(value37);
                    if (value38 >= 64) { value36 = value37 << (value38 - 64); value37 = 0UL; }
                    else if (value38 > 0) { value36 = (value36 << value38) | (value37 >> (64 - value38)); value37 <<= value38; }
                    ulong value39 = (value36 >> 1) | ((value36 & 1UL) != 0UL || value37 != 0UL ? 1UL : 0UL);
                    return Name9(value33, value35 - value38 + 1150, value39);
                }
            // END_CITED
                    public const ulong Name2 = 9221120237041090560UL;
                    public const ulong Name4 = 9218868437227405312UL;
                    public const ulong Name3 = 9223372036854775808UL;
                    public static int Name5(ulong value40) { return default!; }
                    private static void Name8(ulong value41, ulong value42, int value43, scoped out ulong value44, scoped out ulong value45) { value44 = default!; value45 = default!; }
                    public static ulong Name7(ulong value46, ulong value47, scoped out ulong value48) { value48 = default!; return default!; }
                    public static ulong Name6(ulong value49, ulong value50, scoped out ulong value51) { value51 = default!; return default!; }
                    public static bool Name1(ulong value52) { return default!; }
                    public static ulong Name9(ulong value53, int value54, ulong value55) { return default!; }
                }
            }

            """";

        private const string Source0567 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0567
            {
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                private static ulong Name10(ulong value1, ulong value2, ulong value3, bool value4)
                {
                    if (Name1(value1) || Name1(value2) || Name1(value3)) return Name2;
                    ulong value5 = (value1 ^ value2) & Name3, value6 = value3 & Name3;
                    int value7 = (int)((value1 >> 52) & 0x7FFUL), value8 = (int)((value2 >> 52) & 0x7FFUL), value9 = (int)((value3 >> 52) & 0x7FFUL);
                    ulong value10 = value1 & 0xFFFFFFFFFFFFFUL, value11 = value2 & 0xFFFFFFFFFFFFFUL, value12 = value3 & 0xFFFFFFFFFFFFFUL;
                    bool value13 = value7 == 0 && value10 == 0UL, value14 = value8 == 0 && value11 == 0UL, value15 = value9 == 0 && value12 == 0UL;
                    if (value7 == 0x7FF || value8 == 0x7FF)
                    {
                        if (value13 || value14) return Name2;
                        if (value9 == 0x7FF && value6 != value5) return Name2;
                        return value5 | Name4;
                    }
                    if (value9 == 0x7FF) return value3;
                    if (value13 || value14)
                    {
                        if (value15) return value5 == value6 ? value5 : 0UL;
                        return value3;
                    }
                    if (value7 == 0) { int value16 = Name5(value10) - 11; value10 <<= value16; value7 = 1 - value16; } else value10 |= 0x10000000000000UL;
                    if (value8 == 0) { int value17 = Name5(value11) - 11; value11 <<= value17; value8 = 1 - value17; } else value11 |= 0x10000000000000UL;
                    ulong value18;
                    ulong value19 = value4 ? Name6(value10, value11, out value18) : Name7(value10, value11, out value18);
                    int value20 = (value19 >> 41) != 0UL ? 21 : 22;
                    ulong value21 = (value19 << value20) | (value18 >> (64 - value20));
                    ulong value22 = value18 << value20;
                    int value23 = value7 + value8 - 2150 - value20;          
                    ulong value24 = 0UL, value25 = 0UL;
                    int value26 = value23;
                    if (!value15)
                    {
                        if (value9 == 0) { int value27 = Name5(value12) - 11; value12 <<= value27; value9 = 1 - value27; } else value12 |= 0x10000000000000UL;
                        value24 = value12 << 10;                    
                        value25 = 0UL;
                        value26 = value9 - 1075 - 74;
                    }
                    int value28 = value23 - value26;
                    ulong value29, value30, value31, value32;                 
                    ulong value33, value34;
                    int value35;
                    if (value15)
                    {
                        value29 = value21; value30 = value22; value31 = 0UL; value32 = 0UL; value33 = value5; value34 = value5; value35 = value23;
                    }
                    else if (value28 > 0)
                    {
                        value29 = value21; value30 = value22; value33 = value5; value34 = value6; value35 = value23;
                        Name8(value24, value25, value28, out value31, out value32);
                    }
                    else if (value28 < 0)
                    {
                        value29 = value24; value30 = value25; value33 = value6; value34 = value5; value35 = value26;
                        Name8(value21, value22, -value28, out value31, out value32);
                    }
                    else
                    {
                        value35 = value23;
                        if (value21 > value24 || (value21 == value24 && value22 >= value25)) { value29 = value21; value30 = value22; value33 = value5; value31 = value24; value32 = value25; value34 = value6; }
                        else { value29 = value24; value30 = value25; value33 = value6; value31 = value21; value32 = value22; value34 = value5; }
                    }
                    ulong value36, value37;
                    if (value33 == value34)
                    {
                        value37 = value30 + value32;
                        value36 = value29 + value31 + (value37 < value30 ? 1UL : 0UL);
                    }
                    else
                    {
                        value37 = value30 - value32;
                        value36 = value29 - value31 - (value30 < value32 ? 1UL : 0UL);
                        if ((value36 | value37) == 0UL) return 0UL;   // <- MUST-FIRE here
                    }
                    int value38 = value36 != 0UL ? Name5(value36) : 64 + Name5(value37);
                    if (value38 >= 64) { value36 = value37 << (value38 - 64); value37 = 0UL; }
                    else if (value38 > 0) { value36 = (value36 << value38) | (value37 >> (64 - value38)); value37 <<= value38; }
                    ulong value39 = (value36 >> 1) | ((value36 & 1UL) != 0UL || value37 != 0UL ? 1UL : 0UL);
                    return Name9(value33, value35 - value38 + 1150, value39);
                }
            // END_CITED
                    public const ulong Name2 = 9221120237041090560UL;
                    public const ulong Name4 = 9218868437227405312UL;
                    public const ulong Name3 = 9223372036854775808UL;
                    public static int Name5(ulong value40)
                    {

                        int value60 = 0;
                        if ((value40 >> 32) == 0UL) { value60 += 32; value40 <<= 32; }
                        if ((value40 >> 48) == 0UL) { value60 += 16; value40 <<= 16; }
                        if ((value40 >> 56) == 0UL) { value60 += 8; value40 <<= 8; }
                        if ((value40 >> 60) == 0UL) { value60 += 4; value40 <<= 4; }
                        if ((value40 >> 62) == 0UL) { value60 += 2; value40 <<= 2; }
                        if ((value40 >> 63) == 0UL) { value60 += 1; }
                        return value60;
                    }

                    private static void Name8(ulong value41, ulong value42, int value43, scoped out ulong value44, scoped out ulong value45)
                    {
                        if (value43 <= 0) { value44 = value41; value45 = value42; return; }
                        if (value43 >= 128) { value44 = 0UL; value45 = (value41 | value42) != 0UL ? 1UL : 0UL; return; }
                        if (value43 >= 64)
                        {
                            int value64 = value43 - 64;
                            ulong value65 = value42 | (value41 & ((1UL << value64) - 1UL));
                            value44 = 0UL;
                            value45 = (value41 >> value64) | (value65 != 0UL ? 1UL : 0UL);
                            return;
                        }
                        ulong value66 = value42 & ((1UL << value43) - 1UL);
                        value44 = value41 >> value43;
                        value45 = (value42 >> value43) | (value41 << (64 - value43)) | (value66 != 0UL ? 1UL : 0UL);
                    }

                    public static ulong Name7(ulong value46, ulong value47, scoped out ulong value48)
                    {
                        value48 = value46 * value47;
                        ulong value67 = value46 & 0xFFFFFFFFUL, value68 = value46 >> 32, value69 = value47 & 0xFFFFFFFFUL, value70 = value47 >> 32;
                        ulong value71 = value67 * value69, value72 = value67 * value70, value73 = value68 * value69, value74 = value68 * value70;
                        ulong value75 = (value71 >> 32) + (value72 & 0xFFFFFFFFUL) + (value73 & 0xFFFFFFFFUL);
                        return value74 + (value72 >> 32) + (value73 >> 32) + (value75 >> 32);
                    }

                    public static ulong Name6(ulong value49, ulong value50, scoped out ulong value51)
                    {
                        uint value76 = (uint)value49, value77 = (uint)(value49 >> 32), value78 = (uint)value50, value79 = (uint)(value50 >> 32);
                        ulong value80 = (ulong)value76 * value78, value81 = (ulong)value76 * value79, value82 = (ulong)value77 * value78, value83 = (ulong)value77 * value79;
                        ulong value84 = (value80 >> 32) + (uint)value81 + (uint)value82;
                        value51 = (value84 << 32) | (uint)value80;
                        return value83 + (value81 >> 32) + (value82 >> 32) + (value84 >> 32);
                    }
                    public static bool Name1(ulong value52) { return (value52 & 0x7FFFFFFFFFFFFFFFUL) > 0x7FF0000000000000UL; }

                    public static ulong Name9(ulong value53, int value54, ulong value55)
                    {
                        if (value54 >= 0x7FF) return value53 | 0x7FF0000000000000UL;
                        bool value85 = value54 <= 0;
                        if (value85) { value55 = Name4X(value55, 1 - value54); }
                        ulong value86 = value55 & 0x3FFUL;
                        value55 = (value55 + 0x200UL) >> 10;
                        if (value86 == 0x200UL) value55 &= ~1UL;
                        if (value85) return value53 | value55;
                        return value53 | (((ulong)(value54 - 1) << 52) + value55);
                    }
                    private static ulong Name4X(ulong value87, int value88)
                    {
                        if (value88 <= 0) return value87;
                        if (value88 >= 63) return value87 != 0UL ? 1UL : 0UL;
                        ulong value89 = value87 & ((1UL << value88) - 1UL);
                        return (value87 >> value88) | (value89 != 0UL ? 1UL : 0UL);
                    }
                }
            }

            """";

        private const string Source0568 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0568
            {
                public enum Name1
                {
                    Name7 = 0,
                    Name9 = 1,
                }
                internal static unsafe partial class Name11
                {
            // BEGIN_CITED
                
                internal static long Name6(int value1, int value2, Name1 value3)
                {
                    long value4 = int.MaxValue / (Name2.Name3(value3).Name4 * (long)value2);
                    
                    
                    if (Name5(value1, int.MaxValue) <= value4)   // <- MUST-FIRE here
                        return int.MaxValue;
                    long value5 = 1;
                    long value6 = int.MaxValue;
                    while (value5 < value6)
                    {
                        var value7 = value5 + ((value6 - value5 + 1) / 2);
                        if (Name5(value1, value7) <= value4)
                            value5 = value7;
                        else
                            value6 = value7 - 1;
                    }

                    return value5;
                }
            // END_CITED

                    // The table of masked sources (MaskedSources, :151) is computed from the catalog at run time: a value from outside the analysed code.
                    internal static class OpaqueStub { internal static extern T Value<T>(); }
                    internal static readonly int[] Name20 = OpaqueStub.Value<int[]>();
                    internal const int Name12 = 59;
                    internal static long Name5(int value9, long value10) => value9 switch
                    {
                        >= Name12 => Name13(value9 - Name12, value10),
                        44 or 47 or 48 => value10,
                        2 or 3 or 4 or 8 or 21 => value10 * 2,
                        22 => value10 * (value10 - 1),
                        15 => value10 * (value10 + 1),
                        53 or 54 => 118,
                        55 or 56 or 57 or 58 => 236,
                        _ => 0
                    };
                    internal static int Name14(int value21) => value21 is 2 or 4 or 5 or 6 or 7 or 9 or 10 or 18 or 21 or 22 or 23 or 24 ? 2 : 1;
                    internal static long Name13(int value22, long value10)
                    {
                        var value23 = Name20[value22];
                        var value24 = value23 == 25 ? 0 : Name14(value23);
                        var value25 = value23 == 25 ? 2 : 1;
                        return Name5(value23, value10) + ((value24 + value25) * value10);
                    }
                }
                internal unsafe readonly partial struct Name2
                {
                    private Name2(int value26) { Name4 = value26; }
                    internal static Name2 Name8 { get; } = new(sizeof(float));
                    internal static Name2 Name10 { get; } = new(sizeof(double));
                    internal int Name4 { get; }
                        internal static Name2 Name3(Name1 value8) => value8 switch
                {
                    Name1.Name7 => Name8,
                    Name1.Name9 => Name10,
                    _ => throw new ArgumentOutOfRangeException(nameof(value8), value8, "…1")
                };
                }
            }

            """";

        private const string Source0569 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0569
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                
                
                
                internal static long Name2(int value1, long? value2)
                {
                    if (value1 >= Name1)   // <- MUST-FIRE here
                        return 1;
                    if (value1 is not (47 or 48 or >= 53))
                        return 1;
                    if (value2 is not { } value3)
                        return 256;
                    return value3 * 2 < 32 ? 32 : value3 * 2;
                }
            // END_CITED
                    internal const int Name1 = 59;
                }
            }

            """";

        private const string Source0570 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0570
            {
                internal static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                
                
                
                internal static long Name2(int value1, long? value2)
                {
                    if (value1 >= Name1)
                        return 1;
                    if (value1 is not (47 or 48 or >= 53))   // <- MUST-FIRE here
                        return 1;
                    if (value2 is not { } value3)
                        return 256;
                    return value3 * 2 < 32 ? 32 : value3 * 2;
                }
            // END_CITED
                    internal const int Name1 = 59;
                }
            }

            """";

        private const string Source0571 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0571
            {
                public unsafe partial class Name1
                {
                }
                public unsafe partial class Name11 : global::System.IDisposable
                {
            // BEGIN_CITED
                
                
                
                private static int Name10(
                    Name1 value1,
                    Name2.Name3 value2,
                    Name4 value3,
                    Name5 value4)
                {
                    if (value2.Name6 == IntPtr.Zero)   // <- MUST-FIRE here
                        return 0;
                    return Name7(value1, value2.Name8, value3, value4.Name9);
                }
            // END_CITED
                    public void Dispose() { }
                    private static int Name7(Name1 value5, int value6, Name4 value7, int value8) { return default!; }
                }
                internal static unsafe partial class Name2
                {
                    public unsafe readonly partial record struct Name3
                    {
                        public int Name8 { get; init; }
                        public nint Name6 { get; init; }
                    }
                }
                internal unsafe readonly partial record struct Name4
                {
                }
                public unsafe partial class Name5
                {
                    public int Name9 { get; init; }
                }
            }

            """";

        private const string Source0572 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0572
            {
                public static unsafe partial class Name1
                {
                    public const int Name2 = 128;
                }
                public unsafe partial class Name4 : global::System.IDisposable
                {
            // BEGIN_CITED
                internal static int Name3(int value1, int value2)
                {
                    if (value1 <= 0 || value2 <= 1)   // <- MUST-FIRE here
                        return 0;
                    if (value2 > value1)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }
                    
                    
                    var value3 = checked(
                        checked((long)value1 * 36) +
                        checked((long)value2 * 8) +
                        checked((long)Name1.Name2 * sizeof(int) * 2));
                    if (value3 > int.MaxValue)
                    {
                        throw new InvalidOperationException(
                            "…2");
                    }
                    return (int)value3;
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0573 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0573
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static int Name1(int value1, int value2)
                {
                    if (value1 == 0)   // <- MUST-FIRE here
                        return 0;
                    if (value2 <= 0)
                        throw new InvalidOperationException("…1");
                    return checked(1 + (value1 - 1) / value2);
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0574 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0574
            {
                internal static unsafe partial class Name131
                {
                    private static readonly global::System.Collections.Generic.Dictionary<string, Name133> Name134 = OpaqueStub.Value<global::System.Collections.Generic.Dictionary<string, Name133>>();
                    internal static readonly Name133 Name135 = Name136("…1", "…2");
                    internal static Name133 Name136(string value180, string value181) =>
                        Name134.TryGetValue(value180 + "…3" + value181, out var value182) ? value182 : Name133.Name137;
                    internal static float Name132(float value183)
                    {
                        if (Name135 == Name133.Name138)
                            return Name139(value183) ? value183 : MathF.Truncate(value183);
                        return Name140(value183);
                    }
                    private static bool Name139(float value184) => (Name130.Name26(value184) & 0x7fff_ffffu) > 0x7f80_0000u;
                    private static float Name140(float value185)
                    {
                        var value186 = Name130.Name26(value185);
                        var value187 = (int)((value186 >> 23) & 0xffu) - 127;
                        if (value187 < 0)
                            return System.BitConverter.Int32BitsToSingle((int)(value186 & 0x8000_0000u));
                        if (value187 >= 23)
                            return value185;
                        var value188 = (1u << (23 - value187)) - 1u;
                        return System.BitConverter.Int32BitsToSingle((int)(value186 & ~value188));
                    }
                }
                internal enum Name133
                {
                    Name137,
                    Name141,
                    Name142,
                    Name138,
                    Name143
                }
                internal static class OpaqueStub { internal static extern T Value<T>(); }
                internal static unsafe partial class Name130
                {
                    public static uint Name26(float value70) => (uint)System.BitConverter.SingleToInt32Bits(value70);
                    public static bool Name29(float value73) => (Name26(value73) & 0x7f80_0000u) != 0x7f80_0000u;
                }
                public sealed unsafe partial class Name1
                {
                    internal Name1(int value60, Name65 value61)
                    {
                        Name66 = value60;
                        Name5 = (Name6)value61.Name67;
                        Name17 = value61.Name17;
                        Name68 = value61.Name68;
                        Name69 = value61.Name69;
                        Name10 = value61.Name70?.Name71;
                        Name16 = Array.AsReadOnly(Name72.Name73(value61.Name16));
                    }
                    public int Name66 { get; }
                    public Name6 Name5 { get; }
                    public Name15 Name17 { get; }
                    public string? Name68 { get; }
                    public Name44 Name69 { get; }
                    public string? Name10 { get; }
                    public global::System.Collections.Generic.IReadOnlyList<int> Name16 { get; }
                }
                internal enum Name64
                {
                    Name74,
                    Name75,
                    Name76
                }
                internal sealed unsafe partial class Name61
                {
                    private Name61(
                        Name64 value62,
                        Name15 value63,
                        string? value64 = null,
                        Name44 value65 = default,
                        Name63? value66 = null,
                        int[]? value67 = null)
                    {
                        Name67 = value62;
                        Name17 = value63;
                        Name68 = value64;
                        Name69 = value65;
                        Name70 = value66;
                        Name16 = value67 ?? [];
                    }
                    public Name64 Name67 { get; }
                    public Name15 Name17 { get; }
                    public string? Name68 { get; }
                    public Name44 Name69 { get; }
                    public Name63? Name70 { get; }
                    public int[] Name16 { get; }
                    public static Name61 Name77(string value68, Name15 value69) => new(Name64.Name74, value69, value68);
                    public static Name61 Name78(Name44 value70) => new(Name64.Name75, value70.Name22, value65: value70);
                    public static Name61 Name79(Name63 value71, int[] value72, Name15 value73) =>
                        new(Name64.Name76, value73, value66: value71, value67: Name72.Name80(value72));
                }
                internal sealed unsafe partial class Name65
                {
                    public Name65(Name61 value74)
                    {
                        Name67 = value74.Name67;
                        Name17 = value74.Name17;
                        Name68 = value74.Name68;
                        Name69 = value74.Name69;
                        Name70 = value74.Name70;
                        Name16 = Name72.Name80(value74.Name16);
                    }
                    public Name64 Name67 { get; }
                    public Name15 Name17 { get; }
                    public string? Name68 { get; }
                    public Name44 Name69 { get; }
                    public Name63? Name70 { get; }
                    public int[] Name16 { get; }
                }
                public sealed unsafe partial class Name63
                {
                    public Name63(string value75, int value76)
                    {
                        Name81 = value75;
                        Name82 = value76;
                    }
                    public string Name81 { get; }
                    public int Name82 { get; }
                    public string Name71 => $"{Name81}@{Name82}";
                }
                internal static unsafe partial class Name72
                {
                    public static T[] Name80<T>(global::System.Collections.Generic.IReadOnlyList<T> value77)
                    {
                        var value78 = new T[value77.Count];
                        for (var value79 = 0; value79 < value77.Count; value79++)
                            value78[value79] = value77[value79];
                        return value78;
                    }
                    public static T[] Name73<T>(T[] value80) => Name80<T>(value80);
                }
                public unsafe readonly partial record struct Name15
                {
                    public Name24 Name23 { get; init; }
                    public static Name15 Name83() => new Name15 { Name23 = Name24.Name25 };
                }
                internal unsafe readonly partial record struct Name2
                {
                    public int[] Name18 { get; init; }
                    public int[] Name19 { get; init; }
                    public int[] Name20 { get; init; }
                    public Name44?[] Name21 { get; init; }
                    public Name15[] Name84 { get; init; }
                    public bool[] Name85 { get; init; }
                }
                public enum Name24
                {
                    Name25 = 1,
                    Name38 = 2,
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
                    public unsafe partial class Name3
                {
                }
                public static unsafe partial class Name32
                {
                    public const int Name33 = 128;
                }
                public unsafe partial class Name4
                {
                    public Name43 Name12 { get; init; }
                }
                public unsafe partial class Name42 : global::System.IDisposable
                {
            // BEGIN_CITED
                internal static int Name31(
                    Name1 value1,
                    IReadOnlyList<Name1> value2,
                    Name2 value3,
                    Name3 value4,
                    Name4 value5,
                    bool value6)
                {
                    if (value1.Name5 != Name6.Name7)
                        return 0;
                    if (Name8.Name9(value1.Name10))
                        return Name11(value1, value3, value4, value6, value5.Name12).Name13.Name14;
                    var value7 = new Name15[value1.Name16.Count];
                    var value8 = new int[value1.Name16.Count];
                    var value9 = new int[value1.Name16.Count];
                    var value10 = new int[value1.Name16.Count];
                    for (var value11 = 0; value11 < value1.Name16.Count; value11++)
                    {
                        var value12 = value1.Name16[value11];
                        value7[value11] = value2[value12].Name17;
                        value8[value11] = value3.Name18[value12];
                        value9[value11] = value3.Name19[value12];
                        value10[value11] = value3.Name20[value12];
                    }
                    if (((string.Equals(value1.Name10, "…1", StringComparison.Ordinal) || string.Equals(value1.Name10, "…2", StringComparison.Ordinal))) &&
                        value1.Name16.Count is >= 2 &&
                        value3.Name21[value1.Name16[1]] is { } value13 &&
                        value13.Name22.Name23 == Name24.Name25)
                    {
                        var value14 = value13.Name26();
                        if (value14 > 0f && value14 <= int.MaxValue && value14 == Name131.Name132(value14))
                        {
                            var value15 = value3.Name18[value1.Name16[0]];
                            if ((int)value14 == 1)   // <- MUST-FIRE here
                                return 0;
                            if (string.Equals(value1.Name10, "…3", StringComparison.Ordinal) &&
                                value1.Name16.Count is >= 3 &&
                                value3.Name21[value1.Name16[2]] is { } value16 &&
                                value16.Name22.Name23 == Name24.Name25 &&
                                value16.Name26() is 0f or 1f)
                            {
                                
                                return checked(value15 * sizeof(int));
                            }
                            return Name29(value15, (int)value14);
                        }
                    }
                    return Name30(
                        value1.Name10!,
                        value1.Name17,
                        value7,
                        value8,
                        value9,
                        value10,
                        value5);
                }
            // END_CITED
                    public void Dispose() { }
                    internal static Name42.Name54 Name11(Name1 value40, Name2 value41, Name3 value42, bool value43, Name43 value44 = (Name43)0) { return default!; }
                        internal static int Name29(int value17, int value18)
                {
                    if (value17 <= 0 || value18 <= 1)
                        return 0;
                    if (value18 > value17)
                    {
                        throw new InvalidOperationException(
                            "…1");
                    }
                    
                    
                    var value19 = checked(
                        checked((long)value17 * 36) +
                        checked((long)value18 * 8) +
                        checked((long)Name32.Name33 * sizeof(int) * 2));
                    if (value19 > int.MaxValue)
                    {
                        throw new InvalidOperationException(
                            "…2");
                    }
                    return (int)value19;
                }
                    private static int Name39(Name24 value45, int value46, Name43 value47) { return default!; }
                        internal static int Name30(
                    string value20,
                    Name15 value21,
                    Name15[] value22,
                    int[] value23,
                    int[] value24,
                    int[] value25,
                    Name4 value26)
                {
                    if (value22.Length != value23.Length ||
                        value22.Length != value24.Length ||
                        value22.Length != value25.Length)
                    {
                        throw new ArgumentException("…1");
                    }
                    if ((string.Equals(value20, "…2", StringComparison.Ordinal) || string.Equals(value20, "…3", StringComparison.Ordinal)))
                    {
                        return value23.Length == 0
                            ? 0
                            : Name29(
                                value23[0],
                                value23[0]);
                    }
                    if (value22.Length != 0)
                    {
                        long value27 = value23[0];
                        long value28 = value24[0];
                        long value29 = value25[0];
                        if (Name34(value20) && value28 <= 0)
                            throw new InvalidOperationException($"…4{value20}…5");
                        if (Name35(value20) && value29 <= 0)
                            throw new InvalidOperationException($"…6{value20}…7");
                        var value30 = Name36(value20, value27, value28, value29, value23, value26);
                        if (value30 != 0)
                            return Name37(value20, value30, value27);
                    }
                    if (value21.Name23 is not Name24.Name25 and not Name24.Name38)
                        return 0;
                    var value31 = 0;
                    for (var value32 = 0; value32 < value22.Length; value32++)
                    {
                        
                        var value33 = checked(Name39(value22[value32].Name23, value23[value32], value26.Name12) * 2);
                        if (value33 > value31)
                            value31 = value33;
                    }
                    return value31;
                }
                    private static long? Name41(string value48) { return default!; }
                    private const int Name40 = 8;
                        private static int Name37(string value34, long value35, long value36)
                {
                    var value37 = checked(value35 * Name40);
                    if (value37 <= int.MaxValue)
                        return (int)value37;
                    throw Name41(value34) is { } value38
                        ? new InvalidOperationException(string.Create(
                            System.Globalization.CultureInfo.InvariantCulture,
                            $"{value34}…1{value38:N0}…2{value36:N0}…3"))
                        : new InvalidOperationException(string.Create(
                            System.Globalization.CultureInfo.InvariantCulture,
                            $"{value34}…4{value37:N0}…5{int.MaxValue:N0}…6"));
                }
                    private static long Name36(string value49, long value50, long value51, long value52, int[] value53, Name4 value54) { return default!; }
                    private static bool Name34(string value55) { return default!; }
                    private static bool Name35(string value56) { return default!; }
                    internal unsafe readonly partial record struct Name54
                    {
                        public Name42.Name55 Name13 { get; init; }
                    }
                    internal unsafe readonly partial record struct Name55
                    {
                        public int Name14 { get; init; }
                    }
                }
                public enum Name43
                {
                    Name56 = 0,
                    Name57 = 1,
                }
                public unsafe readonly partial struct Name44
                {
                    private readonly float value81;
                    private readonly object? value82;
                    private Name44(Name15 value83, bool value84, string? value85, float value86 = default, object? value87 = null)
                    {
                        Name22 = value83;
                        Name86 = value84;
                        Name87 = value85;
                        value81 = value86;
                        value82 = value87;
                    }
                    public Name15 Name22 { get; }
                    public bool Name86 { get; }
                    public string? Name87 { get; }
                    public Name88 Name89 => value82 is Name90 ? Name88.Name91 : Name88.Name92;
                    internal sealed class Name90
                    {
                        internal Name90(double value88) => Name93 = value88;
                        internal double Name93 { get; }
                    }
                    public static Name44 Name94(Name15 value89, string value90) => new(value89, false, value90);
                    public static Name44 Name95(float value91) =>
                        Name130.Name29(value91)
                            ? new(Name15.Name83(), true, null, value86: value91)
                            : Name94(Name15.Name83(), "…1");
                    public float Name26()
                    {
                        if (Name86 && Name22.Name23 == Name24.Name25 && value82 is null)
                            return value81;
                        Name96(Name88.Name92, "…2");
                        return Name97<float>(Name24.Name25, value81);
                    }
                    private void Name96(Name88 value92, string value93)
                    {
                        if (Name89 != value92)
                        {
                            throw new InvalidOperationException(
                                $"…1{Name89}…2{value93}…3");
                        }
                    }
                    private T Name97<T>(Name24 value94, T value95)
                    {
                        Name98(value94);
                        return value95;
                    }
                    private void Name98(Name24 value96)
                    {
                        if (!Name86)
                            throw new InvalidOperationException($"…1{Name87}");
                        if (Name22.Name23 != value96)
                            throw new InvalidOperationException($"…2{value96}…3{Name22.Name23}…4");
                    }
                }
                public enum Name88
                {
                    Name92 = 0,
                    Name91 = 1
                }
                public enum Name6
                {
                    Name58 = 0,
                    Name59 = 1,
                    Name7 = 2,
                }
                internal static unsafe partial class Name8
                {
                    internal static readonly Name99[] Name100 =
                    [
                        new("…1", Name101.Name102, 0),
                        new("…2", Name101.Name102, 1),
                        new("…3", Name101.Name102, 2),
                        new("…4", Name101.Name102, 3),
                    ];
                    private static readonly global::System.Collections.Generic.Dictionary<string, Name99> Name103 = Name104();
                    internal static bool Name9(string? value57) =>
                        value57 is not null && Name103.ContainsKey(value57);
                    private static global::System.Collections.Generic.Dictionary<string, Name99> Name104()
                    {
                        var value97 = new global::System.Collections.Generic.Dictionary<string, Name99>(Name100.Length, StringComparer.Ordinal);
                        foreach (var value98 in Name100)
                            value97.Add(value98.Name105, value98);
                        return value97;
                    }
                }
                internal readonly unsafe partial record struct Name99(string Name105, Name101 Name106, int Name107);
                internal enum Name101
                {
                    Name102
                }
            }

            """";

        private const string Source0575 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0575
            {
                public unsafe partial class Name2 : global::System.IDisposable
                {
            // BEGIN_CITED
                private static int Name1(int value1, int value2)
                {
                    if (value2 < 0 || value1 < 0 || value2 > value1)   // <- MUST-FIRE here
                        return 0;
                    if (value2 > value1 - value2)
                        value2 = value1 - value2;
                    var value3 = 1L;
                    for (var value4 = 1; value4 <= value2; value4++)
                        value3 = checked(value3 * (value1 - value2 + value4) / value4);
                    return checked((int)value3);
                }
            // END_CITED
                    public void Dispose() { }
                }
            }

            """";

        private const string Source0576 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0576
            {
                internal sealed unsafe partial class Name7
                {
            // BEGIN_CITED
                
                
                
                
                internal float Name6(int value1)
                {
                    if (Name1 < 0)   // <- MUST-FIRE here
                        return 0f;
                    var value3 = Name2(out var value2);
                    var value4 = value3;
                    while (value4 > Name3 && Name4[value4] == 0L)
                        value4--;
                    var value5 = value4 - 4 < Name3 ? value4 - 4 : Name3;
                    if (value5 < 0)
                        value5 = 0;
                    var value6 = 0L;
                    for (var value7 = value3 + 1; value7 >= value5; value7--)
                    {
                        var value8 = (value6 << 32) | Name4[value7];
                        Name4[value7] = value8 / value1;
                        value6 = value8 % value1;
                    }
                    var value9 = Name5(Name4, value5, value3 + 1, value6 != 0L);
                    for (var value10 = value5; value10 < Name3; value10++)
                        Name4[value10] = 0L;
                    return value2 ? -value9 : value9;
                }
            // END_CITED
                    internal const int Name20 = 28;
                    internal const int Name21 = -352;
                    private const long Name22 = 0xFFFF_FFFFL;
                    private const int Name23 = 1 << 27;
                    private const float Name24 = 4097f;
                    private static readonly float Name25 = Name34(90);
                    private static readonly float Name26 = Name34(-70);
                    private static readonly float Name27 = Name34(-40);
                    private static readonly float Name28 = Name34(40);
                    private readonly long[] Name29 = new long[Name20];
                    private readonly long[] Name4 = new long[32];
                    private int Name3 = Name20;
                    private int Name1 = -1;
                    private int Name30;
                    internal void Name31(float value20, bool value21) => Name33(value20, 0, value21);
                    internal void Name32(float value20, bool value21)
                    {
                        if (value20 == 0f)
                            return;
                        var value22 = System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(value20) & 0x7fff_ffff);
                        var value23 = value20;
                        var value24 = 0;
                        if (value22 < Name27)
                        {
                            value23 = value20 * Name25;
                            value24 = -180;
                        }
                        else if (value22 > Name28)
                        {
                            value23 = value20 * Name26;
                            value24 = 140;
                        }
                        Name35(value23, value23, out var value25, out var value26);
                        Name33(value25, value24, value21);
                        Name33(value26, value24, value21);
                    }
                    private void Name33(float value20, int value21, bool value22)
                    {
                        if (value20 == 0f)
                            return;
                        var value23 = Name36(Name29, value20, value21, value22);
                        if (value23 < Name3)
                            Name3 = value23;
                        if (value23 + 1 > Name1)
                            Name1 = value23 + 1;
                        if (++Name30 == Name23)
                        {
                            _ = Name37(Name29, Name3, Name1);
                            Name1 += 1;
                            Name30 = 0;
                        }
                    }
                    private static int Name36(long[] value20, float value21, int value22, bool value23)
                    {
                        var value24 = System.BitConverter.SingleToInt32Bits(value21);
                        var value25 = (value24 < 0) != value23;
                        var value26 = (value24 >> 23) & 0xFF;
                        long value27 = value24 & 0x7F_FFFF;
                        int value28;
                        if (value26 == 0)
                        {
                            value28 = -149;
                        }
                        else
                        {
                            value27 |= 1L << 23;
                            value28 = value26 - 150;
                        }
                        var value29 = value28 + value22 - Name21;
                        var value30 = value29 >> 5;
                        var value31 = value29 & 31;
                        var value32 = value27 << value31;
                        var value33 = value32 & Name22;
                        var value34 = value32 >> 32;
                        if (value25)
                        {
                            value20[value30] -= value33;
                            value20[value30 + 1] -= value34;
                        }
                        else
                        {
                            value20[value30] += value33;
                            value20[value30 + 1] += value34;
                        }
                        return value30;
                    }
                    private int Name2(scoped out bool value11)
                    {
                        for (var value20 = Name3; value20 <= Name1; value20++)
                            Name4[value20] = Name29[value20];
                        for (var value20 = Name1 + 1; value20 <= Name1 + 4; value20++)
                            Name4[value20] = 0L;
                        value11 = Name37(Name4, Name3, Name1) < 0L;
                        if (value11)
                        {
                            Name38(Name4, Name3, Name1 + 1);
                            _ = Name37(Name4, Name3, Name1 + 1);
                        }
                        return Name1 + 1;
                    }
                    private static long Name37(long[] value20, int value21, int value22)
                    {
                        var value23 = 0L;
                        for (var value24 = value21; value24 <= value22; value24++)
                        {
                            var value25 = value20[value24] + value23;
                            value23 = value25 >> 32;
                            value20[value24] = value25 & Name22;
                        }
                        value20[value22 + 1] += value23;
                        return value20[value22 + 1];
                    }
                    private static void Name38(long[] value20, int value21, int value22)
                    {
                        for (var value23 = value21; value23 <= value22; value23++)
                            value20[value23] = -value20[value23];
                    }
                    private static float Name5(long[] value12, int value13, int value14, bool value15)
                    {
                        var value20 = value14;
                        while (value20 >= value13 && value12[value20] == 0L)
                            value20--;
                        if (value20 < value13)
                            return 0f;
                        var value21 = 31;
                        while (((value12[value20] >> value21) & 1L) == 0L)
                            value21--;
                        var value22 = Name21 + 32 * value20 + value21;
                        var value23 = value22 - 23 < -149 ? -149 : value22 - 23;
                        var value24 = value22 - value23 + 1;
                        var value25 = value24 > 0 ? Name39(value12, value23, value24) : 0L;
                        var value26 = Name39(value12, value23 - 1, 1) != 0L;
                        var value27 = value15 || Name40(value12, value13, value23 - 1);
                        if (value26 && (value27 || (value25 & 1L) != 0L))
                            value25++;
                        if (value25 == 1L << 24)
                        {
                            value25 = 1L << 23;
                            value23++;
                        }
                        if (value25 >= 1L << 23)
                        {
                            var value28 = value23 + 150;
                            if (value28 >= 255)
                                return float.PositiveInfinity;
                            return System.BitConverter.Int32BitsToSingle((value28 << 23) | (int)(value25 - (1L << 23)));
                        }
                        return System.BitConverter.Int32BitsToSingle((int)value25);
                    }
                    private static long Name39(long[] value20, int value21, int value22)
                    {
                        var value23 = value21 - Name21;
                        var value24 = value23 >> 5;
                        var value25 = value23 & 31;
                        var value26 = (ulong)value20[value24] | ((ulong)value20[value24 + 1] << 32);
                        var value27 = value26 >> value25;
                        if (value25 != 0)
                            value27 |= (ulong)value20[value24 + 2] << (64 - value25);
                        return (long)(value27 & ((1UL << value22) - 1UL));
                    }
                    private static bool Name40(long[] value20, int value21, int value22)
                    {
                        var value23 = value22 - Name21;
                        var value24 = value23 >> 5;
                        var value25 = value23 & 31;
                        if ((value20[value24] & ((1L << value25) - 1L)) != 0L)
                            return true;
                        for (var value26 = value21; value26 < value24; value26++)
                            if (value20[value26] != 0L)
                                return true;
                        return false;
                    }
                    internal void Name41(out float value20)
                    {
                        if (Name1 < 0)
                        {
                            value20 = 0f;
                            return;
                        }
                        var value21 = Name2(out var value22);
                        var value23 = Name5(Name4, Name3, value21, false);
                        value20 = value22 ? -value23 : value23;
                    }
                    private static float Name34(int value20) => System.BitConverter.Int32BitsToSingle((value20 + 127) << 23);
                    private static void Name35(float value20, float value21, out float value22, out float value23)
                    {
                        value22 = value20 * value21;
                        Name42(value20, out var value24, out var value25);
                        Name42(value21, out var value26, out var value27);
                        value23 = ((value24 * value26 - value22) + value24 * value27 + value25 * value26) + value25 * value27;
                    }
                    private static void Name42(float value20, out float value21, out float value22)
                    {
                        var value23 = Name24 * value20;
                        value21 = value23 - (value23 - value20);
                        value22 = value20 - value21;
                    }
                }
                internal static class Name50
                {
                    internal static void Name51(ReadOnlySpan<float> value20, int value21, int value22, bool value23, Span<float> value24)
                    {
                        var value25 = new Name7();
                        for (var value26 = 0; value26 < value21; value26++)
                        {
                            value25.Name31(value20[value26], false);
                            if (value26 >= value22)
                                value25.Name31(value20[value26 - value22], true);
                            if (value26 < value22 - 1)
                                continue;
                            float value27;
                            if (value23)
                                value27 = value25.Name6(value22);
                            else
                                value25.Name41(out value27);
                            value24[value26] = value27;
                        }
                    }
                    internal static void Name52(ReadOnlySpan<float> value20, int value21, int value22, Span<float> value23)
                    {
                        var value24 = new Name7();
                        var value25 = new Name7();
                        for (var value26 = 0; value26 < value21; value26++)
                        {
                            value24.Name31(value20[value26], false);
                            value25.Name32(value20[value26], false);
                            if (value26 >= value22)
                            {
                                value24.Name31(value20[value26 - value22], true);
                                value25.Name32(value20[value26 - value22], true);
                            }
                            if (value26 < value22 - 1)
                                continue;
                            value24.Name41(out var value27);
                            value25.Name41(out var value28);
                            value23[value26] = value28 - value27;
                        }
                    }
                }
            }

            """";

        private const string Source0577 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0577
            {
                internal sealed unsafe partial class Name7
                {
            // BEGIN_CITED
                
                
                
                
                internal float Name6(int value1)
                {
                    if (Name1 < 0)
                        return 0f;
                    var value3 = Name2(out var value2);
                    var value4 = value3;
                    while (value4 > Name3 && Name4[value4] == 0L)
                        value4--;
                    var value5 = value4 - 4 < Name3 ? value4 - 4 : Name3;
                    if (value5 < 0)   // <- MUST-FIRE here
                        value5 = 0;
                    var value6 = 0L;
                    for (var value7 = value3 + 1; value7 >= value5; value7--)
                    {
                        var value8 = (value6 << 32) | Name4[value7];
                        Name4[value7] = value8 / value1;
                        value6 = value8 % value1;
                    }
                    var value9 = Name5(Name4, value5, value3 + 1, value6 != 0L);
                    for (var value10 = value5; value10 < Name3; value10++)
                        Name4[value10] = 0L;
                    return value2 ? -value9 : value9;
                }
            // END_CITED
                    internal const int Name20 = 28;
                    internal const int Name21 = -352;
                    private const long Name22 = 0xFFFF_FFFFL;
                    private const int Name23 = 1 << 27;
                    private const float Name24 = 4097f;
                    private static readonly float Name25 = Name34(90);
                    private static readonly float Name26 = Name34(-70);
                    private static readonly float Name27 = Name34(-40);
                    private static readonly float Name28 = Name34(40);
                    private readonly long[] Name29 = new long[Name20];
                    private readonly long[] Name4 = new long[32];
                    private int Name3 = Name20;
                    private int Name1 = -1;
                    private int Name30;
                    internal void Name31(float value20, bool value21) => Name33(value20, 0, value21);
                    internal void Name32(float value20, bool value21)
                    {
                        if (value20 == 0f)
                            return;
                        var value22 = System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(value20) & 0x7fff_ffff);
                        var value23 = value20;
                        var value24 = 0;
                        if (value22 < Name27)
                        {
                            value23 = value20 * Name25;
                            value24 = -180;
                        }
                        else if (value22 > Name28)
                        {
                            value23 = value20 * Name26;
                            value24 = 140;
                        }
                        Name35(value23, value23, out var value25, out var value26);
                        Name33(value25, value24, value21);
                        Name33(value26, value24, value21);
                    }
                    private void Name33(float value20, int value21, bool value22)
                    {
                        if (value20 == 0f)
                            return;
                        var value23 = Name36(Name29, value20, value21, value22);
                        if (value23 < Name3)
                            Name3 = value23;
                        if (value23 + 1 > Name1)
                            Name1 = value23 + 1;
                        if (++Name30 == Name23)
                        {
                            _ = Name37(Name29, Name3, Name1);
                            Name1 += 1;
                            Name30 = 0;
                        }
                    }
                    private static int Name36(long[] value20, float value21, int value22, bool value23)
                    {
                        var value24 = System.BitConverter.SingleToInt32Bits(value21);
                        var value25 = (value24 < 0) != value23;
                        var value26 = (value24 >> 23) & 0xFF;
                        long value27 = value24 & 0x7F_FFFF;
                        int value28;
                        if (value26 == 0)
                        {
                            value28 = -149;
                        }
                        else
                        {
                            value27 |= 1L << 23;
                            value28 = value26 - 150;
                        }
                        var value29 = value28 + value22 - Name21;
                        var value30 = value29 >> 5;
                        var value31 = value29 & 31;
                        var value32 = value27 << value31;
                        var value33 = value32 & Name22;
                        var value34 = value32 >> 32;
                        if (value25)
                        {
                            value20[value30] -= value33;
                            value20[value30 + 1] -= value34;
                        }
                        else
                        {
                            value20[value30] += value33;
                            value20[value30 + 1] += value34;
                        }
                        return value30;
                    }
                    private int Name2(scoped out bool value11)
                    {
                        for (var value20 = Name3; value20 <= Name1; value20++)
                            Name4[value20] = Name29[value20];
                        for (var value20 = Name1 + 1; value20 <= Name1 + 4; value20++)
                            Name4[value20] = 0L;
                        value11 = Name37(Name4, Name3, Name1) < 0L;
                        if (value11)
                        {
                            Name38(Name4, Name3, Name1 + 1);
                            _ = Name37(Name4, Name3, Name1 + 1);
                        }
                        return Name1 + 1;
                    }
                    private static long Name37(long[] value20, int value21, int value22)
                    {
                        var value23 = 0L;
                        for (var value24 = value21; value24 <= value22; value24++)
                        {
                            var value25 = value20[value24] + value23;
                            value23 = value25 >> 32;
                            value20[value24] = value25 & Name22;
                        }
                        value20[value22 + 1] += value23;
                        return value20[value22 + 1];
                    }
                    private static void Name38(long[] value20, int value21, int value22)
                    {
                        for (var value23 = value21; value23 <= value22; value23++)
                            value20[value23] = -value20[value23];
                    }
                    private static float Name5(long[] value12, int value13, int value14, bool value15)
                    {
                        var value20 = value14;
                        while (value20 >= value13 && value12[value20] == 0L)
                            value20--;
                        if (value20 < value13)
                            return 0f;
                        var value21 = 31;
                        while (((value12[value20] >> value21) & 1L) == 0L)
                            value21--;
                        var value22 = Name21 + 32 * value20 + value21;
                        var value23 = value22 - 23 < -149 ? -149 : value22 - 23;
                        var value24 = value22 - value23 + 1;
                        var value25 = value24 > 0 ? Name39(value12, value23, value24) : 0L;
                        var value26 = Name39(value12, value23 - 1, 1) != 0L;
                        var value27 = value15 || Name40(value12, value13, value23 - 1);
                        if (value26 && (value27 || (value25 & 1L) != 0L))
                            value25++;
                        if (value25 == 1L << 24)
                        {
                            value25 = 1L << 23;
                            value23++;
                        }
                        if (value25 >= 1L << 23)
                        {
                            var value28 = value23 + 150;
                            if (value28 >= 255)
                                return float.PositiveInfinity;
                            return System.BitConverter.Int32BitsToSingle((value28 << 23) | (int)(value25 - (1L << 23)));
                        }
                        return System.BitConverter.Int32BitsToSingle((int)value25);
                    }
                    private static long Name39(long[] value20, int value21, int value22)
                    {
                        var value23 = value21 - Name21;
                        var value24 = value23 >> 5;
                        var value25 = value23 & 31;
                        var value26 = (ulong)value20[value24] | ((ulong)value20[value24 + 1] << 32);
                        var value27 = value26 >> value25;
                        if (value25 != 0)
                            value27 |= (ulong)value20[value24 + 2] << (64 - value25);
                        return (long)(value27 & ((1UL << value22) - 1UL));
                    }
                    private static bool Name40(long[] value20, int value21, int value22)
                    {
                        var value23 = value22 - Name21;
                        var value24 = value23 >> 5;
                        var value25 = value23 & 31;
                        if ((value20[value24] & ((1L << value25) - 1L)) != 0L)
                            return true;
                        for (var value26 = value21; value26 < value24; value26++)
                            if (value20[value26] != 0L)
                                return true;
                        return false;
                    }
                    internal void Name41(out float value20)
                    {
                        if (Name1 < 0)
                        {
                            value20 = 0f;
                            return;
                        }
                        var value21 = Name2(out var value22);
                        var value23 = Name5(Name4, Name3, value21, false);
                        value20 = value22 ? -value23 : value23;
                    }
                    private static float Name34(int value20) => System.BitConverter.Int32BitsToSingle((value20 + 127) << 23);
                    private static void Name35(float value20, float value21, out float value22, out float value23)
                    {
                        value22 = value20 * value21;
                        Name42(value20, out var value24, out var value25);
                        Name42(value21, out var value26, out var value27);
                        value23 = ((value24 * value26 - value22) + value24 * value27 + value25 * value26) + value25 * value27;
                    }
                    private static void Name42(float value20, out float value21, out float value22)
                    {
                        var value23 = Name24 * value20;
                        value21 = value23 - (value23 - value20);
                        value22 = value20 - value21;
                    }
                }
                internal static class Name50
                {
                    internal static void Name51(ReadOnlySpan<float> value20, int value21, int value22, bool value23, Span<float> value24)
                    {
                        var value25 = new Name7();
                        for (var value26 = 0; value26 < value21; value26++)
                        {
                            value25.Name31(value20[value26], false);
                            if (value26 >= value22)
                                value25.Name31(value20[value26 - value22], true);
                            if (value26 < value22 - 1)
                                continue;
                            float value27;
                            if (value23)
                                value27 = value25.Name6(value22);
                            else
                                value25.Name41(out value27);
                            value24[value26] = value27;
                        }
                    }
                    internal static void Name52(ReadOnlySpan<float> value20, int value21, int value22, Span<float> value23)
                    {
                        var value24 = new Name7();
                        var value25 = new Name7();
                        for (var value26 = 0; value26 < value21; value26++)
                        {
                            value24.Name31(value20[value26], false);
                            value25.Name32(value20[value26], false);
                            if (value26 >= value22)
                            {
                                value24.Name31(value20[value26 - value22], true);
                                value25.Name32(value20[value26 - value22], true);
                            }
                            if (value26 < value22 - 1)
                                continue;
                            value24.Name41(out var value27);
                            value25.Name41(out var value28);
                            value23[value26] = value28 - value27;
                        }
                    }
                }
            }

            """";

        private const string Source0578 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0578
            {
                internal unsafe partial class Name5
                {
            // BEGIN_CITED
                
                
                
                private static float Name4(long[] value1, int value2, int value3, bool value4)
                {
                    var value5 = value3;
                    while (value5 >= value2 && value1[value5] == 0L)
                        value5--;
                    if (value5 < value2)   // <- MUST-FIRE here
                        return 0f;
                    var value6 = 31;
                    while (((value1[value5] >> value6) & 1L) == 0L)
                        value6--;
                    var value7 = Name1 + 32 * value5 + value6;
                    var value8 = value7 - 23 < -149 ? -149 : value7 - 23;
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

        private const string Source0579 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0579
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
                    var value8 = value7 - 23 < -149 ? -149 : value7 - 23;
                    var value9 = value7 - value8 + 1;
                    var value10 = value9 > 0 ? Name2(value1, value8, value9) : 0L;
                    var value11 = Name2(value1, value8 - 1, 1) != 0L;
                    var value12 = value4 || Name3(value1, value2, value8 - 1);
                    if (value11 && (value12 || (value10 & 1L) != 0L))
                        value10++;
                    if (value10 == 1L << 24)   // <- MUST-NOT-FIRE here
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
                    private static long Name2(long[] value14, int value15, int value16)
                    {
                        var value170 = value15 - Name1;
                        var value171 = value170 >> 5;
                        var value172 = value170 & 31;
                        var value173 = (ulong)value14[value171] | ((ulong)value14[value171 + 1] << 32);
                        var value174 = value173 >> value172;
                        if (value172 != 0)
                            value174 |= (ulong)value14[value171 + 2] << (64 - value172);
                        return (long)(value174 & ((1UL << value16) - 1UL));
                    }
                    private static bool Name3(long[] value17, int value18, int value19) { return default!; }
                }
            }

            """";

        private const string Source0580 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0580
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
                    var value8 = value7 - 23 < -149 ? -149 : value7 - 23;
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
                        if (value13 >= 255)   // <- MUST-FIRE here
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

        private const string Source0581 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0581
            {
                public static unsafe partial class Name3
                {
            // BEGIN_CITED
                
                
                [MethodImpl(MethodImplOptions.AggressiveOptimization)]
                private static void Name2(
                    ReadOnlySpan<float> value1,
                    ReadOnlySpan<bool> value2,
                    ReadOnlySpan<float> value3,
                    float[] value4,
                    int[] value5,
                    int[] value6,
                    bool value7)
                {
                    var value8 = value1.Length;
                    var value9 = value1;
                    if (value7)
                    {
                        Name1(value1, value4.AsSpan(1, value8));
                        value9 = value4.AsSpan(1, value8);
                    }

                    value4[0] = 0f;
                    value5[0] = -1;
                    var value10 = 0f;
                    var value11 = 0;
                    var value12 = -1;
                    
                    ref var value13 = ref Unsafe.As<bool, byte>(ref MemoryMarshal.GetReference(value2));
                    ref var value14 = ref MemoryMarshal.GetReference(value9);
                    ref var value15 = ref MemoryMarshal.GetReference(value3);
                    ref var value16 = ref MemoryMarshal.GetArrayDataReference(value4);
                    ref var value17 = ref MemoryMarshal.GetArrayDataReference(value5);
                    ref var value18 = ref MemoryMarshal.GetArrayDataReference(value6);
                    for (var value19 = 0; value19 < value8; value19++)
                    {
                        if (Unsafe.Add(ref value15, value19) == 0f)   // <- MUST-NOT-FIRE here
                        {
                            value10 = 0f;
                            value11++;
                        }

                        
                        int value20 = -(int)Unsafe.Add(ref value13, value19);
                        value10 += BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(Unsafe.Add(ref value14, value19)) & value20);
                        value12 = value20 != 0 ? value12 : value19;
                        Unsafe.Add(ref value16, value19 + 1) = value10;
                        Unsafe.Add(ref value17, value19 + 1) = value11;
                        Unsafe.Add(ref value18, value19) = value12;
                    }
                }
            // END_CITED
                    private static void Name1(global::System.ReadOnlySpan<float> value21, global::System.Span<float> value22) { }
                }
            }

            """";

        private const string Source0582 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0582
            {
                public static unsafe partial class Name1
                {
                    internal static float Name2(global::System.ReadOnlySpan<float> value4, global::System.ReadOnlySpan<float> value5)
                    {
                        if (value4.Length <= 1)
                            return float.NaN;
                        return default!;
                    }
                    internal static float Name3(global::System.ReadOnlySpan<float> value6, global::System.ReadOnlySpan<float> value7, global::System.Span<int> value8, global::System.Span<int> value9, global::System.Span<float> value10, global::System.Span<float> value11) { return default!; }
                }
                internal unsafe partial class Name10 : Name11
                {
            // BEGIN_CITED
                protected override float Name9(ReadOnlySpan<float> value1, ReadOnlySpan<float> value2)
                {
                    var value3 = value1.Length;
                    if (value3 <= 1)   // <- MUST-FIRE here
                        return float.NaN;
                    if (value3 <= 24)
                        return Name1.Name2(value1, value2);
                    return Name1.Name3(
                        value1,
                        value2,
                        Name4.Name5(value3)[..value3],
                        Name4.Name6(value3)[..value3],
                        Name4.Name7(value3)[..value3],
                        Name4.Name8(value3)[..value3]);
                }
            // END_CITED
                }
                internal abstract unsafe partial class Name11 : Name12
                {
                    protected abstract float Name9(global::System.ReadOnlySpan<float> value12, global::System.ReadOnlySpan<float> value13);
                    internal override void Name14(object? value14, global::System.Collections.Generic.IReadOnlyList<Name13> value15, int value16, int value17, float value18, global::System.Span<float> value19, global::System.Span<bool> value20) { }
                }
                internal abstract unsafe partial class Name12
                {
                    internal abstract void Name14(object? value21, global::System.Collections.Generic.IReadOnlyList<Name13> value22, int value23, int value24, float value25, global::System.Span<float> value26, global::System.Span<bool> value27);
                }
                public unsafe readonly partial struct Name13
                {
                }
                internal static unsafe partial class Name4
                {
                    internal static global::System.Span<float> Name7(int value28) { return default!; }
                    internal static global::System.Span<float> Name8(int value29) { return default!; }
                    internal static global::System.Span<int> Name5(int value30) { return default!; }
                    internal static global::System.Span<int> Name6(int value31) { return default!; }
                }
            }

            """";

        private const string Source0583 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0583
            {
                internal static unsafe partial class Name1
                {
                    internal static global::System.Span<float> Name2(int value15) { return new float[value15]; }
                    internal static global::System.Span<float> Name5(int value16) { return new float[value16]; }
                }
                internal unsafe partial class Name12 : Name13
                {
            // BEGIN_CITED
                protected override float Name11(ReadOnlySpan<float> value1, ReadOnlySpan<float> value2)
                {
                    var value3 = checked((int)((long)value1.Length * (value1.Length - 1L) / 2L));
                    if (value3 == 0)   // <- MUST-FIRE here
                        return float.NaN;
                    var value4 = Name1.Name2(value3);
                    var value5 = 0;
                    for (var value6 = 0; value6 < value1.Length; value6++)
                    {
                        var value7 = value1[value6];
                        var value8 = value2[value6];
                        for (var value9 = value6 + 1; value9 < value1.Length; value9++)
                        {
                            var value10 = value1[value9] - value7;
                            if (!Name3.Name4(value10))
                                return float.NaN;
                            if (value10 != 0f)
                            {
                                var value11 = value2[value9] - value8;
                                var value12 = value11 / value10;
                                if (!Name3.Name4(value11) || !Name3.Name4(value12))
                                    return float.NaN;
                                value4[value5++] = value12;
                            }
                        }
                    }

                    if (value5 == 0)
                        return float.NaN;
                    var value13 = value4[..value5];
                    var value14 = Name1.Name5(value5)[..value5];
                    Name6.Name7(value13, value14, Name6.Name8);
                    return Name9.Name10(value13, 0.5f);
                }
            // END_CITED
                }
                internal abstract unsafe partial class Name13 : Name14
                {
                    protected abstract float Name11(global::System.ReadOnlySpan<float> value17, global::System.ReadOnlySpan<float> value18);
                    internal sealed override void Name16(object? value19, global::System.Collections.Generic.IReadOnlyList<Name15> value20, int value21, int value22, float value23, global::System.Span<float> value24, global::System.Span<bool> value25)
                    {
                        var value42 = value20[0].Name18().Span;
                        var value43 = value20[1].Name18().Span;
                        for (var value44 = 0; value44 < value22 - 1; value44++)
                        {
                            if (!value24.IsEmpty)
                                value24[value44] = value23;
                            if (!value25.IsEmpty)
                                value25[value44] = false;
                        }

                        for (var value45 = value22 - 1; value45 < value21; value45++)
                        {
                            var value46 = value45 - value22 + 1;
                            var value47 = Name11(value42.Slice(value46, value22), value43.Slice(value46, value22));
                            var value48 = float.IsFinite(value47);
                            if (!value24.IsEmpty)
                                value24[value45] = value48 ? value47 : value23;
                            if (!value25.IsEmpty)
                                value25[value45] = value48;
                        }
                    }
                }
                internal abstract unsafe partial class Name14
                {
                    internal abstract void Name16(object? value26, global::System.Collections.Generic.IReadOnlyList<Name15> value27, int value28, int value29, float value30, global::System.Span<float> value31, global::System.Span<bool> value32);
                }
                public unsafe readonly partial struct Name15
                {
                    private readonly float[] Name17;
                    public Name15(float[] value41) { Name17 = value41; }
                    public ReadOnlyMemory<float> Name18() { return Name17; }
                }
                internal static unsafe partial class Name3
                {
                    public static bool Name4(float value33) { return float.IsFinite(value33); }
                }
                internal static unsafe partial class Name6
                {
                    public static int Name8(float value34, float value35) { return value34.CompareTo(value35); }
                    internal static void Name7<TParam1>(global::System.Span<TParam1> value36, global::System.Span<TParam1> value37, global::System.Comparison<TParam1> value38) { MemoryExtensions.Sort(value36, value38); }
                }
                public static unsafe partial class Name9
                {
                    internal static float Name10(global::System.ReadOnlySpan<float> value39, float value40) { return default!; }
                }
            }

            """";

        private const string Source0584 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0584
            {
                internal static unsafe partial class Name1
                {
                    internal static global::System.Span<float> Name2(int value15) { return default!; }
                    internal static global::System.Span<float> Name5(int value16) { return default!; }
                }
                internal unsafe partial class Name12 : Name13
                {
            // BEGIN_CITED
                protected override float Name11(ReadOnlySpan<float> value1, ReadOnlySpan<float> value2)
                {
                    var value3 = checked((int)((long)value1.Length * (value1.Length - 1L) / 2L));
                    if (value3 == 0)
                        return float.NaN;
                    var value4 = Name1.Name2(value3);
                    var value5 = 0;
                    for (var value6 = 0; value6 < value1.Length; value6++)
                    {
                        var value7 = value1[value6];
                        var value8 = value2[value6];
                        for (var value9 = value6 + 1; value9 < value1.Length; value9++)
                        {
                            var value10 = value1[value9] - value7;
                            if (!Name3.Name4(value10))
                                return float.NaN;
                            if (value10 != 0f)
                            {
                                var value11 = value2[value9] - value8;
                                var value12 = value11 / value10;
                                if (!Name3.Name4(value11) || !Name3.Name4(value12))
                                    return float.NaN;
                                value4[value5++] = value12;
                            }
                        }
                    }

                    if (value5 == 0)   // <- MUST-FIRE here
                        return float.NaN;
                    var value13 = value4[..value5];
                    var value14 = Name1.Name5(value5)[..value5];
                    Name6.Name7(value13, value14, Name6.Name8);
                    return Name9.Name10(value13, 0.5f);
                }
            // END_CITED
                }
                internal abstract unsafe partial class Name13 : Name14
                {
                    protected abstract float Name11(global::System.ReadOnlySpan<float> value17, global::System.ReadOnlySpan<float> value18);
                    internal override void Name16(object? value19, global::System.Collections.Generic.IReadOnlyList<Name15> value20, int value21, int value22, float value23, global::System.Span<float> value24, global::System.Span<bool> value25) { }
                }
                internal abstract unsafe partial class Name14
                {
                    internal abstract void Name16(object? value26, global::System.Collections.Generic.IReadOnlyList<Name15> value27, int value28, int value29, float value30, global::System.Span<float> value31, global::System.Span<bool> value32);
                }
                public unsafe readonly partial struct Name15
                {
                }
                internal static unsafe partial class Name3
                {
                    public static bool Name4(float value33) { return default!; }
                }
                internal static unsafe partial class Name6
                {
                    public static int Name8(float value34, float value35) { return default!; }
                    internal static void Name7<TParam1>(global::System.Span<TParam1> value36, global::System.Span<TParam1> value37, global::System.Comparison<TParam1> value38) { }
                }
                public static unsafe partial class Name9
                {
                    internal static float Name10(global::System.ReadOnlySpan<float> value39, float value40) { return default!; }
                }
            }

            """";

        private const string Source0585 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0585
            {
                public unsafe readonly partial struct Name1
                {
                    public Name6 Name7 { get; }
                    public bool Name33 { get; }
                    public static Name1 Name8(float value50, Name62 value51 = default) { return default!; }
                }
                public unsafe partial class Name11
                {
                    private readonly Name63 Name37 = default!;
                    private readonly global::System.Collections.Generic.List<Name11.Name31> Name30 = default!;
                    private readonly global::System.Collections.Generic.List<(string Name67, int Name68)> Name36 = default!;
                    private readonly global::System.Collections.Generic.HashSet<string> Name29 = default!;
                    private readonly global::System.Collections.Generic.HashSet<string> Name35 = default!;
                    public Name11(Name63 value52) { }
                            public int Name15(string value25, Name6 value26)
                {
                    value25 = Name28(value25, nameof(value25));
                    if (!Name29.Add(value25))
                        throw new ArgumentException($"…1{value25}…2", nameof(value25));
                    Name30.Add(Name31.Name32(value25, value26));
                    return Name30.Count - 1;
                }
                            public int Name16(Name1 value27)
                {
                    if (!value27.Name33)
                        throw new ArgumentException("…1", nameof(value27));
                    Name30.Add(Name31.Name34(value27));
                    return Name30.Count - 1;
                }
                            public int Name18(string value30, int value31 = 1, params int[] value32)
                {
                    ArgumentNullException.ThrowIfNull(value32);
                    var value33 = Name37.Name38(value30, value31);
                    for (var value34 = 0; value34 < value32.Length; value34++)
                        if (value32[value34] < 0 || value32[value34] >= Name30.Count)
                            throw new ArgumentOutOfRangeException(nameof(value32), "…1");
                    var value36 = Name39.Name40(value32, value35 => Name30[value35].Name41);
                    var value37 = value33.Name42(value36);
                    if (value33.Name43 is { } value38)
                    {
                        var value40 = Name39.Name40(
                            value32,
                            value39 => Name30[value39].Name44 == Name45.Name46 ? (Name1?)Name30[value39].Name47 : null);
                        value37 = value38(value37, value36, value40);
                    }
                    Name30.Add(Name31.Name48(value33, value32, value37));
                    return Name30.Count - 1;
                }
                            public Name11 Name17(string value28, int value29)
                {
                    value28 = Name28(value28, nameof(value28));
                    if ((uint)value29 >= (uint)Name30.Count)
                        throw new ArgumentOutOfRangeException(nameof(value29));
                    if (!Name35.Add(value28))
                        throw new ArgumentException($"…1{value28}…2", nameof(value28));
                    Name36.Add((value28, value29));
                    return this;
                }
                            public Name49 Name22()
                {
                    if (Name36.Count == 0)
                        throw new InvalidOperationException("…1");
                    return new Name49(Name30, Name36);
                }
                        private static string Name28(string value41, string value42) =>
                    string.IsNullOrWhiteSpace(value41)
                        ? throw new ArgumentException("…1", value42)
                        : value41.Trim();
                    internal unsafe partial class Name31
                    {
                        public Name11.Name45 Name44 { get; }
                        public Name6 Name41 { get; }
                        public Name1 Name47 { get; }
                        public static Name11.Name31 Name32(string value53, Name6 value54) { return default!; }
                        public static Name11.Name31 Name34(Name1 value55) { return default!; }
                        public static Name11.Name31 Name48(Name50 value56, int[] value57, Name6 value58) { return default!; }
                    }
                    internal enum Name45
                    {
                        Name69 = 0,
                        Name46 = 1,
                        Name70 = 2,
                    }
                }
                public static unsafe partial class Name12
                {
                    public static Name63 Name13 { get; }
                }
                public unsafe partial class Name2
                {
                    public Name64 Name21(Name49 value59, global::System.Collections.Generic.IReadOnlyDictionary<string, Name1>? value60 = default) { return default!; }
                }
                internal unsafe partial record Name25
                {
                    public Name61 Name4 { get; init; }
                    public Name50 Name10 { get; init; }
                }
                internal static unsafe partial class Name26
                {
                    private static readonly global::System.Collections.Generic.HashSet<string> Name147 = new(StringComparer.Ordinal)
                    {
                        "…1",
                        "…2",
                        "…3"
                    };
                    private static readonly Name148[] Name149 =
                    [
                        new(() => new Name50("…1", 1, 1, Name150), [true]),
                        new(() => new Name50("…2", 1, 2, Name150), [true, false]),
                        new(() => new Name50("…3", 1, 1, Name150), [true]),
                        new(() => new Name50("…4", 1, 3, Name150), [true, false, false]),
                    ];
                    private static readonly Lazy<Name25[]> Name151 = new(Name152);
                    internal static global::System.Collections.Generic.IReadOnlyList<Name25> Name153 => Name151.Value;
                    private static Name6 Name150(global::System.Collections.Generic.IReadOnlyList<Name6> value140) { return default!; }
                    internal static bool Name27(string value61, scoped out Name25 value62)
                    {
                        var value141 = Name153;
                        for (var value142 = 0; value142 < value141.Count; value142++)
                        {
                            var value143 = value141[value142].Name4.Name142;
                            if (value143 is not null &&
                                (value143 is Name144 || Name147.Contains(value141[value142].Name4.Name141.Name19)) &&
                                string.Equals(value141[value142].Name10.Name59, value61, StringComparison.Ordinal))
                            {
                                value62 = value141[value142];
                                return true;
                            }
                        }
                        value62 = null!;
                        return false;
                    }
                    private static Name25[] Name152()
                    {
                        var value144 = Name149;
                        var value145 = new Name25[value144.Length];
                        for (var value146 = 0; value146 < value144.Length; value146++)
                            value145[value146] = Name154(value144[value146]);
                        return value145;
                    }
                    private static Name25 Name154(Name148 value147)
                    {
                        var value148 = value147.Name155();
                        var value149 = new Name61(value148, value147.Name156, Name157(value148.Name19));
                        return new Name25
                        {
                            Name4 = value149,
                            Name10 = new Name50($"…1{value148.Name19}", 1, value149.Name143, Name150),
                        };
                    }
                    private static Name140? Name157(string value150) => value150 switch
                    {
                        "…1" => new Name145(),
                        "…2" => new Name146(),
                        "…3" => new Name144(),
                        _ => null
                    };
                }
                internal sealed unsafe partial record Name148(global::System.Func<Name50> Name155, bool[] Name156);
                internal static unsafe partial class Name39
                {
                    public static TParam1[] Name40<TParam2, TParam1>(global::System.Collections.Generic.IReadOnlyList<TParam2> value63, global::System.Func<TParam2, TParam1> value64) { return default!; }
                }
                public unsafe partial class Name49
                {
                    internal Name49(global::System.Collections.Generic.IReadOnlyList<Name11.Name31> value65, global::System.Collections.Generic.IReadOnlyList<(string Name67, int Name68)> value66) { }
                }
                public unsafe partial class Name50
                {
                    private readonly Name66 Name54;
                    public Name50(string value130, int value131, int value132, Name66 value133)
                    {
                        if (string.IsNullOrWhiteSpace(value130))
                            throw new ArgumentException("…1", nameof(value130));
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value131);
                        ArgumentOutOfRangeException.ThrowIfNegative(value132);
                        ArgumentNullException.ThrowIfNull(value133);
                        Name19 = value130.Trim();
                        Name20 = value131;
                        Name14 = value132;
                        Name54 = value133;
                    }
                    public string Name19 { get; }
                    public int Name20 { get; }
                    public int Name14 { get; }
                    public string Name59 => $"{Name19}…1{Name20}";
                    public Name65? Name53 { get; }
                    internal global::System.Func<Name6, global::System.Collections.Generic.IReadOnlyList<Name6>, global::System.Collections.Generic.IReadOnlyList<Name1?>, Name6>? Name43 { get; set; }
                            public Name6 Name42(IReadOnlyList<Name6> value47)
                {
                    ArgumentNullException.ThrowIfNull(value47);
                    Name52(value47.Count);
                    if (Name53 is not { } value48)
                        return Name54(value47);
                    if (Name55.Name56(value48, value47, out var value49) == Name57.Name58)
                        return value49;
                    
                    _ = Name54(value47);
                    throw new InvalidOperationException($"…1{Name59}…2");
                }
                    private void Name52(int value67) { }
                }
                public static unsafe partial class Name55
                {
                    internal static Name57 Name56(Name65 value68, global::System.Collections.Generic.IReadOnlyList<Name6> value69, scoped out Name6 value70) { value70 = default!; return default!; }
                }
                internal enum Name57
                {
                    Name58 = 0,
                    Name71 = 1,
                    Name72 = 2,
                    Name73 = 3,
                    Name74 = 4,
                    Name75 = 5,
                    Name76 = 6,
                    Name77 = 7,
                }
                public unsafe readonly partial record struct Name6
                {
                }
                public static unsafe partial class Name60
                {
            // BEGIN_CITED
                    public static IReadOnlyList<Name1> Name24(
                    Name2 value1,
                    Name1 value2,
                    string value3,
                    IReadOnlyList<Name1> value4,
                    IReadOnlyList<int> value5,
                    float value6)
                {
                    ArgumentNullException.ThrowIfNull(value1);
                    ArgumentNullException.ThrowIfNull(value3);
                    ArgumentNullException.ThrowIfNull(value4);
                    ArgumentNullException.ThrowIfNull(value5);
                    var value7 = Name3(value3);
                    var value8 = value7.Name4.Name5 - 1;
                    if (value4.Count != value8)
                    {
                        throw new ArgumentException(
                            $"…1{value3}…2{value8}…3{value4.Count}…4",
                            nameof(value4));
                    }
                    if (value5.Count == 0)   // <- MUST-FIRE here
                        return [];

                    var value9 = new Name6[value7.Name4.Name5];
                    value9[0] = value2.Name7;
                    for (var value10 = 0; value10 < value8; value10++)
                        value9[value10 + 1] = value4[value10].Name7;
                    var value11 = Name1.Name8(value6, value7.Name4.Name9(value9));
                    var value12 = value7.Name10;
                    var value13 = new Dictionary<string, Name1>(StringComparer.Ordinal) { ["…5"] = value2, ["…6"] = value11 };
                    var value14 = new Name11(Name12.Name13);
                    var value15 = new int[value12.Name14];
                    value15[0] = value14.Name15("…7", value2.Name7);
                    for (var value16 = 0; value16 < value8; value16++)
                    {
                        var value17 = $"…8{value16}";
                        value13[value17] = value4[value16];
                        value15[value16 + 1] = value14.Name15(value17, value4[value16].Name7);
                    }
                    value15[^1] = value14.Name15("…9", value11.Name7);
                    for (var value18 = 0; value18 < value5.Count; value18++)
                    {
                        value15[^2] = value14.Name16(Name1.Name8(value5[value18]));
                        value14.Name17($"…10{value18}", value14.Name18(value12.Name19, value12.Name20, value15));
                    }
                    using var value19 = value1.Name21(value14.Name22(), value13);
                    var value20 = value19.Name23(value13);
                    var value21 = new Name1[value5.Count];
                    for (var value22 = 0; value22 < value5.Count; value22++)
                        value21[value22] = value20[$"…11{value22}"];
                    return value21;
                }
            // END_CITED
                        private static Name25 Name3(string value23) =>
                    Name26.Name27(value23, out var value24)
                        ? value24
                        : throw new ArgumentException(
                            $"…1{value23}…2",
                            nameof(value23));
                }
                internal sealed unsafe partial class Name61
                {
                    private readonly Name50 value134;
                    private readonly bool[] value135;
                    private readonly Name140? value136;
                    internal Name61(Name50 value137, bool[] value138, Name140? value139 = null)
                    {
                        if (value138.Length != value137.Name14)
                            throw new ArgumentException("…1", nameof(value138));
                        value134 = value137;
                        value135 = value138;
                        value136 = value139;
                    }
                    internal Name50 Name141 => value134;
                    internal Name140? Name142 => value136;
                    internal int Name5 => value134.Name14;
                    internal int Name143 => value134.Name14 + 2;
                    internal Name62 Name9(global::System.Collections.Generic.IReadOnlyList<Name6> value71) { return default!; }
                }
                internal abstract unsafe partial class Name140
                {
                }
                internal sealed unsafe partial class Name144 : Name140
                {
                }
                internal sealed unsafe partial class Name145 : Name140
                {
                }
                internal sealed unsafe partial class Name146 : Name140
                {
                }
                public unsafe readonly partial record struct Name62
                {
                }
                public unsafe partial class Name63
                {
                    private readonly global::System.Collections.Generic.Dictionary<string, Name50> Name51 = default!;
                            public Name50 Name38(string value43, int value44 = 1)
                {
                    var value45 = $"{value43}…1{value44}";
                    return Name51.TryGetValue(value45, out var value46)
                        ? value46
                        : throw new KeyNotFoundException($"…2{value45}…3");
                }
                }
                public unsafe partial class Name64 : global::System.IDisposable
                {
                    public global::System.Collections.Generic.IReadOnlyDictionary<string, Name1> Name23(global::System.Collections.Generic.IReadOnlyDictionary<string, Name1> value72) { return default!; }
                    public void Dispose() { }
                }
                public unsafe partial record Name65
                {
                }
                public unsafe delegate Name6 Name66(global::System.Collections.Generic.IReadOnlyList<Name6> value73);
            }

            """";

        private const string Source0586 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0586
            {
                internal static unsafe partial class Name3
                {
                    public static float Name4(float value4, float value5) { return default!; }
                }
                public static unsafe partial class Name6
                {
                    private unsafe partial class Name2 : global::System.IO.IOException
                    {
                        public Name2() { }
                    }
                    private unsafe partial class Name7 : global::System.IO.Stream
                    {
            // BEGIN_CITED
                    private int Name5(int value1)
                    {
                        if (value1 == 0)   // <- MUST-FIRE here
                            return 0;
                        var value3 = value2 - Name1;
                        if (value3 < 0)
                            throw new Name2();
                        return (int)Name3.Name4(value1, value3 + 1);
                    }
            // END_CITED
                        private readonly int value2;
                        public long Name1 { get; set; }
                        public override bool CanRead { get; }
                        public override bool CanSeek { get; }
                        public override bool CanWrite { get; }
                        public override long Length { get; }
                        public override long Position { get; set; }
                        public override int Read(byte[] value6, int value7, int value8) { return default!; }
                        public override void Flush() { }
                        public override long Seek(long value9, global::System.IO.SeekOrigin value10) { return default!; }
                        public override void SetLength(long value11) { }
                        public override void Write(byte[] value12, int value13, int value14) { }
                    }
                }
            }

            """";

        private const string Source0587 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0587
            {
                public static unsafe partial class Name4
                {
                    private unsafe partial class Name5 : global::System.IO.Stream
                    {
            // BEGIN_CITED
                    public override int Read(Span<byte> value1)
                    {
                        if (value1.Length == 0 || Name1.IsEmpty)   // <- MUST-FIRE here
                            return 0;
                        var value2 = (int)Math.Min(value1.Length, Name1.Length);
                        Name1.Slice(0, value2).CopyTo(value1);
                        Name1 = Name1.Slice(value2);
                        return value2;
                    }
            // END_CITED
                        private global::System.Buffers.ReadOnlySequence<byte> Name1;
                        public override bool CanRead { get; }
                        public override bool CanSeek { get; }
                        public override bool CanWrite { get; }
                        public override long Length { get; }
                        public override long Position { get; set; }
                        public override int Read(byte[] value5, int value6, int value7) { return default!; }
                        public override void Flush() { }
                        public override long Seek(long value8, global::System.IO.SeekOrigin value9) { return default!; }
                        public override void SetLength(long value10) { }
                        public override void Write(byte[] value11, int value12, int value13) { }
                    }
                }
            }

            """";

        private const string Source0588 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0588
            {
                internal static unsafe partial class Name2
                {
            // BEGIN_CITED
                
                
                internal static long Name1(Span<float> value1, Span<float> value2)
                {
                    var value3 = value1.Length;
                    if (value3 < 2)   // <- MUST-FIRE here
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
                        if (value12 >= value3 - value12)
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

        private const string Source0589 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_0589
            {
                internal static unsafe partial class Name1
                {
                    public const float Name2 = 16777216f;
                    public static float Name3 { get; }
                }
                public static unsafe partial class Name7
                {
            // BEGIN_CITED
                private static float Name6(float value1)
                {
                    
                    if (value1 == 0f)
                        return value1;
                    var value2 = 1f;
                    var value3 = value1;
                    if (value3 < 0f)   // <- MUST-NOT-FIRE here
                    {
                        value2 = -1f;
                        value3 = -value3;
                    }
                    
                    if (!(value3 <= Name1.Name2))
                        return Name1.Name3;
                    var value4 = Name4(value3);
                    var value5 = Name5(value3, value4);
                    var value6 = value4 & 3;
                    if ((value6 & 2) != 0)
                        value2 = -value2;
                    var value7 = value5 * value5;
                    if ((value6 & 1) != 0)
                    {
                        var value8 = (((((
                            -0.0000000000113585365213876817300f * value7 +
                            0.00000000208757008419747316778f) * value7 -
                            0.000000275573141792967388112f) * value7 +
                            0.0000248015872888517045348f) * value7 -
                            0.00138888888888730564116f) * value7 +
                            0.0416666666666665929218f);
                        return value2 * (1f - 0.5f * value7 + value7 * value7 * value8);
                    }
                    var value9 = (((((
                        0.000000000158962301576546568060f * value7 -
                        0.0000000250507477628578072866f) * value7 +
                        0.00000275573136213857245213f) * value7 -
                        0.000198412698295895385996f) * value7 +
                        0.00833333333332211858878f) * value7 -
                        0.166666666666666307295f);
                    return value2 * (value5 + value5 * value7 * value9);
                }
            // END_CITED
                    private static int Name4(float value10) { return default!; }
                    private static float Name5(float value11, int value12) { return default!; }
                }
            }

            """";

        [Fact(DisplayName = "CC-0540")]
        public Task CC0540Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0540",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0540);

        [Fact(DisplayName = "CC-0541")]
        public Task CC0541Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0541",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0541);

        [Fact(DisplayName = "CC-0542")]
        public Task CC0542Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0542",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0542);

        [Fact(DisplayName = "CC-0543")]
        public Task CC0543Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0543",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0543);

        [Fact(DisplayName = "CC-0544")]
        public Task CC0544Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0544",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0544);

        [Fact(DisplayName = "CC-0545")]
        public Task CC0545Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0545",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0545);

        [Fact(DisplayName = "CC-0546")]
        public Task CC0546Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0546",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0546);

        [Fact(DisplayName = "CC-0547")]
        public Task CC0547Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0547",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0547);

        [Fact(DisplayName = "CC-0548")]
        public Task CC0548Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0548",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0548);

        [Fact(DisplayName = "CC-0549")]
        public Task CC0549Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0549",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0549);

        [Fact(DisplayName = "CC-0550")]
        public Task CC0550Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0550",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0550);

        [Fact(DisplayName = "CC-0551")]
        public Task CC0551Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0551",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0551);

        [Fact(DisplayName = "CC-0552")]
        public Task CC0552Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0552",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0552);

        [Fact(DisplayName = "CC-0553")]
        public Task CC0553Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0553",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0553);

        [Fact(DisplayName = "CC-0554")]
        public Task CC0554Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0554",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0554);

        // Overwatch 20 Dec: removing the single guard sends m=0/m=1 to -Pi (carried generic callers/callees), so it is not unnecessary.
        [Fact(DisplayName = "CC-0555")]
        public Task CC0555Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0555",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0555);

        // Overwatch 20 Dec: removing the single guard sends m=0/m=1 to -Pi (carried generic callers/callees), so it is not unnecessary.
        [Fact(DisplayName = "CC-0556")]
        public Task CC0556Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0556",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source0556);

        [Fact(DisplayName = "CC-0557")]
        public Task CC0557Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0557",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0557);

        [Fact(DisplayName = "CC-0558")]
        public Task CC0558Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0558",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0558);

        [Fact(DisplayName = "CC-0559")]
        public Task CC0559Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0559",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0559);

        [Fact(DisplayName = "CC-0560")]
        public Task CC0560Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0560",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0560);

        [Fact(DisplayName = "CC-0561")]
        public Task CC0561Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0561",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0561);

        [Fact(DisplayName = "CC-0562")]
        public Task CC0562Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0562",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0562);

        [Fact(DisplayName = "CC-0563")]
        public Task CC0563Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0563",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0563);

        [Fact(DisplayName = "CC-0564")]
        public Task CC0564Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0564",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0564);

        [Fact(DisplayName = "CC-0565")]
        public Task CC0565Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0565",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0565);

        [Fact(DisplayName = "CC-0566")]
        public Task CC0566Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0566",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0566);

        [Fact(DisplayName = "CC-0567")]
        public Task CC0567Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0567",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0567);

        [Fact(DisplayName = "CC-0568")]
        public Task CC0568Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0568",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0568);

        [Fact(DisplayName = "CC-0569")]
        public Task CC0569Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0569",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0569);

        [Fact(DisplayName = "CC-0570")]
        public Task CC0570Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0570",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0570);

        [Fact(DisplayName = "CC-0571")]
        public Task CC0571Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0571",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0571);

        [Fact(DisplayName = "CC-0572")]
        public Task CC0572Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0572",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0572);

        [Fact(DisplayName = "CC-0573")]
        public Task CC0573Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0573",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0573);

        [Fact(DisplayName = "CC-0574")]
        public Task CC0574Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0574",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0574);

        [Fact(DisplayName = "CC-0575")]
        public Task CC0575Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0575",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0575);

        [Fact(DisplayName = "CC-0576")]
        public Task CC0576Async() =>
            // 22 Dec 2026 (Overwatch mutual-guards ruling): early return runs on empty accumulator while later never-running clamp is reported.
            CanonicalCaseHarness.VerifyAsync(
                "CC-0576",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0576);

        [Fact(DisplayName = "CC-0577")]
        public Task CC0577Async() =>
            CanonicalCaseHarness.VerifyAsync(
                // 22 Dec 2026 (Overwatch mutual-guards ruling): never-running clamp reported when paired with empty-accumulator early return.
                "CC-0577",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0577);

        [Fact(DisplayName = "CC-0578")]
        public Task CC0578Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0578",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0578);

        [Fact(DisplayName = "CC-0579")]
        public Task CC0579Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0579",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0579);

        [Fact(DisplayName = "CC-0580")]
        public Task CC0580Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0580",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0580);

        [Fact(DisplayName = "CC-0581")]
        public Task CC0581Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0581",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0581);

        [Fact(DisplayName = "CC-0582")]
        public Task CC0582Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0582",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0582);

        [Fact(DisplayName = "CC-0583")]
        public Task CC0583Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0583",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0583);

        [Fact(DisplayName = "CC-0584")]
        public Task CC0584Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0584",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0584);

        [Fact(DisplayName = "CC-0585")]
        public Task CC0585Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0585",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0585);

        [Fact(DisplayName = "CC-0586")]
        public Task CC0586Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0586",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source0586);

        [Fact(DisplayName = "CC-0587")]
        public Task CC0587Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0587",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0587);

        [Fact(DisplayName = "CC-0588")]
        public Task CC0588Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0588",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass12NotClass3,
                Source0588);

        [Fact(DisplayName = "CC-0589")]
        public Task CC0589Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-0589",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source0589);
    }
}
