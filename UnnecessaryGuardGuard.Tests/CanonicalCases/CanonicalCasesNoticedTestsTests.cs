using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A check is noticed only where every way through its failing side says so, and a length check only where it rules out a wrong length.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNoticedTestsTests
    {
        // CC-2800: what follows a kind test throws only behind a condition; the other way returns with nothing said.
        private const string Source2800 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2800
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Name(JsonElement value, bool strict)
                    {
                        if (value.ValueKind == JsonValueKind.String) return value.GetString();   // <- MUST-FIRE here
                        if (strict) throw new InvalidOperationException();
                        return "";
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2800")]
        public Task CC2800Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2800", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2800);

        // CC-2875: twin of CC-2800: every way through what follows the test throws.
        private const string Source2875 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2875
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Name(JsonElement value, bool strict)
                    {
                        if (value.ValueKind == JsonValueKind.String) return value.GetString();   // <- MUST-NOT-FIRE here
                        if (strict) throw new InvalidOperationException();
                        throw new ArgumentException("not a string");
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2875")]
        public Task CC2875Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2875", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2875);

        // CC-2801: the failing side of a kind test throws only behind a condition; the other way returns with nothing said.
        private const string Source2801 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2801
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Name(JsonElement value, bool strict)
                    {
                        if (value.ValueKind != JsonValueKind.String)   // <- MUST-FIRE here
                        {
                            if (strict) throw new InvalidOperationException();
                            return "";
                        }

                        return value.GetString();
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2801")]
        public Task CC2801Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2801", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2801);

        // CC-2876: twin of CC-2801: both ways through the failing side throw.
        private const string Source2876 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2876
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Name(JsonElement value, bool strict)
                    {
                        if (value.ValueKind != JsonValueKind.String)   // <- MUST-NOT-FIRE here
                        {
                            if (strict) throw new InvalidOperationException();
                            throw new ArgumentException("not a string");
                        }

                        return value.GetString();
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2876")]
        public Task CC2876Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2876", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2876);

        // CC-2802: a number from bytes is kept in a local, and another value is refused with nothing said.
        private const string Source2802 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2802
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static ulong Sequence(byte[] bytes)
                    {
                        if (bytes.Length < 16) throw new ArgumentException("short", nameof(bytes));
                        var magic = BinaryPrimitives.ReadUInt64LittleEndian(bytes);   // <- MUST-FIRE here
                        if (magic != 0x5547475F48454144UL) return 0;
                        return BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(8));
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2802")]
        public Task CC2802Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2802", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2802);

        // CC-2877: twin of CC-2802: another value is refused with a throw.
        private const string Source2877 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;
            namespace CanonicalCase_2877
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static ulong Sequence(byte[] bytes)
                    {
                        if (bytes.Length < 16) throw new ArgumentException("short", nameof(bytes));
                        var magic = BinaryPrimitives.ReadUInt64LittleEndian(bytes);   // <- MUST-NOT-FIRE here
                        if (magic != 0x5547475F48454144UL) throw new ArgumentException("magic", nameof(bytes));
                        return BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(8));
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2877")]
        public Task CC2877Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2877", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2877);

        // CC-2652: the length is compared with exactly what the cast needs, so no byte is left over.
        private const string Source2652 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2652
            {
                // BEGIN_CITED
                public static class Columns
                {
                    public static int Count(ReadOnlySpan<byte> bytes, int count) =>
                        bytes.Length == checked(count * sizeof(double))
                            ? MemoryMarshal.Cast<byte, double>(bytes).Length   // <- MUST-NOT-FIRE here
                            : throw new InvalidDataException("The length is wrong.");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2652")]
        public Task CC2652Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2652", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2652);

        // CC-2878: twin of CC-2652: a longer span passes the check, and its last bytes may fill no double.
        private const string Source2878 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2878
            {
                // BEGIN_CITED
                public static class Columns
                {
                    public static int Count(ReadOnlySpan<byte> bytes, int count) =>
                        bytes.Length >= checked(count * sizeof(double))
                            ? MemoryMarshal.Cast<byte, double>(bytes).Length   // <- MUST-FIRE here
                            : throw new InvalidDataException("The length is wrong.");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2878")]
        public Task CC2878Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2878", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2878);

        // CC-2653: the low bit of the length is tested, which is its remainder by two.
        private const string Source2653 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2653
            {
                // BEGIN_CITED
                public static class Columns
                {
                    public static int Count(ReadOnlySpan<byte> bytes) =>
                        (bytes.Length & 1) == 0
                            ? MemoryMarshal.Cast<byte, ushort>(bytes).Length   // <- MUST-NOT-FIRE here
                            : throw new InvalidDataException("The length is odd.");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2653")]
        public Task CC2653Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2653", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2653);

        // CC-2879: twin of CC-2653: the second bit says nothing about an odd length.
        private const string Source2879 =
            """"
            #nullable enable
            using System;
            using System.IO;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2879
            {
                // BEGIN_CITED
                public static class Columns
                {
                    public static int Count(ReadOnlySpan<byte> bytes) =>
                        (bytes.Length & 2) == 0
                            ? MemoryMarshal.Cast<byte, ushort>(bytes).Length   // <- MUST-FIRE here
                            : throw new InvalidDataException("The length is odd.");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2879")]
        public Task CC2879Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2879", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2879);

        // CC-2881: the failing side holds a ThrowIf helper, which returns where its condition does not hold, and then returns with nothing said.
        private const string Source2881 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2881
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Length(object value, string other)
                    {
                        if (value is not string text)   // <- MUST-FIRE here
                        {
                            ArgumentNullException.ThrowIfNull(other);
                            return 0;
                        }

                        return text.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2881")]
        public Task CC2881Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2881", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2881);

        // CC-2882: twin of CC-2881: the failing side throws whatever the other argument is.
        private const string Source2882 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2882
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Length(object value)
                    {
                        if (value is not string text)   // <- MUST-NOT-FIRE here
                        {
                            throw new ArgumentException("not a string");
                        }

                        return text.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2882")]
        public Task CC2882Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2882", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2882);

        // CC-2883: a yield return comes back, so what follows the check runs for a number too and says nothing about another value.
        private const string Source2883 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2883
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static IEnumerable<int> Numbers(object value)
                    {
                        if (value is int number)   // <- MUST-FIRE here
                        {
                            yield return number;
                        }

                        Console.WriteLine("not a number");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2883")]
        public Task CC2883Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2883", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2883);

        // CC-2884: twin of CC-2883: the branch leaves the iterator, so only another value reaches the message.
        private const string Source2884 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2884
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static IEnumerable<int> Numbers(object value)
                    {
                        if (value is int number)   // <- MUST-NOT-FIRE here
                        {
                            Console.WriteLine(number);
                            yield break;
                        }

                        Console.WriteLine("not a number");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2884")]
        public Task CC2884Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2884", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2884);
    }
}
