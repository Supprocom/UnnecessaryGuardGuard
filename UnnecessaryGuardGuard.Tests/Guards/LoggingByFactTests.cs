using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A call is logging by what it does, not by its name: a known logging API, or a callee with source that reaches one. A call into a library without source that looks like logging is an unproven trace.</summary>
    public sealed class LoggingByFactTests
    {
        private const string Skip = "public void M(string[] rows) { foreach (var row in rows) { if (row.Length == 0) { CALL continue; } Use(); } }\n";

        private const string KnownApi =
            "}\nnamespace Microsoft.Extensions.Logging { public interface ILogger { } public static class LoggerExtensions { public static void LogWarning(this ILogger logger, string message) { } } }\n"
            + "public class Unused\n{\n";

        private static string Member(string call) => Skip.Replace("CALL", call, System.StringComparison.Ordinal);

        [Theory]
        [InlineData("LogGamma(1.0);")]
        [InlineData("LogOnce(\"x\");")]
        [InlineData("Math.Log(2);")]
        public async Task ACallWithSourceThatReachesNoSinkIsNoTraceAsync(string call)
        {
            var members =
                "private static double LogGamma(double x) => x * 2;\n"
                + "private static void LogOnce(string m) { var n = m.Length; }\n"
                + Member(call);
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", reported.Id);
        }

        [Fact]
        public async Task ACallWithSourceThatReachesAConsoleWriteIsATraceAsync()
        {
            var members =
                "private static void Warn(string m) { Console.Error.WriteLine(m); }\n"
                + "private static void WarnTwice(string m) { Warn(m); }\n"
                + Member("WarnTwice(\"x\");");
            Assert.Empty(await GuardDiagnosticsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("Console.Error.WriteLine(\"skip\");")]
        [InlineData("Console.WriteLine(\"skip\");")]
        public async Task AConsoleWriteIsATraceAsync(string call) =>
            Assert.Empty(await GuardDiagnosticsAsync(Member(call)).ConfigureAwait(true));

        [Fact]
        public async Task AKnownLoggerCallIsATraceAsync()
        {
            var members = "private readonly Microsoft.Extensions.Logging.ILogger _logger = null!;\n" + Member("Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(_logger, \"skip\");") + KnownApi;
            Assert.Empty(await GuardDiagnosticsAsync(members).ConfigureAwait(true));
        }

        [Fact]
        public async Task ACallIntoALibraryWithoutSourceThatLooksLikeLoggingIsAnUnprovenTraceAsync()
        {
            var options = new HarnessOptions { ExtraReferences = new List<MetadataReference> { LibraryReference("namespace Logging { public static class Log { public static void Warn(string message) { } } }") } };
            var diagnostics = await GuardDiagnosticsAsync(Member("Logging.Log.Warn(\"skip\");"), options).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", reported.Id);
            Assert.Equal(DiagnosticSeverity.Info, reported.Severity);
        }

        private static PortableExecutableReference LibraryReference(string source)
        {
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = "LoggingLibrary" }, source);
            using var stream = new MemoryStream();
            var emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("; ", emitted.Diagnostics.Select(d => d.ToString())));
            return MetadataReference.CreateFromImage(stream.ToArray());
        }
    }
}
