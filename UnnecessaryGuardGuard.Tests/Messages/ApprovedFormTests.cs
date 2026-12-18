using UnnecessaryGuardGuard.Guards;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Messages
{
    public sealed class ApprovedFormTests
    {
        private const string Lines = "Guard:, From:, Not fixed there:, Proof: and Trace:";

        [Fact]
        public void AReplaceInASwitchDefaultListsTheRestByName()
        {
            Assert.Equal(
                "[silent narrowing] Every value this switch doesn't list gets the constant 0m and nothing records it. If the listed cases are all that can arrive, list the rest by name and make the default throw UnreachableException. Otherwise make it visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3103' and Guard:, From:, Not fixed there:, Proof: and Trace:.",
                GuardArea.WarningText(GuardKind.Replace, switchForm: true, "the constant 0m", "UGG3103", Lines));
        }

        [Fact]
        public void AClampNamesItsRange()
        {
            Assert.Equal(
                "[silent narrowing] A value outside 0 to 100 is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3104' and Guard:, From:, Not fixed there:, Proof: and Trace:.",
                GuardArea.WarningText(GuardKind.Clamp, switchForm: false, "0 to 100", "UGG3104", Lines));
        }

        [Fact]
        public void ACatchThatEndsNormallyOffersRethrowing()
        {
            Assert.Equal(
                "[silent narrowing] This catch ends normally and nothing records the exception. Rethrow it; or log it; or count it or store it, and print, log or throw on that. Only if this catch really can't do any of these, explain it with '// UGG override: UGG3106' and Guard:, From:, Not fixed there:, Proof: and Trace:.",
                GuardArea.WarningText(GuardKind.Swallow, switchForm: false, phrase: null, "UGG3106", Lines));
        }

        [Fact]
        public void ARejectAndARefuseHaveNoWarningText()
        {
            Assert.Null(GuardArea.WarningText(GuardKind.Reject, switchForm: false, "the constant 0m", "UGG3102", Lines));
            Assert.Null(GuardArea.WarningText(GuardKind.Refuse, switchForm: false, phrase: null, "UGG3101", Lines));
        }

        [Fact]
        public void ANarrowingNobodyCouldFollowNamesTheMethodWhoseAnswerItMayBe()
        {
            Assert.Equal(
                "[silent narrowing] Nothing records this branch, but UGG can't show that anything is lost: it may be Fee's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3103' with Guard:, From:, Not fixed there:, Proof: and Trace:.",
                GuardArea.InfoText("branch", "UGG3103", Lines, "Fee", unproven: null));
        }

        [Fact]
        public void AStoredReasonThatWentToACallItCouldNotFollowTakesTheTwinForm()
        {
            var reason = new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Callee: null, UnprovenKind.Reason);
            Assert.Equal(
                "[silent narrowing] Nothing records this catch, but UGG can't show that anything is lost: it may be Load's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3106' with Guard:, From:, Not fixed there:, Proof: and Trace:.",
                GuardArea.InfoText("catch", "UGG3106", Lines, "Load", reason));
        }
    }
}
