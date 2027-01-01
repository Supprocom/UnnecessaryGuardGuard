using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // UGG4002 (ruling TCE-1, OSN-2, MBS-2): can a wrong or missing value go on unnoticed at this read? Each cause of PatternResearcher's
    // overrides, shortened, with a twin that must fire.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCheckedReadTests
    {
        // CC-1920: O1167: an IDictionary yields DictionaryEntry.
        private const string Source1920 =
            """"
            #nullable enable
            using System;
            using System.Collections;
            namespace CanonicalCase_1920
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(IDictionary data) { var count = 0; foreach (DictionaryEntry entry in data) count++; return count; }   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1920")]
        public Task CC1920Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1920", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1920);

        // CC-1921: twin: a plain sequence is claimed to hold entries.
        private const string Source1921 =
            """"
            #nullable enable
            using System;
            using System.Collections;
            namespace CanonicalCase_1921
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(IEnumerable data) { var count = 0; foreach (DictionaryEntry entry in data) count++; return count; }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1921")]
        public Task CC1921Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1921", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1921);

        // CC-1922: O0238-O0257, O0259, O0337, O0362, O0371-O0390, O0501, O0503, O0889, O0892, O0895-O0897, O0905: a BinaryPrimitives read throws on a short span.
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
                    public static ulong Epoch(ReadOnlySpan<byte> record) => BinaryPrimitives.ReadUInt64LittleEndian(record[8..]);   // <- MUST-NOT-FIRE here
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

        // CC-1924: O0465: a BitConverter read throws on a short array.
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

        // CC-1925: O0040, O0044, O0046, O0048, O0050, O0053, O0054: a Try read whose false side throws.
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

        // CC-1927: O0062-O0065: a span cast after the length was found whole.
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

        // CC-1929: O0090-O0093: a JSON read after the test of its kind.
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

        // CC-1932: O0104, O0106-O0108: a reader's token tested, the read made, anything else thrown.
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
                    public static int Read(ref Utf8JsonReader reader) => reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var value) ? value : throw new JsonException();   // <- MUST-NOT-FIRE here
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
                    public static string? Text(ref Utf8JsonReader reader)
                    {
                        if (reader.TokenType != JsonTokenType.String) throw new JsonException();
                        reader.Read();
                        return reader.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1933")]
        public Task CC1933Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1933", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1933);

        // CC-1934: O0105: a string, a null, or a throw.
        private const string Source1934 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1934
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(ref Utf8JsonReader reader) => reader.TokenType == JsonTokenType.String ? reader.GetString() : reader.TokenType == JsonTokenType.Null ? null : throw new JsonException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1934")]
        public Task CC1934Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1934", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1934);

        // CC-1935: an untested cast from an object parameter.
        private const string Source1935 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1935
            {
                // BEGIN_CITED
                public sealed class Export { public string Id = ""; }
                public static class Host
                {
                    public static string Id(object instance) => ((Export)instance).Id;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1935")]
        public Task CC1935Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1935", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1935);

        // CC-1936: O0957, O0961: a null first, the rest after it.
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
                    public static bool Text(ref Utf8JsonReader reader, out string? text)
                    {
                        text = null;
                        if (reader.TokenType == JsonTokenType.Null) return true;   // <- MUST-NOT-FIRE here
                        if (reader.TokenType != JsonTokenType.String) throw new JsonException();
                        text = reader.GetString();
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1936")]
        public Task CC1936Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1936", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1936);

        // CC-1937: a mismatch gives up without a word.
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
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (!reader.Read() || reader.TokenType != JsonTokenType.StartArray) return false;   // <- MUST-FIRE here
                        return true;
                    }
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

        // CC-1981: O0500, O0871-O0874: a copy of this cast to its own type.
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

        // CC-1983: O0937, O0945, O0947-O0950, O0952-O0954, O0959: a reader walked, its position taken, a value skipped.
        private const string Source1983 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Text.Json;
            namespace CanonicalCase_1983
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Spans(ref Utf8JsonReader reader, List<(long, long)> spans)
                    {
                        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        {
                            var start = reader.TokenStartIndex + reader.CurrentDepth;
                            reader.Skip();
                            spans.Add((start, reader.BytesConsumed));   // <- MUST-NOT-FIRE here
                        }
                        return spans.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1983")]
        public Task CC1983Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1983", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source1983);

        // CC-1984: twin: no token, and nothing said.
        private const string Source1984 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1984
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Next(ref Utf8JsonReader reader)
                    {
                        if (!reader.Read()) return false;   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1984")]
        public Task CC1984Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1984", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1984);

        // CC-1985: a wrong header counts as none, without a word.
        private const string Source1985 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_1985
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Sequence(byte[] bytes)
                    {
                        if (bytes.Length < 16 || BinaryPrimitives.ReadUInt64LittleEndian(bytes) != 0x5547475F48454144UL) return 0;   // <- MUST-FIRE here
                        return BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(8));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1985")]
        public Task CC1985Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1985", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1985);

        // CC-1986: the reader is handed on by ref between the test and the read.
        private const string Source1986 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1986
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static void Next(ref Utf8JsonReader reader) => reader.Read();
                
                    public static string? Text(ref Utf8JsonReader reader)
                    {
                        if (reader.TokenType != JsonTokenType.String) throw new JsonException();
                        Next(ref reader);
                        return reader.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1986")]
        public Task CC1986Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1986", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1986);

        // CC-1987: a wrong token is skipped and replaced, without a word.
        private const string Source1987 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1987
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Number(ref Utf8JsonReader reader)
                    {
                        if (reader.TokenType != JsonTokenType.Number) { reader.Skip(); return 0; }   // <- MUST-FIRE here
                        return reader.GetInt32();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1987")]
        public Task CC1987Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1987", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1987);

        // CC-1988: the same with the skip after the test.
        private const string Source1988 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_1988
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Number(ref Utf8JsonReader reader)
                    {
                        if (reader.TokenType == JsonTokenType.Number) return reader.GetInt32();   // <- MUST-FIRE here
                        reader.Skip();
                        return 0;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1988")]
        public Task CC1988Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1988", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1988);

        // CC-1989: OSN-2: not every pattern of bytes is a decimal.
        private const string Source1989 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1989
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static decimal Amount(ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<decimal>(bytes);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1989")]
        public Task CC1989Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1989", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source1989);

        // CC-2060: OSN-2: a double read throws on a short span, and every bit pattern is a double.
        private const string Source2060 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2060
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Score(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadDoubleLittleEndian(bytes);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2060")]
        public Task CC2060Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2060", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2060);

        // CC-2061: a Try read's answer is lost in an or.
        private const string Source2061 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2061
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Either(ReadOnlySpan<byte> bytes, bool other, out ushort value) => BinaryPrimitives.TryReadUInt16LittleEndian(bytes, out value) || other;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2061")]
        public Task CC2061Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2061", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2061);

        // CC-2062: a call between the test and the read can change a field.
        private const string Source2062 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2062
            {
                // BEGIN_CITED
                public sealed class Holder
                {
                    private JsonElement _current;
                    private void Reload() => _current = default;
                
                    public int Count()
                    {
                        if (_current.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        Reload();
                        return _current.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2062")]
        public Task CC2062Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2062", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2062);

        // CC-2063: twin: a field read with no call in between.
        private const string Source2063 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2063
            {
                // BEGIN_CITED
                public sealed class Holder
                {
                    private JsonElement _current;
                    private void Reload() => _current = default;
                
                    public int Count()
                    {
                        if (_current.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        return _current.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2063")]
        public Task CC2063Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2063", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2063);

        // CC-2064: a goto leaves the test and lands in front of the read.
        private const string Source2064 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2064
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement element)
                    {
                        if (element.ValueKind != JsonValueKind.Array) goto Done;
                        Done:
                        return element.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2064")]
        public Task CC2064Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2064", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2064);

        // CC-2065: a goto jumps over the test.
        private const string Source2065 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2065
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement element, bool trusted)
                    {
                        if (trusted) goto Read;
                        if (element.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        Read:
                        return element.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2065")]
        public Task CC2065Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2065", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2065);

        // CC-2066: a JSON Try read handed on still needs its kind tested.
        private const string Source2066 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2066
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Number(JsonElement element, out int value) => element.TryGetInt32(out value);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2066")]
        public Task CC2066Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2066", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2066);

        // CC-2067: TCE-1 d: RootElement claims no type.
        private const string Source2067 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2067
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static JsonElement Root(JsonDocument document) => document.RootElement;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2067")]
        public Task CC2067Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2067", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2067);

        // CC-2068: TCE-1 d: every kind has a raw text.
        private const string Source2068 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2068
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Raw(JsonElement value) => value.GetRawText();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2068")]
        public Task CC2068Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2068", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2068);

        // CC-2069: TCE-1 d: every kind has a copy.
        private const string Source2069 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2069
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static JsonElement Copy(JsonElement value) => value.Clone();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2069")]
        public Task CC2069Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2069", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2069);

        // CC-2070: TCE-1 d: every kind can be written.
        private const string Source2070 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2070
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static void Write(JsonElement value, Utf8JsonWriter writer) => value.WriteTo(writer);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2070")]
        public Task CC2070Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2070", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2070);

        // CC-2071: TCE-1 a: a property pattern, and the read after it.
        private const string Source2071 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2071
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value) => value is { ValueKind: JsonValueKind.String } ? value.GetString() : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2071")]
        public Task CC2071Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2071", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2071);

        // CC-2072: TCE-1 a, b: != with a throw, and the read after it.
        private const string Source2072 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2072
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new ArgumentException($"The name is {value.ValueKind}.");   // <- MUST-NOT-FIRE here
                        return value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2072")]
        public Task CC2072Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2072", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2072);

        // CC-2073: TCE-1 a: a switch expression whose default throws.
        private const string Source2073 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2073
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        return value.ValueKind switch { JsonValueKind.Array => value.GetArrayLength(), _ => throw new InvalidOperationException() };   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2073")]
        public Task CC2073Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2073", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2073);

        // CC-2074: TCE-1 a, b: a switch statement whose default throws, and the read after it.
        private const string Source2074 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2074
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Array: break;
                            default: throw new InvalidOperationException();
                        }
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2074")]
        public Task CC2074Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2074", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2074);

        // CC-2075: TCE-1: a reason that's stored and thrown later.
        private const string Source2075 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2075
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.Array) problems.Add("The list is not an array.");   // <- MUST-NOT-FIRE here
                        if (problems.Count > 0) throw new ArgumentException(string.Join(" ", problems));
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2075")]
        public Task CC2075Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2075", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2075);

        // CC-2076: TCE-1: the kind in a message.
        private const string Source2076 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2076
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Describe(JsonElement value) => $"a value of kind {value.ValueKind}";   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2076")]
        public Task CC2076Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2076", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2076);

        // CC-2077: OSN-2: the length check in front of a read.
        private const string Source2077 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2077
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static long Read(ReadOnlySpan<byte> table)
                    {
                        if (table.Length < sizeof(long)) throw new ArgumentException("short");
                        return BinaryPrimitives.ReadInt64LittleEndian(table);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2077")]
        public Task CC2077Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2077", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2077);

        // CC-2078: OSN-2: the library's own constant bytes.
        private const string Source2078 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2078
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Marker() => BinaryPrimitives.ReadUInt64LittleEndian("MARK0001"u8);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2078")]
        public Task CC2078Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2078", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2078);

        // CC-2079: OSN-2: new memory has no type before the conversion.
        private const string Source2079 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2079
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static unsafe long* Slots() => (long*)NativeMemory.AllocZeroed(64);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2079")]
        public Task CC2079Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2079", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2079);

        // CC-2080: TCE-1: the kind chooses between ways that cover every kind.
        private const string Source2080 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2080
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value) => value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2080")]
        public Task CC2080Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2080", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2080);

        // CC-2081: TCE-1 c: EnumerateArray without a test.
        private const string Source2081 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2081
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static void Walk(JsonElement value) { foreach (var item in value.EnumerateArray()) Console.WriteLine(item); }   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2081")]
        public Task CC2081Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2081", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2081);

        // CC-2082: TCE-1 c: GetString without a test.
        private const string Source2082 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2082
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value) => value.GetString();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2082")]
        public Task CC2082Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2082", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2082);

        // CC-2083: TCE-1 c: GetInt32 without a test.
        private const string Source2083 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2083
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Number(JsonElement value) => value.GetInt32();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2083")]
        public Task CC2083Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2083", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2083);

        // CC-2084: TCE-1 c: TryGetProperty without a test.
        private const string Source2084 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2084
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Has(JsonElement value) => value.TryGetProperty("a", out _);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2084")]
        public Task CC2084Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2084", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2084);

        // CC-2085: TCE-1: a read that one path reaches untested.
        private const string Source2085 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2085
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value, bool trusted)
                    {
                        if (!trusted)
                        {
                            if (value.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        }
                        return value.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2085")]
        public Task CC2085Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2085", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2085);

        // CC-2086: OSN-2: a pointer read back from an nint.
        private const string Source2086 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2086
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static unsafe long Count(nint address, int number) => ++((long*)address)[number];   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2086")]
        public Task CC2086Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2086", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2086);

        // CC-2087: TCE-1: the silent test is the finding, not the read after it.
        private const string Source2087 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2087
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.String) return "";
                        return value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2087")]
        public Task CC2087Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2087", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2087);

        // CC-2088: OSN-2: a Try read whose failing side leaves no trace.
        private const string Source2088 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2088
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static long Read(ReadOnlySpan<byte> table) => BinaryPrimitives.TryReadInt64LittleEndian(table, out var value) ? value : 0;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2088")]
        public Task CC2088Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2088", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2088);

        // CC-2089: a kind handed on as it is decides nothing.
        private const string Source2089 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2089
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static JsonValueKind Kind(JsonElement value) => value.ValueKind;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2089")]
        public Task CC2089Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2089", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2089);

        // CC-2100: a section with a break of its own switch goes on behind it.
        private const string Source2100 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2100
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value, bool quiet)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Array: break;
                            case JsonValueKind.Number: { if (quiet) break; return 0; }
                            default: throw new InvalidOperationException();
                        }
                        return value.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2100")]
        public Task CC2100Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2100", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2100);

        // CC-2101: a label with a when doesn't take its kind from the code behind the switch.
        private const string Source2101 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2101
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value, bool strict)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Number when strict:
                            case JsonValueKind.Object:
                            case JsonValueKind.Array:
                            case JsonValueKind.True:
                            case JsonValueKind.False:
                            case JsonValueKind.Undefined:
                                return "";
                        }
                        return value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2101")]
        public Task CC2101Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2101", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2101);

        // CC-2102: nor from the default section.
        private const string Source2102 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2102
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value, bool strict)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Number when strict:
                            case JsonValueKind.Object:
                            case JsonValueKind.Array:
                            case JsonValueKind.True:
                            case JsonValueKind.False:
                            case JsonValueKind.Undefined:
                                throw new InvalidOperationException();
                            default:
                                return value.GetString();   // <- MUST-FIRE here
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2102")]
        public Task CC2102Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2102", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2102);

        // CC-2103: a reason stored on one path through the body only.
        private const string Source2103 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2103
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value, bool verbose)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.String)
                        {
                            if (verbose) problems.Add("not a string");
                        }
                        if (problems.Count > 0) throw new ArgumentException(string.Join(" ", problems));
                        return value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2103")]
        public Task CC2103Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2103", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2103);

        // CC-2104: the reasons are cleared before they are asked for.
        private const string Source2104 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2104
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.String) problems.Add("not a string");
                        problems.Clear();
                        if (problems.Count > 0) throw new ArgumentException(string.Join(" ", problems));
                        return value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2104")]
        public Task CC2104Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2104", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2104);

        // CC-2105: the reason gets a new value before it is asked for.
        private const string Source2105 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2105
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value)
                    {
                        string? problem = null;
                        if (value.ValueKind != JsonValueKind.String) problem = "not a string";
                        problem = null;
                        if (problem != null) throw new ArgumentException(problem);
                        return value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2105")]
        public Task CC2105Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2105", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2105);

        // CC-2106: the reasons are lost by a plain return.
        private const string Source2106 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2106
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Named(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.String) problems.Add("not a string");   // <- MUST-FIRE here
                        if (problems.Count > 0) return false;
                        return value.GetString() is not null;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2106")]
        public Task CC2106Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2106", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2106);

        // CC-2107: twin: the reasons are handed on.
        private const string Source2107 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2107
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value, Action<IReadOnlyList<string>> show)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.String) problems.Add("not a string");   // <- MUST-NOT-FIRE here
                        if (problems.Count > 0) { show(problems); return ""; }
                        return value.GetString();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2107")]
        public Task CC2107Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2107", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2107);

        // CC-2108: a plain return is enough for the read behind it.
        private const string Source2108 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2108
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Named(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.String) problems.Add("not a string");
                        if (problems.Count > 0) return false;
                        return value.GetString() is not null;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2108")]
        public Task CC2108Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2108", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2108);

        // CC-2109: twin: the break of a loop inside the section is not the switch's.
        private const string Source2109 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2109
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Array: break;
                            case JsonValueKind.Number: { while (true) { break; } return 0; }
                            default: throw new InvalidOperationException();
                        }
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2109")]
        public Task CC2109Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2109", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2109);

        // CC-2112: O0056-O0103: a wrapper's kind read whose failing side throws at the call.
        private const string Source2112 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2112
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static JsonTokenType TokenType(ref Utf8JsonReader r) => r.TokenType;
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (TokenType(ref reader) != JsonTokenType.StartArray) throw new JsonException();   // <- MUST-NOT-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2112")]
        public Task CC2112Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2112", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2112);

        // CC-2113: twin: the same call returns false without a word.
        private const string Source2113 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2113
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static JsonTokenType TokenType(ref Utf8JsonReader r) => r.TokenType;
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (TokenType(ref reader) != JsonTokenType.StartArray) return false;   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2113")]
        public Task CC2113Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2113", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2113);

        // CC-2114: a wrapper's byte read is the read at its call.
        private const string Source2114 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.IO;
            namespace CanonicalCase_2114
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static int Int32(BinaryReader reader) => (reader ?? throw new ArgumentNullException(nameof(reader))).ReadInt32();
                
                    public static int Read(BinaryReader reader)
                    {
                        return Int32(reader);   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2114")]
        public Task CC2114Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2114", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2114);

        // CC-2115: nothing fires at the wrapper itself.
        private const string Source2115 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2115
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static int Int32(BinaryReader reader) => (reader ?? throw new ArgumentNullException(nameof(reader))).ReadInt32();   // <- MUST-NOT-FIRE here
                
                    public static int Read(BinaryReader reader) => Int32(reader);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2115")]
        public Task CC2115Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2115", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2115);

        // CC-2116: a wrapper's typed read, called without a test.
        private const string Source2116 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2116
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static string? Text(JsonElement value) => value.GetString();
                
                    public static string? Name(JsonElement value)
                    {
                        return Text(value);   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2116")]
        public Task CC2116Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2116", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2116);

        // CC-2117: twin: the kind tested before the call.
        private const string Source2117 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2117
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static string? Text(JsonElement value) => value.GetString();
                
                    public static string? Name(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        return Text(value);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2117")]
        public Task CC2117Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2117", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2117);

        // CC-2118: a wrapper's kind test counts as the test at the call.
        private const string Source2118 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2118
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static bool IsObject(JsonElement value) => value.ValueKind == JsonValueKind.Object;
                
                    public static int Count(JsonElement value)
                    {
                        if (!IsObject(value)) throw new InvalidOperationException();
                        return value.GetPropertyCount();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2118")]
        public Task CC2118Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2118", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2118);

        // CC-2119: twin: the failing side returns a stand-in.
        private const string Source2119 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2119
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static bool IsObject(JsonElement value) => value.ValueKind == JsonValueKind.Object;
                
                    public static int Count(JsonElement value)
                    {
                        if (!IsObject(value)) return 0;   // <- MUST-FIRE here
                        return value.GetPropertyCount();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2119")]
        public Task CC2119Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2119", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2119);

        // CC-2120: a wrapper of a wrapper is the same read.
        private const string Source2120 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2120
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static JsonTokenType TokenType(ref Utf8JsonReader r) => r.TokenType;
                    private static JsonTokenType Token(ref Utf8JsonReader r) => TokenType(ref r);
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (Token(ref reader) != JsonTokenType.StartArray) return false;   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2120")]
        public Task CC2120Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2120", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2120);

        // CC-2121: twin: the wrapper of a wrapper with a throw.
        private const string Source2121 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2121
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static JsonTokenType TokenType(ref Utf8JsonReader r) => r.TokenType;
                    private static JsonTokenType Token(ref Utf8JsonReader r) => TokenType(ref r);
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (Token(ref reader) != JsonTokenType.StartArray) throw new JsonException();   // <- MUST-NOT-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2121")]
        public Task CC2121Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2121", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2121);

        // CC-2122: a wrapper used as a delegate keeps the finding.
        private const string Source2122 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Text.Json;
            namespace CanonicalCase_2122
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static string? Text(JsonElement value) => value.GetString();   // <- MUST-FIRE here
                
                    public static IEnumerable<string?> Names(IEnumerable<JsonElement> values) => values.Select(Text);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2122")]
        public Task CC2122Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2122", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2122);

        // CC-2123: a virtual method is no wrapper.
        private const string Source2123 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2123
            {
                // BEGIN_CITED
                public class Reading
                {
                    public virtual string? Text(JsonElement value) => value.GetString();   // <- MUST-FIRE here
                
                    public string? Name(JsonElement value) => value.ValueKind == JsonValueKind.String ? Text(value) : throw new InvalidOperationException();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2123")]
        public Task CC2123Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2123", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2123);

        // CC-2124: a wrapper of what claims no type is as silent as the direct call.
        private const string Source2124 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2124
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static string Raw(JsonElement value) => value.GetRawText();
                
                    public static string Name(JsonElement value)
                    {
                        return Raw(value);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2124")]
        public Task CC2124Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2124", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2124);

        // CC-2125: a wrapper the reader is handed to by ref only reads it.
        private const string Source2125 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2125
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static JsonTokenType TokenType(ref Utf8JsonReader r) => r.TokenType;
                
                    public static int Number(ref Utf8JsonReader reader)
                    {
                        if (reader.TokenType != JsonTokenType.Number) throw new JsonException();
                        var seen = TokenType(ref reader);
                        Console.WriteLine(seen);
                        return reader.GetInt32();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2125")]
        public Task CC2125Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2125", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2125);

        // CC-2126: a wrapper of Read() whose false side gives up without a word.
        private const string Source2126 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2126
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static bool Next(ref Utf8JsonReader r) => r.Read();
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (!Next(ref reader)) return false;   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2126")]
        public Task CC2126Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2126", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2126);

        // CC-2127: twin: the false side throws.
        private const string Source2127 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2127
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static bool Next(ref Utf8JsonReader r) => r.Read();
                
                    public static bool Start(ref Utf8JsonReader reader)
                    {
                        if (!Next(ref reader)) throw new JsonException();   // <- MUST-NOT-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2127")]
        public Task CC2127Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2127", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2127);

        // CC-2128: O0955: what Deserialize gives is stored without a test for null.
        private const string Source2128 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2128
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static void Load(string text, Candidate?[] stored)
                    {
                        var candidate = JsonSerializer.Deserialize<Candidate>(text);   // <- MUST-FIRE here
                        stored[0] = candidate;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2128")]
        public Task CC2128Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2128", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2128);

        // CC-2129: twin: ?? throw.
        private const string Source2129 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2129
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static void Load(string text, Candidate?[] stored)
                    {
                        var candidate = JsonSerializer.Deserialize<Candidate>(text) ?? throw new JsonException();   // <- MUST-NOT-FIRE here
                        stored[0] = candidate;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2129")]
        public Task CC2129Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2129", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2129);

        // CC-2130: a test for null that throws.
        private const string Source2130 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2130
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static void Load(string text, Candidate?[] stored)
                    {
                        var candidate = JsonSerializer.Deserialize<Candidate>(text);   // <- MUST-NOT-FIRE here
                        if (candidate is null) throw new JsonException();
                        stored[0] = candidate;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2130")]
        public Task CC2130Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2130", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2130);

        // CC-2131: twin: the test for null gives up without a word.
        private const string Source2131 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2131
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static void Load(string text, Candidate?[] stored)
                    {
                        var candidate = JsonSerializer.Deserialize<Candidate>(text);   // <- MUST-FIRE here
                        if (candidate is null) return;
                        stored[0] = candidate;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2131")]
        public Task CC2131Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2131", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2131);

        // CC-2132: a value type has no null.
        private const string Source2132 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2132
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static void Load(string text, int[] stored)
                    {
                        stored[0] = JsonSerializer.Deserialize<int>(text);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2132")]
        public Task CC2132Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2132", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2132);

        // CC-2133: returned as it is, null goes to the caller.
        private const string Source2133 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2133
            {
                // BEGIN_CITED
                public sealed class Candidate { public int Id { get; set; } }
                public static class Host
                {
                    public static Candidate? Load(string text)
                    {
                        return JsonSerializer.Deserialize<Candidate>(text);   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2133")]
        public Task CC2133Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2133", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2133);

        // CC-2134: a double read throws on a short array, and every bit pattern is a double.
        private const string Source2134 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2134
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Low(byte[] bytes) => BitConverter.ToDouble(bytes, 0);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2134")]
        public Task CC2134Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2134", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2134);

        // CC-2135: twin of CC-1934: the kind tested is a number.
        private const string Source2135 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2135
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(ref Utf8JsonReader reader) => reader.TokenType == JsonTokenType.Number ? reader.GetString() : reader.TokenType == JsonTokenType.Null ? null : throw new JsonException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2135")]
        public Task CC2135Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2135", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2135);

        // CC-2136: twin of CC-1936: no test after the null one.
        private const string Source2136 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2136
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Text(ref Utf8JsonReader reader, out string? text)
                    {
                        text = null;
                        if (reader.TokenType == JsonTokenType.Null) return true;
                        text = reader.GetString();   // <- MUST-FIRE here
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2136")]
        public Task CC2136Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2136", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2136);

        // CC-2137: twin of CC-2067: a typed read of the root.
        private const string Source2137 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2137
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Root(JsonDocument document) => document.RootElement.GetString();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2137")]
        public Task CC2137Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2137", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2137);

        // CC-2138: twin of CC-2068 to 2070: a typed read of the copy.
        private const string Source2138 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2138
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Copy(JsonElement value) => value.Clone().GetString();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2138")]
        public Task CC2138Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2138", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2138);

        // CC-2139: twin of CC-2073 and 2074: the default gives a stand-in.
        private const string Source2139 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2139
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        return value.ValueKind switch { JsonValueKind.Array => value.GetArrayLength(), _ => 0 };   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2139")]
        public Task CC2139Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2139", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2139);

        // CC-2217: assigned in an inner block and tested behind it.
        private const string Source2217 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2217
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string path)
                    {
                        Settings? s;
                        using (var reader = new StreamReader(path))
                        {
                            s = JsonSerializer.Deserialize<Settings>(reader.ReadToEnd());   // <- MUST-NOT-FIRE here
                        }
                        if (s is null) throw new JsonException();
                        s.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2217")]
        public Task CC2217Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2217", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2217);

        // CC-2218: twin: assigned in an inner block and used without the test.
        private const string Source2218 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2218
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string path)
                    {
                        Settings? s;
                        using (var reader = new StreamReader(path))
                        {
                            s = JsonSerializer.Deserialize<Settings>(reader.ReadToEnd());   // <- MUST-FIRE here
                        }
                        s!.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2218")]
        public Task CC2218Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2218", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2218);

        // CC-2219: assigned in a try and tested behind it.
        private const string Source2219 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2219
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string text)
                    {
                        Settings? s;
                        try
                        {
                            s = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-NOT-FIRE here
                        }
                        catch (JsonException)
                        {
                            throw new InvalidOperationException();
                        }
                        if (s is null) throw new JsonException();
                        s.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2219")]
        public Task CC2219Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2219", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2219);

        // CC-2220: a method that passes it on, and every caller tests.
        private const string Source2220 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2220
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    private static Settings? Load(string text)
                    {
                        return JsonSerializer.Deserialize<Settings>(text);   // <- MUST-NOT-FIRE here
                    }
                
                    public static Settings Run(string text) => Load(text) ?? throw new JsonException();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2220")]
        public Task CC2220Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2220", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2220);

        // CC-2221: twin: one caller doesn't test.
        private const string Source2221 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2221
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    private static Settings? Load(string text) => JsonSerializer.Deserialize<Settings>(text);
                
                    public static Settings Run(string text) => Load(text) ?? throw new JsonException();
                
                    public static void Apply(string text) => Load(text)!.Apply();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2221")]
        public Task CC2221Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2221", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2221);

        // CC-2222: a test that runs only sometimes.
        private const string Source2222 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2222
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string text, bool strict)
                    {
                        var s = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-FIRE here
                        if (strict)
                        {
                            ArgumentNullException.ThrowIfNull(s);
                        }
                        s!.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2222")]
        public Task CC2222Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2222", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2222);

        // CC-2223: twin: the same test always.
        private const string Source2223 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2223
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string text)
                    {
                        var s = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-NOT-FIRE here
                        ArgumentNullException.ThrowIfNull(s);
                        s.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2223")]
        public Task CC2223Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2223", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2223);

        // CC-2224: O0102: three reads in one expression are no wrapper.
        private const string Source2224 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2224
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Unescaped(ref Utf8JsonReader reader) => reader.TokenType == JsonTokenType.PropertyName && !reader.ValueIsEscaped && !reader.HasValueSequence;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2224")]
        public Task CC2224Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2224", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2224);

        // CC-2225: O0101: ValueSpan through a wrapper is judged at the call.
        private const string Source2225 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2225
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static ReadOnlySpan<byte> ValueSpan(ref Utf8JsonReader r) => r.ValueSpan;
                
                    public static int Length(ref Utf8JsonReader reader)
                    {
                        return ValueSpan(ref reader).Length;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2225")]
        public Task CC2225Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2225", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2225);

        // CC-2226: O0101: and nothing fires at the wrapper.
        private const string Source2226 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2226
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static ReadOnlySpan<byte> ValueSpan(ref Utf8JsonReader r) => r.ValueSpan;   // <- MUST-NOT-FIRE here
                
                    public static int Length(ref Utf8JsonReader reader) => ValueSpan(ref reader).Length;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2226")]
        public Task CC2226Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2226", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2226);

        // CC-2227: twin of CC-1922: the same span read without a length check.
        private const string Source2227 =
            """"
            #nullable enable
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2227
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static ulong Epoch(ReadOnlySpan<byte> record) => Unsafe.ReadUnaligned<ulong>(in MemoryMarshal.GetReference(record[8..]));   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2227")]
        public Task CC2227Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2227", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2227);

        // CC-2228: twin of CC-1983: the value is read, not skipped.
        private const string Source2228 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Text.Json;
            namespace CanonicalCase_2228
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Spans(ref Utf8JsonReader reader, List<(long, long)> spans)
                    {
                        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                        {
                            var start = reader.TokenStartIndex + reader.CurrentDepth;
                            var number = reader.GetInt32();   // <- MUST-FIRE here
                            spans.Add((start + number, reader.BytesConsumed));
                        }
                        return spans.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2228")]
        public Task CC2228Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2228", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2228);

        // CC-2229: twin of CC-2070: the value is read as a string to write it.
        private const string Source2229 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2229
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static void Write(JsonElement value, Utf8JsonWriter writer) => writer.WriteStringValue(value.GetString());   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2229")]
        public Task CC2229Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2229", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2229);

        // CC-2230: twin of CC-2071: the property pattern names another kind.
        private const string Source2230 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2230
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value) => value is { ValueKind: JsonValueKind.Number } ? value.GetString() : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2230")]
        public Task CC2230Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2230", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2230);

        // CC-2231: twin of CC-2072: a stand-in in place of the throw.
        private const string Source2231 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2231
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Name(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.String) return "";   // <- MUST-FIRE here
                        return value.GetString();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2231")]
        public Task CC2231Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2231", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2231);

        // CC-2232: twin of CC-2074: the default returns a stand-in.
        private const string Source2232 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2232
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        switch (value.ValueKind)   // <- MUST-FIRE here
                        {
                            case JsonValueKind.Array: break;
                            default: return 0;
                        }
                        return value.GetArrayLength();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2232")]
        public Task CC2232Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2232", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2232);

        // CC-2233: twin of CC-2075: the stored reason is never thrown.
        private const string Source2233 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2233
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.Array) problems.Add("The list is not an array.");   // <- MUST-FIRE here
                        return value.GetArrayLength();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2233")]
        public Task CC2233Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2233", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2233);

        // CC-2234: twin of CC-2077: a double is read from the checked bytes, and every bit pattern is a double.
        private const string Source2234 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2234
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Read(ReadOnlySpan<byte> table)
                    {
                        if (table.Length < sizeof(double)) throw new ArgumentException("short");
                        return BinaryPrimitives.ReadDoubleLittleEndian(table);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2234")]
        public Task CC2234Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2234", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2234);

        // CC-2235: twin of CC-2080: the other way reads a number without a test.
        private const string Source2235 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2235
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value) => value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetInt32().ToString();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2235")]
        public Task CC2235Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2235", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2235);

        // CC-2236: twin of CC-2089: the kind is decided on and not handed on.
        private const string Source2236 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2236
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Kind(JsonElement value) => value.ValueKind == JsonValueKind.Null;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2236")]
        public Task CC2236Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2236", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2236);

        // CC-2247: a property given the value and tested on the same object.
        private const string Source2247 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2247
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public sealed class Box { public Settings? Settings { get; set; } }
                
                    public static void Run(string text, Box a, Box b)
                    {
                        a.Settings = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-NOT-FIRE here
                        if (a.Settings is null) throw new JsonException();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2247")]
        public Task CC2247Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2247", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2247);

        // CC-2248: twin: the test reads the property of another object.
        private const string Source2248 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2248
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public sealed class Box { public Settings? Settings { get; set; } }
                
                    public static void Run(string text, Box a, Box b)
                    {
                        a.Settings = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-FIRE here
                        if (b.Settings is null) throw new JsonException();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2248")]
        public Task CC2248Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2248", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2248);

        // CC-2249: assigned and tested inside a lambda.
        private const string Source2249 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2249
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string text)
                    {
                        Settings? s = null;
                        Action load = () =>
                        {
                            s = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-NOT-FIRE here
                            if (s is null) throw new JsonException();
                        };
                        load();
                        s?.Apply();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2249")]
        public Task CC2249Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2249", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2249);

        // CC-2250: twin: tested only after the lambda, which may run later or never.
        private const string Source2250 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Text.Json;
            namespace CanonicalCase_2250
            {
                // BEGIN_CITED
                public sealed class Settings { public int Id { get; set; } public void Apply() { } }
                public static class Host
                {
                    public static void Run(string text)
                    {
                        Settings? s = null;
                        Action load = () =>
                        {
                            s = JsonSerializer.Deserialize<Settings>(text);   // <- MUST-FIRE here
                        };
                        load();
                        if (s is null) throw new JsonException();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2250")]
        public Task CC2250Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2250", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2250);

        // CC-2295: Our own collection is held as object and its type is asked again. Turned-down row O0029.
        private const string Source2295 =
            """"
            #nullable enable
            using System.Collections.Generic;
            namespace CanonicalCase_2295
            {
                // BEGIN_CITED
                public static class Bench
                {
                    public static int Cycle(bool wholeJobs)
                    {
                        object holder;
                        if (wholeJobs)
                        {
                            holder = new SortedSet<int> { 1 };
                        }
                        else
                        {
                            holder = new SortedSet<long> { 1L };
                        }

                        var popped = 0;
                        if (holder is SortedSet<int> whole)   // <- MUST-FIRE here
                        {
                            popped += whole.Count;
                        }
                        else
                        {
                            var compact = (SortedSet<long>)holder;
                            popped += compact.Count;
                        }

                        return popped;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2295")]
        public Task CC2295Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2295", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2295);

        // CC-2297: A mismatch is kept as false and nothing records why the slow way is taken. Turned-down rows O0939 and O0941.
        private const string Source2297 =
            """"
            #nullable enable
            using System.Text.Json;
            namespace CanonicalCase_2297
            {
                // BEGIN_CITED
                public sealed class Selection
                {
                    public bool SequenceMatches { get; set; }
                }

                public static class Host
                {
                    public static void ReadProperty(ref Utf8JsonReader reader, Selection selection, ulong checkpointSequence)
                    {
                        selection.SequenceMatches = reader.Read() && reader.TokenType == JsonTokenType.Number && reader.TryGetUInt64(out var sequence) && sequence == checkpointSequence;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2297")]
        public Task CC2297Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2297", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2297);
    }
}
