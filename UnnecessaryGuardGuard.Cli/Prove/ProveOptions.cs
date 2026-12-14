namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The options of <c>ugg prove</c>.</summary>
    /// <param name="Configuration">The build configuration of the copy and of the test runs.</param>
    /// <param name="DeleteProjectGlob">With <c>--delete</c>: projects (names with <c>*</c> wildcards) whose guards are deleted one per copy.</param>
    /// <param name="SkipDeletionTest">True to leave the deletion test of traced branches out (the proofs alone run).</param>
    /// <param name="Settings">The limits given on the command line, by their <c>ugg_prove_*</c> keys; they win over the .editorconfig of the solution's folder.</param>
    /// <param name="Limits">The resolved limits; set by <c>ProveCommand</c> from the settings, the shipped defaults when null.</param>
    internal sealed record ProveOptions(
        string Configuration = "Release",
        string? DeleteProjectGlob = null,
        bool SkipDeletionTest = false,
        System.Collections.Generic.IReadOnlyDictionary<string, string>? Settings = null,
        ProveLimits? Limits = null);
}
