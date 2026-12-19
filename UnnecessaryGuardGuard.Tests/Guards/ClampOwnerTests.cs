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
        private static async Task<string[]> FindingsAsync(string owner)
        {
            var source = "using System;\npublic static class MyMath { public static int Clamp(int value, int low, int high) => value; }\npublic static class C\n{\n    public static int M(int x) { return " + owner + ".Clamp(x, 0, 10); }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG3", StringComparison.Ordinal) && !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).Select(d => d.Id).ToArray();
        }

        [Fact]
        public async Task MathClampIsAClampNarrowingAsync() => Assert.Contains("UGG3104", await FindingsAsync("Math").ConfigureAwait(true), StringComparer.Ordinal);

        [Fact]
        public async Task AUserClassMethodCalledClampIsNotAClampNarrowingAsync() => Assert.DoesNotContain("UGG3104", await FindingsAsync("MyMath").ConfigureAwait(true), StringComparer.Ordinal);
    }
}
