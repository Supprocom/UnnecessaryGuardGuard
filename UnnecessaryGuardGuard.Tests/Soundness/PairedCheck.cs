using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The paired execution of a program as written and with the reported part removed.</summary>
    internal static class PairedCheck
    {
        /// <summary>
        /// Runs <paramref name="original"/> and the variant on every input. Fails on the first difference; otherwise passes only when
        /// the original reached the guard the edit changes on some input (a guard that never runs shows nothing by being removed).
        /// </summary>
        public static PairResult Compare(LoadedProgram original, ProgramSpec program, ProgramEdit edit, IReadOnlyList<ProgramInput> inputs, string report, HashSet<(int Guard, int Part)>? removed = null)
        {
            string variantSource = ProgramRenderer.RenderSingle(program, edit, removed, instrument: true);
            using LoadedProgram variant = LoadedProgram.Load(variantSource);
            int guard = edit.RemovedClamp is { } clamp ? 1000 + clamp : edit.GuardIndex;
            int firstReached = 0;
            var hitTotals = new Dictionary<int, int>();
            var fireTotals = new Dictionary<int, int>();
            int index = 0;
            foreach (ProgramInput input in inputs)
            {
                index++;
                RunOutcome expected = original.RunDetailed(program, input);
                RunOutcome actual = variant.RunDetailed(program, input);
                if (!string.Equals(expected.Visible, actual.Visible, StringComparison.Ordinal))
                {
                    return new PairResult(
                        PairOutcome.Fail,
                        "PROOF DEFECT: " + report
                        + "\nProgram " + program.Name + ", guard " + edit.GuardIndex + ", parts removed " + string.Join(",", edit.RemovedParts)
                        + (edit.OnlyWhen is null ? string.Empty : " only when " + edit.OnlyWhen)
                        + (edit.Unconditional ? ", made unconditional with the code after it in its block deleted" : string.Empty)
                        + "\nInput: " + input + "\nAs written: " + expected.Visible + "\nWith the part removed: " + actual.Visible
                        + "\nVariant source:\n" + variantSource);
                }

                Add(hitTotals, expected.HitCounts);
                Add(fireTotals, expected.FireCounts);
                if (firstReached == 0 && expected.Hits.Contains(guard))
                {
                    firstReached = index;
                }
            }

            return new PairResult(firstReached > 0 ? PairOutcome.Pass : PairOutcome.NotExercised, null, firstReached, hitTotals, fireTotals);
        }

        private static void Add(Dictionary<int, int> totals, IReadOnlyDictionary<int, int> counts)
        {
            foreach (var pair in counts)
            {
                totals[pair.Key] = totals.GetValueOrDefault(pair.Key) + pair.Value;
            }
        }
    }
}
