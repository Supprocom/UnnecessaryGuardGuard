using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A value that is no finding because .NET gives it its meaning is an Information that names it, not silence.</summary>
    public sealed class DotNetValueInformationTests
    {
        [Theory]
        [InlineData("public static void M(int x) { if (x == int.MaxValue) throw new ArgumentException(\"e\"); }", "This is int.MaxValue, a value .NET")]
        [InlineData("public static void M(long x) { if (x > long.MaxValue - 8L) throw new ArgumentException(\"e\"); }", "This is long.MaxValue, a value .NET")]
        [InlineData("public static void M(int x) { if (x != System.Threading.Timeout.Infinite) Console.WriteLine(x); }", "This is System.Threading.Timeout.Infinite, a value .NET")]
<<<<<<< HEAD
        [InlineData("public static int M(int? x) => x ?? int.MaxValue;", "This is int.MaxValue, a value .NET")]
        [InlineData("private static void Take(int[] a, int max = int.MaxValue) { if (a.Length > max) throw new ArgumentException(\"e\"); }\npublic static void M(int[] a) => Take(a);", "This is int.MaxValue, a value .NET")]
=======
        [InlineData("public static void M(int x) { if (x < 0) throw new ArgumentException(\"e\"); }", "This is 0, where indexes start, a value .NET")]
        [InlineData("public static void M(int[] a) { if (a.Length <= 0) throw new ArgumentException(\"e\"); }", "This is 0, where indexes start, a value .NET")]
>>>>>>> parent of f73327c (refactor: take the Information for a literal zero bound out, to come back as a commit of its own (unbuilt))
        public async Task TheValueIsNamedAsync(string members, string expected)
        {
            var all = await RunAsync(members).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).ToList();

            Assert.Contains(found, d => d.GetMessage(CultureInfo.InvariantCulture).StartsWith(expected, StringComparison.Ordinal));
            Assert.All(found.Where(d => d.GetMessage(CultureInfo.InvariantCulture).StartsWith(expected, StringComparison.Ordinal)), d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }

        [Fact]
        public Task TheStrictHarnessComparesTheInformationAsync() =>
            AnalyzerHarness.VerifyStrictAsync(Wrap("public static bool M(int x) => x == {|UGG7001:int.MaxValue|};"));

        [Fact]
        public Task TheUsualHarnessLeavesTheInformationOutAsync() =>
            VerifyAsync("public static bool M(int x) => x == int.MaxValue;");

        // A zero that is a value and not a bound, and an enum member, stay silent.
        [Theory]
        [InlineData("public static int M() { var total = 0; return total; }")]
        [InlineData("public static void M(int[] a) { if (a.Length == 0) throw new ArgumentException(\"e\"); }")]
        [InlineData("public static void M(StringComparison c) { if (c == StringComparison.Ordinal) Console.WriteLine(c); }")]
        [InlineData("public static void M(double d) { if (d > 0.0) Console.WriteLine(d); }")]
        public async Task OtherValuesStaySilentAsync(string members)
        {
            var all = await RunAsync(members).ConfigureAwait(true);

            Assert.DoesNotContain(all, d => d.GetMessage(CultureInfo.InvariantCulture).Contains("a value .NET gives a meaning here", StringComparison.Ordinal));
        }
    }
}
