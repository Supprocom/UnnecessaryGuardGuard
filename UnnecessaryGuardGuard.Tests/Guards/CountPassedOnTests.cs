using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A count passed into a source method that prints, logs or throws on it is a trace.</summary>
    public sealed class CountPassedOnTests
    {
        private static async Task<bool> SkipIsReportedAsync(string taker)
        {
            var source = "using System;\n"
                + "public static class C\n{\n"
                + "private static int _skipped;\nprivate static int _last;\nprivate static void Use() { }\n"
                + "public static void Run(int x) { if (x < 0) { _skipped++; return; } Use(); }\n"
                + "public static void Show() => Take(_skipped);\n"
                + taker + "\n}\n"
                + "namespace Microsoft.Extensions.Logging { public interface ILogger { } public static class LoggerExtensions { public static void LogWarning(this ILogger logger, string message, int count) { } } }\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("private static void Take(int count) => Console.WriteLine(count);")]
        [InlineData("private static readonly Microsoft.Extensions.Logging.ILogger Log = null!; private static void Take(int count) { Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(Log, \"skipped\", count); }")]
        [InlineData("private static void Take(int count) { if (count > 10) throw new InvalidOperationException(); }")]
        // Handed on once more before it is printed.
        [InlineData("private static void Take(int count) => Inner(count); private static void Inner(int value) { if (value > 0) Console.Error.WriteLine(value); }")]
        public async Task ACountItsTakerPrintsLogsOrThrowsOnIsATraceAsync(string taker) =>
            Assert.False(await SkipIsReportedAsync(taker).ConfigureAwait(true));

        [Fact]
        public async Task ACountItsTakerOnlyKeepsIsNoTraceAsync() =>
            Assert.True(await SkipIsReportedAsync("private static void Take(int count) => _last = count;").ConfigureAwait(true));
    }
}
