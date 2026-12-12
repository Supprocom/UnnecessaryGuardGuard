using System;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The trace rule (spec 2.2, "Traces"): after a narrowing's diverting branch has run, can anyone tell that it did? A site
    /// whose trace column is throws, returns-failure, logs, counts or reason is traced and raises no diagnostic. One that is
    /// not is traceless only in the four shapes of the spec (a constant, default or empty value in place, or a computed value in
    /// a default or discard arm that does not read the switched value; a skip or drop of an input; a catch; a clamp of a value
    /// that is not a configuration limit). Anything else is traced by its own meaning: no diagnostic either.
    /// </summary>
    internal static class TraceRule
    {
        /// <summary>The rule prefix of a traced site.</summary>
        public const string TracedPrefix = "trace:";

        /// <summary>The rule prefix of a traceless site that is reported.</summary>
        public const string TracelessPrefix = "traceless:";

        /// <summary>The rule prefix of a site traced by its own meaning.</summary>
        public const string OwnMeaningPrefix = "own-meaning:";

        /// <summary>The rule of an assertion (spec 2.2): not a guard.</summary>
        public const string Assertion = "assertion";

        /// <summary>The rule of a default or discard arm that reads the switched value: dispatch, not a guard (spec 2.1).</summary>
        public const string DispatchReadsSwitched = "dispatch:reads-switched-value";

        /// <summary>The rule of a clamp of a configuration limit (spec 20).</summary>
        public const string ConfigurationLimit = OwnMeaningPrefix + "configuration-limit";

        /// <summary>The columns of a site with the rule that matched and whether it is reported.</summary>
        /// <param name="columns">The failing, trace and value columns.</param>
        /// <param name="kind">The guard's kind.</param>
        /// <param name="shape">The form of the site.</param>
        /// <param name="testsInput">True when the tested value is an input (a parameter, anything read from one, the loop's current element).</param>
        public static SiteColumns Apply(SiteColumns columns, GuardKind kind, SiteShape shape, bool testsInput)
        {
            var (rule, reported) = Decide(columns, kind, shape, testsInput);
            return columns with { Rule = rule, Reported = reported };
        }

        /// <summary>The columns of a drop (spec 2.3): a drop is traceless unless its branch leaves a trace.</summary>
        public static SiteColumns ApplyToDrop(SiteColumns columns) =>
            IsTrace(columns.Trace)
                ? columns with { Rule = TracedRule(columns.Trace, GuardKind.Skip), Reported = false }
                : columns with { Rule = TracelessPrefix + "drop", Reported = true };

        /// <summary>True for a trace column that is a trace (not none).</summary>
        public static bool IsTrace(string trace) => !string.Equals(trace, "none", StringComparison.Ordinal);

        private static string TracedRule(string trace, GuardKind kind) =>
            TracedPrefix + trace + (string.Equals(trace, "returns-failure", StringComparison.Ordinal) && kind != GuardKind.Reject ? ":failure-member" : string.Empty);

        private static (string Rule, bool Reported) Decide(SiteColumns columns, GuardKind kind, SiteShape shape, bool testsInput)
        {
            if (IsTrace(columns.Trace))
            {
                return (TracedRule(columns.Trace, kind), false);
            }

            if (shape == SiteShape.Catch)
            {
                return (TracelessPrefix + (kind == GuardKind.Swallow ? "swallow" : "catch-" + GuardKinds.Name(kind)), true);
            }

            switch (kind)
            {
                case GuardKind.Swallow:
                    return (TracelessPrefix + "swallow", true);
                case GuardKind.Clamp:
                    return (TracelessPrefix + "clamp", true);
                case GuardKind.Skip:
                    return testsInput ? (TracelessPrefix + "input-skip", true) : (OwnMeaningPrefix + "not-an-input", false);
                case GuardKind.Replace:
                    return ReplaceRule(columns.Value, shape);
                default:
                    // A refuse or reject always has its trace (throws, returns-failure); this is not a case the rule defines.
                    return (OwnMeaningPrefix + GuardKinds.Name(kind), false);
            }
        }

        private static (string Rule, bool Reported) ReplaceRule(string value, SiteShape shape)
        {
            if (value is "constant" or "default" or "empty")
            {
                return (TracelessPrefix + value, true);
            }

            return shape == SiteShape.Arm
                ? (TracelessPrefix + "computed-in-arm", true)
                : (OwnMeaningPrefix + "computed-in-if", false);
        }
    }
}
