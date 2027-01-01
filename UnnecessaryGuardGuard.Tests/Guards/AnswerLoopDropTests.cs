using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A loop that answers (an existence search, or a filter that builds the returned collection) drops nothing; a loop that drops elements from a sum still does.</summary>
    public sealed class AnswerLoopDropTests
    {
        private const string Exists = "using System;\nusing System.Collections.Generic;\npublic static class C\n{\n    public static bool M(IEnumerable<string> lines)\n    {\n        foreach (var line in lines)\n        {\n            if (line.StartsWith(\"Proof:\", StringComparison.Ordinal))\n            {\n                return true;\n            }\n        }\n\n        return false;\n    }\n}\n";
        private const string Filter = "using System;\nusing System.Collections.Generic;\npublic static class C\n{\n    /// <summary>The names on the proof lines.</summary>\n    public static List<string> M(IEnumerable<string> lines)\n    {\n        var names = new List<string>();\n        foreach (var line in lines)\n        {\n            if (!line.StartsWith(\"Proof:\", StringComparison.Ordinal))\n            {\n                continue;\n            }\n\n            names.Add(line.Substring(6));\n        }\n\n        return names;\n    }\n}\n";

        private const string Dropping = "using System.Collections.Generic;\npublic static class C\n{\n    public static List<string> M(IEnumerable<string> lines)\n    {\n        var names = new List<string>();\n        var kept = new List<string>();\n        foreach (var line in lines)\n        {\n            if (!line.StartsWith(\"Proof:\", System.StringComparison.Ordinal))\n            {\n                continue;\n            }\n\n            kept.Add(line);\n        }\n\n        return names;\n    }\n}\n";

        [Fact]
        public async Task ALoopThatDropsValuesFromASumStillReportsADropAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Dropping).ConfigureAwait(true);

            Assert.Contains(all, d => string.Equals(d.Id, "UGG3002", StringComparison.Ordinal));
        }

        // The twin of Filter: a method that only picks elements says so in its documentation.
        [Fact]
        public async Task AFilterWithNoDocumentationIsReportedAsync()
        {
            var source = Filter.Replace("    /// <summary>The names on the proof lines.</summary>\n", string.Empty, StringComparison.Ordinal);
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);

            Assert.Contains(all, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);
        }

        [Theory]
        [InlineData(Exists)]
        [InlineData(Filter)]
        public async Task ALoopThatIsTheAnswerDropsNothingAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG3", StringComparison.Ordinal)).Select(d => d.Id + ":" + d.Severity).ToArray();
            Assert.True(found.Length == 0, string.Join(",", found));
        }
    }
}
