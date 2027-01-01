using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for mixed seeds that are encoded or paired, and for a yes-or-no local function (CC-2650, CC-2651, CC-2654, CC-2925 through CC-2927).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSeedRoutesTests
    {
        // CC-2650: the mixed members are written out as bytes, which encodes them: nothing is compared with a seed or sized by it.
        private const string Source2650 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2650
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong Upper, ulong Lower);

                public static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-NOT-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;   // <- MUST-NOT-FIRE here

                    public static void Write(Span<byte> target, ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        var mixed = new Address(state.Upper ^ tag, state.Lower + tag);
                        BinaryPrimitives.WriteUInt64LittleEndian(target, mixed.Upper);
                        BinaryPrimitives.WriteUInt64LittleEndian(target[sizeof(ulong)..], mixed.Lower);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2650")]
        public Task CC2650Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2650", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2650);

        // CC-2925: twin of CC-2650: one mixed member is printed instead, and UGG cannot see what becomes of it.
        private const string Source2925 =
            """"
            #nullable enable
            using System;
            using System.Buffers.Binary;

            namespace CanonicalCase_2925
            {
                // BEGIN_CITED
                public readonly record struct Address(ulong Upper, ulong Lower);

                public static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;

                    public static void Write(Span<byte> target, ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        var mixed = new Address(state.Upper ^ tag, state.Lower + tag);
                        Console.WriteLine(mixed.Upper);
                        BinaryPrimitives.WriteUInt64LittleEndian(target[sizeof(ulong)..], mixed.Lower);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2925")]
        public Task CC2925Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2925", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2925);

        // CC-2651: the mixed members go into a returned tuple, which holds them unchanged, and no caller bounds anything by them.
        private const string Source2651 =
            """"
            #nullable enable

            namespace CanonicalCase_2651
            {
                // BEGIN_CITED
                internal readonly record struct Address(ulong Upper, ulong Lower);

                internal static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-NOT-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;   // <- MUST-NOT-FIRE here

                    internal static (ulong Upper, ulong Lower) Pair(ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        var mixed = new Address(state.Upper ^ tag, state.Lower + tag);
                        return (mixed.Upper, mixed.Lower);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2651")]
        public Task CC2651Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2651", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2651);

        // CC-2926: twin of CC-2651: a caller compares a count with an element of the returned tuple.
        private const string Source2926 =
            """"
            #nullable enable

            namespace CanonicalCase_2926
            {
                // BEGIN_CITED
                internal readonly record struct Address(ulong Upper, ulong Lower);

                internal static class Mixing
                {
                    private const ulong SeedFirst = 14695981039346656037UL;   // <- MUST-FIRE here
                    private const ulong SeedSecond = 7809847782465536322UL;

                    internal static (ulong Upper, ulong Lower) Pair(ulong tag)
                    {
                        var state = new Address(SeedFirst, SeedSecond);
                        var mixed = new Address(state.Upper ^ tag, state.Lower + tag);
                        return (mixed.Upper, mixed.Lower);
                    }

                    internal static bool Past(ulong tag, ulong count) => count > Pair(tag).Upper;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2926")]
        public Task CC2926Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2926", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2926);

        // CC-2654: a local function that only answers yes or no: its early return and the rest of it are one expression.
        private const string Source2654 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2654
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;

                        bool Allowed(int index)
                        {
                            if (index < 0)
                                return true;
                            var entry = entries[index];
                            if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-NOT-FIRE here
                                return false;
                            return entry.Trend switch
                            {
                                Trend.Up => false,
                                Trend.Down => !options.BothWays,
                                Trend.None => true,
                                _ => throw new InvalidOperationException("Not a trend."),
                            };
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2654")]
        public Task CC2654Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2654", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2654);

        // CC-2927: twin of CC-2654: the bypassed code counts into a local of the enclosing method, which is an effect.
        private const string Source2927 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2927
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        var seen = 0;
                        foreach (var production in productions)
                        {
                            if (Allowed(production))   // <- MUST-FIRE here
                                kept.Add(production);
                        }

                        kept.Add(seen);
                        return kept;

                        bool Allowed(int index)
                        {
                            if (index < 0)
                                return true;
                            var entry = entries[index];
                            if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))
                                return false;
                            seen++;
                            return entry.Trend switch
                            {
                                Trend.Up => false,
                                Trend.Down => !options.BothWays,
                                Trend.None => true,
                                _ => throw new InvalidOperationException("Not a trend."),
                            };
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2927")]
        public Task CC2927Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2927", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2927);
    }
}
