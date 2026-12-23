using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Each rule that keeps a check, with the form it keeps it for and the nearest form where the check is reported.</summary>
    [Trait("Area", "HiddenCode")]
    public sealed class HoldingBackFormTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private static async Task<bool> ReportsAsync(string lineText, params string[] sources)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(sources).ConfigureAwait(false);
            return diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)
                && d.Location.SourceTree!.GetText().Lines[d.Location.GetLineSpan().StartLinePosition.Line].ToString().Contains(lineText, StringComparison.Ordinal));
        }

        // Across the parts of a partial type the order of the static initializers isn't defined.
        [Fact]
        public async Task AStaticInitializerOfAnotherPartMayRunFirstAsync()
        {
            const string Reader = "internal static int Read() {\n if (_value == 0) { return 1; }\n return 0; }";
            const string Value = "private static readonly int _value = 4;";
            const string Other = "internal static readonly int Other = Read();";
            Assert.False(await ReportsAsync(
                "if (_value == 0)",
                "internal static partial class T { " + Other + " }",
                "internal static partial class T { " + Value + " " + Reader + " }").ConfigureAwait(true));
            Assert.True(await ReportsAsync("if (_value == 0)", "internal static class T { " + Value + " " + Other + " " + Reader + " }").ConfigureAwait(true));
        }

        // A static array read by an initializer ahead of its own.
        [Theory]
        [InlineData("internal static readonly int First = Read(); private static readonly int[] _value = new int[4];", false)]
        [InlineData("private static readonly int[] _value = new int[4]; internal static readonly int First = Read();", true)]
        public async Task AStaticArrayReadAheadOfItsInitializerKeepsItsCheckAsync(string members, bool unneeded)
        {
            string source = "internal static class T { " + members + " internal static int Read() {\n if (_value == null || _value.Length == 0) { return 1; }\n return 0; } }";
            Assert.Equal(unneeded, await ReportsAsync("_value.Length == 0", source).ConfigureAwait(true));
        }

        // Another instance's member, read by code the constructor hands the object to.
        [Theory]
        [InlineData("internal readonly int Value;", "_ = P.Check(this); Value = 4;", false)]
        [InlineData("internal readonly int Value;", "Value = 4; _ = P.Check(this);", true)]
        [InlineData("internal int Value { get; }", "_ = P.Check(this); Value = 4;", false)]
        [InlineData("internal int Value { get; }", "Value = 4; _ = P.Check(this);", true)]
        public async Task AnotherInstanceReadAheadOfTheWriteKeepsItsCheckAsync(string member, string body, bool unneeded)
        {
            string source = "internal sealed class T { " + member + " internal T() { " + body + " } }\n"
                + "internal static class P {\n internal static int Check(T other) {\n if (other.Value == 0) { return 1; }\n return 0; }\n"
                + " public static int Run() => Check(new T()); }";
            Assert.Equal(unneeded, await ReportsAsync("other.Value == 0", source).ConfigureAwait(true));
        }

        private const string Own = "internal sealed class Op { public static Op operator +(Op a, int b) { C.S = null; return a; } public static Op operator ++(Op a) { C.S = null; return a; } }\n"
            + "internal sealed class Shape { public void Deconstruct(out int a, out int b) { C.S = null; a = 0; b = 0; } }\n"
            + "internal sealed class Seq { public int Length { get { C.S = null; return 1; } } public int this[int i] => 1; }\n"
            + "internal sealed class Items { public System.Collections.Generic.IEnumerator<int> GetEnumerator() { C.S = null; yield break; } }\n"
            + "internal sealed class Res : System.IDisposable { public void Dispose() { @} }\n";

        // Code that runs with no call written, and the same form where only the runtime's code runs.
        [Theory]
        [InlineData("op += 1;", false)]
        [InlineData("n += 1;", true)]
        [InlineData("op++;", false)]
        [InlineData("n++;", true)]
        [InlineData("_ = shape is (0, 0);", false)]
        [InlineData("_ = pair is (0, 0);", true)]
        [InlineData("_ = seq is [1];", false)]
        [InlineData("_ = array is [1];", true)]
        [InlineData("foreach (var x in items) { }", false)]
        [InlineData("foreach (var x in array) { }", true)]
        [InlineData("using (new Res()) { }", false)]
        [InlineData("_ = new T();", false)]
        [InlineData("_ = default(T);", true)]
        [InlineData("late.Run();", false)]
        [InlineData("_ = plain;", true)]
        [InlineData("run();", false)]
        [InlineData("_ = (nint)run;", true)]
        public async Task ACheckAfterEachFormOfHiddenCodeAsync(string statement, bool unneeded)
        {
            // Dispose implements a method from outside the compilation: a field it writes is shared whatever the statement is.
            string own = Own.Replace("@", statement.StartsWith("using ", StringComparison.Ordinal) ? "C.S = null; " : string.Empty, StringComparison.Ordinal);
            string source = "#nullable enable\n" + own + "internal static unsafe class C\n{\n    internal static string? S;\n"
                + "    internal static int M<T>(Op op, int n, Shape shape, (int, int) pair, Seq seq, int[] array, Items items, dynamic late, object plain, delegate*<void> run)\n"
                + "        where T : new()\n    {\n        S = \"a\";\n        " + statement + "\n        if (S == null) { return 0; }\n        return 1;\n    }\n}\n";
            Assert.Equal(unneeded, await ReportsAsync("if (S == null)", source).ConfigureAwait(true));
        }
    }
}
