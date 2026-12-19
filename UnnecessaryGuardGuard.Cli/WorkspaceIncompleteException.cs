using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>A listing or report cannot be complete (the restore or an MSBuild property query failed); the command says so and exits with code 1.</summary>
    internal sealed class WorkspaceIncompleteException : Exception
    {
        public WorkspaceIncompleteException()
            : this(Array.Empty<string>())
        {
        }

        public WorkspaceIncompleteException(string message)
            : this(new[] { message })
        {
        }

        public WorkspaceIncompleteException(string message, Exception innerException)
            : base(message, innerException)
        {
            Failures = new[] { message };
        }

        public WorkspaceIncompleteException(IReadOnlyList<string> failures)
            : base(string.Join(Environment.NewLine, failures))
        {
            Failures = failures;
        }

        /// <summary>Writes one line per failure.</summary>
        public async System.Threading.Tasks.Task WriteToAsync(System.IO.TextWriter error)
        {
            foreach (var failure in Failures)
            {
                await error.WriteLineAsync(failure).ConfigureAwait(false);
            }
        }

        /// <summary>One line per failure.</summary>
        public IReadOnlyList<string> Failures { get; }
    }
}
