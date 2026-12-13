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

        /// <summary>
        /// The plan for branch <paramref name="number"/>. <paramref name="projectHits"/> is null when the project has no traced
        /// baseline (its run wrote no result, or delete mode): the whole project runs.
        /// </summary>
        public static ProjectPlan Choose(IReadOnlyDictionary<int, ISet<string>>? projectHits, int number) =>
            Choose(projectHits, number, ProveLimits.Defaults.MaxSelectedTests);

        /// <summary>As the plan with the shipped limit, with <paramref name="maxSelectedTests"/> as the most tests a filter may name.</summary>
        public static ProjectPlan Choose(IReadOnlyDictionary<int, ISet<string>>? projectHits, int number, int maxSelectedTests)
        {
            if (projectHits is null)
            {
                return new ProjectPlan(true, ImmutableArray<string>.Empty, false);
            }

            if (!projectHits.TryGetValue(number, out var tests) || tests.Count == 0)
            {
                return new ProjectPlan(false, ImmutableArray<string>.Empty, false);
            }

            return tests.Contains(UnknownTest) || tests.Count > maxSelectedTests
                ? new ProjectPlan(true, ImmutableArray<string>.Empty, tests.Contains(UnknownTest))
                : new ProjectPlan(true, tests.OrderBy(t => t, StringComparer.Ordinal).ToImmutableArray(), false);
        }

        // The number of a trace line, or null when the text is no switch number.
        private static int? Number(string text) =>
            int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number) ? number : null;

        /// <summary>Reads a trace file: one <c>N TAB test</c> line per hit.</summary>
        public static Dictionary<int, ISet<string>> ParseTrace(string text)
        {
            var hits = new Dictionary<int, ISet<string>>();
            foreach (var (number, test) in text.Split('\n').Select(l => l.TrimEnd('\r').Split('\t')).Where(fields => fields is [_, _]).Select(fields => (Number: Number(fields[0]), Test: fields[1])).Where(hit => hit.Number is not null).Select(hit => (hit.Number.GetValueOrDefault(), hit.Test)))
            {
                if (!hits.TryGetValue(number, out var tests))
                {
                    hits[number] = tests = new HashSet<string>(StringComparer.Ordinal);
                }

                tests.Add(test);
            }

            return hits;
        }
    }
}
