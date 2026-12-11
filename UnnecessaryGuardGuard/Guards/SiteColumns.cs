namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The three measuring columns of a site in <c>ugg report --sites</c>: whether the failing side of its condition is known,
    /// what the diverting branch does about the failure, and what value it puts in place of the tested one.
    /// </summary>
    /// <param name="Failing">known, unknown or n/a.</param>
    /// <param name="Trace">throws, returns-failure, logs, counts, reason or none.</param>
    /// <param name="Value">constant, default, empty, computed or none.</param>
    internal sealed record SiteColumns(string Failing, string Trace, string Value)
    {
        /// <summary>The failing column of a site that has no condition to read (a clamp).</summary>
        public const string NotApplicable = "n/a";

        /// <summary>The failing column for a condition: known when its failing side is.</summary>
        public static string FailingName(FailSide side) => side == FailSide.Unknown ? "unknown" : "known";

        /// <summary>A site whose diverting branch throws and puts no value in place.</summary>
        public static SiteColumns Throwing(string failing) => new(failing, "throws", "none");
    }
}
