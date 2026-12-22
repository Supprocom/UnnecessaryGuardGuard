using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A method the code base names in ugg_logger_methods is a trace; one it doesn't name, or names by a wrong ID, is not.</summary>
    public sealed class DeclaredLoggerTests
    {
        private const string Library =
            "namespace Logging { public static class Log { public static void Warn(string message) { } public static void Warn(int code) { } public static void Write<T>(T value) { } }\n"
            + "public static class Audit { public static void Warn(string message) { } } }";

        private static string Skip(string call) =>
            "public void M(string[] rows) { foreach (var row in rows) { if (row.Length == 0) { " + call + " continue; } Use(); } }\n";

        [Theory]
        [InlineData("M:Logging.Log.Warn(System.String)", "Logging.Log.Warn(\"skip\");")]
        [InlineData("M:Logging.Log.Warn(System.Int32)|M:Logging.Log.Warn(System.String)", "Logging.Log.Warn(\"skip\");")]
        [InlineData("M:Logging.Log.Write``1(``0)", "Logging.Log.Write(1);")]
        public async Task ACallToANamedLoggerIsATraceAsync(string setting, string call)
        {
            var reported = await RunAsync(setting, call).ConfigureAwait(true);

            Assert.DoesNotContain(reported, d => DiagnosticIds.IsNarrowing(d.Id) || string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("M:Logging.Log.Warn(System.Int32)")]
        [InlineData("M:Logging.Audit.Warn(System.String)")]
        public async Task AnotherOverloadOrTypeNamedLeavesTheCallAsItWasAsync(string setting)
        {
            var all = await RunAsync(setting, "Logging.Log.Warn(\"skip\");").ConfigureAwait(true);
            var reported = Assert.Single(all, d => DiagnosticIds.IsNarrowing(d.Id));
            Assert.Equal("UGG3105", reported.Id);
            Assert.Equal(DiagnosticSeverity.Info, reported.Severity);
        }

        [Theory]
        [InlineData("M:Logging.Log.Warm(System.String)")]
        [InlineData("T:Logging.Log")]
        [InlineData("Logging.Log.Warn")]
        public async Task AnEntryThatNamesNoMethodIsUgg9007Async(string setting)
        {
            var reported = await RunAsync(setting, "Logging.Log.Warn(\"skip\");").ConfigureAwait(true);

            var rejected = Assert.Single(reported, d => string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
            Assert.Contains("'ugg_logger_methods' names '" + setting + "', which is not the documentation ID of a method", rejected.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.Contains(reported, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        // A configuration shared between projects names loggers that some of them don't reference.
        [Fact]
        public async Task AnEntryWhoseTypeIsNotHereSaysNothingAsync()
        {
            var reported = await RunAsync("M:Serilog.Log.Warning(System.String)", "Logging.Log.Warn(\"skip\");").ConfigureAwait(true);

            Assert.DoesNotContain(reported, d => string.Equals(d.Id, "UGG9007", StringComparison.Ordinal));
            Assert.Contains(reported, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ANamedMethodOfTheCodeBaseIsATraceWhateverItsBodyDoesAsync()
        {
            var members = "private static void Record(string message) { }\n" + Skip("Record(\"skip\");");
            var options = new HarnessOptions { AnalyzerConfig = "ugg_logger_methods = M:C.Record(System.String)" };

            Assert.Empty(await GuardDiagnosticsAsync(members, options).ConfigureAwait(true));
            Assert.Single(await GuardDiagnosticsAsync(members).ConfigureAwait(true));
        }

        // Every diagnostic, UGG9007 among them.
        private static Task<ImmutableArray<Diagnostic>> RunAsync(string setting, string call)
        {
            var options = new HarnessOptions
            {
                AnalyzerConfig = "ugg_logger_methods = " + setting,
                ExtraReferences = new List<MetadataReference> { LibraryReference() },
            };
            return AnalyzerHarness.RunAsync(options, null, Wrap(Skip(call)));
        }

        private static PortableExecutableReference LibraryReference()
        {
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = "LoggingLibrary" }, Library);
            using var stream = new MemoryStream();
            var emitted = compilation.Emit(stream);
            Assert.True(emitted.Success);
            return MetadataReference.CreateFromImage(stream.ToArray());
        }
    }
}
