using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Starts the <c>dotnet</c> executable as a child process and waits for it.</summary>
    internal sealed class ProcessDotnetRunner : IDotnetRunner
    {
        private readonly TextWriter? _log;
        private readonly System.Threading.Lock _gate = new();

        /// <summary>Where the child's output and the command line go (null leaves them to the console).</summary>
        public ProcessDotnetRunner(TextWriter? log = null) => _log = log;

        public async Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
        {
            var info = new ProcessStartInfo("dotnet") { WorkingDirectory = workingDirectory, UseShellExecute = false };
            if (_log is not null)
            {
                info.RedirectStandardOutput = true;
                info.RedirectStandardError = true;
            }

            foreach (var argument in arguments)
            {
                info.ArgumentList.Add(argument);
            }

            using var process = Process.Start(info) ?? throw new System.InvalidOperationException("dotnet did not start.");
            if (_log is { } log)
            {
                Write(log, "$ dotnet " + string.Join(' ', arguments));
                process.OutputDataReceived += (_, e) => Write(log, e.Data);
                process.ErrorDataReceived += (_, e) => Write(log, e.Data);
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
            }

            try
            {
                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                Stop(process);
                throw;
            }

            return process.ExitCode;
        }

        // A timed-out run must not leave a test host behind: the whole process tree ends with it.
        private static void Stop(Process process)
        {
            try
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit();
            }
            catch (InvalidOperationException)
            {
                // The process had already exited.
            }
        }

        private void Write(TextWriter log, string? line)
        {
            if (line is null)
            {
                return;
            }

            lock (_gate)
            {
                log.WriteLine(line);
            }
        }
    }
}
