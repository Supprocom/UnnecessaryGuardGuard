using System;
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
