using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>Starts <c>dotnet</c> in a folder and writes the command line and the child's output to a log.</summary>
    internal sealed class DotnetProcess
    {
        private readonly TextWriter _log;
        private readonly System.Threading.Lock _gate = new();

        public DotnetProcess(TextWriter log) => _log = log;

        public async Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
        {
            var info = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (var argument in arguments)
            {
                info.ArgumentList.Add(argument);
            }

            using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet did not start.");
            Write("$ dotnet " + string.Join(' ', arguments));
            process.OutputDataReceived += (_, e) => Write(e.Data);
            process.ErrorDataReceived += (_, e) => Write(e.Data);
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            return process.ExitCode;
        }

        private void Write(string? line)
        {
            if (line is null)
            {
                return;
            }

            lock (_gate)
            {
                _log.WriteLine(line);
            }
        }
    }
}
