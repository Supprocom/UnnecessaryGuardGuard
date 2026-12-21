using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A log call below Information leaves no record, but only for Microsoft.Extensions.Logging.LogLevel, resolved as a symbol from the compilation. A user enum that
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

        [Fact]
        public async Task ADebugLevelOfTheLoggingEnumLeavesNoRecordAsync() =>
            Assert.Equal("none", await TraceAsync("Microsoft.Extensions.Logging.LogLevel", "Microsoft.Extensions.Logging.LogLevel.Debug").ConfigureAwait(true));

        [Fact]
        public async Task AWarningLevelOfTheLoggingEnumIsALogAsync() =>
            Assert.Equal("logs", await TraceAsync("Microsoft.Extensions.Logging.LogLevel", "Microsoft.Extensions.Logging.LogLevel.Warning").ConfigureAwait(true));

        [Fact]
        public async Task AUserEnumCalledLogLevelWhoseZeroIsTheMostSevereIsStillALogAsync() =>
            Assert.Equal("logs", await TraceAsync("Mine.LogLevel", "Mine.LogLevel.Critical").ConfigureAwait(true));
    }
}
