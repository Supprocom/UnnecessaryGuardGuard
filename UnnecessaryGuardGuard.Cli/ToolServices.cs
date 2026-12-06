using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The real commands.</summary>
    internal sealed class ToolServices : IToolServices
    {
        /// <inheritdoc />
        public Task<int> ReportAsync(string path, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            ReportCommand.RunAsync(path, output, error, cancellationToken);

        /// <inheritdoc />
        public Task<int> BaselineAsync(string path, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            BaselineCommand.RunAsync(path, new DiskBaselineFiles(), new MsBuildProjectLoader(), output, error, cancellationToken);
    }
}
