using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // UGG4002: floating-point reads that throw on missing bytes, and MemoryMarshal.Cast after a check of the length.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesFloatReadsTests
    {
        // CC-2370: a float read throws on a short span, and every bit pattern is a float.
        private const string Source2370 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2370
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static float One(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadSingleLittleEndian(bytes);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2370")]
        public Task CC2370Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2370", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2370);

        // CC-2371: twin of CC-2370: the float sizes an allocation.
        private const string Source2371 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2371
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static byte[] Make(ReadOnlySpan<byte> bytes) => new byte[(int)BinaryPrimitives.ReadSingleLittleEndian(bytes)];   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2371")]
        public Task CC2371Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2371", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2371);

        // CC-2372: a Try read of a double whose failing side throws.
        private const string Source2372 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2372
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Two(ReadOnlySpan<byte> bytes) => BinaryPrimitives.TryReadDoubleLittleEndian(bytes, out var value) ? value : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2372")]
        public Task CC2372Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2372", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2372);

        // CC-2373: twin of CC-2372: the failing side gives a default.
        private const string Source2373 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2373
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Two(ReadOnlySpan<byte> bytes) => BinaryPrimitives.TryReadDoubleLittleEndian(bytes, out var value) ? value : default;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2373")]
        public Task CC2373Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2373", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2373);

        // CC-2374: BitConverter reads a float from a span, and throws on a short one.
        private const string Source2374 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2374
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static float One(ReadOnlySpan<byte> bytes) => BitConverter.ToSingle(bytes);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2374")]
        public Task CC2374Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2374", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2374);

        // CC-2375: twin of CC-2374: the span is read as a character.
        private const string Source2375 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2375
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static char One(ReadOnlySpan<byte> bytes) => BitConverter.ToChar(bytes);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2375")]
        public Task CC2375Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2375", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2375);

        // CC-2376: MemoryMarshal reads a Half, and throws on a short span.
        private const string Source2376 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2376
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static Half One(ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<Half>(bytes);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2376")]
        public Task CC2376Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2376", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2376);

        // CC-2377: twin of CC-2376: not every byte is a bool.
        private const string Source2377 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2377
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool One(ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<bool>(bytes);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2377")]
        public Task CC2377Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2377", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2377);

        // CC-2378: a cast to doubles after the length was found whole.
        private const string Source2378 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2378
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<byte> bytes) => bytes.Length % sizeof(double) == 0 ? MemoryMarshal.Cast<byte, double>(bytes).Length : throw new InvalidOperationException();   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2378")]
        public Task CC2378Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2378", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2378);

        // CC-2379: twin of CC-2378: the length is checked for the size of a float.
        private const string Source2379 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2379
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<byte> bytes) => bytes.Length % sizeof(float) == 0 ? MemoryMarshal.Cast<byte, double>(bytes).Length : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2379")]
        public Task CC2379Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2379", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2379);

        // CC-2380: a cast of ints to longs after an odd count was refused.
        private const string Source2380 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2380
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<int> values)
                    {
                        if (values.Length % (sizeof(long) / sizeof(int)) != 0) throw new InvalidOperationException();
                        return MemoryMarshal.Cast<int, long>(values).Length;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2380")]
        public Task CC2380Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2380", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2380);

        // CC-2381: twin of CC-2380: the check is in single ints.
        private const string Source2381 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2381
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<int> values)
                    {
                        if (values.Length % sizeof(byte) != 0) throw new InvalidOperationException();
                        return MemoryMarshal.Cast<int, long>(values).Length;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2381")]
        public Task CC2381Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2381", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2381);

        // CC-2382: twin of CC-2378: the length of another span is checked.
        private const string Source2382 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2382
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> other) => other.Length % sizeof(double) == 0 ? MemoryMarshal.Cast<byte, double>(bytes).Length : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2382")]
        public Task CC2382Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2382", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2382);

        // CC-2383: twin of CC-2378: the failing side returns without a word.
        private const string Source2383 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2383
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<byte> bytes)
                    {
                        if (bytes.Length % sizeof(double) != 0) return default;
                        return MemoryMarshal.Cast<byte, double>(bytes).Length;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2383")]
        public Task CC2383Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2383", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2383);

        // CC-2384: twin of CC-2378: not every byte is a bool.
        private const string Source2384 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2384
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(ReadOnlySpan<byte> bytes) => bytes.Length % sizeof(bool) == 0 ? MemoryMarshal.Cast<byte, bool>(bytes).Length : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2384")]
        public Task CC2384Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2384", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2384);

        // CC-2385: twin of CC-2378: the target is a struct of its own.
        private const string Source2385 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2385
            {
                // BEGIN_CITED
                public static class Host
                {
                    public readonly record struct Id(int Value);

                    public static int Count(ReadOnlySpan<byte> bytes) => bytes.Length % sizeof(int) == 0 ? MemoryMarshal.Cast<byte, Id>(bytes).Length : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2385")]
        public Task CC2385Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2385", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2385);

        // CC-2386: twin of CC-2378: not every pattern of bytes is a named value of an enum.
        private const string Source2386 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2386
            {
                // BEGIN_CITED
                public static class Host
                {
                    public enum Colour { Red, Green }

                    public static int Count(ReadOnlySpan<byte> bytes) => bytes.Length % sizeof(int) == 0 ? MemoryMarshal.Cast<byte, Colour>(bytes).Length : throw new InvalidOperationException();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2386")]
        public Task CC2386Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2386", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2386);
    }
}
