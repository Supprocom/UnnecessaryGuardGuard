using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>
    /// Long chains of conditions and operators reach the walkers over them. They are analysed in one child process whose threads
    /// have the stack of a thread on Windows, as a stack overflow can't be caught.
    /// </summary>
    public sealed class DeepWalkerTests
    {
        private const string FindingsVariable = "UGG_DEEP_WALKER_FINDINGS";

        // Hexadecimal, as the runtime reads DOTNET_Thread_DefaultStackSize: 1.5 MB.
        private const string WindowsStack = "180000";

        private static readonly string[] ExpectedIds = { "UGG1001", "UGG7001" };

        private static string Source => "class C { static void M(int a, System.Collections.Generic.List<int> items) { "
            + "if (" + Join(" && ", 1000, i => "a != " + i) + ") return; "
            + "if (" + Join(" || ", 1000, i => "a == -" + i) + ") return; "
            + "if (" + Join(" + ", 3000, _ => "a") + " == 0) return; "
            + "var flags = " + Join(" | ", 3000, _ => "a") + "; "
            + "var picked = " + Join(string.Empty, 300, i => "a == " + i + " ? 1 : ") + "2; "
            + "if (a < 0) throw new System.ArgumentException(); if (a < 0) throw new System.ArgumentException(); "
            + "if (items.Count > 100) return; } }";

        [Fact]
        public async Task LongChainsAreAnalysedOnTheStackOfAWindowsThreadAsync()
        {
            var findings = Path.GetTempFileName();
            try
            {
                var environment = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["DOTNET_Thread_DefaultStackSize"] = WindowsStack,
                    [FindingsVariable] = findings,
                };
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ProcessRunner.RunAsync(
                    "dotnet",
                    new[] { typeof(DeepWalkerTests).Assembly.Location, "-method", "*" + nameof(TheChildAnalysesTheChainsAsync) },
                    log,
                    CancellationToken.None,
                    environment).ConfigureAwait(true);

                Assert.True(exit == 0, log.ToString());
                var found = await File.ReadAllLinesAsync(findings, TestContext.Current.CancellationToken).ConfigureAwait(true);
                Assert.All(ExpectedIds, id => Assert.Contains(id, found, StringComparer.Ordinal));
            }
            finally
            {
                File.Delete(findings);
            }
        }

        /// <summary>The body of the child process; without the variable there is nothing to do.</summary>
        [Fact]
        public async Task TheChildAnalysesTheChainsAsync()
        {
            if (Environment.GetEnvironmentVariable(FindingsVariable) is not { } findings)
            {
                return;
            }

            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, diagnostic => diagnostic.Id.StartsWith("AD", StringComparison.Ordinal));
            await File.WriteAllLinesAsync(findings, diagnostics.Select(diagnostic => diagnostic.Id), TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static string Join(string separator, int count, Func<int, string> part) =>
            string.Join(separator, Enumerable.Range(0, count).Select(part));
    }
}
