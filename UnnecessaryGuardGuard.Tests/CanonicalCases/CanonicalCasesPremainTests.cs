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

        // Why (owner, 20 Dec, via Overwatch 18:59Z: no branching paths, no narrowing): the skip bypasses code that only puts the element, or a projection of it, into the method's result.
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

        // Why (owner, 20 Dec, via Overwatch 18:59Z: no branching paths, no narrowing): the skip bypasses code that only puts the element, or a projection of it, into the method's result.
        private const string Source1390 =
            """"
            using System.Collections.Generic;

            namespace CanonicalCase_1390
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    /// <summary>Returns the whole numbers that the given texts parse to.</summary>
                    internal static List<int> Name2(IEnumerable<string> value1)
                    {
                        var value2 = new List<int>();
                        foreach (var value3 in value1)
                        {
                            if (!int.TryParse(value3, out var value4))   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value2.Add(value4);
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        // Why (owner, 20 Dec, via Overwatch 18:59Z: no branching paths, no narrowing): the skip bypasses code that only puts the element, or a projection of it, into the method's result.
        private const string Source1391 =
            """"
            namespace CanonicalCase_1391
            {
                internal sealed class Name1
                {
                    internal bool Name2;
                    internal int Name3;
                }

                internal static class Name4
                {
            // BEGIN_CITED
                    /// <summary>Returns a new array that starts with the elements that are not flagged.</summary>
                    internal static Name1[] Name5(Name1[] value1)
                    {
                        var value2 = new Name1[value1.Length * 2];
                        var value3 = 0;
                        foreach (var value4 in value1)
                        {
                            if (value4.Name2)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            value2[value3++] = value4;
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        // Why (Overwatch ruling 20 Dec 19:40Z): Name4 puts the element into a collection the caller passes in and the method does other work with it, so the elements after a flagged one are processed without the guard and lost with it: the input 1,2(flagged),3,4 gives 1,3,4 without the guard and 1 with it (OutputOnlySkipTests.AFlaggedElementFollowedByUnflaggedOnesIsLostWithTheGuard).
        private const string Source1392 =
            """"
            using System.Collections.Generic;

            namespace CanonicalCase_1392
            {
                internal sealed class Name1
                {
                    internal bool Name2;
                }

                internal static class Name3
                {
                    private static void Name4(Name1 value1, List<Name1> value2) { value2.Add(value1); }

            // BEGIN_CITED
                    internal static void Name5(IEnumerable<Name1> value1, List<Name1> value3)
                    {
                        foreach (var value2 in value1)
                        {
                            if (value2.Name2)   // <- MUST-FIRE here
                            {
                                return;
                            }

                            Name4(value2, value3);
                        }
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1393 =
            """"
            namespace CanonicalCase_1393
            {
                internal static class Name1
                {
                    internal static int Name2(int value1, int value2, int value3) => value1 + value2 + value3;
                }

                internal static class Name3
                {
            // BEGIN_CITED
                    internal static int Name4(int value1)
                    {
                        return Name1.Name2(value1, 0, 10);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1394 =
            """"
            using System;
            using System.Threading;

            namespace CanonicalCase_1394
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static void Name2(CancellationTokenSource value1)
                    {
                        value1.CancelAfter(TimeSpan.Zero);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1395 =
            """"
            using System;
            using System.Threading.Tasks;

            namespace CanonicalCase_1395
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static bool Name2(Task value1)
                    {
                        return value1.Wait(TimeSpan.Zero);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        private const string Source1396 =
            """"
            using System.Collections.Concurrent;

            namespace CanonicalCase_1396
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static bool Name2(BlockingCollection<int> value1, out int value2)
                    {
                        return value1.TryTake(out value2, 0);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        // Why (Overwatch ruling for 0.1.3): CC-1390 without the summary; a filter in an undocumented method keeps its Warning.
        private const string Source1578 =
            """"
            using System.Collections.Generic;

            namespace CanonicalCase_1578
            {
                internal static class Name1
                {
            // BEGIN_CITED
                    internal static List<int> Name2(IEnumerable<string> value1)
                    {
                        var value2 = new List<int>();
                        foreach (var value3 in value1)
                        {
                            if (!int.TryParse(value3, out var value4))   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            value2.Add(value4);
                        }

                        return value2;
                    }
            // END_CITED
                }
            }
            """";

        // Why (Overwatch ruling for 0.1.3): CC-1391 without the summary; a filter in an undocumented method keeps its Warning.
        private const string Source1579 =
            """"
            namespace CanonicalCase_1579
            {
                internal sealed class Name1
                {
                    internal bool Name2;
                    internal int Name3;
                }

                internal static class Name4
                {
            // BEGIN_CITED
                    internal static Name1[] Name5(Name1[] value1)
                    {
                        var value2 = new Name1[value1.Length * 2];
                        var value3 = 0;
                        foreach (var value4 in value1)
                        {
                            if (value4.Name2)   // <- MUST-FIRE here
                            {
                                continue;
                            }

                            value2[value3++] = value4;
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

        [Fact(DisplayName = "CC-1390")]
        public Task CC1390Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1390",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1390);

        [Fact(DisplayName = "CC-1391")]
        public Task CC1391Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1391",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1391);

        [Fact(DisplayName = "CC-1392")]
        public Task CC1392Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1392",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source1392);

        [Fact(DisplayName = "CC-1393")]
        public Task CC1393Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1393",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1393);

        [Fact(DisplayName = "CC-1394")]
        public Task CC1394Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1394",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1394);

        [Fact(DisplayName = "CC-1395")]
        public Task CC1395Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1395",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1395);

        [Fact(DisplayName = "CC-1396")]
        public Task CC1396Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1396",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightLimitError,
                Source1396);

        [Fact(DisplayName = "CC-1578")]
        public Task CC1578Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1578",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source1578);

        [Fact(DisplayName = "CC-1579")]
        public Task CC1579Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1579",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source1579);
    }
}
