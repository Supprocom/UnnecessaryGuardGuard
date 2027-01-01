using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.CanonicalCases;

namespace UnnecessaryGuardGuard.Tests
{
    /// <summary>
    /// The entry point of the test assembly: <c>case &lt;n&gt;</c> prints the source of a canonical case; everything else runs the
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

            try
            {
                await Console.Out.WriteLineAsync(TextOf(folder.Read(number))).ConfigureAwait(false);
                return 0;
            }
            catch (Exception exception) when (exception is FormatException or IOException)
            {
                await Console.Error.WriteLineAsync(exception.Message).ConfigureAwait(false);
                return 1;
            }
        }

        /// <summary>The case as a full case file, a twin put together.</summary>
        private static string TextOf(CanonicalCaseFile file)
        {
            var parts = new[] { file.HeaderLine }
                .Concat(file.Description.Select(static line => "// " + line))
                .Append("//!")
                .Append(file.Source);
            if (file.ReferencingProject is not null)
            {
                parts = parts.Append("//! referencingProject").Append(file.ReferencingProject);
            }

            if (file.ReferencedProject is not null)
            {
                parts = parts.Append("//! referencedProject").Append(file.ReferencedProject);
            }

            return string.Join('\n', parts.Concat(file.Libraries.SelectMany(static library => new[] { "//! library", library })));
        }
    }
}
