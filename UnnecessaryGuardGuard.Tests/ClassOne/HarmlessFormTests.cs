using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// Each rule that takes something as harmless, with the nearest form that isn't: the check after the first is reported, the
    /// check after the second is needed.
    /// </summary>
    [Trait("Area", "HiddenCode")]
    public sealed class HarmlessFormTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private static async Task<bool> ReportsAsync(string source, string lineText, params MetadataReference[] libraries)
        {
            var line = Array.FindIndex(source.Split('\n'), text => text.Contains(lineText, StringComparison.Ordinal));
            Assert.True(line >= 0, lineText);
            var options = new HarnessOptions { ExtraReferences = libraries };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(false);
            return diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }

        // The helper is handed the empty dictionary and returns an array as long as the dictionary is then.
        [Theory]
        [InlineData("_ = d.Count > 0 ? d[1] : 0;", true)]
        [InlineData("d[1] = 1;", false)]
        public async Task AnIndexerUseKeepsALengthOnlyWhenItReadsAsync(string use, bool unneeded)
        {
            string source = "using System.Collections.Generic;\ninternal static class C\n{\n"
                + "    private static int[] Fill(Dictionary<int, int> d)\n    {\n        " + use + "\n        return new int[d.Count];\n    }\n"
                + "    internal static int M(Dictionary<int, int> d)\n    {\n        if (d.Count != 0) { return 0; }\n"
                + "        var made = Fill(d);\n        if (made.Length == 0) { return 1; }\n"
                + "        if (d.Count == 0) { return 2; }\n        return 3;\n    }\n}\n";
            Assert.Equal(unneeded, await ReportsAsync(source, "made.Length == 0").ConfigureAwait(true));
            if (!unneeded)
            {
                Assert.False(await ReportsAsync(source, "if (d.Count == 0) { return 2; }").ConfigureAwait(true));
            }
        }

        // A getter behind an SDK property that only hands out its field, and one that does more.
        [Theory]
        [InlineData("public int Count { get; }", true)]
        [InlineData("public int Count { get { C.S = null; return 0; } }", false)]
        public async Task AGetterBehindAnSdkPropertyIsHarmlessOnlyWhenItHandsOutItsFieldAsync(string count, bool unneeded)
        {
            string source = "#nullable enable\nusing System.Collections.Generic;\n"
                + "internal sealed class Many : IReadOnlyCollection<int> { " + count
                + " public IEnumerator<int> GetEnumerator() { yield break; } System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); }\n"
                + "internal static class C\n{\n    internal static string? S;\n    internal static int M(IReadOnlyCollection<int> many)\n    {\n"
                + "        S = \"a\";\n        _ = many.Count;\n        if (S == null) { return 0; }\n        return 1;\n    }\n}\n";
            Assert.Equal(unneeded, await ReportsAsync(source, "if (S == null)").ConfigureAwait(true));
        }

        // With a static constructor the type is initialized before its own code uses it; without one its initializers may wait for
        // the first static field access. A nested type is outside.
        [Theory]
        [InlineData("static C() { }", "", true)]
        [InlineData("", "", false)]
        [InlineData("static C() { }", "nested", false)]
        public async Task AUseInsideATypeRunsNoInitializerOnlyWithAStaticConstructorAsync(string constructor, string where, bool unneeded)
        {
            const string Method = "internal int M() { D.S = \"a\"; _ = C.X;\n        if (D.S == null) { return 0; }\n        return 1; }";
            string source = "#nullable enable\ninternal static class D { internal static string? S; }\n"
                + "internal sealed class C\n{\n    " + constructor + "\n    internal static int X = Reset();\n    private static int Reset() { D.S = null; return 0; }\n    "
                + (where.Length == 0 ? Method : "internal sealed class N { " + Method + " }") + "\n}\n";
            Assert.Equal(unneeded, await ReportsAsync(source, "if (D.S == null)").ConfigureAwait(true));
        }

        // A lambda a static initializer keeps doesn't run there; one it hands to a query does.
        [Theory]
        [InlineData("internal static readonly System.Func<int, bool> X = i => { C.S = null; return true; };", true)]
        [InlineData("internal static readonly int X = System.Linq.Enumerable.Count(new[] { 1 }, i => { C.S = null; return true; });", false)]
        [InlineData("internal static readonly int X = System.Linq.Enumerable.Count(new[] { 1 }, Clear); private static bool Clear(int i) { C.S = null; return true; }", false)]
        [InlineData("internal static readonly string? X = C.S = null;", false)]
        public async Task ALambdaInAStaticInitializerIsHarmlessOnlyWhenOnlyMadeAsync(string member, bool unneeded)
        {
            string source = "#nullable enable\ninternal static class Other { " + member + " }\n"
                + "internal static class C\n{\n    internal static string? S;\n    internal static int M()\n    {\n"
                + "        S = \"a\";\n        _ = Other.X;\n        if (S == null) { return 0; }\n        return 1;\n    }\n}\n";
            Assert.Equal(unneeded, await ReportsAsync(source, "if (S == null)").ConfigureAwait(true));
        }

        // Lanes of a number add without throwing; lanes of a type parameter may be of a type the operator throws for.
        [Theory]
        [InlineData("", "int", true)]
        [InlineData("<T>", "T", false)]
        public async Task ALaneOperatorIsQuietOnlyOverNumbersAsync(string generic, string lane, bool unneeded)
        {
            string source = "using System.Runtime.Intrinsics;\ninternal static class C\n{\n"
                + "    internal static int M" + generic + "(int n, Vector128<" + lane + "> v) " + (generic.Length == 0 ? string.Empty : "where T : struct") + "\n    {\n"
                + "        if (n == 0) return 0;\n        var sum = v + v;\n        return n;\n    }\n}\n";
            Assert.Equal(unneeded, await ReportsAsync(source, "if (n == 0)").ConfigureAwait(true));
        }

        private const string Plain = "internal sealed class R { internal int Position { get; set; } }";

        private const string Listed = "internal sealed class R : System.Collections.IEnumerable { internal int Position { get; set; } "
            + "System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => System.Array.Empty<int>().GetEnumerator(); }";

        private static async Task<bool> ReportsMemberAsync(string type, string call)
        {
            const string Library = "namespace Lib { public sealed class Adder { public static int operator +(Adder a, object o) => 0; } }";
            string source = type + "\ninternal static class P\n{\n    public static int Read()\n    {\n        var r = new R();\n        " + call
                + "\n        if (r.Position > 0) { return r.Position; }\n        return -1;\n    }\n}\n";
            return await ReportsAsync(source, "if (r.Position > 0)", InMemoryLibrary.Build("ThirdParty.Adder", Library)).ConfigureAwait(false);
        }

        // What only reads an object doesn't fill it; a library's operator, or another SDK method given it as an object, may.
        [Theory]
        [InlineData("_ = (object)r == new object();", true)]
        [InlineData("_ = \"a\" + r;", true)]
        [InlineData("_ = string.Concat((object)r);", true)]
        [InlineData("_ = object.ReferenceEquals(r, null);", true)]
        [InlineData("System.GC.KeepAlive(r);", true)]
        [InlineData("System.ArgumentNullException.ThrowIfNull(r);", true)]
        [InlineData("_ = new Lib.Adder() + r;", false)]
        [InlineData("System.Diagnostics.Debug.WriteLine((object)r);", false)]
        public async Task AnObjectThatIsOnlyReadKeepsItsDefaultsAsync(string call, bool unneeded) =>
            Assert.Equal(unneeded, await ReportsMemberAsync(Plain, call).ConfigureAwait(true));

        [Theory]
        [InlineData("foreach (var x in r) { }", true)]
        [InlineData("_ = System.Linq.Enumerable.Cast<object>(r);", false)]
        public async Task AForeachOverAnObjectKeepsItsDefaultsAsync(string call, bool unneeded) =>
            Assert.Equal(unneeded, await ReportsMemberAsync(Listed, call).ConfigureAwait(true));

        // An SDK method that is given the type and only holds the object, and SDK methods that make or fill one from data.
        [Theory]
        [InlineData("_ = System.Array.IndexOf(new[] { r }, r);", true)]
        [InlineData("r = System.Runtime.InteropServices.Marshal.PtrToStructure<R>((nint)1)!;", false)]
        [InlineData("r = System.Net.Http.Json.HttpClientJsonExtensions.GetFromJsonAsync<R>(new System.Net.Http.HttpClient(), \"http://x\").Result!;", false)]
        public async Task AnSdkMethodGivenATypeFillsItOnlyFromDataAsync(string call, bool unneeded) =>
            Assert.Equal(unneeded, await ReportsMemberAsync(Plain, call).ConfigureAwait(true));
    }
}
