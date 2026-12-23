using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// An exception a catch turns into a return, and that reaches nothing, is lost: a Warning. Where it, or something read from it, is
    /// stored, returned or passed on, or the handler or its filter leaves a trace, it is not.
    /// </summary>
    public sealed class CatchReturnTests
    {
        private const string Members = "public static object? Last; public static int Count; "
            + "static void Keep(Exception x) { Last = x; } static bool Log(Exception x) { Console.Error.WriteLine(x); return true; } "
            + "static IDisposable Scope(Exception x) { Last = x; return new System.IO.MemoryStream(); } ";

        private const string OutHead = "bool M(string s, out string? r)";

        private const string OutTried = "r = int.Parse(s).ToString(); return true;";

        private const string CountHead = "string? M(string s, out int n)";

        private const string CountTried = "n = 1; return int.Parse(s).ToString();";

        private const string Head = "string? M(string s)";

        private const string Tried = "return int.Parse(s).ToString();";

        // More than one statement.
        [Theory]
        [InlineData(OutHead, OutTried, "", "{ r = null; return false; }")]
        [InlineData(OutHead, OutTried, " when (s.Length > 0)", "{ r = null; return false; }")]
        [InlineData(CountHead, CountTried, "", "{ n = 0; return null; }")]
        [InlineData(CountHead, CountTried, " when (s.Length > 0)", "{ n = 0; return null; }")]
        // One return of a value that is not fixed and has nothing of the exception.
        [InlineData("string? M(string s, string? fallback)", Tried, "", "{ return fallback; }")]
        [InlineData("string? M(string s, string? fallback)", Tried, " when (s.Length > 0)", "{ return fallback; }")]
        [InlineData("int M(string s)", "return int.Parse(s);", "", "{ return s.Length; }")]
        [InlineData("int M(string s)", "return int.Parse(s);", " when (s.Length > 0)", "{ return s.Length; }")]
        [InlineData("object M(string s)", "return int.Parse(s);", "", "{ return new object(); }")]
        [InlineData("object M(string s)", "return int.Parse(s);", " when (s.Length > 0)", "{ return new object(); }")]
        // A discard records nothing.
        [InlineData(Head, Tried, "", "{ _ = e; return null; }")]
        // Some path loses it, however the others end.
        [InlineData(Head, Tried, "", "{ if (s.Length > 0) { throw; } return null; }")]
        [InlineData(Head, Tried, "", "{ if (s.Length > 0) { Last = e; } return null; }")]
        [InlineData(Head, Tried, "", "{ if (s.Length > 0) { Log(e); } return null; }")]
        [InlineData(Head, Tried, "", "{ System.Action rethrow = () => throw e; return null; }")]
        // A lambda's return is not the handler's: this one falls through to a return that reads nothing it wrote.
        [InlineData(Head, Tried, "", "{ Count = 0; } return null;")]
        [InlineData(Head, Tried, " when (s.Length > 0)", "{ Count = 0; } return null;")]
        public async Task ACatchThatLosesTheExceptionIsAWarningAsync(string signature, string tried, string filter, string handler) =>
            Assert.True(await WarnedAsync(signature, tried, filter, handler).ConfigureAwait(true));

        [Theory]
        [InlineData("", "{ Last = e; return null; }")]
        [InlineData("", "{ Last = e.Message; return null; }")]
        [InlineData("", "{ return e.Message; }")]
        [InlineData("", "{ Keep(e); return null; }")]
        [InlineData("", "{ Console.Error.WriteLine(\"bad\"); Count = 0; return null; }")]
        [InlineData("", "{ Count = 0; Console.Error.WriteLine(\"bad\"); return null; }")]
        [InlineData("", "{ Count = 0; throw; }")]
        [InlineData("", "{ if (s.Length > 0) { throw; } Log(e); return null; }")]
        [InlineData("", "{ if (s.Length > 0) { Last = e; } else { Log(e); } return null; }")]
        [InlineData("", "{ if (s.Length > 0) { Log(e); return null; } Log(e); return null; }")]
        [InlineData(" when (Log(e))", "{ return null; }")]
        [InlineData(" when (Log(e))", "{ Count = 0; return null; }")]
        [InlineData("", "{ do { Log(e); } while (s.Length > Count); return null; }")]
        [InlineData("", "{ foreach (var inner in e.Data.Keys) { Keep(new Exception(inner.ToString())); } return null; }")]
        [InlineData("", "{ using (Scope(e)) { } return null; }")]
        [InlineData("", "{ lock (Scope(e)) { } return null; }")]
        // What the handler writes is read by the return, or the return is not the next statement: not the narrow form.
        [InlineData("", "{ Count = 0; } return Count > 0 ? s : null;")]
        [InlineData("", "{ Count = 0; } Count++; return null;")]
        [InlineData("", "{ Count = 0; Count.ToString(); } return null;")]
        public async Task ACatchThatRecordsTheExceptionIsNoWarningAsync(string filter, string handler) =>
            Assert.False(await WarnedAsync(Head, Tried, filter, handler).ConfigureAwait(true));

        // What the caller sees, set to something else than a default, answers the caller; set to a default it tells nothing.
        [Theory]
        [InlineData("out string? r", "", "r = \"not found\";", "r = null;")]
        [InlineData("", "public static bool Failed { get; set; } ", "Failed = true;", "Failed = false;")]
        [InlineData("", "private static string? _why; public static string? Why() => _why; ", "_why = \"not found\";", "_why = \"\";")]
        public async Task ACatchThatTellsTheCallerIsNoWarningAsync(string parameter, string members, string answer, string nothing)
        {
            var signature = "bool M(string s" + (parameter.Length == 0 ? "" : ", " + parameter) + ")";
            var tried = (parameter.Length == 0 ? "" : "r = s; ") + "return int.Parse(s) > 0;";
            Assert.False(await WarnedWithAsync(signature, members + "public static ", tried, "{ " + answer + " return false; }").ConfigureAwait(true));
            Assert.True(await WarnedWithAsync(signature, members + "public static ", tried, "{ " + nothing + " return false; }").ConfigureAwait(true));
        }

        private static async Task<bool> WarnedWithAsync(string signature, string before, string tried, string handler)
        {
            string source = "#nullable enable\nusing System;\npublic static class C { " + before + signature + " { try { " + tried
                + " } catch (FormatException) " + handler + " } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id.StartsWith("UGG31", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }

        [Fact]
        public async Task ALoopOverWhatTheExceptionHoldsRecordsItAsync() =>
            Assert.False(await WarnedAsync(Head, Tried, "", "{ foreach (var inner in e.InnerExceptions) { Log(inner); } return null; }", "AggregateException").ConfigureAwait(true));

        private static async Task<bool> WarnedAsync(string signature, string tried, string filter, string handler, string caught = "FormatException")
        {
            string source = "#nullable enable\nusing System;\npublic static class C { " + Members + "public static " + signature + " { try { " + tried
                + " } catch (" + caught + " e)" + filter + " " + handler + " } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id.StartsWith("UGG31", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }
    }
}
