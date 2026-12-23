using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A check in code that can run before the constructor wrote the member is needed; the same check in code that can't is not.</summary>
    public sealed class ReadBeforeSetTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        // The member the constructor writes, and the check that only its default passes.
        private static readonly (string Member, string Write, string Check)[] Shapes =
        {
            ("private readonly string _value;", "_value = \"a\";", "if (_value == null) { return 1; }"),
            ("private readonly int _value;", "_value = 4;", "if (_value == 0) { return 1; }"),
            ("private readonly int[] _value;", "_value = new int[4];", "if (_value == null || _value.Length == 0) { return 1; }"),
        };

        [Theory]
        // Only called once the object is built.
        [InlineData("", "internal T() { WRITE }", "internal int Read() { CHECK return 0; }", true)]
        [InlineData("", "internal T() { WRITE _ = Read(); }", "private int Read() { CHECK return 0; }", true)]
        // (a) a base constructor's virtual call.
        [InlineData("internal abstract class B { protected B() { _ = Read(); } internal abstract int Read(); }", "internal T() { WRITE }", "internal override int Read() { CHECK return 0; }", false)]
        // (b) called in the constructor ahead of the write.
        [InlineData("", "internal T() { _ = Read(); WRITE }", "internal int Read() { CHECK return 0; }", false)]
        // (c) `this` handed out ahead of the write, and a method group.
        [InlineData("internal static class Bus { internal static void Take(T t) => _ = t.Read(); }", "internal T() { Bus.Take(this); WRITE }", "internal int Read() { CHECK return 0; }", false)]
        [InlineData("internal static class Bus { internal static void Take(System.Func<int> read) => _ = read(); }", "internal T() { Bus.Take(Read); WRITE }", "internal int Read() { CHECK return 0; }", false)]
        [InlineData("internal abstract class B { ~B() { _ = Read(); } internal abstract int Read(); }", "internal T() { WRITE }", "internal override int Read() { CHECK return 0; }", false)]
        // (e) a finalizer.
        [InlineData("", "internal T() { WRITE }", "~T() { _ = Read(); } internal int Read() { CHECK return 0; }", false)]
        // A lambda or a local function written ahead of the write, and after it.
        [InlineData("", "internal T() { System.Func<int> early = () => { CHECK return 0; }; WRITE _ = early(); }", "internal int Read() => 0;", false)]
        [InlineData("", "internal T() { WRITE System.Func<int> late = () => { CHECK return 0; }; _ = late(); }", "internal int Read() => 0;", true)]
        [InlineData("", "internal T() { _ = Early(); WRITE int Early() { CHECK return 0; } }", "internal int Read() => 0;", false)]
        [InlineData("", "internal T() { WRITE _ = Late(); int Late() { CHECK return 0; } }", "internal int Read() => 0;", true)]
        // An extension method is handed the object it is called on.
        [InlineData("internal static class X { internal static void Go(this T t) => _ = t.Read(); }", "internal T() { this.Go(); WRITE }", "internal int Read() { CHECK return 0; }", false)]
        [InlineData("internal static class X { internal static void Go(this T t) => _ = t.Read(); }", "internal T() { WRITE this.Go(); }", "internal int Read() { CHECK return 0; }", true)]
        public async Task OnlyAReaderThatCanRunEarlyKeepsItsCheck(string beside, string constructor, string reader, bool unneeded)
        {
            foreach ((string member, string write, string check) in Shapes)
            {
                // "class B " with its blank: "class Bus" is not a base class of T.
                string head = beside.Contains("class B ", StringComparison.Ordinal) ? " : B" : string.Empty;
                string body = " { " + member + " " + constructor + " " + reader + " }";
                string run = reader.StartsWith("private", StringComparison.Ordinal) ? "{ _ = new T(); return 0; }" : "=> new T().Read();";
                string source = beside + " internal sealed class T" + head + body.Replace("WRITE", write, StringComparison.Ordinal).Replace("CHECK", check, StringComparison.Ordinal)
                    + " public static class P { public static int Run() " + run + " }";
                var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
                Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
            }
        }

        // A field without readonly that only the constructor writes: no fact of it leaves the default out, so the check stays
        // whether the reader can run early or not.
        [Theory]
        [InlineData("", "internal T() { WRITE }")]
        [InlineData("internal abstract class B { protected B() { _ = Read(); } internal abstract int Read(); }", "internal T() { WRITE }")]
        [InlineData("", "internal T() { _ = Read(); WRITE }")]
        public async Task ACheckOfAPrivateFieldWithoutReadonlyStays(string beside, string constructor)
        {
            foreach ((string member, string write, string check) in Shapes)
            {
                bool based = beside.Contains("class B", StringComparison.Ordinal);
                string source = beside + " internal sealed class T" + (based ? " : B" : string.Empty) + " { "
                    + member.Replace("readonly ", string.Empty, StringComparison.Ordinal) + " " + constructor.Replace("WRITE", write, StringComparison.Ordinal)
                    + (based ? " internal override" : " internal") + " int Read() { " + check + " return 0; } }"
                    + " public static class P { public static int Run() { var t = new T(); return t.Read(); } }";
                var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
                Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
            }
        }

        // A library's base constructor can call back what overrides something of the library, and nothing else of ours.
        [Theory]
        [InlineData("protected override int Hook()", false)]
        [InlineData("internal int Read()", true)]
        public async Task ALibraryBaseRunsOnlyTheOverridesEarly(string signature, bool unneeded)
        {
            const string Library = "namespace Lib { public abstract class Base { protected Base() { _ = Hook(); } protected virtual int Hook() => 0; } }";
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Base", Library) } };
            string source = "internal sealed class T : Lib.Base { private readonly string _value; internal T() { _value = \"a\"; } "
                + signature + " { if (_value == null) { return 1; } return 0; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        // (d) the static twins.
        [Theory]
        [InlineData("static T() { _value = 4; }", true)]
        [InlineData("static T() { _ = Read(); _value = 4; }", false)]
        public async Task AStaticMemberReadByItsStaticConstructorAheadOfTheWrite(string constructor, bool unneeded)
        {
            string source = "internal static class T { private static readonly int _value; " + constructor
                + " internal static int Read() { if (_value == 0) { return 1; } return 0; } } public static class P { public static int Run() => T.Read(); }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
