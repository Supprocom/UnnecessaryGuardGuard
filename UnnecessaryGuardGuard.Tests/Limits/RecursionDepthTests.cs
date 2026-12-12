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
                .Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))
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
        public async Task AConstantDepthCapThatThrowsIsFlaggedAtTheUseAsync()
        {
            var found = await LimitsOfAsync("""
                private const int Cap = 4;
                private static bool Reads(int depth)
                {
                    if (depth > Cap) throw new InvalidOperationException();
                    return Reads(depth + 1);
                }
                """);

            Assert.Equal("UGG7001:Cap", Assert.Single(found));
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
            var found = await LimitsOfAsync("""
                private static int Left(int size)
                {
                    if (size > 100) return size;
                    return Right(size);
                }

                private static int Right(int size) => Left(size);
                """);

            Assert.Empty(found);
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
        public async Task AParameterComparedWithALiteralWithoutRecursionGivesNothingAsync()
        {
            var found = await LimitsOfAsync("""
                private static bool Big(int size) => size > 100;

                private static int Twice(int size) => size > 100 ? size : Big(size + 1) ? 1 : 0;
                """);

            Assert.Empty(found);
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
