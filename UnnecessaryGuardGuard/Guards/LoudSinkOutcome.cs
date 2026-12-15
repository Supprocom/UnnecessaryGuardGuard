namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Whether a recorded count or stored reason reaches a loud sink (throw, console, logger &gt;= Information, or non-Hidden diagnostic).</summary>
    internal enum LoudSinkOutcome
    {
        /// <summary>Only stored, returned, written to a file, or never read: no trace.</summary>
        ProvenSilent = 0,

        /// <summary>Forwarded into an unresolvable call or past the hop cap: unproven (Owner's Bar: Info worded consider).</summary>
        Unproven = 1,

        /// <summary>Reaches a throw, console output, logger at Information or above, or non-Hidden ReportDiagnostic.</summary>
        ProvenLoud = 2,
    }
}
