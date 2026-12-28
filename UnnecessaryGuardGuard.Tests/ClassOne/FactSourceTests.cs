using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A message that names a fact says where the fact comes from: the callers, or the constant's declaration.</summary>
    public sealed class FactSourceTests
    {
        private const string Head = "using System;\ninternal static class C\n{\n";

        private const string Test = "if (n > 10) throw new InvalidOperationException();";

        [Theory]
        [InlineData("private static void M(int n)\n{\n" + Test + "\n}\npublic static void Use() => M(4);\n", "n is 4 (from the caller at File0.cs:8).")]
        [InlineData("private static void M(int n)\n{\n" + Test + "\n}\npublic static void Use() => M(4);\npublic static void Too() => M(4);\n", "n is 4 (from the callers at File0.cs:8, File0.cs:9).")]
        [InlineData("private const int Max = 10;\npublic static void M()\n{\nvar n = 4;\nif (n > Max) throw new InvalidOperationException();\n}\n", "n is 4; Max is 10 (declared at File0.cs:4).")]
        public async Task TheSourceIsNamedAsync(string members, string expected) =>
            Assert.Contains(expected, await MessageAsync(members).ConfigureAwait(true), StringComparison.Ordinal);

        [Theory]
        [InlineData("public static void M()\n{\nvar n = 4;\n" + Test + "\n}\n")]
        [InlineData("private static void M(int n)\n{\nn = 4;\n" + Test + "\n}\npublic static void Use() => M(4);\n")]
        [InlineData("private static void M(int n)\n{\nif (n != 4) return;\n" + Test + "\n}\npublic static void Use(int k) => M(k);\n")]
        public async Task AFactOfTheMethodItselfNamesNoCallerAsync(string members) =>
            Assert.DoesNotContain("from the caller", await MessageAsync(members).ConfigureAwait(true), StringComparison.Ordinal);

        private static async Task<string> MessageAsync(string members)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Head + members + "}\n").ConfigureAwait(true);
            return Assert.Single(
                all,
                d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)
                    && !d.GetMessage(CultureInfo.InvariantCulture).Contains("throws when", StringComparison.Ordinal))
                .GetMessage(CultureInfo.InvariantCulture);
        }
    }
}
