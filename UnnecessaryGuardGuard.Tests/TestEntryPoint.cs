using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.CanonicalCases;

namespace UnnecessaryGuardGuard.Tests
{
    /// <summary>
    /// The entry point of the test assembly: <c>case &lt;n&gt;</c> prints the path of a canonical case's file; everything else runs the
    /// tests as xUnit's generated entry point does.
    /// </summary>
    internal static class TestEntryPoint
    {
        public static async Task<int> Main(string[] args)
        {
            if (args is ["case", var number])
            {
                return await PrintCaseAsync(number).ConfigureAwait(false);
            }

            return args.Any(static argument => argument is "--server" or "--internal-msbuild-node")
                ? await global::Xunit.MicrosoftTestingPlatform.TestPlatformTestFramework.RunAsync(args, SelfRegisteredExtensions.AddSelfRegisteredExtensions).ConfigureAwait(false)
                : await global::Xunit.Runner.InProc.SystemConsole.ConsoleRunner.Run(args).ConfigureAwait(false);
        }

        private static async Task<int> PrintCaseAsync(string number)
        {
            var folder = CanonicalCaseFolder.Output;
            if (!folder.Contains(number))
            {
                await Console.Error.WriteLineAsync(string.Create(CultureInfo.InvariantCulture, $"There is no case file for case {number}.")).ConfigureAwait(false);
                return 1;
            }

            await Console.Out.WriteLineAsync(folder.PathOf(number)).ConfigureAwait(false);
            return 0;
        }
    }
}
