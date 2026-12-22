using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A timeout value is exempt where the documentation of the API defines it (Task.Delay and Task.Wait take -1, WaitOne takes 0 and -1). CancelAfter has no such sentence, so its 0 and -1 are findings.</summary>
    public sealed class TimeoutMeaningTests
    {
        [Theory]
        [InlineData("public static System.Threading.Tasks.Task M() { return System.Threading.Tasks.Task.Delay(-1); }")]
        [InlineData("public static bool M(System.Threading.Tasks.Task t) { return t.Wait(-1); }")]
        [InlineData("public static bool M(System.Threading.WaitHandle h) { return h.WaitOne(0); }")]
        [InlineData("public static bool M(System.Threading.SemaphoreSlim s) { return s.Wait(0); }")]
        [InlineData("public static bool M(System.Threading.SemaphoreSlim s) { return s.Wait(-1); }")]
        [InlineData("public static bool M(object o) { return System.Threading.Monitor.TryEnter(o, 0); }")]
        [InlineData("public static bool M(System.Diagnostics.Process p) { return p.WaitForExit(0); }")]
        [InlineData("public static bool M(object o) { return System.Threading.Monitor.Wait(o, 0); }")]
        [InlineData("public static bool M(object o) { return System.Threading.Monitor.Wait(o, -1); }")]
        [InlineData("public static bool M(System.Diagnostics.Process p) { return p.WaitForExit(-1); }")]
        [InlineData("public static bool M(System.Threading.Thread t) { return t.Join(-1); }")]
        public async Task DocumentedTimeoutValuesAreAtMostAnInformationAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var found = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).Select(d => d.Id + ":" + d.Severity).ToArray();
            // A 0 stays silent; a -1 that .NET defines is an Information.
            var expected = member.Contains("-1", StringComparison.Ordinal) ? new[] { "UGG7001:Info" } : Array.Empty<string>();
            Assert.True(expected.SequenceEqual(found, StringComparer.Ordinal), member + " => " + string.Join(",", found));
        }

        [Theory]
        [InlineData("s.CancelAfter(0);")]
        [InlineData("s.CancelAfter(-1);")]
        [InlineData("System.Threading.Tasks.Task.Delay(0);")]
        [InlineData("System.Threading.Tasks.Task.Run(() => 1).Wait(0);")]
        [InlineData("System.Threading.Thread.CurrentThread.Join(0);")]
        [InlineData("System.Threading.SpinWait.SpinUntil(() => true, -1);")]
        public async Task UndocumentedTimeoutValuesAreFindingsAsync(string call)
        {
            var source = "public static class C\n{\n    public static void M(System.Threading.CancellationTokenSource s) { " + call + " }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);

            Assert.Contains(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }
    }
}
