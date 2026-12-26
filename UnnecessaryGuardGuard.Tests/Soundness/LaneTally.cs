using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What the lane has checked so far.</summary>
    internal sealed class LaneTally
    {
        /// <summary>The classes a paired check ends in, in print order. EXERCISED is a pass: the original reached the reported guard on the first inputs.</summary>
        public static readonly string[] Classes = { "EXERCISED", "EXERCISED-LATE", "IN-CONTEXT", "DEAD", "CONTEXT-ONLY", "STILL-UNREACHED", "FAIL" };

        private readonly SortedDictionary<string, int[]> _pairsByRow = new(StringComparer.Ordinal);
        private readonly int[] _pairTotals = new int[Classes.Length];
        private readonly List<string> _gaps = new();

        public SortedDictionary<string, int> CheckedByCode { get; } = new(StringComparer.Ordinal);

        /// <summary>Class 1 reports checked in rounds after the first (reports the one-finding-per-body rule hid in round 0).</summary>
        public SortedDictionary<string, int> CheckedLaterRounds { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsByShape { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ProgramsBySource { get; } = new(StringComparer.Ordinal);

        public SortedDictionary<string, int> ReportsByShape { get; } = new(StringComparer.Ordinal);

        public List<string> Failures { get; } = new();

        public List<string> Reports { get; } = new();

        /// <summary>One line per paired check, for diffing two runs: program, report, guard, part, round, class.</summary>
        public List<string> Verdicts { get; } = new();

        /// <summary>The fact-source rows each generated program uses, as the fact-source tally found them.</summary>
        public Dictionary<ProgramSpec, List<string>> RowsByProgram { get; } = new();

        public int Programs { get; set; }

        public int Executions { get; set; }

        public TimeSpan Elapsed { get; set; }

        /// <summary>The pairs that ended in a class the lane does not accept: the reported guard was never reached with inputs around it.</summary>
        public int InputGaps => Count("CONTEXT-ONLY") + Count("STILL-UNREACHED");

        public int Count(string cls) => _pairTotals[Array.IndexOf(Classes, cls)];

        public void RecordPair(ProgramSpec program, string reportId, ProgramEdit edit, int round, string cls, string message, string detail)
        {
            int slot = Array.IndexOf(Classes, cls);
            _pairTotals[slot]++;
            foreach (string row in RowsByProgram.GetValueOrDefault(program) ?? new List<string>())
            {
                if (!_pairsByRow.TryGetValue(row, out int[]? counts))
                {
                    counts = new int[Classes.Length];
                    _pairsByRow[row] = counts;
                }

                counts[slot]++;
            }

            string guard = edit.RemovedClamp is { } clamp ? "clamp" + clamp.ToString(CultureInfo.InvariantCulture) : "g" + edit.GuardIndex.ToString(CultureInfo.InvariantCulture);
            string flat = message.Replace("\r", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
            Verdicts.Add(string.Join("\t", program.Name, reportId, guard, string.Join(",", edit.RemovedParts), round.ToString(CultureInfo.InvariantCulture), cls, flat));
            if (cls is "CONTEXT-ONLY" or "STILL-UNREACHED")
            {
                _gaps.Add(cls + " | " + program.Shape + " | " + program.Name + " | " + guard + " | " + reportId + " " + flat + " | " + detail);
            }
        }

        /// <summary>The line that says where every paired check ended. Never a pass for a pair whose guard was not reached with inputs around it.</summary>
        public string PairSummary() =>
            "Paired checks: " + _pairTotals.Sum().ToString(CultureInfo.InvariantCulture) + " checked; "
            + string.Join(", ", Classes.Select((name, index) => name + " " + _pairTotals[index].ToString(CultureInfo.InvariantCulture)))
            + "; INPUT-GAP " + InputGaps.ToString(CultureInfo.InvariantCulture) + ".";

        public string PairsPerRow()
        {
            var text = new StringBuilder("Paired checks per row (" + string.Join(" / ", Classes) + "):\n");
            foreach (var pair in _pairsByRow)
            {
                text.Append("  ").Append(pair.Key).Append(": ").Append(string.Join(" / ", pair.Value.Select(count => count.ToString(CultureInfo.InvariantCulture)))).Append('\n');
            }

            return text.ToString();
        }

        public string GapItems() => "Pairs that ended CONTEXT-ONLY or STILL-UNREACHED (INPUT-GAP):\n" + string.Join("\n", _gaps.Select(item => "  " + item)) + "\n";

        /// <summary>Adds every count, verdict, row mapping, and gap recorded in <paramref name="other"/> into this tally.</summary>
        public void MergeFrom(LaneTally other)
        {
            Programs += other.Programs;
            Executions += other.Executions;
            MergeCounts(CheckedByCode, other.CheckedByCode);
            MergeCounts(CheckedLaterRounds, other.CheckedLaterRounds);
            MergeCounts(ProgramsByShape, other.ProgramsByShape);
            MergeCounts(ProgramsBySource, other.ProgramsBySource);
            MergeCounts(ReportsByShape, other.ReportsByShape);
            Failures.AddRange(other.Failures);
            Reports.AddRange(other.Reports);
            Verdicts.AddRange(other.Verdicts);
            foreach (KeyValuePair<ProgramSpec, List<string>> pair in other.RowsByProgram)
            {
                RowsByProgram[pair.Key] = pair.Value;
            }

            for (int i = 0; i < _pairTotals.Length; i++)
            {
                _pairTotals[i] += other._pairTotals[i];
            }

            foreach (KeyValuePair<string, int[]> pair in other._pairsByRow)
            {
                if (!_pairsByRow.TryGetValue(pair.Key, out int[]? counts))
                {
                    counts = new int[Classes.Length];
                    _pairsByRow[pair.Key] = counts;
                }

                for (int i = 0; i < counts.Length; i++)
                {
                    counts[i] += pair.Value[i];
                }
            }

            _gaps.AddRange(other._gaps);
        }

        private static void MergeCounts(SortedDictionary<string, int> target, SortedDictionary<string, int> source)
        {
            foreach (KeyValuePair<string, int> pair in source)
            {
                target[pair.Key] = target.GetValueOrDefault(pair.Key) + pair.Value;
            }
        }

        /// <summary>The rows with fewer than <paramref name="minimum"/> programs in this run.</summary>
        public IReadOnlyList<string> RowsBelow(int minimum) =>
            FactSourceCatalog.Rows.Where(row => ProgramsBySource.GetValueOrDefault(row.Id) < minimum).Select(row => row.Id).ToList();
    }
}
