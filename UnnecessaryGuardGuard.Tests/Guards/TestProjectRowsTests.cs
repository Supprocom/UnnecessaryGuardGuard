using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Rows of the test-project checks: the whole sample as a normal project, and what may stand before an early exit.</summary>
    public sealed class TestProjectRowsTests
    {
        private const string ReturnStart = "[silent narrowing] The method ends here, the test still passes,";

        private const string ImplicitUsings = """
            global using System;
            global using System.Collections.Generic;
            global using System.IO;
            global using System.Linq;
            global using System.Threading.Tasks;
            """;

        private const string SampleSource = """
            using Xunit;
            namespace T;
            public sealed class Order { public List<int> Lines { get; } = new(); }
            public sealed class Store { private readonly Dictionary<int, Order> _o = new(); public Order? Find(int id) => _o.TryGetValue(id, out var o) ? o : null; public int[] All() => _o.Keys.ToArray(); public void Save(int id) { if (id < 0) throw new ArgumentOutOfRangeException(nameof(id)); _o[id] = new Order(); } }
            public sealed class Tests
            {
                private readonly Store store = new(); private readonly ITestOutputHelper output;
                public Tests(ITestOutputHelper output) { this.output = output; }
                [Fact] public void R01_EarlyReturn() { var order = store.Find(42); if (order is null) return; Assert.Equal(3, order.Lines.Count); }
                [Fact] public void R02_EmptyCatch() { try { store.Save(-1); } catch { } }
                [Fact] public void R03_CatchTyped() { try { store.Save(-1); Assert.NotNull(store.Find(1)); } catch (ArgumentException) { } }
                [Fact] public void R04_CatchReturn() { try { store.Save(-1); } catch (ArgumentException) { return; } Assert.NotNull(store.Find(-1)); }
                [Fact] public void R05_OsReturn() { if (!OperatingSystem.IsWindows()) return; Assert.NotNull(store.Find(1)); }
                [Fact] public void R06_EnvReturn() { if (Environment.GetEnvironmentVariable("X") is null) return; Assert.NotNull(store.Find(1)); }
                [Fact] public void R07_FileReturn() { if (!File.Exists("tool")) return; Assert.NotNull(store.Find(1)); }
                [Fact] public void R08_Continue() { foreach (var id in store.All()) { if (store.Find(id) is null) continue; Assert.True(id > 0); } }
                [Fact] public async Task R10_AsyncReturn() { await Task.Yield(); var order = store.Find(42); if (order is null) return; Assert.Equal(3, order.Lines.Count); }
                [Fact] public Task R11_TaskReturn() { var order = store.Find(42); if (order is null) return Task.CompletedTask; Assert.Equal(3, order.Lines.Count); return Task.CompletedTask; }
                [Fact] public void R12_SwallowAroundAssert() { try { Assert.Equal(3, store.All().Length); } catch (Exception) { } }
                [Theory][InlineData(0)][InlineData(1)] public void G01_BranchAsserts(int n) { var r = Enumerable.Range(0, n).ToArray(); if (n == 0) { Assert.Empty(r); return; } Assert.Equal(0, r[0]); }
                [Fact] public void G02_Fail() { var order = store.Find(42); if (order is null) { Assert.Fail("no order"); return; } Assert.Equal(3, order.Lines.Count); }
                [Fact] public void G03_CatchAsserts() { try { store.Save(-1); } catch (ArgumentException e) { Assert.Equal("id", e.ParamName); return; } Assert.Fail("no exception"); }
                [Fact] public void G04_Throws() { Assert.Throws<ArgumentOutOfRangeException>(() => store.Save(-1)); }
                [Fact] public void G05_OutputLine() { var order = store.Find(42); if (order is null) { output.WriteLine("no order"); return; } Assert.Equal(3, order.Lines.Count); }
                [Fact] public void G06_AssertNotNull() { var order = store.Find(42); Assert.NotNull(order); Assert.Equal(3, order.Lines.Count); }
                [Fact] public void G07_ThrowInstead() { if (!File.Exists("tool")) throw new InvalidOperationException("tool is missing"); Assert.NotNull(store.Find(1)); }
                [Fact] public void G08_Replace() { var order = store.Find(42) ?? new Order(); Assert.Empty(order.Lines); }
                [Fact] public void G09_CatchFlag() { var threw = false; try { store.Save(-1); } catch (ArgumentException) { threw = true; } Assert.True(threw); }
                [Fact] public void G10_CatchKept() { Exception? seen = null; try { store.Save(-1); } catch (ArgumentException e) { seen = e; } Assert.NotNull(seen); }
                [Fact] public void R13_ReturnWithoutAssert() { if (!File.Exists("tool")) return; store.Save(1); }
                [Fact] public void R14_ReturnAfterCall() { store.Save(5); var order = store.Find(5); if (order is null) return; Assert.Empty(order.Lines); }
                [Fact] public void G11_NothingAfter() { store.Save(5); if (store.Find(5) is null) return; }
                [Fact] public void G12_CatchOutput() { try { store.Save(-1); } catch (ArgumentException e) { output.WriteLine(e.Message); } }
                [Fact] public void O01_Override() {
                    var order = store.Find(42);
                    // UGG override: UGG3105
                    // Why: This store may be empty on a new machine.
                    if (order is null) return;
                    Assert.Equal(3, order.Lines.Count); }
                [Check] public void R15_AnyAttribute() { var order = store.Find(42); if (order is null) return; Assert.Equal(3, order.Lines.Count); }
                [Fact] public void R16_ElseReturn() { var order = store.Find(42); if (order is not null) { Assert.Equal(3, order.Lines.Count); } else { return; } store.Save(1); }
                #pragma warning disable CS0618
                [Fact] public void G13_CallsHelper() { Helper(store.Find(42)); Assert.Empty(store.All()); }
                [Obsolete("x")] public static void Helper(Order? order) { if (order is null) return; order.Lines.Clear(); }
                public void G14_NoAttribute() { var order = store.Find(42); if (order is null) return; Assert.Equal(3, order.Lines.Count); }
                [Fact] public void G15_SkipCall() { if (!File.Exists("tool")) { Skip.Because("tool is missing"); return; } store.Save(1); }
                [Fact] public void G16_Lambda() { Action<int> save = id => { if (id < 0) return; store.Save(id); }; save(1); Assert.Single(store.All()); }
                [Fact] public void O02_OverrideOnSwallow() {
                    // UGG override: UGG3106
                    // Why: The store may refuse the id; the next line checks what is left.
                    try { store.Save(-1); } catch (ArgumentException) { }
                    Assert.Empty(store.All()); }
                [Fact] public void O03_StaleOverride() {
                    // UGG override: UGG3105
                    // Why: Nothing is skipped here.
                    store.Save(1);
                    Assert.Single(store.All()); }
                [Fact] public void O04_OtherId() {
                    // UGG override: UGG3103
                    // Why: An empty order stands for a missing one.
                    var order = store.Find(42) ?? new Order();
                    Assert.Empty(order.Lines); }
                [Theory][InlineData(0)] public void O05_OverrideOnBranchWithCall(int n) {
                    var r = Enumerable.Range(0, n).ToArray();
                    // UGG override: UGG3105
                    // Why: An empty range has its own check.
                    if (n == 0) { Assert.Empty(r); return; }
                    Assert.Equal(0, r[0]); }
                [Fact] public void O06_NoWhy() {
                    // UGG override: UGG3106
                    try { store.Save(-1); } catch (ArgumentException) { } }
                [Fact] public void R17_BranchOnlySetsLocal() { var n = 0; if (store.Find(42) is null) { n = 1; return; } Assert.Equal(0, n); }
                [Check] public ValueTask R18_ValueTask() { if (store.Find(42) is null) return default; Assert.Empty(store.All()); return default; }
                [Fact] public void R19_AfterAnAssertion() { Assert.Empty(store.All()); if (store.Find(42) is null) return; Assert.Empty(store.All()); }
                [Fact] public void G17_WholeBodyInIf() { var order = store.Find(42); if (order is not null) { Assert.Equal(3, order.Lines.Count); } }
            }
            public sealed class CheckAttribute : Attribute { }
            public static class Skip { public static void Because(string why) => throw new InvalidOperationException(why); }
            public sealed class Fixture : IDisposable
            {
                private readonly string dir = Path.GetTempPath() + "x";
                public void Dispose() { try { Directory.Delete(dir, true); } catch (IOException) { } }
            }
            """;

        private const string CountSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void CountsThenReturns(int x) { var skipped = 0; if (x == 0) { skipped++; return; } Console.WriteLine(skipped); }
            }
            """;

        private const string CopySource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed record Item(int N);
            public sealed class Tests
            {
                [Check] public void CopiesThenReturns(Item item) { if (item.N == 0) { var copy = item with { N = 1 }; return; } Console.WriteLine(item.N); }
            }
            """;

        // The sample's lines with what a build that is not a test project says there about skips, swallows and overrides.
        private static readonly string[] NormalRows =
        {
            "10 UGG3106 Warning",
            "11 UGG3106 Warning",
            "12 UGG3106 Warning",
            "16 UGG3105 Warning",
            "19 UGG3106 Warning",
            "20 UGG3105 Info",
            "22 UGG3106 Info",
            "28 UGG3106 Info",
            "29 UGG3106 Info",
            "33 UGG3106 Info",
            "36 UGG3004 Warning",
            "44 UGG3105 Warning",
            "47 UGG3105 Info",
            "54 UGG3004 Warning",
            "59 UGG3004 Warning",
            "70 UGG3003 Warning",
            "82 UGG3106 Warning",
        };

        [Fact]
        public async Task ANormalProjectReportsEveryRowOfTheSampleAsBeforeAsync()
        {
            var options = new HarnessOptions
            {
                ExtraReferences = new[] { typeof(FactAttribute), typeof(Assert), typeof(Xunit.Sdk.IMessageSink) }
                    .Select(type => type.Assembly.Location)
                    .Distinct(StringComparer.Ordinal)
                    .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
                    .ToImmutableArray(),
            };

            var all = await AnalyzerHarness.RunAsync(options, null, SampleSource, ImplicitUsings).ConfigureAwait(true);

            var rows = all
                .Where(d => d.Id is "UGG3003" or "UGG3004" or "UGG3105" or "UGG3106")
                .Select(d => string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", d.Location.GetLineSpan().StartLinePosition.Line + 1, d.Id, d.Severity));
            Assert.Equal(NormalRows, rows, StringComparer.Ordinal);
        }

        [Fact]
        public async Task ABranchThatStepsALocalAndReturnsIsReportedAsync() =>
            Assert.Single(await EarlyReturnsAsync(CountSource).ConfigureAwait(true));

        [Fact]
        public async Task ABranchThatCopiesARecordAndReturnsIsNotAnEarlyExitAsync() =>
            Assert.Empty(await EarlyReturnsAsync(CopySource).ConfigureAwait(true));

        private static async Task<ImmutableArray<Diagnostic>> EarlyReturnsAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(new HarnessOptions { IsTestProject = true }, null, source).ConfigureAwait(false);
            return all.Where(d => d.GetMessage(CultureInfo.InvariantCulture).StartsWith(ReturnStart, StringComparison.Ordinal)).ToImmutableArray();
        }
    }
}
