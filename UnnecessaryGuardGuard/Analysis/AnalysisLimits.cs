using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// The work limits of the analyzer (spec 14): one property per setting, each with its shipped default as the property's default
    /// initializer. A project may raise a limit with an <c>ugg_limit_*</c> key in an .editorconfig or .globalconfig; a value below the
    /// default is a load-time error (UGG9007), except for <c>ugg_limit_input_depth</c>, whose lower value reports more. A limit that
    /// is reached never makes an error of its own and is never silent: the guard is then unproven (or the value counts as an input,
    /// or as unknown), and the hit is counted (<see cref="DialHits"/>) and printed in the UGG0001 summary and in <c>ugg report</c>.
    /// </summary>
    [UnnecessaryGuardGuard.Configuration]
    internal sealed record AnalysisLimits
    {
        /// <summary>Steps one guard may spend on its Class 1 proof (spec section 3).</summary>
        public int ClassOneSteps { get; init; } = 5000;

        /// <summary>Most arms of one discriminator (a switch or a chain of tests) the arm analysis follows.</summary>
        public int PathCap { get; init; } = 64;

        /// <summary>Steps one question to the cross-method facts may use.</summary>
        public int CrossMethodSteps { get; init; } = 20000;

        /// <summary>How many calls deep the cross-method facts and the limits resolver follow a chain.</summary>
        public int CrossMethodDepth { get; init; } = 8;

        /// <summary>The steps the solver of one method may take for each basic block of it.</summary>
        public int StepsPerBlock { get; init; } = 64;

        /// <summary>The fewest steps the solver of one method may take, however small the method.</summary>
        public int MinimumSteps { get; init; } = 1000;

        /// <summary>How deep conditions may be assumed inside one another in one engine before the innermost one narrows nothing.</summary>
        public int RefinementDepth { get; init; } = 64;

        /// <summary>Rounds of the definition refinement of one assumption.</summary>
        public int RefineSteps { get; init; } = 32;

        /// <summary>Variables one set of difference constraints keeps; a constraint that needs more is dropped.</summary>
        public int DifferenceVariables { get; init; } = 32;

        /// <summary>Values one small set keeps before it is Top.</summary>
        public int SmallSetSize { get; init; } = 64;

        /// <summary>Changes along its back edges after which a loop head is widened.</summary>
        public int WidenAfterVisits { get; init; } = 3;

        /// <summary>Changes after which any block is widened.</summary>
        public int WidenEverywhereAfterVisits { get; init; } = 40;

        /// <summary>How many locals deep a tested value is followed back to a parameter; further than that it counts as an input.</summary>
        public int InputDepth { get; init; } = 4;

        /// <summary>How many values the proof text of a guard shows.</summary>
        public int ValuesShown { get; init; } = 3;

        /// <summary>How many characters of source a message shows.</summary>
        public int SnippetLength { get; init; } = 60;

        /// <summary>A setting a project may already have. The search for a hardcoded value reads the whole expression, so it cuts nothing.</summary>
        public int HardcodedValueDepth { get; init; } = 8;

        /// <summary>A setting a project may already have. Throw helpers are followed once each, however deep, so it cuts nothing.</summary>
        public int ThrowHelperDepth { get; init; } = 3;

        /// <summary>Solved results kept for one body and one way of solving it; a further one is solved again each time it is asked for.</summary>
        public int SolveEntriesPerBody { get; init; } = 16;

        /// <summary>The shipped defaults.</summary>
        public static AnalysisLimits Defaults { get; } = new();

        [ThreadStatic]
        private static AnalysisLimits? _current;

        /// <summary>The limits of the tree (or the compilation) this thread is analyzing; the defaults outside an analysis.</summary>
        public static AnalysisLimits Current => _current ?? Defaults;

        /// <summary>Makes <paramref name="limits"/> the current ones on this thread until the returned scope is disposed.</summary>
        public static Scope Enter(AnalysisLimits limits)
        {
            var previous = _current;
            _current = limits;
            return new Scope(previous);
        }

        /// <summary>Every setting, in the order the summary prints them.</summary>
        public static ImmutableArray<LimitKey> Keys { get; } = ImmutableArray.Create(
            new LimitKey("ugg_limit_class_one_steps", "class-one-steps", limits => limits.ClassOneSteps, (limits, value) => limits with { ClassOneSteps = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_path_cap", "path-cap", limits => limits.PathCap, (limits, value) => limits with { PathCap = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_cross_method_steps", "cross-method-steps", limits => limits.CrossMethodSteps, (limits, value) => limits with { CrossMethodSteps = value }, PerCompilation: true, MayGoLower: false),
            new LimitKey("ugg_limit_cross_method_depth", "cross-method-depth", limits => limits.CrossMethodDepth, (limits, value) => limits with { CrossMethodDepth = value }, PerCompilation: true, MayGoLower: false),
            new LimitKey("ugg_limit_steps_per_block", "steps-per-block", limits => limits.StepsPerBlock, (limits, value) => limits with { StepsPerBlock = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_minimum_steps", "minimum-steps", limits => limits.MinimumSteps, (limits, value) => limits with { MinimumSteps = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_refinement_depth", "refinement-depth", limits => limits.RefinementDepth, (limits, value) => limits with { RefinementDepth = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_refine_steps", "refine-steps", limits => limits.RefineSteps, (limits, value) => limits with { RefineSteps = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_difference_variables", "difference-variables", limits => limits.DifferenceVariables, (limits, value) => limits with { DifferenceVariables = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_small_set_size", "small-set-size", limits => limits.SmallSetSize, (limits, value) => limits with { SmallSetSize = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_widen_after_visits", "widen-after-visits", limits => limits.WidenAfterVisits, (limits, value) => limits with { WidenAfterVisits = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_widen_everywhere_after_visits", "widen-everywhere-after-visits", limits => limits.WidenEverywhereAfterVisits, (limits, value) => limits with { WidenEverywhereAfterVisits = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_input_depth", "input-depth", limits => limits.InputDepth, (limits, value) => limits with { InputDepth = value }, PerCompilation: false, MayGoLower: true),
            new LimitKey("ugg_limit_values_shown", "values-shown", limits => limits.ValuesShown, (limits, value) => limits with { ValuesShown = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_snippet_length", "snippet-length", limits => limits.SnippetLength, (limits, value) => limits with { SnippetLength = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_hardcoded_value_depth", "hardcoded-value-depth", limits => limits.HardcodedValueDepth, (limits, value) => limits with { HardcodedValueDepth = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_throw_helper_depth", "throw-helper-depth", limits => limits.ThrowHelperDepth, (limits, value) => limits with { ThrowHelperDepth = value }, PerCompilation: false, MayGoLower: false),
            new LimitKey("ugg_limit_solve_entries_per_body", "solve-entries-per-body", limits => limits.SolveEntriesPerBody, (limits, value) => limits with { SolveEntriesPerBody = value }, PerCompilation: false, MayGoLower: false));

        /// <summary>
        /// Reads the settings found in <paramref name="options"/> over <paramref name="fallback"/>. A value that is not a non-negative
        /// integer, or is below the shipped default (unless the key may go lower), is reported to <paramref name="problems"/> and the
        /// fallback value is kept: never a clamp. With <paramref name="globalOptions"/> every key is read; per-tree options leave out
        /// the keys of the compilation, which only the global options set.
        /// </summary>
        public static AnalysisLimits Read(AnalyzerConfigOptions options, AnalysisLimits fallback, bool globalOptions, ICollection<LimitProblem> problems, List<LimitSetting> found)
        {
            var result = fallback;
            foreach (var key in Keys.Where(key => globalOptions || !key.PerCompilation))
            {
                if (options.TryGetValue(key.Key, out var text))
                {
                    var shipped = key.Get(Defaults);

                    if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
                    {
                        problems.Add(new LimitProblem(key.Key, string.Format(CultureInfo.InvariantCulture, "'{0}' = '{1}' is not a non-negative integer; the default {2} is used.", key.Key, text, shipped)));
                    }
                    else if (value < shipped && !key.MayGoLower)
                    {
                        problems.Add(new LimitProblem(key.Key, string.Format(CultureInfo.InvariantCulture, "'{0}' = {1} is below UnnecessaryGuardGuard's default {2}; a lower value would hide findings. Remove the setting or raise it.", key.Key, value, shipped)));
                    }
                    else
                    {
                        var changes = globalOptions || value != key.Get(fallback);
                        result = key.With(result, value);
                        if (changes)
                        {
                            found.Add(new LimitSetting(key.Key, value, globalOptions ? "global options" : "tree options"));
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>Makes an instance current on this thread until disposed.</summary>
        public readonly struct Scope : IDisposable
        {
            private readonly AnalysisLimits? _previous;

            public Scope(AnalysisLimits? previous) => _previous = previous;

            public void Dispose() => _current = _previous;
        }
    }
}
