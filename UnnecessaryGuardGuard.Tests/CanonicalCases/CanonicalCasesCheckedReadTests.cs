using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // UGG4002 (ruling TCE-1, OSN-2, MBS-2): can a wrong or missing value go on unnoticed at this read? Each cause of PatternResearcher's
    // overrides, shortened, with a twin that must fire.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCheckedReadTests
    {
        // CC-1920: a BinaryReader read throws when the bytes are missing.
        private const string Source1920 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_1920
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(BinaryReader reader) => reader.Read7BitEncodedInt();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1920")]
        public Task CC1920Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1920", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1920);

        // CC-1921: twin: Read() answers -1 at the end and the code goes on.
        private const string Source1921 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_1921
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Next(BinaryReader reader) => reader.Read();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1921")]
        public Task CC1921Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1921", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1921);

        // CC-1922: a BinaryPrimitives read throws on a short span.
        private const string Source1922 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_1922
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Epoch(ReadOnlySpan<byte> record) => BinaryPrimitives.ReadUInt64LittleEndian(record);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1922")]
        public Task CC1922Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1922", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1922);

        // CC-1923: twin: Unsafe.ReadUnaligned reads past the end without a word.
        private const string Source1923 =
            """"
            #nullable enable
            using System;
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_1923
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Epoch(byte[] record) => Unsafe.ReadUnaligned<ulong>(ref record[0]);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1923")]
        public Task CC1923Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1923", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1923);

        // CC-1924: a BitConverter read throws on a short array.
        private const string Source1924 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1924
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Low(byte[] bytes) => BitConverter.ToUInt64(bytes, 0);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1924")]
        public Task CC1924Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1924", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1924);

        // CC-1925: a Try read whose false side throws.
        private const string Source1925 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_1925
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ushort Read(ReadOnlySpan<byte> source) => BinaryPrimitives.TryReadUInt16LittleEndian(source, out var value) ? value : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1925")]
        public Task CC1925Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1925", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1925);

        // CC-1926: twin: the Try read's answer is dropped.
        private const string Source1926 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_1926
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ushort Read(ReadOnlySpan<byte> source) { BinaryPrimitives.TryReadUInt16LittleEndian(source, out var value); return value; }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1926")]
        public Task CC1926Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1926", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1926);

        // CC-1927: a span cast after the length was found whole.
        private const string Source1927 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1927
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Words(ReadOnlySpan<byte> source) => (source.Length % sizeof(ushort)) == 0 ? MemoryMarshal.Cast<byte, ushort>(source).Length : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1927")]
        public Task CC1927Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1927", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1927);

        // CC-1928: twin: a span cast drops the bytes left over.
        private const string Source1928 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1928
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Words(ReadOnlySpan<byte> source) => MemoryMarshal.Cast<byte, ushort>(source).Length;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1928")]
        public Task CC1928Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1928", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1928);

        // CC-1929: a JSON read after the test of its kind.
        private const string Source1929 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1929
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement element) => element.ValueKind == JsonValueKind.Array ? element.GetArrayLength() : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1929")]
        public Task CC1929Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1929", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1929);

        // CC-1930: twin: the read without a test.
        private const string Source1930 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1930
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement element) => element.GetArrayLength();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1930")]
        public Task CC1930Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1930", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1930);

        // CC-1931: twin: the test is for another kind.
        private const string Source1931 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1931
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement element) => element.ValueKind == JsonValueKind.String ? element.GetArrayLength() : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1931")]
        public Task CC1931Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1931", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1931);

        // CC-1932: a reader's token tested in an earlier statement.
        private const string Source1932 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1932
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Text(ref Utf8JsonReader reader, out string? text)
                    {
                        text = null;
                        if (reader.TokenType is not (JsonTokenType.String or JsonTokenType.Null)) return false;
                        text = reader.TokenType == JsonTokenType.Null ? null : reader.GetString();   // <- MUST-NOT-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1932")]
        public Task CC1932Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1932", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1932);

        // CC-1933: twin: the reader moved on after the test.
        private const string Source1933 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1933
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Text(ref Utf8JsonReader reader, out string? text)
                    {
                        text = null;
                        if (reader.TokenType != JsonTokenType.String) return false;
                        reader.Read();
                        text = reader.GetString();   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1933")]
        public Task CC1933Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1933", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1933);

        // CC-1934: an is test claims nothing.
        private const string Source1934 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1934
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(object holder) => holder is SortedSet<int> whole ? whole.Count : 0;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1934")]
        public Task CC1934Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1934", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1934);

        // CC-1935: twin: a cast claims the type.
        private const string Source1935 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1935
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(object holder) => ((SortedSet<int>)holder).Count;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1935")]
        public Task CC1935Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1935", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1935);

        // CC-1936: members that claim no type.
        private const string Source1936 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1936
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Raw(JsonDocument document) => document.RootElement.Clone().GetRawText();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1936")]
        public Task CC1936Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1936", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1936);

        // CC-1937: twin: a property taken out of untyped data.
        private const string Source1937 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1937
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Name(JsonDocument document) => document.RootElement.GetProperty("name").GetRawText();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1937")]
        public Task CC1937Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1937", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1937);

        // CC-1938: a kind test whose failing side returns a stand-in.
        private const string Source1938 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1938
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Name(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.String) return "";   // <- MUST-FIRE here
                        return value.GetString()!;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1938")]
        public Task CC1938Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1938", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1938);

        // CC-1939: MBS-2 G: a word read at an address held as a number.
        private const string Source1939 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1939
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Word(IntPtr address) => Marshal.ReadInt32(address);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1939")]
        public Task CC1939Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1939", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1939);

        // CC-1980: MBS-2: the same read in a boundary.
        private const string Source1980 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            // BEGIN_CITED
            namespace UnnecessaryGuardGuard { [AttributeUsage(AttributeTargets.Method)] public sealed class GuardBoundaryAttribute : Attribute { } }
            namespace Shared
            {
                public static class Host
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static int Word(IntPtr address) => Marshal.ReadInt32(address);   // <- MUST-NOT-FIRE here
                }
            }
            // END_CITED
            """";

        [Fact(DisplayName = "CC-1980")]
        public Task CC1980Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1980", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1980);

        // CC-1981: a copy of this cast to its own type.
        private const string Source1981 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1981
            {
                // BEGIN_CITED
                public sealed class Plan
                {
                    public Plan Copy() => (Plan)MemberwiseClone();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1981")]
        public Task CC1981Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1981", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1981);

        // CC-1982: twin: the copy cast to another type.
        private const string Source1982 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1982
            {
                // BEGIN_CITED
                public class Plan
                {
                    public Wider Copy() => (Wider)MemberwiseClone();   // <- MUST-FIRE here
                }
                public sealed class Wider : Plan { }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1982")]
        public Task CC1982Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1982", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1982);

        // CC-1983: the kind handed on as a value.
        private const string Source1983 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1983
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool IsNull(JsonElement element) => element.ValueKind == JsonValueKind.Null;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1983")]
        public Task CC1983Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1983", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1983);
    }
}
