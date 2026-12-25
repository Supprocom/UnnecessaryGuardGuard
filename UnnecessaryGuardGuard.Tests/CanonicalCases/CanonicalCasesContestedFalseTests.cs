using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>The forms of contested findings that had no case: ruled false, and three ruled real.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesContestedFalseTests
    {
        private const string Source2090 =
            """"
            using System;
            namespace CanonicalCase_2090
            {
                // Contested entry PR-1: TimeSpan.Zero as the offset of a DateTimeOffset is UTC, a value .NET gives its meaning.
                internal static class Clocks
                {
                    // BEGIN_CITED
                    public static DateTimeOffset AtUtc(DateTime now) => new DateTimeOffset(now, TimeSpan.Zero);   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2090")]
        public Task CC2090Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2090",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2090);

        private const string Source2091 =
            """"
            using System;
            namespace CanonicalCase_2091
            {
                // Contested entry PR-2: Clone of a rank-2 array, cast back to its own type.
                internal static class Copies
                {
                    // BEGIN_CITED
                    public static double[,] Matrix(double[,] matrix) => (double[,])matrix.Clone();   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2091")]
        public Task CC2091Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2091",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source2091);

        private const string Source2092 =
            """"
            using System;
            namespace CanonicalCase_2092
            {
                // Contested entry PR-2: Clone cast to a wider array type.
                internal static class Copies
                {
                    // BEGIN_CITED
                    public static object[] Wider(string[] names) => (object[])names.Clone();   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2092")]
        public Task CC2092Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2092",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source2092);

        private const string Source2093 =
            """"
            using System;
            namespace CanonicalCase_2093
            {
                // Contested entry PR-2, the twin: a cast to a narrower array type can fail.
                internal static class Copies
                {
                    // BEGIN_CITED
                    public static string[] Narrower(object[] values) => (string[])values.Clone();   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2093")]
        public Task CC2093Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2093",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightUntypedReadError,
                Source2093);

        private const string Source2094 =
            """"
            using System;
            namespace CanonicalCase_2094
            {
                // Contested entry PR-2, the twin: Clone of an ICloneable says nothing about its type.
                internal static class Copies
                {
                    // BEGIN_CITED
                    public static int[] Unknown(ICloneable source) => (int[])source.Clone();   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2094")]
        public Task CC2094Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2094",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.RightUntypedReadError,
                Source2094);

        private const string Source2095 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2095
            {
                // Contested entry SEC-1: a local that a local function writes with ??=.
                internal static class Writer
                {
                    // BEGIN_CITED
                    public static void Write(string path, IReadOnlyList<string> links)
                    {
                        string? refused = null;
                        foreach (var link in links)
                            Note(link);
                        if (refused is not null)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException(refused);
                        Console.WriteLine(path);

                        void Note(string link) => refused ??= link;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2095")]
        public Task CC2095Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2095",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2095);

        private const string Source2096 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2096
            {
                // Contested entry SEC-1: a local written with ??= in a foreach body.
                internal static class Writer
                {
                    // BEGIN_CITED
                    public static void Write(string path, IReadOnlyList<string> links)
                    {
                        string? refused = null;
                        foreach (var link in links)
                            refused ??= link;
                        if (refused is not null)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException(refused);
                        Console.WriteLine(path);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2096")]
        public Task CC2096Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2096",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2096);

        private const string Source2097 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2097
            {
                // Contested entry SEC-1, the twin: the same check with no write anywhere.
                internal static class Writer
                {
                    // BEGIN_CITED
                    public static void Write(string path)
                    {
                        string? refused = null;
                        if (refused is not null)   // <- MUST-FIRE here
                            throw new InvalidOperationException(refused);
                        Console.WriteLine(path);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2097")]
        public Task CC2097Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2097",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2097);

        private const string Source2098 =
            """"
            using System;
            namespace CanonicalCase_2098
            {
                // Contested entry PR-3: one added to a lag or to an index to make a count.
                internal static class Lags
                {
                    // BEGIN_CITED
                    public static double[] ThroughLag(int lag) => new double[lag + 1];   // <- MUST-FIRE here
                    public static ReadOnlySpan<byte> CompleteLines(ReadOnlySpan<byte> utf8) => utf8[..(utf8.LastIndexOf((byte)'\n') + 1)];   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2098")]
        public Task CC2098Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2098",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2098);

        private const string Source2099 =
            """"
            using System;
            namespace CanonicalCase_2099
            {
                // Contested entry MB-6: the warm-up rows of a trailing window, ruled an Information.
                internal static class Windows
                {
                    // BEGIN_CITED
                    public static void TrailingSum(float[] x, int width, float fill, float[] result)
                    {
                        for (var row = 0; row < width - 1 && row < x.Length; row++) result[row] = fill;   // <- MUST-FIRE here
                        var sum = 0f;
                        for (var row = 0; row < x.Length; row++)
                        {
                            sum += x[row];
                            if (row >= width) sum -= x[row - width];
                            if (row >= width - 1) result[row] = sum;
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2099")]
        public Task CC2099Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2099",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source2099);

        private const string Source2110 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_2110
            {
                // Contested entry MB-5: a format's child count whose check throws (owner, 23 December: no finding).
                internal static class Edges
                {
                    // BEGIN_CITED
                    public static void RequireEdge(IEnumerable<string> children)
                    {
                        if (children.Count() != 4)   // <- MUST-NOT-FIRE here
                            throw new FormatException("An edge is a symbol, a source, a target and a weight.");
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2110")]
        public Task CC2110Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2110",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source2110);

        private const string Source2111 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_2111
            {
                // Contested entry MB-5, the twin: the same count, and a wrong one returns without a word.
                internal static class Edges
                {
                    // BEGIN_CITED
                    public static void AddEdge(IReadOnlyList<string> children, List<string> edges)
                    {
                        if (children.Count() != 4)   // <- MUST-FIRE here
                            return;
                        edges.Add(string.Join(' ', children));
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2111")]
        public Task CC2111Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2111",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2111);
    }
}
