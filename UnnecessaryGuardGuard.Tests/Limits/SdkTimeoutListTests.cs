using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A timeout or a size is one the SDK's list names by exact ID, or one the use of a value shows; a parameter's name says nothing.</summary>
    public sealed class SdkTimeoutListTests
    {
        private static async Task<bool> ReportsAsync(string members)
        {
            var source = "public static class C\n{\n    " + members + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(false);
            return all.Any(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("public static void M(System.Net.Sockets.Socket s) { s.Close(5); }", true)]
        [InlineData("public static void M(System.Net.ServicePoint p) { p.ConnectionLeaseTimeout = 5; }", true)]
        [InlineData("public static void M() { System.Net.ServicePointManager.DnsRefreshTimeout = 5; }", true)]
        [InlineData("public static void M() { System.Threading.Thread.SpinWait(5); }", false)]
        [InlineData("private static void Own(int timeout) { _ = timeout; } public static void M() { Own(5); }", false)]
        [InlineData("private static void Own(int timeout) { System.Threading.Thread.Sleep(timeout); } public static void M() { Own(5); }", true)]
        public async Task OnlyAListedMemberOrAUseMakesATimeoutAsync(string members, bool reported) =>
            Assert.Equal(reported, await ReportsAsync(members).ConfigureAwait(true));

        [Theory]
        [InlineData("public static object M() => new System.Collections.Generic.List<int>(5);", true)]
        [InlineData("private sealed class Own { internal Own(int capacity) { _ = capacity; } } public static object M() => new Own(5);", false)]
        public async Task OnlyAListedParameterMakesASizeAsync(string members, bool reported) =>
            Assert.Equal(reported, await ReportsAsync(members).ConfigureAwait(true));
    }
}
