namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The three measuring columns of a site in <c>ugg report --sites</c>: whether the failing side of its condition is known,
    /// what the diverting branch does about the failure, and what value it puts in place of the tested one.
    /// </summary>
    /// <param name="Failing">known, unknown or n/a.</param>
    /// <param name="Trace">throws, logs, counts, reason, result-reason or none.</param>
    /// <param name="Value">constant, default, empty, computed or none.</param>
    /// <param name="Rule">The trace or traceless rule that matched (<see cref="TraceRule"/>), or empty before the rule has run.</param>
    /// <param name="Reported">True when the rule makes the site a traceless narrowing that is reported.</param>
    /// <param name="CapReached">True when the input test of a skip stopped at its depth cap and counted a local as an input.</param>
    /// <param name="UnprovenMaybe">True when reporting rests on an unchecked assumption (Owner's Bar: Info worded consider).</param>
    /// <param name="TraceUnproven">When the trace could not be proven: why, the callee and whether a count or a reason went there; null when the trace was proven or has none to prove.</param>
    /// <param name="Root">For a replace by <c>??</c>, the root of the left operand (kind:name@declaration); null for any other site.</param>
    /// <param name="TraceVia">For a replace by <c>??</c>: how its value was followed (traced to a sink, dropped, unfollowable, exposed) and where it ended; null for any other site.</param>
    /// <param name="OneSided">For a clamp with one bound (a Math.Min or Math.Max against a limit, a one-sided ternary): "above" or "below" and the limit as written, e.g. "above 6"; null otherwise.</param>
    /// <param name="Phrase">For a replace, the words naming what takes the tested value's place; for a clamp, the range as written; null when the site has none.</param>
    /// <param name="Chain">For a site traced by a call, the chain to the logging call: <c>callee path:line &gt; sink path:line</c>, one hop per callee, the callee first; null otherwise.</param>
    /// <param name="UndocumentedFilter">True for a skip that only picks the method's result, in a method without documentation.</param>
    internal sealed record SiteColumns(string Failing, string Trace, string Value, string Rule = "", bool Reported = false, bool CapReached = false, bool UnprovenMaybe = false, LoudSinkOutcome? TraceUnproven = null, string? Phrase = null, string? Root = null, string? TraceVia = null, ChainLink? Chain = null, string? OneSided = null, bool UndocumentedFilter = false)
    {
        /// <summary>The failing column of a site that has no condition to read (a clamp).</summary>
        public const string NotApplicable = "n/a";

        /// <summary>The failing column for a condition: known when its failing side is.</summary>
        public static string FailingName(FailSide side) => side == FailSide.Unknown ? "unknown" : "known";

        /// <summary>True for a catch some path of which leaves it with the exception neither handed on nor recorded.</summary>
        public bool LosesException { get; init; }

        /// <summary>A site whose diverting branch throws and puts no value in place.</summary>
        public static SiteColumns Throwing(string failing) => new(failing, "throws", "none");
    }
}
