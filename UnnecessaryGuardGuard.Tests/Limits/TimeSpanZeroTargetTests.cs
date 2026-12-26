using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// TimeSpan.Zero is a chosen time limit only where the value can reach something that waits: not where a .NET time value takes it
    /// (an offset, an amount of time arithmetic), where the declared type is a type parameter, or where the analysed code's own member never
    /// hands it to a time limit.
    /// </summary>
    public sealed class TimeSpanZeroTargetTests
    {
        private static async Task<string[]> FindingsAsync(string members, string statement)
        {
            var source = "using System;\nusing System.Collections.Concurrent;\nusing System.Collections.Generic;\nusing System.Threading;\nusing System.Threading.Tasks;\n"
                + members + "\npublic static class C\n{\n    public static void M(CancellationTokenSource s, Task t, WaitHandle h, DateTime now, DateTimeOffset at, TimeOnly time, TimeSpan span)\n    {\n        "
                + statement + "\n    }\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).Select(d => d.Id).ToArray();
        }

        private static readonly string[] ExpectedLiteralBoundIds = { "UGG7001" };

        [Theory]
        [InlineData("_ = new DateTimeOffset(now, TimeSpan.Zero);")]
        [InlineData("_ = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);")]
        [InlineData("_ = at.ToOffset(TimeSpan.Zero);")]
        [InlineData("_ = TimeZoneInfo.CreateCustomTimeZone(\"z\", TimeSpan.Zero, \"z\", \"z\");")]
        [InlineData("_ = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(now, now, TimeSpan.Zero, default, default);")]
        public async Task AZeroOffsetIsNoLimitAndIsNotedAsync(string statement) =>
            Assert.Equal(ExpectedLiteralBoundIds, await FindingsAsync(string.Empty, statement).ConfigureAwait(true));

        // `default` names no .NET value, so there is nothing to note.
        [Fact]
        public async Task ADefaultOffsetIsNoLimitAsync() =>
            Assert.Empty(await FindingsAsync(string.Empty, "_ = new DateTimeOffset(now, default(TimeSpan));").ConfigureAwait(true));

        [Theory]
        [InlineData("_ = now.Add(TimeSpan.Zero);")]
        [InlineData("_ = now.Subtract(TimeSpan.Zero);")]
        [InlineData("_ = at.Add(TimeSpan.Zero);")]
        [InlineData("_ = at.Subtract(TimeSpan.Zero);")]
        [InlineData("_ = time.Add(TimeSpan.Zero);")]
        [InlineData("_ = span.Add(TimeSpan.Zero);")]
        [InlineData("_ = span.Subtract(TimeSpan.Zero);")]
        [InlineData("_ = span.CompareTo(TimeSpan.Zero);")]
        [InlineData("_ = span.Equals(TimeSpan.Zero);")]
        [InlineData("_ = TimeSpan.Compare(span, TimeSpan.Zero);")]
        [InlineData("_ = TimeSpan.Equals(span, TimeSpan.Zero);")]
        public async Task AZeroAmountOfTimeArithmeticIsNoLimitAsync(string statement) =>
            Assert.Empty(await FindingsAsync(string.Empty, statement).ConfigureAwait(true));

        [Theory]
        [InlineData("new List<TimeSpan>().Add(TimeSpan.Zero);")]
        [InlineData("_ = new List<TimeSpan>().Contains(TimeSpan.Zero);")]
        [InlineData("new Dictionary<string, TimeSpan>().Add(\"a\", TimeSpan.Zero);")]
        [InlineData("_ = new Dictionary<string, TimeSpan>().TryAdd(\"a\", TimeSpan.Zero);")]
        [InlineData("new Dictionary<string, TimeSpan>()[\"a\"] = TimeSpan.Zero;")]
        [InlineData("new Queue<TimeSpan>().Enqueue(TimeSpan.Zero);")]
        [InlineData("_ = EqualityComparer<TimeSpan>.Default.Equals(span, TimeSpan.Zero);")]
        [InlineData("_ = Comparer<TimeSpan>.Default.Compare(span, TimeSpan.Zero);")]
        [InlineData("_ = System.Linq.Enumerable.Repeat(TimeSpan.Zero, span.Days);")]
        [InlineData("_ = Task.FromResult(TimeSpan.Zero);")]
        [InlineData("_ = new KeyValuePair<string, TimeSpan>(\"a\", TimeSpan.Zero);")]
        [InlineData("_ = Array.IndexOf(new TimeSpan[span.Days], TimeSpan.Zero);")]
        [InlineData("_ = ((TimeSpan?)null).GetValueOrDefault(TimeSpan.Zero);")]
        [InlineData("new ConcurrentDictionary<string, TimeSpan>().GetOrAdd(\"a\", TimeSpan.Zero);")]
        public async Task AZeroForATypeParameterIsNoLimitAsync(string statement) =>
            Assert.Empty(await FindingsAsync(string.Empty, statement).ConfigureAwait(true));

        [Theory]
        [InlineData("public sealed class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; }", "_ = new R(now).Late(now, TimeSpan.Zero);")]
        [InlineData("public sealed class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; }", "R r = new(now); _ = r.Late(now, TimeSpan.Zero);")]
        [InlineData("public static class R { private static TimeSpan Same<T>(TimeSpan by) => by; public static void Pause(TimeSpan by) => Console.WriteLine(Same<int>(by)); }", "R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Record(string name, TimeSpan elapsed) => Console.WriteLine(name + elapsed); }", "R.Record(\"a\", TimeSpan.Zero);")]
        [InlineData("public sealed class R { public TimeSpan Elapsed { get; set; } public void Reset() => Elapsed = TimeSpan.Zero; }", "new R().Reset();")]
        [InlineData("public sealed class R { public TimeSpan Elapsed { get; set; } }", "_ = new R { Elapsed = TimeSpan.Zero };")]
        [InlineData("public sealed record R(TimeSpan Elapsed);", "_ = new R(TimeSpan.Zero);")]
        [InlineData("public sealed class R { private TimeSpan _total; public R(TimeSpan start) => _total = start; public void Add(TimeSpan by) => _total += by; public TimeSpan Total => _total; }", "var r = new R(TimeSpan.Zero); r.Add(TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Wait(WaitHandle handle, TimeSpan timeout) => handle.WaitOne(timeout); }", "R.Wait(h, TimeSpan.Zero);")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan offset) => new(when, offset); }", "_ = R.At(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Outer(TimeSpan by) => Inner(by); private static void Inner(TimeSpan by) => Console.WriteLine(by); }", "R.Outer(TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Keep(List<TimeSpan> all, TimeSpan one = default) => all.Add(one); }", "R.Keep(new List<TimeSpan>());")]
        [InlineData("public sealed class R { private TimeSpan _longest; public void Seen(TimeSpan one) { if (one > _longest) { _longest = one; } } }", "new R().Seen(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by, TimeSpan seen) { Console.WriteLine(seen); return Task.Delay(by); } }", "_ = R.Pause(span, TimeSpan.Zero);")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan by) { var all = new[] { by }; return new(when, all[0]); } }", "_ = R.At(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan by) { var pair = (by, 1); return new(when, pair.Item1); } }", "_ = R.At(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan by) { TimeSpan[] all = [by]; foreach (var one in all) { return new(when, one); } return default; } }", "_ = R.At(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { Func<TimeSpan> f = () => by; return Task.CompletedTask; } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan by) { Func<TimeSpan> f = () => by; return new(when, f()); } }", "_ = R.At(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by, TimeSpan other) { Func<TimeSpan> f = () => { Console.WriteLine(by); return other; }; return Task.Delay(f()); } }", "_ = R.Pause(TimeSpan.Zero, span);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by, bool pick) { Func<TimeSpan> f = () => by; f = () => pick ? by : f(); return Task.CompletedTask; } }", "_ = R.Pause(TimeSpan.Zero, true);")]
        public async Task AZeroForAnOwnMemberThatReachesNoTimeLimitIsNoLimitAsync(string members, string statement) =>
            Assert.Empty(await FindingsAsync(members, statement).ConfigureAwait(true));

        [Theory]
        [InlineData("", "_ = t.Wait(TimeSpan.Zero);")]
        [InlineData("", "_ = Task.Delay(TimeSpan.Zero);")]
        [InlineData("", "_ = new BlockingCollection<int>().TryTake(out _, TimeSpan.Zero);")]
        [InlineData("", "_ = new System.Net.Http.SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero };")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) => Task.Delay(by); }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Stop(CancellationTokenSource s, TimeSpan after) => s.CancelAfter(after); }", "R.Stop(s, TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { var delay = by; return Task.Delay(delay); } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan? by, TimeSpan other) => Task.Delay(by ?? other); }", "_ = R.Pause(null, TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(bool first, TimeSpan by, TimeSpan other) => Task.Delay(first ? other : by); }", "_ = R.Pause(true, TimeSpan.Zero, span);")]
        [InlineData("public static class R { public static Task Outer(TimeSpan by) => Inner(by); private static Task Inner(TimeSpan by) => Task.Delay(by); }", "_ = R.Outer(TimeSpan.Zero);")]
        [InlineData("public sealed class R { private readonly TimeSpan _by; public R(TimeSpan by) => _by = by; public Task Pause() => Task.Delay(_by); }", "_ = new R(TimeSpan.Zero).Pause();")]
        [InlineData("public sealed class R { private TimeSpan _by; public void Set(TimeSpan by) { _by = by; } public Task Pause() => Task.Delay(_by); }", "new R().Set(TimeSpan.Zero);")]
        [InlineData("public sealed class R { public TimeSpan By { get; set; } public Task Pause() => Task.Delay(By); }", "_ = new R { By = TimeSpan.Zero };")]
        [InlineData("public sealed record R(TimeSpan By) { public Task Pause() => Task.Delay(By); }", "_ = new R(TimeSpan.Zero);")]
        [InlineData("public sealed class R { private TimeSpan _by; public TimeSpan By { get => _by; set => _by = value; } public Task Pause() => Task.Delay(_by); }", "new R().By = TimeSpan.Zero;")]
        [InlineData("public sealed class R { private readonly TimeSpan _by; public R(TimeSpan by) => _by = by; private TimeSpan By => _by; public Task Pause() => Task.Delay(By); }", "_ = new R(TimeSpan.Zero);")]
        [InlineData("public static class R { private static TimeSpan Same(TimeSpan by) => by; public static Task Pause(TimeSpan by) => Task.Delay(Same(by)); }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public interface IPause { Task Pause(TimeSpan by); } public sealed class R : IPause { public Task Pause(TimeSpan by) => Task.Delay(by); }", "IPause p = new R(); _ = p.Pause(TimeSpan.Zero);")]
        [InlineData("public abstract class B { public abstract Task Pause(TimeSpan by); } public sealed class R : B { public override Task Pause(TimeSpan by) => Task.Delay(by); }", "B p = new R(); _ = p.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static object Pause(TimeSpan by) => new System.Net.Http.SocketsHttpHandler { PooledConnectionLifetime = by }; }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) => Task.Delay((int)by.TotalMilliseconds); }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { var all = new[] { by }; await Task.Delay(all[0]); } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { var pair = (by, 1); await t.WaitAsync(pair.Item1); } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { TimeSpan[] all = [by]; foreach (var one in all) { await Task.Delay(one); } } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { var (one, other) = (by, 1); await Task.Delay(one); } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { var all = new TimeSpan[1]; all[0] = by; await Task.Delay(all[0]); } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static async Task Pause(Task t, TimeSpan by) { var all = new System.Collections.Generic.List<TimeSpan> { by }; await t.WaitAsync(all[0]); } }", "_ = R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) => Task.Delay(TimeSpan.FromTicks(by.Ticks)); }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { TimeSpan? maybe = by; return maybe is { } some ? Task.Delay(some) : Task.CompletedTask; } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { Task Go() => Task.Delay(by); return Go(); } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static bool Late(System.Diagnostics.Stopwatch watch, TimeSpan after) => watch.Elapsed > after; }", "_ = R.Late(new(), TimeSpan.Zero);")]
        [InlineData("public static class R { public static bool Old(DateTime made, TimeSpan age) => DateTime.UtcNow - made >= age; }", "_ = R.Old(now, TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Spin(TimeSpan budget) { var until = DateTime.UtcNow + budget; while (DateTime.UtcNow < until) { } } }", "R.Spin(TimeSpan.Zero);")]
        [InlineData("public static class R { public static void Pause(Task t, TimeSpan by) => t.Wait((int)by.TotalMilliseconds); }", "R.Pause(t, TimeSpan.Zero);")]
        [InlineData("public static class R { private static DateTime _until; public static void Start(TimeSpan budget) => _until = DateTime.UtcNow + budget; public static bool Over(DateTime at) => at > _until; public static bool Spent() => Over(DateTime.UtcNow); }", "R.Start(TimeSpan.Zero);")]
        [InlineData("public sealed class R { public TimeSpan By { get; set; } } public static class Q { public static Task Pause(R r) => Task.Delay(r.By); }", "_ = new R { By = TimeSpan.Zero };")]
        [InlineData("public static class R { public static Task Pause(this Task t, TimeSpan by) => Task.Delay(by); }", "_ = t.Pause(TimeSpan.Zero);")]
        [InlineData("public interface IWait { TimeSpan By { get; set; } } public sealed class R : IWait { public TimeSpan By { get; set; } public Task Pause() => Task.Delay(By); }", "IWait w = new R(); w.By = TimeSpan.Zero;")]
        [InlineData("public sealed class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; }", "_ = new R(DateTime.UtcNow).Late(now, TimeSpan.Zero);")]
        [InlineData("public sealed class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; }", "R r = new(DateTime.UtcNow); _ = r.Late(now, TimeSpan.Zero);")]
        [InlineData("public sealed class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; } public static class Q { public static R Of() => new(DateTime.UtcNow); }", "_ = Q.Of().Late(now, TimeSpan.Zero);")]
        [InlineData("public class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public R() : this(DateTime.UtcNow) { } public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; }", "_ = new R().Late(now, TimeSpan.Zero);")]
        [InlineData("public class R { private readonly DateTime _start; public R(DateTime start) => _start = start; public bool Late(DateTime at, TimeSpan budget) => at - _start > budget; } public sealed class S : R { public S() : base(DateTime.UtcNow) { } }", "_ = new S().Late(now, TimeSpan.Zero);")]
        [InlineData("public sealed record R(DateTime Start) { public bool Late(DateTime at, TimeSpan budget) => at - Start > budget; }", "_ = new R(DateTime.UtcNow).Late(now, TimeSpan.Zero);")]
        [InlineData("public record B(DateTime Start) { public bool Late(DateTime at, TimeSpan budget) => at - Start > budget; } public sealed record R() : B(DateTime.UtcNow);", "_ = new R().Late(now, TimeSpan.Zero);")]
        [InlineData("public static class R { private static TimeSpan Same<T>(TimeSpan by) => by; public static Task Pause(TimeSpan by) => Task.Delay(Same<int>(by)); }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: the zero default, spelled so that it is checked, goes through an own member to a wait.
        [InlineData("public static class R { public static Task Outer(TimeSpan by = new TimeSpan()) => Inner(by); private static Task Inner(TimeSpan by) => Task.Delay(by); }", "_ = R.Outer();")]
        // Reported: `with` copies the tuple that holds the zero, and the copy's element is waited for.
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { var pair = (by, by.Days) with { Item2 = by.Hours }; return Task.Delay(pair.Item1); } }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: `?.` on the zero computes with it, and the result is the wait.
        [InlineData("public static class R { public static Task Pause(TimeSpan? by, TimeSpan other) => Task.Delay(by?.Duration() ?? other); }", "_ = R.Pause(TimeSpan.Zero, span);")]
        // Reported: `+=` carries the zero into the field that is waited for.
        [InlineData("public static class R { private static TimeSpan _total; public static Task Pause(TimeSpan by) { _total += by; return Task.Delay(_total); } }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: a sign leaves a zero a zero.
        [InlineData("public static class R { public static Task Pause(TimeSpan by) => Task.Delay(-by); }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: a lambda waits for the local that holds the zero.
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { var wait = by; Func<Task> go = () => Task.Delay(wait); return go(); } }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: the zero comes back through an out argument and is waited for.
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { Keep(by, out var kept); return Task.Delay(kept); } private static void Keep(TimeSpan from, out TimeSpan to) => to = from; }", "_ = R.Pause(TimeSpan.Zero);")]
        // Reported: a lambda returns the zero and the delegate's invocation is waited for.
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { Func<TimeSpan> f = () => by; return Task.Delay(f()); } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by) { Func<TimeSpan> f = () => { return by; }; return Task.Delay(f.Invoke()); } }", "_ = R.Pause(TimeSpan.Zero);")]
        [InlineData("public static class R { public static Task Pause(TimeSpan by, TimeSpan other) { Func<TimeSpan>? f = () => by; return Task.Delay(f?.Invoke() ?? other); } }", "_ = R.Pause(TimeSpan.Zero, span);")]
        public async Task AZeroThatReachesATimeLimitStaysAFindingAsync(string members, string statement) =>
            Assert.NotEmpty(await FindingsAsync(members, statement).ConfigureAwait(true));

        // Ruling MBS-1: a call that leaves an optional argument out is not reported, so a zero default that reaches a wait is reported nowhere.
        [Theory]
        [InlineData("public static class R { public static Task Pause(TimeSpan by = default) => Task.Delay(by); }", "_ = R.Pause();")]
        [InlineData("public static class R { public static Task Outer(TimeSpan by = default) => Inner(by); private static Task Inner(TimeSpan by) => Task.Delay(by); }", "_ = R.Outer();")]
        public async Task AZeroDefaultOfAnOmittedArgumentIsNotReportedAsync(string members, string statement) =>
            Assert.Empty(await FindingsAsync(members, statement).ConfigureAwait(true));

        [Theory]
        [InlineData("", "_ = new DateTimeOffset(now, TimeSpan.FromHours(2));")]
        [InlineData("", "_ = at.ToOffset(TimeSpan.FromHours(2));")]
        [InlineData("", "_ = now.Add(TimeSpan.FromSeconds(30));")]
        [InlineData("", "_ = span.CompareTo(TimeSpan.FromSeconds(30));")]
        [InlineData("", "new List<TimeSpan>().Add(TimeSpan.FromSeconds(30));")]
        [InlineData("public static class R { public static void Record(TimeSpan elapsed) => Console.WriteLine(elapsed); }", "R.Record(TimeSpan.FromSeconds(30));")]
        [InlineData("public static class R { public static DateTimeOffset At(DateTime when, TimeSpan by) { Func<TimeSpan> f = () => by; return new(when, f()); } }", "_ = R.At(now, TimeSpan.FromSeconds(30));")]
        public async Task ANonZeroAmountStaysAFindingAsync(string members, string statement) =>
            Assert.NotEmpty(await FindingsAsync(members, statement).ConfigureAwait(true));
    }
}
