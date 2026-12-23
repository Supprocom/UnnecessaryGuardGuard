using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // A field nothing writes holds 0, so the check after it never fires; and the ways something else sets the field.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNeverSetFormsTests
    {
        // CC-1766: Nothing writes _size, so n is 4 and the check never fires.
        private const string Source1766 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1766
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run() => new T().Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1766")]
        public Task CC1766Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1766",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1766);

        // CC-1767: The JSON reader fills the private field that carries [JsonInclude].
        private const string Source1767 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1767
            {
                // BEGIN_CITED
                internal sealed class T { [JsonInclude] private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(string j) => JsonSerializer.Deserialize<T>(j)!.Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1767")]
        public Task CC1767Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1767",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1767);

        // CC-1768: The JSON reader fills the public field, since IncludeFields is on.
        private const string Source1768 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1768
            {
                // BEGIN_CITED
                internal sealed class T { public int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(string j) => JsonSerializer.Deserialize<T>(j, new JsonSerializerOptions { IncludeFields = true })!.Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1768")]
        public Task CC1768Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1768",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1768);

        // CC-1769: MemoryMarshal.Read copies the caller's bytes into the struct.
        private const string Source1769 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1769
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(byte[] b) => MemoryMarshal.Read<T>(b).Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1769")]
        public Task CC1769Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1769",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1769);

        // CC-1770: MemoryMarshal.Cast reads the caller's bytes as the struct.
        private const string Source1770 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1770
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(ReadOnlySpan<byte> b) => MemoryMarshal.Cast<byte, T>(b)[0].Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1770")]
        public Task CC1770Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1770",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1770);

        // CC-1771: The pointer cast reads the caller's bytes as the struct.
        private const string Source1771 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1771
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static unsafe class U { public static int Run(byte* b) => ((T*)b)->Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1771")]
        public Task CC1771Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1771",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1771);

        // CC-1772: Unsafe.As reads the caller's bytes as the struct.
        private const string Source1772 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1772
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(ref byte b) => Unsafe.As<byte, T>(ref b).Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1772")]
        public Task CC1772Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1772",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1772);

        // CC-1773: A ref property hands the field out, and Run writes through it.
        private const string Source1773 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1773
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public ref int Slot => ref _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(int v) { var t = new T(); t.Slot = v; return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1773")]
        public Task CC1773Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1773",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1773);

        // CC-1774: An [UnsafeAccessor] hands the field out, and Run writes through it.
        private const string Source1774 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1774
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_size")] private static extern ref int Size(T t); public static int Run(int v) { var t = new T(); Size(t) = v; return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1774")]
        public Task CC1774Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1774",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1774);

        // CC-1775: Code outside the library can write the public field.
        private const string Source1775 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1775
            {
                // BEGIN_CITED
                public sealed class T { public int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1775")]
        public Task CC1775Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1775",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1775);

        // CC-1776: A class derived outside the library can write the protected field.
        private const string Source1776 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1776
            {
                // BEGIN_CITED
                public class T { protected int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1776")]
        public Task CC1776Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1776",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1776);

        // CC-1777: A friend assembly can write the internal field.
        private const string Source1777 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            [assembly: InternalsVisibleTo("Tests")]
            namespace CanonicalCase_1777
            {
                // BEGIN_CITED
                internal sealed class T { internal int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1777")]
        public Task CC1777Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1777",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1777);

        // CC-1778: Interlocked.Add writes the field through ref.
        private const string Source1778 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1778
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public void Grow(int by) => Interlocked.Add(ref _size, by); public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(int v) { var t = new T(); t.Grow(v); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1778")]
        public Task CC1778Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1778",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1778);

        // CC-1779: Reflection writes the field by name.
        private const string Source1779 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1779
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(int v) { var t = new T(); typeof(T).GetField("_size", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(t, v); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1779")]
        public Task CC1779Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1779",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1779);

        // CC-1780: Native code fills the struct passed by ref.
        private const string Source1780 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1780
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { [DllImport("native")] private static extern void Fill(ref T t); public static int Run() { T t = default; Fill(ref t); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1780")]
        public Task CC1780Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1780",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1780);

        // CC-1781: Native code fills the out struct.
        private const string Source1781 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1781
            {
                // BEGIN_CITED
                internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { [DllImport("native")] private static extern void Fill(out T t); public static int Run() { Fill(out T t); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1781")]
        public Task CC1781Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1781",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1781);

        // CC-1782: Native code fills the class passed with [Out].
        private const string Source1782 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1782
            {
                // BEGIN_CITED
                [StructLayout(LayoutKind.Sequential)] internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { [DllImport("native")] private static extern void Fill([Out] T t); public static int Run() { var t = new T(); Fill(t); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1782")]
        public Task CC1782Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1782",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1782);

        // CC-1783: Marshal.PtrToStructure copies native memory into the object.
        private const string Source1783 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1783
            {
                // BEGIN_CITED
                [StructLayout(LayoutKind.Sequential)] internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(IntPtr p) { var t = new T(); Marshal.PtrToStructure(p, t); return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1783")]
        public Task CC1783Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1783",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1783);

        // CC-1784: The float shares the bytes of the int, and Run writes the float.
        private const string Source1784 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1784
            {
                // BEGIN_CITED
                [StructLayout(LayoutKind.Explicit)] internal struct T { [FieldOffset(0)] private int _size; [FieldOffset(0)] public float Value; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(float v) { T t = default; t.Value = v; return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1784")]
        public Task CC1784Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1784",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1784);

        // CC-1785: The indexer of an inline array writes its one field.
        private const string Source1785 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1785
            {
                // BEGIN_CITED
                [InlineArray(8)] internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-NOT-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run(int v) { T t = default; t[0] = v; return t.Next(); } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1785")]
        public Task CC1785Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1785",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1785);
    }
}
