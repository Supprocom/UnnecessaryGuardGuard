using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The commands that touch the machine, behind an interface so the command line can be tested in memory.</summary>
    internal interface IToolServices
    {
        /// <summary>Runs <c>ugg report</c> (with UGG injected into the build when <paramref name="inject"/> is set) and returns the exit code.</summary>
        Task<int> ReportAsync(string path, bool inject, TextWriter output, TextWriter error, CancellationToken cancellationToken);

        /// <summary>Runs <c>ugg report --sites</c> (against an earlier listing when <paramref name="diffPath"/> is set) and returns the exit code.</summary>
        Task<int> SitesAsync(string path, string? diffPath, TextWriter output, TextWriter error, CancellationToken cancellationToken);

        /// <summary>Runs <c>ugg prove</c> (with the <c>--delete</c> project glob and the limit settings of the command line, if given) and returns the exit code.</summary>
        Task<int> ProveAsync(string path, string? deleteGlob, IReadOnlyDictionary<string, string>? settings, TextWriter output, TextWriter error, CancellationToken cancellationToken);
    }
}
