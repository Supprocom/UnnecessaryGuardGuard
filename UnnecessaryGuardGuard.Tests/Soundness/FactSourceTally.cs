using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Counts, per fact source, the generated programs that use it, and prints the count.</summary>
    internal static class FactSourceTally
    {
        /// <summary>Adds the programs of one batch to the tally.</summary>
        public static void Record(string source, IReadOnlyList<ProgramSpan> programSpans, LaneTally tally)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            foreach (FactSourceProbe probe in FactSourceProbe.Read(source, programSpans, compilation))
            {
                var rows = new List<string>();
                foreach (FactSourceRow row in FactSourceCatalog.Rows)
                {
                    if (row.Uses(probe))
                    {
                        tally.ProgramsBySource[row.Id] = tally.ProgramsBySource.GetValueOrDefault(row.Id) + 1;
                        rows.Add(row.Id);
                    }
                }

                tally.RowsByProgram[probe.Program] = rows;
            }
        }

        /// <summary>One line per fact source: the number of programs, and MISSING when it is none.</summary>
        public static string Format(LaneTally tally)
        {
            var text = new StringBuilder("Fact sources used, programs per source:\n");
            foreach (FactSourceRow row in FactSourceCatalog.Rows)
            {
                int count = tally.ProgramsBySource.GetValueOrDefault(row.Id);
                text.Append("  ").Append(row.Id).Append(" = ").Append(count.ToString(CultureInfo.InvariantCulture)).Append(count == 0 ? " MISSING" : string.Empty).Append('\n');
            }

            return text.ToString();
        }
    }
}
