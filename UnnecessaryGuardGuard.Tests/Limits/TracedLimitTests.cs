using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A limit that throws, logs or prints when it is reached is no finding (owner, 23 Dec); one that doesn't still is.</summary>
    public sealed class TracedLimitTests
    {
        private const string Orders = "public void M(List<int> orders, List<int> others, bool flag)";

        private static async Task<string[]> LimitsAsync(string members)
        {
            var all = await LimitsTestSupport.RunAsync(members).ConfigureAwait(true);
            return all.Where(found => found.Id.StartsWith("UGG7", StringComparison.Ordinal)).Select(found => found.ToString()).ToArray();
        }

        private static string Body(string statements) => Orders + "\n{\n" + statements + "\n}";

        [Theory]
        // Red on 0.1.0.
        [InlineData("if (orders.Count > 50) Console.Error.WriteLine(\"over\"); foreach (var o in orders.Take(50)) { }")]
        // CHECK: thrown, printed, and counted with the count printed after.
        [InlineData("if (orders.Count > 100) throw new ArgumentException(\"too many\");")]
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
        public async Task ATracedConstantOrDefaultIsNoFinding(string members)
        {
            Assert.Empty(await LimitsAsync(members).ConfigureAwait(true));
        }

        [Theory]
        // DECLARED: one of the two uses is silent. DEFAULT: nothing records that the default is taken.
        [InlineData("const int MaxPerRun = 50; public void M(List<int> orders, List<int> others) { if (orders.Count > MaxPerRun) Console.Error.WriteLine(\"over\"); foreach (var o in others.Take(MaxPerRun)) { } }")]
        [InlineData("public int M(int? cap) { Console.WriteLine(\"reading\"); return cap ?? 25; }")]
        public async Task AConstantOrDefaultWithASilentUseIsStillAFinding(string members)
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
