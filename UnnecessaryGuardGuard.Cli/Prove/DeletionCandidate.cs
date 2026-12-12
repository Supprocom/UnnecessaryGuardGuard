using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One traced branch to deletion-test.</summary>
    /// <param name="Site">The branch.</param>
    /// <param name="TestProjects">The test projects that reference its project, directly or through others.</param>
    /// <param name="MethodHash">The hash of its containing method, trivia removed.</param>
    /// <param name="Delete">True in delete mode: the branch is deleted in its own copy instead of switched.</param>
    /// <param name="Number">Its switch number, from 1.</param>
    internal sealed record DeletionCandidate(TracedSite Site, ImmutableArray<LoadedProject> TestProjects, string MethodHash, bool Delete, int Number);
}
