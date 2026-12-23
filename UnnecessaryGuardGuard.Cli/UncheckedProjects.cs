using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>What the workspace shows of one project: whether UGG is among its analyzers, and whether it is a test project.</summary>
    internal sealed record ProjectUse(bool HasAnalyzer, bool IsTestProject);

    /// <summary>Why UGG did not check a project.</summary>
    internal enum UncheckedReason
    {
        NotReferenced,
        AnalyzersOff,
        AssetsNotImported,
        NothingReported,
        TestProject,
    }

    /// <summary>The projects of a report that UGG did not check, and whether it checked any.</summary>
    internal sealed record UncheckedProjects(IReadOnlyList<(string Project, UncheckedReason Reason)> Projects, bool AnyChecked)
    {
        // The warning or error of the UnnecessaryGuardGuard targets, as MSBuild writes it with the project behind it.
        private static readonly Regex SwitchedOff = new(
            @"UGG9002: analyzers are switched off[^\r\n]*\[(?<path>[^\]\r\n]*?proj)(::[^\]\r\n]*)?\]",
            RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.NonBacktracking);

        /// <summary>
        /// UGG checked a project when it has a UGG result other than the ones that say it did not run: every project UGG runs in reports
        /// at least its summary, UGG0001. For the others the reason is what the build and the workspace show.
        /// </summary>
        public static UncheckedProjects Find(
            IReadOnlyDictionary<string, ProjectUse>? workspaceProjects,
            IEnumerable<string> builtProjects,
            IReadOnlyList<ReportFinding> findings,
            string buildLog)
        {
            var results = findings.ToLookup(finding => finding.Project, StringComparer.Ordinal);
            var off = new HashSet<string>(
                SwitchedOff.Matches(buildLog).Cast<Match>().Select(match => Path.GetFullPath(match.Groups["path"].Value)),
                StringComparer.Ordinal);
            var names = new SortedSet<string>(builtProjects, StringComparer.Ordinal);
            names.UnionWith(workspaceProjects?.Keys ?? Enumerable.Empty<string>());

            var unchecked_ = new List<(string Project, UncheckedReason Reason)>();
            foreach (string name in names)
            {
                var own = results[name].ToList();
                bool skipped = own.Any(IsTestSkip);
                if (own.Any(finding => !IsTestSkip(finding) && finding.Id != DiagnosticIds.ToolInputsMissing))
                {
                    continue;
                }

                ProjectUse? use = workspaceProjects is not null && workspaceProjects.TryGetValue(name, out var known) ? known : null;
                UncheckedReason reason = skipped || use is { IsTestProject: true } ? UncheckedReason.TestProject
                    : own.Count > 0 ? UncheckedReason.AssetsNotImported
                    : off.Contains(name) ? UncheckedReason.AnalyzersOff
                    : use is { HasAnalyzer: false } ? UncheckedReason.NotReferenced
                    : UncheckedReason.NothingReported;
                unchecked_.Add((name, reason));
            }

            return new UncheckedProjects(unchecked_, names.Count > unchecked_.Count);
        }

        /// <summary>The same projects under what the user reads for each, in that order.</summary>
        public UncheckedProjects Labelled(IReadOnlyDictionary<string, string> labels) => this with
        {
            Projects = Projects
                .Select(pair => (Project: labels.GetValueOrDefault(pair.Project, pair.Project), pair.Reason))
                .OrderBy(pair => pair.Project, StringComparer.Ordinal)
                .ToList(),
        };

        private static bool IsTestSkip(ReportFinding finding) =>
            finding.Id == DiagnosticIds.Summary && string.Equals(finding.Message, UggAnalyzer.SkippedTestProject, StringComparison.Ordinal);
    }
}
