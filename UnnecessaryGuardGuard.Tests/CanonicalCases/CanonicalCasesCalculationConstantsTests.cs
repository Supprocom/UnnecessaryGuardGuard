using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Numbers that only take part in a calculation, and their twins (CC-2400 through CC-2408).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCalculationConstantsTests
    {
        // CC-2400: seeds handed to a constructor whose members only take part in a calculation.
        private const string Source2400 =
            """"
            #nullable enable
            namespace CanonicalCase_2400
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong Upper, ulong Lower);

                public static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-NOT-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;   // <- MUST-NOT-FIRE here

                    public static Address Start(ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        return new Address(state.Upper ^ tag, state.Lower + tag);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2400")]
        public Task CC2400Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2400", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2400);

        // CC-2401: twin of CC-2400: one read of Upper stops a count.
        private const string Source2401 =
            """"
            #nullable enable
            namespace CanonicalCase_2401
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong Upper, ulong Lower);

                public static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;

                    public static Address Start(ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        return new Address(state.Upper ^ tag, state.Lower + tag);
                    }

                    public static bool Past(Address state, ulong count) => count > state.Upper;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2401")]
        public Task CC2401Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2401", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2401);

        // CC-2402: seeds handed to a constructor whose members are only compared between two addresses.
        private const string Source2402 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2402
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong First, ulong Second) : IComparable<Address>
                {
                    public int CompareTo(Address other)
                    {
                        var first = First.CompareTo(other.First);
                        return first != 0 ? first : Second.CompareTo(other.Second);
                    }

                    public static bool operator <(Address left, Address right) => left.CompareTo(right) < 0;
                    public static bool operator <=(Address left, Address right) => left.CompareTo(right) <= 0;
                    public static bool operator >(Address left, Address right) => left.CompareTo(right) > 0;
                    public static bool operator >=(Address left, Address right) => left.CompareTo(right) >= 0;
                }

                public static class Ordering
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-NOT-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;   // <- MUST-NOT-FIRE here

                    public static bool Precedes(Address other) => new Address(SeedFirst, SeedSecond) < other;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2402")]
        public Task CC2402Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2402", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2402);

        // CC-2403: twin of CC-2402: one read of First stops a count.
        private const string Source2403 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2403
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong First, ulong Second) : IComparable<Address>
                {
                    public int CompareTo(Address other)
                    {
                        var first = First.CompareTo(other.First);
                        return first != 0 ? first : Second.CompareTo(other.Second);
                    }

                    public static bool operator <(Address left, Address right) => left.CompareTo(right) < 0;
                    public static bool operator <=(Address left, Address right) => left.CompareTo(right) <= 0;
                    public static bool operator >(Address left, Address right) => left.CompareTo(right) > 0;
                    public static bool operator >=(Address left, Address right) => left.CompareTo(right) >= 0;
                }

                public static class Ordering
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;

                    public static bool Precedes(Address other) => new Address(SeedFirst, SeedSecond) < other;

                    public static bool Past(Address address, ulong count) => count > address.First;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2403")]
        public Task CC2403Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2403", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2403);

        // CC-2404: twin of CC-2400: Upper is also handed to a library method that the code does not show.
        private const string Source2404 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2404
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong Upper, ulong Lower);

                public static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;

                    public static Address Start(ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        return new Address(state.Upper ^ tag, state.Lower + tag);
                    }

                    public static void Show(Address state) => Console.WriteLine(state.Upper);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2404")]
        public Task CC2404Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2404", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2404);

        // CC-2405: a number handed to a constructor for a member that sizes an array.
        private const string Source2405 =
            """"
            #nullable enable
            namespace CanonicalCase_2405
            {
                // BEGIN_CITED
                public sealed class Options
                {
                    public Options(int size) => Size = size;

                    public int Size { get; set; }
                }

                public static class Buffers
                {
                    private const int DefaultSize = 30;   // <- MUST-FIRE here

                    public static byte[] Make()
                    {
                        var options = new Options(DefaultSize);
                        return new byte[options.Size];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2405")]
        public Task CC2405Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2405", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2405);

        // CC-2406: a number handed to a constructor for a member that the code never reads.
        private const string Source2406 =
            """"
            #nullable enable
            namespace CanonicalCase_2406
            {
                // BEGIN_CITED
                public sealed class Options
                {
                    public Options(int size) => Size = size;

                    public int Size { get; set; }
                }

                public static class Building
                {
                    private const int DefaultSize = 30;   // <- MUST-FIRE here

                    public static Options Make() => new Options(DefaultSize);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2406")]
        public Task CC2406Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2406", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2406);

        // CC-2407: a literal handed to a native function, whose meaning the code does not show.
        private const string Source2407 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2407
            {
                // BEGIN_CITED
                public static class Device
                {
                    [DllImport("device")]
                    private static extern int Fill(nint target, byte value, nuint count);

                    public static void Clear(nint target, nuint count)
                    {
                        if (Fill(target, 0, count) != 0) throw new InvalidOperationException("The fill failed.");   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2407")]
        public Task CC2407Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2407", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2407);

        // CC-2408: twin of CC-2407: the caller gives the value.
        private const string Source2408 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2408
            {
                // BEGIN_CITED
                public static class Device
                {
                    [DllImport("device")]
                    private static extern int Fill(nint target, byte value, nuint count);

                    public static void Clear(nint target, byte value, nuint count)
                    {
                        if (Fill(target, value, count) != 0) throw new InvalidOperationException("The fill failed.");   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2408")]
        public Task CC2408Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2408", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2408);
    }
}
