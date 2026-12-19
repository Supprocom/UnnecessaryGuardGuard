using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A log or throw that runs on EVERY path where a <c>??</c> takes its default, before the value is used, is a trace (Overwatch ruling, 19 Dec):
    /// no Warning there, for Class 3 (UGG3103) and Class 7 (UGG7001) alike. A log that only some of those paths pass, or one on a non-null path,
    /// does not clear it. One pair per class: logged on every null path (MUST-NOT), and two null paths with a log on only one (MUST-FIRE).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesRecordedFallbackTests
    {
        private const string Source1380 =
            """"
            using System;

            namespace CanonicalCase_1380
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

                        return value1 ?? 0;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1381 =
            """"
            using System;

            namespace CanonicalCase_1381
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1, bool value2)
                    {
                        if (value1 is null && value2)
                        {
                            Console.WriteLine("no value; using the default");
                        }

                        return value1 ?? 0;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1382 =
            """"
            using System;

            namespace CanonicalCase_1382
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Sum(int[] value1, int? value2)
                    {
                        if (value2 is null)
                        {
                            Console.WriteLine("no limit; using the default");
                        }

                        var value3 = value2 ?? 8;   // <- MUST-NOT-FIRE here
                        var value4 = 0;
                        for (var value5 = 0; value5 < value1.Length && value5 < value3; value5++)
                        {
                            value4 += value1[value5];
                        }

                        return value4;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1383 =
            """"
            using System;

            namespace CanonicalCase_1383
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Sum(int[] value1, int? value2, bool value6)
                    {
                        if (value2 is null && value6)
                        {
                            Console.WriteLine("no limit; using the default");
                        }

                        var value3 = value2 ?? 8;   // <- MUST-FIRE here
                        var value4 = 0;
                        for (var value5 = 0; value5 < value1.Length && value5 < value3; value5++)
                        {
                            value4 += value1[value5];
                        }

                        return value4;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1380")]
        public Task CC1380Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1380",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1380);

        [Fact(DisplayName = "CC-1381")]
        public Task CC1381Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1381",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
                Source1381);

        [Fact(DisplayName = "CC-1382")]
        public Task CC1382Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1382",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1382);

        [Fact(DisplayName = "CC-1383")]
        public Task CC1383Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1383",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1383);
    }
}
