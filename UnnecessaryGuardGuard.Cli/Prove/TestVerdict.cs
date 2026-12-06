namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What the results of one named test method say (spec 10.4).</summary>
    internal enum TestVerdict
    {
        /// <summary>At least one result, and every result is Passed.</summary>
        Pass,

        /// <summary>Any result is Failed.</summary>
        Fail,

        /// <summary>No result, or only results that neither passed nor failed.</summary>
        DidNotRun,
    }
}
