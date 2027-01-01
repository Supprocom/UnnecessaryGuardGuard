using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>One row per member of the bound positions B1 to B4 (spec 20.2): flagged with a literal, and with a configured value at most asked for a log or a throw.</summary>
    public sealed class BoundMemberTests
    {
        [Theory]
        [InlineData("var r = seq.Take(#B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = seq.TakeLast(#B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = seq.Skip(#B#);", "16", "o.Max")]
        [InlineData("var r = seq.SkipLast(#B#);", "16", "o.Max")]
        [InlineData("var r = seq.Chunk(#B#);", "16", "o.Max")]
        [InlineData("var r = seq.AsQueryable().Take(#B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = list.GetRange(0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("list.RemoveRange(0, #B#);", "16", "o.Max")]
        [InlineData("CollectionsMarshal.SetCount(list, #B#);", "16", "o.Max")]
        [InlineData("var r = seq.Where((x, i) => i < #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = seq.TakeWhile((x, i) => i < #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = seq.SkipWhile((x, i) => i < #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = seq.Select((x, i) => i < #B# ? x : 0);", "16", "{|UGG7006:o.Max|}")]
        public Task SequenceCapsAndCutsAsync(string statement, string literal, string configured) => RowAsync(statement, literal, configured);

        [Theory]
        [InlineData("for (var i = 0; i < #B#; i++) { list.Add(i); }", "1024", "{|UGG7006:o.Max|}")]
        [InlineData("var sum = 0; for (var i = 0; i < #B#; i++) { sum += a[i]; }", "1024", "{|UGG7006:o.Max|}")]
        [InlineData("var n = 0; while (n < #B#) { list.Add(n); n++; }", "1024", "{|UGG7006:o.Max|}")]
        [InlineData("var k = 0; do { list.Add(k); k++; } while (k < #B#);", "1024", "{|UGG7006:o.Max|}")]
        [InlineData("foreach (var i in Enumerable.Range(0, #B#)) { list.Add(i); }", "1024", "o.Max")]
        [InlineData("Parallel.For(0, #B#, i => { });", "1024", "o.Max")]
        [InlineData("Parallel.ForEach(Enumerable.Range(0, #B#), i => { });", "1024", "o.Max")]
        public Task LoopsOverDataAsync(string statement, string literal, string configured) => RowAsync(statement, literal, configured);

        [Theory]
        [InlineData("var r = bytes.AsSpan(0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = bytes.AsMemory(0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = sp.Slice(0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = s.Substring(0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = s.Remove(#B#);", "16", "o.Max")]
        [InlineData("var r = bytes[..#B#];", "32", "{|UGG7006:o.Max|}")]
        [InlineData("var r = bytes[1..#B#];", "32", "{|UGG7006:o.Max|}")]
        [InlineData("var r = new Span<byte>(bytes, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = new ReadOnlySpan<byte>(bytes, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = new Memory<byte>(bytes, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = new ReadOnlyMemory<byte>(bytes, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("var r = new ArraySegment<byte>(bytes, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("Array.Copy(bytes, dst, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("Array.Copy(bytes, 0, dst, 0, #B#);", "16", "{|UGG7006:o.Max|}")]
        [InlineData("list.CopyTo(0, dst2, 0, #B#);", "16", "o.Max")]
        [InlineData("Buffer.BlockCopy(bytes, 0, dst, 0, #B#);", "16", "o.Max")]
        [InlineData("var r = Encoding.UTF8.GetString(bytes, 0, #B#);", "16", "o.Max")]
        [InlineData("Array.Resize(ref bytes, #B#);", "16", "o.Max")]
        [InlineData("st.SetLength(#B#);", "4096", "o.Max")]
        [InlineData("sb.Length = #B#;", "16", "o.Max")]
        public Task TruncationAsync(string statement, string literal, string configured) => RowAsync(statement, literal, configured);

        [Theory]
        [InlineData("cts.CancelAfter(#B#);", "TimeSpan.FromSeconds(120)", "o.Wait")]
        [InlineData("cts.CancelAfter(#B#);", "5000", "o.Max")]
        [InlineData("var r = new CancellationTokenSource(#B#);", "5000", "o.Max")]
        [InlineData("var r = t.Wait(#B#);", "TimeSpan.FromSeconds(30)", "o.Wait")]
        [InlineData("p.WaitForExit(#B#);", "5000", "o.Max")]
        [InlineData("Net.Fetch(#B#);", "TimeSpan.FromSeconds(30)", "o.Wait")]
        [InlineData("var r = Task.WhenAny(t, Task.Delay(#B#));", "5000", "o.Max")]
        public Task TimeLimitsAndRetriesAsync(string statement, string literal, string configured) => RowAsync(statement, literal, configured);

        // Correction (Overwatch ruling 21 Dec (retry, option b), and ruling b434cc0b7 items 1 and 2; the owner's rule of 20 Dec: "No rulings can ever be based on a name"): these four rows used
        // to be bound positions only because a parameter, a property or a method was named timeout/Retry (an int timeoutMs of the analysed code, a
        // ConnectTimeoutSeconds property of an analysed type, a Polly Retry). A name makes nothing a bound, so none of them is a UGG7001 now:
        // a timeout is a TimeSpan by its type, or a parameter of a member of an assembly that ships with the SDK. A literal passed only as an argument to a callee outside
        // the analysed code bounds and decides nothing in the code, so it is no finding (and no Info): Class 7 reports "not every number" (owner, 15 Dec 12:50:50Z).
        [Theory]
        [InlineData("Net.Fetch(5000);")]
        [InlineData("var r = new Client { ConnectTimeoutSeconds = 30 };")]
        [InlineData("client.ConnectTimeoutSeconds = 30;")]
        [InlineData("pb.Retry(5);")]
        public async Task ANameAloneMakesNoTimeoutOrRetryBoundAsync(string statement)
        {
            var diagnostics = await RunAsync(Method(statement)).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, System.StringComparison.Ordinal));
        }

        [Fact]
        public Task RetryLoopBoundIsAPositionAsync() => VerifyAsync(Method("""
            for (var attempt = 0; attempt < {|UGG7001:5|}; attempt++)
            {
                try { list.Add(attempt); break; }
                {|UGG3106:catch (InvalidOperationException)|} { }
            }
            """));

        [Fact]
        public Task RetryLoopWithAConfiguredBoundOnlyAsksForARecordAsync() => VerifyAsync(Method("""
            for (var attempt = 0; attempt < {|UGG7006:o.Max|}; attempt++)
            {
                try { list.Add(attempt); break; }
                {|UGG3106:catch (InvalidOperationException)|} { }
            }
            """));

        [Fact]
        public Task LoopBoundOfZeroIsNotABoundAsync() => VerifyAsync(Method("""
            var sum = 0;
            for (var i = list.Count - 1; i >= 0; i--)
            {
                sum += list[i];
            }
            """));

        [Fact]
        public Task YieldingLoopIsALoopOverDataAsync() => VerifyAsync("""
            public IEnumerable<int> Numbers()
            {
                for (var i = 0; i < {|UGG7001:100|}; i++)
                {
                    yield return i;
                }
            }
            """);

        [Fact]
        public Task MemoryCopyBytesToCopyIsATruncationAsync() => VerifyAsync("""
            public unsafe void Copy(byte* source, byte* destination)
            {
                Buffer.MemoryCopy(source, destination, 100, {|UGG7001:64|});
            }
            """);

        private static async Task RowAsync(string statement, string literal, string configured)
        {
            var flagged = Method(statement.Replace("#B#", "{|UGG7001:" + literal + "|}", System.StringComparison.Ordinal));
            await VerifyAsync(flagged).ConfigureAwait(true);
            var fromConfiguration = Method(statement.Replace("#B#", configured, System.StringComparison.Ordinal));
            await VerifyAsync(fromConfiguration).ConfigureAwait(true);
        }
    }
}
