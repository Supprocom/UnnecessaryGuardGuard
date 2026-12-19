using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ZzDropProbeTests
    {
        private const string Exists = "using System;\nusing System.Collections.Generic;\npublic static class C\n{\n    public static bool M(IEnumerable<string> lines)\n    {\n        foreach (var line in lines)\n        {\n            if (line.StartsWith(\"Proof:\", StringComparison.Ordinal))\n            {\n                return true;\n            }\n        }\n\n        return false;\n    }\n}\n";
        private const string Filter = "using System;\nusing System.Collections.Generic;\npublic static class C\n{\n    public static List<string> M(IEnumerable<string> lines)\n    {\n        var names = new List<string>();\n        foreach (var line in lines)\n        {\n            if (!line.StartsWith(\"Proof:\", StringComparison.Ordinal))\n            {\n                continue;\n            }\n\n            names.Add(line.Substring(6));\n        }\n\n        return names;\n    }\n}\n";

        [Theory]
        [InlineData(Exists)]
        [InlineData(Filter)]
        public async Task ProbeAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG3", StringComparison.Ordinal)).Select(d => d.Id + ":" + d.Severity).ToArray();
            Assert.True(found.Length == 0, string.Join(",", found));
        }
    }
}
