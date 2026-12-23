using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>An element or a cast that can be null stays one when it is read as a T?: the check on it is needed.</summary>
    [Trait("Area", "UnboxedElement")]
    public sealed class UnboxedElementTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005" };

        [Theory]
        [InlineData("decimal?[]", "var", "x is null")]
        [InlineData("decimal?[]", "var", "x != null")]
        [InlineData("decimal?[]", "var", "x.HasValue")]
        [InlineData("int?[]", "var", "x is null")]
        [InlineData("int?[]", "var", "x != null")]
        [InlineData("int?[]", "var", "x.HasValue")]
        [InlineData("string?[]", "var", "x is null")]
        [InlineData("string?[]", "var", "x != null")]
        [InlineData("System.Collections.Generic.List<decimal?>", "var", "x is null")]
        [InlineData("System.Collections.Generic.List<int?>", "var", "x.HasValue")]
        [InlineData("System.Collections.Generic.List<string?>", "var", "x != null")]
        [InlineData("object?[]", "var", "x == null")]
        [InlineData("object?[]", "decimal?", "x is null")]
        [InlineData("System.ReadOnlySpan<decimal?>", "var", "x is null")]
        [InlineData("System.Span<string?>", "var", "x is null")]
        [InlineData("System.Span<int>", "var", "x > 100")]
        [InlineData("int[]", "var", "x > 100")]
        [InlineData("string", "var", "x == 'a'")]
        [InlineData("string?[,]", "var", "x is null")]
        [InlineData("int?[,]", "var", "x is null")]
        public async Task ACheckOnAnElementIsNeededAsync(string values, string element, string check)
        {
            string body = "foreach (" + element + " x in values)\n{\nif (" + check + ") { n++; }\nn += 2;\n}";
            Assert.False(await ReportsAsync(values, body, check).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("foreach (var x in values)\n{\nforeach (var y in values)\n{\nif (y is null) { n++; }\n}\nif (x is null) { n++; }\n}", "x is null")]
        [InlineData("foreach (var x in values)\n{\nforeach (var y in values)\n{\nif (y is null) { n++; }\n}\n}", "y is null")]
        [InlineData("foreach (var x in values)\n{\nif (n > 5) { continue; }\nif (n > 9) { break; }\nif (x is null) { n++; }\nn += x.HasValue ? 1 : 0;\n}", "x is null")]
        [InlineData("foreach (var x in values)\n{\nif (x is null) { n++; continue; }\nn += (int)x.Value;\n}", "x is null")]
        public async Task ACheckInALoopWithOtherPathsIsNeededAsync(string body, string check) =>
            Assert.False(await ReportsAsync("decimal?[]", body, check).ConfigureAwait(true));

        // Every source a T? can be unboxed or converted from that may give one without a value.
        [Theory]
        [InlineData("object?", "var x = (decimal?)values;", "x is null")]
        [InlineData("object?", "var x = (decimal?)values;", "x != null")]
        [InlineData("object?", "var x = (decimal?)values;", "x.HasValue")]
        [InlineData("object?", "var x = (decimal?)values;\nn += (int)(x ?? 0m);", "x ?? 0m")]
        [InlineData("System.IComparable?", "var x = (int?)values;", "x is null")]
        [InlineData("System.ValueType?", "var x = (int?)values;", "x is null")]
        [InlineData("dynamic?", "var x = (int?)values;", "x is null")]
        [InlineData("Box", "var x = (int?)values;", "x is null")]
        public async Task ACheckOnAConvertedValueIsNeededAsync(string values, string statement, string check) =>
            Assert.False(await ReportsAsync(values, statement + "\nif (" + (check.Contains("??", StringComparison.Ordinal) ? "n > 100" : check) + ") { n++; }", check).ConfigureAwait(true));

        // A type parameter that may be a value or a reference: C# converts it to a T? only by way of object.
        [Fact]
        public async Task ACheckOnAnUnboxedTypeParameterIsNeededAsync() =>
            Assert.False(await ReportsAsync("int", "n = M<string?>(null);\nreturn n;\n}\nprivate static int M<T>(T value)\n{\nvar n = 0;\nvar x = (int?)(object?)value;\nif (x is null) { n++; }", "x is null").ConfigureAwait(true));

        // A value wraps to a T? that has it.
        [Theory]
        [InlineData("var x = (int?)5;", "x is null")]
        [InlineData("int? x = values;", "x is null")]
        public async Task ACheckOnAWrappedValueIsUnneededAsync(string statement, string check) =>
            Assert.True(await ReportsAsync("int", statement + "\nif (" + check + ") { n++; }", check).ConfigureAwait(true));

        private static async Task<bool> ReportsAsync(string values, string body, string check)
        {
            string source = "#nullable enable\npublic sealed class Box { public static explicit operator int?(Box box) => null; }\n"
                + "public static class C\n{\n    public static int F(" + values + " values)\n    {\n        var n = 0;\n"
                + body + "\n        return n;\n    }\n}\n";
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            return found.Any(diagnostic => ErrorIds.Contains(diagnostic.Id)
                && diagnostic.Location.SourceTree!.GetText().ToString(diagnostic.Location.SourceSpan).Contains(check, StringComparison.Ordinal));
        }
    }
}
