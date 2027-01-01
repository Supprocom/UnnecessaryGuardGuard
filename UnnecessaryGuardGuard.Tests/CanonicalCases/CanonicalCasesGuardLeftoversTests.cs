using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>What still counted as a record of something passed over or replaced, each case with its twin.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesGuardLeftoversTests
    {
        // CC-2735: the filter only asks which parameter was null. The answer is a yes or no, so nothing of the exception is kept, and the
        // handler puts -1 in place of the failure.
        private const string Source2735 =
            """"
            #nullable enable
            using System;
            using System.Globalization;

            namespace CanonicalCase_2735
            {
                // BEGIN_CITED
                internal static class Reader
                {
                    public static int Read(string text)
                    {
                        try
                        {
                            return int.Parse(text, CultureInfo.InvariantCulture);
                        }
                        catch (ArgumentNullException error) when (string.Equals(error.ParamName, "s", StringComparison.Ordinal))   // <- MUST-FIRE here
                        {
                            return -1;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2735")]
        public Task CC2735Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2735", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2735);

        // CC-2935: CC-2735 with one fact changed: the filter hands the name to a set that keeps it, so it is no mere question.
        private const string Source2935 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Globalization;

            namespace CanonicalCase_2935
            {
                // BEGIN_CITED
                internal static class Reader
                {
                    public static readonly HashSet<string?> Seen = new(StringComparer.Ordinal);

                    public static int Read(string text)
                    {
                        try
                        {
                            return int.Parse(text, CultureInfo.InvariantCulture);
                        }
                        catch (ArgumentNullException error) when (Seen.Add(error.ParamName))
                        {
                            return -1;   // <- MUST-NOT-FIRE here
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2935")]
        public Task CC2935Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2935", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoErrorOrWarning, Source2935);

        // CC-2736: the count is only returned. A count that nothing prints, logs or throws is no record of the items passed over; it may be the answer asked for, so this is an Information.
        private const string Source2736 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2736
            {
                // BEGIN_CITED
                public static class Loader
                {
                    public static int Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        return skipped;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2736")]
        public Task CC2736Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2736", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2736);

        // CC-2936: CC-2736 with one fact changed: the count is printed before it is returned.
        private const string Source2936 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2936
            {
                // BEGIN_CITED
                public static class Loader
                {
                    public static int Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        Console.WriteLine(skipped);
                        return skipped;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2936")]
        public Task CC2936Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2936", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2936);

        // CC-2738: the field put back to 0 is printed elsewhere, but a 0 there says nothing of a reading that was missing.
        private const string Source2738 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2738
            {
                // BEGIN_CITED
                internal sealed class Rates
                {
                    private int _streak;

                    public void Report() => Console.WriteLine(_streak);

                    public void Count() => _streak++;

                    public void First(IReadOnlyList<int> readings)
                    {
                        int first;
                        if (readings.Count == 0)
                        {
                            _streak = 0;
                            first = 0;   // <- MUST-FIRE here
                        }
                        else
                        {
                            first = readings[0];
                        }

                        Use(first);
                    }

                    private static void Use(int value) => GC.KeepAlive(value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2738")]
        public Task CC2738Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2738", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2738);

        // CC-2937: CC-2738 with one fact changed: the side that replaces the value counts it, and the count is printed.
        private const string Source2937 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2937
            {
                // BEGIN_CITED
                internal sealed class Rates
                {
                    private int _streak;

                    public void Report() => Console.WriteLine(_streak);

                    public void Count() => _streak++;

                    public void First(IReadOnlyList<int> readings)
                    {
                        int first;
                        if (readings.Count == 0)   // <- MUST-NOT-FIRE here
                        {
                            _streak++;
                            first = 0;
                        }
                        else
                        {
                            first = readings[0];
                        }

                        Use(first);
                    }

                    private static void Use(int value) => GC.KeepAlive(value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2937")]
        public Task CC2937Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2937", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2937);

        // CC-2740: the report is no part of the input, so the end of the walk also passes over a call that is not about the node: nothing shows a loss, and an Information says so.
        private const string Source2740 =
            """"
            #nullable enable

            namespace CanonicalCase_2740
            {
                // BEGIN_CITED
                internal sealed class Node
                {
                    public Node? Next { get; init; }
                }

                internal sealed class Report
                {
                    private int _published;

                    public void Publish() => _published++;

                    public int Published => _published;
                }

                internal static class Walker
                {
                    public static void Walk(Node? node, Report report)
                    {
                        if (node is null) { return; }   // <- MUST-FIRE here
                        report.Publish();
                        Walk(node.Next, report);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2740")]
        public Task CC2740Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2740", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2740);

        // CC-2938: CC-2740 with one fact changed: what is published is the node, so where there is no node nothing is passed over.
        private const string Source2938 =
            """"
            #nullable enable

            namespace CanonicalCase_2938
            {
                // BEGIN_CITED
                internal sealed class Node
                {
                    public Node? Next { get; init; }
                }

                internal sealed class Report
                {
                    private int _published;

                    public void Publish(Node item) => _published++;

                    public int Published => _published;
                }

                internal static class Walker
                {
                    public static void Walk(Node? node, Report report)
                    {
                        if (node is null) { return; }   // <- MUST-NOT-FIRE here
                        report.Publish(node);
                        Walk(node.Next, report);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2938")]
        public Task CC2938Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2938", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2938);

        // CC-2958: the field put back to 0 is printed, but a 0 there says nothing of the reading that was passed over.
        private const string Source2958 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2958
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int _streak;

                    private long _sum;

                    public void Report() => Console.WriteLine(_streak + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _streak = 0;
                                continue;
                            }

                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2958")]
        public Task CC2958Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2958", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2958);

        // CC-2959: CC-2958 with one fact changed: the field counts the readings passed over, and the count is printed.
        private const string Source2959 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2959
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int _streak;

                    private long _sum;

                    public void Report() => Console.WriteLine(_streak + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _streak++;
                                continue;
                            }

                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2959")]
        public Task CC2959Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2959", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2959);
    }
}
