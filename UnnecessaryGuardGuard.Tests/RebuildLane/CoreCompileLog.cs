using System.Collections.Generic;
using System.IO;
using Microsoft.Build.Framework;
using Microsoft.Build.Logging;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// What a build's binary log says about <c>CoreCompile</c>, per project: it ran (the Csc task started) or it was
    /// skipped because all outputs were up to date.
    /// </summary>
    internal sealed class CoreCompileLog
    {
        private readonly HashSet<string> _ran = new(System.StringComparer.Ordinal);
        private readonly HashSet<string> _skipped = new(System.StringComparer.Ordinal);

        private CoreCompileLog()
        {
        }

        /// <summary>Reads the log. Project names are the file names of the project files without extension.</summary>
        public static CoreCompileLog Read(string binaryLogPath)
        {
            var result = new CoreCompileLog();
            var projects = new Dictionary<int, string>();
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
                    case TargetSkippedEventArgs skipped when string.Equals(skipped.TargetName, "CoreCompile", System.StringComparison.Ordinal)
                        && skipped.SkipReason == TargetSkipReason.OutputsUpToDate
                        && projects.TryGetValue(context.ProjectContextId, out var skippedProject):
                        result._skipped.Add(skippedProject);
                        break;
                    case TaskStartedEventArgs task when string.Equals(task.TaskName, "Csc", System.StringComparison.Ordinal)
                        && projects.TryGetValue(context.ProjectContextId, out var ranProject):
                        result._ran.Add(ranProject);
                        break;
                    default:
                        break;
                }
            };
            source.Replay(binaryLogPath);
            return result;
        }

        public bool Recompiled(string project) => _ran.Contains(project);

        public bool SkippedAsUpToDate(string project) => _skipped.Contains(project) && !_ran.Contains(project);

        public override string ToString() => "ran: " + string.Join(", ", _ran) + "; skipped: " + string.Join(", ", _skipped);
    }
}
