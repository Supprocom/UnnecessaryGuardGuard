using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Which value of a condition is the failing side (spec 2.2).</summary>
    public sealed class FailingSideTests
    {
        private const string Parameters =
            "double d, float f, Half h, int i, int j, int? n, string? s, object? o, int[] a, List<int> l, bool flag, DayOfWeek day";

        [Theory]
        [InlineData("o == null", "true")]
        [InlineData("null == o", "true")]
        [InlineData("o is null", "true")]
        [InlineData("ReferenceEquals(o, null)", "true")]
        [InlineData("!n.HasValue", "true")]
        [InlineData("o != null", "false")]
        [InlineData("o is not null", "false")]
        [InlineData("o is { }", "false")]
        [InlineData("o is { } hit", "false")]
        [InlineData("n.HasValue", "false")]
        [InlineData("o is string", "unknown")]
        [InlineData("o is string { Length: 0 }", "unknown")]
        [InlineData("o is string { } text", "false")]
        [InlineData("o is string text", "false")]
        [InlineData("o is not string", "true")]
        [InlineData("o is not string text", "true")]
        [InlineData("o is string or int", "unknown")]
        [InlineData("o is string _", "unknown")]
        [InlineData("o is not (string or int)", "true")]
        [InlineData("(o as string) == null", "true")]
        [InlineData("(o as string) != null", "false")]
        [InlineData("a.Length == 0", "true")]
        [InlineData("l.Count == 0", "true")]
        [InlineData("a.AsSpan().IsEmpty", "true")]
        [InlineData("string.IsNullOrEmpty(s)", "true")]
        [InlineData("string.IsNullOrWhiteSpace(s)", "true")]
        [InlineData("a.Length != 0", "false")]
        [InlineData("l.Count != 0", "false")]
        [InlineData("double.IsFinite(d)", "false")]
        [InlineData("double.IsNormal(d)", "false")]
        [InlineData("double.IsNaN(d)", "true")]
        [InlineData("float.IsInfinity(f)", "true")]
        [InlineData("double.IsPositiveInfinity(d)", "true")]
        [InlineData("double.IsNegativeInfinity(d)", "true")]
        [InlineData("double.IsSubnormal(d)", "true")]
        [InlineData("Half.IsNaN(h)", "true")]
        [InlineData("Enum.IsDefined(typeof(DayOfWeek), i)", "false")]
        [InlineData("int.TryParse(s, out _)", "false")]
        [InlineData("!int.TryParse(s, out _)", "true")]
        [InlineData("!(o == null)", "false")]
        [InlineData("!!(o == null)", "true")]
        [InlineData("(o == null)", "true")]
        [InlineData("o != null && s != null", "false")]
        [InlineData("flag && o != null", "unknown")]
        [InlineData("o != null && !l.Contains(i)", "unknown")]
        [InlineData("o is not null && l.Count != 0", "false")]
        [InlineData("o is null || a.Length == 0", "true")]
        [InlineData("(o is null || a.Length == 0) || s == null", "true")]
        [InlineData("o != null && (s != null && l.Count != 0)", "false")]
        [InlineData("o != null && (s != null || l.Count != 0)", "unknown")]
        [InlineData("o is { } && s is not null", "false")]
        [InlineData("o == null && s == null", "unknown")]
        [InlineData("o != null && i < 0", "unknown")]
        [InlineData("flag && flag", "unknown")]
        [InlineData("o == null || s == null", "true")]
        [InlineData("flag || o == null", "unknown")]
        [InlineData("o != null || s != null", "unknown")]
        [InlineData("o == null || i < 0", "unknown")]
        public void TheFailingSideOfAValidityTest(string condition, string expected) => Assert.Equal(expected, SideOf(condition));

        [Theory]
        [InlineData("i < j")]
        [InlineData("d >= 0")]
        [InlineData("i == 0")]
        [InlineData("i != j")]
        [InlineData("i < a.Length")]
        [InlineData("a.Length > 0")]
        [InlineData("flag")]
        [InlineData("day == DayOfWeek.Monday")]
        public void AnOrderComparisonIsUnknown(string condition) => Assert.Equal("unknown", SideOf(condition));

        [Theory]
        [InlineData("i is > 0")]
        [InlineData("i is 0")]
        [InlineData("d is >= 1.5")]
        public void AnOrderPatternIsUnknown(string condition) => Assert.Equal("unknown", SideOf(condition));

        private static string SideOf(string condition)
        {
            var source = Wrap("public void M(" + Parameters + ")\n{\n    if (" + condition + ") { }\n}");
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var tree = compilation.SyntaxTrees.First();
            var model = compilation.GetSemanticModel(tree);
            var statement = tree.GetRoot().DescendantNodes().OfType<IfStatementSyntax>().First();
            var side = ValidityTests.FailingSide(((Microsoft.CodeAnalysis.Operations.IConditionalOperation)model.GetOperation(statement)!).Condition);
            return side == FailSide.WhenTrue ? "true" : side == FailSide.WhenFalse ? "false" : "unknown";
        }
    }
}
