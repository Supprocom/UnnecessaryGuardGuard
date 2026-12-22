using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>One case per further entry of the table of other analyzers' rules, on and off.</summary>
    public sealed class OtherRuleTests
    {
        private const string Argument = "#nullable enable\npublic class C\n{\n    public int M(string name)\n    {\n        if (name == null) { return 0; }\n        return name.Length;\n    }\n}\n"
            + "internal static class Caller { internal static int Use() => new C().M(\"a\"); }\n";

        private const string Default = "#nullable enable\ninternal static class C\n{\n    private static int M(int x)\n    {\n        switch (x)\n        {\n            case 1: return 1;\n            case 2: return 2;\n            default: return -1;\n        }\n    }\n\n"
            + "    internal static int Use() => M(1) + M(2);\n}\n";

        private static async Task<bool> CallsItUnnecessaryAsync(string source, string config)
        {
            var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default with { AnalyzerConfig = config }, null, source).ConfigureAwait(false);
            return found.Any(d => d.Id.StartsWith("UGG1", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData(Argument, "S3900", "SonarAnalyzer.CSharp")]
        [InlineData(Default, "IDE0010", "Microsoft.CodeAnalysis.CSharp.CodeStyle")]
        [InlineData(Default, "S131", "SonarAnalyzer.CSharp")]
        public async Task UggDefersToTheRuleOnlyWhereItIsOnAndLoadedAsync(string source, string rule, string assembly)
        {
            var on = "dotnet_diagnostic." + rule + ".severity = warning\n";
            var loaded = "build_property.UnnecessaryGuardGuardAnalyzers = " + assembly + "\n";

            Assert.False(await CallsItUnnecessaryAsync(source, on + loaded).ConfigureAwait(false));
            Assert.True(await CallsItUnnecessaryAsync(source, loaded).ConfigureAwait(false));
            Assert.True(await CallsItUnnecessaryAsync(source, on).ConfigureAwait(false));
        }
    }
}
