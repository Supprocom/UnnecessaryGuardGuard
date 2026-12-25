using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Overrides that cover nothing and were reported by nothing (PatternResearcher, 25 Dec).
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCoverNothingTests
    {
        // CC-1971: Two overrides of one ID stacked on a try; the statement has one finding, so the upper one covers nothing.
        private const string Source1971 =
            """"
            #nullable enable
            using System;
            using System.Runtime.ExceptionServices;
            using System.Threading.Tasks;
            namespace CanonicalCase_1971
            {
                // BEGIN_CITED
                internal static class Rows
                {
                    public static void Run(int count, Action<int> execute)
                    {
                        // UGG override: UGG7001
                        // Why: the rows are not empty.
                        // UGG override: UGG7001
                        // Why: one wrapped exception is handed to the caller as itself.
                        try
                        {
                            Parallel.For(0, count, execute);
                        }
                        catch (AggregateException error) when (error.InnerExceptions.Count == 1)
                        {
                            ExceptionDispatchInfo.Capture(error.InnerExceptions[0]).Throw();
                        }
                    }
                }
                // END_CITED
            }
            """";

        // CC-1972: The same two overrides, each naming the ID of a finding of the statement: both cover something.
        private const string Source1972 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1972
            {
                // BEGIN_CITED
                internal static class Rows
                {
                    public static int Read(int[] values)
                    {
                        // UGG override: UGG7001
                        // Why: more than sixteen rows are folded.
                        // UGG override: UGG3104
                        // Why: the fold is the intended result.
                        var count = Math.Min(values.Length, 16);
                        return count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact]
        public Task CC1971Async() => CanonicalCaseHarness.VerifyAsync("CC-1971", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source1971);

        [Fact]
        public Task CC1972Async() => CanonicalCaseHarness.VerifyAsync("CC-1972", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoStaleOverride, Source1972);
    }
}
