using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A throw helper whose condition the call implies is a trace only where the call is compiled.</summary>
    public sealed class CompiledOutThrowTests
    {
        [Theory]
        [InlineData("", true)]
        [InlineData("#define DEBUG\n", false)]
        public async Task AnImpliedThrowOfAConditionalHelperTracesOnlyWhereItIsCompiledAsync(string directives, bool reported)
        {
            string source = directives + "using System;\npublic static class C\n{\n"
                + "    [System.Diagnostics.Conditional(\"DEBUG\")] static void Check(int value) { if (value < 0) { throw new InvalidOperationException(); } }\n"
                + "    static void Use() { }\n"
                + "    public static void M(int x) { if (x < 0) { Check(x); return; } Use(); }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id.StartsWith("UGG31", StringComparison.Ordinal)));
        }
    }
}
