using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Starts the <c>dotnet</c> executable as a child process and waits for it.</summary>
    internal sealed class ProcessDotnetRunner : IDotnetRunner
    {
        public async Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
        {
            var info = new ProcessStartInfo("dotnet") { WorkingDirectory = workingDirectory, UseShellExecute = false };
            foreach (var argument in arguments)
            {
                info.ArgumentList.Add(argument);
            }

            using var process = Process.Start(info) ?? throw new System.InvalidOperationException("dotnet did not start.");
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            return process.ExitCode;
        }
    }
}
