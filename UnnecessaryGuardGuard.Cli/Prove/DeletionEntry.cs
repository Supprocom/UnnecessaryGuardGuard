using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What the cache remembers of one defended branch: its identity, its method's hash and the tests that went red.</summary>
    internal sealed record DeletionEntry(string Identity, string MethodHash, ImmutableArray<RedTest> Red);
}
