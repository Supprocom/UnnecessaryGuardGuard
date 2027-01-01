using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // UGG4002: a double read by a method where nothing checks the bytes or throws.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSettledReadsTests
    {
        // CC-2570: twin of CC-2060: Unsafe.ReadUnaligned reads past the end of the span without a word.
        private const string Source2570 =
            """"
            #nullable enable
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2570
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Score(ReadOnlySpan<byte> bytes) => Unsafe.ReadUnaligned<double>(in MemoryMarshal.GetReference(bytes));   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2570")]
        public Task CC2570Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2570", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2570);

        // CC-2571: twin of CC-2134: Unsafe.ReadUnaligned reads past the end of the array without a word.
        private const string Source2571 =
            """"
            #nullable enable
            using System.Runtime.CompilerServices;
            namespace CanonicalCase_2571
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static double Low(byte[] bytes) => Unsafe.ReadUnaligned<double>(ref bytes[0]);   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2571")]
        public Task CC2571Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2571", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2571);

        // CC-2572: twin of CC-2234: MemoryMarshal.Cast drops the bytes that fill no double, and nothing checks the length.
        private const string Source2572 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_2572
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Read(ReadOnlySpan<byte> table) => MemoryMarshal.Cast<byte, double>(table).Length;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2572")]
        public Task CC2572Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2572", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2572);
    }
}
