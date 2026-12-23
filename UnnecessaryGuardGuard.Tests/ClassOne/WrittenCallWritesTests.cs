using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A private field stays known across a written call only where nothing the call runs can write it.</summary>
    [Trait("Area", "HiddenCode")]
    public sealed class WrittenCallWritesTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005" };

        // `Reset` runs `Do`, and `Do` writes the field or does not.
        [Theory]
        // A setter with a body.
        [InlineData("private string? Name { set { _s = null; } } private void Do() { Name = null; }", false)]
        [InlineData("private string? Name { set { _ = value; } } private void Do() { Name = null; }", true)]
        // A getter with a body.
        [InlineData("private int Length { get { _s = null; return 0; } } private void Do() { _ = Length; }", false)]
        [InlineData("private int Length { get { return 0; } } private void Do() { _ = Length; }", true)]
        // A constructor, and an initializer it runs.
        [InlineData("private sealed class Helper { internal Helper(C owner) { owner._s = null; } } private void Do() { _ = new Helper(this); }", false)]
        [InlineData("private sealed class Helper { internal Helper(C owner) { _ = owner; } } private void Do() { _ = new Helper(this); }", true)]
        // An operator of our own.
        [InlineData("public static C operator -(C c) { c._s = null; return c; } private void Do() { _ = -this; }", false)]
        [InlineData("public static C operator -(C c) { return c; } private void Do() { _ = -this; }", true)]
        // A ToString in a string.
        [InlineData("public override string ToString() { _s = null; return \"c\"; } private void Do() { _ = \"x\" + this; }", false)]
        [InlineData("public override string ToString() { return \"c\"; } private void Do() { _ = \"x\" + this; }", true)]
        // A static constructor.
        [InlineData("private static class Other { internal static int X; static Other() { Shared!._s = null; } } private static C? Shared; private void Do() { _ = Other.X; }", false)]
        [InlineData("private static class Other { internal static int X; static Other() { } } private void Do() { _ = Other.X; }", true)]
        public async Task AFieldOutlivesACallOnlyWhereTheCallCannotWriteItAsync(string members, bool unneeded)
        {
            string source = "#nullable enable\ninternal sealed class C\n{\n    private string? _s;\n    " + members + "\n"
                + "    private void Reset() { Do(); }\n"
                + "    internal int M()\n    {\n        _s = \"a\";\n        Reset();\n        if (_s == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
