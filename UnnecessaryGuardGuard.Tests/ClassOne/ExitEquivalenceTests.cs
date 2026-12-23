using System;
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

        // Claude Overwatch, 2026-12-22: with int locals, skipping `total += 0` is the same as doing it.
        [Fact]
        public Task AContinueWhoseBypassedCodeAddsZeroToAnOuterLocalIsReportedAsync() => VerifyAsync("""
            public int M(int[] items)
            {
                var total = 0;
                foreach (var item in items) { if ({|UGG1002:item == 0|}) continue; total += item; }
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
                foreach (var item in items) { if (item == 0) continue; total += item + 1; }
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

        private const string BinomialWide = """
            internal static float Wide(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Math.Min(k, n - k);
                if (k >= LIMIT) return float.PositiveInfinity;
                var r = 1f;
                for (var i = 1; i <= k; i++)
                {
                    r = r * (float)(n - k + i) / i;
                    if (float.IsInfinity(r)) break;
                }

                if (float.IsPositiveInfinity(r)) return Slow(n, k);
                return r;
            }

            private static float Slow(long n, int k)
            {
                var r = 1f;
                for (var i = 1; i <= k; i++) r = r * ((float)(n - k + i) / i);
                return r;
            }
            """;

        private static async Task<bool> ReportsAsync(string members, string lineText)
        {
            var source = Wrap(members);
            var line = Array.FindIndex(source.Split('\n'), text => text.Contains(lineText, StringComparison.Ordinal));
            Assert.True(line >= 0, lineText);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }

        [Fact]
        public async Task AReturnedInfinityIsKeptWhenTheCodeBelowNeedsAHelperRunAsync()
        {
            // The guard at 600 is kept: the helper below it loops to k, which reaches int.MaxValue, where the counter wraps and the loop never ends
            // (CC-0513, Overwatch 21 Dec: removing the guard changes what the code does at k = int.MaxValue).
            Assert.False(await ReportsAsync(BinomialWide.Replace("LIMIT", "600", StringComparison.Ordinal), "if (k >= 600)").ConfigureAwait(true));
        }

        [Fact]
        public async Task AReturnedInfinityIsKeptWhenTheProductBelowDoesNotOverflowAsync()
        {
            // k = 5, n = 10 gives 252: the guard at 5 changes the result.
            Assert.False(await ReportsAsync(BinomialWide.Replace("LIMIT", "5", StringComparison.Ordinal), "if (k >= 5)").ConfigureAwait(true));
        }

        [Fact]
        public async Task AReturnedInfinityIsKeptWhenTheMinIsNotTheOneTheGuardReadsAsync()
        {
            // Without k = Min(k, n - k) nothing says n - k >= k: with n = k the product is 1.
            var members = BinomialWide.Replace("LIMIT", "600", StringComparison.Ordinal).Replace("k = (int)Math.Min(k, n - k);", string.Empty, StringComparison.Ordinal);
            Assert.False(await ReportsAsync(members, "if (k >= 600)").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakAtInfinityWhoseLoopKeepsInfinityIsReportedAsync()
        {
            var members = BinomialWide.Replace("LIMIT", "600", StringComparison.Ordinal);
            Assert.True(await ReportsAsync(members, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakOutOfACountingLoopWhoseBoundReachesTheCounterTypeMaximumIsKeptAsync()
        {
            // Without `if (k >= 600) return`, k reaches int.MaxValue and `i <= k` never ends (CC-0513 shape): no proof that the loop ends.
            var members = BinomialWide.Replace("if (k >= LIMIT) return float.PositiveInfinity;", string.Empty, StringComparison.Ordinal);
            Assert.False(await ReportsAsync(members, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakAfterAFloatMinIsKeptAsync()
        {
            // Above 2^24 a single-precision Min can round up past n - k, so 2k <= n is no longer guaranteed (CC-0647).
            var above = BinomialWide.Replace("LIMIT", "20000000", StringComparison.Ordinal).Replace("Math.Min(k, n - k)", "MathF.Min(k, n - k)", StringComparison.Ordinal);
            Assert.False(await ReportsAsync(above, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakOutOfACountingLoopWhoseCounterIsWrittenAgainIsKeptAsync()
        {
            var members = BinomialWide.Replace("LIMIT", "600", StringComparison.Ordinal).Replace("r = r * (float)(n - k + i) / i;", "r = r * (float)(n - k + i) / i; i = i + 0;", StringComparison.Ordinal);
            Assert.False(await ReportsAsync(members, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakWhoseLoopWouldChangeTheValueIsKeptAsync()
        {
            Assert.False(await ReportsAsync("""
                internal static float M(int k)
                {
                    var r = 1f;
                    for (var i = 1; i <= k; i++)
                    {
                        r = -r * 2f;
                        if (float.IsInfinity(r)) break;
                    }

                    return r;
                }
                """, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        [Fact]
        public async Task ABreakOutOfALoopThatMayNotEndIsKeptAsync()
        {
            var members = BinomialWide.Replace("LIMIT", "600", StringComparison.Ordinal).Replace("i <= k; i++", "i <= k; ", StringComparison.Ordinal).Replace("if (float.IsInfinity(r)) break;", "i++; if (float.IsInfinity(r)) break;", StringComparison.Ordinal);
            Assert.False(await ReportsAsync(members, "if (float.IsInfinity(r)) break;").ConfigureAwait(true));
        }

        // The method below the guard copies what a helper collected: for no items the helper's loop runs over an array of length 0, so its
        // list is empty and so is the returned array.
        private const string CollectedCopy = """
            public int[] M(int[] items)
            {
                if (items.Length == 0) return System.Array.Empty<int>();
                var kept = Kept(items);
                var result = new int[kept.Count];
                for (var i = 0; i < kept.Count; i++) { result[i] = kept[i]; }
                return result;
            }

            private static System.Collections.Generic.List<int> Kept(int[] items)
            {
                var copy = Copy(items);
                var kept = new System.Collections.Generic.List<int>();
                for (var i = 0; i < copy.Length; i++) { kept.Add(copy[i]); }
                return kept;
            }

            private static int[] Copy(int[] items)
            {
                var copy = new int[items.Length];
                for (var i = 0; i < items.Length; i++) { copy[i] = items[i]; }
                return copy;
            }

            private static int _calls;
            """;

        private const string CollectedGuard = "if (items.Length == 0) return System.Array.Empty<int>();";

        [Fact]
        public async Task AReturnedEmptyArrayTheCodeBelowBuildsFromAnEmptyListIsReportedAsync() =>
            Assert.True(await ReportsAsync(CollectedCopy, CollectedGuard).ConfigureAwait(true));

        [Theory]
        // An effect on the way: the helper counts its calls in a field.
        [InlineData("var copy = Copy(items);", "_calls++; var copy = Copy(items);")]
        // Another exception: the helper reads the first item, which there is none of.
        [InlineData("var copy = new int[items.Length];", "var first = items[0]; var copy = new int[items.Length];")]
        // A result that differs in its length: an element the helper adds whatever it is given.
        [InlineData("return kept;", "kept.Add(0); return kept;")]
        // And one the caller adds room for.
        [InlineData("new int[kept.Count];", "new int[kept.Count + 1];")]
        // The list is handed to code that may add to it.
        [InlineData("return kept;", "Grow(kept); return kept;")]
        public async Task AReturnedEmptyArrayTheCodeBelowDoesNotBuildIsKeptAsync(string from, string to)
        {
            var members = CollectedCopy.Replace(from, to, StringComparison.Ordinal)
                + "\nprivate static void Grow(System.Collections.Generic.List<int> list) { list.Add(0); }";
            Assert.False(await ReportsAsync(members, CollectedGuard).ConfigureAwait(true));
        }

        // The helper takes an interface, so its count can change, and it calls a method of the program before it reads that count.
        [Fact]
        public async Task AHelperCallThatChangesNoLengthLeavesTheCountOfAnInterfaceKnownAsync() =>
            Assert.True(await ReportsAsync(
                """
                public int[] M(System.Collections.Generic.IReadOnlyList<int> items)
                {
                    if (items.Count == 0) return System.Array.Empty<int>();
                    var kept = Kept(items.Count, items);
                    var result = new int[kept.Count];
                    for (var i = 0; i < kept.Count; i++) { result[i] = kept[i]; }
                    return result;
                }

                private static System.Collections.Generic.List<int> Kept(int count, System.Collections.Generic.IReadOnlyList<int> items)
                {
                    var order = Order(count);
                    var copy = new int[items.Count];
                    var kept = new System.Collections.Generic.List<int>();
                    for (var i = 0; i < copy.Length; i++) { kept.Add(items[order[i]]); }
                    return kept;
                }

                private static int[] Order(int count)
                {
                    var order = new int[count];
                    for (var i = 0; i < count; i++) { order[i] = i; }
                    return order;
                }
                """,
                "if (items.Count == 0) return System.Array.Empty<int>();").ConfigureAwait(true));

        [Fact]
        public Task AReturnWhoseBypassedCodeCallsCalleesThatWriteOnlyLocalsIsReportedAsync() => VerifyAsync("""
            public void M(float v)
            {
                if ({|UGG1002:v == 0f|}) return;
                var a = Twice(v);
                Split(a, out var lo, out var hi);
                Nothing(lo, hi);
            }
            private static float Twice(float x) { return x * 2f; }
            private static void Split(float x, out float lo, out float hi) { lo = x; hi = 0f; }
            private void Nothing(float a, float b) { }
            """);

        [Fact]
        public async Task AReturnWhoseBypassedCodeCallsACalleeThatWritesAFieldIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            private float _f;
            public void M(float v) { if (v == 0f) return; Store(v); }
            private void Store(float x) { _f = x; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AReturnWhoseBypassedCodeCallsACalleeThatCanDivideByZeroIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public void M(int n, int d) { if (n == 0) return; Div(n, d); }
            private static int Div(int a, int b) { return a / b; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Fact]
        public async Task AReturnedNaNThatTheCalleeAlsoReturnsForThatSizeIsReportedAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public float M(float[] a)
            {
                var n = a.Length;
                if (n <= 1) return float.NaN;
                return Inner(a);
            }
            private static float Inner(float[] x) { if (x.Length <= 1) return float.NaN; return 0f; }
            """)).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => d.Id is "UGG1002");
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001");
        }

        [Fact]
        public async Task AReturnedNaNThatTheCalleeDoesNotReturnForThatSizeIsKeptAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            public float M(float[] a)
            {
                var n = a.Length;
                if (n <= 1) return float.NaN;
                return Inner(a);
            }
            private static float Inner(float[] x) { return 0f; }
            """)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }

        [Theory]
        [InlineData("var a = new int[n]; for (var i = 0; i < a.Length; i++) a[i] = i; return a;", true)]
        [InlineData("var a = new int[n]; for (var i = 0; i < n; i++) a[i] = i; return a;", true)]
        [InlineData("var a = new int[n]; for (var i = 0; i < n; i++) a[k] = i; return a;", false)]
        [InlineData("var a = new int[n]; for (var i = 0; i < n; i++) a[i + 1] = i; return a;", false)]
        [InlineData("var a = new int[n]; for (var i = 0; i <= n; i++) a[i] = i; return a;", false)]
        [InlineData("var a = new int[n]; _kept = a; for (var i = 0; i < n; i++) a[i] = i; return a;", false)]
        [InlineData("var a = new int[n]; Keep(a); for (var i = 0; i < n; i++) a[i] = i; return a;", false)]
        [InlineData("var a = new int[n]; System.Action keep = () => _kept = a; for (var i = 0; i < n; i++) a[i] = i; keep(); return a;", false)]
        [InlineData("object[] a = new string[n]; for (var i = 0; i < n; i++) a[i] = i; return new int[n];", false)]
        public async Task AWriteIntoTheArrayTheBypassedCodeMadeIsNoEffectAsync(string make, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
            private int[] _kept;
            private void Keep(int[] x) { _kept = x; }
            public void M(int[] source, int k) { if (source.Length <= 1) return; Make(source.Length, k); }
            private int[] Make(int n, int k) { MAKE }
            """.Replace("MAKE", make, System.StringComparison.Ordinal))).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1002"));
        }
    }
}
