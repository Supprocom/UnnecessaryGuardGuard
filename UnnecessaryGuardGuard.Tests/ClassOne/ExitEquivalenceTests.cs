using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A part whose exit does what the code below it does is reported (owner, 15 Dec: a guard that drops nothing is unnecessary).</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class ExitEquivalenceTests
    {
        [Fact]
        public Task AReturnWhoseBypassedLoopRunsZeroTimesIsReportedAsync() => VerifyAsync("""
            public void M(int n) { if ({|UGG1002:n == 0|}) return; for (int i = 0; i < n; i++) { } }
            """);

        [Fact]
        public Task AReturnedConstantThatTheCodeBelowGivesToIsReportedAsync() => VerifyAsync("""
            public int M(int n) { int s = 0; if ({|UGG1002:n < 1|}) return 0; for (int i = 0; i < n; i++) { s += i; } return s; }
            """);

        [Fact]
        public async Task AReturnWhoseBypassedCodeWritesAFieldIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            private int _f;
            public void M(int n) { if (n == 0) return; _f = n; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AReturnedConstantTheCodeBelowDoesNotGiveIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public int M(int n) { if (n < 1) return 0; return n + 1; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AReturnWhoseBypassedCodeWouldDivideByZeroIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public int M(int n) { if (n == 0) return 0; return 10 / n; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AReturnWhoseBypassedCodeCallsSomethingUnknownIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public void M(int n) { if (n == 0) return; Use(n); }
            private static void Use(int n) { System.Console.WriteLine(n); }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public Task AContinueWhoseBypassedCodeWritesOnlyLoopLocalsIsReportedAsync() => VerifyAsync("""
            public int M(int[] items)
            {
                var total = 0;
                foreach (var item in items) { if ({|UGG1002:item == 0|}) continue; var t = item * 0; var u = t; }
                return total;
            }
            """);

        [Fact]
        public async Task AContinueWhoseBypassedCodeWritesAnOuterLocalIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public int M(int[] items)
            {
                var total = 0;
                foreach (var item in items) { if (item == 0) continue; total += item; }
                return total;
            }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        private static async Task<bool> ReportsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", System.StringComparison.Ordinal));
        }

        [Fact]
        public async Task AContinueOnTypesTheLaterTestOfAnUnrelatedClassNeverSeesIsReportedAsync() =>
            Assert.True(await ReportsAsync("""
            public bool M(object[] items)
            {
                foreach (var o in items) { if (o is System.IO.Stream or System.Text.StringBuilder) continue; if (o is System.Exception) return true; }
                return false;
            }
            """).ConfigureAwait(true));

        [Fact]
        public async Task AContinueOnTypesWhoseLaterTestIsOfADerivedClassIsKeptAsync() =>
            Assert.False(await ReportsAsync("""
            public bool M(object[] items)
            {
                foreach (var o in items) { if (o is System.IO.Stream or System.Text.StringBuilder) continue; if (o is System.IO.MemoryStream) return true; }
                return false;
            }
            """).ConfigureAwait(true));

        [Fact]
        public async Task AContinueOnTypesWhoseLaterTestIsOfAnInterfaceIsKeptAsync() =>
            Assert.False(await ReportsAsync("""
            public bool M(object[] items)
            {
                foreach (var o in items) { if (o is System.IO.Stream or System.Text.StringBuilder) continue; if (o is System.IDisposable) return true; }
                return false;
            }
            """).ConfigureAwait(true));

        [Fact]
        public async Task AContinueOnTypesWhoseValueIsReassignedBeforeTheLaterTestIsKeptAsync() =>
            Assert.False(await ReportsAsync("""
            public bool M(object[] items)
            {
                foreach (var o0 in items) { var o = o0; if (o is System.IO.Stream or System.Text.StringBuilder) continue; o = items[0]; if (o is System.Exception) return true; }
                return false;
            }
            """).ConfigureAwait(true));
    }
}
