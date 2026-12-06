using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Runs <c>dotnet</c> with arguments. The exit code is returned but proofs do not use it (spec 10.4).</summary>
    internal interface IDotnetRunner
    {
        Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken);
    }
}
