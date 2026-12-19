using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>Timeout.Infinite and Timeout.InfiniteTimeSpan are .NET-defined values, not limits. The arm that named them once (IsTimeoutInfiniteField) was removed: with it forced off, every one of these stayed findings-free.</summary>
    public sealed class InfiniteTimeoutTests
    {
        [Theory]
        [InlineData("public static int M(int? t) { return t ?? System.Threading.Timeout.Infinite; }")]
        [InlineData("public static System.TimeSpan M(System.TimeSpan? t) { return t ?? System.Threading.Timeout.InfiniteTimeSpan; }")]
        [InlineData("public static void M(System.Threading.CancellationTokenSource s, int t = System.Threading.Timeout.Infinite) { s.CancelAfter(t); }")]
        [InlineData("public static bool M(int t) { return t != System.Threading.Timeout.Infinite; }")]
        [InlineData("public static bool M(int t) { return t < System.Threading.Timeout.Infinite; }")]
        [InlineData("public static int M(int t) { return System.Math.Min(t, System.Threading.Timeout.Infinite); }")]
        [InlineData("public static int M(int t, int limit) { return System.Math.Clamp(t, System.Threading.Timeout.Infinite, limit); }")]
        [InlineData("public static int M(int t) { return t < 0 ? System.Threading.Timeout.Infinite : t; }")]
        [InlineData("public static int M(int t, int limit) { if (t > limit) { t = System.Threading.Timeout.Infinite; } return t; }")]
        [InlineData("public sealed class Cfg { public int T { get; init; } = System.Threading.Timeout.Infinite; }")]
        public async Task InfiniteTimeoutIsNotAFindingAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var n = all.Count(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
            Assert.True(n == 0, "UGG7xxx count " + n + " for " + member);
        }
    }
}
