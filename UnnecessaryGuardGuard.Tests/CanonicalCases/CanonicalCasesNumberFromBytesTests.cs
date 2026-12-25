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
                    private static int Read(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here

                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var index = Read(bytes);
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
    }
}
