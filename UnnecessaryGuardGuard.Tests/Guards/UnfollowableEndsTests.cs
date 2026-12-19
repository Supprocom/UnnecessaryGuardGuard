using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// An end the follower can't see past leaves a drop unproven: the row is an Info worded "consider", not a Warning. One case per end, each on a
    /// parameter-rooted <c>??</c> (a Warning on a plain drop).
    /// </summary>
    public sealed class UnfollowableEndsTests
    {
        private const string Types =
            "public interface IRecorder { void Put(string value); }\n"
            + "public string? Shown;\n";

        [Theory]
        [InlineData("a call with no body", "public bool M(string? p) { return string.IsNullOrWhiteSpace(p ?? \"none\"); }", "stopped at String.IsNullOrWhiteSpace (no source)")]
        [InlineData("an interface member", "public void M(IRecorder recorder, string? p) { recorder.Put(p ?? \"none\"); }", "interface or virtual")]
        [InlineData("a member visible outside the assembly", "public void M(string? p) { Shown = p ?? \"none\"; }", "member visible outside the assembly")]
        [InlineData("the left operand passed into an end", "public bool M(string? p) { var x = p ?? \"none\"; Use(); return string.IsNullOrWhiteSpace(p); }", "passed-on-unfollowable")]
        public async Task AnEndTheFollowerCannotSeePastIsAnInfoAsync(string end, string member, string expectedText)
        {
            Assert.NotEmpty(end);
            var diagnostics = await GuardDiagnosticsAsync(Types + member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
            Assert.Contains("Consider", found.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.Contains(expectedText, found.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }

        // A drop on one path proves nothing while another path ends where the follower can't see past: that end may carry the value on (CC-0292).
        [Theory]
        [InlineData("a helper that never reads it and a call with no body", "private static void Drop(string v) { }\npublic bool M(string? p) { var v = p ?? \"none\"; Drop(v); return string.IsNullOrWhiteSpace(v); }", DiagnosticSeverity.Info)]
        [InlineData("a helper that never reads it and an interface member", "private static void Drop(string v) { }\npublic void M(IRecorder recorder, string? p) { var v = p ?? \"none\"; Drop(v); recorder.Put(v); }", DiagnosticSeverity.Info)]
        [InlineData("every path drops", "private static void Drop(string v) { }\npublic void M(string? p) { var v = p ?? \"none\"; Drop(v); Drop(v); }", DiagnosticSeverity.Warning)]
        public async Task ADropOnOnePathIsNoProofWhileAnotherPathEndsUnseenAsync(string paths, string member, DiagnosticSeverity expected)
        {
            Assert.NotEmpty(paths);
            var diagnostics = await GuardDiagnosticsAsync(Types + member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(expected, found.Severity);
        }

        [Fact]
        public async Task AnEndPastTheDepthCapNamesTheCapAndItsSettingAsync()
        {
            var chain = string.Concat(Enumerable.Range(1, 11).Select(i => "private static void H" + i + "(string v) { H" + (i + 1) + "(v); }\n")) + "private static void H12(string v) { Console.WriteLine(v); }\n";
            var diagnostics = await GuardDiagnosticsAsync(chain + "public void M(string? p) { H1(p ?? \"none\"); }").ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
            Assert.Contains("the cross-method depth cap was reached (setting ugg_limit_cross_method_depth = ", found.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnEndInAnotherAssemblyIsAnInfoAsync()
        {
            var options = HarnessOptions.Default;
            var library = AnalyzerHarness.Compile(options, "using System; namespace Lib { public static class Sink { public static void Put(string value) { Console.WriteLine(value); } } }");
            var main = AnalyzerHarness.Compile(options, "namespace App { public static class C { public static void M(string? p) { Lib.Sink.Put(p ?? \"none\"); } } }")
                .AddReferences(library.ToMetadataReference());
            var diagnostics = await AnalyzerHarness.RunOnAsync(main, options, new UggAnalyzer()).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
            Assert.Contains("declared in another assembly", found.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }

        // The ends Overwatch has not ruled on keep the verdict the code has without the follower: a Warning on a parameter-rooted ??.
        [Theory]
        [InlineData("an array element store", "public void M(string?[] slots, string? p) { slots[0] = p ?? \"none\"; }")]
        [InlineData("a tuple", "public (string, int) M(string? p) { return (p ?? \"none\", 1); }")]
        [InlineData("a lambda return", "public Func<string> M(string? p) { return () => p ?? \"none\"; }")]
        [InlineData("a return from a member visible outside the assembly", "public string M(string? p) { return p ?? \"none\"; }")]
        public async Task AnEndNotRuledOnKeepsItsVerdictAsync(string end, string member)
        {
            Assert.NotEmpty(end);
            var diagnostics = await GuardDiagnosticsAsync(Types + member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, found.Severity);
            Assert.Contains("flow=exposed-unchanged", found.Properties["UggSiteFlow"], StringComparison.Ordinal);
        }
    }
}
