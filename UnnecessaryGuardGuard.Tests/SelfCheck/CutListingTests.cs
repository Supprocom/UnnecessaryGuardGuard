using Xunit;
using Xunit.Sdk;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>The check of the SelfCheck lane's listing goes red on what it must not accept.</summary>
    public sealed class CutListingTests
    {
        private const string Columns = "site\tmark\tlocation\tid\tkind\tform\tmember\tidentity\tstatus\tcode";

        private static string Listing(int stated, params string[] rows) =>
            "Narrowing sites, reported, overridden, traced, assertions or counted: " + stated + "\n" + Columns + "\n" + string.Join("\n", rows) + "\n";

        private static string Cut(string status) => "site\tlisted\tA.cs:1:1\tUGG6001\tdial\tform\tmember\tidentity\t" + status + "\tcode";

        [Fact]
        public void ARowThatNamesItsLimitAndSettingPasses() =>
            Assert.Equal(1, SelfCheckLaneTests.AssertEveryCutNamesItsLimit(Listing(1, Cut("cut; the limit in force is 3 (ugg_limit_depth)"))));

        [Fact]
        public void AListingWithNoSiteRanAndPasses() =>
            Assert.Equal(0, SelfCheckLaneTests.AssertEveryCutNamesItsLimit(Listing(0)));

        [Theory]
        [InlineData("cut; the limit in force is 3")]
        [InlineData("cut (ugg_limit_depth)")]
        public void ABrokenRowFails(string status) =>
            Assert.ThrowsAny<XunitException>(() => SelfCheckLaneTests.AssertEveryCutNamesItsLimit(Listing(1, Cut(status))));

        [Theory]
        [InlineData("")]
        [InlineData("Narrowing sites, reported, overridden, traced, assertions or counted: 2\n")]
        public void AListingThatDidNotRunOrIsShortFails(string listing) =>
            Assert.ThrowsAny<XunitException>(() => SelfCheckLaneTests.AssertEveryCutNamesItsLimit(listing));
    }
}
