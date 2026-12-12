using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One run of a test project: its TRX rows (null when none was written), exit code and whether the time limit ended it.</summary>
    internal sealed record ProjectRun(ImmutableArray<TrxRow>? Rows, int ExitCode, bool TimedOut);
}
