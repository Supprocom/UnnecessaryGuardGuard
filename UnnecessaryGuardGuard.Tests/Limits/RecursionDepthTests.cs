using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>B6, recursion depth: a parameter compared with a literal or a constant while the method recurses on it as p ± c.</summary>
    public sealed class RecursionDepthTests
    {
        private static async Task<List<string>> LimitsOfAsync(string members)
        {
            var all = await RunAsync(members).ConfigureAwait(true);
            return all
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && !d.Properties.ContainsKey(Analysis.DiagnosticProperties.DotNetValue))
                .OrderBy(d => d.Location.SourceSpan.Start)
                .Select(d => d.Id + ":" + d.Location.SourceTree?.GetText(TestContext.Current.CancellationToken).ToString(d.Location.SourceSpan))
                .ToList();
        }

        [Fact]
        public async Task ALiteralDepthCapOfADirectRecursionIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private static bool Reads(int depth)
                {
                    if (depth >= 4) return false;
                    return Reads(depth + 1);
                }
                """);

            Assert.Equal("UGG7001:4", Assert.Single(found));
        }

        [Fact]
        public async Task AConstantDepthCapThatThrowsIsNoFindingAsync()
        {
            var all = await RunAsync("""
                private const int Cap = 4;
                private static bool Reads(int depth)
                {
                    if (depth > Cap) throw new InvalidOperationException();
                    return Reads(depth + 1);
                }
                """).ConfigureAwait(true);

            // UGG7006 (Information) notes that the traced constant does not come from configuration; UGG7001..7004 stay empty at every severity.
            Assert.DoesNotContain(
                all,
                d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)
                    && !(string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal) && d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Info));
            var hint = Assert.Single(all, d => string.Equals(d.Id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal));
            Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Info, hint.Severity);
            var hintText = hint.Location.SourceTree is { } hintTree
                ? (await hintTree.GetTextAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ToString(hint.Location.SourceSpan)
                : null;
            Assert.Equal("Cap", hintText);
        }

        [Fact]
        public async Task ACapInASwitchArmOfALambdaIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private const int Cap = 4;
                private static bool Reads(List<object> items, int depth) =>
                    items.Any(c => c switch { string s => s.Length > 0, List<object> m => depth < Cap && Reads(m, depth + 1), _ => false });
                """);

            Assert.Equal("UGG7001:Cap", Assert.Single(found));
        }

        [Fact]
        public async Task AMutualRecursionPairIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private static int Ping(int depth)
                {
                    if (depth > 10) return depth;
                    return Pong(depth + 1);
                }

                private static int Pong(int depth) => Ping(depth + 1);
                """);

            Assert.Equal("UGG7001:10", Assert.Single(found));
        }

        [Fact]
        public async Task ACapOnADepthPassedThroughAnotherMethodAndSteppedBackIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private const int Cap = 4;
                private static bool Outer(List<object> items, int depth) =>
                    items.Any(c => c switch { string s => s.Length > 0, List<object> m => depth < Cap && Inner(m, depth + 1), _ => false });

                private static bool Inner(List<object> items, int depth) => Outer(items, depth);
                """);

            Assert.Equal("UGG7001:Cap", Assert.Single(found));
        }

        [Fact]
        public async Task ACycleThatNeverStepsTheParameterIsNotARecursionDepthAsync()
        {
            var diagnostics = await RunAsync("""
                private static int Left(int size)
                {
                    if (size > 100) return size;
                    return Right(size);
                }

                private static int Right(int size) => Left(size);
                """).ConfigureAwait(true);

            var hit = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.Contains("comparison bound", hit.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.DoesNotContain("recursion depth", hit.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ADepthFromConfigurationGivesNothingAsync()
        {
            var found = await LimitsOfAsync("""
                private static int Walk(Settings o, int depth)
                {
                    if (depth > o.Max) return depth;
                    return Walk(o, depth + 1);
                }
                """);

            Assert.Empty(found);
        }

        [Fact]
        public async Task AParameterComparedWithALiteralWithoutRecursionIsAComparisonNotARecursionDepthAsync()
        {
            var diagnostics = await RunAsync("""
                private static bool Big(int size) => size > 100;

                private static int Twice(int size) => size > 100 ? size : Big(size + 1) ? 1 : 0;
                """).ConfigureAwait(true);

            var hits = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal)).ToList();
            Assert.Equal(2, hits.Count);
            Assert.All(
                hits,
                hit =>
                {
                    Assert.Contains("comparison bound", hit.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
                    Assert.DoesNotContain("recursion depth", hit.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
                });
        }

        [Fact]
        public async Task TheBaseCaseAtZeroIsNotFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private static int Down(int n)
                {
                    if (n == 0) return 0;
                    return Down(n - 1);
                }
                """);

            Assert.Empty(found);
        }

        private static string Chain(int methods)
        {
            var members = new System.Text.StringBuilder();
            members.Append("private const int Cap = 100;\nprivate static readonly List<int> Sink = new List<int>();\npublic void Run() { M1(Cap); }\n");
            for (int i = 1; i < methods; i++)
            {
                members.Append(System.Globalization.CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ M{i + 1}(x); }}\n");
            }

            members.Append(System.Globalization.CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            return members.ToString();
        }

        [Theory]
        [InlineData(8, "UGG7001:Cap")]
        [InlineData(9, "UGG7001:Cap")]
        [InlineData(10, "UGG7001:Cap")]
        public async Task ALongChainOfCallersIsFlaggedAtTheLiteralOrAtTheBoundAsync(int methods, string expected)
        {
            var found = await LimitsOfAsync(Chain(methods));

            Assert.Equal(expected, Assert.Single(found));
        }

        [Fact]
        public async Task ABoundWhoseCallersCannotAllBeFollowedSaysSoAsync()
        {
            var all = await RunAsync(ConfigurationChain(10)).ConfigureAwait(true);
            var diagnostic = Assert.Single(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            var message = diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture);

            Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Info, diagnostic.Severity);
            Assert.Equal("The source of this loop bound passes through more than 8 callers and could not be resolved; consider verifying that the limit comes from configuration.", message);
        }

        [Fact]
        public async Task ABoundWhoseCallersAreWithinTheDepthAndStartAtConfigurationHasNoFindingAsync()
        {
            var all = await RunAsync(ConfigurationChain(3)).ConfigureAwait(true);
            Assert.DoesNotContain(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AChainFromAConstantIsOneWarningWhateverItsLengthAsync()
        {
            foreach (var methods in new[] { 3, 10 })
            {
                var all = await RunAsync(Chain(methods)).ConfigureAwait(true);
                var diagnostic = Assert.Single(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
                Assert.Equal(Microsoft.CodeAnalysis.DiagnosticSeverity.Warning, diagnostic.Severity);
                Assert.Equal("This loop bound is the constant Cap (100), and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.", diagnostic.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        private static string ConfigurationChain(int methods)
        {
            var members = new System.Text.StringBuilder();
            members.Append("private static readonly List<int> Sink = new List<int>();\npublic void Run(Settings s) { M1(s.Max); }\n");
            for (int i = 1; i < methods; i++)
            {
                members.Append(System.Globalization.CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ Sink.Add(x); M{i + 1}(x); }}\n");
            }

            members.Append(System.Globalization.CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            return members.ToString();
        }

        [Fact]
        public async Task AFieldDepthSteppedInARecursiveHelperIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private int _depth;

                private bool Walk(List<object> items)
                {
                    _depth++;
                    var found = _depth <= 10 && items.Any(c => c is List<object> m && Walk(m));
                    _depth--;
                    return found;
                }
                """);

            Assert.Equal("UGG7001:10", Assert.Single(found));
        }

        [Fact]
        public async Task AFieldDepthSteppedByACompoundAssignmentUnderMutualRecursionIsFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private int _level;

                private void Open(int n) { _level += 2; if (_level > 20) return; Close(n); }

                private void Close(int n) { Open(n); }
                """);

            Assert.Equal("UGG7001:20", Assert.Single(found));
        }

        [Fact]
        public async Task AFieldDepthComparedWithAConfiguredValueGivesNothingAsync()
        {
            var found = await LimitsOfAsync("""
                private int _depth;
                private int _max;

                public void Configure(Settings o) { _max = o.Max; }

                private bool Walk(List<object> items)
                {
                    _depth++;
                    var found = _depth <= _max && items.Any(c => c is List<object> m && Walk(m));
                    _depth--;
                    return found;
                }
                """);

            Assert.Empty(found);
        }

        [Fact]
        public async Task ACounterThatNothingRecursiveStepsGivesNothingAsync()
        {
            var diagnostics = await RunAsync("""
                private int _ticks;

                private void Tick() { _ticks++; if (_ticks > 100) { _ticks = 0; } }
                """).ConfigureAwait(true);

            var hit = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal));
            Assert.DoesNotContain("recursion depth", hit.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public async Task ALoopBoundIsStillFlaggedAsync()
        {
            var found = await LimitsOfAsync("""
                private static readonly List<int> Sink = new List<int>();

                private static void Fill()
                {
                    for (int i = 0; i < 100; i++) { Sink.Add(i); }
                }
                """);

            Assert.Equal("UGG7001:100", Assert.Single(found));
        }
    }
}
