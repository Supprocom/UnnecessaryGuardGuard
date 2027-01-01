using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// UGG4002: a number read from bytes stays unchecked through arithmetic that does not bound it, through a field and into every
    /// .NET member that allocates by it. Each case with its twin.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesByteNumberTests
    {
        // CC-2790: adding to the number leaves it as unchecked as it was, and it still sizes the allocation.
        private const string Source2790 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2790
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        number += 1;
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2790")]
        public Task CC2790Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2790", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2790);

        // CC-2885: the twin of 2790: a remainder is bounded by the operation itself.
        private const string Source2885 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2885
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        number %= 16;
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2885")]
        public Task CC2885Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2885", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2885);

        // CC-2793: an array taken from GC.AllocateUninitializedArray is as large as the number says.
        private const string Source2793 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2793
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static byte[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return GC.AllocateUninitializedArray<byte>(number);
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2793")]
        public Task CC2793Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2793", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2793);

        // CC-2886: the twin of 2793: a number outside the range throws first.
        private const string Source2886 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2886
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static byte[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (number < 0 || number > bytes.Length) throw new ArgumentException("count");
                        return GC.AllocateUninitializedArray<byte>(number);
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2886")]
        public Task CC2886Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2886", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2886);

        // CC-2794: a left shift of the number is another unchecked number.
        private const string Source2794 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2794
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static byte[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return new byte[number << 3];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2794")]
        public Task CC2794Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2794", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2794);

        // CC-2887: the twin of 2794: a mask with a constant bounds the number.
        private const string Source2887 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2887
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static byte[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        return new byte[number & 63];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2887")]
        public Task CC2887Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2887", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2887);

        // CC-2799: the number is stored in a field, and the field sizes the allocation.
        private const string Source2799 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2799
            {
                internal sealed class Holder
                {
            // BEGIN_CITED
                    private int _count;

                    public double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        _count = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return new double[_count];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2799")]
        public Task CC2799Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2799", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2799);

        // CC-2888: the twin of 2799: the field is tested before it sizes the allocation.
        private const string Source2888 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2888
            {
                internal sealed class Holder
                {
            // BEGIN_CITED
                    private int _count;

                    public double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        _count = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (_count < 0 || _count > bytes.Length) throw new ArgumentException("count");
                        return new double[_count];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2888")]
        public Task CC2888Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2888", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2888);

        // CC-2889: a log of a positive number checks no range from above, and handing it to the log is no use of it.
        private const string Source2889 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2889
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        if (number > 0) Console.WriteLine(number);
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2889")]
        public Task CC2889Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2889", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2889);

        // CC-2890: the twin of 2889: what is logged is a number above a bound.
        private const string Source2890 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2890
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (number > 1024) Console.WriteLine(number);
                        return new double[number];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2890")]
        public Task CC2890Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2890", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2890);

        // CC-2891: a conditional that hands on the number gives an unchecked number.
        private const string Source2891 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2891
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        return new double[number > 16 ? number : 16];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2891")]
        public Task CC2891Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2891", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2891);

        // CC-2892: the twin of 2891: the number only chooses between two constants.
        private const string Source2892 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2892
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        return new double[number > 16 ? 16 : 8];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2892")]
        public Task CC2892Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2892", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2892);

        // CC-2893: added into a local sum, the number makes the sum as unchecked as itself.
        private const string Source2893 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2893
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-FIRE here
                        var total = 8;
                        total += number;
                        return new double[total];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2893")]
        public Task CC2893Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2893", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.UntypedNumberSizes, Source2893);

        // CC-2894: the twin of 2893: only a remainder of the number goes into the sum.
        private const string Source2894 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2894
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static double[] Room(ReadOnlySpan<byte> bytes)
                    {
                        var number = BinaryPrimitives.ReadInt32LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        var total = 8;
                        total += number % 16;
                        return new double[total];
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2894")]
        public Task CC2894Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2894", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoUntypedNumber, Source2894);
    }
}
