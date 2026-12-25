using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Numbers PatternResearcher had to override (25 Dec): an operand, a name only compared for identity, a value .NET defines.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNoLimitTests
    {
        // CC-2030: A FileStream buffer size of 1 switches buffering off: .NET defines it, an Information. Rows O0165, O0212, O0213, O0214, O0288, O0293, O0326, O0925 (PR-8e).
        private const string Source2030 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2030
            {
                // BEGIN_CITED
                public static class Publication
                {
                    public static FileStream Lock(string path)
                    {
                        return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, bufferSize: 1, FileOptions.WriteThrough); // <- MUST-FIRE here
                    }

                    public static FileStream Unbuffered(string path) => new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 0);
                }
                // END_CITED
            }
            """";

        // CC-2031: A capacity of 1 only happens to equal a buffer size .NET defines: a chosen size.
        private const string Source2031 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2031
            {
                // BEGIN_CITED
                public static class Publication
                {
                    public static MemoryStream Lock()
                    {
                        return new MemoryStream(1); // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        // CC-2032: The default 0 of IBufferWriter.GetMemory and GetSpan, repeated where they are implemented: an Information. Rows O0965, O0966 (PR-8e).
        private const string Source2032 =
            """"
            #nullable enable
            using System;
            using System.Buffers;
            namespace CanonicalCase_2032
            {
                // BEGIN_CITED
                public sealed class Batch : IBufferWriter<byte>
                {
                    private byte[] _buffer = Array.Empty<byte>();
                    private int _count;

                    public void Advance(int count) => _count += count;

                    public Memory<byte> GetMemory(int sizeHint = 0) // <- MUST-FIRE here
                    {
                        Ensure(sizeHint);
                        return _buffer.AsMemory(_count);
                    }

                    public Span<byte> GetSpan(int sizeHint = 0)
                    {
                        Ensure(sizeHint);
                        return _buffer.AsSpan(_count);
                    }

                    private void Ensure(int sizeHint)
                    {
                        if (sizeHint > _buffer.Length - _count)
                        {
                            Array.Resize(ref _buffer, checked(_count + sizeHint));
                        }
                    }
                }
                // END_CITED
            }
            """";

        // CC-2033: A default size of our own: no member of .NET gives it.
        private const string Source2033 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2033
            {
                // BEGIN_CITED
                public sealed class Batch
                {
                    private byte[] _buffer = Array.Empty<byte>();

                    public Span<byte> GetSpan(int sizeHint = 16) // <- MUST-FIRE here
                    {
                        if (sizeHint > _buffer.Length)
                        {
                            _buffer = new byte[sizeHint];
                        }

                        return _buffer;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2034: An enum member a counter is only compared with for equality. Rows O0638, O0641, O0644 (PR-8d).
        private const string Source2034 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2034
            {
                // BEGIN_CITED
                public enum Locus { Operation, Window, OrderedStructure }

                public static class Effects
                {
                    public const int LociPerGene = sizeof(int);

                    public static int Sum(int[] values)
                    {
                        var sum = 0;
                        for (var locus = 0; locus < LociPerGene; locus++)
                        {
                            if (locus == (int)Locus.OrderedStructure) continue; // <- MUST-NOT-FIRE here
                            sum += values[locus];
                        }

                        return sum;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2035: A named value that is also used as an index, as an array size and with <: a limit.
        private const string Source2035 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2035
            {
                // BEGIN_CITED
                public static class Effects
                {
                    private const int Slots = 16; // <- MUST-FIRE here

                    public static int Sum(int[] values, int kind)
                    {
                        var slots = new int[Slots];
                        for (var at = 0; at < values.Length && at < Slots; at++)
                        {
                            slots[at] = values[at];
                        }

                        return kind == Slots ? slots[Slots - 1] : slots[0];
                    }
                }
                // END_CITED
            }
            """";

        // CC-2036: Named mode bytes that are only assigned, switched on and compared for equality. Rows O0289, O0290, O0302 (PR-8d).
        private const string Source2036 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2036
            {
                // BEGIN_CITED
                public sealed class Bitmap
                {
                    internal const byte WordsMode = 0;
                    internal const byte RunsMode = 1; // <- MUST-NOT-FIRE here
                    internal const byte PositionsMode = 2; // <- MUST-NOT-FIRE here

                    private readonly byte _mode;

                    public Bitmap(bool runs, bool positions)
                    {
                        var mode = WordsMode;
                        if (runs)
                        {
                            mode = RunsMode;
                        }
                        else if (positions)
                        {
                            mode = PositionsMode;
                        }

                        if (mode is not (WordsMode or RunsMode or PositionsMode))
                        {
                            throw new ArgumentException("mode");
                        }

                        _mode = mode;
                    }

                    public string Name => _mode switch { RunsMode => "runs", PositionsMode => "positions", _ => "words" };

                    public bool IsPositions => _mode == PositionsMode;
                }
                // END_CITED
            }
            """";

        // CC-2037: Bit masks that take a field out of a double: operands. Rows O0408, O0409 (PR-8c).
        private const string Source2037 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2037
            {
                // BEGIN_CITED
                public static class Dovetail
                {
                    public static ulong OrdinalOf(double value)
                    {
                        var bits = unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
                        var exponent = (bits >> 52) & 0x7ffUL; // <- MUST-NOT-FIRE here
                        var mantissa = bits & 0x000fffffffffffffUL; // <- MUST-NOT-FIRE here
                        return exponent == 0UL ? mantissa : exponent + mantissa;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2038: The bits of a word, turning a count of bits into a count of words: operands. Row O0680 (PR-8c).
        private const string Source2038 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2038
            {
                // BEGIN_CITED
                public sealed class Window
                {
                    private readonly ulong[] _bits;

                    public Window(int size)
                    {
                        _bits = new ulong[(size + 63) / 64]; // <- MUST-NOT-FIRE here
                    }

                    public int Words => _bits.Length;
                }
                // END_CITED
            }
            """";

        // CC-2039: A fixed-point unit that values are multiplied and divided by: an operand. Row O1007 (PR-8c).
        private const string Source2039 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2039
            {
                // BEGIN_CITED
                public static class Scores
                {
                    internal const long ScoreSumScale = 1_000_000_000L; // <- MUST-NOT-FIRE here

                    public static long Scale(double score) => checked((long)(score * ScoreSumScale));

                    public static double Mean(long sum, int count) => sum / (double)ScoreSumScale / count;
                }
                // END_CITED
            }
            """";

        // CC-2040: A value that stands for an absent count and is only written out. Row O0110 (PR-8c).
        private const string Source2040 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2040
            {
                // BEGIN_CITED
                public sealed class Field
                {
                    private const int AbsentFingerprintSentinel = -1; // <- MUST-NOT-FIRE here

                    public void Fingerprint(List<int> builder, List<int>? lags, int? grace)
                    {
                        builder.Add(lags is null ? AbsentFingerprintSentinel : lags.Count);
                        builder.Add(grace ?? AbsentFingerprintSentinel);
                    }
                }
                // END_CITED
            }
            """";

        // CC-2041: A named place inside a gene, only added to compute an index. Row O0201 (PR-8c).
        private const string Source2041 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2041
            {
                // BEGIN_CITED
                public enum Locus { Operation, Window, OrderedStructure }

                public static class Genome
                {
                    public const int LociPerGene = sizeof(int);

                    public static void Add(Action<int> mutate, int geneIndex)
                    {
                        mutate(checked(geneIndex * LociPerGene + (int)Locus.OrderedStructure)); // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        // CC-2042: An operand that does bound something: limit - 1 is the end of a loop.
        private const string Source2042 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2042
            {
                // BEGIN_CITED
                public static class Genome
                {
                    private const int Limit = 32;

                    public static int Sum(Func<int, int> value)
                    {
                        var sum = 0;
                        for (var at = 0; at <= Limit - 1; at++) // <- MUST-FIRE here
                        {
                            sum += value(at);
                        }

                        return sum;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2030")]
        public Task CC2030Async() => CanonicalCaseHarness.VerifyAsync("CC-2030", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2030);

        [Fact(DisplayName = "CC-2031")]
        public Task CC2031Async() => CanonicalCaseHarness.VerifyAsync("CC-2031", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2031);

        [Fact(DisplayName = "CC-2032")]
        public Task CC2032Async() => CanonicalCaseHarness.VerifyAsync("CC-2032", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2032);

        [Fact(DisplayName = "CC-2033")]
        public Task CC2033Async() => CanonicalCaseHarness.VerifyAsync("CC-2033", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2033);

        [Fact(DisplayName = "CC-2034")]
        public Task CC2034Async() => CanonicalCaseHarness.VerifyAsync("CC-2034", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2034);

        [Fact(DisplayName = "CC-2035")]
        public Task CC2035Async() => CanonicalCaseHarness.VerifyAsync("CC-2035", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2035);

        [Fact(DisplayName = "CC-2036")]
        public Task CC2036Async() => CanonicalCaseHarness.VerifyAsync("CC-2036", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2036);

        [Fact(DisplayName = "CC-2037")]
        public Task CC2037Async() => CanonicalCaseHarness.VerifyAsync("CC-2037", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2037);

        [Fact(DisplayName = "CC-2038")]
        public Task CC2038Async() => CanonicalCaseHarness.VerifyAsync("CC-2038", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2038);

        [Fact(DisplayName = "CC-2039")]
        public Task CC2039Async() => CanonicalCaseHarness.VerifyAsync("CC-2039", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2039);

        [Fact(DisplayName = "CC-2040")]
        public Task CC2040Async() => CanonicalCaseHarness.VerifyAsync("CC-2040", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2040);

        [Fact(DisplayName = "CC-2041")]
        public Task CC2041Async() => CanonicalCaseHarness.VerifyAsync("CC-2041", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2041);

        [Fact(DisplayName = "CC-2042")]
        public Task CC2042Async() => CanonicalCaseHarness.VerifyAsync("CC-2042", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2042);
    }
}
