using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>The rule after a workspace opens: a failure stops the command, a warning is printed and the run continues.</summary>
    public sealed class WorkspaceLoadCheckTests
    {
        private static readonly string[] Expected = { "ugg: the project could not be loaded as the compiler builds it: boom" };

        [Fact]
        public async Task AFailureStopsTheLoadAndNamesItsMessageAsync()
        {
            var diagnostics = new[]
            {
                new WorkspaceDiagnostic(WorkspaceDiagnosticKind.Warning, "careful"),
                new WorkspaceDiagnostic(WorkspaceDiagnosticKind.Failure, "boom"),
            };
            using var warnings = new StringWriter(CultureInfo.InvariantCulture);

            var problem = await Assert.ThrowsAsync<WorkspaceLoadException>(() => WorkspaceLoadCheck.EnsureLoadedAsync(diagnostics, warnings)).ConfigureAwait(true);

            Assert.Equal(Expected, problem.Failures);
        }

        [Fact]
        public async Task AWarningIsPrintedAndTheLoadContinuesAsync()
        {
            var diagnostics = new[] { new WorkspaceDiagnostic(WorkspaceDiagnosticKind.Warning, "careful") };
            using var warnings = new StringWriter(CultureInfo.InvariantCulture);

            await WorkspaceLoadCheck.EnsureLoadedAsync(diagnostics, warnings).ConfigureAwait(true);

            Assert.Equal("ugg: warning while loading the project: careful" + Environment.NewLine, warnings.ToString());
        }

        [Fact]
        public async Task NoDiagnosticsPrintsNothingAsync()
        {
            using var warnings = new StringWriter(CultureInfo.InvariantCulture);

            await WorkspaceLoadCheck.EnsureLoadedAsync(Array.Empty<WorkspaceDiagnostic>(), warnings).ConfigureAwait(true);

            Assert.Equal(string.Empty, warnings.ToString());
        }
    }
}
