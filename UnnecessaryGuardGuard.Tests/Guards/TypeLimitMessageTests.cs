using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class TypeLimitMessageTests
    {
        private static async Task<string[]> MessagesAsync(string id, string source)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            return found.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).Select(d => d.GetMessage(CultureInfo.InvariantCulture)).ToArray();
        }

        [Fact]
        public async Task AnIntAboveItsMaximumNamesTheTypesLimit()
        {
            var messages = await MessagesAsync("UGG1001", """
                public static class C
                {
                    public static void M(int[] values)
                    {
                        if (values.Length > int.MaxValue)
                        {
                            throw new System.ArgumentException("too long");
                        }
                    }
                }
                """);

            Assert.Equal("'values.Length > int.MaxValue' is never true here: values.Length is an int, and int.MaxValue is the largest int. [draft text]", Assert.Single(messages));
        }

        [Fact]
        public async Task ALongBelowItsMinimumNamesTheTypesLimit()
        {
            var messages = await MessagesAsync("UGG1001", """
                public static class C
                {
                    public static void M(long value)
                    {
                        if (value < long.MinValue)
                        {
                            throw new System.ArgumentException("too small");
                        }
                    }
                }
                """);

            Assert.Equal("'value < long.MinValue' is never true here: value is a long, and long.MinValue is the smallest long. [draft text]", Assert.Single(messages));
        }

        [Fact]
        public async Task AProofFromTheCodeKeepsItsIntervalText()
        {
            var messages = await MessagesAsync("UGG1001", """
                public static class C
                {
                    public static void M(int[] values)
                    {
                        if (values.Length < 0)
                        {
                            throw new System.ArgumentException("negative");
                        }
                    }
                }
                """);

            Assert.Equal("'values.Length < 0' is never true here: values.Length is at least 0.", Assert.Single(messages));
        }
    }
}
