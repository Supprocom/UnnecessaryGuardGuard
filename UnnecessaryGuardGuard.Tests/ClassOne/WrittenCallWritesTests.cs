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
        // A static method and a creation run the type's static constructor first.
        [InlineData("private static C? Shared; private static class Other { static Other() { Shared!._s = null; } internal static void F() { } } private void Do() { Other.F(); }", false)]
        [InlineData("private static class Other { static Other() { } internal static void F() { } } private void Do() { Other.F(); }", true)]
        // The arguments of a primary constructor's base.
        [InlineData("private string? Take() { _s = null; return null; } private class Basis { internal Basis() { } internal Basis(string? s) { } } private sealed class D(C owner) : Basis(owner.Take()) { } private void Do() { _ = new D(this); }", false)]
        [InlineData("private class Basis { internal Basis() { } } private sealed class D(C owner) : Basis { internal C Owner => owner; } private void Do() { _ = new D(this); }", true)]
        // Disposing of an SDK object can dispose ours.
        [InlineData("private sealed class Sink : System.IDisposable { public void Dispose() { } } private void Do() { using var stream = new System.IO.MemoryStream(); }", false)]
        [InlineData("private void Do() { using var stream = new System.IO.MemoryStream(); }", true)]
        // Enumerating an SDK collection can enumerate ours.
        [InlineData("private sealed class Seq : System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() { yield break; } } private void Do() { foreach (var x in new System.Collections.ObjectModel.ReadOnlyCollection<int>(System.Array.Empty<int>())) { } }", false)]
        [InlineData("private void Do() { foreach (var x in new System.Collections.ObjectModel.ReadOnlyCollection<int>(System.Array.Empty<int>())) { } }", true)]
        // A partial property's setter is written where it is implemented; a generated one writes only its own field.
        [InlineData("private partial int Q { get; set; } private partial int Q { get => 0; set { _s = null; } } private void Do() { Q = 1; }", false)]
        [InlineData("private int Q { get; set; } private void Do() { Q = 1; }", true)]
        // A constructor another constructor chains to.
        [InlineData("private sealed class Helper { internal Helper(C owner) : this(owner, 0) { } private Helper(C owner, int x) { owner._s = null; } } private void Do() { _ = new Helper(this); }", false)]
        [InlineData("private sealed class Helper { internal Helper(C owner) : this(owner, 0) { } private Helper(C owner, int x) { _ = owner; } } private void Do() { _ = new Helper(this); }", true)]
        // An SDK base constructor runs what it is handed.
        [InlineData("private sealed class Seq(C owner) : System.Collections.Generic.IEnumerable<int> { public System.Collections.Generic.IEnumerator<int> GetEnumerator() { owner._s = null; yield break; } System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); } private sealed class Numbers : System.Collections.Generic.List<int> { internal Numbers(Seq s) : base(s) { } } private void Do() { _ = new Numbers(new Seq(this)); }", false)]
        [InlineData("private sealed class Numbers : System.Collections.Generic.List<int> { internal Numbers() : base(4) { } } private void Do() { _ = new Numbers(); }", true)]
        // An SDK struct over our type holds our objects.
        [InlineData("private sealed class Key(C owner) { public override int GetHashCode() { owner._s = null; return 0; } } private System.ArraySegment<Key> _keys; private void Do() { _ = new System.Collections.Generic.HashSet<Key>(_keys); }", false)]
        [InlineData("private System.ArraySegment<int> _keys; private void Do() { _ = new System.Collections.Generic.HashSet<int>(_keys); }", true)]
        // A static SDK setter is given an object of ours.
        [InlineData("private sealed class Mine : System.Globalization.CultureInfo { internal Mine() : base(\"en-US\") { } } private void Do() { System.Globalization.CultureInfo.CurrentCulture = new Mine(); }", false)]
        [InlineData("private void Do() { System.Environment.ExitCode = 1; }", true)]
        // A parallel query runs what it was built from.
        [InlineData("private void Do() { foreach (var x in System.Linq.ParallelEnumerable.Range(0, 1)) { } }", false)]
        [InlineData("private void Do() { foreach (var x in new System.Collections.Generic.List<int>()) { } }", true)]
        public async Task AFieldOutlivesACallOnlyWhereTheCallCannotWriteItAsync(string members, bool unneeded)
        {
            string source = "#nullable enable\ninternal sealed partial class C\n{\n    private string? _s;\n    " + members + "\n"
                + "    private void Reset() { Do(); }\n"
                + "    internal int M()\n    {\n        _s = \"a\";\n        Reset();\n        if (_s == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        // What a method returns of the object's fields: an override in a sealed class is the method that runs.
        [Theory]
        [InlineData("sealed ", true)]
        [InlineData("", false)]
        public async Task AnOverrideNothingCanReplaceReturnsWhatItsFieldHoldsAsync(string modifier, bool unneeded)
        {
            string source = "#nullable enable\ninternal abstract class B { internal abstract string? Get(); }\n"
                + "internal " + modifier + "class C : B\n{\n    private string? _s;\n    internal override string? Get() => _s;\n"
                + "    internal int M()\n    {\n        _s = \"a\";\n        var x = Get();\n        if (x == null) { return 0; }\n        return 1;\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
