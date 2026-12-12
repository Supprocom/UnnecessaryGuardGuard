using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What a test project did with no switch off: its result count and the tests that already failed.</summary>
    /// <param name="RowCount">How many results the run wrote.</param>
    /// <param name="Failed">The (class, method) pairs that failed before any branch was switched off; they prove nothing.</param>
    /// <param name="Elapsed">How long the run took.</param>
    internal sealed record DeletionBaseline(int RowCount, ImmutableHashSet<(string ClassName, string MethodName)> Failed, TimeSpan Elapsed);
}
