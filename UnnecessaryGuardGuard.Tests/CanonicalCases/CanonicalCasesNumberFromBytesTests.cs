using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// UGG4002 for a whole number read from bytes: reported only where the number goes on, unchecked, into an index or the size of an
    /// allocation. Each case with its twin.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNumberFromBytesTests
    {
        // CC-2140: O0502, the number read is the index.
        private const string Source2140 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2140
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return table[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2140")]
        public Task CC2140Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2140", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2140);

        // CC-2141: O0502, the twin of 2140: a value outside the range throws.
        private const string Source2141 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2141
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (number < 0 || number >= table.Length) throw new ArgumentException("index");
                        return table[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2141")]
        public Task CC2141Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2141", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2141);

        // CC-2142: O0502, the number is returned, and the caller uses it as an index.
        private const string Source2142 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2142
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int Read(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt32LittleEndian(bytes);

                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var index = Read(bytes);   // <- MUST-FIRE here
                        return table[index];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2142")]
        public Task CC2142Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2142", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2142);

        // CC-2143: O0502, the twin of 2141: the test only returns.
        private const string Source2143 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2143
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        if (number < 0 || number >= table.Length) return 0;
                        return table[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2143")]
        public Task CC2143Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2143", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2143);

        // CC-2144: O0502, the number sizes an allocation.
        private const string Source2144 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2144
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[]? Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2144")]
        public Task CC2144Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2144", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2144);

        // CC-2145: O0502, the twin of 2144: the count is compared with the length of the data first.
        private const string Source2145 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2145
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[]? Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (number < 0 || (long)number * sizeof(double) > bytes.Length) throw new ArgumentException("count");
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2145")]
        public Task CC2145Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2145", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2145);

        // CC-2146: O0502, the twin of 2145: the test only returns.
        private const string Source2146 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2146
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[]? Room(ReadOnlySpan<byte> bytes, int most)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        if (number > most) return null;
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2146")]
        public Task CC2146Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2146", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2146);

        // CC-2147: O0502, the failing side prints.
        private const string Source2147 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2147
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[]? Room(ReadOnlySpan<byte> bytes, int most)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (number > most) { Console.Error.WriteLine("count " + number); return null; }
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2147")]
        public Task CC2147Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2147", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2147);

        // CC-2148: O0502, handed to a method of the source that throws for a value outside the range.
        private const string Source2148 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2148
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static void Require(int value, int most)
                    {
                        if (value < 0 || value > most) throw new ArgumentException("count");
                    }

                    public static double[]? Room(ReadOnlySpan<byte> bytes, int most)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        Require(number, most);
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2148")]
        public Task CC2148Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2148", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2148);

        // CC-2149: O0502, the twin of 2148: the method it is handed to checks nothing.
        private const string Source2149 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2149
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int Keep(int value) => value;

                    public static double[]? Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        Keep(number);
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2149")]
        public Task CC2149Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2149", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2149);

        // CC-2237: O0502, an element of an array is taken at the number.
        private const string Source2237 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2237
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static string At(ReadOnlySpan<byte> bytes, string[] names)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return names[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2237")]
        public Task CC2237Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2237", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2237);

        // CC-2238: O0502, the twin of 2237: on a dictionary the number is a key, and a wrong one is not found.
        private const string Source2238 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2238
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static string At(ReadOnlySpan<byte> bytes, System.Collections.Generic.Dictionary<int, string> names)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        return names[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2238")]
        public Task CC2238Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2238", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2238);

        // CC-2239: O0502, a method that only passes the read on is judged at its call.
        private const string Source2239 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2239
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int Next(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt32LittleEndian(bytes);

                    public static int At(ReadOnlySpan<byte> bytes, int[] table) => table[Next(bytes)];   // <- MUST-FIRE here
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2239")]
        public Task CC2239Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2239", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2239);

        // CC-2240: O0502, the twin of 2239: the number is checked at the call.
        private const string Source2240 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2240
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int Next(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt32LittleEndian(bytes);

                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var number = Next(bytes);   // <- MUST-NOT-FIRE here
                        if (number < 0 || number >= table.Length) throw new ArgumentException("number");
                        return table[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2240")]
        public Task CC2240Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2240", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2240);

        // CC-2241: O0502, the reads fill an array, and the caller uses an element as an index.
        private const string Source2241 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2241
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-FIRE here
                        return result;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2241")]
        public Task CC2241Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2241", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2241);

        // CC-2242: O0502, the twin of 2241: Any over the elements throws.
        private const string Source2242 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2242
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-NOT-FIRE here
                        return result;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        if (System.Linq.Enumerable.Any(offsets, offset => offset < 0 || offset >= table.Length)) throw new ArgumentException("offset");
                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2242")]
        public Task CC2242Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2242", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2242);

        // CC-2243: O0502, the twin of 2241: a loop over the elements throws.
        private const string Source2243 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2243
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-NOT-FIRE here
                        return result;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        foreach (var offset in offsets)
                        {
                            if (offset < 0 || offset >= table.Length) throw new ArgumentException("offset");
                        }

                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2243")]
        public Task CC2243Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2243", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2243);

        // CC-2244: O0502, the twin of 2241: a method of the source that takes the array throws.
        private const string Source2244 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2244
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-NOT-FIRE here
                        return result;
                    }

                    private static void Require(int[] offsets, int most)
                    {
                        if (System.Linq.Enumerable.Any(offsets, offset => offset < 0 || offset >= most)) throw new ArgumentException("offset");
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        Require(offsets, table.Length);
                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2244")]
        public Task CC2244Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2244", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2244);

        // CC-2245: O0502, an indexer of a list by its interface.
        private const string Source2245 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2245
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int At(ReadOnlySpan<byte> bytes, System.Collections.Generic.IReadOnlyList<int> table)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return table[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2245")]
        public Task CC2245Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2245", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2245);

        // CC-2246: O0502, the shape of O0502: the array goes into an object, and the index is taken from a field of it.
        private const string Source2246 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2246
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-FIRE here
                        return result;
                    }

                    public sealed class Plan
                    {
                        private readonly int[] _offsets;

                        public Plan(int[] offsets) => _offsets = offsets;

                        public int At(int[] table) => table[_offsets[0]];
                    }

                    public static Plan FromImage(ReadOnlySpan<byte> bytes, int count) => new(Ints(bytes, count));
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2246")]
        public Task CC2246Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2246", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2246);

        // CC-2251: O0502, a test of an element throws.
        private const string Source2251 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2251
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-NOT-FIRE here
                        return result;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        if (offsets[0] < 0 || offsets[0] >= table.Length) throw new ArgumentException("offset");
                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2251")]
        public Task CC2251Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2251", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2251);

        // CC-2252: O0502, the twin of 2251: only whether there is an array and how many elements it has are tested.
        private const string Source2252 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2252
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int[] Ints(ReadOnlySpan<byte> bytes, int count)
                    {
                        var result = new int[count];
                        for (var i = 0; i < count; i++)
                            result[i] = BinaryPrimitives.ReadInt32LittleEndian(bytes[(i * sizeof(int))..]);   // <- MUST-FIRE here
                        return result;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table, int count)
                    {
                        var offsets = Ints(bytes, count);
                        if (offsets == null || offsets.Length != count) throw new ArgumentException("offsets");
                        return table[offsets[0]];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2252")]
        public Task CC2252Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2252", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberIndexes, Source2252);
    }
}
