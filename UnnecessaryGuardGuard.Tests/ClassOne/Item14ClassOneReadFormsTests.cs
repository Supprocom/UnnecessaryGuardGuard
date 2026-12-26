using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Paired checks and soundness twins for Class One and Fact Engine read forms.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class Item14ClassOneReadFormsTests
    {
        private static readonly string[] ExitEquivalenceIds = { "UGG1002" };
        private static readonly string[] ClassOneOrTwoIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string ShortcutOneParam = """
            public static double M(double x)
            {
                var high = High(x);
                var magnitude = high & 0x7fffffff;
                if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d;
                var r = R(x * x);
                return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
            }
            private static int High(double v) { return (int)(System.BitConverter.DoubleToInt64Bits(v) >> 32); }
            private static double R(double z) { var p = z * (0.16 + z * -0.32); var q = 1.0 + z * -2.4; return p / q; }
            """;

        private const string ShortcutTwoParams = """
            public static double M(double x, int ignored)
            {
                var high = High(x, ignored);
                var magnitude = high & 0x7fffffff;
                if (magnitude <= 0x3c600000) return 1.5707963267948966d + 6.123233995736766E-17d;
                var r = R(x * x);
                return 1.5707963267948966d - (x - (6.123233995736766E-17d - x * r));
            }
            private static int High(double v, int ignored) { return (int)(System.BitConverter.DoubleToInt64Bits(v) >> 32); }
            private static double R(double z) { var p = z * (0.16 + z * -0.32); var q = 1.0 + z * -2.4; return p / q; }
            """;

        private const string LoopStaticEquals = """
            public void M(string start, string root, bool ignoreCase)
            {
                var comparison = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;
                string? dir = start;
                while (Inside(dir, root, comparison))
                {
                    Visit(dir!);
                    if (string.Equals(dir, root, comparison)) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private static bool Inside(string? path, string root, System.StringComparison comparison)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (string.Equals(path, root, comparison)) return true;
                return path.Length > root.Length && path.StartsWith(root, comparison);
            }
            private static void Visit(string s) { }
            """;

        private const string LoopInstanceEqualsWithComparison = """
            public void M(string start, string root, bool ignoreCase)
            {
                var comparison = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;
                string? dir = start;
                while (Inside(dir, root, comparison))
                {
                    Visit(dir!);
                    if (dir!.Equals(root, comparison)) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private static bool Inside(string? path, string root, System.StringComparison comparison)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (path.Equals(root, comparison)) return true;
                return path.Length > root.Length && path.StartsWith(root, comparison);
            }
            private static void Visit(string s) { }
            """;

        private const string LoopStaticEqualsNoComparison = """
            public void M(string start, string root)
            {
                string? dir = start;
                while (Inside(dir, root))
                {
                    Visit(dir!);
                    if (string.Equals(dir, root)) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private static bool Inside(string? path, string root)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (string.Equals(path, root)) return true;
                return path.Length > root.Length && path.StartsWith(root, System.StringComparison.Ordinal);
            }
            private static void Visit(string s) { }
            """;

        private const string LoopInstanceEqualsNoComparison = """
            public void M(string start, string root)
            {
                string? dir = start;
                while (Inside(dir, root))
                {
                    Visit(dir!);
                    if (dir!.Equals(root)) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private static bool Inside(string? path, string root)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (path.Equals(root)) return true;
                return path.Length > root.Length && path.StartsWith(root, System.StringComparison.Ordinal);
            }
            private static void Visit(string s) { }
            """;

        private const string LoopCustomEquals = """
            public void M(string start, string root, bool ignoreCase)
            {
                var comparison = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;
                string? dir = start;
                while (Inside(dir, root, comparison))
                {
                    Visit(dir!);
                    if (new Wrapper(dir!).Equals(new Wrapper(root))) break;
                    dir = System.IO.Path.GetDirectoryName(dir);
                }
            }
            private sealed class Wrapper
            {
                private readonly string _value;
                public Wrapper(string value) { _value = value; }
                public override bool Equals(object? obj) => obj is Wrapper other && _value.Length == other._value.Length;
                public override int GetHashCode() => _value.Length;
            }
            private static bool Inside(string? path, string root, System.StringComparison comparison)
            {
                if (string.IsNullOrEmpty(path)) return false;
                if (path.Equals(root, comparison)) return true;
                return path.Length > root.Length && path.StartsWith(root, comparison);
            }
            private static void Visit(string s) { }
            """;

        private const string BinomialTwoOperands = """
            internal static float Wide(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Math.Min(k, n - k);
                if (k >= 600) return float.PositiveInfinity;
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

        private const string BinomialThreeOperandsIntLimit = """
            internal static float Wide(long n, int k, int limit)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Math.Min(Math.Min(k, n - k), limit);
                if (k >= 600) return float.PositiveInfinity;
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

        private const string BinomialThreeOperandsLongLimit = """
            internal static float Wide(long n, int k, long limit)
            {
                if (k < 0 || k > n || limit < 0) return 0f;
                k = (int)Math.Min(Math.Min(k, n - k), limit);
                if (k >= 600) return float.PositiveInfinity;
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

        private const string BinomialThreeArgLongPick = """
            internal static float Wide(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, n);
                if (k >= 600) return float.PositiveInfinity;
                var r = 1f;
                for (var i = 1; i <= k; i++)
                {
                    r = r * (float)(n - k + i) / i;
                    if (float.IsInfinity(r)) break;
                }

                if (float.IsPositiveInfinity(r)) return Slow(n, k);
                return r;
            }

            private static long Pick(long a, long b, long c) => Math.Min(a, Math.Min(b, c));

            private static float Slow(long n, int k)
            {
                var r = 1f;
                for (var i = 1; i <= k; i++) r = r * ((float)(n - k + i) / i);
                return r;
            }
            """;

        private const string BinomialThreeArgFloatPick = """
            internal static float Wide(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, n);
                if (k >= 600) return float.PositiveInfinity;
                var r = 1f;
                for (var i = 1; i <= k; i++)
                {
                    r = r * (float)(n - k + i) / i;
                    if (float.IsInfinity(r)) break;
                }

                if (float.IsPositiveInfinity(r)) return Slow(n, k);
                return r;
            }

            private static float Pick(float a, float b, float c) => Math.Min(a, Math.Min(b, c));

            private static float Slow(long n, int k)
            {
                var r = 1f;
                for (var i = 1; i <= k; i++) r = r * ((float)(n - k + i) / i);
                return r;
            }
            """;

        private const string GetterTemplate = """
            internal static class P
            {
                private sealed class R
                {
                    ACCESSOR
                    internal R() { Position = 0; }
                }

                public static int Read()
                {
                    var r = new R();
                    if (r.Position > 0)
                    {
                        return r.Position;
                    }

                    return -1;
                }
            }
            """;

        [Fact]
        public async Task BitBoundedHelperWithUnusedSecondParameterMatchesSingleParameterAsync()
        {
            var expected = await RequireFindingAsync(Wrap(ShortcutOneParam), "if (magnitude <= 0x3c600000)", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(ShortcutTwoParams), "if (magnitude <= 0x3c600000)", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Theory]
        [InlineData(">> 32", ">> ignored")]
        [InlineData("DoubleToInt64Bits(v) >> 32", "DoubleToInt64Bits(v + ignored) >> 32")]
        [InlineData(">> 32);", ">> 32) + ignored;")]
        public async Task BitBoundedHelperWhoseSecondParameterChangesShiftOrValueStaysSilentAsync(string from, string to)
        {
            var changed = ShortcutTwoParams.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(ShortcutTwoParams, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Fact]
        public async Task LoopExitInstanceEqualsWithComparisonMatchesStaticEqualsAsync()
        {
            var expected = await RequireFindingAsync(Wrap(LoopStaticEquals), "if (string.Equals(dir, root, comparison)) break;", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(LoopInstanceEqualsWithComparison), "if (dir!.Equals(root, comparison)) break;", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Fact]
        public async Task LoopExitInstanceEqualsWithoutComparisonMatchesStaticEqualsAsync()
        {
            var expected = await RequireFindingAsync(Wrap(LoopStaticEqualsNoComparison), "if (string.Equals(dir, root)) break;", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(LoopInstanceEqualsNoComparison), "if (dir!.Equals(root)) break;", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Theory]
        [InlineData("if (dir!.Equals(root, comparison)) break;", "if (dir!.StartsWith(root, comparison)) break;")]
        [InlineData("if (dir!.Equals(root, comparison)) break;", "if (dir!.Equals(root, System.StringComparison.InvariantCulture)) break;")]
        [InlineData("if (path.Equals(root, comparison)) return true;", "if (path.Equals(root, System.StringComparison.InvariantCulture)) return true;")]
        public async Task LoopExitNonEqualityOrCultureEqualsStaysSilentAsync(string from, string to)
        {
            var changed = LoopInstanceEqualsWithComparison.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(LoopInstanceEqualsWithComparison, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Fact]
        public async Task LoopExitOverriddenNonStringEqualsStaysSilentAsync() =>
            await AssertNoFindingAsync(Wrap(LoopCustomEquals), ExitEquivalenceIds).ConfigureAwait(true);

        [Theory]
        [InlineData("Math.Min(Math.Min(k, n - k), limit)")]
        [InlineData("Math.Min(k, Math.Min(n - k, limit))")]
        public async Task HalfRelationNestedThreeOperandMinWithIntLimitMatchesTwoOperandMinAsync(string expression)
        {
            var variant = BinomialThreeOperandsIntLimit.Replace("Math.Min(Math.Min(k, n - k), limit)", expression, StringComparison.Ordinal);
            var expected = await RequireFindingAsync(Wrap(BinomialTwoOperands), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(variant), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Fact]
        public async Task HalfRelationNestedThreeOperandMinWithNonNegativeLongLimitMatchesTwoOperandMinAsync()
        {
            var expected = await RequireFindingAsync(Wrap(BinomialTwoOperands), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(BinomialThreeOperandsLongLimit), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Fact]
        public async Task HalfRelationNestedThreeOperandMinWithUnboundedLongLimitStaysSilentAsync()
        {
            var changed = BinomialThreeOperandsLongLimit.Replace("if (k < 0 || k > n || limit < 0) return 0f;", "if (k < 0 || k > n) return 0f;", StringComparison.Ordinal);
            Assert.NotEqual(BinomialThreeOperandsLongLimit, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Fact]
        public async Task HalfRelationNestedThreeOperandMinWithoutDifferenceStaysSilentAsync()
        {
            var changed = BinomialThreeOperandsIntLimit.Replace("Math.Min(k, n - k)", "Math.Min(k, n + k)", StringComparison.Ordinal);
            Assert.NotEqual(BinomialThreeOperandsIntLimit, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Theory]
        [InlineData(BinomialThreeArgLongPick)]
        [InlineData(BinomialThreeArgFloatPick)]
        public async Task HalfRelationThreeArgCustomPickMatchesTwoOperandMinAsync(string members)
        {
            var expected = await RequireFindingAsync(Wrap(BinomialTwoOperands), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(Wrap(members), "if (float.IsInfinity(r)) break;", ExitEquivalenceIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Theory]
        [InlineData(BinomialThreeArgLongPick, "if (k < 0 || k > n) return 0f;", "if (k < 0) return 0f;")]
        [InlineData(BinomialThreeArgLongPick, "Pick(k, n - k, n)", "Pick(k, n + k, n)")]
        [InlineData(BinomialThreeArgFloatPick, "Pick(k, n - k, n)", "Pick(k, n + k, n)")]
        public async Task HalfRelationThreeArgCustomPickWithOverflowOrNonDifferenceStaysSilentAsync(string members, string from, string to)
        {
            var changed = members.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(members, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Fact]
        public async Task HalfRelationThreeArgCustomPickWithUnboundedLongArgumentStaysSilentAsync()
        {
            var changed = BinomialThreeArgLongPick
                .Replace("internal static float Wide(long n, int k)", "internal static float Wide(long n, int k, long extra)", StringComparison.Ordinal)
                .Replace("Pick(k, n - k, n)", "Pick(k, n - k, extra)", StringComparison.Ordinal);
            Assert.NotEqual(BinomialThreeArgLongPick, changed, StringComparer.Ordinal);
            await AssertNoFindingAsync(Wrap(changed), ExitEquivalenceIds).ConfigureAwait(true);
        }

        [Fact]
        public async Task GetterWithHarmlessStatementBeforeReturnMatchesExpressionGetterAsync()
        {
            var baseline = GetterTemplate.Replace("ACCESSOR", "internal int Position { get => field; }", StringComparison.Ordinal);
            var variant = GetterTemplate.Replace("ACCESSOR", "internal int Position { get { var spare = 0; return field; } }", StringComparison.Ordinal);
            var expected = await RequireFindingAsync(baseline, "if (r.Position > 0)", ClassOneOrTwoIds).ConfigureAwait(true);
            var actual = await RequireFindingAsync(variant, "if (r.Position > 0)", ClassOneOrTwoIds).ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
        }

        [Theory]
        [InlineData("internal int Position { get { field++; return field; } }")]
        [InlineData("private static void Touch() { } internal int Position { get { Touch(); return field; } }")]
        public async Task GetterThatWritesFieldOrCallsSideEffectStaysSilentAsync(string accessor)
        {
            var source = GetterTemplate.Replace("ACCESSOR", accessor, StringComparison.Ordinal);
            await AssertNoFindingAsync(source, ClassOneOrTwoIds).ConfigureAwait(true);
        }

        private static async Task<(string Id, DiagnosticSeverity Severity)> RequireFindingAsync(string source, string lineText, string[] ids)
        {
            var line = Array.FindIndex(source.ReplaceLineEndings("\n").Split('\n'), text => text.Contains(lineText, StringComparison.Ordinal));
            Assert.True(line >= 0, lineText);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(false);
            var match = diagnostics.FirstOrDefault(d => ids.Contains(d.Id, StringComparer.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line == line);
            Assert.NotNull(match);
            return (match.Id, match.Severity);
        }

        private static async Task AssertNoFindingAsync(string source, string[] ids)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(false);
            Assert.DoesNotContain(diagnostics, d => ids.Contains(d.Id, StringComparer.Ordinal));
        }
    }
}
