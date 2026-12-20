using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The soundness lane checks only reports that claim a part is unnecessary (Error, Warning), and fails loudly on an Error text it cannot read.</summary>
    public sealed class ClassTwoFixerTests
    {
        private const string InfoText = "'Box.Width' is tested here, and every creation of Box in this project is inside Box.Make, though Box can also be constructed from outside; consider moving the bound into Box.Make. Other tests of it: none.";

        private const string ErrorText = "'Box.Width' is tested here, but values of Box are only made inside Box.Make. The bound belongs there. Other tests of it: none.";

        [Theory]
        [InlineData(DiagnosticSeverity.Info, false)]
        [InlineData(DiagnosticSeverity.Warning, true)]
        [InlineData(DiagnosticSeverity.Error, true)]
        public void OnlyAnErrorOrAWarningMakesAClaim(DiagnosticSeverity severity, bool claims)
        {
            var report = Diagnostic.Create(UggDescriptors.For("UGG2003", severity), Location.None, "x");
            Assert.Equal(claims, SoundnessLaneTests.MakesAClaim(report));
        }

        [Fact]
        public void TheSameSeedGivesTheSameProgramsAndAnotherSeedOthers()
        {
            static string[] Sources(ulong seed)
            {
                var generator = new ProgramGenerator(new SoundnessRandom(seed));
                return Enumerable.Range(0, 30).Select(_ => ProgramRenderer.RenderSingle(generator.Next(), edit: null)).ToArray();
            }

            Assert.Equal(Sources(7), Sources(7));
            Assert.NotEqual(Sources(7), Sources(8));
        }

        [Fact]
        public void TheSeedComesFromTheSettingOrTheCommitUnderTest()
        {
            const string Commit = "0123456789abcdef0123456789abcdef01234567";
            Assert.Equal(42UL, SoundnessLaneTests.SeedFrom("42", Commit));
            Assert.Equal(0x01234567UL, SoundnessLaneTests.SeedFrom(Commit, null));
            Assert.Equal(0x01234567UL, SoundnessLaneTests.SeedFrom(null, Commit));
            Assert.Equal(0x89abcdefUL, SoundnessLaneTests.SeedFrom(null, "89abcdef0123456789abcdef0123456789abcdef"));
            Assert.Equal(20260101UL, SoundnessLaneTests.SeedFrom(null, null));
        }

        private static readonly ulong[] WithCommitSeed = { 42UL, 2885332523UL, 1951452023UL };

        private static readonly ulong[] RegressionOnly = { 2885332523UL, 1951452023UL };

        [Fact]
        public void TheLaneAlwaysRunsTheRegressionSeedsAfterTheCommitSeedWithoutRepeatingOne()
        {
            Assert.Equal(WithCommitSeed, SoundnessLaneTests.SeedsToRun(42UL));
            Assert.Equal(RegressionOnly, SoundnessLaneTests.SeedsToRun(2885332523UL));
        }

        [Fact]
        public void TheErrorTextGivesTheTypeAndTheMember()
        {
            var typeAndMember = ClassTwoFixer.TypeAndMemberOfOutsideBoundary(ErrorText);
            Assert.Equal("Box", typeAndMember[0]);
            Assert.Equal("Width", typeAndMember[1]);
        }

        [Fact]
        public void AnUnreadableTextFailsWithTheWholeMessage()
        {
            var problem = Assert.Throws<InvalidOperationException>(() => ClassTwoFixer.TypeAndMemberOfOutsideBoundary(InfoText));
            Assert.Contains(InfoText, problem.Message, StringComparison.Ordinal);
        }
    }
}
