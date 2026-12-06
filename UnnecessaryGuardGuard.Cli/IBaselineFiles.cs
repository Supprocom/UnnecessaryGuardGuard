using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The file system as <c>ugg baseline</c> uses it, so the refusal can be tested in memory.</summary>
    internal interface IBaselineFiles
    {
        /// <summary>True when the file exists.</summary>
        bool Exists(string path);

        /// <summary>Writes the lines, each ended by a line feed, as UTF-8 without a byte order mark.</summary>
        Task WriteLinesAsync(string path, IReadOnlyList<string> lines, CancellationToken cancellationToken);
    }
}
