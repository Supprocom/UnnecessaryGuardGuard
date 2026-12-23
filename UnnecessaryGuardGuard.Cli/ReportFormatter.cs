using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Turns the numbers of a report run into the lines <c>ugg report</c> prints (spec 10.1 and 14).</summary>
    internal static class ReportFormatter
    {
        /// <summary>The mark added to a project that the build did not reach and the tool analyzed in process.</summary>
        public const string InToolMark = " (analyzed in tool; no compile-time share)";

        /// <summary>The heading of the projects UGG did not check.</summary>
        public const string UncheckedHeading = "UnnecessaryGuardGuard did not check these projects:";

        /// <summary>The line that follows them when some don't reference UGG.</summary>
        public const string InjectHint = "Run ugg report with --inject to check the projects that don't reference UnnecessaryGuardGuard.";

        /// <summary>The share of compile time the analyzer may take (spec 14).</summary>
        // UGG override: UGG7001
        // Why: the source is spec 14, the share of compile time the analyzer may take: the constant TargetPercent (100), which ReportFormatter prints as "at most 100%" in the approved summary. It limits nothing UGG analyses, so no ugg_limit_* setting applies, and a constant is still a literal bound to UGG7001.
        public const double TargetPercent = 100;

        /// <summary>The report lines.</summary>
        /// <param name="findingsByProject">UGG results per project: project name, then rule ID, then count.</param>
        /// <param name="analyzerTimes">The compiler's reported time of the UGG assembly, one entry per compilation.</param>
        /// <param name="coreCompileMilliseconds">The summed CoreCompile target time, or null when the log had none.</param>
        /// <param name="dialHits">Per project, the <c>dial hits: ...</c> text of its UGG0001 summary; projects that hit no dial are absent.</param>
        /// <param name="inToolProjects">Projects the build did not reach, analyzed in the tool with no compile-time share.</param>
        /// <param name="limits">Per project, the <c>limits: ...</c> text of its UGG0001 summary: every resolved limit with its source.</param>
        /// <param name="notChecked">The projects UGG did not check.</param>
        public static IReadOnlyList<string> Format(
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> findingsByProject,
            IReadOnlyList<AnalyzerTime> analyzerTimes,
            long? coreCompileMilliseconds,
            IReadOnlyDictionary<string, string>? dialHits = null,
            IReadOnlySet<string>? inToolProjects = null,
            IReadOnlyDictionary<string, string>? limits = null,
            UncheckedProjects? notChecked = null)
        {
            var lines = new List<string> { "UnnecessaryGuardGuard report" };
            AddUnchecked(lines, notChecked);
            AddFindings(lines, findingsByProject, inToolProjects, NoneLine(notChecked));
            AddDialHits(lines, dialHits);
            AddLimits(lines, limits);
            AddTiming(lines, analyzerTimes, coreCompileMilliseconds);
            return lines;
        }

        private static void AddUnchecked(List<string> lines, UncheckedProjects? notChecked)
        {
            if (notChecked is not { Projects.Count: > 0 })
            {
                return;
            }

            lines.Add(UncheckedHeading);
            lines.AddRange(notChecked.Projects.Select(pair => "  " + pair.Project + ": " + WhyUnchecked(pair.Reason)));
            if (notChecked.Projects.Any(pair => pair.Reason is UncheckedReason.NotReferenced or UncheckedReason.AssetsNotImported))
            {
                lines.Add(InjectHint);
            }
        }

        private static string WhyUnchecked(UncheckedReason reason) => reason switch
        {
            UncheckedReason.NotReferenced => "it doesn't reference UnnecessaryGuardGuard",
            UncheckedReason.AnalyzersOff => "analyzers are switched off (RunAnalyzers or RunAnalyzersDuringBuild)",
            UncheckedReason.AssetsNotImported => "the package's build assets aren't imported",
            UncheckedReason.NothingReported => "it reported nothing, not even its summary (UGG0001)",
            UncheckedReason.TestProject => "it is a test project",
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "An UncheckedReason member has no branch here."),
        };

        // "none" speaks only of what was looked at.
        private static string NoneLine(UncheckedProjects? notChecked) =>
            notChecked is not { Projects.Count: > 0 } ? "  none"
            : notChecked.AnyChecked ? "  none in the projects checked"
            : "  no project was checked";

        // Every limit that was in force, with its value and where the value came from (the shipped default, or a setting).
        private static void AddLimits(List<string> lines, IReadOnlyDictionary<string, string>? limits)
        {
            if (limits is { Count: > 0 })
            {
                lines.Add("Limits in force (the UGG0001 summary of each project; a value is the shipped default unless it names a setting):");
                lines.AddRange(limits.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => "  " + pair.Key + ": " + pair.Value));
            }
        }

        private static void AddDialHits(List<string> lines, IReadOnlyDictionary<string, string>? dialHits)
        {
            if (dialHits is null || dialHits.Count == 0)
            {
                return;
            }

            lines.Add("Dials reached (those guards are unproven and need their override):");
            foreach (var pair in dialHits.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                lines.Add("  " + pair.Key + ": " + pair.Value);
            }
        }

        private static void AddFindings(
            List<string> lines,
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> findingsByProject,
            IReadOnlySet<string>? inToolProjects,
            string noneLine)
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
                lines.Add(noneLine);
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
                lines.Add(noneLine);
            }

            foreach (var project in projects)
            {
                var parts = project.Value
                    .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                    .Select(pair => string.Format(CultureInfo.InvariantCulture, "{0} x{1}", pair.Key, pair.Value));
                var label = inToolProjects is not null && inToolProjects.Contains(project.Key)
                    ? project.Key + InToolMark
                    : project.Key;
                lines.Add(string.Format(CultureInfo.InvariantCulture, "  {0}: {1}", label, string.Join(", ", parts)));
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
