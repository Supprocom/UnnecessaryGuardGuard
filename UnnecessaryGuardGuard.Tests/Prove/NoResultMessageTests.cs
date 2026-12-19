using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>The text prove prints when a test project's run wrote no result, exactly as the owner approved it (2026-12-18T18:52:30Z).</summary>
    public sealed class NoResultMessageTests
    {
        [Fact]
        public void TheTextIsExactlyTheApprovedOne() =>
            Assert.Equal(
                "Prove couldn't run the tests in Lib.Tests: its run with nothing switched off wrote no result. "
                + "Two causes seen: a Microsoft.Testing.Platform project (the xunit.v3 package, not xunit.v3.mtp-off) with no global.json at or above the solution folder that sets \"test\": { \"runner\": \"Microsoft.Testing.Platform\" }; "
                + "an MSTest project on Microsoft.Testing.Platform without the Microsoft.Testing.Extensions.TrxReport package. "
                + "The dotnet test output above names the error.",
                NoResultMessage.For("Lib.Tests"));
    }
}
