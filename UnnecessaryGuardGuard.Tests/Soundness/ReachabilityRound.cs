using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// A pair whose guard no input reaches usually sits behind an earlier guard of the same body that exits on every input. The
    /// round removes those guards (the whole statement), analyses the program again, and checks the same report there.
    /// </summary>
    internal static class ReachabilityRound
    {
        private const int Inputs = 600;
        private const int SearchInputs = 20000;

        public static async Task<ReachResult> RunAsync(
            ProgramSpec program,
            HashSet<(int Guard, int Part)>? removed,
            ProgramEdit edit,
            string reportId,
            Func<string, List<ProgramSpan>, Task<List<Diagnostic>>> analyze,
            SoundnessRandom random)
        {
            GuardMap map = GuardMap.Of(program);
            int guard = edit.GuardIndex;
            var current = removed is null ? new HashSet<(int Guard, int Part)>() : new HashSet<(int Guard, int Part)>(removed);
            var taken = new List<int>();
            if (guard >= 0)
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    PairResult result = Pair(program, current, edit, reportId + " (reachability round)", Inputs, random);
                    if (result.Failure is not null)
                    {
                        return new ReachResult(ReachClass.Fail, Describe(map, taken), result.Failure);
                    }

                    if (result.Outcome == PairOutcome.Pass)
                    {
                        return new ReachResult(ReachClass.PassInContext, Describe(map, taken) + (pass == 0 ? "reached without removing anything" : string.Empty), null);
                    }

                    List<int> blockers = Blockers(map, guard, result, current);
                    if (blockers.Count == 0 || pass == 2)
                    {
                        break;
                    }

                    foreach (int blocker in blockers)
                    {
                        for (int index = 0; index < map.PartsOf(blocker); index++)
                        {
                            current.Add((blocker, index));
                        }

                        taken.Add(blocker);
                    }

                    ReachResult? settled = await SettleAsync(program, current, edit, reportId, analyze, random, map, taken).ConfigureAwait(false);
                    if (settled is not null)
                    {
                        return settled;
                    }
                }
            }

            return Search(program, removed, edit, reportId, random, map, guard);
        }

        // After the blockers are out, the report must be there. When it is not, another finding of the same body in front of the guard
        // may be hiding it (one finding per body): those are checked and taken out too, up to eight times. Null: the report is there.
        private static async Task<ReachResult?> SettleAsync(
            ProgramSpec program,
            HashSet<(int Guard, int Part)> current,
            ProgramEdit edit,
            string reportId,
            Func<string, List<ProgramSpan>, Task<List<Diagnostic>>> analyze,
            SoundnessRandom random,
            GuardMap map,
            List<int> taken)
        {
            int guard = edit.GuardIndex;
            int part = edit.RemovedParts.Count > 0 ? edit.RemovedParts.Min() : -1;
            HashSet<int> inFront = map.GuardsInFront(guard).ToHashSet();
            for (int attempt = 0; attempt < 8; attempt++)
            {
                var spans = new List<PartSpan>();
                var programSpans = new List<ProgramSpan>();
                string source = ProgramRenderer.RenderBatch(new[] { program }, spans, programSpans, new Dictionary<ProgramSpec, HashSet<(int Guard, int Part)>> { [program] = current });
                List<Diagnostic> diagnostics = await analyze(source, programSpans).ConfigureAwait(false);
                var reports = diagnostics
                    .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005")
                    .Select(d => (Report: d, Span: FullFacts.Find(spans, d)))
                    .Where(item => item.Span is { GuardIndex: >= 0 })
                    .ToList();
                if (reports.Any(item => string.Equals(item.Report.Id, reportId, StringComparison.Ordinal) && item.Span!.GuardIndex == guard && (part < 0 || (item.Span.PartIndex == part && item.Span.SubPartIndex == (edit.SubPartIndex ?? -1) && item.Span.ConditionalQuestionOffset == (edit.ConditionalQuestionOffset ?? -1)))))
                {
                    return null;
                }

                var hiders = reports
                    .Where(item => item.Span!.GuardIndex != guard && item.Span.SubPartIndex < 0 && item.Span.ConditionalQuestionOffset < 0 && (item.Report.Id is "UGG1001" or "UGG1002") && !current.Contains((item.Span.GuardIndex, item.Span.PartIndex))
                        && inFront.Contains(item.Span.GuardIndex))
                    .ToList();
                bool progressed = false;
                foreach (var hider in hiders)
                {
                    var hiderEdit = new ProgramEdit(hider.Span!.GuardIndex, new HashSet<int> { hider.Span.PartIndex }, onlyWhen: null);
                    PairResult pair = Pair(program, current, hiderEdit, hider.Report.Id + " (a finding in front of the guard)", Inputs, random);
                    if (pair.Failure is not null)
                    {
                        return new ReachResult(ReachClass.Fail, Describe(map, taken), pair.Failure);
                    }

                    if (pair.Outcome == PairOutcome.Pass)
                    {
                        current.Add((hider.Span.GuardIndex, hider.Span.PartIndex));
                        progressed = true;
                    }
                }

                if (!progressed)
                {
                    string hidden = hiders.Count == 0 ? string.Empty : "findings in front that cannot be removed: " + string.Join("; ", hiders.Select(h => "guard " + h.Span!.GuardIndex.ToString(CultureInfo.InvariantCulture) + " `" + map.TextOf(h.Span.GuardIndex) + "`"));
                    return new ReachResult(ReachClass.ContextOnly, Describe(map, taken) + hidden, null);
                }
            }

            return new ReachResult(ReachClass.ContextOnly, Describe(map, taken) + "(the findings in front kept changing)", null);
        }

        private static ReachResult Search(ProgramSpec program, HashSet<(int Guard, int Part)>? removed, ProgramEdit edit, string reportId, SoundnessRandom random, GuardMap map, int guard)
        {
            PairResult result = Pair(program, removed, edit, reportId + " (targeted search)", SearchInputs, random);
            string condition = guard < 0 ? "a clamp" : "guard " + guard.ToString(CultureInfo.InvariantCulture) + " `" + map.TextOf(guard) + "`; guards in front of it: "
                + string.Join("; ", map.GuardsInFront(guard).Select(g => g.ToString(CultureInfo.InvariantCulture) + " `" + map.TextOf(g) + "`"));
            if (result.Failure is not null)
            {
                return new ReachResult(ReachClass.Fail, condition, result.Failure);
            }

            return result.Outcome == PairOutcome.Pass
                ? new ReachResult(ReachClass.PassInContext, "found by a search of 20,000 inputs", null)
                : new ReachResult(ReachClass.StillUnreached, condition, null);
        }

        private static PairResult Pair(ProgramSpec program, HashSet<(int Guard, int Part)>? removed, ProgramEdit edit, string report, int inputCount, SoundnessRandom random)
        {
            var dictionary = new Dictionary<ProgramSpec, HashSet<(int Guard, int Part)>>();
            if (removed is not null)
            {
                dictionary[program] = removed;
            }

            using LoadedProgram original = LoadedProgram.Load(ProgramRenderer.RenderBatch(new[] { program }, new List<PartSpan>(), null, dictionary, instrument: true));
            return PairedCheck.Compare(original, program, edit, ProgramInput.Make(random, inputCount, 3), report, removed);
        }

        // The guards in front of the guard, in its body, that were reached and whose exit was taken every time, while the guard was never reached.
        private static List<int> Blockers(GuardMap map, int guard, PairResult result, HashSet<(int Guard, int Part)> current)
        {
            var blockers = new List<int>();
            if (result.HitTotals is null || result.FireTotals is null || result.HitTotals.GetValueOrDefault(guard) != 0)
            {
                return blockers;
            }

            foreach (int earlier in map.GuardsInFront(guard))
            {
                int hits = result.HitTotals.GetValueOrDefault(earlier);
                bool whole = Enumerable.Range(0, map.PartsOf(earlier)).All(index => current.Contains((earlier, index)));
                if (!whole && hits > 0 && result.FireTotals.GetValueOrDefault(earlier) == hits)
                {
                    blockers.Add(earlier);
                }
            }

            return blockers;
        }

        private static string Describe(GuardMap map, List<int> taken) =>
            taken.Count == 0 ? string.Empty : "removed " + string.Join("; ", taken.Select(g => "guard " + g.ToString(CultureInfo.InvariantCulture) + " `" + map.TextOf(g) + "`")) + ": ";
    }
}
