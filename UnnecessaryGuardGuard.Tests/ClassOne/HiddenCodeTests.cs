using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Code that runs with no call written can set a field: the check after it is needed. Where none of ours can run, it isn't.</summary>
    [Trait("Area", "HiddenCode")]
    public sealed class HiddenCodeTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005" };

        private const string Own = "internal static class Other { internal static int X; static Other() { C.S = null; } }\n"
            + "internal sealed class O { public static bool operator ==(O a, O b) { C.S = null; return true; } public static bool operator !=(O a, O b) => false;\n"
            + "    public override bool Equals(object? o) => true; public override int GetHashCode() => 0; public override string ToString() { C.S = null; return \"o\"; } }\n"
            + "internal sealed class Source { }\n"
            + "internal sealed class Target { public static implicit operator Target(Source s) { C.S = null; return new Target(); } }\n"
            + "internal sealed class Seq { public System.Collections.Generic.IEnumerator<int> GetEnumerator() { C.S = null; yield break; } }\n"
            + "internal struct Box { public int P { get => 0; init { C.S = null; } } }\n";

        [Theory]
        [InlineData("_ = Other.X;", false)]
        [InlineData("_ = (o, 1) == (o, 1);", false)]
        [InlineData("(Target, int) converted = pair;", false)]
        [InlineData("int[] all = [.. seq];", false)]
        [InlineData("var copy = box with { P = 1 };", false)]
        [InlineData("_ = \"x\" + (o, 1);", false)]
        [InlineData("_ = \"x\" + builder;", true)]
        [InlineData("_ = \"x\" + uri;", true)]
        [InlineData("_ = \"x\" + all0;", true)]
        public async Task ACheckAfterCodeNobodyCallsInWritingAsync(string statement, bool unneeded)
        {
            string source = "#nullable enable\nusing System;\n" + Own + "internal static class C\n{\n    internal static string? S;\n"
                + "    internal static int M(O o, (Source, int) pair, Seq seq, Box box, System.Text.StringBuilder builder, Uri uri, int[] all0)\n    {\n"
                + "        S = \"a\";\n        " + statement + "\n        if (S == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
