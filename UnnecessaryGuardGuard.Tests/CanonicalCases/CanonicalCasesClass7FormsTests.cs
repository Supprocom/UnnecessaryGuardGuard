using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// Class 7 judges three forms as the comparison they equal (owner, 20 Dec): count list patterns, GetValueOrDefault() and a number default written default (CC-1500 to CC-1505), and two exemptions that need a case of their own: sizeof(x) * 8 (CC-1506) and a bit test with &amp; (CC-1507).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesClass7FormsTests
    {
        // CC-1500: a list pattern that states a count, [_, _, ..], is value1.Length >= 2: the 2 is judged as it is in the comparison
        private const string Source1500 =
            """"
            using System;

            namespace CanonicalCase_1500
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static bool Several(int[] value1)
                    {
                        return value1 is [_, _, ..];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1501: a list pattern that states a count, [_], is value1.Length == 1: the 1 is judged as it is in the equality
        private const string Source1501 =
            """"
            using System;

            namespace CanonicalCase_1501
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static bool Exactly(int[] value1)
                    {
                        return value1 is [_];   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1502: GetValueOrDefault() on a nullable parameter is value1 ?? 0: the 0 is judged as it is in the fallback
        private const string Source1502 =
            """"
            using System;

            namespace CanonicalCase_1502
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        return value1.GetValueOrDefault();   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1503: a number default of 0 written as default is = 0: judged as the 0 it is, used as a bound here
        private const string Source1503 =
            """"
            using System;

            namespace CanonicalCase_1503
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Pick(int value1, int value2 = default)   // <- MUST-FIRE here
                    {
                        return value1 == value2 ? 0 : 1;
                    }
            // END_CITED
                }
            }
            """";

        // CC-1504: [_, ..] is value1.Length > 0: a zero bound, exempt
        private const string Source1504 =
            """"
            using System;

            namespace CanonicalCase_1504
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static bool Any(int[] value1)
                    {
                        return value1 is [_, ..];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1505: a default of 0 written default, here the zero of a TimeSpan, is the zero written TimeSpan.Zero: named, exempt (a number written = 0 as a parameter default has no exemption: UGG7002 fires on it, so there is no numeric twin)
        private const string Source1505 =
            """"
            using System;

            namespace CanonicalCase_1505
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static bool Elapsed(TimeSpan value1, TimeSpan value2 = default)   // <- MUST-NOT-FIRE here
                    {
                        return value1 > value2;
                    }
            // END_CITED
                }
            }
            """";

        // CC-1506: sizeof(x) * 8: the 8 converts bytes to bits, an operand, not a limit (owner, 15 Dec 12:50:50Z)
        private const string Source1506 =
            """"
            using System;
            using System.Runtime.CompilerServices;

            namespace CanonicalCase_1506
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static bool Fits(int value1)
                    {
                        return value1 < sizeof(ulong) * 8;   // <- MUST-NOT-FIRE here
                    }

                    public static bool FitsGeneric<T>(int value1)
                        where T : unmanaged
                    {
                        return value1 < Unsafe.SizeOf<T>() * 8;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1507: a mask tested against 0 with & is a bit test, not a choice (LimitsCollector.IsBitTest)
        private const string Source1507 =
            """"
            using System;

            namespace CanonicalCase_1507
            {
                internal static class Holder
                {
                    private const int Name1 = 0x30;

            // BEGIN_CITED
                    public static bool Any<T>(int value1, T value2)
                    {
                        return (value1 & Name1) != 0;   // <- MUST-NOT-FIRE here
                    }

                    public static bool None<T>(int value1, T value2)
                    {
                        return (value1 & Name1) is not 0;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1508: a GetValueOrDefault() on a nullable parameter that is logged on every null path is the traced x ?? 0 of CC-1380: silent, as its twin is
        private const string Source1508 =
            """"
            using System;

            namespace CanonicalCase_1508
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        if (value1 is null)
                        {
                            Console.WriteLine("no value; using the default");
                        }

                        return value1.GetValueOrDefault();   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // CC-1509: a recursion depth that starts at 0 as a parameter default is a default the caller gets without choosing it (Overwatch, 20 Dec): UGG7002, whatever the parameter means
        private const string Source1509 =
            """"
            using System;

            namespace CanonicalCase_1509
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Walk(int[] value1, int depth = 0)   // <- MUST-FIRE here
                    {
                        return depth < value1.Length ? Walk(value1, depth + 1) : depth;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1500")]
        public Task CC1500Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1500",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1500);

        [Fact(DisplayName = "CC-1501")]
        public Task CC1501Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1501",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1501);

        [Fact(DisplayName = "CC-1502")]
        public Task CC1502Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1502",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1502);

        [Fact(DisplayName = "CC-1503")]
        public Task CC1503Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1503",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1503);

        [Fact(DisplayName = "CC-1504")]
        public Task CC1504Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1504",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1504);

        [Fact(DisplayName = "CC-1505")]
        public Task CC1505Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1505",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1505);

        [Fact(DisplayName = "CC-1506")]
        public Task CC1506Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1506",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1506);

        [Fact(DisplayName = "CC-1507")]
        public Task CC1507Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1507",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1507);

        [Fact(DisplayName = "CC-1508")]
        public Task CC1508Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1508",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1508);

        [Fact(DisplayName = "CC-1509")]
        public Task CC1509Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1509",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1509);
    }
}
