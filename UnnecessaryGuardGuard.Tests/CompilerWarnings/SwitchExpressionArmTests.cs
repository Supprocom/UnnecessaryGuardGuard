using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CompilerWarnings
{
    /// <summary>The compiler demands an arm of a switch expression that lacks a case, and UGG says nothing against it.</summary>
    public sealed class SwitchExpressionArmTests
    {
        private const string Enums = "#nullable enable\ninternal enum E { A, B }\ninternal enum F { A, B, C }\ninternal static class C\n{\n";

        private const string EnumUse = "\n    internal static int Use() => M(E.A) + M(E.B) + N(F.A) + N(F.B);\n}\n";

        private const string Discard = "_ => throw new System.ArgumentOutOfRangeException(nameof(e)),";

        private const string AllNamed = "private static int M(E e) => e switch { E.A => 1, E.B => 2, " + Discard + " };\n";

        private const string NotAllNamed = "private static int N(F e) => e switch { F.A => 1, F.B => 2, " + Discard + " };\n";

        private const string Unused = "private static int N(F f) => 0;\n";

        private const string UnusedM = "private static int M(E e) => 0;\n";

        [Theory]
        [InlineData(AllNamed + Unused, Discard, "CS8524")]
        [InlineData(UnusedM + NotAllNamed, Discard, "CS8509")]
        [InlineData("private static int M(E e) => e switch { E.A => 1, E.B => 2, };\n" + Unused, "E.B => 2,", "CS8509")]
        public async Task UggReportsNothingOnTheArmTheCompilerDemandsAsync(string members, string arm, string id)
        {
            var source = Enums + members + EnumUse;
            var without = source.Replace(arm, string.Empty, StringComparison.Ordinal);

            Assert.DoesNotContain(CompilerIds(source), found => string.Equals(found, id, StringComparison.Ordinal));
            Assert.Contains(id, CompilerIds(without), StringComparer.Ordinal);
            Assert.False(await CallsItUnnecessaryAsync(source, arm).ConfigureAwait(true));
        }

        private static IEnumerable<string> CompilerIds(string source) =>
            AnalyzerHarness.Compile(HarnessOptions.Default, source).GetDiagnostics(TestContext.Current.CancellationToken).Select(found => found.Id);

        private static async Task<bool> CallsItUnnecessaryAsync(string source, string code)
        {
            var span = new TextSpan(source.IndexOf(code, StringComparison.Ordinal), code.Length);
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return found.Any(d => d.Id is ['U', 'G', 'G', '1' or '2', ..] && d.Location.SourceSpan.IntersectsWith(span));
        }
    }
}
