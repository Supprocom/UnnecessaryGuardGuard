namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The one text prove prints when a test project's run wrote no result (the deletion test's baseline, or the proof tests). Owner-approved 2026-12-18T18:52:30Z.</summary>
    internal static class NoResultMessage
    {
        public static string For(string project) =>
            "Prove couldn't run the tests in " + project + ": its run with nothing switched off wrote no result. "
            + "Two causes seen: a Microsoft.Testing.Platform project (the xunit.v3 package, not xunit.v3.mtp-off) with no global.json at or above the solution folder that sets \"test\": { \"runner\": \"Microsoft.Testing.Platform\" }; "
            + "an MSTest project on Microsoft.Testing.Platform without the Microsoft.Testing.Extensions.TrxReport package. "
            + "The dotnet test output above names the error.";
    }
}
