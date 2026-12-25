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

        // CC-2060: OSN-2: the ruling is for whole numbers, not a double.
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
                    public static double Score(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadDoubleLittleEndian(bytes);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2060")]
        public Task CC2060Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2060", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2060);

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
    }
}
