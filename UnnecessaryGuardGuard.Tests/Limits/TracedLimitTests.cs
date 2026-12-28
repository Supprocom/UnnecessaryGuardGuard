using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A limit that throws, logs or prints when it is reached is no UGG7001..7004 finding (owner, 23 Dec; UGG7006 Information still notes a traced literal not from configuration); one that doesn't still is.</summary>
    public sealed class TracedLimitTests
    {
        private const string Orders = "public void M(List<int> orders, List<int> others, bool flag)";

        // The silent-default rule reads the same null tests.
        [Theory]
        [InlineData("!cap.HasValue", false)]
        [InlineData("cap.HasValue", true)]
        public async Task ALogOfADefaultIsReadFromHasValueAsync(string test, bool fires)
        {
            var all = await LimitsTestSupport.RunAsync("public int M(int? cap) { if (" + test + ") { Console.WriteLine(\"cap\"); } return cap ?? 25; }").ConfigureAwait(true);
            Assert.Equal(fires, all.Any(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal)));
        }

        private static async Task<string[]> LimitsAsync(string members)
        {
            var all = await LimitsTestSupport.RunAsync(members).ConfigureAwait(true);
            // UGG7006 (Information) notes traced literal limits that do not come from configuration, and DotNetValue Information marks values .NET gives meaning; keep UGG7001..7004 (and any non-Info UGG7006) checked at every severity.
            return all
                .Where(found => found.Id.StartsWith("UGG7", StringComparison.Ordinal)
                    && !found.Properties.ContainsKey(Analysis.DiagnosticProperties.DotNetValue)
                    && !(string.Equals(found.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && found.Severity == DiagnosticSeverity.Info))
                .Select(found => found.ToString())
                .ToArray();
        }

        private static string Body(string statements) => Orders + "\n{\n" + statements + "\n}";

        [Theory]
        // Red on 0.1.0.
        [InlineData("if (orders.Count > 50) Console.Error.WriteLine(\"over\"); foreach (var o in orders.Take(50)) { }")]
        // CHECK: thrown, printed, and counted with the count printed after.
        [InlineData("if (orders.Count > 100) throw new ArgumentException(\"too many\");")]
        // PR-8b, 8f8e62e, CC-2015..2018: a bound in a condition that throws is recorded, whatever is asked after it.
        [InlineData("if (orders.Count > 100 && flag) throw new ArgumentException(\"too many\");")]
        [InlineData("if (flag && orders.Count > 100) throw new ArgumentException(\"too many\");")]
        [InlineData("if (orders is { Count: > 100 }) throw new ArgumentException(\"too many\");")]
        [InlineData("if (flag ? orders.Count > 100 : others.Count > 5) throw new ArgumentException(\"too many\");")]
        [InlineData("if (orders.Count > 100) { Console.WriteLine(\"too many\"); return; }")]
        [InlineData("var skipped = 0; foreach (var o in orders) { if (o > 10) { skipped++; continue; } } Console.WriteLine(skipped);")]
        // CAP: turned and pattern forms, a chain that never makes more items, the cap in the other arm.
        [InlineData("if (50 < orders.Count) Console.WriteLine(\"over\"); foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (orders.Count is > 50) Console.WriteLine(\"over\"); foreach (var o in orders.Where(x => flag).Take(50)) { }")]
        [InlineData("if (!(orders.Count <= 50)) Console.WriteLine(\"over\"); var first = orders.Take(50).ToList();")]
        [InlineData("if (orders.Count <= 50) { var all = orders.Take(50).ToList(); } else { Console.WriteLine(\"over\"); }")]
        public async Task ATracedLimitIsNoFinding(string statements)
        {
            Assert.Empty(await LimitsAsync(Body(statements)).ConfigureAwait(true));
        }

        [Theory]
        // CHECK: silent.
        [InlineData("if (orders.Count > 100) { return; }")]
        // CAP: no trace, another collection, a higher bound, only some paths, the source changed, a log either way.
        [InlineData("foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (others.Count > 50) Console.WriteLine(\"over\"); foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (orders.Count > 100) Console.WriteLine(\"over\"); foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (orders.Count > 50) { if (flag) { Console.WriteLine(\"over\"); } } foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (flag) { if (orders.Count > 50) { Console.WriteLine(\"over\"); } } foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (orders.Count > 50) Console.WriteLine(\"over\"); orders = others; foreach (var o in orders.Take(50)) { }")]
        [InlineData("if (orders.Count > 50) Console.WriteLine(\"over\"); orders.Add(1); foreach (var o in orders.Take(50)) { }")]
        [InlineData("Console.WriteLine(orders.Count); foreach (var o in orders.Take(50)) { }")]
        // Something asked after the limit can let it pass with nothing recorded (a logged return does not throw; throwing is PR-8b).
        [InlineData("if (orders.Count > 100 && flag) { Console.WriteLine(\"too many\"); return; }")]
        // Counted on some paths only.
        [InlineData("var skipped = 0; foreach (var o in orders) { if (o > 10) { if (flag) { skipped++; } continue; } } Console.WriteLine(skipped);")]
        // A log only when the limit is not reached.
        [InlineData("if (orders.Count < 50) { Console.WriteLine(\"room\"); orders.Add(1); }")]
        public async Task AnUntracedLimitIsStillAFinding(string statements)
        {
            Assert.NotEmpty(await LimitsAsync(Body(statements)).ConfigureAwait(true));
        }

        [Theory]
        // The constant's two uses, a refusal, and a default that is recorded.
        [InlineData("const int MaxPerRun = 50; public void M(List<int> orders) { if (orders.Count > MaxPerRun) Console.Error.WriteLine(\"over\"); foreach (var o in orders.Take(MaxPerRun)) { } }")]
        [InlineData("public void M(string text) { if (text.Length > 100) throw new ArgumentException(\"long\"); }")]
        [InlineData("public decimal M(decimal? rate) { if (rate is null) { Console.WriteLine(\"no rate\"); return 0m; } return rate.Value; }")]
        [InlineData("public decimal M(decimal? rate) { if (rate is null) { Console.WriteLine(\"no rate\"); } return rate ?? 0m; }")]
        [InlineData("public int M(int? cap) { if (cap is null) { Console.WriteLine(\"no cap\"); } return cap ?? 25; }")]
        // The same test written with HasValue.
        [InlineData("public int M(int? cap) { if (!cap.HasValue) { Console.WriteLine(\"no cap\"); } return cap ?? 25; }")]
        [InlineData("public int M(int? cap) { if (cap.HasValue == false) { Console.WriteLine(\"no cap\"); } return cap ?? 25; }")]
        [InlineData("public int M(int? cap) { if (cap.HasValue is false) { Console.WriteLine(\"no cap\"); } return cap ?? 25; }")]
        [InlineData("public int M(int? cap) { if (cap.HasValue) { } else { Console.WriteLine(\"no cap\"); } return cap ?? 25; }")]
        // A constant that only builds a traced one, or is also used where it bounds nothing.
        [InlineData("const int Total = 100; const int Parts = 5; const int Share = Total / Parts; public void M(List<int> orders) { if (orders.Count > Share) throw new ArgumentException(\"many\"); }")]
        [InlineData("const int MaxPerRun = 50; public int M(List<int> orders) { if (orders.Count > MaxPerRun) throw new ArgumentException(\"many\"); return orders.Count * MaxPerRun; }")]
        public async Task ATracedConstantOrDefaultIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // DECLARED: one of the two uses is silent. DEFAULT: nothing records that the default is taken.
        [InlineData("const int MaxPerRun = 50; public void M(List<int> orders, List<int> others) { if (orders.Count > MaxPerRun) Console.Error.WriteLine(\"over\"); foreach (var o in others.Take(MaxPerRun)) { } }")]
        [InlineData("public int M(int? cap) { Console.WriteLine(\"reading\"); return cap ?? 25; }")]
        // The log is on the side with a value: nothing records that the default is taken.
        [InlineData("public int M(int? cap) { if (cap.HasValue) { Console.WriteLine(\"cap\"); } return cap ?? 25; }")]
        // A sleep's own limit is recorded nowhere: alone, and beside a use that throws.
        [InlineData("const int Max = 50; public void M() { Thread.Sleep(Max); }")]
        [InlineData("const int Max = 50; public void M(List<int> orders) { if (orders.Count > Max) throw new ArgumentException(\"many\"); Thread.Sleep(Max); }")]
        public async Task AConstantOrDefaultWithASilentUseIsStillAFinding(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // A counter reaches its bound on the side it is counted towards.
        [InlineData("public string M(Func<bool> run) { for (var tries = 0; ; tries++) { if (tries < 3) { Console.WriteLine(\"retrying\"); continue; } return null; } }")]
        [InlineData("public void M(Action run) { var tries = 0; while (true) { tries++; if (tries < 3) { Console.WriteLine(\"trying\"); run(); } } }")]
        // A property of one's own called Count is no size of the collection behind it.
        [InlineData("sealed class Bag : System.Collections.Generic.List<int> { public new int Count => 0; } public void M() { var bag = new Bag(); if (bag.Count > 50) Console.WriteLine(1); foreach (var o in bag.Take(50)) { } }")]
        // SkipLast drops a fixed number whatever the size: no cap.
        [InlineData("public void M(List<int> list) { if (list.Count > 5) Console.WriteLine(1); foreach (var o in list.SkipLast(5)) { } }")]
        // A lambda runs at another time than the check.
        [InlineData("List<int> _list = new(); public Action M() { if (_list.Count > 50) Console.WriteLine(1); return () => _list.Take(50).ToList(); }")]
        // Another element of the same indexer is another collection, also when the index is changed in between.
        [InlineData("public void M(List<List<int>> lists) { if (lists[0].Count > 50) Console.WriteLine(1); foreach (var o in lists[1].Take(50)) { } }")]
        [InlineData("public void M(List<List<int>> lists, int i) { if (lists[i].Count > 50) Console.WriteLine(1); i++; foreach (var o in lists[i].Take(50)) { } }")]
        public async Task ALimitReachedUnrecordedIsStillAFinding(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("public void M(Action run) { for (var tries = 0; ; tries++) { if (tries < 3) { Console.WriteLine(\"retrying\"); continue; } throw new InvalidOperationException(); } }")]
        [InlineData("public void M(List<int> found) { if (found.Count < 5) { Console.WriteLine(\"too few\"); } }")]
        [InlineData("public void M(int x) { if (x < 2) { Console.WriteLine(x); x = 2; } Console.ReadLine(); }")]
        [InlineData("public void M(List<int> list) { ArgumentOutOfRangeException.ThrowIfGreaterThan(list.Count, 50); foreach (var o in list.Take(50)) { } }")]
        [InlineData("public void M(List<int> list) { ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(list.Count, 51); foreach (var o in list.Take(50)) { } }")]
        // The same element of an indexer.
        [InlineData("public void M(List<List<int>> lists) { if (lists[0].Count > 50) Console.WriteLine(1); foreach (var o in lists[0].Take(50)) { } }")]
        public async Task ARecordedBoundIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // CLAMP: the value is checked on the clamp's side. LOOP: the loop ends by its bound only, and says so.
        [InlineData("public int M(int x) { if (x > 50) { Console.WriteLine(x); } return Math.Min(x, 50); }")]
        [InlineData("public int M(int x) { if (x < 2) { Console.WriteLine(x); } return Math.Max(x, 2); }")]
        [InlineData("public int M(int x) { if (x < 2) throw new ArgumentException(\"low\"); if (x > 50) throw new ArgumentException(\"high\"); return Math.Clamp(x, 2, 50); }")]
        [InlineData("public void M(Func<bool> run) { for (var attempt = 0; attempt < 50; attempt++) { if (run()) { return; } } throw new InvalidOperationException(); }")]
        // PASSED and UGG7002: every bound use of the parameter is traced.
        [InlineData("static void Run(List<int> list, int max) { if (list.Count > max) Console.WriteLine(max); foreach (var x in list.Take(max)) { } } public void M(List<int> list) { Run(list, 50); }")]
        [InlineData("static void Run(List<int> list, int max = 50) { if (list.Count > max) Console.WriteLine(max); foreach (var x in list.Take(max)) { } } public void M(List<int> list) { Run(list); }")]
        public async Task ATracedClampLoopOrPassedLimitIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("public int M(int x) { return Math.Min(x, 50); }")]
        [InlineData("public int M(int x) { if (x > 50) { Console.WriteLine(x); } return Math.Max(x, 2); }")]
        [InlineData("public int M(int x) { if (x > 50) throw new ArgumentException(\"high\"); return Math.Clamp(x, 2, 50); }")]
        [InlineData("public void M() { for (var attempt = 0; attempt < 50; attempt++) { } }")]
        // A loop with no way out but its bound: what follows it runs every time and says nothing.
        [InlineData("public void M(Action<int> fetch) { for (var page = 0; page < 10; page++) { fetch(page); } Console.WriteLine(\"Fetched.\"); }")]
        [InlineData("public void M(List<int> list) { for (var attempt = 0; attempt < 50; attempt++) { if (list.Count > attempt) { break; } } Console.WriteLine(\"done\"); }")]
        [InlineData("static void Run(List<int> list, int max) { foreach (var x in list.Take(max)) { } } public void M(List<int> list) { Run(list, 50); }")]
        [InlineData("static void Run(List<int> list, int max = 50) { foreach (var x in list.Take(max)) { } } public void M(List<int> list) { Run(list); }")]
        public async Task AnUntracedClampLoopOrPassedLimitIsStillAFinding(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // A default written into a property in a branch that records it.
        [InlineData("sealed class Options { public int Max { get; set; } } public void M(object x) { var options = new Options(); if (x is null) { Console.WriteLine(\"no value\"); options.Max = 50; } if (options.Max > 0) { Console.WriteLine(options.Max); } }")]
        // A time limit that ends in an exception is thrown: WaitAsync, HttpClient.Timeout, the match time of a Regex.
        [InlineData("public async Task M(Task t) { await t.WaitAsync(TimeSpan.FromSeconds(5)); }")]
        [InlineData("public async Task<int> M(Task<int> t) { return await t.WaitAsync(TimeSpan.FromSeconds(5)); }")]
        [InlineData("static readonly TimeSpan Limit = TimeSpan.FromSeconds(5); public Task M(Task t) { return t.WaitAsync(Limit); }")]
        [InlineData("public void M(System.Net.Http.HttpClient client) { client.Timeout = TimeSpan.FromSeconds(5); }")]
        [InlineData("public object M() { return new System.Text.RegularExpressions.Regex(\"a\", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(5)); }")]
        [InlineData("public bool M(string s) { return System.Text.RegularExpressions.Regex.IsMatch(s, \"a\", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(5)); }")]
        [InlineData("public partial class P { [System.Text.RegularExpressions.GeneratedRegex(\"a\", System.Text.RegularExpressions.RegexOptions.None, 500)] public static partial System.Text.RegularExpressions.Regex Pattern(); public static partial System.Text.RegularExpressions.Regex Pattern() => null!; }")]
        // A wait that answers false, with the false recorded.
        [InlineData("public void M(SemaphoreSlim gate) { if (!gate.Wait(TimeSpan.FromSeconds(5))) { Console.WriteLine(\"busy\"); } }")]
        public async Task ADefaultOrTimeLimitThatIsThrownOrRecordedIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        [InlineData("public void M(CancellationTokenSource source) { source.CancelAfter(TimeSpan.FromSeconds(5)); }")]
        [InlineData("public object M() { return new CancellationTokenSource(TimeSpan.FromSeconds(5)); }")]
        [InlineData("public void M(SemaphoreSlim gate) { gate.Wait(TimeSpan.FromSeconds(5)); }")]
        public async Task ATimeLimitNothingThrowsOrRecordsIsStillAFinding(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // A zero that may name a kind or a state says when the limit beside it applies: the traced exit covers it anywhere.
        [InlineData("public void M(int value, int n) { if (value != 0 && n > 6) throw new ArgumentException(\"high\"); }")]
        [InlineData("public void M(int value, int n) { if (n > 6 || value == 0) throw new ArgumentException(\"high\"); }")]
        // A logged return is a traced exit too; without the rule the zero on the left of && is still an Info.
        [InlineData("public void M(int value, bool flag) { if (value != 0 && flag) { Console.WriteLine(\"skipped\"); return; } }")]
        public async Task AZeroThatNamesAStateInATracedConditionIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        // PR-8b, 8f8e62e, CC-2015..2018: a bound in a condition that throws is recorded, whatever is asked after it.
        [Fact]
        public async Task AThrownBoundAskedAboutAgainIsNoFindingAsync()
        {
            Assert.Empty(await LimitsAsync("public void M(int count, bool flag) { if (count == 100 && flag) throw new ArgumentException(\"full\"); }").ConfigureAwait(true));
        }

        [Theory]
        // A real bound with something asked after it (a logged return does not throw), and a zero whose condition records nothing.
        [InlineData("public void M(int count, bool flag) { if (count == 100 && flag) { Console.WriteLine(\"full\"); return; } }")]
        [InlineData("public void M(int value, int n) { if (value != 0 && n > 6) { return; } }")]
        public async Task ABoundAskedAboutAgainOrASilentExitIsStillAFindingAsync(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // A constant of an enum type names a kind: no limit, whatever the order of the numbers.
        [InlineData("public bool M(StringComparison kind) { return kind is >= StringComparison.Ordinal and <= StringComparison.OrdinalIgnoreCase; }")]
        [InlineData("public bool M(long low) { return low >= (int)StringComparison.Ordinal; }")]
        [InlineData("public enum Rank { Low, Middle, High } public bool M(Rank rank) { return rank < Rank.High; }")]
        public async Task AComparisonWithAnEnumConstantIsNoFinding(string members)
        {
            var all = await LimitsTestSupport.RunAsync(members).ConfigureAwait(true);
            Assert.Empty(all.Where(found => found.Id.StartsWith("UGG7", StringComparison.Ordinal)));
        }

        [Theory]
        // Cast to a number, an enum of the analyzed code is a number: a limit written as an enum member stays one.
        [InlineData("public bool M(StringComparison kind) { return (int)kind > 5; }")]
        [InlineData("public enum Caps { MaxOrders = 100 } public bool M(int count) { return count > (int)Caps.MaxOrders; }")]
        public async Task AnEnumReadAsANumberKeepsItsBoundAsync(string members)
        {
            Assert.NotEmpty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Fact]
        public async Task TheMessageSaysThatNothingRecordsTheLimit()
        {
            var found = await LimitsTestSupport.RunAsync(Body("foreach (var o in orders.Take(50)) { }")).ConfigureAwait(true);

            var limit = Assert.Single(found, one => string.Equals(one.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.Equal(
                "This Take bound is the literal 50, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.",
                limit.GetMessage(CultureInfo.InvariantCulture));
        }
    }
}
