using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>Timeout.Infinite and Timeout.InfiniteTimeSpan are .NET-defined values, not limits: no warning, and where one is compared, passed or used as a fallback an Information names it.</summary>
    public sealed class InfiniteTimeoutTests
    {
        private const string Infinite = "System.Threading.Timeout.Infinite";

        private const string InfiniteTimeSpan = "System.Threading.Timeout.InfiniteTimeSpan";

        [Theory]
        [InlineData("public static int M(int? t) { return t ?? System.Threading.Timeout.Infinite; }", Infinite)]
        [InlineData("public static System.TimeSpan M(System.TimeSpan? t) { return t ?? System.Threading.Timeout.InfiniteTimeSpan; }", InfiniteTimeSpan)]
        [InlineData("public static void M(System.Threading.CancellationTokenSource s, int t = System.Threading.Timeout.Infinite) { s.CancelAfter(t); }", Infinite)]
        [InlineData("public static bool M(int t) { return t != System.Threading.Timeout.Infinite; }", Infinite)]
        [InlineData("public static bool M(int t) { return t < System.Threading.Timeout.Infinite; }", Infinite)]
        [InlineData("public static int M(int t) { return System.Math.Min(t, System.Threading.Timeout.Infinite); }", Infinite)]
        [InlineData("public static int M(int t, int limit) { return System.Math.Clamp(t, System.Threading.Timeout.Infinite, limit); }", Infinite)]
        [InlineData("public static int M(int t, int limit) { if (t > limit) { t = System.Threading.Timeout.Infinite; } return t; }", Infinite)]
        public async Task AnInfiniteTimeoutIsNoWarningAndTheDotNetValueIsNamedAsync(string member, string named)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))
                .Select(d => d.Id + " " + d.Severity + ": " + d.GetMessage(CultureInfo.InvariantCulture));

            Assert.Equal(
                new[] { "UGG7001 Info: This is " + named + ", a value .NET gives a meaning here; consider whether that meaning is the one you intend." },
                found,
                StringComparer.Ordinal);
        }

        [Theory]
        [InlineData("public static int M(int t) { return t < 0 ? System.Threading.Timeout.Infinite : t; }")]
        [InlineData("public static int M(int t) { if (t < 0) t = System.Threading.Timeout.Infinite; return t; }")]
        public async Task AnInfiniteTimeoutHandedOutAfterACheckIsNamedBesideTheZeroAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))
                .Select(d => d.GetMessage(CultureInfo.InvariantCulture))
                .OrderBy(message => message, StringComparer.Ordinal);

            Assert.Equal(
                new[]
                {
                    "This is 0, where indexes start, a value .NET gives a meaning here; consider whether that meaning is the one you intend.",
                    "This is " + Infinite + ", a value .NET gives a meaning here; consider whether that meaning is the one you intend.",
                },
                found,
                StringComparer.Ordinal);
        }

        [Theory]
        [InlineData("public sealed class Cfg { public int T { get; init; } = System.Threading.Timeout.Infinite; }")]
        public async Task AnInfiniteTimeoutThatIsOnlyStoredIsNotAFindingAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var n = all.Count(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
            Assert.True(n == 0, "UGG7xxx count " + n + " for " + member);
        }
    }
}
