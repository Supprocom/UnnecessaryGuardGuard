using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// What a command does with the diagnostics of a workspace after it opened a solution or project: a failure means the compiler's
    /// own build of a project failed, so the compilation the workspace holds is not the one the compiler builds, and no command
    /// reports from it. A warning is printed and the run goes on.
    /// </summary>
    internal static class WorkspaceLoadCheck
    {
        /// <summary>The start of every message about a project that could not be loaded.</summary>
        public const string FailurePrefix = "ugg: the project could not be loaded as the compiler builds it: ";

        /// <summary>The start of every message about a load warning.</summary>
        public const string WarningPrefix = "ugg: warning while loading the project: ";

        /// <summary>Prints the warnings to <paramref name="warnings"/> and throws <see cref="WorkspaceLoadException"/> when there is a failure.</summary>
        public static async Task EnsureLoadedAsync(IEnumerable<WorkspaceDiagnostic> diagnostics, TextWriter? warnings)
        {
            var failures = new List<string>();
            foreach (var diagnostic in diagnostics)
            {
                if (diagnostic.Kind == WorkspaceDiagnosticKind.Failure)
                {
                    failures.Add(FailurePrefix + diagnostic.Message);
                }
                else if (warnings is not null)
                {
                    await warnings.WriteLineAsync(WarningPrefix + diagnostic.Message).ConfigureAwait(false);
                }
            }

            if (failures.Count > 0)
            {
                throw new WorkspaceLoadException(failures);
            }
        }
    }
}
