using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Code runs where no call is written, and a check of a field after it is as needed as after a call.</summary>
    [Trait("Area", "CodeNobodyCalls")]
    public sealed class CodeNobodyCallsTests
    {
        [Theory]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void M(System.Collections.BitArray bits)\n{\nif (bits.Count == 0) { return; }\nbits.Length = 0;\nif (bits.Count == 0) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static int operator +(C c, int x) { c._name = null; return x; }\npublic void M()\n{\nif (_name == null) { return; }\nint sum = this + 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static int operator -(C c) { c._name = null; return 0; }\npublic void M()\n{\nif (_name == null) { return; }\nint sum = -this;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static implicit operator int(C c) { c._name = null; return 0; }\npublic void M()\n{\nif (_name == null) { return; }\nint number = this;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic override string ToString() { _name = null; return string.Empty; }\npublic void M()\n{\nif (_name == null) { return; }\nvar text = $\"{this}\";\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic override string ToString() { _name = null; return string.Empty; }\npublic void M()\n{\nif (_name == null) { return; }\nvar text = \"a\" + this;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void Deconstruct(out int a, out int b) { _name = null; a = 0; b = 0; }\npublic void M()\n{\nif (_name == null) { return; }\nvar (a, b) = this;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void Deconstruct(out int a, out int b) { _name = null; a = 0; b = 0; }\npublic void M()\n{\nif (_name == null) { return; }\nbool both = this is (1, 2);\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic int Length { get { _name = null; return 1; } }\npublic int this[int i] => i;\npublic void M()\n{\nif (_name == null) { return; }\nvar first = this[^1];\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\nprivate int Value { set { _name = null; } }\npublic void M()\n{\nif (_name == null) { return; }\nValue = 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic System.Collections.Generic.IEnumerable<int> M()\n{\nif (_name == null) { yield break; }\nyield return 1;\nif (_name == null) { yield break; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic async System.Threading.Tasks.Task M()\n{\nif (_name == null) { return; }\nawait System.Threading.Tasks.Task.Yield();\nif (_name == null) { return; }\nUse();\n}")]
        public async Task ACheckAfterCodeThatCanClearTheFieldIsNotCalledUnnecessaryAsync(string members) =>
            Assert.False(await ReportsAsync(members).ConfigureAwait(true));

        // Nothing runs between: the second check stays reported. From the third on, each is a row above with only the code that runs taken out.
        [Theory]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void M()\n{\nif (_name == null) { return; }\nvar sum = 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void M()\n{\nif (_name == null) { return; }\nvar text = $\"{1}\" + 2;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void M(System.Collections.BitArray bits)\n{\nif (bits.Count == 0) { return; }\nvar sum = 1;\nif (bits.Count == 0) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static int operator +(C c, int x) { c._name = null; return x; }\npublic void M()\n{\nif (_name == null) { return; }\nint sum = 1 + 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static int operator -(C c) { c._name = null; return 0; }\npublic void M()\n{\nif (_name == null) { return; }\nint sum = -1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic static implicit operator int(C c) { c._name = null; return 0; }\npublic void M()\n{\nif (_name == null) { return; }\nint number = 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic override string ToString() { _name = null; return string.Empty; }\npublic void M()\n{\nif (_name == null) { return; }\nvar text = \"a\" + 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void Deconstruct(out int a, out int b) { _name = null; a = 0; b = 0; }\npublic void M()\n{\nif (_name == null) { return; }\nvar (a, b) = (1, 2);\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic void Deconstruct(out int a, out int b) { _name = null; a = 0; b = 0; }\npublic void M()\n{\nif (_name == null) { return; }\nbool both = (1, 2) is (1, 2);\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic int Length { get { _name = null; return 1; } }\npublic int this[int i] => i;\npublic void M()\n{\nif (_name == null) { return; }\nvar first = (new int[1])[^1];\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\nprivate int Value { set { _name = null; } }\npublic void M()\n{\nif (_name == null) { return; }\nvar value = 1;\nif (_name == null) { return; }\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic System.Collections.Generic.IEnumerable<int> M()\n{\nif (_name == null) { yield break; }\nvar sum = 1;\nif (_name == null) { yield break; }\nyield return sum;\nUse();\n}")]
        [InlineData("private string? _name;\npublic void Name(string? name) { _name = name; }\npublic async System.Threading.Tasks.Task M()\n{\nif (_name == null) { return; }\nvar sum = 1;\nif (_name == null) { return; }\nawait System.Threading.Tasks.Task.Yield();\nUse();\n}")]
        public async Task ACheckNothingCanHaveUndoneIsReportedAsync(string members) =>
            Assert.True(await ReportsAsync(members).ConfigureAwait(true));

        // True when a finding that calls a check unnecessary is on the line of the last check that leaves.
        private static async Task<bool> ReportsAsync(string members)
        {
            var source = Wrap(members);
            var line = Array.FindLastIndex(source.Split('\n'), text => text.StartsWith("if (_name == null)", StringComparison.Ordinal) || text.StartsWith("if (bits.Count", StringComparison.Ordinal));
            Assert.True(line >= 0, members);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005" && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }
    }
}
