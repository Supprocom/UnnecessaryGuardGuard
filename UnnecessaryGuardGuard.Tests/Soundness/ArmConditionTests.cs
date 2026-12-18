using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>How the soundness lane turns the arms a UGG1003 message names into the condition of its variant.</summary>
    public sealed class ArmConditionTests
    {
        [Theory]
        [InlineData("op is 2, 26 or 47", "op is 9", "(op is 2) || (op is 26) || (op is 47)")]
        [InlineData("op is 3", "op is 5 or any other value", "(op is 3)")]
        [InlineData("op is any other value", "op is 5 or 7", "!((op is 5) || (op is 7))")]
        [InlineData("k[i] > 0", "none of the tests holds", "(k[i] > 0)")]
        [InlineData("none of the tests holds", "k[i] > 0 or k[i] < -3", "!((k[i] > 0) || (k[i] < -3))")]
        [InlineData("k[i] > 0 is false", "k[i] < -3", "!((k[i] < -3))")]
        [InlineData("k[i] > 0, k[i] < -3 are all false", "k[i] > 5", "!((k[i] > 5))")]
        public void TheCoveredArmsBecomeACondition(string covered, string needed, string expected)
        {
            Assert.Equal(expected, SoundnessLaneTests.ArmCondition(covered, needed));
        }
    }
}
