using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A TimeSpan passed as a time limit is a limit like a number: a literal or TimeSpan.Zero is a finding unless the documentation of the API gives that value a
    /// meaning (DocumentedTimeouts).
    /// </summary>
    public sealed class TimeSpanLimitTests
    {
        private static async Task<string[]> FindingsAsync(string statement) =>
            (await AllAsync(statement).ConfigureAwait(true)).Select(d => d.Id).ToArray();

        private static async Task<Diagnostic[]> AllAsync(string statement)
        {
            var source = "using System;\nusing System.Threading;\nusing System.Threading.Tasks;\npublic static class C\n{\n    public static void M(CancellationTokenSource s, Task t, WaitHandle h, Thread th, SemaphoreSlim sem, object o)\n    {\n        " + statement + "\n    }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).ToArray();
        }

        [Theory]
        [InlineData("s.CancelAfter(TimeSpan.Zero);")]
        [InlineData("s.CancelAfter(TimeSpan.FromSeconds(0));")]
        [InlineData("s.CancelAfter(new TimeSpan(0));")]
        [InlineData("s.CancelAfter(default(TimeSpan));")]
        [InlineData("s.CancelAfter(TimeSpan.FromMilliseconds(5));")]
        [InlineData("s.CancelAfter(TimeSpan.FromMilliseconds(-1));")]
        [InlineData("_ = Task.Delay(TimeSpan.Zero);")]
        [InlineData("_ = t.Wait(TimeSpan.Zero);")]
        [InlineData("_ = th.Join(TimeSpan.Zero);")]
        [InlineData("_ = new System.Collections.Concurrent.BlockingCollection<int>().TryTake(out _, TimeSpan.Zero);")]
        [InlineData("_ = h.WaitOne(TimeSpan.FromMilliseconds(250));")]
        [InlineData("_ = new Timer(_ => { }, null, TimeSpan.Zero, TimeSpan.Zero);")]
        [InlineData("_ = new Timer(_ => { }, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30));")]
        [InlineData("new Timer(_ => { }, null, 1000, 500).Change(0, 250);")]
        [InlineData("_ = th.Join(TimeSpan.FromSeconds(0));")]
        [InlineData("_ = th.Join(TimeSpan.FromSeconds(-1));")]
        public async Task AnUndocumentedTimeSpanLimitIsAFindingAsync(string statement) =>
            Assert.NotEmpty(await FindingsAsync(statement).ConfigureAwait(true));

        [Theory]
        [InlineData("_ = h.WaitOne(TimeSpan.Zero);")]
        [InlineData("_ = h.WaitOne(TimeSpan.FromSeconds(0));")]
        [InlineData("_ = new System.Diagnostics.Process().WaitForExit(TimeSpan.Zero);")]
        [InlineData("_ = h.WaitOne(new TimeSpan(0, 0, 0));")]
        [InlineData("_ = new Timer(_ => { }, null, TimeSpan.Zero, Timeout.InfiniteTimeSpan);")]
        [InlineData("new Timer(_ => { }, null, Timeout.Infinite, Timeout.Infinite).Change(0, Timeout.Infinite);")]
        [InlineData("_ = th.Join(Timeout.InfiniteTimeSpan);")]
        [InlineData("_ = h.WaitOne(Timeout.InfiniteTimeSpan);")]
        [InlineData("_ = sem.Wait(TimeSpan.Zero);")]
        [InlineData("_ = Monitor.TryEnter(o, TimeSpan.Zero);")]
        [InlineData("_ = Task.Delay(Timeout.InfiniteTimeSpan);")]
        [InlineData("_ = t.Wait(Timeout.InfiniteTimeSpan);")]
        [InlineData("s.CancelAfter(Timeout.InfiniteTimeSpan);")]
        public async Task ADocumentedTimeSpanLimitIsNotAFindingAsync(string statement) =>
            Assert.Empty(await FindingsAsync(statement).ConfigureAwait(true));

        [Theory]
        [InlineData("_ = new System.Diagnostics.Process().WaitForExit(TimeSpan.FromMilliseconds(-1));")]
        [InlineData("_ = h.WaitOne(TimeSpan.FromMilliseconds(-1));")]
        [InlineData("_ = h.WaitOne(new TimeSpan(0, 0, 0, 0, -1));")]
        [InlineData("_ = th.Join(TimeSpan.FromMilliseconds(-1));")]
        [InlineData("_ = new Timer(_ => { }, null, TimeSpan.FromMilliseconds(-1), TimeSpan.FromMilliseconds(-1));")]
        public async Task ADocumentedInfiniteWrittenAsANumberIsAnInformationAsync(string statement)
        {
            var found = await AllAsync(statement).ConfigureAwait(true);
            Assert.NotEmpty(found);
            Assert.All(found, d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }
    }
}
