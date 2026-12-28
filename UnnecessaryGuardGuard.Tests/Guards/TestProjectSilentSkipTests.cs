using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Compiles the full work-order sample (<c>Tests.cs</c>, keeping every method word for word on its original line numbers 1..83)
    /// against the suite's own xunit v3 assemblies and checks every R, G, and O row plus summary and mode comparisons.
    /// </summary>
    public sealed class TestProjectSilentSkipTests
    {
        private const string SampleFilePath = "/src/File0.cs";
        private const string SummaryId = "UGG0001";
        private const string MissingWhyId = "UGG3003";
        private const string StaleOverrideId = "UGG3004";
        private const string SkipId = "UGG3105";
        private const string SwallowId = "UGG3106";
        private const string SkipListingId = "UGGO3105";
        private const string SwallowListingId = "UGGO3106";
        private const string ReplaceListingId = "UGGO3103";

        private const string TestReturnMessage =
            "[silent narrowing] The method ends here, the test still passes, and nothing shows that the rest never ran. "
            + "Make it visible: fail or throw; or call your test framework's own skip. "
            + "Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.";

        private const string TestContinueMessage =
            "[silent narrowing] The rest of the loop is passed over, the test still passes, and nothing shows it. "
            + "Make it visible: fail or throw; or call your test framework's own skip. "
            + "Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.";

        private const string HelperSkipMessage =
            "[silent narrowing] When this check fails, the input is passed over and nothing records it. "
            + "Make it visible: throw; or log it; or count it or store the reason, and print, log or throw on that. "
            + "Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.";

        private const string SwallowMessage =
            "[silent narrowing] This catch ends normally and nothing records the exception. "
            + "Rethrow it; or log it; or count it or store it, and print, log or throw on that. "
            + "Only if this catch really can't do any of these, explain it with '// UGG override: UGG3106' and Why:.";

        private const string ExpectedTestProjectSummary =
            "UnnecessaryGuardGuard: test project, checked only for silent skips and swallowed exceptions: skip 15, swallow 5; overrides: UGG3105 x2, UGG3106 x2.";

        private const string NormalSummaryPrefix = "UnnecessaryGuardGuard: silent narrowings reported:";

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

        private static readonly ImmutableArray<MetadataReference> XunitReferences = LoadXunitReferences();

        private static readonly ImmutableArray<DiagnosticAnalyzer> Analyzers =
            ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer());

        private static readonly int[] NormalSwallowLines = { 10, 11, 12, 19, 82 };

        private static readonly SemaphoreSlim InitGate = new(1, 1);

        private static SampleRuns? _cachedRuns;

        [Fact]
        public Task R01EarlyReturnAsync() => AssertWarningAsync(9, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R02EmptyCatchAsync() => AssertWarningAsync(10, SwallowId, SwallowMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R03CatchTypedAsync() => AssertWarningAsync(11, SwallowId, SwallowMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R04CatchReturnAsync() => AssertWarningAsync(12, SwallowId, SwallowMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R05OsReturnAsync() => AssertWarningAsync(13, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R06EnvReturnAsync() => AssertWarningAsync(14, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R07FileReturnAsync() => AssertWarningAsync(15, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R08ContinueAsync() => AssertWarningAsync(16, SkipId, TestContinueMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R10AsyncReturnAsync() => AssertWarningAsync(17, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R11TaskReturnAsync() => AssertWarningAsync(18, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R12SwallowAroundAssertAsync() => AssertWarningAsync(19, SwallowId, SwallowMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R13ReturnWithoutAssertAsync() => AssertWarningAsync(30, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R14ReturnAfterCallAsync() => AssertWarningAsync(31, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R15AnyAttributeAsync() => AssertWarningAsync(40, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R16ElseReturnAsync() => AssertWarningAsync(41, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R17BranchOnlySetsLocalAsync() => AssertWarningAsync(72, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R18ValueTaskAsync() => AssertWarningAsync(73, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task R19AfterAnAssertionAsync() => AssertWarningAsync(74, SkipId, TestReturnMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task FixtureDisposeAsync() => AssertWarningAsync(82, SwallowId, SwallowMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task HelperUsesExistingSkipTextAsync() => AssertWarningAsync(44, SkipId, HelperSkipMessage, TestContext.Current.CancellationToken);

        [Fact]
        public Task G01BranchAssertsAsync() => AssertCleanLineAsync(20, TestContext.Current.CancellationToken);

        [Fact]
        public Task G02FailAsync() => AssertCleanLineAsync(21, TestContext.Current.CancellationToken);

        [Fact]
        public Task G03CatchAssertsAsync() => AssertCleanLineAsync(22, TestContext.Current.CancellationToken);

        [Fact]
        public Task G04ThrowsAsync() => AssertCleanLineAsync(23, TestContext.Current.CancellationToken);

        [Fact]
        public Task G05OutputLineAsync() => AssertCleanLineAsync(24, TestContext.Current.CancellationToken);

        [Fact]
        public Task G06AssertNotNullAsync() => AssertCleanLineAsync(25, TestContext.Current.CancellationToken);

        [Fact]
        public Task G07ThrowInsteadAsync() => AssertCleanLineAsync(26, TestContext.Current.CancellationToken);

        [Fact]
        public Task G08ReplaceAsync() => AssertCleanLineAsync(27, TestContext.Current.CancellationToken);

        [Fact]
        public Task G09CatchFlagAsync() => AssertCleanLineAsync(28, TestContext.Current.CancellationToken);

        [Fact]
        public Task G10CatchKeptAsync() => AssertCleanLineAsync(29, TestContext.Current.CancellationToken);

        [Fact]
        public Task G11NothingAfterAsync() => AssertCleanLineAsync(32, TestContext.Current.CancellationToken);

        [Fact]
        public Task G12CatchOutputAsync() => AssertCleanLineAsync(33, TestContext.Current.CancellationToken);

        [Fact]
        public Task G13CallsHelperAsync() => AssertCleanLineAsync(43, TestContext.Current.CancellationToken);

        [Fact]
        public Task G14NoAttributeAsync() => AssertCleanLineAsync(45, TestContext.Current.CancellationToken);

        [Fact]
        public Task G15SkipCallAsync() => AssertCleanLineAsync(46, TestContext.Current.CancellationToken);

        [Fact]
        public Task G16LambdaAsync() => AssertCleanLineAsync(47, TestContext.Current.CancellationToken);

        [Fact]
        public Task G17WholeBodyInIfAsync() => AssertCleanLineAsync(75, TestContext.Current.CancellationToken);

        [Fact]
        public async Task O01OverrideAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 34, 39);
            Assert.DoesNotContain(found, d => string.Equals(d.Id, SkipId, StringComparison.Ordinal) || string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            var listing = Assert.Single(found);
            Assert.Equal(SkipListingId, listing.Id);
            Assert.Equal(DiagnosticSeverity.Info, listing.Severity);
            Assert.Equal(36, LineOf(listing));
        }

        [Fact]
        public async Task O02OverrideOnSwallowAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 48, 52);
            Assert.DoesNotContain(found, d => string.Equals(d.Id, SwallowId, StringComparison.Ordinal) || string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            var listing = Assert.Single(found);
            Assert.Equal(SwallowListingId, listing.Id);
            Assert.Equal(DiagnosticSeverity.Info, listing.Severity);
            Assert.Equal(49, LineOf(listing));
        }

        [Fact]
        public async Task O03StaleOverrideAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 53, 57);
            var stale = Assert.Single(found, d => string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, stale.Severity);
            Assert.Equal(54, LineOf(stale));
            var listing = Assert.Single(found, d => string.Equals(d.Id, SkipListingId, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, listing.Severity);
            Assert.Equal(54, LineOf(listing));
            Assert.Equal(2, found.Count);
        }

        [Fact]
        public async Task O04OtherIdAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 58, 62);
            Assert.True(found.Count == 0, "Expected no diagnostics on O04_OtherId, found: " + FormatDiagnostics(found));
        }

        [Fact]
        public async Task O05OverrideOnBranchWithCallAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 63, 68);
            Assert.DoesNotContain(found, d => string.Equals(d.Id, SkipId, StringComparison.Ordinal) || string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            var listing = Assert.Single(found);
            Assert.Equal(SkipListingId, listing.Id);
            Assert.Equal(DiagnosticSeverity.Info, listing.Severity);
            Assert.Equal(65, LineOf(listing));
        }

        [Fact]
        public async Task O06NoWhyAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var found = OnLines(runs.TestProject, 69, 71);
            var missingWhy = Assert.Single(found, d => string.Equals(d.Id, MissingWhyId, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, missingWhy.Severity);
            Assert.Equal(70, LineOf(missingWhy));
            var listing = Assert.Single(found, d => string.Equals(d.Id, SwallowListingId, StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, listing.Severity);
            Assert.Equal(70, LineOf(listing));
            Assert.Equal(2, found.Count);
        }

        [Fact]
        public async Task TestProjectSummaryLineAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var summary = Assert.Single(runs.TestProject, d => string.Equals(d.Id, SummaryId, StringComparison.Ordinal));
            Assert.Equal(ExpectedTestProjectSummary, MessageOf(summary));
        }

        [Fact]
        public async Task TestProjectHasNoExtraFindingsAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            var actual = string.Join(
                ", ",
                runs.TestProject
                    .GroupBy(d => d.Id, StringComparer.Ordinal)
                    .OrderBy(group => group.Key, StringComparer.Ordinal)
                    .Select(group => string.Format(CultureInfo.InvariantCulture, "{0}={1}", group.Key, group.Count())));
            Assert.Equal("UGG0001=1, UGG3003=1, UGG3004=1, UGG3105=15, UGG3106=5, UGGO3105=3, UGGO3106=2", actual);
        }

        [Fact]
        public async Task NormalProjectKeepsNormalSummaryAndFindsNonTestIdsAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AssertNormalProjectDiagnostics(runs.NormalProject);
        }

        [Fact]
        public async Task PackableTestProjectReportsNormalAnalysisAsync()
        {
            var runs = await GetRunsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AssertNormalProjectDiagnostics(runs.PackableTestProject);
            var normal = runs.NormalProject.Select(FormatSignature).ToList();
            var packable = runs.PackableTestProject.Select(FormatSignature).ToList();
            Assert.Equal(normal, packable, StringComparer.Ordinal);
        }

        private static async Task AssertWarningAsync(int line, string expectedId, string expectedMessage, CancellationToken cancellationToken)
        {
            var runs = await GetRunsAsync(cancellationToken).ConfigureAwait(false);
            var onLine = OnLines(runs.TestProject, line, line);
            Assert.True(onLine.Count == 1, "Expected 1 diagnostic on line " + line.ToString(CultureInfo.InvariantCulture) + ", found: " + FormatDiagnostics(onLine));
            var found = onLine[0];
            Assert.Equal(expectedId, found.Id);
            Assert.Equal(DiagnosticSeverity.Warning, found.Severity);
            Assert.Equal(line, LineOf(found));
            Assert.Equal(expectedMessage, MessageOf(found));
        }

        private static async Task AssertCleanLineAsync(int line, CancellationToken cancellationToken)
        {
            var runs = await GetRunsAsync(cancellationToken).ConfigureAwait(false);
            var onLine = OnLines(runs.TestProject, line, line);
            Assert.True(onLine.Count == 0, "Expected no diagnostics on line " + line.ToString(CultureInfo.InvariantCulture) + ", found: " + FormatDiagnostics(onLine));
        }

        private static void AssertNormalProjectDiagnostics(ImmutableArray<Diagnostic> diagnostics)
        {
            var summary = Assert.Single(diagnostics, d => string.Equals(d.Id, SummaryId, StringComparison.Ordinal));
            Assert.StartsWith(NormalSummaryPrefix, MessageOf(summary), StringComparison.Ordinal);
            Assert.DoesNotContain(TestReturnMessage, diagnostics.Select(MessageOf), StringComparer.Ordinal);
            Assert.DoesNotContain(TestContinueMessage, diagnostics.Select(MessageOf), StringComparer.Ordinal);

            var helper = Assert.Single(OnLines(diagnostics, 44, 44));
            Assert.Equal(SkipId, helper.Id);
            Assert.Equal(DiagnosticSeverity.Warning, helper.Severity);
            Assert.Equal(HelperSkipMessage, MessageOf(helper));

            foreach (var line in NormalSwallowLines)
            {
                var swallow = Assert.Single(OnLines(diagnostics, line, line));
                Assert.Equal(SwallowId, swallow.Id);
                Assert.Equal(DiagnosticSeverity.Warning, swallow.Severity);
                Assert.Equal(SwallowMessage, MessageOf(swallow));
            }

            Assert.Contains(OnLines(diagnostics, 34, 39), d => string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            var otherOverride = OnLines(diagnostics, 58, 62);
            Assert.Contains(otherOverride, d => string.Equals(d.Id, StaleOverrideId, StringComparison.Ordinal));
            Assert.Contains(otherOverride, d => string.Equals(d.Id, ReplaceListingId, StringComparison.Ordinal));
            Assert.Contains(OnLines(diagnostics, 20, 20), d => string.Equals(d.Id, SkipId, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info);
        }

        private static async Task<SampleRuns> GetRunsAsync(CancellationToken cancellationToken)
        {
            if (Volatile.Read(ref _cachedRuns) is { } existing)
            {
                return existing;
            }

            await InitGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (Volatile.Read(ref _cachedRuns) is { } loaded)
                {
                    return loaded;
                }

                var testProject = await AnalyzeModeAsync(isTestProject: true, isPackable: false).ConfigureAwait(false);
                var normalProject = await AnalyzeModeAsync(isTestProject: false, isPackable: false).ConfigureAwait(false);
                var packableTestProject = await AnalyzeModeAsync(isTestProject: true, isPackable: true).ConfigureAwait(false);
                var runs = new SampleRuns(testProject, normalProject, packableTestProject);
                Volatile.Write(ref _cachedRuns, runs);
                return runs;
            }
            finally
            {
                _ = InitGate.Release();
            }
        }

        private static async Task<ImmutableArray<Diagnostic>> AnalyzeModeAsync(bool isTestProject, bool isPackable)
        {
            var options = new HarnessOptions
            {
                IsTestProject = isTestProject,
                IsPackable = isPackable,
                ExtraReferences = XunitReferences,
            };
            var compilation = AnalyzerHarness.Compile(options, SampleSource, ImplicitUsings);
            var (errors, diagnostics) = await AnalyzerHarness.CompileAndAnalyzeAsync(compilation, options, Analyzers).ConfigureAwait(false);
            Assert.True(errors.IsEmpty, "Sample source does not compile:\n" + string.Join("\n", errors));
            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
            return diagnostics;
        }

        private static ImmutableArray<MetadataReference> LoadXunitReferences()
        {
            string[] paths =
            {
                typeof(FactAttribute).Assembly.Location,
                typeof(Assert).Assembly.Location,
                typeof(Xunit.Sdk.IMessageSink).Assembly.Location,
            };

            return paths
                .Distinct(StringComparer.Ordinal)
                .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
                .ToImmutableArray();
        }

        private static List<Diagnostic> OnLines(ImmutableArray<Diagnostic> diagnostics, int startLine, int endLine) =>
            diagnostics
                .Where(d => d.Location.IsInSource
                    && string.Equals(d.Location.SourceTree?.FilePath, SampleFilePath, StringComparison.Ordinal)
                    && LineOf(d) >= startLine
                    && LineOf(d) <= endLine)
                .ToList();

        private static int LineOf(Diagnostic diagnostic) =>
            diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;

        private static string MessageOf(Diagnostic diagnostic) =>
            diagnostic.GetMessage(CultureInfo.InvariantCulture);

        private static string FormatSignature(Diagnostic diagnostic)
        {
            var position = diagnostic.Location.GetLineSpan().StartLinePosition;
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}",
                diagnostic.Id,
                diagnostic.Severity,
                position.Line + 1,
                position.Character + 1,
                MessageOf(diagnostic));
        }

        private static string FormatDiagnostics(List<Diagnostic> diagnostics) =>
            string.Join(
                "; ",
                diagnostics.Select(d =>
                    string.Format(CultureInfo.InvariantCulture, "{0} {1} L{2}: {3}", d.Id, d.Severity, LineOf(d), MessageOf(d))));

        private sealed record SampleRuns(
            ImmutableArray<Diagnostic> TestProject,
            ImmutableArray<Diagnostic> NormalProject,
            ImmutableArray<Diagnostic> PackableTestProject);
    }
}
