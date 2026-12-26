using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// UGG1005 (R3, Overwatch ruling 18:33Z, 20 Dec): a part true in every reachable state. It replaces the guard's Class 3 Info and its UGG7001,
    /// which come back when the UGG1005 is overridden, as with UGG1002 (ruling-2026-12-20-alwaystrue.md).
    /// </summary>
    [Trait("Area", "AlwaysTrue")]
    public sealed class AlwaysTrueTests
    {
        private static async Task<string> ReportAsync(string members)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            return string.Join("\n", all
                .Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal))
                .OrderBy(d => d.Location.SourceSpan.Start)
                .Select(d => d.Id + " " + d.Severity + " " + d.GetMessage(CultureInfo.InvariantCulture)));
        }

        private const string SkipBranch = """
            public int M(int[] items)
            {
                var n = items.Length & 0;
                OVERRIDE
                if (n <= 7) return -1;
                return items[0];
            }
            """;

        private const string WorkBranch = """
            public int M(int[] items)
            {
                var n = items.Length & 0;
                var total = 0;
                OVERRIDE
                if (n <= 7) { total = items.Length + 1; Use(); }
                else return -1;
                return total;
            }
            """;

        [Theory]
        [InlineData("skip", "UGG1005 Warning 'n <= 7' is always true here")]
        [InlineData("work", "UGG1001 Warning '!(n <= 7)' is never true here")]
        public async Task AnAlwaysTrueConditionHasNeitherAnInfoNorAUgg7001Async(string shape, string text)
        {
            string report = await ReportAsync((string.Equals(shape, "skip", StringComparison.Ordinal) ? SkipBranch : WorkBranch).Replace("OVERRIDE", string.Empty, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Contains(text, report, StringComparison.Ordinal);
            Assert.DoesNotContain("UGG7001", report, StringComparison.Ordinal);
            Assert.DoesNotContain("UGG31", report, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("skip", "UGG1005")]
        [InlineData("work", "UGG1001")]
        public async Task AnOverriddenFindingGivesTheInfoAndTheUgg7001BackAsync(string shape, string id)
        {
            string source = (string.Equals(shape, "skip", StringComparison.Ordinal) ? SkipBranch : WorkBranch)
                .Replace("OVERRIDE", "// UGG override: " + id + "\n        // Why: the stub makes it constant here; the real value comes from outside.", StringComparison.Ordinal);
            string report = await ReportAsync(source).ConfigureAwait(true);
            Assert.DoesNotContain(id + " Warning", report, StringComparison.Ordinal);
            Assert.Contains("UGG7001", report, StringComparison.Ordinal);
        }

        // Overwatch conditions for the UGG1005 text: it fires only when the part makes the whole condition always true, only when the branch always
        // leaves, and never advises "make the branch unconditional" over operands that have an effect.
        [Fact]
        public async Task AnAlwaysTrueOperandOfAnAndDoesNotMakeTheConditionAlwaysTrueAsync()
        {
            string report = await ReportAsync("""
                public int M(int[] items, bool b)
                {
                    var n = items.Length & 0;
                    if (n <= 7 && b) return -1;
                    return items[0];
                }
                """).ConfigureAwait(true);
            Assert.DoesNotContain("UGG1005", report, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnAlwaysTrueConditionWhoseBranchDoesNotLeaveIsNotUgg1005Async()
        {
            string report = await ReportAsync("""
                public int M(int[] items)
                {
                    var n = items.Length & 0;
                    var x = 0;
                    if (n <= 7) { x = 1; }
                    return x + items[0];
                }
                """).ConfigureAwait(true);
            Assert.DoesNotContain("UGG1005", report, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnAlwaysTrueOperandAfterAnOperandWithAnEffectIsNotUgg1005Async()
        {
            string report = await ReportAsync("""
                private int _calls;
                private bool Next() { _calls++; return _calls > 3; }
                public int M(int[] items)
                {
                    var n = items.Length & 0;
                    if (Next() || n <= 7) return -1;
                    return items[0];
                }
                """).ConfigureAwait(true);
            Assert.DoesNotContain("UGG1005", report, StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnAlwaysTrueOperandAfterAPureOperandIsUgg1005Async()
        {
            string report = await ReportAsync("""
                public int M(int[] items, bool b)
                {
                    var n = items.Length & 0;
                    if (b || n <= 7) return -1;
                    return items[0];
                }
                """).ConfigureAwait(true);
            Assert.Contains("UGG1005 Warning 'n <= 7' is always true here", report, StringComparison.Ordinal);
        }

        // The start state of a guard is the state where its condition is evaluated. In the default arm of a switch the graph numbers the block
        // of the throw below the block of the condition; the state was then the one inside the throw branch (x is at most -1) and the guard
        // was said to be always true (PlacementTests.SwitchArmsWithTheSameGuardAreFlaggedAsync).
        [Theory]
        [InlineData("default")]
        [InlineData("case 1")]
        public async Task AGuardInTheArmOfASwitchStartsWhereItsConditionIsEvaluatedAsync(string label)
        {
            string report = await ReportAsync("public void M(int k, int x)\n{\n    switch (k)\n    {\n        case 0:\n            break;\n        " + label + ":\n            if (x < 0) throw new InvalidOperationException();\n            break;\n    }\n}\n").ConfigureAwait(true);
            Assert.DoesNotContain("UGG1005", report, StringComparison.Ordinal);
            Assert.DoesNotContain("UGG1001", report, StringComparison.Ordinal);
        }

        // The same facts decide UGG1001: after `if (x < 0) throw` the default arm's `x < 0` is never true, and the text names that fact.
        [Fact]
        public async Task ANeverTrueGuardInTheDefaultArmSaysWhyItIsNeverTrueAsync()
        {
            string report = await ReportAsync("public void M(int k, int x)\n{\n    if (x < 0) throw new InvalidOperationException();\n    switch (k)\n    {\n        case 0:\n            break;\n        default:\n            if (x < 0) throw new InvalidOperationException();\n            break;\n    }\n}\n").ConfigureAwait(true);
            Assert.Contains("UGG1001 Warning 'x < 0' is never true here: x is at least 0", report, StringComparison.Ordinal);
            Assert.DoesNotContain("never reached", report, StringComparison.Ordinal);
        }

        // The approved texts (Overwatch, 21 Dec; b784bb775), word for word: no draft marker.
        [Fact]
        public async Task TheErrorOnCc1480HasTheApprovedTextAsync()
        {
            string report = await ReportAsync("""
                public static int Name1(int value1)
                {
                    var value2 = value1 & 0;
                    if (value2 <= value1 * 0 + 5)
                        return 1;
                    return value1;
                }
                """).ConfigureAwait(true);
            Assert.Contains(
                "UGG1005 Warning 'value2 <= value1 * 0 + 5' is always true here: value2 is 0; value1 * 0 + 5 is 5. The code after it never runs. Make the branch unconditional and delete the code after it.",
                report.Split('\n'),
                StringComparer.Ordinal);
        }

        [Fact]
        public async Task TheInfoOfARouteDependentAlwaysTrueGuardHasTheApprovedTextAsync()
        {
            string report = await ReportAsync("""
                private static int Part(int x) { if (x >= 0) return 1; return 2; }
                public static int Run(string name)
                {
                    Part(3);
                    return (int)typeof(C).GetMethod(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.Invoke(null, new object?[] { -1 })!;
                }
                """).ConfigureAwait(true);
            string[] lines = report.Split('\n');
            string info = Assert.Single(lines, line => line.StartsWith("UGG1004 ", StringComparison.Ordinal) || line.Contains("may be always true", StringComparison.Ordinal));
            Assert.Equal(
                "UGG1004 Info Guard x >= 0 here may be always true, and is considered potentially necessary because reflection at File0.cs:12 whose target cannot be resolved; consider if reflection at File0.cs:12 whose target cannot be resolved is intended.",
                info);
        }
    }
}
