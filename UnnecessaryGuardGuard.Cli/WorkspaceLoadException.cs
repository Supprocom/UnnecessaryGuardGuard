using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>A workspace could not load a project as the compiler builds it; the command exits with code 2.</summary>
    internal sealed class WorkspaceLoadException : Exception
    {
        public WorkspaceLoadException()
            : this(Array.Empty<string>())
        {
        }

        public WorkspaceLoadException(string message)
            : this(new[] { message })
        {
        }

        public WorkspaceLoadException(string message, Exception innerException)
            : base(message, innerException)
        {
            Failures = new[] { message };
        }

        public WorkspaceLoadException(IReadOnlyList<string> failures)
            : base(string.Join(Environment.NewLine, failures))
        {
            Failures = failures;
        }

        /// <summary>One line per failure, each starting with <see cref="WorkspaceLoadCheck.FailurePrefix"/>.</summary>
        public IReadOnlyList<string> Failures { get; }
    }
}
