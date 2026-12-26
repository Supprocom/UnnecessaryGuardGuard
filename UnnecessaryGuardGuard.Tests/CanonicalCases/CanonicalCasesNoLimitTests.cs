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

        // CC-2043: Four levels of a tree: three only flow into the level that is measured and are compared with == or switched on; the fourth is what the level is tested against. Rows O0736, O0737, O0739 (PR-8d); CellLevel is a right finding.
        private const string Source2043 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2043
            {
                // BEGIN_CITED
                internal readonly record struct GroupKey(int Level, string Name)
                {
                    internal const int ThemeLevel = 1; // <- MUST-NOT-FIRE here
                    internal const int RegionLevel = 2; // <- MUST-NOT-FIRE here
                    internal const int CellLevel = 3; // <- MUST-FIRE here
                    internal const int FormulaLevel = 4; // <- MUST-NOT-FIRE here

                    internal static GroupKey ForTheme(string name) => new(ThemeLevel, name);

                    internal static GroupKey ForRegion(string name) => new(RegionLevel, name);

                    internal static GroupKey ForCell(string name) => new(CellLevel, name);

                    internal static GroupKey ForFormula(string name) => new(FormulaLevel, name);

                    internal GroupKey Parent => Level switch
                    {
                        FormulaLevel => ForCell(Name),
                        CellLevel => ForRegion(Name),
                        RegionLevel => ForTheme(Name),
                        _ => this,
                    };
                }

                internal static class Tree
                {
                    internal static int Count(GroupKey key)
                    {
                        if (key.Level == GroupKey.ThemeLevel)
                        {
                            return 0;
                        }

                        if (key.Level < GroupKey.CellLevel)
                        {
                            return 2;
                        }

                        return key.Level >= GroupKey.CellLevel && key.Level == GroupKey.FormulaLevel ? 3 : 4;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2044: The swapped form: the constant flows into the side that bounds, against a count that varies.
        private const string Source2044 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2044
            {
                // BEGIN_CITED
                public static class Queue
                {
                    private const int Most = 64; // <- MUST-FIRE here

                    public static bool Room(int count)
                    {
                        var limit = Most;
                        return limit > count;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2045: Both sides hold constants of one family: neither is shown to be the measured one, so they stay reported.
        private const string Source2045 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2045
            {
                // BEGIN_CITED
                public static class Levels
                {
                    private const int Low = 1; // <- MUST-FIRE here
                    private const int High = 2; // <- MUST-FIRE here

                    public static bool Above(bool swap)
                    {
                        var first = swap ? Low : High;
                        var second = swap ? High : Low;
                        return first > second;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2046: A countdown: the constant is the limit, 0 is only where the counting ends.
        private const string Source2046 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2046
            {
                // BEGIN_CITED
                public static class Retries
                {
                    private const int MaxTries = 3; // <- MUST-FIRE here

                    public static bool Run(Func<bool> once)
                    {
                        var left = MaxTries;
                        while (left > 0)
                        {
                            left--;
                            if (once()) return true;
                        }

                        return false;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2047: A countdown through a parameter.
        private const string Source2047 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2047
            {
                // BEGIN_CITED
                public static class Retries
                {
                    private const int MaxTries = 3; // <- MUST-FIRE here

                    public static bool Run(Func<bool> once) => Retry(once, MaxTries);

                    private static bool Retry(Func<bool> once, int left)
                    {
                        if (left == 0) return false;
                        return once() || Retry(once, left - 1);
                    }
                }
                // END_CITED
            }
            """";

        // CC-2048: A public setting is a default, whatever it is also compared with.
        private const string Source2048 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2048
            {
                // BEGIN_CITED
                public sealed class Options
                {
                    public const int Unlimited = -1;
                    private const int DefaultDepth = 64; // <- MUST-FIRE here

                    public int MaxDepth { get; set; } = DefaultDepth;

                    public bool IsUnlimited => MaxDepth == Unlimited;
                }
                // END_CITED
            }
            """";

        // CC-2049: A setting handed to a library is a default, whatever it is also compared with.
        private const string Source2049 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2049
            {
                // BEGIN_CITED
                internal sealed class Options
                {
                    internal const int Unlimited = -1;
                    private const int DefaultDepth = 64; // <- MUST-FIRE here

                    internal int MaxDepth { get; set; } = DefaultDepth;

                    internal void Apply(JsonSerializerOptions reader)
                    {
                        if (MaxDepth == Unlimited) return;
                        reader.MaxDepth = MaxDepth;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2052: A setting read into a local and handed on from there: what gets it is not read, so it stays a default.
        private const string Source2052 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2052
            {
                // BEGIN_CITED
                internal sealed class Options
                {
                    internal const int Unlimited = -1;
                    private const int DefaultDepth = 64; // <- MUST-FIRE here

                    internal int MaxDepth { get; set; } = DefaultDepth;

                    internal void Apply(JsonSerializerOptions reader)
                    {
                        if (MaxDepth == Unlimited) return;
                        var depth = MaxDepth;
                        reader.MaxDepth = depth;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2150: CC-2034 with one fact changed: the loop ends at the enum member.
        private const string Source2150 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2150
            {
                // BEGIN_CITED
                public enum Locus { Operation, Window, OrderedStructure }

                public static class Effects
                {
                    public const int LociPerGene = sizeof(int);

                    public static int Sum(int[] values)
                    {
                        var sum = 0;
                        for (var locus = 0; locus < (int)Locus.OrderedStructure; locus++) // <- MUST-FIRE here
                        {
                            if (locus == (int)Locus.OrderedStructure) continue; 
                            sum += values[locus];
                        }

                        return sum;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2151: CC-2036 with one fact changed: one mode byte is also the size of an array.
        private const string Source2151 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2151
            {
                // BEGIN_CITED
                public sealed class Bitmap
                {
                    internal const byte WordsMode = 0;
                    internal const byte RunsMode = 1; 
                    internal const byte PositionsMode = 2; // <- MUST-FIRE here 

                    private readonly byte _mode;
                    public byte[] Marks { get; }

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
                        Marks = new byte[PositionsMode];
                    }

                    public string Name => _mode switch { RunsMode => "runs", PositionsMode => "positions", _ => "words" };

                    public bool IsPositions => _mode == PositionsMode;
                }
                // END_CITED
            }
            """";

        // CC-2152: CC-2037 with one fact changed: the number is what the value is tested against.
        private const string Source2152 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2152
            {
                // BEGIN_CITED
                public static class Dovetail
                {
                    public static ulong OrdinalOf(double value)
                    {
                        var bits = unchecked((ulong)BitConverter.DoubleToInt64Bits(value));
                        var exponent = (bits >> 52) & 0x7ffUL; 
                        var mantissa = bits & 0x000fffffffffffffUL; 
                        return mantissa > 0x000fffffffffffffUL ? exponent : mantissa; // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        // CC-2153: CC-2038 with one fact changed: the number is the most words kept.
        private const string Source2153 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2153
            {
                // BEGIN_CITED
                public sealed class Window
                {
                    private readonly ulong[] _bits;

                    public Window(int size)
                    {
                        _bits = new ulong[Math.Min(size, 64)]; // <- MUST-FIRE here 
                    }

                    public int Words => _bits.Length;
                }
                // END_CITED
            }
            """";

        // CC-2154: CC-2039 with one fact changed: the unit is also the most a score may be.
        private const string Source2154 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2154
            {
                // BEGIN_CITED
                public static class Scores
                {
                    internal const long ScoreSumScale = 1_000_000_000L; // <- MUST-FIRE here 

                    public static long Scale(double score) => score > ScoreSumScale ? ScoreSumScale : checked((long)score);

                    public static double Mean(long sum, int count) => sum / (double)ScoreSumScale / count;
                }
                // END_CITED
            }
            """";

        // CC-2155: CC-2040 with one fact changed: the named number also cuts the list.
        private const string Source2155 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2155
            {
                // BEGIN_CITED
                public sealed class Field
                {
                    private const int AbsentFingerprintSentinel = -1; // <- MUST-FIRE here 

                    public void Fingerprint(List<int> builder, List<int>? lags, int? grace)
                    {
                        builder.Add(lags is null ? AbsentFingerprintSentinel : lags.Count);
                        builder.Add(grace ?? (lags?.Count > AbsentFingerprintSentinel ? lags[0] : 0));
                    }
                }
                // END_CITED
            }
            """";

        // CC-2156: CC-2041 with one fact changed: the place in the gene is where a loop ends.
        private const string Source2156 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2156
            {
                // BEGIN_CITED
                public enum Locus { Operation, Window, OrderedStructure }

                public static class Genome
                {
                    public const int LociPerGene = sizeof(int);

                    public static void Add(Action<int> mutate, int geneIndex)
                    {
                        for (var at = 0; at < (int)Locus.OrderedStructure; at++) mutate(at + geneIndex); // <- MUST-FIRE here 
                    }
                }
                // END_CITED
            }
            """";

        // CC-2157: A bare -1 is our own code for one direction. Row O0221.
        private const string Source2157 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2157
            {
                // BEGIN_CITED
                public static class Scores
                {
                    public static double Oriented(bool absolute, double sum)
                    {
                        var orientation = absolute && sum < 0.0 ? -1 : 1; // <- MUST-FIRE here
                        return orientation * sum;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2158: CC-2157 with one fact changed: the direction has a name of its own.
        private const string Source2158 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2158
            {
                // BEGIN_CITED
                public enum Direction { Up, Down }

                public static class Scores
                {
                    public static double Oriented(bool absolute, double sum)
                    {
                        var orientation = absolute && sum < 0.0 ? Direction.Down : Direction.Up; // <- MUST-NOT-FIRE here
                        return orientation == Direction.Down ? -sum : sum;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2159: A named +1 passed to a parameter whose sign is tested: the number itself decides, not only the name. Row O0866.
        private const string Source2159 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2159
            {
                // BEGIN_CITED
                public static class Objective
                {
                    private const int PositiveOrientation = 1; // <- MUST-FIRE here

                    public static double Evaluate(double value) => Oriented(value, PositiveOrientation);

                    private static double Oriented(double value, int orientation) => orientation < 0 ? -value : value;
                }
                // END_CITED
            }
            """";

        // CC-2160: CC-2159 with one fact changed: the parameter is only compared with the name.
        private const string Source2160 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2160
            {
                // BEGIN_CITED
                public static class Objective
                {
                    private const int PositiveOrientation = 1; // <- MUST-NOT-FIRE here

                    public static double Evaluate(double value) => Oriented(value, PositiveOrientation);

                    private static double Oriented(double value, int orientation) => orientation == PositiveOrientation ? value : -value;
                }
                // END_CITED
            }
            """";

        // CC-2161: A shift width decides how large a code fits into its byte. Rows O0353, O0354, O0655, O1095.
        private const string Source2161 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2161
            {
                // BEGIN_CITED
                public static class Packing
                {
                    private const int CodeShift = 2; // <- MUST-FIRE here

                    public static byte Pack(byte flags, int code) => (byte)(flags | code << CodeShift);
                }
                // END_CITED
            }
            """";

        // CC-2162: CC-2161 with one fact changed: the number is added, it limits no field.
        private const string Source2162 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2162
            {
                // BEGIN_CITED
                public static class Packing
                {
                    private const int CodeShift = 2; // <- MUST-NOT-FIRE here

                    public static int Pack(int flags, int code) => flags + code + CodeShift;
                }
                // END_CITED
            }
            """";

        // CC-2163: A written list of kinds decides which are tried; a kind that is missing is skipped. Row O0581.
        private const string Source2163 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2163
            {
                // BEGIN_CITED
                public enum Kind { Scalar, Vector, Complex }

                public static class Probes
                {
                    private static readonly Kind[] Tried = [Kind.Scalar, Kind.Vector]; // <- MUST-FIRE here

                    public static bool Any(Func<Kind, bool> probe)
                    {
                        foreach (var kind in Tried)
                        {
                            if (probe(kind)) return true;
                        }

                        return false;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2164: CC-2163 with one fact changed: every value of the enum is tried.
        private const string Source2164 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2164
            {
                // BEGIN_CITED
                public enum Kind { Scalar, Vector, Complex }

                public static class Probes
                {
                    private static readonly Kind[] Tried = Enum.GetValues<Kind>(); // <- MUST-NOT-FIRE here

                    public static bool Any(Func<Kind, bool> probe)
                    {
                        foreach (var kind in Tried)
                        {
                            if (probe(kind)) return true;
                        }

                        return false;
                    }
                }
                // END_CITED
            }
            """";

        // CC-2165: A named number that is also the start of a range of indexes. Row O0419.
        private const string Source2165 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2165
            {
                // BEGIN_CITED
                internal sealed record Operation(int Family, int ContractIndex);

                internal static class Lifting
                {
                    internal const int LiftFamily = 2_000_000; // <- MUST-FIRE here

                    internal static bool IsLift(Operation operation) => operation.Family == LiftFamily;

                    internal static Operation Lift(Operation twin) => twin with
                    {
                        ContractIndex = checked(LiftFamily + (twin.Family << 10)),
                        Family = LiftFamily,
                    };
                }
                // END_CITED
            }
            """";

        // CC-2166: CC-2165 with one fact changed: nothing is computed from the number, it is only a name.
        private const string Source2166 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2166
            {
                // BEGIN_CITED
                internal sealed record Operation(int Family, int ContractIndex);

                internal static class Lifting
                {
                    internal const int LiftFamily = 2_000_000; // <- MUST-NOT-FIRE here

                    internal static bool IsLift(Operation operation) => operation.Family == LiftFamily;

                    internal static Operation Lift(Operation twin) => twin with
                    {
                        Family = LiftFamily,
                    };
                }
                // END_CITED
            }
            """";

        // CC-2167: A caller who leaves the argument out gets a number nobody chose. Rows O0460, O0561, O0970.
        private const string Source2167 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2167
            {
                // BEGIN_CITED
                internal static class Drops
                {
                    internal static void Drop(Action<string, int> record, string route, int count = 1) => record(route, count); // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        // CC-2168: CC-2167 with one fact changed: the parameter is required.
        private const string Source2168 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2168
            {
                // BEGIN_CITED
                internal static class Drops
                {
                    internal static void Drop(Action<string, int> record, string route, int count) => record(route, count); // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        // CC-2169: CC-2166 with the name put into a text: nothing is calculated from it.
        private const string Source2169 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2169
            {
                // BEGIN_CITED
                internal sealed record Operation(int Family);

                internal static class Lifting
                {
                    internal const int LiftFamily = 2_000_000; // <- MUST-NOT-FIRE here

                    internal static bool IsLift(Operation operation) => operation.Family == LiftFamily;

                    internal static Operation Lift(Operation twin) => twin with { Family = LiftFamily };

                    internal static string Name() => "family " + LiftFamily;
                }
                // END_CITED
            }
            """";

        // CC-2210: A member that holds a named mode is hashed: the other values it may hold do not make the name the start of a range.
        private const string Source2210 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_2210
            {
                // BEGIN_CITED
                internal sealed class Options
                {
                    internal const int Fast = 7; // <- MUST-NOT-FIRE here

                    internal int Mode { get; } = Fast;

                    internal bool IsFast => Mode == Fast;

                    internal static int Hash(int hash, Options options) => hash * 31 + options.Mode;
                }
                // END_CITED
            }
            """";

        // CC-2211: A mode that is compared by name and hashed with HashCode.Combine.
        private const string Source2211 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2211
            {
                // BEGIN_CITED
                internal sealed class Options
                {
                    internal const int Fast = 7; // <- MUST-NOT-FIRE here

                    internal int Mode { get; set; } = Fast;

                    internal bool IsFast => Mode == Fast;

                    internal int Key(string name) => HashCode.Combine(name, Mode);
                }
                // END_CITED
            }
            """";

        // CC-2212: CC-2211 with one fact changed: the mode is handed to another .NET method.
        private const string Source2212 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2212
            {
                // BEGIN_CITED
                internal sealed class Options
                {
                    internal const int Fast = 7; // <- MUST-FIRE here

                    internal int Mode { get; set; } = Fast;

                    internal bool IsFast => Mode == Fast;

                    internal List<int> Room() => new List<int>(Mode);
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

        [Fact(DisplayName = "CC-2043")]
        public Task CC2043Async() => CanonicalCaseHarness.VerifyAsync("CC-2043", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2043);

        [Fact(DisplayName = "CC-2044")]
        public Task CC2044Async() => CanonicalCaseHarness.VerifyAsync("CC-2044", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2044);

        [Fact(DisplayName = "CC-2045")]
        public Task CC2045Async() => CanonicalCaseHarness.VerifyAsync("CC-2045", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2045);

        [Fact(DisplayName = "CC-2046")]
        public Task CC2046Async() => CanonicalCaseHarness.VerifyAsync("CC-2046", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2046);

        [Fact(DisplayName = "CC-2047")]
        public Task CC2047Async() => CanonicalCaseHarness.VerifyAsync("CC-2047", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2047);

        [Fact(DisplayName = "CC-2048")]
        public Task CC2048Async() => CanonicalCaseHarness.VerifyAsync("CC-2048", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2048);

        [Fact(DisplayName = "CC-2049")]
        public Task CC2049Async() => CanonicalCaseHarness.VerifyAsync("CC-2049", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2049);

        [Fact(DisplayName = "CC-2052")]
        public Task CC2052Async() => CanonicalCaseHarness.VerifyAsync("CC-2052", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2052);

        [Fact(DisplayName = "CC-2150")]
        public Task CC2150Async() => CanonicalCaseHarness.VerifyAsync("CC-2150", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2150);

        [Fact(DisplayName = "CC-2151")]
        public Task CC2151Async() => CanonicalCaseHarness.VerifyAsync("CC-2151", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2151);

        [Fact(DisplayName = "CC-2152")]
        public Task CC2152Async() => CanonicalCaseHarness.VerifyAsync("CC-2152", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2152);

        [Fact(DisplayName = "CC-2153")]
        public Task CC2153Async() => CanonicalCaseHarness.VerifyAsync("CC-2153", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2153);

        [Fact(DisplayName = "CC-2154")]
        public Task CC2154Async() => CanonicalCaseHarness.VerifyAsync("CC-2154", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2154);

        [Fact(DisplayName = "CC-2155")]
        public Task CC2155Async() => CanonicalCaseHarness.VerifyAsync("CC-2155", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2155);

        [Fact(DisplayName = "CC-2156")]
        public Task CC2156Async() => CanonicalCaseHarness.VerifyAsync("CC-2156", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2156);

        [Fact(DisplayName = "CC-2157")]
        public Task CC2157Async() => CanonicalCaseHarness.VerifyAsync("CC-2157", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2157);

        [Fact(DisplayName = "CC-2158")]
        public Task CC2158Async() => CanonicalCaseHarness.VerifyAsync("CC-2158", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2158);

        [Fact(DisplayName = "CC-2159")]
        public Task CC2159Async() => CanonicalCaseHarness.VerifyAsync("CC-2159", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2159);

        [Fact(DisplayName = "CC-2160")]
        public Task CC2160Async() => CanonicalCaseHarness.VerifyAsync("CC-2160", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2160);

        [Fact(DisplayName = "CC-2161")]
        public Task CC2161Async() => CanonicalCaseHarness.VerifyAsync("CC-2161", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2161);

        [Fact(DisplayName = "CC-2162")]
        public Task CC2162Async() => CanonicalCaseHarness.VerifyAsync("CC-2162", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2162);

        [Fact(DisplayName = "CC-2163")]
        public Task CC2163Async() => CanonicalCaseHarness.VerifyAsync("CC-2163", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2163);

        [Fact(DisplayName = "CC-2164")]
        public Task CC2164Async() => CanonicalCaseHarness.VerifyAsync("CC-2164", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2164);

        [Fact(DisplayName = "CC-2165")]
        public Task CC2165Async() => CanonicalCaseHarness.VerifyAsync("CC-2165", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2165);

        [Fact(DisplayName = "CC-2166")]
        public Task CC2166Async() => CanonicalCaseHarness.VerifyAsync("CC-2166", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2166);

        [Fact(DisplayName = "CC-2167")]
        public Task CC2167Async() => CanonicalCaseHarness.VerifyAsync("CC-2167", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2167);

        [Fact(DisplayName = "CC-2168")]
        public Task CC2168Async() => CanonicalCaseHarness.VerifyAsync("CC-2168", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2168);

        [Fact(DisplayName = "CC-2169")]
        public Task CC2169Async() => CanonicalCaseHarness.VerifyAsync("CC-2169", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2169);

        [Fact(DisplayName = "CC-2210")]
        public Task CC2210Async() => CanonicalCaseHarness.VerifyAsync("CC-2210", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2210);

        [Fact(DisplayName = "CC-2211")]
        public Task CC2211Async() => CanonicalCaseHarness.VerifyAsync("CC-2211", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2211);

        [Fact(DisplayName = "CC-2212")]
        public Task CC2212Async() => CanonicalCaseHarness.VerifyAsync("CC-2212", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2212);

        // CC-2294: Start values "no figure yet" of a record that only a deserializer loads: an Information at most. Row O1021 (PR-8e).
        private const string Source2294 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2294
            {
                // BEGIN_CITED
                internal readonly record struct Figures(   // <- MUST-FIRE here
                    double Mcc,
                    double GatedMcc = double.NaN,   // <- MUST-FIRE here
                    double CycleMeanSum = 0.0,   // <- MUST-FIRE here
                    ulong CycleMeanVisits = 0UL)   // <- MUST-FIRE here
                {
                    internal double MeanOfVisits => CycleMeanVisits == 0UL ? double.NaN : CycleMeanSum / CycleMeanVisits;
                }

                public static class Store
                {
                    public static double Mean(string json) => JsonSerializer.Deserialize<Figures>(json).MeanOfVisits;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2294")]
        public Task CC2294Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2294", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2294);

        // CC-2296: A power of two is searched by doubling where BitOperations does it; the range is checked with a throw, the step is still a number written in code. Turned-down row O0432.
        private const string Source2296 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2296
            {
                // BEGIN_CITED
                public static class Sizes
                {
                    public static int PowerOfTwoAtLeast(int value)
                    {
                        if (value <= 0 || value > 1 << 30)
                            throw new OverflowException("The capacity exceeds Int32 storage.");
                        var result = 1;
                        while (result < value)
                            result <<= 1;   // <- MUST-FIRE here
                        return result;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2296")]
        public Task CC2296Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2296", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2296);
    }
}
