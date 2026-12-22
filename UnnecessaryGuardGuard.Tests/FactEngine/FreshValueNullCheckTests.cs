using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A value just made is never null, so a null check of it is dead; the twins one detail away can be null or ask the type's own operator.</summary>
    public sealed class FreshValueNullCheckTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private static readonly (string Type, string Value)[] Forms =
        {
            ("object", "new()"), ("object", "new object()"), ("T", "new()"), ("object", "new T()"), ("TItem", "new TItem()"), ("object", "new S()"),
            ("int[]", "new int[n]"), ("int[]", "new[] { 1 }"), ("int[]", "[1, 2]"), ("System.Collections.Generic.List<int>", "[1, 2]"),
            ("System.Collections.Generic.IEnumerable<int>", "[1, 2]"), ("System.Type", "typeof(T)"), ("string", "nameof(T)"), ("string", "\"text\""),
            ("string", "$\"\""), ("string", "$\"{n}\""), ("System.Action", "() => { }"), ("System.Func<int>", "n.GetHashCode"), ("object", "(n, n)"),
        };

        public static TheoryData<string, string, string, bool> Rows()
        {
            var rows = new TheoryData<string, string, string, bool>();
            foreach ((string type, string value) in Forms)
            {
                foreach (string test in new[] { "== null", "is null", "is not null" })
                {
                    rows.Add(type, value, test, false);

                    // `var` needs a value with a type of its own.
                    if (value is not ("new()" or "new S()" or "(n, n)" or "[1, 2]" or "() => { }" or "n.GetHashCode"))
                    {
                        rows.Add("var", value, test, false);
                    }
                }
            }

            rows.Add("object", "new()", "== null", true);
            return rows;
        }

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task ANullCheckOfAFreshValueIsDead(string type, string value, string test, bool withParameterAndUse)
        {
            string body = "public static int G<TItem>(" + (withParameterAndUse ? "int m" : string.Empty) + ") where TItem : class, new() { int n = 3; "
                + type + " o = " + value + "; if (o " + test + ") return 0; " + (withParameterAndUse ? "System.Console.WriteLine(o); " : string.Empty) + "return 1; }";
            Assert.True(await HasErrorAsync(body).ConfigureAwait(true), body);
        }

        [Theory]
        [InlineData("public static int G(bool b) { object o = new(); if (b) o = null; if (o == null) return 0; return 1; }")]
        [InlineData("public static int G(bool b, object u) { object o = new(); if (b) o = u; if (o is null) return 0; return 1; }")]
        [InlineData("private static void Set(ref object x) => x = null; public static int G() { object o = new(); Set(ref o); if (o == null) return 0; return 1; }")]
        [InlineData("public static int G() { object o = new int?(); if (o == null) return 0; return 1; }")]
        [InlineData(
            "public static int G() { var o = new T(); if (o == null) return 0; return 1; }",
            "public static bool operator ==(T a, T b) => true; public static bool operator !=(T a, T b) => false; public override bool Equals(object o) => true; public override int GetHashCode() => 0;")]
        [InlineData("[System.Runtime.CompilerServices.CollectionBuilder(typeof(Builder), \"Create\")] internal sealed class Own { public System.Collections.Generic.IEnumerator<int> GetEnumerator() => null; } internal static class Builder { public static Own Create(System.ReadOnlySpan<int> items) => null; } public static int G() { Own o = [1]; if (o == null) return 0; return 1; }")]
        public async Task ACheckThatCanFireIsNotReported(string members, string operators = "") =>
            Assert.False(await HasErrorAsync(members, operators).ConfigureAwait(true), members);

        // `operators` is what the type T declares.
        private static async Task<bool> HasErrorAsync(string members, string operators = "")
        {
            string source = "internal sealed class T { " + operators + " } internal struct S { } internal static class P { " + members + " }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }
    }
}
