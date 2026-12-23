using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A collection also changes where no call is written: between an iterator's values, in an operator, by a key.</summary>
    [Trait("Area", "LengthAfterCall")]
    public sealed class LengthBehindTheBackTests
    {
        private const string List = "System.Collections.Generic.List<int>";
        private const string Values = "System.Collections.Generic.IEnumerable<int>";

        [Theory]
        // The list can grow before the first value is asked for.
        [InlineData(
            "public static void Run() { var later = M(new " + List + "()); }\nprivate static " + Values + " M(" + List + " items)\n{\n"
            + "if (items.Count == 0) { yield break; }\nyield return 1;\n}")]
        // And between two values.
        [InlineData(
            "public static " + Values + " M(" + List + " items)\n{\nif (items.Count != 0) { yield break; }\nyield return 1;\n"
            + "if (items.Count == 0) { yield break; }\nyield return 2;\n}")]
        public Task AnIteratorsCallerMayChangeTheCollectionAsync(string members) => AssertKeptAsync(members, "yield break; }");

        [Theory]
        [InlineData(
            "public struct Adder { public static int operator +(Adder adder, " + List + " items) { items.Add(1); return 0; } }\n"
            + "public static void Run() { M(new " + List + "()); }\nprivate static void M(" + List + " items)\n{\n"
            + "var sum = default(Adder) + items;\nif (items.Count == 0) { return; }\nUse();\n}")]
        [InlineData(
            "public static void M(System.Collections.Specialized.NameValueCollection items)\n{\nif (items.Count != 0) { Use(); }\n"
            + "else\n{\nitems[\"a\"] = \"b\";\nif (items.Count == 0) { return; }\n}\n}")]
        [InlineData(
            "public sealed class Box { public " + List + " Items { get; } = new " + List + "(); }\n"
            + "public static void Run() { var box = new Box(); if (box.Items.Count == 0) { M(box); } }\n"
            + "private static void M(Box box)\n{\nSystem.Action check = () =>\n{\nif (box.Items.Count == 0) { return; }\nUse();\n};\n"
            + "box.Items.Add(1);\ncheck();\n}")]
        public Task ACheckAfterCodeNobodySeesCalledIsNotCalledUnnecessaryAsync(string members) => AssertKeptAsync(members, "return; }");

        // Rows above with only the unseen code taken out: the same check is reported.
        [Theory]
        [InlineData("public static void Run() { M(new " + List + "()); }\nprivate static void M(" + List + " items)\n{\nif (items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("public static void M(" + List + " items)\n{\nif (items.Count != 0) { return; }\nif (items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("public static void Run() { M(new " + List + "()); }\nprivate static void M(" + List + " items)\n{\nvar sum = 1;\nif (items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("public static void M(System.Collections.Specialized.NameValueCollection items)\n{\nif (items.Count != 0) { Use(); }\nelse\n{\nif (items.Count == 0) { return; }\n}\n}")]
        public async Task ACheckNothingUnseenCanChangeIsReportedAsync(string members)
        {
            var source = Wrap(members);
            var line = Array.FindLastIndex(source.Split('\n'), text => text.Contains("return; }", StringComparison.Ordinal));
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005" && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }

        private static async Task AssertKeptAsync(string members, string check)
        {
            var source = Wrap(members);
            var line = Array.FindLastIndex(source.Split('\n'), text => text.Contains(check, StringComparison.Ordinal));
            Assert.True(line >= 0, check);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005" && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }
    }
}
