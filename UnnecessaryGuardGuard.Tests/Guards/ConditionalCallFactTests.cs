using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A [Conditional] call proves nothing, compiled or not: the check after it is needed where the call is left out.</summary>
    public sealed class ConditionalCallFactTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        [Theory]
        [InlineData("", "Require(s != null)", false)]
        [InlineData("#define DEBUG\\n", "Require(s != null)", false)]
        [InlineData("", "System.Diagnostics.Debug.Assert(s != null)", false)]
        [InlineData("#define DEBUG\\n", "System.Diagnostics.Debug.Assert(s != null)", false)]
        [InlineData("", "System.Diagnostics.Debug.Assert(s!.Length > 0)", false)]
        [InlineData("#define DEBUG\\n", "System.Diagnostics.Debug.Assert(s!.Length > 0)", false)]
        [InlineData("", "Ensure(s != null)", true)]
        public async Task ACheckAfterAConditionalCallIsNeeded(string directives, string call, bool unneeded)
        {
            string source = directives.Replace("\\n", "\n", StringComparison.Ordinal) + "#nullable enable\nusing System;\npublic static class C\n{\n"
                + "    [System.Diagnostics.Conditional(\"DEBUG\")] private static void Require(bool ok) { if (!ok) { throw new InvalidOperationException(); } }\n"
                + "    private static void Ensure(bool ok) { if (!ok) { throw new InvalidOperationException(); } }\n"
                + "    public static int M(string? s) { " + call + "; if (s is null) { return 0; } return s.Length; }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        // Only the method overridden carries the attribute: the override is left out with it, and its argument with that. A virtual method
        // carries no fact of its body to the caller, so the twin's fact is the dereference in the argument.
        [Theory]
        [InlineData("Require", false)]
        [InlineData("Ensure", true)]
        public async Task AnOverrideOfAConditionalMethodProvesNothingAsync(string method, bool unneeded)
        {
            const string Throws = "(bool ok) { if (!ok) { throw new InvalidOperationException(); } }\n";
            string source = "#nullable enable\nusing System;\n"
                + "public class A\n{\n    [System.Diagnostics.Conditional(\"DEBUG\")] protected virtual void Require" + Throws
                + "    protected virtual void Ensure" + Throws + "}\n"
                + "public class B : A\n{\n    protected override void Require" + Throws + "    protected override void Ensure" + Throws + "}\n"
                + "public sealed class C : B\n{\n    public int M(string? s) { base." + method + "(s!.Length > 0); if (s is null) { return 0; } return s.Length; }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
