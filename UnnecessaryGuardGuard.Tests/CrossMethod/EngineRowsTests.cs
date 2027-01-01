using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>Bounds through nested Math.Min and Math.Max, and long sums built on a small thread stack.</summary>
    public sealed class EngineRowsTests
    {
        private const string Bounded = """
            using System;
            internal static class P {
                internal static int Sink;
                internal static void G(int a, int b, int c) {
                    int d = OF;
                    if (!(d CONDITION)) { return; }
                    if (CHECK) { Sink = 1; }
                }
            }
            """;

        // Hexadecimal, as the runtime reads DOTNET_Thread_DefaultStackSize: 1.5 MB, and 256 MB to compare with.
        private const string SmallStack = "180000";
        private const string BigStack = "10000000";
        private const string TermsVariable = "UGG_LONG_SUM_TERMS";
        private const string AnalyzeVariable = "UGG_LONG_SUM_ANALYZE";
        private const string OutputVariable = "UGG_LONG_SUM_OUTPUT";
        private const string Error = "error ";
        private const string Finding = "finding ";
        private const string Done = "done";

        [Theory]
        [InlineData("Math.Min(Math.Min(a, b), c)", ">= 5", "a < 5")]
        [InlineData("Math.Min(Math.Min(a, b), c)", ">= 5", "b < 5")]
        [InlineData("Math.Max(Math.Max(a, b), c)", "<= 5", "a > 5")]
        public async Task ABoundReachesTheOperandsOfTheInnerCallAsync(string of, string condition, string check)
        {
            string source = Bounded
                .Replace("OF", of, StringComparison.Ordinal)
                .Replace("CONDITION", condition, StringComparison.Ordinal)
                .Replace("CHECK", check, StringComparison.Ordinal);

            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);

            Assert.Contains(diagnostics, found => string.Equals(found.Id, "UGG1001", StringComparison.Ordinal)
                && found.Location.SourceTree is { } tree
                && string.Equals(tree.ToString().Substring(found.Location.SourceSpan.Start, found.Location.SourceSpan.Length), check, StringComparison.Ordinal));
        }

        [Theory]
        [InlineData(1000)]
        [InlineData(3000)]
        [InlineData(10000)]
        public async Task ALongSumGivesTheSameFindingsOnASmallStackAsync(int terms)
        {
            var small = await RunChildAsync(terms, SmallStack, analyze: true).ConfigureAwait(true);
            var big = await RunChildAsync(terms, BigStack, analyze: true).ConfigureAwait(true);

            Assert.True(small.Exit == 0, small.Log);
            Assert.True(big.Exit == 0, big.Log);
            Assert.Contains(big.Written, line => line.StartsWith(Finding, StringComparison.Ordinal));
            Assert.Equal(big.Written, small.Written);
        }

        [Fact]
        public async Task AVeryLongSumEndsAsItDoesWithoutTheAnalyzerAsync()
        {
            const int Terms = 50000;
            var plain = await RunChildAsync(Terms, SmallStack, analyze: false).ConfigureAwait(true);
            var analyzed = await RunChildAsync(Terms, SmallStack, analyze: true).ConfigureAwait(true);

            Assert.True((plain.Exit == 0) == (analyzed.Exit == 0), analyzed.Log);
            Assert.Equal(
                plain.Written.Where(line => !line.StartsWith(Finding, StringComparison.Ordinal)),
                analyzed.Written.Where(line => !line.StartsWith(Finding, StringComparison.Ordinal)),
                StringComparer.Ordinal);
        }

        /// <summary>The body of the child process; without the variables there is nothing to do.</summary>
        [Fact]
        public async Task TheChildBuildsOneSumAsync()
        {
            if (Environment.GetEnvironmentVariable(TermsVariable) is not { } terms
                || Environment.GetEnvironmentVariable(OutputVariable) is not { } output)
            {
                return;
            }

            var source = "class C { static void M(int a, object o) { var b = (int)o + "
                + string.Join(" + ", Enumerable.Repeat("a", int.Parse(terms, CultureInfo.InvariantCulture)))
                + "; if (a < 0) throw new System.ArgumentException(); if (a < 0) throw new System.ArgumentException(); } }";
            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, source);
            var lines = new List<string>();
            if (string.Equals(Environment.GetEnvironmentVariable(AnalyzeVariable), bool.TrueString, StringComparison.Ordinal))
            {
                var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
                AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
                lines.AddRange(diagnostics.Select(found => Finding + found.ToString().ReplaceLineEndings(" ")).Order(StringComparer.Ordinal));
            }

            using var image = new MemoryStream();
            var emitted = compilation.Emit(image, cancellationToken: TestContext.Current.CancellationToken);
            lines.AddRange(emitted.Diagnostics
                .Where(found => found.Severity == DiagnosticSeverity.Error)
                .Select(found => Error + found.ToString().ReplaceLineEndings(" "))
                .Order(StringComparer.Ordinal));
            lines.Add(Done);
            await File.WriteAllLinesAsync(output, lines, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static async Task<(int Exit, string Log, string[] Written)> RunChildAsync(int terms, string stack, bool analyze)
        {
            var output = Path.GetTempFileName();
            try
            {
                var environment = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["DOTNET_Thread_DefaultStackSize"] = stack,
                    [TermsVariable] = terms.ToString(CultureInfo.InvariantCulture),
                    [AnalyzeVariable] = analyze.ToString(),
                    [OutputVariable] = output,
                };
                using var log = new StringWriter(CultureInfo.InvariantCulture);
                var exit = await ProcessRunner.RunAsync(
                    "dotnet",
                    new[] { typeof(EngineRowsTests).Assembly.Location, "-method", "*" + nameof(TheChildBuildsOneSumAsync) },
                    log,
                    CancellationToken.None,
                    environment).ConfigureAwait(false);
                return (exit, log.ToString(), await File.ReadAllLinesAsync(output).ConfigureAwait(false));
            }
            finally
            {
                File.Delete(output);
            }
        }
    }
}
