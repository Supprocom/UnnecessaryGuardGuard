using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What the lane has checked so far.</summary>
    internal sealed class LaneTally
    {
        public SortedDictionary<string, int> CheckedByCode { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsByShape { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsBySource { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ReportsByShape { get; } = new(StringComparer.Ordinal);

        public List<string> Failures { get; } = new();

        public int Programs { get; set; }

        public int Executions { get; set; }
    }
}
