using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// What the deletion test runs of one test project for one branch, from the tests that evaluated its switch in the project's
    /// traced baseline run. A test that never evaluated <c>UggSwitch.Off(N)</c> cannot be changed by switching N off.
    /// </summary>
    /// <param name="Run">False when no test of the project hit the branch: nothing runs.</param>
    /// <param name="Tests">The tests (<c>Ns.Class.Method</c>) that hit it; empty with <see cref="Run"/> set means the whole project.</param>
    /// <param name="Fallback">True when a hit with no known test sent the branch to the whole project.</param>
    internal sealed record ProjectPlan(bool Run, ImmutableArray<string> Tests, bool Fallback)
    {
        /// <summary>The marker the trace file holds for a hit no test is known for.</summary>
        public const string UnknownTest = "?";

        /// <summary>More hitting tests than this run as the whole project: a long filter saves nothing.</summary>
        public const int MaxSelectedTests = 100;

        /// <summary>
        /// The plan for branch <paramref name="number"/>. <paramref name="projectHits"/> is null when the project has no traced
        /// baseline (its run wrote no result, or delete mode): the whole project runs.
        /// </summary>
        public static ProjectPlan Choose(IReadOnlyDictionary<int, ISet<string>>? projectHits, int number)
        {
            if (projectHits is null)
            {
                return new ProjectPlan(true, ImmutableArray<string>.Empty, false);
            }

            if (!projectHits.TryGetValue(number, out var tests) || tests.Count == 0)
            {
                return new ProjectPlan(false, ImmutableArray<string>.Empty, false);
            }

            return tests.Contains(UnknownTest) || tests.Count > MaxSelectedTests
                ? new ProjectPlan(true, ImmutableArray<string>.Empty, tests.Contains(UnknownTest))
                : new ProjectPlan(true, tests.OrderBy(t => t, StringComparer.Ordinal).ToImmutableArray(), false);
        }

        /// <summary>Reads a trace file: one <c>N TAB test</c> line per hit.</summary>
        public static Dictionary<int, ISet<string>> ParseTrace(string text)
        {
            var hits = new Dictionary<int, ISet<string>>();
            foreach (var line in text.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0))
            {
                var fields = line.Split('\t');
                if (fields.Length != 2 || !int.TryParse(fields[0], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number))
                {
                    continue;
                }

                if (!hits.TryGetValue(number, out var tests))
                {
                    hits[number] = tests = new HashSet<string>(StringComparer.Ordinal);
                }

                tests.Add(fields[1]);
            }

            return hits;
        }
    }
}
