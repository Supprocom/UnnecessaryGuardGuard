using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>The guard that still tests what a removed part tested.</summary>
    internal sealed class KeptTest
    {
        /// <summary>Builds the record.</summary>
        /// <param name="guard">The guard that stays or moves up.</param>
        /// <param name="removed">The parts of conditions that the findings take out.</param>
        /// <param name="after">The guard that loses the part, when the kept one stays on a later line.</param>
        public KeptTest(GuardSite guard, IReadOnlyList<SyntaxNode> removed, SyntaxNode? after = null)
        {
            Guard = guard;
            Removed = removed;
            After = after;
        }

        /// <summary>The guard that stays or moves up.</summary>
        public GuardSite Guard { get; }

        /// <summary>The parts of conditions that the findings take out.</summary>
        public IReadOnlyList<SyntaxNode> Removed { get; }

        /// <summary>The guard that loses the part, when the kept one stays on a later line; otherwise null.</summary>
        public SyntaxNode? After { get; }
    }
}
