using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>The rewritten source and the switch numbers of the guards whose shape the rewriter could not handle.</summary>
    internal sealed record RewriteResult(string Text, ImmutableArray<int> Unsupported);
}
