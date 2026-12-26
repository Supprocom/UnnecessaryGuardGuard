using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    public sealed class Item14CrossMethodReadFormsTests
    {
        private const string DictionaryPoolTemplate = """
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace Item14PairPool
            {
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024)
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    /*FIELD*/
                    /*METHOD*/
                }
            }
            """;

        private const string ListPoolSource = """
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace Item14PairPool
            {
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024)
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    private readonly List<Buffer> _buffers = new List<Buffer> { new Buffer() };
                    public int Total() => _buffers.OfType<Buffer>().Sum(buffer => buffer.Next());
                }
            }
            """;

        private const string TwoArgPick = """
            public float M(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b) => Math.Min(a, b);
            """;

        private const string NestedMinThreeArgPick = """
            public float M(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, n);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b, float c) => Math.Min(a, Math.Min(b, c));
            """;

        private const string NestedHelperThreeArgPick = """
            public float M(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, n);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b, float c) => Pick2(a, Pick2(b, c));
            private static float Pick2(float a, float b) => a <= b ? a : b;
            """;

        private const string NestedMinFourArgPick = """
            public float M(long n, int k)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, n, k);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b, float c, float d) => Math.Min(Math.Min(a, b), Math.Min(c, d));
            """;

        private const string NestedMinThreeArgOutsideTotal = """
            public float M(long n, int k, long m)
            {
                if (k < 0 || k > n) return 0f;
                k = (int)Pick(k, n - k, m);
                if (k >= 600) return float.PositiveInfinity;
                var v = 1f;
                for (var i = 1; i <= k; i++)
                {
                    v = v * (float)(n - k + i) / i;
                    if (float.IsInfinity(v)) break;
                }
                if (float.IsPositiveInfinity(v)) return 2f;
                return v;
            }
            private static float Pick(float a, float b, float c) => Math.Min(a, Math.Min(b, c));
            """;

        private const string OneConstructorPairsProperties = """
            public static class P
            {
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                public static int Run() => Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 }));
            }
            internal sealed class Cfg
            {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            """;

        private const string TwoConstructorsPairProperties = """
            public static class P
            {
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static Cfg Other(Src s) => new Cfg(s.Level);
                public static int Run() => Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 })) + Use(Other(new Src { Level = 9 })) + Use(Other(new Src { Level = 1 }));
            }
            internal sealed class Cfg
            {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                internal Cfg(int mode) { Mode = mode; Size = mode > 5 ? 50 : 10; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            """;

        private const string TwoConstructorsSecondDoesNotPair = """
            public static class P
            {
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static Cfg Other(Src s) => new Cfg(s.Level);
                public static int Run() => Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 })) + Use(Other(new Src { Level = 9 })) + Use(Other(new Src { Level = 1 }));
            }
            internal sealed class Cfg
            {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                internal Cfg(int mode) { Mode = mode; Size = 10; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            """;

        private const string TwoConstructorsParameterlessBreaksPair = """
            public static class P
            {
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static Cfg Other() => new Cfg();
                public static int Run() => Use(Other()) + Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 }));
            }
            internal sealed class Cfg
            {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                internal Cfg() { Mode = 10; Size = 10; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            """;

        [Theory]
        [InlineData(
            "private readonly Dictionary<string, Buffer> _buffers = new Dictionary<string, Buffer> { [\"main\"] = new Buffer() };",
            "public int Total() => _buffers.OfType<KeyValuePair<string, Buffer>>().Sum(pair => pair.Value.Next());")]
        [InlineData(
            "private readonly Dictionary<string, Buffer> _buffers = new Dictionary<string, Buffer> { [\"main\"] = new Buffer() };",
            "public int Total() => _buffers.Cast<KeyValuePair<string, Buffer>>().Sum(pair => pair.Value.Next());")]
        [InlineData(
            "private readonly Dictionary<int, Buffer> _buffers = new Dictionary<int, Buffer> { [1] = new Buffer() };",
            "public int Total() => _buffers.OfType<KeyValuePair<int, Buffer>>().Sum(pair => pair.Value.Next());")]
        public async Task DictionaryPairsReadLikeListElementsAsync(string field, string method)
        {
            Diagnostic expected = await SingleFindingAsync(ListPoolSource, "UGG1001").ConfigureAwait(true);
            string pairSource = DictionaryPoolTemplate
                .Replace("/*FIELD*/", field, StringComparison.Ordinal)
                .Replace("/*METHOD*/", method, StringComparison.Ordinal);
            Diagnostic actual = await SingleFindingAsync(pairSource, "UGG1001").ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
            Assert.Equal(LineOf(expected), LineOf(actual));
        }

        [Theory]
        [InlineData(
            "",
            "public int Total(Dictionary<string, object> items) => items.OfType<KeyValuePair<string, Buffer>>().Sum(pair => pair.Value.Next());")]
        [InlineData(
            "private readonly Dictionary<object, Buffer> _buffers = new Dictionary<object, Buffer> { [\"main\"] = new Buffer() };",
            "public int Total() => _buffers.OfType<KeyValuePair<object, Buffer>>().Sum(pair => pair.Value.Next());")]
        [InlineData(
            "",
            "public int Total(Dictionary<string, object> items) => items.Values.OfType<Buffer>().Sum(buffer => buffer.Next());")]
        public async Task DictionaryWithObjectKeyOrValueStaysSilentAsync(string field, string method)
        {
            string source = DictionaryPoolTemplate
                .Replace("/*FIELD*/", field, StringComparison.Ordinal)
                .Replace("/*METHOD*/", method, StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData(NestedMinThreeArgPick)]
        [InlineData(NestedHelperThreeArgPick)]
        [InlineData(NestedMinFourArgPick)]
        public async Task NestedArgumentPickAmongThreeOrMoreReadsLikeTwoAsync(string members)
        {
            Diagnostic expected = await SingleFindingAsync(Wrap(TwoArgPick), "UGG1002").ConfigureAwait(true);
            Diagnostic actual = await SingleFindingAsync(Wrap(members), "UGG1002").ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
            Assert.Equal(LineOf(expected), LineOf(actual));
        }

        [Theory]
        [InlineData(NestedMinThreeArgPick, "Math.Min(b, c)", "Math.Min(b, c + 1f)")]
        [InlineData(NestedMinThreeArgPick, "Math.Min(b, c)", "Math.Min(b, 0f)")]
        [InlineData(NestedHelperThreeArgPick, "a <= b ? a : b", "a <= b ? a : b + 1f")]
        public async Task NestedArgumentPickThatBreaksTheProofStaysSilentAsync(string members, string from, string to)
        {
            string changed = members.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(members, changed, StringComparer.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(changed)).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        [Fact]
        public async Task NestedArgumentPickWithArgumentOutsideTotalStaysSilentAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(NestedMinThreeArgOutsideTotal)).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        [Fact]
        public async Task TwoConstructorsThatEachPairPropertiesReadLikeOneAsync()
        {
            Diagnostic expected = await SingleFindingAsync(Wrap(OneConstructorPairsProperties), "UGG1001").ConfigureAwait(true);
            Diagnostic actual = await SingleFindingAsync(Wrap(TwoConstructorsPairProperties), "UGG1001").ConfigureAwait(true);

            Assert.Equal(expected.Id, actual.Id);
            Assert.Equal(expected.Severity, actual.Severity);
            Assert.Equal(LineOf(expected), LineOf(actual));
        }

        [Theory]
        [InlineData(TwoConstructorsSecondDoesNotPair)]
        [InlineData(TwoConstructorsParameterlessBreaksPair)]
        public async Task TwoConstructorsWhereOneDoesNotPairPropertiesStaySilentAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        private static int LineOf(Diagnostic diagnostic) => diagnostic.Location.GetLineSpan().StartLinePosition.Line;

        private static async Task<Diagnostic> SingleFindingAsync(string source, string diagnosticId)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(false);
            var matches = diagnostics.Where(d => string.Equals(d.Id, diagnosticId, StringComparison.Ordinal)).ToArray();
            Assert.Single(matches);
            return matches[0];
        }
    }
}
