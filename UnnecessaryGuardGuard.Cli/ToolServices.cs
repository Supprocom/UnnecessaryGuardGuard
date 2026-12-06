using System.IO;
using UnnecessaryGuardGuard.Cli.Prove;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The real commands.</summary>
    internal sealed class ToolServices : IToolServices
    {
        /// <inheritdoc />
        public Task<int> ReportAsync(string path, bool inject, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            ReportCommand.RunAsync(path, inject, output, error, cancellationToken);

        /// <inheritdoc />
        public Task<int> BaselineAsync(string path, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            BaselineCommand.RunAsync(path, new DiskBaselineFiles(), new MsBuildProjectLoader(), output, error, cancellationToken);

        /// <inheritdoc />
        public Task<int> ProveAsync(string path, string? deleteGlob, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            ProveCommand.RunAsync(path, new ProveOptions(DeleteProjectGlob: deleteGlob), output, null, cancellationToken);
    }
}
