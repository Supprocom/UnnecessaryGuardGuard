using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A log call is a trace at every level but None (owner: "the only thing that matters is that the code for tracing exists and can be turned on"), for Microsoft.Extensions.Logging.LogLevel, resolved as a symbol from the compilation. A user enum that
    /// is also called LogLevel, whose 0 is the most severe level, is not that enum. The logger is the ILogger symbol (a stub of it in source), called through the
    /// interface: the namespace of a type no longer makes a call a log (owner rule of 20 Dec, Overwatch 19:06Z).
    /// </summary>
    public sealed class LogLevelMatchTests
    {
        private static async Task<string> TraceAsync(string levelType, string level)
        {
            var source = "using System;\n"
                + "namespace Microsoft.Extensions.Logging { public enum LogLevel { Trace = 0, Debug = 1, Information = 2, Warning = 3, Error = 4, Critical = 5, None = 6 }\n"
                + "    public interface ILogger { void Log(" + levelType + " level, string message); }\n"
                + "    public sealed class Logger : ILogger { public void Log(" + levelType + " level, string message) { } } }\n"
                + "namespace Mine { public enum LogLevel { Critical = 0, Error = 1, Information = 2 } }\n"
                + "namespace App\n{\n"
                + "    public sealed class C\n    {\n"
                + "        private readonly Microsoft.Extensions.Logging.ILogger _logger = new Microsoft.Extensions.Logging.Logger();\n"
                + "        public int M(object? o) { if (o == null) { _logger.Log(" + level + ", \"none\"); return 0; } return 1; }\n"
                + "    }\n}\n";
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue), source).ConfigureAwait(true);
            return narrowings.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start).First().Diagnostic.Properties[DiagnosticProperties.SiteTrace] ?? string.Empty;
        }

        [Theory]
        [InlineData("Trace", "logs")]
        [InlineData("Debug", "logs")]
        [InlineData("None", "none")]
        public async Task EveryLevelButNoneLeavesARecordAsync(string level, string expected) =>
            Assert.Equal(expected, await TraceAsync("Microsoft.Extensions.Logging.LogLevel", "Microsoft.Extensions.Logging.LogLevel." + level).ConfigureAwait(true));

        [Theory]
        [InlineData("_logger.LogDebug(\"none\")", "logs")]
        [InlineData("_logger.LogTrace(\"none\")", "logs")]
        [InlineData("Debugged()", "logs")]
        [InlineData("Silenced()", "none")]
        // Switched off in code: a literal, a constant, in the branch or in the helper it calls.
        [InlineData("if (false) { _logger.LogDebug(\"none\"); }", "none")]
        [InlineData("if (Off) { _logger.LogDebug(\"none\"); }", "none")]
        [InlineData("Muted()", "none")]
        public async Task ALogCallIsATraceUnlessTheCodeOrNoLevelRulesItOutAsync(string statement, string expected)
        {
            var source = "namespace Microsoft.Extensions.Logging { public enum LogLevel { Trace = 0, Debug = 1, Information = 2, Warning = 3, Error = 4, Critical = 5, None = 6 }\n"
                + "    public interface ILogger { }\n"
                + "    public static class LoggerExtensions { public static void LogDebug(this ILogger l, string m) { } public static void LogTrace(this ILogger l, string m) { } }\n"
                + "    public sealed class LoggerMessageAttribute : System.Attribute { public LogLevel Level { get; set; } } }\n"
                + "namespace App { using Microsoft.Extensions.Logging;\n"
                + "    public sealed class Logger : ILogger { }\n"
                + "    public sealed class C\n    {\n"
                + "        private const bool Off = false;\n"
                + "        private readonly ILogger _logger = new Logger();\n"
                + "        [LoggerMessage(Level = LogLevel.Debug)] private static void Debugged() { }\n"
                + "        [LoggerMessage(Level = LogLevel.None)] private static void Silenced() { }\n"
                + "        private void Muted() { if (Off) { _logger.LogDebug(\"none\"); } }\n"
                + "        public int M(object? o) { if (o == null) { " + statement + "; return 0; } return 1; }\n"
                + "    }\n}\n";
            var narrowings = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(narrowings.Enqueue), source).ConfigureAwait(true);
            Assert.Equal(expected, narrowings.OrderBy(site => site.Diagnostic.Location.SourceSpan.Start).Last().Diagnostic.Properties[DiagnosticProperties.SiteTrace]);
        }

        [Fact]
        public async Task AWarningLevelOfTheLoggingEnumIsALogAsync() =>
            Assert.Equal("logs", await TraceAsync("Microsoft.Extensions.Logging.LogLevel", "Microsoft.Extensions.Logging.LogLevel.Warning").ConfigureAwait(true));

        [Fact]
        public async Task AUserEnumCalledLogLevelWhoseZeroIsTheMostSevereIsStillALogAsync() =>
            Assert.Equal("logs", await TraceAsync("Mine.LogLevel", "Mine.LogLevel.Critical").ConfigureAwait(true));
    }
}
