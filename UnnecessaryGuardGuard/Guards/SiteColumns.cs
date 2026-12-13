namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The three measuring columns of a site in <c>ugg report --sites</c>: whether the failing side of its condition is known,
    /// what the diverting branch does about the failure, and what value it puts in place of the tested one.
    /// </summary>
    /// <param name="Failing">known, unknown or n/a.</param>
    /// <param name="Trace">throws, returns-failure, logs, counts, reason, result-reason or none.</param>
    /// <param name="Value">constant, default, empty, computed or none.</param>
    /// <param name="Rule">The trace or traceless rule that matched (<see cref="TraceRule"/>), or empty before the rule has run.</param>
    /// <param name="Reported">True when the rule makes the site a traceless narrowing that is reported.</param>
    /// <param name="CapReached">True when the input test of a skip stopped at its depth cap and counted a local as an input.</param>
    /// <param name="SourceUnknown">True when the input test could not find where a local's value comes from and counted it as an input.</param>
    internal sealed record SiteColumns(string Failing, string Trace, string Value, string Rule = "", bool Reported = false, bool CapReached = false, bool SourceUnknown = false)
    {
        /// <summary>The failing column of a site that has no condition to read (a clamp).</summary>
        public const string NotApplicable = "n/a";

        /// <summary>The failing column for a condition: known when its failing side is.</summary>
        public static string FailingName(FailSide side) => side == FailSide.Unknown ? "unknown" : "known";

        /// <summary>A site whose diverting branch throws and puts no value in place.</summary>
        public static SiteColumns Throwing(string failing) => new(failing, "throws", "none");
    }
}
