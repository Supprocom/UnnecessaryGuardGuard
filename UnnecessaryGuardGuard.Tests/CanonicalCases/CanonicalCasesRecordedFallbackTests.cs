using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// A log or throw that runs on EVERY path where a <c>??</c> takes its default, before the value is used, is a trace (Overwatch ruling, 19 Dec):
    /// no Warning there, for Class 3 (UGG3103) and Class 7 (UGG7001) alike. A log that only some of those paths pass, or one on a non-null path,
    /// does not clear it. One pair per class, each on an int? PARAMETER: logged on every null path (MUST-NOT), and two null paths with a log on only one (MUST-FIRE). The Trace and Debug cases (CC-1388, CC-1389, CC-1430, CC-1431) define TRACE in the source, as a default build does: Trace.WriteLine is compiled in and Debug.WriteLine is not. Class 3 uses neutral names; Class 7 uses the name of CC-1316 (optionalTimeout), which is what makes its 0 a limit.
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
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Run(int? optionalTimeout)
                    {
                        if (optionalTimeout is null)
                        {
                            Console.WriteLine("no timeout; using 0");
                        }

                        var timeout = optionalTimeout ?? 0;   // <- MUST-NOT-FIRE here
                        return timeout;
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
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Run(int? optionalTimeout, bool verbose)
                    {
                        if (optionalTimeout is null && verbose)
                        {
                            Console.WriteLine("no timeout; using 0");
                        }

                        var timeout = optionalTimeout ?? 0;   // <- MUST-FIRE here
                        return timeout;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1384 =
            """"
            using System;

            namespace CanonicalCase_1384
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Run(int? p, bool v)
                    {
                        if (p is null && v)
                        {
                            Console.WriteLine("no value; using 0");
                        }

                        var n = p ?? 0;   // <- MUST-FIRE here
                        return n;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1385 =
            """"
            using System;

            namespace CanonicalCase_1385
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        var value2 = value1 ?? 0;   // <- MUST-NOT-FIRE here
                        if (value1 is null)
                        {
                            Console.WriteLine("no value; using the default");
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1386 =
            """"
            using System;

            namespace CanonicalCase_1386
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        var value2 = value1 ?? 0;   // <- MUST-FIRE here
                        var value3 = value2 + 1;
                        if (value1 is null)
                        {
                            Console.WriteLine("no value; using the default");
                        }

                        return value3;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1387 =
            """"
            using System;

            namespace CanonicalCase_1387
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        var value2 = value1 ?? 0;   // <- MUST-NOT-FIRE here
                        if (value1 is null)
                        {
                            throw new InvalidOperationException("no value");
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1388 =
            """"
            #define TRACE
            using System;
            using System.Diagnostics;

            namespace CanonicalCase_1388
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        if (value1 is null)
                        {
                            Trace.WriteLine("no value; using the default");
                        }

                        return value1 ?? 0;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1389 =
            """"
            #define TRACE
            using System;
            using System.Diagnostics;

            namespace CanonicalCase_1389
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static int Timeout(int? value1)
                    {
                        if (value1 is null)
                        {
                            Debug.WriteLine("no value; using the default");
                        }

                        return value1 ?? 0;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1430 =
            """"
            #define TRACE
            using System;
            using System.Diagnostics;

            namespace CanonicalCase_1430
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Report(int? value1)
                    {
                        Trace.WriteLine(value1 ?? 0);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1431 =
            """"
            #define TRACE
            using System;
            using System.Diagnostics;

            namespace CanonicalCase_1431
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Report(int? value1)
                    {
                        Debug.WriteLine(value1 ?? 0);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1380")]
        public Task CC1380Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1380",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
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
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1382);

        [Fact(DisplayName = "CC-1383")]
        public Task CC1383Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1383",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1383);

        [Fact(DisplayName = "CC-1384")]
        public Task CC1384Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1384",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1384);

        [Fact(DisplayName = "CC-1385")]
        public Task CC1385Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1385",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1385);

        [Fact(DisplayName = "CC-1386")]
        public Task CC1386Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1386",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
                Source1386);

        [Fact(DisplayName = "CC-1387")]
        public Task CC1387Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1387",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1387);

        [Fact(DisplayName = "CC-1388")]
        public Task CC1388Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1388",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1388);

        [Fact(DisplayName = "CC-1389")]
        public Task CC1389Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1389",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
                Source1389);

        [Fact(DisplayName = "CC-1430")]
        public Task CC1430Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1430",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1430);

        [Fact(DisplayName = "CC-1431")]
        public Task CC1431Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1431",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplaceOrUnnecessaryGuard,
                Source1431);
    }
}
