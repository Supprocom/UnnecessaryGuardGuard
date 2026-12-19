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

        [Theory]
        [InlineData("private static void Warn(bool x) { if (x) { Console.Error.WriteLine(\"w\"); } }\n", "Warn(true);")]
        [InlineData("private static void Warn(bool x) { if (x) { return; } Console.Error.WriteLine(\"w\"); }\n", "Warn(true);")]
        public async Task ACalleeThatWritesOnSomePathsOnlyIsAnUnprovenTraceAsync(string callee, string call)
        {
            var diagnostics = await GuardDiagnosticsAsync(callee + Member(call)).ConfigureAwait(true);
            // The callee may hold a guard of its own (an early return), which is a site of its own: the one at the call is the one named.
            var reported = Assert.Single(diagnostics, d => d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("which logs only on some paths", System.StringComparison.Ordinal));
            Assert.Equal("UGG3105", reported.Id);
            Assert.Equal(DiagnosticSeverity.Info, reported.Severity);
        }

        [Fact]
        public async Task TheInfoOfACalleeThatLogsOnSomePathsOnlySaysSoAsync()
        {
            const string Callee = "private static void Warn(bool x) { if (x) { Console.Error.WriteLine(\"w\"); } }\n";
            var diagnostics = await GuardDiagnosticsAsync(Callee + Member("Warn(true);")).ConfigureAwait(true);
            var message = Assert.Single(diagnostics).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("UGG can't tell whether this check leaves a record, because the failure goes to C.Warn, which logs only on some paths [draft text].", message, System.StringComparison.Ordinal);
            Assert.DoesNotContain("the count is passed", message, System.StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("private static void Warn(bool x) { Console.Error.WriteLine(\"w\"); }\n")]
        [InlineData("private static void Warn(bool x) { if (x) { Console.Error.WriteLine(\"a\"); } else { Console.Error.WriteLine(\"b\"); } }\n")]
        [InlineData("private static void Warn(bool x) { if (x) { throw new InvalidOperationException(); } Console.Error.WriteLine(\"w\"); }\n")]
        public async Task ACalleeThatWritesOnEveryPathIsATraceAsync(string callee) =>
            Assert.Empty(await GuardDiagnosticsAsync(callee + Member("Warn(true);")).ConfigureAwait(true));

        [Fact]
        public async Task TheListingShowsTheChainFromTheCalleeToTheConsoleWriteAsync()
        {
            const string Members =
                "private static void Warn(string m)\n{\n    Console.Error.WriteLine(m);\n}\n"
                + "private static void WarnTwice(string m)\n{\n    Warn(m);\n}\n"
                + "public void M(string[] rows) { foreach (var row in rows) { if (row.Length == 0) { WarnTwice(\"x\"); continue; } Use(); } }\n";
            var sites = await SitesAsync(Members).ConfigureAwait(true);
            var site = Assert.Single(sites);
            Assert.Equal("trace:logs", site.Rule);
            var source = Wrap(Members).Split('\n');
            int LineOf(string text) => System.Array.FindIndex(source, line => line.Contains(text, System.StringComparison.Ordinal)) + 1;
            var hops = site.Chain.Split(" > ", System.StringSplitOptions.None);
            Assert.Equal(3, hops.Length);
            Assert.EndsWith(":" + LineOf("private static void WarnTwice").ToString(System.Globalization.CultureInfo.InvariantCulture), hops[0], System.StringComparison.Ordinal);
            Assert.EndsWith(":" + LineOf("private static void Warn(string m)").ToString(System.Globalization.CultureInfo.InvariantCulture), hops[1], System.StringComparison.Ordinal);
            Assert.EndsWith(":" + LineOf("Console.Error.WriteLine(m)").ToString(System.Globalization.CultureInfo.InvariantCulture), hops[2], System.StringComparison.Ordinal);
        }

        private static string Chain(int hops)
        {
            var text = new System.Text.StringBuilder();
            for (var i = 1; i < hops; i++)
            {
                text.Append(System.Globalization.CultureInfo.InvariantCulture, $"private static void H{i}() {{ H{i + 1}(); }}\n");
            }

            text.Append(System.Globalization.CultureInfo.InvariantCulture, $"private static void H{hops}() {{ Console.Error.WriteLine(\"w\"); }}\n");
            return text.ToString();
        }

        [Fact]
        public async Task TheCalleeDepthIsTheConfiguredCrossMethodDepthAsync()
        {
            var source = Wrap(Chain(3) + Member("H1();"));

            var atDefault = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Empty(atDefault.Where(d => DiagnosticIds.IsNarrowing(d.Id)));

            var cut = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults with { CrossMethodDepth = 1 }), source).ConfigureAwait(true);
            Assert.Equal("UGG3105", Assert.Single(cut.Where(d => DiagnosticIds.IsNarrowing(d.Id))).Id);
        }

        [Fact]
        public async Task AChainCutShortAtOneCallIsNotKeptAndSoDoesNotChangeAnotherCallThatReachesTheSinkAsync()
        {
            // H1 reaches the console write only at depth 9, past the default cap of 8: not a trace. H5 reaches it at depth 5: a trace. The
            // walk from H1 comes first and passes through H5; what it left behind must not turn the call to H5 into a miss.
            var members = Chain(9) + Member("H1();") + Member("H5();").Replace("void M(", "void N(", System.StringComparison.Ordinal);
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", reported.Id);
            var lines = Wrap(members).Split('\n');
            int LineOf(string text) => System.Array.FindIndex(lines, line => line.Contains(text, System.StringComparison.Ordinal));
            var line = reported.Location.GetLineSpan().StartLinePosition.Line;
            Assert.InRange(line, LineOf("public void M("), LineOf("public void N(") - 1);
        }

        [Fact]
        public async Task TheOrderTheCallsAreFollowedInDoesNotChangeWhatEachOneReachesAsync()
        {
            // The same two calls as above, the near one first: its walk keeps what it found below H5, and the walk from H1 then reaches H5 at
            // depth 4, where the cap of 8 leaves no room for the four levels below it. The answer for H1 must be the same.
            var members = Chain(9) + Member("H5();").Replace("void M(", "void N(", System.StringComparison.Ordinal) + Member("H1();");
            var diagnostics = await GuardDiagnosticsAsync(members).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", reported.Id);
            var lines = Wrap(members).Split('\n');
            int LineOf(string text) => System.Array.FindIndex(lines, line => line.Contains(text, System.StringComparison.Ordinal));
            Assert.Equal(LineOf("public void M("), reported.Location.GetLineSpan().StartLinePosition.Line);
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
