using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>UGG4004: a number read from bytes used as an index, a length or a count without a check, each case with its twin.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNumberFromBytesTests
    {
        // CC-2140: O0502, a. the number read is the index.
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
                        var index = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        return table[index];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2140")]
        public Task CC2140Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2140", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.NumberFromBytesIndexes, Source2140);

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
                        var index = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        if (index < 0 || index >= table.Length) throw new ArgumentException("index");
                        return table[index];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2141")]
        public Task CC2141Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2141", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoNumberFromBytes, Source2141);

        // CC-2142: O0502, b. the number comes through a return value and a local.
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
                        var index = Read(bytes);
                        return table[index];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2142")]
        public Task CC2142Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2142", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.NumberFromBytesIndexes, Source2142);

        // CC-2143: O0502, the twin of 2142: the method that reads it checks it.
        private const string Source2143 =
            """"
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2143
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private static int Read(ReadOnlySpan<byte> bytes)
                    {
                        var index = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        ArgumentOutOfRangeException.ThrowIfNegative(index);
                        return index;
                    }

                    public static int At(ReadOnlySpan<byte> bytes, int[] table)
                    {
                        var index = Read(bytes);
                        return table[index];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2143")]
        public Task CC2143Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2143", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoNumberFromBytes, Source2143);

        // CC-2144: O0502, the number sizes an allocation, which nothing in .NET refuses.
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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        return new double[count];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2144")]
        public Task CC2144Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2144", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.NumberFromBytesSizes, Source2144);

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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        if (count < 0 || (long)count * sizeof(double) > bytes.Length) throw new ArgumentException("count");
                        return new double[count];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2145")]
        public Task CC2145Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2145", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoNumberFromBytes, Source2145);

        // CC-2146: O0502, a test that only returns is no check.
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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        if (count > most) return null;
                        return new double[count];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2146")]
        public Task CC2146Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2146", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.NumberFromBytesSizes, Source2146);

        // CC-2147: O0502, the twin of 2146: the failing side prints.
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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        if (count > most) { Console.Error.WriteLine("count " + count); return null; }
                        return new double[count];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2147")]
        public Task CC2147Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2147", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoNumberFromBytes, Source2147);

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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        Require(count, most);
                        return new double[count];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2148")]
        public Task CC2148Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2148", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoNumberFromBytes, Source2148);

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
                        var count = BinaryPrimitives.ReadInt32LittleEndian(bytes);
                        Keep(count);
                        return new double[count];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2149")]
        public Task CC2149Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2149", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.NumberFromBytesSizes, Source2149);
    }
}
