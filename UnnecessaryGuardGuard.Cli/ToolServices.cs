using System.Collections.Generic;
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
        public Task<int> SitesAsync(string path, string? diffPath, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            SitesReport.RunAsync(path, diffPath, output, error, cancellationToken);

        /// <inheritdoc />
        public Task<int> ProveAsync(string path, string? deleteGlob, IReadOnlyDictionary<string, string>? settings, TextWriter output, TextWriter error, CancellationToken cancellationToken) =>
            ProveCommand.RunAsync(path, new ProveOptions(DeleteProjectGlob: deleteGlob, Settings: settings), output, null, error, cancellationToken);
    }
}
