using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Runs a child process and collects its standard output and standard error into one writer.</summary>
    internal static class ProcessRunner
    {
        /// <summary>
        /// Runs the process to the end and returns its exit code. Output and error lines go to <paramref name="output"/> in arrival order.
        /// <paramref name="environment"/> is set for the child alone; the environment of this process is never changed (a build running beside it would inherit the change).
        /// </summary>
        public static async Task<int> RunAsync(string fileName, IEnumerable<string> arguments, TextWriter output, CancellationToken cancellationToken, IReadOnlyDictionary<string, string>? environment = null)
        {
            var info = new ProcessStartInfo(fileName)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var argument in arguments)
            {
                info.ArgumentList.Add(argument);
            }

            if (environment is not null)
            {
                foreach (var variable in environment)
                {
                    info.Environment[variable.Key] = variable.Value;
                }
            }

            var synchronized = TextWriter.Synchronized(output);
            using var process = new Process { StartInfo = info };
            process.OutputDataReceived += (_, e) => WriteLine(synchronized, e.Data);
            process.ErrorDataReceived += (_, e) => WriteLine(synchronized, e.Data);
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // WaitForExitAsync also waits for the redirected streams to be read to the end.
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            return process.ExitCode;
        }

        private static void WriteLine(TextWriter writer, string? line)
        {
            if (line is not null)
            {
                writer.WriteLine(line);
            }
        }
    }
}
