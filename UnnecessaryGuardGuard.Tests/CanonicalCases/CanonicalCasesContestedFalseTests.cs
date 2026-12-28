using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>The forms of contested findings that had no case: ruled false, the ones ruled real that had none, and the pairs of the correction of 25 December.</summary>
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
                // Contested entry MB-6 superseded by PR-3: a literal combined with a runtime-varying term (width - 1) keeps its Warning.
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
                CanonicalCaseHarness.Expectation.LimitOrChoice,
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
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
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

        private const string Source2190 =
            """"
            using System;
            namespace CanonicalCase_2190
            {
                // Contested entry MB-2, the silent twin: too few values for the formula throw.
                internal static class Samples
                {
                    // BEGIN_CITED
                    public static double SampleVariance(double[] values)
                    {
                        if (values.Length < 2)   // <- MUST-NOT-FIRE here
                            throw new ArgumentException("A sample variance needs two values.", nameof(values));
                        var sum = 0d;
                        foreach (var value in values)
                            sum += value;
                        var mean = sum / values.Length;
                        var squares = 0d;
                        foreach (var value in values)
                            squares += (value - mean) * (value - mean);
                        return squares / (values.Length - 1);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2190")]
        public Task CC2190Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2190",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source2190);

        private const string Source2191 =
            """"
            using System;
            namespace CanonicalCase_2191
            {
                // Contested entry MB-2: too few values give back a failure value, which is no trace.
                internal sealed record Answer(double Value, string? Reason)
                {
                    public static Answer Invalid(string reason) => new(0d, reason);
                }

                internal static class Samples
                {
                    // BEGIN_CITED
                    public static Answer Spread(double[] values)
                    {
                        if (values.Length < 2)   // <- MUST-FIRE here
                            return Answer.Invalid("a spread needs two values");
                        return new Answer(values[values.Length - 1] - values[0], null);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2191")]
        public Task CC2191Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2191",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2191);

        private const string Source2192 =
            """"
            using System;
            namespace CanonicalCase_2192
            {
                // Contested entry MB-3, the silent twin: a status of zero throws.
                internal static class Statuses
                {
                    // BEGIN_CITED
                    public static int Require(int status)
                    {
                        if (status == 0)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException("The call failed.");
                        return status;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2192")]
        public Task CC2192Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2192",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source2192);

        private const string Source2193 =
            """"
            using System;
            namespace CanonicalCase_2193
            {
                // Contested entry MB-4, the silent twin: a source from the first masked one on throws.
                internal static class Sources
                {
                    // BEGIN_CITED
                    private const int FirstMaskedSource = 59;   // <- MUST-NOT-FIRE here

                    public static int Unmasked(int source)
                    {
                        if (source >= FirstMaskedSource)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(source), "The source is masked.");
                        return source;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2193")]
        public Task CC2193Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2193",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source2193);

        private const string Source2194 =
            """"
            using System;
            namespace CanonicalCase_2194
            {
                // Contested entry MB-6, the silent twin: a row before the first full window throws.
                internal static class Windows
                {
                    // BEGIN_CITED
                    public static float At(float[] sums, int row, int width)
                    {
                        if (row < width - 1)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(row), "The window is not full at this row.");
                        return sums[row];
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2194")]
        public Task CC2194Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2194",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source2194);
    }
}
