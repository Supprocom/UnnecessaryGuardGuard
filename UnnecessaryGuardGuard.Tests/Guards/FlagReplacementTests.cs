using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Overwatch ruling 20 Dec (CC-0486): a bool local that only carries a condition to a later constant replacement of the value the condition tests is one
    /// Replace with that replacement. It holds when the flag is a local bool, its writes sit in branches of conditions that test the symbol, every read of it is a
    /// condition whose branch assigns a constant to the symbol, and it is never returned, stored, passed on or read elsewhere.
    /// </summary>
    public sealed class FlagReplacementTests
    {
        private const string Shape =
            "using System;\nusing System.Collections.Generic;\n"
            + "public static class C\n{\n"
            + "    static void Log(string s) { Console.WriteLine(s); }\n"
            + "    public static int Count(IReadOnlyList<int> types, out int rows)\n    {\n"
            + "        rows = 0;\n        var consistent = true;\n"
            + "        foreach (var type in types)\n        {\n"
            + "            if (rows == 0)\n                rows = type;\n"
            + "            else if (rows != type)\n                consistent = false;\n"
            + "        }\n"
            + "        REPLACE\n"
            + "        return RETURN;\n    }\n}\n";

        private static async Task<string[]> ReplaceSitesAsync(string replace, string ret)
        {
            var source = Shape.Replace("REPLACE", replace, System.StringComparison.Ordinal).Replace("RETURN", ret, System.StringComparison.Ordinal);
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => string.Equals(d.Id, "UGG3103", System.StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == 13).Select(d => d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        [Fact]
        public async Task AFlagThatOnlyCarriesTheConditionToAConstantReplacementIsOneReplaceAtTheMarkedLineAsync()
        {
            var sites = await ReplaceSitesAsync("if (!consistent)\n            rows = 0;", "rows").ConfigureAwait(true);

            Assert.Single(sites);
            Assert.Contains("0", sites[0], System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFlagWhoseReplacingBranchLogsLeavesNoFindingAsync()
        {
            var sites = await ReplaceSitesAsync("if (!consistent)\n        {\n            Log(\"mismatch\");\n            rows = 0;\n        }", "rows").ConfigureAwait(true);

            Assert.Empty(sites);
        }

        [Fact]
        public async Task AFlagThatIsAlsoReturnedIsNotThisFactAsync()
        {
            var sites = await ReplaceSitesAsync("if (!consistent)\n            rows = 0;", "consistent ? rows : -1").ConfigureAwait(true);

            Assert.Empty(sites);
        }

        // Overwatch 21 Dec ruling item 2 (verdict row 32): empty writes in the branch, and two writes targeting the same single flag.
        [Fact]
        public async Task ABranchWithEmptyWritesIsNotFlagReplacementAsync()
        {
            const string Source = """
                using System;
                using System.Collections.Generic;
                public static class C
                {
                    public static int Count(IReadOnlyList<int> types, out int rows)
                    {
                        rows = 0;
                        var consistent = true;
                        foreach (var type in types)
                        {
                            if (rows != type) { }
                        }
                        if (!consistent)
                            rows = 0;
                        return rows;
                    }
                }
                """;
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), Source).ConfigureAwait(true);
            Assert.DoesNotContain(all, d => string.Equals(d.Id, "UGG3103", System.StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == 11);
        }

        [Fact]
        public async Task TwoWritesToTheSameSingleFlagInOneBranchStillReportOneFlagReplacementAsync()
        {
            var sites = await ReplaceSitesAsync("if (!consistent)\n            rows = 0;", "rows").ConfigureAwait(true);
            Assert.Single(sites);

            var doubledSource = Shape
                .Replace("consistent = false;", "{\n                consistent = false;\n                consistent = false;\n            }", System.StringComparison.Ordinal)
                .Replace("REPLACE", "if (!consistent)\n            rows = 0;", System.StringComparison.Ordinal)
                .Replace("RETURN", "rows", System.StringComparison.Ordinal);
            var doubledAll = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), doubledSource).ConfigureAwait(true);
            var doubledSites = doubledAll.Where(d => string.Equals(d.Id, "UGG3103", System.StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == 13).ToArray();
            Assert.Single(doubledSites);
        }
    }
}
