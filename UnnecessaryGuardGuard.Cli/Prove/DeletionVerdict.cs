using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// The deletion test's reading of one run (spec 10.3): red when a test failed or the host crashed, unknown when the run timed
    /// out (a run that did not finish proves nothing), green otherwise.
    /// </summary>
    /// <param name="Red">True when the run shows the branch was needed.</param>
    /// <param name="FailedTests">The (class, method) pairs that failed because of the switch.</param>
    /// <param name="Unknown">True when the run timed out: neither defended nor undefended, and never a basis for removal.</param>
    /// <param name="NoResult">True when the run wrote no test result: no verdict, the branch is not run.</param>
    internal sealed record DeletionVerdict(bool Red, ImmutableArray<(string ClassName, string MethodName)> FailedTests, bool Unknown = false, bool NoResult = false)
    {
        public static DeletionVerdict Green { get; } = new(false, ImmutableArray<(string, string)>.Empty);

        /// <summary>A run that timed out.</summary>
        public static DeletionVerdict TimedOut { get; } = new(false, ImmutableArray<(string, string)>.Empty, Unknown: true);

        /// <summary>A run that wrote no test result.</summary>
        public static DeletionVerdict NotRun { get; } = new(false, ImmutableArray<(string, string)>.Empty, NoResult: true);

        /// <summary>Reads a whole-project run against the same project's run with nothing switched off.</summary>
        public static DeletionVerdict Judge(ProjectRun run, DeletionBaseline? baseline)
        {
            if (run.TimedOut)
            {
                return TimedOut;
            }

            if (run.Rows is not { } rows)
            {
                return NotRun;
            }

            var failed = rows
                .Where(row => string.Equals(row.Outcome, "Failed", StringComparison.OrdinalIgnoreCase))
                .Select(row => (row.ClassName, row.MethodName))
                .Where(test => baseline is null || !baseline.Failed.Contains(test))
                .Distinct()
                .ToImmutableArray();
            if (failed.Length > 0)
            {
                return new DeletionVerdict(true, failed);
            }

            // A crashed host stops writing results: fewer than the baseline and a non-zero exit.
            return run.ExitCode != 0 && baseline is not null && rows.Length < baseline.RowCount
                ? new DeletionVerdict(true, ImmutableArray<(string, string)>.Empty)
                : Green;
        }

        /// <summary>The named tests that failed in a class run.</summary>
        public static ImmutableArray<RedTest> FailedAmong(IEnumerable<RedTest> tests, ImmutableArray<TrxRow> rows) =>
            tests.Where(test => TrxVerdict.Judge(rows, test.ClassName, test.MethodName) == TestVerdict.Fail).ToImmutableArray();
    }
}
