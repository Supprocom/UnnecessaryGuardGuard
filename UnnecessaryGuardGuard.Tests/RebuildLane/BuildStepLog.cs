using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// The targets and tasks a build ran, from its binary log, and what a build with UGG ran that one without it did not. It is
    /// what "an unchanged rebuild is free" says exactly: wall time on a loaded machine cannot.
    /// </summary>
    internal sealed class BuildStepLog
    {
        // What UGG's own targets may do on an unchanged rebuild: report, and ask a referenced project for a property. Neither
        // starts a process, the compiler or an analyzer (an analyzer runs inside the compiler's task).
        private static readonly string[] HarmlessTasks = { "Error", "MSBuild" };

        public HashSet<(string Project, string Target)> Targets { get; } = new();

        public HashSet<(string Project, string Target, string Task)> Tasks { get; } = new();

        /// <summary>The names of the targets UGG's targets file declares.</summary>
        public static IReadOnlySet<string> DeclaredTargets(string targetsFile) =>
            XDocument.Load(targetsFile).Descendants()
                .Where(static element => string.Equals(element.Name.LocalName, "Target", StringComparison.Ordinal))
                .Select(static element => (string?)element.Attribute("Name"))
                .OfType<string>()
                .ToHashSet(StringComparer.Ordinal);

        public static BuildStepLog Read(string binaryLogPath)
        {
            var result = new BuildStepLog();
            var projects = new Dictionary<int, string>();
            var targets = new Dictionary<(int Node, int Project, int Target), string>();
            var source = new BinaryLogReplayEventSource();
            source.AnyEventRaised += (_, e) =>
            {
                var context = e.BuildEventContext;
                if (context is null)
                {
                    return;
                }

                switch (e)
                {
                    case ProjectStartedEventArgs { ProjectFile: not null } started:
                        projects[context.ProjectContextId] = Path.GetFileNameWithoutExtension(started.ProjectFile);
                        break;
                    case TargetStartedEventArgs target when projects.TryGetValue(context.ProjectContextId, out var project):
                        targets[(context.NodeId, context.ProjectContextId, context.TargetId)] = target.TargetName;
                        result.Targets.Add((project, target.TargetName));
                        break;
                    case TaskStartedEventArgs task when projects.TryGetValue(context.ProjectContextId, out var owner):
                        result.Tasks.Add((owner, targets.GetValueOrDefault((context.NodeId, context.ProjectContextId, context.TargetId), string.Empty), task.TaskName));
                        break;
                    default:
                        break;
                }
            };
            source.Replay(binaryLogPath);
            return result;
        }

        /// <summary>
        /// Every way <paramref name="with"/> differs from <paramref name="without"/> that UGG may not: a target or task that only
        /// the build without it ran, a target only it ran that UGG does not declare, and a task only it ran that is not one of
        /// UGG's harmless ones in one of UGG's targets.
        /// </summary>
        public static IReadOnlyList<string> Violations(BuildStepLog without, BuildStepLog with, IReadOnlySet<string> declared)
        {
            var found = new List<string>();
            found.AddRange(without.Targets.Except(with.Targets).Select(static step => "only without UGG: target " + step.Target + " of " + step.Project));
            found.AddRange(without.Tasks.Except(with.Tasks).Select(static step => "only without UGG: task " + step.Task + " in " + step.Target + " of " + step.Project));
            found.AddRange(with.Targets.Except(without.Targets)
                .Where(step => !declared.Contains(step.Target))
                .Select(static step => "added by UGG's build: target " + step.Target + " of " + step.Project));
            found.AddRange(with.Tasks.Except(without.Tasks)
                .Where(step => !declared.Contains(step.Target) || !HarmlessTasks.Contains(step.Task, StringComparer.Ordinal))
                .Select(static step => "added by UGG's build: task " + step.Task + " in " + step.Target + " of " + step.Project));
            found.Sort(StringComparer.Ordinal);
            return found;
        }
    }
}
