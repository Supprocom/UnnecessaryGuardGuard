using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// MUST-NOT cases that pin the exemptions of the pre-main index: a mask test (A1), the TimeSpan zero in every spelling and the
    /// infinite timeout (A3). Each goes red with its arm of the analyzer forced off (Overwatch repo, reports/2026-12-19-pre-main-index.md, 6.2).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesPremainTests
    {
        private const string Source1370 =
            """"
            using System;
            using System.Threading;
            using System.Threading.Tasks;

            namespace CanonicalCase_1370
            {
                internal static class Name1
                {
                    private const int Mask = 0x30;

            // BEGIN_CITED
                    internal static bool Name2(int value1)
                    {
                        return (value1 & Mask) == Mask;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1371 =
            """"
            using System;
            using System.Threading;
            using System.Threading.Tasks;

            namespace CanonicalCase_1371
            {
                internal static class Name1
                {

            // BEGIN_CITED
                    internal static bool Name2(TimeSpan value1)
                    {
                        return value1 > TimeSpan.FromSeconds(0);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1372 =
            """"
            using System;
            using System.Threading;
            using System.Threading.Tasks;

            namespace CanonicalCase_1372
            {
                internal static class Name1
                {

            // BEGIN_CITED
                    internal static bool Name2(TimeSpan value1)
                    {
                        return value1 > new TimeSpan(0);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1373 =
            """"
            using System;
            using System.Threading;
            using System.Threading.Tasks;

            namespace CanonicalCase_1373
            {
                internal static class Name1
                {

            // BEGIN_CITED
                    internal static void Name2(CancellationTokenSource value1)
                    {
                        value1.CancelAfter(Timeout.Infinite);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1374 =
            """"
            using System;
            using System.Threading;
            using System.Threading.Tasks;

            namespace CanonicalCase_1374
            {
                internal static class Name1
                {

            // BEGIN_CITED
                    internal static bool Name2(Task value1)
                    {
                        return value1.Wait(Timeout.InfiniteTimeSpan);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1375 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1375
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static bool Name2(IEnumerable<string> value1)
                    {
                        foreach (var value2 in value1)
                        {
                            if (value2.StartsWith("key:", StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
                        }

                        return false;
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1376 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1376
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static List<string> Name2(IEnumerable<string> value1)
                    {
                        var value2 = new List<string>();
                        foreach (var value3 in value1)
                        {
                            if (!value3.StartsWith("key:", StringComparison.Ordinal))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value2.Add(value3.Substring(4));
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1370")]
        public Task CC1370Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1370",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1370);

        [Fact(DisplayName = "CC-1371")]
        public Task CC1371Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1371",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1371);

        [Fact(DisplayName = "CC-1372")]
        public Task CC1372Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1372",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1372);

        [Fact(DisplayName = "CC-1373")]
        public Task CC1373Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1373",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1373);

        [Fact(DisplayName = "CC-1374")]
        public Task CC1374Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1374",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1374);

        [Fact(DisplayName = "CC-1375")]
        public Task CC1375Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1375",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoDropAtAnySeverity,
                Source1375);

        [Fact(DisplayName = "CC-1376")]
        public Task CC1376Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1376",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoDropAtAnySeverity,
                Source1376);
    }
}
