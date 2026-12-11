using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ValidityTestFamilyTests
    {
        private const string Parameters =
            "double d, float f, Half h, int i, int j, int? n, string? s, object? o, int[] a, List<int> l, bool flag, DayOfWeek day, char c";

        [Theory]
        [InlineData("o == null")]
        [InlineData("{|UGG4002:o is null|}")]
        [InlineData("!n.HasValue")]
        [InlineData("ReferenceEquals(o, null)")]
        [InlineData("!double.IsFinite(d)")]
        [InlineData("double.IsNaN(d)")]
        [InlineData("float.IsInfinity(f)")]
        [InlineData("double.IsPositiveInfinity(d)")]
        [InlineData("double.IsNegativeInfinity(d)")]
        [InlineData("double.IsSubnormal(d)")]
        [InlineData("Half.IsNaN(h)")]
        [InlineData("i < j")]
        [InlineData("d >= 0")]
        [InlineData("i == 0")]
        [InlineData("i != j")]
        [InlineData("i < a.Length")]
        [InlineData("a.Length == 0")]
        [InlineData("l.Count == 0")]
        [InlineData("a.AsSpan().IsEmpty")]
        [InlineData("string.IsNullOrEmpty(s)")]
        [InlineData("string.IsNullOrWhiteSpace(s)")]
        [InlineData("{|UGG4002:o is not string|}")]
        [InlineData("({|UGG4002:o as string|}) == null")]
        [InlineData("!int.TryParse(s, out _)")]
        [InlineData("flag && i < 0")]
        [InlineData("flag || o == null")]
        public Task ValidityTestMakesTheIfAGuardAsync(string condition) => VerifyAsync(
            "public void M(" + Parameters + ")\n{\n    {|UGG3101:if (" + condition + ")|} throw new InvalidOperationException();\n}");

        // The condition's passing side exits; the failing side is the statement after the if (spec 2.2).
        [Theory]
        [InlineData("o != null")]
        [InlineData("{|UGG4002:o is not null|}")]
        [InlineData("n.HasValue")]
        [InlineData("double.IsFinite(d)")]
        [InlineData("double.IsNormal(d)")]
        [InlineData("Enum.IsDefined(typeof(DayOfWeek), i)")]
        [InlineData("{|UGG4002:o is string|}")]
        [InlineData("{|UGG4002:o is string text|}")]
        public Task PassingSideValidityTestMakesTheIfAGuardAsync(string condition) => VerifyAsync(
            "public void M(" + Parameters + ")\n{\n    {|UGG3101:if (" + condition + ")|} return;\n    throw new InvalidOperationException();\n}");

        [Theory]
        [InlineData("flag")]
        [InlineData("!flag")]
        [InlineData("flag && flag")]
        [InlineData("s == \"x\"")]
        [InlineData("day == DayOfWeek.Monday")]
        [InlineData("c == 'a'")]
        [InlineData("l.Contains(i)")]
        [InlineData("{|UGG5001:s|}.StartsWith(\"x\", StringComparison.Ordinal)")]
        public Task ConditionsWithoutAValidityTestAreNotGuardsAsync(string condition) => VerifyAsync(
            "public void M(" + Parameters + ")\n{\n    if (" + condition + ") throw new InvalidOperationException();\n}");
    }
}
