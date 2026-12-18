using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class NamingMessageTests
    {
        private const string Naming = " Name it (a const or an enum member) if it identifies a kind or a state; if it is a limit, take it from configuration. [draft text]";

        private static async Task<string[]> LimitMessagesAsync(string source)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            return found.Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).Select(d => d.GetMessage(CultureInfo.InvariantCulture)).ToArray();
        }

        [Fact]
        public async Task ASwitchLabelOffersNamingItOrTakingItFromConfiguration()
        {
            var messages = await LimitMessagesAsync("""
                public static class C
                {
                    public static string M(int kind)
                    {
                        switch (kind)
                        {
                            case 7:
                                return "seven";
                            default:
                                return "other";
                        }
                    }
                }
                """);

            Assert.Equal("This switch label is the literal 7." + Naming, Assert.Single(messages));
        }

        [Fact]
        public async Task AnEqualityComparisonOffersNamingItOrTakingItFromConfiguration()
        {
            var messages = await LimitMessagesAsync("""
                public static class C
                {
                    public static bool M(int kind) => kind == 7;
                }
                """);

            Assert.Equal("This comparison is with the literal 7." + Naming, Assert.Single(messages));
        }

        [Fact]
        public async Task AnOrderingComparisonKeepsTheBoundText()
        {
            var messages = await LimitMessagesAsync("""
                public static class C
                {
                    public static bool M(int kind) => kind > 7;
                }
                """);

            Assert.All(messages, m => Assert.Equal("This comparison bound is the literal 7. A limit must come from configuration, not from a literal in code.", m));
        }
    }
}
