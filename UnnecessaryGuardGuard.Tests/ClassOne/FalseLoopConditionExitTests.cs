using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A break after which the loop's condition is false anyway is reported; each twin fails the fact by one detail.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class FalseLoopConditionExitTests
    {
        private const string Walk = """
            public void M(string start, string root, bool ignoreCase)
            {
                var comparison = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;
                string? dir = start;
                while (Inside(dir, root, comparison))
                {
                    Visit(dir!);
                    if (string.Equals(dir, root, comparison)) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private static bool Inside(string? path, string root, System.StringComparison comparison)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (string.Equals(path, root, comparison)) return true;
                return path.Length > root.Length && path.StartsWith(root, comparison);
            }
            private static void Visit(string s) { }
            """;

        [Fact]
        public async Task ABreakTheConditionWouldMakeAnywayIsReportedAsync() => Assert.True(await ReportsAsync(Walk).ConfigureAwait(true));

        // One detail each: a culture's equality, a step that need not shorten, a value read after the loop, a condition that holds
        // for a shorter string, a step with an effect, an enclosing loop that reads the value again.
        [Theory]
        [InlineData("System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal", "System.StringComparison.OrdinalIgnoreCase : System.StringComparison.InvariantCulture")]
        [InlineData("dir = System.IO.Path.GetDirectoryName(dir);", "dir = System.IO.Path.GetFullPath(dir + \"/..\");")]
        [InlineData("dir = System.IO.Path.GetDirectoryName(dir);\n    }", "dir = System.IO.Path.GetDirectoryName(dir);\n    }\n    Visit(dir!);")]
        [InlineData("return path.Length > root.Length && path.StartsWith(root, comparison);", "return path.Length < root.Length || path.StartsWith(root, comparison);")]
        [InlineData("dir = System.IO.Path.GetDirectoryName(dir);", "Visit(dir!); dir = System.IO.Path.GetDirectoryName(dir);")]
        [InlineData("string? dir = start;\n    while (Inside(dir, root, comparison))", "string? dir = start;\n    for (var k = 0; k < 2; k++)\n    while (Inside(dir, root, comparison))")]
        public async Task ABreakThatDecidesSomethingIsKeptAsync(string from, string to)
        {
            var changed = Walk.ReplaceLineEndings("\n").Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Walk.ReplaceLineEndings("\n"), changed, StringComparer.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        private static async Task<bool> ReportsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }
    }
}
