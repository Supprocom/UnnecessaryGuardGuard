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
        [InlineData(Skip + "public static void Main1(int x, int y) { Run(Console.Error, x); Run(Console.Out, y); }")]
        // Passed through another method.
        [InlineData(Skip + "private static void Middle(TextWriter writer, int x) => Run(writer, x); public static void Main1(int x) => Middle(Console.Out, x);")]
        // A conditional call.
        [InlineData("private static void Run(TextWriter error, int x) { if (x < 0) { error?.WriteLine(x); return; } Use(); }\npublic static void Main1(int x) => Run(Console.Error, x);")]
        // A field whose every value is the console.
        [InlineData("private static TextWriter _log = Console.Out; public static void UseError() => _log = Console.Error; public static void Run(int x) { if (x < 0) { _log.WriteLine(x); return; } Use(); }")]
        public async Task AWriterThatIsAlwaysTheConsoleIsATraceAsync(string members) =>
            Assert.False(await SkipIsReportedAsync(members).ConfigureAwait(true));

        [Theory]
        // One caller passes another writer.
        [InlineData(Skip + "public static void Main1(int x, int y) { Run(Console.Error, x); Run(new StringWriter(), y); }")]
        // A caller UGG does not see may pass anything.
        [InlineData("public static void Run(TextWriter error, int x) { if (x < 0) { error.WriteLine(x); return; } Use(); }\npublic static void Main1() => Run(Console.Error, 1);")]
        // The parameter is given another writer inside the method.
        [InlineData("private static void Run(TextWriter error, int x) { if (x > 9) error = new StringWriter(); if (x < 0) { error.WriteLine(x); return; } Use(); }\npublic static void Main1(int x) => Run(Console.Error, x);")]
        // The field is sometimes a file.
        [InlineData("private static TextWriter _log = Console.Out; public static void ToFile(string path) => _log = new StreamWriter(path); public static void Run(int x) { if (x < 0) { _log.WriteLine(x); return; } Use(); }")]
        // Nothing is known of a writer built here.
        [InlineData("public static void Run(int x) { var text = new StringWriter(); if (x < 0) { text.WriteLine(x); return; } Use(); }")]
        // A record's positional property holds what the constructor was given: here a file.
        [InlineData("private sealed record Sink(TextWriter? W); private static readonly Sink Held = new Sink(new StreamWriter(\"log\")); public static void Run(int x) { if (x < 0) { (Held.W ?? Console.Out).WriteLine(x); return; } Use(); }")]
        // A write inside a nested deconstruction.
        [InlineData("private static TextWriter _log = Console.Out; public static void Change(string path) { int a; int b; ((_log, a), b) = ((new StreamWriter(path), 1), 2); } public static void Run(int x) { if (x < 0) { _log.WriteLine(x); return; } Use(); }")]
        // Only ever the console, but null until then: nothing is printed behind `?.`.
        [InlineData("private static TextWriter? _log; public static void On() => _log = Console.Out; public static void Run(int x) { if (x < 0) { _log?.WriteLine(x); return; } Use(); }")]
        // A setter written with `field` stores another writer than the one assigned.
        [InlineData("private static TextWriter Log { get; set => field = new StringWriter(); } = Console.Out; public static void Reset() => Log = Console.Error; public static void Run(int x) { if (x < 0) { Log.WriteLine(x); return; } Use(); }")]
        // A write through an interface the property implements.
        [InlineData("private interface ISink { TextWriter W { get; set; } } private sealed class Sink : ISink { public TextWriter W { get; set; } = Console.Out; } private static readonly Sink Held = new Sink(); public static void ToFile(string path) => ((ISink)Held).W = new StreamWriter(path); public static void Run(int x) { if (x < 0) { Held.W.WriteLine(x); return; } Use(); }")]
        // A primary constructor's parameter written in another part of the type.
        [InlineData("private sealed partial class Sink(TextWriter w) { public void Run(int x) { if (x < 0) { w.WriteLine(x); return; } Use(); } } private sealed partial class Sink { public void Retarget() => w = new StringWriter(); } public static void Main1(int x) { var sink = new Sink(Console.Out); sink.Retarget(); sink.Run(x); }")]
        public async Task AWriterThatMayBeSomethingElseIsNoTraceAsync(string members) =>
            Assert.True(await SkipIsReportedAsync(members).ConfigureAwait(true));
    }
}
