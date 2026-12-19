using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What the lane has checked so far.</summary>
    internal sealed class LaneTally
    {
        public SortedDictionary<string, int> CheckedByCode { get; } = new(StringComparer.Ordinal);

        /// <summary>Class 1 reports checked in rounds after the first (reports the one-finding-per-body rule hid in round 0).</summary>
        public SortedDictionary<string, int> CheckedLaterRounds { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsByShape { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsBySource { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ReportsByShape { get; } = new(StringComparer.Ordinal);

        public List<string> Failures { get; } = new();

        public List<string> Reports { get; } = new();

        public int Programs { get; set; }

        public int Executions { get; set; }

        public System.TimeSpan Elapsed { get; set; }
    }
}
