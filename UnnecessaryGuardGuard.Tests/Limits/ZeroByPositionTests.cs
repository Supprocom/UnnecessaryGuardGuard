using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A literal 0 is exempt as a bound where indexes start. A 0 that makes a choice is a finding: a chosen limit (Take(0), a retry
    /// count of 0), a chosen default (<c>x ?? 0</c>, <c>int retries = 0</c>), or an identity (<c>state == 0</c> on a value proven not a
    /// quantity). An equality on a value proven neither way is an Info.
    /// </summary>
    public sealed class ZeroByPositionTests
    {
        private static async Task<(string[] Findings, string[] Infos)> RunAsync(string source)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            string TextOf(Diagnostic d) => d.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(d.Location.SourceSpan);
            var seven = all.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).ToArray();
            return (
                seven.Where(d => d.Severity >= DiagnosticSeverity.Warning).Select(TextOf).ToArray(),
                seven.Where(d => d.Severity == DiagnosticSeverity.Info).Select(TextOf).ToArray());
        }

        [Fact]
        public async Task TakeZeroIsAFindingAndSkipZeroIsNotAsync()
        {
            var take = await RunAsync("""
                using System.Collections.Generic;
                using System.Linq;

                public static class C
                {
                    public static IEnumerable<int> Run(IEnumerable<int> seq) => seq.Take(0);
                }
                """).ConfigureAwait(true);
            var skip = await RunAsync("""
                using System.Collections.Generic;
                using System.Linq;

                public static class C
                {
                    public static IEnumerable<int> Run(IEnumerable<int> seq) => seq.Skip(0);
                }
                """).ConfigureAwait(true);

            Assert.Contains("0", take.Findings, StringComparer.Ordinal);
            Assert.Empty(skip.Findings);
        }

        [Fact]
        public async Task ATimeoutOfZeroIsExemptOnlyWhereDotNetDocumentsItAsync()
        {
            var documented = await RunAsync("""
                using System.Threading;
                using System.Threading.Tasks;

                public static class C
                {
                    public static bool Poll(ManualResetEvent handle) => handle.WaitOne(0);
                }
                """).ConfigureAwait(true);
            // The Task.Delay page has no sentence that gives 0 a meaning (read 19 Dec 2026), so its 0 is a finding.
            var delay = await RunAsync("""
                using System.Threading.Tasks;

                public static class C
                {
                    public static Task Yield() => Task.Delay(0);
                }
                """).ConfigureAwait(true);
            var other = await RunAsync("""
                using System.Threading;

                public static class C
                {
                    public static void Run(CancellationTokenSource source) => source.CancelAfter(0);
                }
                """).ConfigureAwait(true);

            Assert.Empty(documented.Findings);
            Assert.Contains("0", other.Findings, StringComparer.Ordinal);
            Assert.Contains("0", delay.Findings, StringComparer.Ordinal);
        }

        [Fact]
        public async Task AChosenDefaultOfZeroIsAFindingAsync()
        {
            var parameter = await RunAsync("""
                public static class C
                {
                    public static int Run(int retries = 0) => retries;
                }
                """).ConfigureAwait(true);
            var fallback = await RunAsync("""
                public static class C
                {
                    public static int Run(int? value) => value ?? 0;
                }
                """).ConfigureAwait(true);

            Assert.Contains("0", parameter.Findings, StringComparer.Ordinal);
            Assert.Contains("0", fallback.Findings, StringComparer.Ordinal);
        }

        [Fact]
        public async Task TheZeroOfACountFallbackIsNoLimitAndTheZeroOfAComputedValueIsAnInfoAsync()
        {
            var count = await RunAsync("""
                using System.Collections.Generic;

                public static class C
                {
                    public static int Run(int[]? items, List<int>? list) => (items?.Length ?? 0) + (list?.Count ?? 0);
                }
                """).ConfigureAwait(true);
            var computed = await RunAsync("""
                public static class C
                {
                    private static int? Compute() => null;

                    public static int Run() => Compute() ?? 0;
                }
                """).ConfigureAwait(true);

            Assert.Empty(count.Findings);
            Assert.Empty(count.Infos);
            Assert.Empty(computed.Findings);
            Assert.Contains("0", computed.Infos, StringComparer.Ordinal);
        }

        [Fact]
        public async Task ParameterRootedFallbackIsAFindingAndStoredNullableMembersAreInfosAsync()
        {
            var parameter = await RunAsync("""
                public static class C
                {
                    public static int Run(int? optionalTimeout) => optionalTimeout ?? 0;
                }
                """).ConfigureAwait(true);
            var copy = await RunAsync("""
                public static class C
                {
                    public static int Run(int? optionalTimeout)
                    {
                        var copy = optionalTimeout;
                        return copy ?? 0;
                    }
                }
                """).ConfigureAwait(true);
            var property = await RunAsync("""
                public sealed class Row
                {
                    public int? Offset { get; set; }
                }

                public static class C
                {
                    private static readonly Row Current = new Row();

                    public static int Run() => Current.Offset ?? 0;
                }
                """).ConfigureAwait(true);
            var children = await RunAsync("""
                using System.Collections.Generic;

                public static class C
                {
                    public static int Run(List<int>? children) => children?.Count ?? 0;
                }
                """).ConfigureAwait(true);

            Assert.Contains("0", parameter.Findings, StringComparer.Ordinal);
            Assert.Contains("0", copy.Findings, StringComparer.Ordinal);
            Assert.Empty(property.Findings);
            Assert.Contains("0", property.Infos, StringComparer.Ordinal);
            Assert.Empty(children.Findings);
            Assert.Empty(children.Infos);
        }

        [Theory]
        [InlineData("System.Console.WriteLine(\"timeout {0}\", optionalTimeout ?? 0);")]
        [InlineData("throw new System.InvalidOperationException(\"timeout \" + (optionalTimeout ?? 0));")]
        public async Task AParameterFallbackThatClass3FindsRecordedIsNoWarningAsync(string statement)
        {
            var result = await RunAsync("public static class C { public static void Run(int? optionalTimeout) { " + statement + " } }").ConfigureAwait(true);

            Assert.Empty(result.Findings);
        }

        [Fact]
        public async Task AChosenZeroIsAWarningAtTheDefaultSeverityAsync()
        {
            var parameter = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), "public static class C { public static int Run(int retries = 0) => retries; }").ConfigureAwait(true);
            var take = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), "using System.Collections.Generic; using System.Linq; public static class C { public static IEnumerable<int> Run(IEnumerable<int> seq) => seq.Take(0); }").ConfigureAwait(true);

            Assert.Equal(DiagnosticSeverity.Warning, parameter.Single(d => string.Equals(d.Id, "UGG7002", StringComparison.Ordinal)).Severity);
            Assert.Equal(DiagnosticSeverity.Warning, take.Single(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).Severity);
        }

        [Fact]
        public async Task AFloorWrittenOutIsStillNotAClass7FindingAsync()
        {
            var result = await RunAsync("""
                public static class C
                {
                    public static int Run(int x) => x < 0 ? 0 : x;
                }
                """).ConfigureAwait(true);

            Assert.Empty(result.Findings);
        }

        private const string QuantitySource = """
            using System.Collections.Generic;

            public static class C
            {
                public static int Run(List<int> items)
                {
                    if (items.Count == 0)
                    {
                        return 1;
                    }

                    return 2;
                }
            }
            """;

        private const string TagSource = """
            public static class C
            {
                private static int _state;

                public static int Run()
                {
                    if (_state == 0)
                    {
                        return 1;
                    }

                    return 2;
                }

                public static void Start() { _state = 1; }
            }
            """;

        private const string UnprovenSource = """
            public static class C
            {
                public static int Run(int selector)
                {
                    if (selector == 0)
                    {
                        return 1;
                    }

                    return 2;
                }
            }
            """;

        private const string UserCountSource = """
            public sealed class Box
            {
                public int Count { get; set; }
            }

            public static class C
            {
                public static int Run(Box box)
                {
                    if (box.Count == 0)
                    {
                        return 1;
                    }

                    return 2;
                }
            }
            """;

        [Fact]
        public async Task ZeroInAnEqualityOnAProvenQuantityIsNotAFindingAsync()
        {
            var quantity = await RunAsync(QuantitySource).ConfigureAwait(true);

            Assert.Empty(quantity.Findings);
            Assert.Empty(quantity.Infos);
        }

        [Fact]
        public async Task ZeroInAnEqualityOnAProvenTagIsAFindingAsync()
        {
            var tag = await RunAsync(TagSource).ConfigureAwait(true);

            Assert.Contains("0", tag.Findings, StringComparer.Ordinal);
        }

        [Fact]
        public async Task ZeroInAnEqualityOnAnUnprovenValueIsAnInfoAsync()
        {
            var unproven = await RunAsync(UnprovenSource).ConfigureAwait(true);

            Assert.Empty(unproven.Findings);
            Assert.Contains("0", unproven.Infos, StringComparer.Ordinal);
        }

        [Fact]
        public async Task TheZeroOfAReplacementShapeIsDecidedByTheFactNotTheShapeAsync()
        {
            var tag = await RunAsync("""
                public static class C
                {
                    private static int _mode;

                    public static void Run()
                    {
                        if (_mode == 0)
                        {
                            _mode = 5;
                        }
                    }

                    public static void Start() { _mode = 1; }
                }
                """).ConfigureAwait(true);

            Assert.Contains("0", tag.Findings, StringComparer.Ordinal);
        }

        [Fact]
        public async Task ACountPropertyThatIsNotACollectionsIsNoLongerAQuantityAsync()
        {
            var userCount = await RunAsync(UserCountSource).ConfigureAwait(true);

            Assert.Empty(userCount.Findings);
            Assert.Contains("0", userCount.Infos, StringComparer.Ordinal);
        }
    }
}
