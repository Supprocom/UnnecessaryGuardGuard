using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// What a paired check that never reached the reported guard is: the guard is unreachable (the full fact engine says so), the
    /// check passes with ten times the inputs, the check passes in the program without the earlier guards that always exit, the
    /// check fails (a soundness bug), or the inputs never reach the guard (an input gap).
    /// </summary>
    internal static class NotExercisedClassifier
    {
        public const string Dead = "DEAD";
        public const string ExercisedLate = "EXERCISED-LATE";
        public const string InContext = "IN-CONTEXT";
        public const string ContextOnly = "CONTEXT-ONLY";
        public const string StillUnreached = "STILL-UNREACHED";
        public const string Fail = "FAIL";

        /// <summary>The class of a pair that never reached its reported guard on the lane's own inputs, and the proof or reason for it; a failure is added to the tally.</summary>
        public static async Task<(string Class, string Detail)> ClassifyAsync(
            LoadedProgram original,
            ProgramSpec program,
            ProgramEdit edit,
            PartSpan span,
            string report,
            string reportId,
            SoundnessRandom inputRandom,
            HashSet<(int Guard, int Part)>? removed,
            FullFacts facts,
            LaneTally tally,
            Func<string, List<ProgramSpan>, Task<List<Diagnostic>>> analyze)
        {
            if (facts.IsDead(span.Start, span.Length) == true)
            {
                return (Dead, facts.DeadProof(span.Start, span.Length));
            }

            var inputs = ProgramInput.Make(inputRandom, 600, 3);
            tally.Executions += inputs.Count;
            PairResult result = PairedCheck.Compare(original, program, edit, inputs, report, removed);
            if (result.Failure is { } failure)
            {
                tally.Failures.Add("(found with ten times the inputs)\n" + failure);
                return (Fail, "found with ten times the inputs");
            }

            if (result.Outcome == PairOutcome.Pass)
            {
                return (ExercisedLate, "first reached at input " + result.FirstReached.ToString(CultureInfo.InvariantCulture));
            }

            ReachResult reach = await ReachabilityRound.RunAsync(program, removed, edit, reportId, analyze, inputRandom).ConfigureAwait(false);
            if (reach.Failure is { } reachFailure)
            {
                tally.Failures.Add("(found in the reachability round: " + reach.Detail + ")\n" + reachFailure);
            }

            string kind = reach.Class switch
            {
                ReachClass.PassInContext => InContext,
                ReachClass.ContextOnly => ContextOnly,
                ReachClass.StillUnreached => StillUnreached,
                _ => Fail,
            };
            return (kind, reach.Detail);
        }
    }
}
