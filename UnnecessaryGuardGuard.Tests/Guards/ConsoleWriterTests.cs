using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A write through a TextWriter that is always the console is a trace.</summary>
    public sealed class ConsoleWriterTests
    {
        private static async Task<bool> SkipIsReportedAsync(string members)
        {
            var source = "using System;\nusing System.IO;\npublic static class C\n{\nprivate static void Use() { }\n" + members + "\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
        }

        private const string Skip = "private static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(); }\n";

        [Theory]
        // Every caller passes the console.
        [InlineData(Skip + "public static void Main1() { Run(Console.Error, 1); Run(Console.Out, 2); }")]
        // Passed through another method.
        [InlineData(Skip + "private static void Middle(TextWriter writer) => Run(writer, 1); public static void Main1() => Middle(Console.Out);")]
        // A conditional call.
        [InlineData("private static void Run(TextWriter error, int x) { if (x < 0) { error?.WriteLine(x); return; } Use(); }\npublic static void Main1() => Run(Console.Error, 1);")]
        // A field whose every value is the console.
        [InlineData("private static TextWriter _log = Console.Out; public static void UseError() => _log = Console.Error; public static void Run(int x) { if (x < 0) { _log.WriteLine(x); return; } Use(); }")]
        public async Task AWriterThatIsAlwaysTheConsoleIsATraceAsync(string members) =>
            Assert.False(await SkipIsReportedAsync(members).ConfigureAwait(true));

        [Theory]
        // One caller passes another writer.
        [InlineData(Skip + "public static void Main1() { Run(Console.Error, 1); Run(new StringWriter(), 2); }")]
        // A caller UGG does not see may pass anything.
        [InlineData("public static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(); }\npublic static void Main1() => Run(Console.Error, 1);")]
        // The parameter is given another writer inside the method.
        [InlineData("private static void Run(TextWriter error, int x) { if (x > 9) error = new StringWriter(); if (x < 0) { error.WriteLine(x); return; } Use(); }\npublic static void Main1() => Run(Console.Error, 1);")]
        // The field is sometimes a file.
        [InlineData("private static TextWriter _log = Console.Out; public static void ToFile(string path) => _log = new StreamWriter(path); public static void Run(int x) { if (x < 0) { _log.WriteLine(x); return; } Use(); }")]
        // Nothing is known of a writer built here.
        [InlineData("public static void Run(int x) { var text = new StringWriter(); if (x < 0) { text.WriteLine(x); return; } Use(); }")]
        public async Task AWriterThatMayBeSomethingElseIsNoTraceAsync(string members) =>
            Assert.True(await SkipIsReportedAsync(members).ConfigureAwait(true));
    }
}
