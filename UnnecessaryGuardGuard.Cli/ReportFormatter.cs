using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Turns the numbers of a report run into the lines <c>ugg report</c> prints (spec 10.1 and 14).</summary>
    internal static class ReportFormatter
    {
        /// <summary>The share of compile time the analyzer may take (spec 14).</summary>
        public const double TargetPercent = 100;

        /// <summary>The report lines.</summary>
        /// <param name="findingsByProject">UGG results per project: project name, then rule ID, then count.</param>
        /// <param name="analyzerTimes">The compiler's reported time of the UGG assembly, one entry per compilation.</param>
        /// <param name="coreCompileMilliseconds">The summed CoreCompile target time, or null when the log had none.</param>
        public static IReadOnlyList<string> Format(
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> findingsByProject,
            IReadOnlyList<AnalyzerTime> analyzerTimes,
            long? coreCompileMilliseconds)
        {
            var lines = new List<string> { "UnnecessaryGuardGuard report" };
            AddFindings(lines, findingsByProject);
            AddTiming(lines, analyzerTimes, coreCompileMilliseconds);
            return lines;
        }

        private static void AddFindings(List<string> lines, IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> findingsByProject)
        {
            var byId = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (var project in findingsByProject.Values)
            {
                foreach (var pair in project)
                {
                    byId[pair.Key] = byId.TryGetValue(pair.Key, out var count) ? count + pair.Value : pair.Value;
                }
            }

            lines.Add("Findings by ID:");
            if (byId.Count == 0)
            {
                lines.Add("  none");
            }

            foreach (var pair in byId)
            {
                lines.Add(string.Format(CultureInfo.InvariantCulture, "  {0}: {1}", pair.Key, pair.Value));
            }

            lines.Add("Findings by project:");
            var projects = findingsByProject
                .Where(pair => pair.Value.Count > 0)
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .ToList();
            if (projects.Count == 0)
            {
                lines.Add("  none");
            }

            foreach (var project in projects)
            {
                var parts = project.Value
                    .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                    .Select(pair => string.Format(CultureInfo.InvariantCulture, "{0} x{1}", pair.Key, pair.Value));
                lines.Add(string.Format(CultureInfo.InvariantCulture, "  {0}: {1}", project.Key, string.Join(", ", parts)));
            }
        }

        private static void AddTiming(List<string> lines, IReadOnlyList<AnalyzerTime> analyzerTimes, long? coreCompileMilliseconds)
        {
            var analyzerSeconds = analyzerTimes.Sum(time => time.Seconds);
            lines.Add(analyzerTimes.Count == 0
                ? "Analyzer time: not reported (no 'UnnecessaryGuardGuard' line in the compiler's analyzer report)."
                : string.Format(
                    CultureInfo.InvariantCulture,
                    "Analyzer time (UnnecessaryGuardGuard, the compiler's analyzer report): {0:F3} s over {1} compilation(s).",
                    analyzerSeconds,
                    analyzerTimes.Count));
            lines.Add(coreCompileMilliseconds is null
                ? "CoreCompile time: not found in the build's target performance summary."
                : string.Format(CultureInfo.InvariantCulture, "CoreCompile time (target performance summary): {0:F3} s.", coreCompileMilliseconds.Value / 1000.0));

            if (analyzerTimes.Count > 0 && coreCompileMilliseconds is > 0)
            {
                var percent = analyzerSeconds * 100.0 / (coreCompileMilliseconds.Value / 1000.0);
                lines.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "UnnecessaryGuardGuard share of compile time: {0:F1}% (target: at most {1:F0}%){2}",
                    percent,
                    TargetPercent,
                    percent > TargetPercent ? " - over the target" : string.Empty));
            }
        }
    }
}
