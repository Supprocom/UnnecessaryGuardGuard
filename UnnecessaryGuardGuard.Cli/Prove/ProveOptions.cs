namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The options of <c>ugg prove</c>.</summary>
    /// <param name="Configuration">The build configuration of the copy and of the test runs.</param>
    /// <param name="DeleteProjectGlob">With <c>--delete</c>: projects (names with <c>*</c> wildcards) whose guards are deleted one per copy.</param>
    internal sealed record ProveOptions(string Configuration = "Release", string? DeleteProjectGlob = null);
}
