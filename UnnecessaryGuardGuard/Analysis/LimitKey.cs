using System;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>One setting: its key, its short name in the summary, how it reads and sets the property, and whether it may go below its default.</summary>
    internal sealed record LimitKey(string Key, string Name, Func<AnalysisLimits, int> Get, Func<AnalysisLimits, int, AnalysisLimits> With, bool PerCompilation, bool MayGoLower);
}
