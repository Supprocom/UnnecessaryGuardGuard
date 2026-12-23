namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Why UGG did not check a project.</summary>
    internal enum UncheckedReason
    {
        NotReferenced,
        AnalyzersOff,
        AssetsNotImported,
        NothingReported,
        TestProject,
    }
}
