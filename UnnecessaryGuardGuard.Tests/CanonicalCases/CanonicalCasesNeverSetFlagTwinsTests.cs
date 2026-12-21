using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// The never-set-flag twins of CC-1032 and CC-1008 (Overwatch, 20 Dec): the same zero-size early return, but the counter write behind the callee's
    /// flag is dead because nothing in the compilation sets the flag (a get-only property). The early return loses nothing, so it is no Class 3 Warning.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNeverSetFlagTwinsTests
    {
        // CC-1513: CC-1032's code with a flag no code sets
        private const string Source1513 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1513
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name4 { get; } = false;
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
                    if (value2 == 0)   // <- MUST-NOT-FIRE here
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

        // CC-1514: CC-1008's code with a flag no code sets
        private const string Source1514 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1514
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name20 { get; } = false;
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
                    if (value1.IsEmpty) return;   // <- MUST-NOT-FIRE here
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

        // CC-1515: CC-1513's code with a reflection lookup by name in the compilation: a reflection route can reach the flag, so it is not fixed and the finding stays
        private const string Source1515 =
            """"
            using System;
            using System.Buffers;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Concurrent;
            using System.Collections.Frozen;
            using System.Collections.Generic;
            using System.Collections.Immutable;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.IO.MemoryMappedFiles;
            using System.Linq;
            using System.Numerics;
            using System.Runtime;
            using System.Runtime.CompilerServices;
            using System.Runtime.ExceptionServices;
            using System.Runtime.InteropServices;
            using System.Runtime.Intrinsics;
            using System.Runtime.Intrinsics.X86;
            using System.Security.Cryptography;
            using System.Text;
            using System.Text.Json;
            using System.Text.RegularExpressions;
            using System.Threading;
            using System.Threading.Tasks;
            using System.Xml;
            namespace CanonicalCase_1515
            {
                internal static unsafe partial class Name1
                {
                    internal static bool Name4 { get; } = false;
                internal static object Name16() => typeof(Name1).GetProperty("Name4");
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

        [Fact(DisplayName = "CC-1513")]
        public Task CC1513Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1513",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1513);

        [Fact(DisplayName = "CC-1514")]
        public Task CC1514Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1514",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1514);

        [Fact(DisplayName = "CC-1515")]
        public Task CC1515Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1515",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source1515);
    }
}
