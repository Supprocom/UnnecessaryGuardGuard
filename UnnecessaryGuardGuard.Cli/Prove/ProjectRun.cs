using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One run of a test project: its TRX rows (null when none was written), exit code and whether the time limit ended it.</summary>
    /// <param name="Rows">The TRX rows, or null when none was written.</param>
    /// <param name="ExitCode">The exit code of the run.</param>
    /// <param name="TimedOut">True when the time limit ended the run.</param>
    /// <param name="RecheckedAfterTimeout">True when the first run timed out and this, the second, finished: the first timeout is not otherwise recorded.</param>
    internal sealed record ProjectRun(ImmutableArray<TrxRow>? Rows, int ExitCode, bool TimedOut, bool RecheckedAfterTimeout = false);
}
