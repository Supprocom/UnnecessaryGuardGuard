using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class GuardWalkerAuditRaisesTests
    {
        [Fact]
        public async Task AWhileLoopOverFieldElementsReportsWarningLikeAForLoopAsync()
        {
            const string member =
                "private readonly Row[] _slots = Array.Empty<Row>();\n"
                + "public void Rehash()\n"
                + "{\n"
                + "    int i = 0;\n"
                + "    while (i < _slots.Length)\n"
                + "    {\n"
                + "        if (_slots[i].IsPadding) { i++; continue; }\n"
                + "        Console.WriteLine(_slots[i].IsPadding);\n"
                + "        i++;\n"
                + "    }\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
        }

        [Fact]
        public async Task ADoLoopOverFieldElementsReportsWarningLikeAForLoopAsync()
        {
            const string member =
                "private readonly Row[] _slots = new[] { new Row() };\n"
                + "public void Rehash()\n"
                + "{\n"
                + "    int i = 0;\n"
                + "    do\n"
                + "    {\n"
                + "        if (_slots[i].IsPadding) { i++; continue; }\n"
                + "        Console.WriteLine(_slots[i].IsPadding);\n"
                + "        i++;\n"
                + "    }\n"
                + "    while (i < _slots.Length);\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
        }

        [Fact]
        public async Task AParameterlessFieldOnlyEarlyReturnLeavingFieldsIntactDoesNotFireAsync()
        {
            const string member =
                "private bool _running;\n"
                + "private int _ticks;\n"
                + "public void Tick()\n"
                + "{\n"
                + "    if (!_running) return;\n"
                + "    _ticks++;\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            Assert.Empty(diagnostics);
        }

        [Fact]
        public async Task AParameterlessEarlyReturnWhereBypassedFieldIsDestroyedFiresWarningAsync()
        {
            const string member =
                "private readonly List<int> _pending = new();\n"
                + "private bool _muted;\n"
                + "public void Mute(bool muted) { _muted = muted; }\n"
                + "public void Flush()\n"
                + "{\n"
                + "    if (_muted) { _pending.Clear(); return; }\n"
                + "    Console.WriteLine(_pending.Count);\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", hit.Id);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
        }

        [Fact]
        public async Task AnEarlyReturnAssigningEveryOutParameterFromBypassedInputDoesNotFireAsync()
        {
            const string member =
                "public void Project(int x, bool doubleIt, out int hi, out int lo)\n"
                + "{\n"
                + "    if (doubleIt) { hi = x + x; lo = x - 1; return; }\n"
                + "    hi = x + 1;\n"
                + "    lo = x + 2;\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            Assert.Empty(diagnostics);
        }

        [Fact]
        public async Task AnEarlyReturnAssigningAConstantOutParameterReportsInfoConsiderAsync()
        {
            const string member =
                "public void Project(int x, bool zeroHigh, out int hi, out int lo)\n"
                + "{\n"
                + "    if (zeroHigh) { hi = 0; lo = x - 1; return; }\n"
                + "    hi = x + 1;\n"
                + "    lo = x + 2;\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", hit.Id);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
            Assert.Contains("consider", hit.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AYieldBreakInsideAnIteratorLoopReportsInfoConsiderAsync()
        {
            const string member =
                "public IEnumerable<int> TakeAscending(int[] items, int stopAt)\n"
                + "{\n"
                + "    foreach (var item in items)\n"
                + "    {\n"
                + "        if (item >= stopAt) yield break;\n"
                + "        yield return item;\n"
                + "    }\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
            Assert.Contains("consider", hit.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnExactMinMaxRelaxationContinueDoesNotFireWhileExtraBypassedWorkReportsInfoAsync()
        {
            const string exactMember =
                "public void RelaxExact(int[] best, int candidate)\n"
                + "{\n"
                + "    for (int i = 0; i < best.Length; i++)\n"
                + "    {\n"
                + "        if (candidate >= best[i]) continue;\n"
                + "        best[i] = candidate;\n"
                + "    }\n"
                + "}\n";
            Assert.Empty(await GuardDiagnosticsAsync(exactMember).ConfigureAwait(true));

            const string extraWorkMember =
                "public void RelaxWithSideWork(int[] best, int[] parents, int candidate)\n"
                + "{\n"
                + "    for (int i = 0; i < best.Length; i++)\n"
                + "    {\n"
                + "        if (candidate >= best[i]) continue;\n"
                + "        best[i] = candidate;\n"
                + "        parents[i] = i;\n"
                + "    }\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(extraWorkMember).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
            Assert.Contains("consider", hit.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AFirstMatchBreakDoesNotFireWhileAccumulatorBreakReportsInfoConsiderAsync()
        {
            const string firstMatch =
                "public bool HasNegative(int[] values)\n"
                + "{\n"
                + "    bool found = false;\n"
                + "    foreach (var v in values) { if (v < 0) { found = true; break; } }\n"
                + "    return found;\n"
                + "}\n";
            Assert.Empty(await GuardDiagnosticsAsync(firstMatch).ConfigureAwait(true));

            const string accumulatorBreak =
                "public double SumUntilInfinite(double[] values)\n"
                + "{\n"
                + "    double sum = 0d;\n"
                + "    foreach (var v in values) { sum += v; if (double.IsInfinity(sum)) break; }\n"
                + "    return sum;\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(accumulatorBreak).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
            Assert.Contains("consider", hit.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnEquivalentFastPathDoesNotFireWhileInputReadNotWritingOutputsReportsWarningAsync()
        {
            const string fastPath =
                "public void CopyOrFill(int[] src, int[] dst, bool bulk)\n"
                + "{\n"
                + "    if (bulk) { Array.Copy(src, dst, src.Length); return; }\n"
                + "    for (int i = 0; i < src.Length; i++) dst[i] = src[i];\n"
                + "}\n";
            Assert.Empty(await GuardDiagnosticsAsync(fastPath).ConfigureAwait(true));

            const string nonCovering =
                "private int _lastLength;\n"
                + "public void CopyInto(int[] src, int[] dst, bool skipCopy)\n"
                + "{\n"
                + "    if (skipCopy) { _lastLength = src.Length; return; }\n"
                + "    for (int i = 0; i < src.Length; i++) dst[i] = src[i];\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(nonCovering).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal("UGG3105", hit.Id);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);

            const string uncertainHelper =
                "private static void CustomFill(int[] src, int len) { _ = src; _ = len; }\n"
                + "public void CopyOrDelegate(int[] src, int[] dst, bool custom)\n"
                + "{\n"
                + "    if (custom) { CustomFill(src, src.Length); return; }\n"
                + "    for (int i = 0; i < src.Length; i++) dst[i] = src[i];\n"
                + "}\n";
            var uncertain = Assert.Single(await GuardDiagnosticsAsync(uncertainHelper).ConfigureAwait(true));
            Assert.Equal("UGG3105", uncertain.Id);
            Assert.Equal(DiagnosticSeverity.Info, uncertain.Severity);
            Assert.Contains("consider", uncertain.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnExhaustiveEnumSwitchWithoutDefaultInsideALoopReportsDropWarningAsync()
        {
            const string member =
                "public enum Mode { A, B }\n"
                + "public int CountModes(Mode[] modes)\n"
                + "{\n"
                + "    int a = 0;\n"
                + "    int b = 0;\n"
                + "    foreach (var m in modes)\n"
                + "    {\n"
                + "        switch (m) { case Mode.A: a++; break; case Mode.B: b++; break; }\n"
                + "    }\n"
                + "    return a + b;\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member, new HarnessOptions { IsPackable = true }).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal("UGG3002", hit.Id);
            Assert.Equal(DiagnosticSeverity.Warning, hit.Severity);
        }

        [Fact]
        public async Task ACoalesceWithAHardcodedDefaultReportsReplaceWarningWhileComputedCoalesceDoesNotFireAsync()
        {
            const string hardcoded =
                "private static readonly IReadOnlyList<string> DefaultTags = Array.AsReadOnly(new[] { \"a\", \"b\" });\n"
                + "public int OrZero(int? x) => x ?? 0;\n"
                + "public IReadOnlyList<string> OrList(IReadOnlyList<string>? xs) => xs ?? DefaultTags;\n";
            var diagnostics = await GuardDiagnosticsAsync(hardcoded).ConfigureAwait(true);
            Assert.Equal(2, diagnostics.Length);
            Assert.All(diagnostics, d =>
            {
                Assert.Equal("UGG3103", d.Id);
                Assert.True(d.Severity >= DiagnosticSeverity.Warning);
            });

            const string computed =
                "public string OrFallback(string? primary, string fallback) => primary ?? fallback;\n";
            Assert.Empty(await GuardDiagnosticsAsync(computed).ConfigureAwait(true));
        }

        [Fact]
        public async Task APropertyBoundClampOnComputedExpressionReportsClampWarningAsync()
        {
            const string member =
                "public sealed class LimitCfg { public int MaxWidth { get; init; } }\n"
                + "public int ClampWidth(int[] widths, LimitCfg cfg)\n"
                + "{\n"
                + "    return Math.Min(widths.Length, cfg.MaxWidth);\n"
                + "}\n";
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var hit = Assert.Single(diagnostics);
            Assert.Equal("UGG3104", hit.Id);
            Assert.Equal(DiagnosticSeverity.Info, hit.Severity);
        }
    }
}
