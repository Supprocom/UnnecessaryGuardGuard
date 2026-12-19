using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>A clamp is System.Math.Clamp (found by the full name of its type); a method of a user class that is also called Clamp is no clamp.</summary>
    public sealed class ClampOwnerTests
    {
        private static async Task<string[]> FindingsAsync(string owner, string shape)
        {
            var body = shape switch
            {
                "return" => "return " + owner + ".Clamp(x, lo, hi);",
                "guard" => "if (" + owner + ".Clamp(x, lo, hi) > hi) { throw new ArgumentException(\"x\"); } return x;",
                "loop" => "var sum = 0; for (var i = 0; i < x; i++) { sum += " + owner + ".Clamp(i, lo, hi); } return sum;",
                _ => "var y = " + owner + ".Clamp(x, 0, 10); return y;",
            };
            var source = "using System;\npublic static class MyMath { public static int Clamp(int value, int low, int high) => value; }\npublic static class C\n{\n    public static int M(int x, int lo, int hi) { " + body + " }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).Select(d => d.Id).ToArray();
        }

        [Theory]
        [InlineData("return")]
        [InlineData("guard")]
        [InlineData("loop")]
        [InlineData("literal")]
        public async Task AUserClassMethodCalledClampGivesNoFindingOfAnyIdAsync(string shape) =>
            Assert.Empty(await FindingsAsync("MyMath", shape).ConfigureAwait(true));

        [Theory]
        [InlineData("return")]
        [InlineData("guard")]
        [InlineData("loop")]
        [InlineData("literal")]
        public async Task MathClampGivesAFindingInTheSameShapeAsync(string shape) =>
            Assert.NotEmpty(await FindingsAsync("Math", shape).ConfigureAwait(true));
    }
}
