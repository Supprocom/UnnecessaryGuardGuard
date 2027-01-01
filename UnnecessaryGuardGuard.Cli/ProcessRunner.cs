using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Build.Locator;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Runs a child process and collects its standard output and standard error into one writer.</summary>
    internal static class ProcessRunner
    {
        // What MSBuildLocator sets in this process so that it can load the MSBuild of one SDK. A child dotnet picks its own SDK, by
        // its own global.json, and with these still pointing at another one its restore fails and reports no error.
        private static readonly string[] LocatorVariables = { "MSBUILD_EXE_PATH", "MSBuildExtensionsPath", "MSBuildSDKsPath" };

        /// <summary>
        /// Runs the process to the end and returns its exit code. Output and error lines go to <paramref name="output"/> in arrival order.
        /// <paramref name="environment"/> is set for the child alone; the environment of this process is never changed (a build running beside it would inherit the change).
        /// The child starts in <paramref name="workingDirectory"/>, where a child dotnet looks for its global.json.
        /// </summary>
        public static async Task<int> RunAsync(string fileName, IEnumerable<string> arguments, TextWriter output, CancellationToken cancellationToken, IReadOnlyDictionary<string, string>? environment = null, string? workingDirectory = null)
        {
            var info = StartInfo(fileName, arguments, environment, workingDirectory);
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

        /// <summary>The folder of a solution or project: the path itself when it is a folder, otherwise the one that holds the file.</summary>
        internal static string FolderOf(string path) => Directory.Exists(path) ? path : Path.GetDirectoryName(path) ?? path;

        /// <summary>How a child is started: its output redirected, this process's MSBuildLocator variables left out.</summary>
        internal static ProcessStartInfo StartInfo(string fileName, IEnumerable<string> arguments, IReadOnlyDictionary<string, string>? environment, string? workingDirectory = null)
        {
            var info = new ProcessStartInfo(fileName)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            if (workingDirectory is not null)
            {
                info.WorkingDirectory = workingDirectory;
            }

            foreach (var argument in arguments)
            {
                info.ArgumentList.Add(argument);
            }

            if (MSBuildLocator.IsRegistered)
            {
                foreach (var name in LocatorVariables)
                {
                    info.Environment.Remove(name);
                }
            }

            if (environment is not null)
            {
                foreach (var variable in environment)
                {
                    info.Environment[variable.Key] = variable.Value;
                }
            }

            return info;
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
