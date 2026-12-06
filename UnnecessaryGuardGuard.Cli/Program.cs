using System;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The ugg command: report, baseline, prove.</summary>
    internal static class Program
    {
        private static async Task<int> Main(string[] args)
        {
            using var cancellation = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cancellation.Cancel();
            };

            return await CommandLine.RunAsync(args, Console.Out, Console.Error, new ToolServices(), cancellation.Token).ConfigureAwait(false);
        }
    }
}
