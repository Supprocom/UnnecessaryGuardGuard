using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A limit whose reaching is only counted is on record where the count is said on every path after it.</summary>
    public sealed class CountedLimitTests
    {
        private const string Loop = "foreach (var item in items) { if (item > 100) { skipped++; continue; } kept.Add(item); }";

        private const string Load = "public static void M(IEnumerable<int> items, List<int> kept, TextWriter target) { var skipped = 0; ";

        [Theory]
        [InlineData("try { " + Loop + " } finally { skipped = 0; } Console.WriteLine(skipped); }")]
        [InlineData("var seen = 0; " + Loop + " (skipped, seen) = (0, 0); Console.WriteLine($\"{skipped} of {seen}\"); }")]
        [InlineData(Loop + " Interlocked.Exchange(ref skipped, 0); Console.WriteLine(skipped); }")]
        [InlineData(Loop + " try { target.Flush(); } catch (IOException) { return; } Console.WriteLine(skipped); }")]
        [InlineData(Loop + " if (skipped == 0) { Console.WriteLine(\"all\"); } }")]
        [InlineData(Loop + " if (kept.Count > 0) { Report(); } void Report() => Console.WriteLine(skipped); }")]
        public async Task ACountThatIsNotAlwaysSaidLeavesTheLimitSilentAsync(string body)
        {
            var all = await RunAsync(Load + body).ConfigureAwait(true);
            Assert.Contains(all, d => IsLimit(d));
            Assert.DoesNotContain(all, d => string.Equals(d.Id, "UGG7006", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("try { " + Loop + " } finally { Console.WriteLine(skipped); } }")]
        [InlineData("try { " + Loop + " } finally { kept.Clear(); } Console.WriteLine(skipped); }")]
        public async Task ACountThatIsSaidRecordsTheLimitAsync(string body)
        {
            var all = await RunAsync(Load + body).ConfigureAwait(true);
            Assert.DoesNotContain(all, d => IsLimit(d));
        }

        private static bool IsLimit(Diagnostic diagnostic) =>
            diagnostic.Severity == DiagnosticSeverity.Warning && string.Equals(diagnostic.Id, "UGG7001", StringComparison.Ordinal);
    }
}
