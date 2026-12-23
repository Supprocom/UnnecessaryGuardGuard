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

        // An override of a method from outside the compilation can be called from outside at any time, so a field one writes is shared and
        // no check of it is reported. The three overrides here write it only for the rows whose statement runs one.
        private static readonly string[] RunAnOverride = { "_ = \"x\" + (o, 1);", "_ = \"x\" + plainValue;", "_ = \"x\" + entry;", "_ = \"x\" + other;", "_ = error.Message;", "_ = many.Count;", "_ = string.Create(null, $\"{o}\");" };

        private const string Own = "internal static class Other { internal static int X; static Other() { C.S = null; } }\n"
            + "internal sealed class O { public static bool operator ==(O a, O b) { C.S = null; return true; } public static bool operator !=(O a, O b) => false;\n"
            + "    public override bool Equals(object? o) => true; public override int GetHashCode() => 0; public override string ToString() { @return \"o\"; } }\n"
            + "internal sealed class Source { }\n"
            + "internal sealed class Target { public static implicit operator Target(Source s) { C.S = null; return new Target(); } }\n"
            + "internal sealed class Seq { public System.Collections.Generic.IEnumerator<int> GetEnumerator() { C.S = null; yield break; } }\n"
            + "internal struct Box { public int P { get => 0; init { C.S = null; } } }\n"
            + "internal sealed class Loud : Exception { public override string Message { get { @return \"\"; } } }\n"
            + "internal sealed class Many : System.Collections.Generic.IReadOnlyCollection<int> { public int Count { get { @return 0; } }\n"
            + "    public System.Collections.Generic.IEnumerator<int> GetEnumerator() { yield break; }\n"
            + "    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); }\n"
            + "internal sealed class Written { public int Q { get => 0; set { C.S = null; } } }\n"
            + "internal static class Calm { internal static int X; static void F() { var x = G(); } static int G() { C.S = null; return 0; } }\n"
            + "internal static class Stat { static Stat() { C.S = null; } internal static int P { get; set; } }\n"
            + "internal sealed class Made { static Made() { C.S = null; } }\n"
            + "internal static class Prop { internal static int Value { get { C.S = null; return 0; } } }\n"
            + "internal static class Init { internal static int X = Prop.Value; }\n"
            + "internal struct Val { public static bool operator ==(Val a, Val b) { C.S = null; return true; } public static bool operator !=(Val a, Val b) => false;\n"
            + "    public override bool Equals(object? o) => true; public override int GetHashCode() => 0; }\n"
            + "internal sealed class Two { public static bool operator ==(Two a, string b) => true; public static bool operator !=(Two a, string b) => false;\n"
            + "    public static bool operator ==(Two a, Two b) { C.S = null; return true; } public static bool operator !=(Two a, Two b) => false;\n"
            + "    public override bool Equals(object? o) => true; public override int GetHashCode() => 0; }\n";

        [Theory]
        [InlineData("_ = Other.X;", false)]
        [InlineData("_ = (o, 1) == (o, 1);", false)]
        [InlineData("(Target, int) converted = pair;", false)]
        [InlineData("int[] all = [.. seq];", false)]
        [InlineData("var copy = box with { P = 1 };", false)]
        [InlineData("_ = \"x\" + (o, 1);", false)]
        [InlineData("_ = \"x\" + builder;", true)]
        [InlineData("_ = \"x\" + uri;", true)]
        [InlineData("_ = \"x\" + plainValue;", false)]
        [InlineData("_ = \"x\" + entry;", false)]
        [InlineData("_ = \"x\" + other;", false)]
        [InlineData("_ = \"x\" + all0;", true)]
        [InlineData("_ = Calm.X;", true)]
        [InlineData("_ = Stat.P;", false)]
        [InlineData("_ = new Made();", false)]
        [InlineData("_ = Init.X;", false)]
        [InlineData("_ = ((Val?)null, 1) == ((Val?)null, 1);", false)]
        [InlineData("_ = (new Two(), 1) == (new Two(), 1);", false)]
        [InlineData("_ = error.Message;", false)]
        [InlineData("_ = many.Count;", false)]
        [InlineData("_ = plain.Count;", true)]
        [InlineData("_ = string.Create(null, $\"{all0.Length}\");", true)]
        [InlineData("_ = string.Create(null, $\"{o}\");", false)]
        [InlineData("(Target first, int second) = pair;", false)]
        [InlineData("(written.Q, _) = (1, 2);", false)]
        public async Task ACheckAfterCodeNobodyCallsInWritingAsync(string statement, bool unneeded)
        {
            string own = Own.Replace("@", RunAnOverride.Contains(statement, StringComparer.Ordinal) ? "C.S = null; " : string.Empty, StringComparison.Ordinal);
            string source = "#nullable enable\nusing System;\n" + own + "internal static class C\n{\n    internal static string? S;\n"
                + "    internal static int M(O o, (Source, int) pair, Seq seq, Box box, System.Text.StringBuilder builder, Uri uri, int[] all0,\n"
                + "        Exception error, System.Collections.Generic.IReadOnlyCollection<int> many, System.Collections.Generic.ICollection<int> plain, Written written,\n"
                + "        ValueType plainValue, System.Collections.DictionaryEntry entry, Exception other)\n    {\n"
                + "        S = \"a\";\n        " + statement + "\n        if (S == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        // A hidden method of the program ends what a written call of it would: a private field it never touches stays known.
        [Theory]
        [InlineData("_ = other + other;", true)]
        [InlineData("_ = Quiet.X;", true)]
        [InlineData("var (a, b) = other;", true)]
        [InlineData("_ = \"x\" + this;", false)]
        public async Task AKnownHiddenMethodIsJudgedAsAWrittenCallAsync(string statement, bool unneeded)
        {
            string source = "#nullable enable\n"
                + "internal static class Quiet { internal static int X; static Quiet() { } }\n"
                + "internal sealed class Other { public static int operator +(Other a, Other b) => 0; public void Deconstruct(out int a, out int b) { a = 0; b = 0; } }\n"
                + "internal sealed class C\n{\n    private string? _s;\n    public override string ToString() { " + (statement.Contains("this", StringComparison.Ordinal) ? "_s = null; " : string.Empty) + "return \"c\"; }\n"
                + "    internal int M(Other other)\n    {\n        _s = \"a\";\n        " + statement + "\n        if (_s == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
