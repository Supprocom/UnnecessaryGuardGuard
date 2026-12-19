using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class ZzZeroProbeTests
    {
        [Theory]
        [InlineData("public static System.Threading.Tasks.Task M() { return System.Threading.Tasks.Task.Delay(0); }")]
        [InlineData("public static bool M(System.Threading.Tasks.Task t) { return t.Wait(0); }")]
        [InlineData("public static bool M(System.Threading.SemaphoreSlim s) { return s.Wait(0); }")]
        [InlineData("public static void M(System.Threading.CancellationTokenSource s) { s.CancelAfter(System.TimeSpan.Zero); }")]
        [InlineData("public static bool M(System.Threading.WaitHandle h) { return h.WaitOne(0); }")]
        [InlineData("public static bool M(System.Diagnostics.Process p) { return p.WaitForExit(0); }")]
        public async Task ProbeAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).Select(d => d.Id + ":" + d.Severity).ToArray();
            Assert.True(found.Length == 0, member + " => " + string.Join(",", found));
        }
    }
}
