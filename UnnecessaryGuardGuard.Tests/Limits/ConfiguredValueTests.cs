using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>UGG7003 to UGG7005 (spec 20.5): limits written, narrowed and refused in code, decided once the limit properties are known.</summary>
    public sealed class ConfiguredValueTests
    {
        private const string Reach = """
            public void Reach(Settings o, IEnumerable<int> seq)
            {
                var r = seq.Take(o.Max);
                var q = seq.Take(o.Cap ?? o.Max);
            }

            """;

        [Fact]
        public Task LiteralWrittenIntoALimitPropertyIsFlaggedAsync() => VerifyAsync(Reach + """
            public void Assign(Settings o)
            {
                o.Max = {|UGG7003:5|};
            }

            public void Initialize()
            {
                var s = new Settings { Max = {|UGG7003:6|} };
            }

            public void ThroughALocal(Settings o)
            {
                var five = {|UGG7003:5|};
                o.Max = five;
            }
            """);

        [Fact]
        public Task LiteralWrittenIntoAPropertyThatReachesNoBoundIsNotFlaggedAsync() => VerifyAsync(Reach + """
            public void Assign(Settings o)
            {
                o.Other = 5;
            }
            """);

        [Fact]
        public Task LiteralDefaultPassedToAConfigurationReadIsFlaggedAsync() => VerifyAsync("""
            public void Read(IConfiguration configuration)
            {
                var v = configuration.GetValue<int>("Max", {|UGG7003:64|});
            }
            """);

        [Fact]
        public Task ConfiguredDefaultOfAConfigurationReadIsNotFlaggedAsync() => VerifyAsync("""
            public void Read(IConfiguration configuration, Settings o)
            {
                var v = configuration.GetValue<int>("Max", o.Max);
            }
            """);

        [Theory]
        [InlineData("var capped = Math.Min(o.Max, {|UGG7004:6|});")]
        [InlineData("var floored = Math.Max(o.Max, {|UGG7004:2|});")]
        [InlineData("var both = Math.Clamp(o.Max, {|UGG7004:1|}, {|UGG7004:6|});")]
        [InlineData("var x = o.Max == 0 ? {|UGG7004:3|} : o.Max;")]
        [InlineData("var x = o.Max <= 0 ? {|UGG7004:3|} : o.Max;")]
        [InlineData("var x = 0 == o.Max ? {|UGG7004:3|} : o.Max;")]
        [InlineData("var x = o.Max > 0 ? o.Max : {|UGG7004:3|};")]
        [InlineData("var x = o.Cap ?? {|UGG7004:3|};")]
        public Task ConfiguredValueNarrowedOrReplacedByALiteralIsFlaggedAsync(string statement) => VerifyAsync(Reach + Method(statement));

        [Fact]
        public Task SkipAndReplaceOfAConfiguredValueAgainstALiteralAreFlaggedWithTheirGuardErrorsAsync() => VerifyAsync(Reach + """
            public void Skip(Settings o, IEnumerable<int> seq, List<int> list)
            {
                foreach (var x in seq)
                {
                    list.Add(x);
                    {|UGG3001:if (o.Max > {|UGG7004:10|})|} continue;
                }
            }

            public int Replace(Settings o)
            {
                {|UGG3001:if (o.Max > 8)|} return {|UGG7004:8|};
                return o.Max;
            }
            """);

        [Fact]
        public Task NarrowingOfAValueThatIsNotFromALimitPropertyIsNotFlaggedAsync() => VerifyAsync(Reach + """
            public int Other(Settings o) => o.Other == 0 ? 3 : o.Other;

            public int Local(int x) => x == 0 ? 3 : x;
            """);

        [Fact]
        public async Task SevenPlacesOfOneLimitGiveOneErrorEachAndTheSiblingListInEveryMessageAsync()
        {
            var members = new StringBuilder(Reach);
            for (var i = 1; i <= 7; i++)
            {
                members.AppendLine().Append("public int Place").Append(i).Append("(Settings o) => o.Max == 0 ? 3 : o.Max;");
            }

            var diagnostics = await RunAsync(members.ToString()).ConfigureAwait(true);
            var findings = diagnostics.Where(d => string.Equals(d.Id, "UGG7004", StringComparison.Ordinal)).ToList();
            Assert.Equal(7, findings.Count);
            Assert.All(findings, finding => Assert.Equal(7, CountOf(finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture), "(3)")));
            Assert.All(findings, finding => Assert.Contains("Settings.Max", finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal));
        }

        [Fact]
        public Task FourRefusalsOfOneLimitAreFourErrorsAsync() => VerifyAsync(Reach + """
            public void R1(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max > 8)|}|} throw new InvalidOperationException();
            }

            public void R2(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max is < 1 or > 6)|}|} throw new InvalidOperationException();
            }

            public void R3(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max < 2)|}|} throw new InvalidOperationException();
            }

            public void R4(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max >= 5)|}|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ThrowHelperRefusalCountsLikeAnIfAsync() => VerifyAsync(Reach + """
            public void R1(Settings o)
            {
                {|UGG7005:{|UGG3001:ArgumentOutOfRangeException.ThrowIfGreaterThan(o.Max, 8)|}|};
            }

            public void R2(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max < 2)|}|} throw new InvalidOperationException();
            }

            public void R3(Settings o)
            {
                {|UGG7005:{|UGG3001:ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(o.Max, 1)|}|};
            }

            public void R4(Settings o)
            {
                {|UGG7005:{|UGG3001:if (o.Max >= 5)|}|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ThrowIfNegativeAloneIsNoRefusalAgainstALiteralAsync() => VerifyAsync(Reach + """
            public void R1(Settings o)
            {
                {|UGG3001:ArgumentOutOfRangeException.ThrowIfNegative(o.Max)|};
            }

            public void R2(Settings o)
            {
                {|UGG3001:ArgumentOutOfRangeException.ThrowIfGreaterThan(o.Max, 8)|};
            }
            """);

        [Fact]
        public async Task RefusalMessageListsEverySiteWithItsValuesSortedAsync()
        {
            var diagnostics = await RunAsync(Reach + """
                public void R1(Settings o)
                {
                    if (o.Max > 8) throw new InvalidOperationException();
                }

                public void R2(Settings o)
                {
                    if (o.Max is < 1 or > 6) throw new InvalidOperationException();
                }
                """).ConfigureAwait(true);
            var finding = diagnostics.First(d => string.Equals(d.Id, "UGG7005", StringComparison.Ordinal));
            var message = finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("Settings.Max", message, StringComparison.Ordinal);
            Assert.Contains("(8)", message, StringComparison.Ordinal);
            Assert.Contains("(1, 6)", message, StringComparison.Ordinal);
            Assert.True(message.IndexOf("(8)", StringComparison.Ordinal) < message.IndexOf("(1, 6)", StringComparison.Ordinal));
        }

        [Fact]
        public Task RefusalsOfAPropertyThatReachesNoBoundAreNotFlaggedAsync() => VerifyAsync("""
            public void R1(Settings o)
            {
                {|UGG3001:if (o.Other > 8)|} throw new InvalidOperationException();
            }

            public void R2(Settings o)
            {
                {|UGG3001:if (o.Other > 9)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task RefusalsAgainstZeroAreNotCountedAsync() => VerifyAsync(Reach + """
            public void R1(Settings o)
            {
                {|UGG3001:if (o.Max <= 0)|} throw new InvalidOperationException();
            }

            public void R2(Settings o)
            {
                {|UGG3001:if (o.Max < 0)|} throw new InvalidOperationException();
            }

            public void R3(Settings o)
            {
                {|UGG3001:if (o.Max > 8)|} throw new InvalidOperationException();
            }
            """);

        private static int CountOf(string text, string part)
        {
            var count = 0;
            for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
            {
                count++;
            }

            return count;
        }
    }
}
